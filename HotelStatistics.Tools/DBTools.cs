using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using HotelStatistics.Tools.DBModel;
using HotelStatistics.Tools.Model;
using System.Net;
using System.Text.Json;

namespace HotelStatistics.Tools
{
    public static class DBTools
    {

        private static string ConnectStr = string.Empty;
        static DBTools()
        {
            var connectionString = new SqliteConnectionStringBuilder()
            {
                DataSource = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data.db"),
                Mode = SqliteOpenMode.ReadWrite,
            }.ToString();
            ConnectStr = connectionString;
        }

        public static async Task<DbConnection> GetDBConnectionAsync()
        {
            var conn = new SqliteConnection(ConnectStr);
            await conn.OpenAsync();
            return conn;
        }

        /// <summary>
        /// 确保本地数据库的表结构存在（首次启动时自动创建）
        /// </summary>
        public static async Task EnsureSchemaAsync()
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS ""ShopPriceData"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""ShopId"" TEXT,
                    ""ShopName"" TEXT NOT NULL,
                    ""Price"" REAL NOT NULL,
                    ""Date"" TEXT,
                    ""InsertDate"" TEXT
                );
                CREATE TABLE IF NOT EXISTS ""CookieData"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""Domain"" TEXT,
                    ""ExpirationDate"" REAL,
                    ""HostOnly"" INTEGER NOT NULL DEFAULT 0,
                    ""HttpOnly"" INTEGER NOT NULL DEFAULT 0,
                    ""Name"" TEXT,
                    ""Path"" TEXT,
                    ""SameSite"" TEXT,
                    ""Secure"" INTEGER NOT NULL DEFAULT 0,
                    ""Session"" INTEGER NOT NULL DEFAULT 0,
                    ""StoreId"" TEXT,
                    ""Value"" TEXT,
                    ""CreatedAt"" TEXT,
                    ""UpdatedAt"" TEXT,
                    ""GroupName"" TEXT
                );
                CREATE INDEX IF NOT EXISTS ""IX_ShopPriceData_ShopId_Date"" ON ""ShopPriceData"" (""ShopId"", ""Date"");
                CREATE INDEX IF NOT EXISTS ""IX_CookieData_GroupName_UpdatedAt"" ON ""CookieData"" (""GroupName"", ""UpdatedAt"");";
            using var connection = await GetDBConnectionAsync();
            var command = connection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync();
        }
        public static async Task<int> ExecuteDBSqlAsync(string sql)
        {
            if (string.IsNullOrEmpty(ConnectStr)) throw new NullReferenceException("未调用SetDBPath初始化");
            try
            {
                using var connection = await GetDBConnectionAsync();
                var command = connection.CreateCommand();
                command.CommandText = sql;
                var res = await command.ExecuteNonQueryAsync();
                return res;
            }
            catch (Exception e)
            {
                return -1;
            }
        }
        public static async Task<Dictionary<string, string>> QueryDBData()
        {

            if (string.IsNullOrEmpty(ConnectStr)) throw new NullReferenceException("未调用SetDBPath初始化");

            var dic = new Dictionary<string, string?>();

            try
            {
                var sql = "SELECT k,v FROM 'dic'  ";
                using var conn = await GetDBConnectionAsync();

                var command = conn.CreateCommand();
                command.CommandText = sql;
                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var key = reader[0].ToString();
                    if (string.IsNullOrEmpty(key)) continue;
                    dic.TryAdd(key, reader[1].ToString());
                }
                return dic;
            }
            catch (Exception e)
            {
                dic.Clear();
            }
            return dic;
        }


        public static async Task AddCookies(CookieData[] cookieDatas)
        {
            try
            {

                var date=DateTime.Now;
                using var connection = await GetDBConnectionAsync();
                using var transaction = connection.BeginTransaction();
                const string insertSql = @"
                INSERT INTO CookieData (
                    Domain, ExpirationDate, HostOnly, HttpOnly, Name, Path, 
                    SameSite, Secure, Session, StoreId, Value, CreatedAt, UpdatedAt,GroupName
                ) VALUES (
                    @Domain, @ExpirationDate, @HostOnly, @HttpOnly, @Name, @Path,
                    @SameSite, @Secure, @Session, @StoreId, @Value, 
                    @CreatedAt, @UpdatedAt,@GroupName
                )";
                foreach (var cookie in cookieDatas)
                {
                    cookie.CreatedAt = date;
                    cookie.UpdatedAt = date;
                    var command = connection.CreateCommand();
                    command.CommandText = insertSql;
                    command.Transaction = transaction;
                    command.Parameters.AddRange(ConvertToParameters(cookie).ToArray());
                    command.ExecuteNonQuery();
                }
                transaction.Commit();
            }
            catch (Exception e)
            {
                LogTools.LogErrorAction.Invoke($"插入时异常,信息:{e.Message},cookieDatas:{JsonSerializer.Serialize(cookieDatas)}");
            }

        }

        public static async IAsyncEnumerable<CookieData> GetCookies(string group)
        {
            var sql = "WITH RecentUpdatedAt AS ( SELECT UpdatedAt FROM CookieData WHERE groupName=@groupName ORDER BY UpdatedAt DESC LIMIT 1 ) SELECT c.* FROM CookieData c CROSS JOIN RecentUpdatedAt r WHERE c.UpdatedAt = r.UpdatedAt ORDER BY c.Id;";
            using var conn = await GetDBConnectionAsync();

            var command = conn.CreateCommand();
            command.CommandText = sql;
            command.Parameters.Add(new SqliteParameter("@groupName", SqliteType.Text) { Value = group });
            using var reader = await command.ExecuteReaderAsync();
            var result=new List<CookieData>();
            while (await reader.ReadAsync())
            {
                yield return GenerateDataForReader<CookieData>(reader);
            }

        } 

        /// <summary>
        /// 清空 CookieData 表中已保存的凭证
        /// </summary>
        public static async Task<int> ClearCookies()
        {
            using var conn = await GetDBConnectionAsync();
            var command = conn.CreateCommand();
            command.CommandText = "DELETE FROM CookieData;";
            return await command.ExecuteNonQueryAsync();
        }

        public static async IAsyncEnumerable<ShopPriceData> GetData(DateTimeOffset beginDate, DateTimeOffset endDate, DateTimeOffset beginInsertDate, DateTimeOffset endInsertDate)
        {

            using var connection = await GetDBConnectionAsync();
            var command = connection.CreateCommand();
            command.CommandText = $"WITH RankedData AS( SELECT ShopId, ShopName, Price, Date, InsertDate, Id, ROW_NUMBER() OVER ( PARTITION BY ShopId, DATE(Date) ORDER BY InsertDate DESC, Id DESC) as row_num FROM ShopPriceData WHERE Date >= @beginDate AND Date < @endDate AND InsertDate >= @beginInsertDate AND InsertDate < @endInsertDate ) SELECT ShopId, ShopName, Price, InsertDate, Date, Id FROM RankedData WHERE row_num = 1 ORDER BY ShopId, InsertDate DESC;";
            command.CommandType = CommandType.Text;
            command.Parameters.Add(new SqliteParameter()
            {
                ParameterName = $"@beginDate",
                DbType = DbType.DateTimeOffset,
                Value = beginDate
            });
            command.Parameters.Add(new SqliteParameter()
            {
                ParameterName = $"@endDate",
                DbType = DbType.DateTimeOffset,
                Value = endDate
            });
            command.Parameters.Add(new SqliteParameter()
            {
                ParameterName = $"@beginInsertDate",
                DbType = DbType.DateTimeOffset,
                Value = beginInsertDate
            });
            command.Parameters.Add(new SqliteParameter()
            {
                ParameterName = $"@endInsertDate",
                DbType = DbType.DateTimeOffset,
                Value = endInsertDate
            });

            var datareader = await command.ExecuteReaderAsync();


            while (datareader.Read())
            {
                var shopid = datareader[0].ToString();
                var shopName = datareader[1].ToString();

                double? price = null;
                DateTimeOffset? dateTimeOffset = null;
                if (double.TryParse(datareader[2].ToString(), out var p)) price = p;
                if (DateTimeOffset.TryParse(datareader[3].ToString(), out var t)) dateTimeOffset = t;
                if (DateTimeOffset.TryParse(datareader[4].ToString(), out var t2)) dateTimeOffset = t;
                yield return new ShopPriceData
                {
                    ShopId = shopid ?? string.Empty,
                    ShopName = shopName ?? string.Empty,
                    Date = t2,
                    InsertDate = t,
                    Price = p
                };
            }
        }
        public static async IAsyncEnumerable<T> GetData<T>() where T : DBBaseModel, new()
        {

            using var connection = await GetDBConnectionAsync();
            var command = connection.CreateCommand();
            command.CommandText = GenerateSelectSql<T>();
            command.CommandType = CommandType.Text;
            var datareader = await command.ExecuteReaderAsync();

            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead)
                .ToList();

            while (datareader.Read())
            {
                yield return GenerateDataForReader<T>(datareader);
            }
        }

        public static T GenerateDataForReader<T>(DbDataReader reader)where T: new()
        {
            var instan = new T();
            var properties = typeof(T).GetProperties();
            foreach (var property in properties)
            {
                try
                {
                    var cell = reader[property.Name];
                    if (cell == null) continue;
                    if (property.PropertyType == typeof(DateTimeOffset) && DateTimeOffset.TryParse(cell.ToString(), out var d))
                    {
                        property.SetValue(instan, d);
                    }
                    else
                    {
                        var dbData = Convert.ChangeType(cell, property.PropertyType);
                        property.SetValue(instan, dbData);

                    }
                }
                catch (Exception)
                {
                    continue;
                }
            }

            return instan;
        }
        public static async Task<long> Add<T>(T adder) where T : DBBaseModel
        {

            using var connection = await GetDBConnectionAsync();
            var command = connection.CreateCommand();
            command.CommandText = GenerateInsertSql(adder);

            var pars = ConvertToParameters(adder);
            command.Parameters.AddRange(pars.ToArray());


            var lastId = command.ExecuteScalar() as long?;

            if (lastId != null) return lastId.Value;
            return 0;
        }

        public static string GenerateSelectSql<T>()
        {
            Type type = typeof(T);
            string tableName = type.Name;

            // 获取所有公共实例属性
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead)
                .ToList();

            if (properties.Count == 0)
                throw new InvalidOperationException($"类型 {type.Name} 没有可查询的属性");

            // 估算 SQL 长度
            int estimatedLength = 20 + tableName.Length + (properties.Count * 15);
            var handler = new DefaultInterpolatedStringHandler(estimatedLength, properties.Count);

            // SELECT 子句
            handler.AppendLiteral("SELECT ");

            for (int i = 0; i < properties.Count; i++)
            {
                var property = properties[i];
                handler.AppendLiteral(property.Name);

                if (i < properties.Count - 1)
                {
                    handler.AppendLiteral(", ");
                }
            }

            // FROM 子句
            handler.AppendLiteral(" FROM ");
            handler.AppendLiteral(tableName);

            return handler.ToStringAndClear();
        }
        private static string GenerateInsertSql<T>(T entity) where T : DBBaseModel
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            Type type = typeof(T);
            string tableName = type.Name;
            var parameters = new Dictionary<string, object?>();

            // 获取公共实例属性，排除自增ID
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead)
                .Where(p => !p.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
                .Where(p => !p.Name.Equals(type.Name + "Id", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (properties.Count == 0)
                throw new InvalidOperationException($"类型 {type.Name} 没有可插入的属性");

            // 构建 SQL
            int estimatedLength = 20 + tableName.Length + (properties.Count * 20);
            var handler = new DefaultInterpolatedStringHandler(estimatedLength, properties.Count * 2);

            // INSERT INTO 子句
            handler.AppendLiteral("INSERT INTO ");
            handler.AppendLiteral(tableName);
            handler.AppendLiteral(" (");

            for (int i = 0; i < properties.Count; i++)
            {
                handler.AppendLiteral(properties[i].Name);
                if (i < properties.Count - 1) handler.AppendLiteral(", ");
            }

            handler.AppendLiteral(") VALUES (");

            // VALUES 子句
            for (int i = 0; i < properties.Count; i++)
            {
                var property = properties[i];
                object? value = property.GetValue(entity);

                handler.AppendLiteral("@");
                handler.AppendLiteral(property.Name);
                parameters[property.Name] = value ?? DBNull.Value;

                if (i < properties.Count - 1) handler.AppendLiteral(", ");
            }

            handler.AppendLiteral(")");

            return handler.ToStringAndClear();
        }
        private static IEnumerable<DbParameter> ConvertToParameters<T>(T t) where T : DBBaseModel
        {
            foreach (var prop in typeof(T).GetProperties())
            {
                yield return new SqliteParameter()
                {
                    ParameterName = $"@{prop.Name}",
                    DbType = ConvertCSharpTypeToDbType(prop.PropertyType),
                    Value = prop.GetValue(t)
                };
            }
        }
        /// <summary>
        /// 基本数据类型 转换 System.Data.DbType 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static DbType ConvertCSharpTypeToDbType(Type type)
        {
            // 处理可空类型
            var underlyingType = Nullable.GetUnderlyingType(type);
            if (underlyingType != null)
            {
                return ConvertCSharpTypeToDbType(underlyingType);
            }

            switch (Type.GetTypeCode(type))
            {
                case TypeCode.String:
                    return DbType.String;
                case TypeCode.Boolean:
                    return DbType.Boolean;
                case TypeCode.Byte:
                    return DbType.Byte;
                case TypeCode.DateTime:
                    return DbType.DateTime;
                case TypeCode.Decimal:
                    return DbType.Decimal;
                case TypeCode.Double:
                    return DbType.Double;
                case TypeCode.Int16:
                    return DbType.Int16;
                case TypeCode.Int32:
                    return DbType.Int32;
                case TypeCode.Int64:
                    return DbType.Int64;
                case TypeCode.SByte:
                    return DbType.SByte;
                case TypeCode.Single:
                    return DbType.Single;
                case TypeCode.Object:
                    if (type == typeof(byte[]))
                        return DbType.Binary;
                    else if (type == typeof(Guid))
                        return DbType.Guid;
                    else if (type == typeof(TimeSpan))
                        return DbType.Time;
                    else if (type == typeof(DateTimeOffset))
                        return DbType.DateTimeOffset;
                    else if (type == typeof(ushort))
                        return DbType.UInt16;
                    else if (type == typeof(uint))
                        return DbType.UInt32;
                    else if (type == typeof(ulong))
                        return DbType.UInt64;
                    else
                        return DbType.Object;
                default:
                    return DbType.Object;
            }
        }
    }


    public class ShopPriceDataRepository
    {

        public static async Task Run()
        {

            var shopPriceDataRepository = new ShopPriceDataRepository("./testdata.db");


            //var begin = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.FromHours(8));
            //var end = new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.FromHours(8));
            //var list = new List<ShopPriceData>();

            //var ids = new (string, string)[]
            //{
            //    ("1","商店A"),
            //    ("2","商店B"),
            //    ("3","商店C")
            //};
            //for (DateTimeOffset i = begin; i < end; i = i.AddHours(1))
            //{
            //    foreach (var id in ids)
            //    {
            //        list.Add(new ShopPriceData
            //        {
            //            ShopId = id.Item1,
            //            ShopName = id.Item2,
            //            Price = new Random().NextDouble() * 100,
            //            Date = i,
            //            InsertDate = i
            //        });
            //    }
            //}
            //await shopPriceDataRepository.BulkInsertAsync(list);


            var begin = new DateTime(2026, 1, 1);
            var end = new DateTime(2026, 3, 1);

            var results = await shopPriceDataRepository.QueryByInsertDateRangeAsync(begin, end, "1");
            Console.WriteLine();
            foreach (var item in results)
            {
                Console.WriteLine($"{item.Id}, {item.ShopId}, {item.ShopName}, {item.Price}, {item.Date}, {item.InsertDate}");
            }
        }

        private readonly string _connectionString;

        private static Action<string>? logInfoAction = s => Console.WriteLine(s);
        private static Action<string>? logErrorAction = s => Console.WriteLine(s);

        public ShopPriceDataRepository(string dbPath)
        {
            _connectionString = $"Data Source={dbPath}";
        }

        #region 查询

        /// <summary>
        /// 根据插入时间范围查询数据（智能跨表查询）
        /// </summary>
        public async Task<ShopPriceData[]> QueryByInsertDateRangeAsync(
            DateTime startInsertDate,
            DateTime endInsertDate,
            string? shopId = null)
        {
            logInfoAction.Invoke($"查询插入时间范围: {startInsertDate} 到 {endInsertDate}, ShopId: {shopId}");

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                // 1. 获取可能包含数据的所有月份分表
                var potentialTables = GetPotentialTablesByInsertDateRange(startInsertDate, endInsertDate);

                if (potentialTables.Count == 0)
                {
                    logInfoAction.Invoke("没有找到符合条件的月份分表");
                    return Array.Empty<ShopPriceData>();
                }


                // 2. 并行查询各分表
                var queryTasks = new List<Task<List<ShopPriceData>>>();

                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                foreach (var tableName in potentialTables)
                {
                    queryTasks.Add(QuerySingleTableByInsertDateAsync(
                        connection, tableName, startInsertDate, endInsertDate, shopId));
                }

                var allResults = await Task.WhenAll(queryTasks);

                // 3. 合并结果
                var results = new List<ShopPriceData>();
                foreach (var tableResults in allResults)
                {
                    results.AddRange(tableResults);
                }

                // 4. 按插入时间排序
                var sortedResults = results
                    .OrderBy(x => x.InsertDate)
                    .ThenBy(x => x.Date)
                    .ToList();

                stopwatch.Stop();
                logInfoAction.Invoke($"查询完成，共找到 {sortedResults.Count} 条记录，耗时 {stopwatch.ElapsedMilliseconds}ms");

                return sortedResults.ToArray();
            }
            catch (Exception ex)
            {
                logErrorAction.Invoke($"查询插入时间范围数据失败: {startInsertDate} 到 {endInsertDate},{ex.Message}");

                return Array.Empty<ShopPriceData>();
            }
        }
        /// <summary>
        /// 查询单个分表的插入时间范围数据
        /// </summary>
        private async Task<List<ShopPriceData>> QuerySingleTableByInsertDateAsync(
            SqliteConnection connection,
            string tableName,
            DateTime startInsertDate,
            DateTime endInsertDate,
            string? shopId = null)
        {
            // 构建动态SQL
            var sqlBuilder = new StringBuilder($@"
            SELECT Id, ShopId, ShopName, Price, Date, InsertDate
            FROM ""{tableName}""
            WHERE InsertDate >= @startInsertDate 
              AND InsertDate <= @endInsertDate");

            // 添加店铺ID筛选条件
            if (!string.IsNullOrEmpty(shopId))
            {
                sqlBuilder.Append(" AND ShopId = @shopId");
            }

            sqlBuilder.Append(" ORDER BY InsertDate, Date");

            using var command = new SqliteCommand(sqlBuilder.ToString(), connection);
            command.Parameters.AddWithValue("@startInsertDate",
                startInsertDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@endInsertDate",
                endInsertDate.ToString("yyyy-MM-dd HH:mm:ss.fff"));

            if (!string.IsNullOrEmpty(shopId))
            {
                command.Parameters.AddWithValue("@shopId", shopId);
            }

            var results = new List<ShopPriceData>();

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(MapToShopPriceData(reader));
            }

            logInfoAction?.Invoke($"表 {tableName} 查询到 {results.Count} 条记录");

            return results;
        }

        /// <summary>
        /// 获取可能包含插入时间范围数据的所有月份分表
        /// 优化：根据 YearMonth 字段快速过滤
        /// </summary>
        private List<string> GetPotentialTablesByInsertDateRange(DateTime startInsertDate, DateTime endInsertDate)
        {
            var tables = new List<string>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // 方法1：查询所有包含 YearMonth 字段的表
            var sql = @"
            SELECT DISTINCT name 
            FROM sqlite_master 
            WHERE type='table' 
              AND name LIKE 'ShopPriceData_%'";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            var allTables = new List<string>();
            while (reader.Read())
            {
                allTables.Add(reader.GetString(0));
            }

            // 方法2：智能过滤 - 只查询可能包含数据的表
            foreach (var tableName in allTables)
            {
                if (ShouldQueryTable(tableName, startInsertDate, endInsertDate))
                {
                    tables.Add(tableName);
                }
            }

            return tables;
        }
        /// <summary>
        /// 判断是否应该查询该表
        /// 基于 YearMonth 字段进行预筛选
        /// </summary>
        private bool ShouldQueryTable(string tableName, DateTime startInsertDate, DateTime endInsertDate)
        {
            // 尝试从表名中解析年月
            if (TryParseYearMonthFromTableName(tableName, out var year, out var month))
            {
                var tableStartDate = new DateTime(year, month, 1);
                var tableEndDate = tableStartDate.AddMonths(1).AddDays(-1);

                // 如果表的年月范围与查询的插入时间范围有交集，则查询该表
                return !(tableEndDate < startInsertDate.Date || tableStartDate > endInsertDate.Date);
            }

            // 如果不能解析表名，默认查询该表
            return true;
        }

        /// <summary>
        /// 从表名解析年月
        /// </summary>
        private bool TryParseYearMonthFromTableName(string tableName, out int year, out int month)
        {
            year = 0;
            month = 0;

            if (tableName.StartsWith("ShopPriceData_"))
            {
                var datePart = tableName.Replace("ShopPriceData_", "");
                var parts = datePart.Split('_');

                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out year) &&
                    int.TryParse(parts[1], out month))
                {
                    return true;
                }
            }

            return false;
        }
        private ShopPriceData MapToShopPriceData(SqliteDataReader reader)
        {
            return new ShopPriceData
            {
                Id = reader.GetInt32(0),
                ShopId = reader.IsDBNull(1) ? null : reader.GetString(1),
                ShopName = reader.GetString(2),
                Price = reader.GetDouble(3),
                Date = DateTime.Parse(reader.GetString(4)),
                InsertDate = DateTime.Parse(reader.GetString(5))
            };
        }
        #endregion

        #region 插入
        /// <summary>
        /// 批量添加价格数据（自动分表）
        /// </summary>
        /// <param name="priceDataList">价格数据列表</param>
        /// <param name="batchSize">批量大小，默认1000</param>
        /// <returns>添加成功的记录数</returns>
        public async Task<int> BulkInsertAsync(List<ShopPriceData> priceDataList, int batchSize = 1000)
        {
            if (priceDataList == null || priceDataList.Count == 0)
            {
                logErrorAction?.Invoke("批量添加的数据列表为空");
                return 0;
            }

            int totalInserted = 0;
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                // 1. 按月份分组数据
                var groupedData = priceDataList
                    .GroupBy(data => new { data.Date.Year, data.Date.Month })
                    .ToDictionary(
                        g => (Year: g.Key.Year, Month: g.Key.Month),
                        g => g.ToList()
                    );

                logInfoAction?.Invoke($"数据已按月份分组，共 {groupedData.Count} 个月份");

                // 2. 为每个月份创建分表并插入数据
                foreach (var group in groupedData)
                {
                    var tableName = GetMonthTableName(group.Key.Year, group.Key.Month);
                    var monthData = group.Value;

                    logInfoAction?.Invoke($"处理 {group.Key.Year}年{group.Key.Month}月 数据，共 {monthData.Count} 条");

                    // 3. 确保分表存在
                    await EnsureMonthTableExistsAsync(tableName, group.Key.Year, group.Key.Month);

                    // 4. 批量插入数据
                    var inserted = await BulkInsertToTableAsync(tableName, monthData, batchSize);
                    totalInserted += inserted;

                    logInfoAction?.Invoke($"月份 {tableName} 插入完成，成功 {inserted}/{monthData.Count} 条");
                }

                stopwatch.Stop();
                logInfoAction?.Invoke($"批量添加完成，总计 {totalInserted}/{priceDataList.Count} 条，耗时 {stopwatch.ElapsedMilliseconds}ms");

                return totalInserted;
            }
            catch (Exception ex)
            {
                logErrorAction.Invoke($"批量添加价格数据时发生异常:{ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 确保月份分表存在
        /// </summary>
        private async Task EnsureMonthTableExistsAsync(string tableName, int year, int month)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // 检查表是否存在
            var checkSql = $@"
            SELECT COUNT(*) FROM sqlite_master 
            WHERE type='table' AND name='{tableName}'";

            using var checkCommand = new SqliteCommand(checkSql, connection);
            var tableExists = Convert.ToInt32(await checkCommand.ExecuteScalarAsync()) > 0;

            if (!tableExists)
            {
                logInfoAction.Invoke($"创建分表: {tableName}");

                // 创建月份分表
                var createTableSql = $@"
                CREATE TABLE IF NOT EXISTS ""{tableName}"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""ShopId"" TEXT,
                    ""ShopName"" TEXT NOT NULL,
                    ""Price"" REAL NOT NULL,
                    ""Date"" TEXT NOT NULL,
                    ""InsertDate"" TEXT NOT NULL,
                    ""YearMonth"" TEXT NOT NULL DEFAULT '{year}-{month:00}'
                );
            ";

                using var createCommand = new SqliteCommand(createTableSql, connection);
                await createCommand.ExecuteNonQueryAsync();

                logInfoAction.Invoke($"分表 {tableName} 创建完成");
            }
        }

        /// <summary>
        /// 批量插入到指定分表
        /// </summary>
        private async Task<int> BulkInsertToTableAsync(string tableName, List<ShopPriceData> dataList, int batchSize)
        {
            if (dataList.Count == 0) return 0;

            int totalInserted = 0;

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // 使用事务提高性能
            using var transaction = (SqliteTransaction)(await connection.BeginTransactionAsync());

            try
            {
                // 分批处理
                for (int i = 0; i < dataList.Count; i += batchSize)
                {
                    var batch = dataList.Skip(i).Take(batchSize).ToList();
                    var inserted = await InsertBatchAsync(connection, transaction, tableName, batch);
                    totalInserted += inserted;

                    logInfoAction.Invoke($"批次 {i / batchSize + 1} 插入完成: {inserted}/{batch.Count} 条");
                }

                await transaction.CommitAsync();
                return totalInserted;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 插入单批数据
        /// </summary>
        private async Task<int> InsertBatchAsync(
            SqliteConnection connection,
            SqliteTransaction transaction,
            string tableName,
            List<ShopPriceData> batch)
        {
            if (batch.Count == 0) return 0;

            // 构建批量插入SQL
            var sqlBuilder = new StringBuilder();
            sqlBuilder.AppendLine($@"INSERT INTO ""{tableName}"" 
            (ShopId, ShopName, Price, Date, InsertDate, YearMonth) 
            VALUES ");

            var parameters = new List<SqliteParameter>();

            for (int i = 0; i < batch.Count; i++)
            {
                var data = batch[i];

                sqlBuilder.Append($"(@shopId{i}, @shopName{i}, @price{i}, @date{i}, @insertDate{i}, @yearMonth{i})");

                if (i < batch.Count - 1)
                    sqlBuilder.AppendLine(", ");

                parameters.Add(new SqliteParameter($"@shopId{i}", data.ShopId ?? (object)DBNull.Value));
                parameters.Add(new SqliteParameter($"@shopName{i}", data.ShopName));
                parameters.Add(new SqliteParameter($"@price{i}", data.Price));
                parameters.Add(new SqliteParameter($"@date{i}", data.Date.ToString("yyyy-MM-dd HH:mm:ss")));
                parameters.Add(new SqliteParameter($"@insertDate{i}",
                    data.InsertDate == default ? DateTime.Now : data.InsertDate));
                parameters.Add(new SqliteParameter($"@yearMonth{i}",
                    $"{data.Date.Year}-{data.Date.Month:00}"));
            }

            sqlBuilder.AppendLine(";");

            using var command = new SqliteCommand(sqlBuilder.ToString(), connection, transaction);
            command.Parameters.AddRange(parameters.ToArray());

            return await command.ExecuteNonQueryAsync();
        }
        public static string GetMonthTableName(DateTime date)
        {
            return $"ShopPriceData_{date:yyyy_MM}";
        }
        public static string GetMonthTableName(int year, int month)
        {
            return $"ShopPriceData_{year}_{month:00}";
        }
        #endregion

    }
}
