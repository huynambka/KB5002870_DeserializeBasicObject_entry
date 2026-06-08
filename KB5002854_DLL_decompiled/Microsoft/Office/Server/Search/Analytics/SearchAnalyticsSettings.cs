using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SearchAnalyticsSettings : LinksStoreSettingsBase<SearchAnalyticsRepartitioningStage>
{
	protected override string InitPartitionInfoSprocName => "dbo.proc_MSS_SearchAnalytics_InitPartitionInfo";

	protected override string GetPartitionsSprocName => "dbo.proc_MSS_SearchAnalytics_GetPartitions";

	protected override string SetRepartitioningSprocName => "dbo.proc_MSS_SearchAnalytics_SetRepartitioning";

	protected override string UpdatePartitionSprocName => "dbo.proc_MSS_SearchAnalytics_UpdatePartition";

	internal override SearchAnalyticsRepartitioningStage LinksStoreRepartitioningInProgress
	{
		get
		{
			return base.LinksStoreRepartitioningInProgress;
		}
		set
		{
			SetLinksStoreRepartitioningInProgress(SqlDbType.TinyInt, value);
		}
	}

	internal bool Aborted
	{
		get
		{
			if (base.LinksStoreRepartitioningInProgress == SearchAnalyticsRepartitioningStage.Aborting || base.LinksStoreRepartitioningInProgress == SearchAnalyticsRepartitioningStage.Aborted)
			{
				return true;
			}
			return false;
		}
	}

	public SearchAnalyticsSettings(SearchServiceApplication ssa)
		: base(ssa)
	{
	}

	public override void Refresh()
	{
		lock (base.searchApp)
		{
			SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SearchAnalytics_GetSettingsVersion"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
				sqlSession.ExecuteNonQuery(sqlCommand);
				num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
			}
			if (num < 0)
			{
				ProvisionSettings();
			}
			if (num == base.version)
			{
				return;
			}
			using (SqlCommand command = new SqlCommand("dbo.proc_MSS_SearchAnalytics_GetSettings"))
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
				if (!sqlDataReader.Read())
				{
					throw new InvalidOperationException("SearchAnalytics settings are not initialized in MSSSearchAnalyticsSettings");
				}
				num = (int)sqlDataReader[0];
				num2 = (int)sqlDataReader[1];
				num3 = (int)sqlDataReader[2];
				base.repartitioning = (SearchAnalyticsRepartitioningStage)(byte)sqlDataReader[3];
			}
			if (num2 != base.partitionVersion)
			{
				lock (base.bucketMap)
				{
					base.bucketMap.Clear();
				}
				base.partitionVersion = num2;
			}
			if (num3 != base.storageVersion)
			{
				SearchServiceApplication ssaTo = (SearchServiceApplication)((SPPersistedObject)base.searchApp).Clone();
				CopyLinksStoreSettings(base.searchApp, ssaTo);
				base.searchApp = ssaTo;
				base.storageVersion = num3;
			}
			base.version = num;
		}
	}

	internal void Backup()
	{
		RemoveBackup();
		SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SearchAnalytics_BackupPartitions");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlSession.ExecuteNonQuery(sqlCommand);
	}

	internal void RemoveBackup()
	{
		SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SearchAnalytics_RemoveBackupPartitions");
		sqlCommand.CommandType = CommandType.Text;
		sqlSession.ExecuteNonQuery(sqlCommand);
	}

	internal void RestoreBackup()
	{
		SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SearchAnalytics_RestorePartitions"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
		Refresh();
	}

	private void ProvisionSettings()
	{
		SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SearchAnalytics_InitSettings");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@repartitioning", SqlDbType.Bit).Value = base.repartitioning;
		sqlSession.ExecuteNonQuery(sqlCommand);
	}

	protected override void CopyLinksStoreSettings(SearchServiceApplication ssaFrom, SearchServiceApplication ssaTo)
	{
		ssaTo.QueryLogSettingsValue = ssaFrom.QueryLogSettingsValue;
		ssaTo.SearchAnalyticsSettingsValue = this;
	}
}
