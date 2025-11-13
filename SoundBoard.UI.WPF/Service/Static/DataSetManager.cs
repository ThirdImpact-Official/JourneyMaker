using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace SoundBoard.UI.WPF.Service.Static
{
    /// <summary>
    /// Manages in-memory DataSet cache for HTTP API responses and custom application data
    /// </summary>
    public class DataSetManager
    {
        private readonly string _filePath;
        private readonly bool _persistCache;

        public DataSet SoundBoardDataSet { get; private set; }

        // Cache Metadata
        public DataTable CacheMetadata => SoundBoardDataSet.Tables["CacheMetadata"];

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="persistCache">Enable XML persistence for offline cache</param>
        /// <param name="customFilePath">Custom file path (optional)</param>
        public DataSetManager(bool persistCache = false, string customFilePath = null)
        {
            _persistCache = persistCache;
            _filePath = customFilePath ?? GetDefaultFilePath();
            InitializeDataSet();
        }

        /// <summary>
        /// Get default file path in AppData
        /// </summary>
        private string GetDefaultFilePath()
        {
            var appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SoundBoard"
            );
            return Path.Combine(appDataPath, "cache.xml");
        }

        /// <summary>
        /// Initialize the DataSet structure
        /// </summary>
        private void InitializeDataSet()
        {
            SoundBoardDataSet = new DataSet("SoundBoardDataSet");

            // Create cache metadata table
            CreateCacheMetadataTable();

            // Don't auto-load - let the consumer decide when to load
        }

        /// <summary>
        /// Create cache metadata table
        /// </summary>
        private void CreateCacheMetadataTable()
        {
            var table = new DataTable("CacheMetadata");
            table.Columns.Add("TableName", typeof(string));
            table.Columns.Add("LastUpdated", typeof(DateTime));
            table.Columns.Add("RecordCount", typeof(int));
            table.PrimaryKey = new DataColumn[] { table.Columns["TableName"] };
            SoundBoardDataSet.Tables.Add(table);
        }

        #region Cache Operations

        /// <summary>
        /// Update a specific table with new data from API
        /// </summary>
        public void UpdateTable(string tableName, DataTable newData)
        {
            var table = SoundBoardDataSet.Tables[tableName];
            if (table == null)
                throw new ArgumentException($"Table '{tableName}' does not exist in DataSet");

            table.Clear();
            table.Merge(newData);
            UpdateCacheMetadata(tableName, table.Rows.Count);

            if (_persistCache)
                SaveToCache();
        }

        /// <summary>
        /// Clear a specific table
        /// </summary>
        public void ClearTable(string tableName)
        {
            var table = SoundBoardDataSet.Tables[tableName];
            if (table != null)
            {
                table.Clear();
                UpdateCacheMetadata(tableName, 0);
            }
        }

        /// <summary>
        /// Clear all data tables (except metadata)
        /// </summary>
        public void ClearAllData()
        {
            foreach (DataTable table in SoundBoardDataSet.Tables)
            {
                if (table.TableName != "CacheMetadata")
                    table.Clear();
            }
            CacheMetadata.Clear();
        }

        /// <summary>
        /// Update cache metadata for a table
        /// </summary>
        private void UpdateCacheMetadata(string tableName, int recordCount)
        {
            var row = CacheMetadata.Rows.Find(tableName);
            if (row != null)
            {
                row["LastUpdated"] = DateTime.UtcNow;
                row["RecordCount"] = recordCount;
            }
            else
            {
                CacheMetadata.Rows.Add(tableName, DateTime.UtcNow, recordCount);
            }
        }

        /// <summary>
        /// Get cache age for a specific table
        /// </summary>
        public TimeSpan? GetCacheAge(string tableName)
        {
            var row = CacheMetadata.Rows.Find(tableName);
            if (row != null && row["LastUpdated"] != DBNull.Value)
            {
                var lastUpdated = (DateTime)row["LastUpdated"];
                return DateTime.UtcNow - lastUpdated;
            }
            return null;
        }

        /// <summary>
        /// Check if cache is stale (older than specified duration)
        /// </summary>
        public bool IsCacheStale(string tableName, TimeSpan maxAge)
        {
            var age = GetCacheAge(tableName);
            return age == null || age.Value > maxAge;
        }

        #endregion

        #region Persistence

        /// <summary>
        /// Save cache to XML file
        /// </summary>
        public void SaveToCache()
        {
            if (!_persistCache)
                return;

            try
            {
                var directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                // Update all table metadata before saving
                foreach (DataTable table in SoundBoardDataSet.Tables)
                {
                    if (table.TableName != "CacheMetadata")
                    {
                        UpdateCacheMetadata(table.TableName, table.Rows.Count);
                    }
                }

                SoundBoardDataSet.WriteXml(_filePath, XmlWriteMode.WriteSchema);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save cache to {_filePath}", ex);
            }
        }

        /// <summary>
        /// Load cache from XML file
        /// </summary>
        public void LoadFromCache()
        {
            if (!_persistCache || !File.Exists(_filePath))
                return;

            try
            {
                // Read the schema and data
                var tempDataSet = new DataSet();
                tempDataSet.ReadXml(_filePath, XmlReadMode.ReadSchema);

                // Merge into existing dataset
                SoundBoardDataSet.Merge(tempDataSet, false, MissingSchemaAction.Add);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load cache from {_filePath}", ex);
            }
        }

        /// <summary>
        /// Delete cache file
        /// </summary>
        public void DeleteCache()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    File.Delete(_filePath);
                    ClearAllData();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to delete cache file {_filePath}", ex);
                }
            }
        }

        #endregion

        #region Query Helpers

        /// <summary>
        /// Get table by name
        /// </summary>
        public DataTable GetTable(string tableName)
        {
            return SoundBoardDataSet.Tables[tableName];
        }

        /// <summary>
        /// Get complete DataSet
        /// </summary>
        public DataSet GetDataSet()
        {
            return SoundBoardDataSet;
        }

        /// <summary>
        /// Check if table has data
        /// </summary>
        public bool HasData(string tableName)
        {
            var table = SoundBoardDataSet.Tables[tableName];
            return table != null && table.Rows.Count > 0;
        }

        /// <summary>
        /// Get record count for a table
        /// </summary>
        public int GetRecordCount(string tableName)
        {
            var table = SoundBoardDataSet.Tables[tableName];
            return table?.Rows.Count ?? 0;
        }

        /// <summary>
        /// Check if table exists
        /// </summary>
        public bool TableExists(string tableName)
        {
            return SoundBoardDataSet.Tables.Contains(tableName);
        }

        /// <summary>
        /// Add a custom table to the dataset
        /// </summary>
        public void AddTable(DataTable table)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            if (SoundBoardDataSet.Tables.Contains(table.TableName))
                throw new InvalidOperationException($"Table '{table.TableName}' already exists");

            SoundBoardDataSet.Tables.Add(table);
        }

        /// <summary>
        /// Remove a table from the dataset
        /// </summary>
        public void RemoveTable(string tableName)
        {
            if (SoundBoardDataSet.Tables.Contains(tableName))
            {
                SoundBoardDataSet.Tables.Remove(tableName);

                // Remove from metadata
                var metaRow = CacheMetadata.Rows.Find(tableName);
                if (metaRow != null)
                    metaRow.Delete();
            }
        }

        /// <summary>
        /// Get all table names
        /// </summary>
        public IEnumerable<string> GetTableNames()
        {
            return SoundBoardDataSet.Tables
                .Cast<DataTable>()
                .Select(t => t.TableName)
                .Where(name => name != "CacheMetadata");
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Get cache statistics
        /// </summary>
        public Dictionary<string, object> GetCacheStatistics()
        {
            var stats = new Dictionary<string, object>
            {
                ["TotalTables"] = GetTableNames().Count(),
                ["TotalRecords"] = SoundBoardDataSet.Tables
                    .Cast<DataTable>()
                    .Where(t => t.TableName != "CacheMetadata")
                    .Sum(t => t.Rows.Count),
                ["CacheFilePath"] = _filePath,
                ["PersistenceEnabled"] = _persistCache,
                ["CacheFileExists"] = File.Exists(_filePath)
            };

            return stats;
        }

        /// <summary>
        /// Print cache information to debug output
        /// </summary>
        public void PrintCacheInfo()
        {
            var stats = GetCacheStatistics();

            System.Diagnostics.Debug.WriteLine("=== DataSet Cache Info ===");
            System.Diagnostics.Debug.WriteLine($"Total Tables: {stats["TotalTables"]}");
            System.Diagnostics.Debug.WriteLine($"Total Records: {stats["TotalRecords"]}");
            System.Diagnostics.Debug.WriteLine($"Cache File: {stats["CacheFilePath"]}");
            System.Diagnostics.Debug.WriteLine($"Persistence: {stats["PersistenceEnabled"]}");
            System.Diagnostics.Debug.WriteLine($"File Exists: {stats["CacheFileExists"]}");

            System.Diagnostics.Debug.WriteLine("\nTable Details:");
            foreach (var tableName in GetTableNames())
            {
                var count = GetRecordCount(tableName);
                var age = GetCacheAge(tableName);
                System.Diagnostics.Debug.WriteLine($"  - {tableName}: {count} records, Age: {age}");
            }
        }

        #endregion
    }
}