using SoundBoard.UI.WPF.Service;
using SoundBoard.UI.WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SoundBoard.UI.WPF.UsersControl
{
    /// <summary>
    /// Logique d'interaction pour PageGrid.xaml
    /// </summary>
    public partial class PageGrid : System.Windows.Controls.UserControl
    {
        private List<Soundgrid> Soundgrids { get; set; }
        public const string FileConfig = "C:\\Users\\quentin\\JourneyMaker\\SoundBoard.UI.WPF\\Asset\\file.xml";
        public DataSet SoundboardDataSet { get; set; } =new DataSet();
        public DataTable? GridTable { get; set; } 
        public DataTable? SoundsTable { get; set; }

        public PageGrid()
        {
            this.Unloaded += unload_page;
            InitializeComponent();
            InitializedDataSet();
            if (Soundgrids == null)
            { 
                Soundgrids = new List<Soundgrid>();
            }

            Load_Soundgrid();
            load_page(Soundgrids);
        }
        /// <summary>
        /// Initialized Dataset With 
        /// </summary>
        public void InitializedDataSet()
        {
            try
            {

                //table de grille 
                GridTable = new DataTable("Grids");
                GridTable.Columns.Add("GridId", typeof(string));
                GridTable.Columns.Add("GridName",typeof(string));
                GridTable.Columns.Add("MaxRow", typeof(int));
                GridTable.Columns.Add("MaxCol", typeof(int));
                GridTable.Columns.Add("TabIndex",typeof (string));
                GridTable.PrimaryKey = new DataColumn[] 
                {
                    GridTable.Columns["GridId"] 
                };
            
                //table des Son 
                SoundsTable = new DataTable("Sounds");
                SoundsTable.Columns.Add("GridId", typeof(string));

                SoundsTable.Columns.Add("Row", typeof(int));
                SoundsTable.Columns.Add("Col", typeof(int));
                SoundsTable.Columns.Add("Name", typeof(string));
                SoundsTable.Columns.Add("Description", typeof(string));
                SoundsTable.Columns.Add("soundsUri", typeof(string));

                SoundsTable.PrimaryKey = new DataColumn[] {
                    SoundsTable.Columns["GridId"],
                     SoundsTable.Columns["Row"],
                    SoundsTable.Columns["Col"]
                };
                SoundboardDataSet.Tables.Add(GridTable);
                SoundboardDataSet.Tables.Add(SoundsTable);
                
                // ensuite seulement on crée la relation
                DataRelation relation = new DataRelation(
                    "gridSounds",
                    GridTable.Columns["GridId"],
                    SoundsTable.Columns["GridId"]);

                SoundboardDataSet.Relations.Add(relation);
                if (!File.Exists(FileConfig))
                {
                    File.Create(FileConfig);
                }
               
            }
            catch (Exception ex) {
                ErrorManagement.ErrorBox(ex);
            }
        }
        /// <summary>
        /// unloadEvent
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void unload_page(object sender, RoutedEventArgs e)
        {
            try
            {
                // S’assurer que les tables existent
                if (GridTable == null || SoundsTable == null)
                {
                    ErrorManagement.ErrorBox("les data table ne peuvent étre vide ", Models.EError.Unknown);
                    return;
                }

                // Vider les anciennes lignes (éviter doublons si on relance)
                
                SoundsTable.Clear();
                GridTable.Clear();

                // Parcourir tous les tabs
                for (int i = 0; i < Tabgrid.Items.Count; i++)
                {
                    TabItem tab = Tabgrid.Items[i] as TabItem;
                    if (tab?.Content is Soundgrid grid)
                    {
                        // Sauvegarder les infos de la grille
                        DataRow gridRow = GridTable.NewRow();
                        gridRow["GridId"] = grid.Names;

                        // Récupérer le nom depuis le header button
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
                        GridTable.Rows.Add(gridRow);

                        // Sauvegarder les sons de cette grille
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
                                    soundRow["soundsUri"] = soundItem.SoundViewModel.SoundUri;
                                    soundRow["Name"] = System.IO.Path.GetFileName(soundItem.SoundViewModel.SoundUri);

                                    SoundsTable.Rows.Add(soundRow);
                                }
                            }
                        }
                    }
                }

                // Sauvegarder le DataSet en XML (données uniquement)
                SoundboardDataSet.WriteXml(FileConfig, XmlWriteMode.IgnoreSchema);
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
        /// load the Sound From the data set 
        /// </summary>
        public void Load_Soundgrid()
        {
            try
            {
                if (!File.Exists(FileConfig))
                    return;

               

                // Lire les données uniquement (schéma déjà créé)
                SoundboardDataSet.ReadXml(FileConfig, XmlReadMode.IgnoreSchema);

                // Références aux tables
                GridTable = SoundboardDataSet.Tables["Grids"];
                SoundsTable = SoundboardDataSet.Tables["Sounds"];

                Soundgrids.Clear();

                if (GridTable != null)
                {
                    foreach (DataRow row in GridTable.Rows)
                    {
                        Soundgrid grid = new Soundgrid
                        {
                            Names = row["GridId"].ToString(),
                            Name = row["GridName"].ToString(),
                            Maxrow = Convert.ToInt32(row["MaxRow"]),
                            MaxCol = Convert.ToInt32(row["MaxCol"]),
                            Tag = row["GridName"].ToString()
                        }; 

                        // Remplir les sons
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
        /// Allow the user to Load his sound grids inside the application
        /// </summary>
        /// <param name="soundgridToLoad"></param>
        public void load_page(List<Soundgrid> soundgridToLoad) 
        {
            System.Windows.Controls.TabControl item = Tabgrid;
            List<TabItem> Usertabs = new List<TabItem>();

            foreach (Soundgrid gridItem in soundgridToLoad)
            {
                TabItem tabItem = new TabItem();
                tabItem.Content = gridItem;
                var button = new System.Windows.Controls.Button();
                button.Content = string.IsNullOrEmpty(gridItem.Name) ? "New Sheet" : gridItem.Name.ToString();
                button.MouseDoubleClick += Button_Click_tabControlHeader;
                tabItem.Header = button;
                item.Items.Add(tabItem);
            }

        }

        /// <summary>
        /// Allow the User to create a new Sound grid insie the application
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                System.Windows.Controls.TabControl item = Tabgrid;
                TabItem addedd = new TabItem();
                ModalBox Modalgrid = new ModalBox("GridName", "Voulez Vous Creer un nouveau Soundgrid");
                bool result = (bool)Modalgrid.ShowDialog();
                if (result)
                {
                    addedd.Content=new Soundgrid();
                    var button = new System.Windows.Controls.Button();
                    button.Content= string.IsNullOrEmpty(Modalgrid.InputText) ? "New Sheet" : Modalgrid.InputText;
                    button.MouseDoubleClick += Button_Click_tabControlHeader;
                    addedd.Header = button;
                    item.Items.Add(addedd);
                    
                }
            }
            catch (Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
            }
            
        }
        /// <summary>
        /// permet de changer le nom des tab pour la classification
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click_tabControlHeader( object sender , RoutedEventArgs e)
        {
            try
            {
                System.Windows.Controls.Button? TabToUpdate = e.Source as System.Windows.Controls.Button;
                ModalBox Modalgrid = new ModalBox("gridName", "voulez vous changez de nom");

                bool mod= (bool)Modalgrid.ShowDialog();

               if (mod || !string.IsNullOrEmpty(Modalgrid.InputText))
                { 
                    
                    TabToUpdate.Content = Modalgrid.InputText as string;
                }
               
            }
            catch (Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
            }
        }
    }
}
