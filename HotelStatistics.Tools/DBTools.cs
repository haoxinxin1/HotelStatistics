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
                Mode = SqliteOpenMode.ReadWriteCreate,
            }.ToString();
            ConnectStr = connectionString;
        }

        public static async Task<DbConnection> GetDBConnectionAsync()
        {
            var conn = new SqliteConnection(ConnectStr);
            await conn.OpenAsync();
            return conn;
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
}
