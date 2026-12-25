using System.Data;
using Mono.Data.Sqlite;
using NHibernate.Driver;

namespace GastrOs.Wrapper.Helpers
{
    /// <summary>
    /// NHibernate driver using Mono.Data.Sqlite (native libsqlite3 on Linux/macOS)
    /// as a drop-in replacement for the Windows mixed-mode System.Data.SQLite.DLL.
    /// </summary>
    public class MonoSqliteDriver : DriverBase
    {
        public override IDbConnection CreateConnection()
        {
            return new SqliteConnection();
        }

        public override IDbCommand CreateCommand()
        {
            return new SqliteCommand();
        }

        public override bool UseNamedPrefixInSql { get { return true; } }
        public override bool UseNamedPrefixInParameter { get { return true; } }
        public override string NamedPrefix { get { return "@"; } }
        public override bool SupportsMultipleOpenReaders { get { return false; } }
    }
}
