using SoundBoard.Dto.MusicFile;
using SoundBoard.Dto.SoundFile;
using SoundBoard.UI.WPF.Service.Static;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace SoundBoard.UI.WPF.Views.Pages
{
    /// <summary>
    /// Interaction logic for MusicLibrary.xaml
    /// </summary>
    public partial class MusicLibrary : Page,INotifyPropertyChanged
    {
        private const string MUSICNAMETAB = "MusicLibraries";
        private const string SOUNDNAMETAB = "SoundLibrairies";

        private DataSetManager _dataManager;
        public DataTable MusicLibraries;
        public DataTable SoundLibraries;

        public ObservableCollection<GetMusicFileDto>? GetUserMusic { get; set; }
        public ObservableCollection<GetSoundEffectDto>? GetSoundEffects { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public MusicLibrary()
        {
            InitializeComponent();

            // Initialize DataSetManager with persistence enabled
            _dataManager = new DataSetManager(persistCache: true);

            // Initialize collections
            GetUserMusic = new ObservableCollection<GetMusicFileDto>();
            GetSoundEffects = new ObservableCollection<GetSoundEffectDto>();

            InitializeTable();
            LoadDataFromTables();

            // Set DataContext for binding
            DataContext = this;

            this.Unloaded += MusicPage_Unloaded;
        }

        /// <summary>
        /// Initialize data tables with proper schema
        /// </summary>
        public void InitializeTable()
        {
            try
            {
                // Try to load from cache first
                bool cacheLoaded = false;
                try
                {
                    _dataManager.LoadFromCache();
                    cacheLoaded = _dataManager.TableExists(MUSICNAMETAB) &&
                                  _dataManager.TableExists(SOUNDNAMETAB);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Cache load failed: {ex.Message}");
                }

                // Initialize or get existing tables
                MusicLibraries = _dataManager.TableExists(MUSICNAMETAB)
                    ? _dataManager.GetTable(MUSICNAMETAB)
                    : MusicTableSetUp();

                SoundLibraries = _dataManager.TableExists(SOUNDNAMETAB)
                    ? _dataManager.GetTable(SOUNDNAMETAB)
                    : SoundTableSetUp();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error initializing tables: {ex.Message}",
                               "Initialization Error",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
                throw;
            }
        }

        /// <summary>
        /// Load data from DataTables to ObservableCollections
        /// </summary>
        private void LoadDataFromTables()
        {
            try
            {
                LoadMusicLibraries();
                LoadSoundLibraries();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading data: {ex.Message}",
                               "Load Error",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Load Music Libraries from DataTable to ObservableCollection
        /// </summary>
        private void LoadMusicLibraries()
        {
            if (GetUserMusic == null || MusicLibraries == null) return;

            GetUserMusic.Clear();

            foreach (DataRow row in MusicLibraries.Rows)
            {
                var musicFile = new GetMusicFileDto
                {
                    Title = row["Title"]?.ToString() ?? string.Empty,
                    FilePath = row["FilePath"]?.ToString() ?? string.Empty,
                    Volumes = row["Volumes"] != DBNull.Value ? Convert.ToSingle(row["Volumes"]) : 0f,
                    Duration = row["Duration"] != DBNull.Value ? Convert.ToInt32(row["Duration"]) : 0,
                    StartTime = row["StartTimes"] != DBNull.Value ? Convert.ToInt32(row["StartTimes"]) : null,
                    EndTime = row["EndTimes"] != DBNull.Value ? Convert.ToInt32(row["EndTimes"]) : null,
                    Tags = ParseTags(row["Tags"]?.ToString())
                };

                GetUserMusic.Add(musicFile);
            }
        }

        /// <summary>
        /// Load Sound Libraries from DataTable to ObservableCollection
        /// </summary>
        private void LoadSoundLibraries()
        {
            if (GetSoundEffects == null || SoundLibraries == null) return;

            GetSoundEffects.Clear();

            foreach (DataRow row in SoundLibraries.Rows)
            {
                var soundEffect = new GetSoundEffectDto
                {
                    Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                    Name = row["Name"]?.ToString() ?? string.Empty,
                    FileName = row["FileName"]?.ToString() ?? string.Empty,
                    StartTime = row["StartTime"] != DBNull.Value ? Convert.ToInt32(row["StartTime"]) : 0,
                    EndTime = row["EndTime"] != DBNull.Value ? Convert.ToInt32(row["EndTime"]) : null,
                    SoundEffectLibraryId = row["SoundEffectLibraryId"] != DBNull.Value ? Convert.ToInt32(row["SoundEffectLibraryId"]) : 0,
                    Tags = ParseTags(row["Tags"]?.ToString())
                };

                GetSoundEffects.Add(soundEffect);
            }
        }

        /// <summary>
        /// Activated when navigating away from this page
        /// </summary>
        private void MusicPage_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                MusicLibraries_Save();
                SoundLibraries_Save();
                _dataManager.SaveToCache();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error saving data: {ex.Message}",
                               "Save Error",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
            }
        }

        #region HELPER_METHODS

        /// <summary>
        /// Save Sound Libraries table with content from the observable collection
        /// </summary>
        public void SoundLibraries_Save()
        {
            try
            {
                if (SoundLibraries == null || GetSoundEffects == null)
                    return;

                // Clear existing rows
                SoundLibraries.Clear();

                // Add rows from observable collection
                foreach (var soundEffect in GetSoundEffects)
                {
                    DataRow row = SoundLibraries.NewRow();

                    row["Id"] = soundEffect.Id;
                    row["Name"] = soundEffect.Name;
                    row["FileName"] = soundEffect.FileName;
                    row["StartTime"] = soundEffect.StartTime;
                    row["EndTime"] = soundEffect.EndTime.HasValue ? (object)soundEffect.EndTime.Value : DBNull.Value;
                    row["SoundEffectLibraryId"] = soundEffect.SoundEffectLibraryId;
                    row["Tags"] = soundEffect.Tags != null ? string.Join(",", soundEffect.Tags) : DBNull.Value;

                    SoundLibraries.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error saving Sound Libraries: {ex.Message}",
                               "Save Error",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
                throw;
            }
        }

        /// <summary>
        /// Save Music Libraries table with content from the observable collection
        /// </summary>
        public void MusicLibraries_Save()
        {
            try
            {
                if (MusicLibraries == null || GetUserMusic == null)
                    return;

                // Clear existing rows
                MusicLibraries.Clear();

                // Add rows from observable collection
                foreach (var musicFile in GetUserMusic)
                {
                    DataRow row = MusicLibraries.NewRow();

                    row["Title"] = musicFile.Title;
                    row["FilePath"] = musicFile.FilePath;
                    row["Volumes"] = musicFile.Volumes;
                    row["Duration"] = musicFile.Duration;
                    row["StartTimes"] = musicFile.StartTime.HasValue ? (object)musicFile.StartTime.Value : DBNull.Value;
                    row["EndTimes"] = musicFile.EndTime.HasValue ? (object)musicFile.EndTime.Value : DBNull.Value;
                    row["Tags"] = musicFile.Tags != null ? string.Join(",", musicFile.Tags) : DBNull.Value;

                    MusicLibraries.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error saving Music Libraries: {ex.Message}",
                               "Save Error",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
                throw;
            }
        }

        /// <summary>
        /// Set up Sound Libraries table schema
        /// </summary>
        public DataTable SoundTableSetUp()
        {
            try
            {
                DataTable soundTable = new DataTable(SOUNDNAMETAB);

                DataColumn[] soundColumns = [
                    new DataColumn("Id", typeof(int)),
                    new DataColumn("Name", typeof(string)),
                    new DataColumn("FileName", typeof(string)),
                    new DataColumn("StartTime", typeof(int)),
                    new DataColumn("EndTime", typeof(int)),
                    new DataColumn("SoundEffectLibraryId", typeof(int)),
                    new DataColumn("Tags", typeof(string))
                ];

                soundTable.Columns.AddRange(soundColumns);
                _dataManager.AddTable(soundTable);

                return soundTable;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error setting up Sound table: {ex.Message}",
                               "Setup Error",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
                throw;
            }
        }

        /// <summary>
        /// Set up Music Libraries table schema
        /// </summary>
        public DataTable MusicTableSetUp()
        {
            try
            {
                DataTable musicTable = new DataTable(MUSICNAMETAB);

                DataColumn[] musicColumns = [
                    new DataColumn("Title", typeof(string)),
                    new DataColumn("FilePath", typeof(string)),
                    new DataColumn("Volumes", typeof(float)),
                    new DataColumn("Duration", typeof(int)),
                    new DataColumn("StartTimes", typeof(int)),
                    new DataColumn("EndTimes", typeof(int)),
                    new DataColumn("Tags", typeof(string))
                ];

                musicTable.Columns.AddRange(musicColumns);
                _dataManager.AddTable(musicTable);

                return musicTable;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error setting up Music table: {ex.Message}",
                               "Setup Error",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
                throw;
            }
        }

        /// <summary>
        /// Parse comma-separated tags string into List
        /// </summary>
        private List<string>? ParseTags(string? tagsString)
        {
            if (string.IsNullOrWhiteSpace(tagsString))
                return null;

            return new List<string>(tagsString.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        }
        // Add these simple properties to your MusicLibrary class
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                // Implement simple filtering if needed
                OnPropertyChanged(nameof(SearchText));
            }
        }

        public bool HasMusicFiles => GetUserMusic?.Count > 0;
        public bool HasSoundEffects => GetSoundEffects?.Count > 0;

        private string _searchText;

        // Implement INotifyPropertyChanged if not already done
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}