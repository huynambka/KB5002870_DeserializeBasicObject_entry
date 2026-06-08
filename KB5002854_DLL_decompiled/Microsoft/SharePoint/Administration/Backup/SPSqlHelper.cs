using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPSqlHelper
{
	internal const string END = "END";

	internal const string NO = "NO";

	internal const string RESTART = "RESTART";

	internal const string RECOVERY = "RECOVERY";

	private SPSqlHelper()
	{
	}

	internal static void AppendTo(StringBuilder builder, string argument, bool doRun)
	{
		if (doRun)
		{
			builder.AppendFormat(", {0}", argument);
		}
	}

	internal static void AppendNoTo(StringBuilder builder, string argument, bool doRun)
	{
		builder.Append(", ");
		if (!doRun)
		{
			builder.Append("NO");
		}
		builder.Append(argument);
	}

	internal static void SetSingleUserMode(StringBuilder builder, string databaseName)
	{
		builder.AppendFormat("ALTER DATABASE {0}", SqlSession.QuoteIdentifier(databaseName));
		builder.Append(" SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
	}

	internal static void AddCode(StringBuilder builder, string cmd)
	{
		builder.Append(Environment.NewLine);
		builder.Append(cmd);
		builder.Append(Environment.NewLine);
	}

	public static SqlCommand RenameConfigDatabase(string configDbName)
	{
		SqlCommand sqlCommand = new SqlCommand();
		new StringBuilder();
		sqlCommand.CommandText = " USE " + SqlSession.QuoteIdentifier(configDbName) + " UPDATE dbo.Objects SET Name=@new_db_name\r\n     WHERE (ClassId=@config_class_id OR ClassId=@farm_class_id)\r\n SELECT @@RowCount ";
		sqlCommand.Parameters.AddWithValue("@new_db_name", configDbName);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@config_class_id", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = typeof(SPConfigurationDatabase).GUID;
		sqlParameter = sqlCommand.Parameters.Add("@farm_class_id", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = typeof(SPFarm).GUID;
		return sqlCommand;
	}

	public static SqlCommand RenameAdminDatabase(string oldAdminDbName, string newAdminDbName)
	{
		SqlCommand sqlCommand = new SqlCommand();
		new StringBuilder();
		sqlCommand.CommandText = " UPDATE dbo.Objects SET Name=@new_db_name\r\n     WHERE ClassId=@content_db_class_id AND Name=@old_db_name\r\n SELECT @@RowCount ";
		sqlCommand.Parameters.AddWithValue("@new_db_name", newAdminDbName);
		sqlCommand.Parameters.AddWithValue("@old_db_name", oldAdminDbName);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@content_db_class_id", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = typeof(SPContentDatabase).GUID;
		return sqlCommand;
	}

	public static SqlCommand UpdateParentId(Guid id, Guid newParentId)
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = " UPDATE dbo.Objects SET ParentId=@ParentId WHERE Id=@Id ";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = id;
		sqlParameter = sqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = newParentId;
		return sqlCommand;
	}

	public static SqlCommand RetrieveNewObjectVersion(Guid id)
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "SELECT Version from Objects WHERE Id=@Id ";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = id;
		return sqlCommand;
	}

	public static SqlCommand GetAdminParentId(string adminDbName)
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = " SELECT ParentId FROM dbo.Objects WHERE Name=@admin_db_name\r\n     AND ClassId=@content_db_class_id ";
		sqlCommand.Parameters.AddWithValue("@admin_db_name", adminDbName);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@content_db_class_id", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = typeof(SPContentDatabase).GUID;
		return sqlCommand;
	}
}
