using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal sealed class AzurePartitioning : SecureStoreDatabaseAction
{
	public override string Description => "Azure partitioning schema changes.";

	public void AddPartitionColumn(string targetTable)
	{
		((SPAction)this).Log.Debug(string.Format(CultureInfo.InvariantCulture, "Adding SSO partition column to " + targetTable));
		int num = 0;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandText = "SELECT COUNT(*) FROM syscolumns WHERE id=object_id('" + targetTable + "') and name='PartitionId'";
			using SqlDataReader sqlDataReader = ((SPDatabaseAction)this).SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				num = (int)sqlDataReader[0];
			}
		}
		if (num == 0)
		{
			((SPDatabaseAction)this).ExecuteSql("ALTER TABLE [dbo].[" + targetTable + "] ADD [PartitionId] [uniqueidentifier] NULL");
			((SPDatabaseAction)this).ExecuteSql("UPDATE\r\n                    Z\r\n                SET\r\n                    Z.[PartitionId] = SSA.[PartitionId]\r\n                FROM\r\n                    [dbo].[" + targetTable + "] AS Z\r\n                INNER JOIN\r\n                    [dbo].[SSSApplication] AS SSA\r\n                ON\r\n                    Z.[ApplicationId] = SSA.[ApplicationId]");
			((SPDatabaseAction)this).ExecuteSql("ALTER TABLE [dbo].[" + targetTable + "] ALTER COLUMN [PartitionId] [uniqueidentifier] NOT NULL");
		}
	}

	public override void Upgrade()
	{
		AddPartitionColumn("SSSApplicationAdministratorClaim");
		AddPartitionColumn("SSSApplicationGroupClaim");
		AddPartitionColumn("SSSApplicationGroupClaim_Secondary");
		AddPartitionColumn("SSSApplicationTicketRedeemerClaim");
		AddPartitionColumn("SSSApplicationTicketRedeemerClaim_Secondary");
		AddPartitionColumn("SSSApplicationFields");
		AddPartitionColumn("SSSCredentials");
		AddPartitionColumn("SSSCredentials_Secondary");
		((SPDatabaseAction)this).DropAllFKs();
		((SPDatabaseAction)this).ExecuteSql("\r\ndeclare @pkname nvarchar(max)\r\nselect top 1 @pkname=name from sys.objects where OBJECTPROPERTY(object_id,'isconstraint')=1 and object_id('sssstate')=parent_object_id and type='pk'\r\nif @pkname is not null \r\nbegin\r\n   declare @cmd nvarchar(max)\r\n   set @cmd = 'alter table [dbo].[sssstate] drop constraint [' + @pkname + ']'\r\n   exec sp_executesql @cmd\r\nend");
		((SPDatabaseAction)this).ExecuteSql("\r\ndeclare @pkname nvarchar(max)\r\nselect top 1 @pkname=name from sys.objects where OBJECTPROPERTY(object_id,'isconstraint')=1 and object_id('sssmasterkeyexchange')=parent_object_id and type='pk'\r\nif @pkname is not null \r\nbegin\r\n   declare @cmd nvarchar(max)\r\n   set @cmd = 'alter table [dbo].[sssmasterkeyexchange] drop constraint [' + @pkname + ']'\r\n   exec sp_executesql @cmd\r\nend");
		((SPDatabaseAction)this).DropConstraint("SSSApplication", "PK_SSSApplication");
		((SPDatabaseAction)this).DropConstraint("SSSApplication", "SSSApplication_PartitionId_ApplicationName");
		((SPDatabaseAction)this).ExecuteSql("ALTER TABLE [dbo].[SSSCredentials] ALTER COLUMN Credentials varbinary(max) NOT NULL");
		((SPDatabaseAction)this).ExecuteSql("ALTER TABLE [dbo].[SSSCredentials_Secondary] ALTER COLUMN Credentials varbinary(max) NOT NULL");
		((SPDatabaseAction)this).DropConstraint("SSSCredentials", "PK_Credentials");
		((SPDatabaseAction)this).DropConstraint("SSSClaims", "PK_SSSClaims");
		((SPDatabaseAction)this).DropConstraint("SSSTicket", "PK_SSSTicket");
		((SPDatabaseAction)this).DropIndex("SSSAudit", "IX_SSSAudit_AuditDateTime");
	}
}
