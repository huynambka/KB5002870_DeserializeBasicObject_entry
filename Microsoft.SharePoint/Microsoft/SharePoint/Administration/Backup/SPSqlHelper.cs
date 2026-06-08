using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CCF RID: 3279
	internal class SPSqlHelper
	{
		// Token: 0x06008CFC RID: 36092 RVA: 0x003DE5CE File Offset: 0x003DC7CE
		private SPSqlHelper()
		{
		}

		// Token: 0x06008CFD RID: 36093 RVA: 0x003DE5D6 File Offset: 0x003DC7D6
		internal static void AppendTo(StringBuilder builder, string argument, bool doRun)
		{
			if (doRun)
			{
				builder.AppendFormat(", {0}", argument);
			}
		}

		// Token: 0x06008CFE RID: 36094 RVA: 0x003DE5E8 File Offset: 0x003DC7E8
		internal static void AppendNoTo(StringBuilder builder, string argument, bool doRun)
		{
			builder.Append(", ");
			if (!doRun)
			{
				builder.Append("NO");
			}
			builder.Append(argument);
		}

		// Token: 0x06008CFF RID: 36095 RVA: 0x003DE60D File Offset: 0x003DC80D
		internal static void SetSingleUserMode(StringBuilder builder, string databaseName)
		{
			builder.AppendFormat("ALTER DATABASE {0}", SqlSession.QuoteIdentifier(databaseName));
			builder.Append(" SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
		}

		// Token: 0x06008D00 RID: 36096 RVA: 0x003DE62D File Offset: 0x003DC82D
		internal static void AddCode(StringBuilder builder, string cmd)
		{
			builder.Append(Environment.NewLine);
			builder.Append(cmd);
			builder.Append(Environment.NewLine);
		}

		// Token: 0x06008D01 RID: 36097 RVA: 0x003DE650 File Offset: 0x003DC850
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

		// Token: 0x06008D02 RID: 36098 RVA: 0x003DE6F4 File Offset: 0x003DC8F4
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

		// Token: 0x06008D03 RID: 36099 RVA: 0x003DE76C File Offset: 0x003DC96C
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

		// Token: 0x06008D04 RID: 36100 RVA: 0x003DE7CC File Offset: 0x003DC9CC
		public static SqlCommand RetrieveNewObjectVersion(Guid id)
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "SELECT Version from Objects WHERE Id=@Id ";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier);
			sqlParameter.Value = id;
			return sqlCommand;
		}

		// Token: 0x06008D05 RID: 36101 RVA: 0x003DE80C File Offset: 0x003DCA0C
		public static SqlCommand GetAdminParentId(string adminDbName)
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = " SELECT ParentId FROM dbo.Objects WHERE Name=@admin_db_name\r\n     AND ClassId=@content_db_class_id ";
			sqlCommand.Parameters.AddWithValue("@admin_db_name", adminDbName);
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@content_db_class_id", SqlDbType.UniqueIdentifier);
			sqlParameter.Value = typeof(SPContentDatabase).GUID;
			return sqlCommand;
		}

		// Token: 0x04004EC6 RID: 20166
		internal const string END = "END";

		// Token: 0x04004EC7 RID: 20167
		internal const string NO = "NO";

		// Token: 0x04004EC8 RID: 20168
		internal const string RESTART = "RESTART";

		// Token: 0x04004EC9 RID: 20169
		internal const string RECOVERY = "RECOVERY";
	}
}
