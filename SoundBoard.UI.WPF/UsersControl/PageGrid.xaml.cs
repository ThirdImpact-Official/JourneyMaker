using SoundBoard.UI.WPF.Service;
using SoundBoard.UI.WPF.Service.Static;
using SoundBoard.UI.WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SoundBoard.UI.WPF.UsersControl
{
    /// <summary>
    /// Logique d'interaction pour PageGrid.xaml
    /// </summary>
    public partial class PageGrid : System.Windows.Controls.UserControl
    {
        private List<Soundgrid> Soundgrids { get; set; }
        private DataSetManager _dataManager;

        // Quick access to tables
        private DataTable GridTable => _dataManager.GetTable("Grids");
        private DataTable SoundsTable => _dataManager.GetTable("Sounds");

        public PageGrid()
        {
            this.Unloaded += Unload_page;
            InitializeComponent();

            // Initialize DataSetManager with persistence enabled
            _dataManager = new DataSetManager(persistCache: true);
            InitializeCustomTables();

            if (Soundgrids == null)
            {
                Soundgrids = new List<Soundgrid>();
            }

            Load_Soundgrid();
            load_page(Soundgrids);
        }

        /// <summary>
        /// Initialize custom tables for Soundgrid functionality
        /// </summary>
        private void InitializeCustomTables()
        {
            try
            {
                bool cacheloaded;
                // Try to load existing cache
                try
                {
                    _dataManager.LoadFromCache();

                    cacheloaded = _dataManager.SoundBoardDataSet.Tables.Contains("Grids") &&
                        _dataManager.SoundBoardDataSet.Tables.Contains("Sounds");

                    if (cacheloaded)
                    {
                        System.Diagnostics.Debug.WriteLine("Cache loaded successfully");
                        return;
                    }
                }
                catch (Exception ex)
                {

                    // If loading fails, we'll just start fresh
                }
                // Table de grille 
                var gridTable = new DataTable("Grids");
                gridTable.Columns.Add("GridId", typeof(string));
                gridTable.Columns.Add("GridName", typeof(string));
                gridTable.Columns.Add("MaxRow", typeof(int));
                gridTable.Columns.Add("MaxCol", typeof(int));
                gridTable.Columns.Add("TabIndex", typeof(int));
                gridTable.PrimaryKey = new DataColumn[] { gridTable.Columns["GridId"] };

                // Table des sons 
                var soundsTable = new DataTable("Sounds");
                soundsTable.Columns.Add("GridId", typeof(string));
                soundsTable.Columns.Add("Row", typeof(int));
                soundsTable.Columns.Add("Col", typeof(int));
                soundsTable.Columns.Add("Name", typeof(string));
                soundsTable.Columns.Add("Description", typeof(string));
                soundsTable.Columns.Add("soundsUri", typeof(string));
                soundsTable.PrimaryKey = new DataColumn[] {
                    soundsTable.Columns["GridId"],
                    soundsTable.Columns["Row"],
                    soundsTable.Columns["Col"]
                };

                // Add tables to DataSet
                _dataManager.SoundBoardDataSet.Tables.Add(gridTable);
                _dataManager.SoundBoardDataSet.Tables.Add(soundsTable);

                // Create relation
                DataRelation relation = new DataRelation(
                    "gridSounds",
                    gridTable.Columns["GridId"],
                    soundsTable.Columns["GridId"]);

                _dataManager.SoundBoardDataSet.Relations.Add(relation);

            }
            catch (Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
            }
        }

        /// <summary>
        /// Unload event - save all grids and sounds
        /// </summary>
        /// <summary>
        /// Unload event - save all grids and sounds
        /// </summary>
        private void Unload_page(object sender, RoutedEventArgs e)
        {
            try
            {
                // Ensure tables exist
                if (GridTable == null || SoundsTable == null)
                {
                    return;
                }

                // Don't clear tables - this was causing the issue
                // Instead, update existing records and add new ones

                // Loop through all tabs
                for (int i = 0; i < Tabgrid.Items.Count; i++)
                {
                    TabItem tab = Tabgrid.Items[i] as TabItem;
                    if (tab?.Content is Soundgrid grid)
                    {
                        // Check if grid already exists
                        DataRow[] existingGrids = GridTable.Select($"GridId = '{grid.Names}'");
                        DataRow gridRow;

                        if (existingGrids.Length > 0)
                        {
                            // Update existing grid
                            gridRow = existingGrids[0];
                        }
                        else
                        {
                            // Create new grid
                            gridRow = GridTable.NewRow();
                            gridRow["GridId"] = grid.Names;
                            GridTable.Rows.Add(gridRow);
                        }

                        // Update grid info
                        if (tab.Header is System.Windows.Controls.Button headerButton)
                        {
                            gridRow["GridName"] = headerButton.Content?.ToString() ?? "New Sheet";
                        }
                        else
                        {
                            gridRow["GridName"] = "New Sheet";
                        }

                        gridRow["MaxRow"] = grid.Maxrow;
                        gridRow["MaxCol"] = grid.MaxCol;
                        gridRow["TabIndex"] = i;

                        // Save sounds from this grid - remove old sounds first
                        DataRow[] oldSounds = SoundsTable.Select($"GridId = '{grid.Names}'");
                        foreach (DataRow oldSound in oldSounds)
                        {
                            oldSound.Delete();
                        }

                        // Add current sounds
                        for (int row = 0; row < grid.Maxrow; row++)
                        {
                            for (int col = 0; col < grid.MaxCol; col++)
                            {
                                var soundItem = grid.GetSound(row, col);

                                if (soundItem?.SoundViewModel != null)
                                {
                                    DataRow soundRow = SoundsTable.NewRow();
                                    soundRow["GridId"] = grid.Names;
                                    soundRow["Row"] = row;
                                    soundRow["Col"] = col;
                                    soundRow["soundsUri"] = soundItem.SoundViewModel.FileName;
                                    soundRow["Name"] = System.IO.Path.GetFileName(soundItem.SoundViewModel.FileName);
                                    soundRow["Description"] = DBNull.Value;

                                    SoundsTable.Rows.Add(soundRow);
                                }
                            }
                        }
                    }
                }

                // Save using DataSetManager
                _dataManager.SaveToCache();

                System.Diagnostics.Debug.WriteLine(
                    $"Sauvegarde: {GridTable.Rows.Count} grilles, {SoundsTable.Rows.Count} sons"
                );
            }
            catch (Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
            }
        }

        /// <summary>
        /// Load the sounds from the dataset
        /// </summary>
        public void Load_Soundgrid()
        {
            try
            {
                // Check if we have cached data
                if (!_dataManager.HasData("Grids"))
                    return;

                Soundgrids.Clear();

                if (GridTable != null)
                {
                    // Sort by TabIndex if needed
                    var sortedRows = GridTable.Select("", "TabIndex ASC");

                    foreach (DataRow row in sortedRows)
                    {
                        Soundgrid grid = new Soundgrid
                        {
                            Names = row["GridId"].ToString(),
                            Name = row["GridName"].ToString(),
                            Maxrow = Convert.ToInt32(row["MaxRow"]),
                            MaxCol = Convert.ToInt32(row["MaxCol"]),
                            Tag = row["GridName"].ToString()
                        };

                        // Fill sounds
                        var sounds = SoundsTable?.Select($"GridId = '{grid.Names}'");
                        if (sounds != null)
                        {
                            foreach (var soundRow in sounds)
                            {
                                int r = Convert.ToInt32(soundRow["Row"]);
                                int c = Convert.ToInt32(soundRow["Col"]);
                                string uri = soundRow["soundsUri"].ToString();
                                string name = soundRow["Name"].ToString();

                                grid.SetSound(r, c, uri);
                            }
                        }

                        Soundgrids.Add(grid);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
            }
        }

        /// <summary>
        /// Allow the user to load his sound grids inside the application
        /// </summary>
        public void load_page(List<Soundgrid> soundgridToLoad)
        {
            System.Windows.Controls.TabControl item = Tabgrid;

            foreach (Soundgrid gridItem in soundgridToLoad)
            {
                TabItem tabItem = new TabItem();
                tabItem.Content = gridItem;
                var button = new System.Windows.Controls.Button();
                button.Content = string.IsNullOrEmpty(gridItem.Name) ? "New Sheet" : gridItem.Name;
                button.MouseDoubleClick += Button_Click_tabControlHeader;
                tabItem.Header = button;
                item.Items.Add(tabItem);
            }
        }

        /// <summary>
        /// Allow the user to create a new sound grid inside the application
        /// </summary>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Windows.Controls.TabControl item = Tabgrid;
                TabItem addedd = new TabItem();
                ModalBox Modalgrid = new ModalBox("GridName", "Voulez-vous créer un nouveau Soundgrid?");
                bool result = (bool)Modalgrid.ShowDialog();

                if (result)
                {
                    var newGrid = new Soundgrid();
                    addedd.Content = newGrid;

                    var button = new System.Windows.Controls.Button();
                    button.Content = string.IsNullOrEmpty(Modalgrid.InputText) ? "New Sheet" : Modalgrid.InputText;
                    button.MouseDoubleClick += Button_Click_tabControlHeader;
                    addedd.Header = button;

                    // Set the grid name
                    newGrid.Name = button.Content.ToString();

                    item.Items.Add(addedd);
                }
            }
            catch (Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
            }
        }

        /// <summary>
        /// Permet de changer le nom des tabs pour la classification
        /// </summary>
        private void Button_Click_tabControlHeader(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Windows.Controls.Button? TabToUpdate = e.Source as System.Windows.Controls.Button;
                ModalBox Modalgrid = new ModalBox("gridName", "Voulez-vous changer de nom?");

                bool mod = (bool)Modalgrid.ShowDialog();

                if (mod && !string.IsNullOrEmpty(Modalgrid.InputText))
                {
                    TabToUpdate.Content = Modalgrid.InputText;

                    // Update the Soundgrid name as well
                    var tabItem = FindParentTabItem(TabToUpdate);
                    if (tabItem?.Content is Soundgrid grid)
                    {
                        grid.Name = Modalgrid.InputText;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
            }
        }

        /// <summary>
        /// Helper method to find parent TabItem
        /// </summary>
        private TabItem FindParentTabItem(System.Windows.Controls.Button button)
        {
            DependencyObject parent = System.Windows.Media.VisualTreeHelper.GetParent(button);
            while (parent != null && !(parent is TabItem))
            {
                parent = System.Windows.Media.VisualTreeHelper.GetParent(parent);
            }
            return parent as TabItem;
        }

        /// <summary>
        /// Manually trigger save (optional - for save button)
        /// </summary>
        public void SaveNow()
        {
            Unload_page(this, new RoutedEventArgs());
        }

        /// <summary>
        /// Get cache information for debugging
        /// </summary>
        public void PrintCacheInfo()
        {
            var gridAge = _dataManager.GetCacheAge("Grids");
            var soundAge = _dataManager.GetCacheAge("Sounds");

            System.Diagnostics.Debug.WriteLine($"Grids cache age: {gridAge}");
            System.Diagnostics.Debug.WriteLine($"Sounds cache age: {soundAge}");
            System.Diagnostics.Debug.WriteLine($"Grids count: {_dataManager.GetRecordCount("Grids")}");
            System.Diagnostics.Debug.WriteLine($"Sounds count: {_dataManager.GetRecordCount("Sounds")}");
        }
    }
}