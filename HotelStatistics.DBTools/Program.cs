using Microsoft.Data.Sqlite;
using System.Data;
using System.Reflection.PortableExecutable;
using static System.Net.Mime.MediaTypeNames;

namespace HotelStatistics.DBTools
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            if (args.Length < 2)
            {

                Console.WriteLine("参数1:db路径,参数2:sql文件路径[.sql]或sql语句");
                return;
            }
            ;

            var dbpath = args[0];
            var sql = string.Empty;
            if (args[1].Trim().EndsWith(".sql"))
            {
                sql = File.ReadAllText(args[1]);
            }
            else
            {
                sql = args[1];
            }
            var isselect = false;
            if (sql.Contains("select", StringComparison.OrdinalIgnoreCase)) isselect = true;

            var connectionString = new SqliteConnectionStringBuilder()
            {
                DataSource = dbpath,
                Mode = SqliteOpenMode.ReadWriteCreate,
            }.ToString();

            var conn = new SqliteConnection(connectionString);
            await conn.OpenAsync();


            var command = conn.CreateCommand();
            command.CommandText = sql;

            if (!isselect)
            {
                await command.ExecuteNonQueryAsync();
            }
            else
            {

                using var datareader = await command.ExecuteReaderAsync();
                PrintDataReaderAsTable(datareader);
            }
        }

        public static void PrintDataReaderAsTable(SqliteDataReader reader)
        {
            if (reader == null || !reader.HasRows)
            {
                Console.WriteLine("没有数据");
                return;
            }

            // 1. 获取列信息
            int columnCount = reader.FieldCount;
            string[] columnNames = new string[columnCount];
            int[] columnWidths = new int[columnCount];

            for (int i = 0; i < columnCount; i++)
            {
                columnNames[i] = reader.GetName(i);
                columnWidths[i] = Math.Max(columnNames[i].Length, 10); // 最小宽度10
            }

            // 2. 读取数据时动态调整列宽
            var allRows = new List<string[]>();
            while (reader.Read())
            {
                var row = new string[columnCount];
                for (int i = 0; i < columnCount; i++)
                {
                    var value = reader[i];
                    row[i] = value == DBNull.Value ? "(null)" : value.ToString();
                    columnWidths[i] = Math.Max(columnWidths[i], row[i].Length);
                }
                allRows.Add(row);
            }

            // 3. 打印表头
            PrintSeparator(columnWidths);
            PrintRow(columnNames, columnWidths);
            PrintSeparator(columnWidths);

            // 4. 打印数据行
            foreach (var row in allRows)
            {
                PrintRow(row, columnWidths);
            }

            PrintSeparator(columnWidths);
            Console.WriteLine($"总计: {allRows.Count} 行");
        }

        // 辅助方法：打印分隔线
        private static void PrintSeparator(int[] columnWidths)
        {
            foreach (int width in columnWidths)
            {
                Console.Write("+" + new string('-', width + 2));
            }
            Console.WriteLine("+");
        }

        // 辅助方法：打印行
        private static void PrintRow(string[] values, int[] columnWidths)
        {
            for (int i = 0; i < values.Length; i++)
            {
                Console.Write("| ");
                Console.Write(values[i].PadRight(columnWidths[i]));
                Console.Write(" ");
            }
            Console.WriteLine("|");
        }
    }
}
