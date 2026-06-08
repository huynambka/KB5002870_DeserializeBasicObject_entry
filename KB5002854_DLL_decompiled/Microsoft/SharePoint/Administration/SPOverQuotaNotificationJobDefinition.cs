using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPOverQuotaNotificationJobDefinition : SPContentDatabaseJobDefinition
{
	private enum OverQuotaSiteFields : uint
	{
		SiteId
	}

	internal const string DefaultName = "job-quota-dailymessage";

	internal const int PageSize = 500;

	private static string sqlOverQuotaQuery = "\r\n                SELECT TOP " + 500 + " \r\n                    S.Id\r\n                FROM\r\n\t                TVF_Sites_NoLock_ALL() AS S\r\n                WHERE\r\n                    S.DiskQuota > 0 AND\r\n                    S.DiskUsed > S.DiskQuota AND\r\n                    S.ID > @SiteId AND\r\n                    DELETED = 0\r\n                ORDER BY\r\n\t                S.Id\r\n                OPTION (FORCE ORDER)\r\n            ";

	public override string DisplayName => SPResource.GetString("TimerJobTitleOverQuotaNotification");

	public override string Description => SPResource.GetString("SPOverQuotaNotificationJobDescription");

	public SPOverQuotaNotificationJobDefinition()
	{
	}

	public SPOverQuotaNotificationJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		Guid lastSiteId = Guid.Empty;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("StorageRecalcForContentDb", TaggingUtilities.ReserveTag(6666068u), TaggingUtilities.ReserveTag(6666069u), TaggingUtilities.ReserveTag(6666070u), SPLogType.Diagnostic);
		ArrayList overQuotaSites = GetOverQuotaSites(db, lastSiteId);
		while (overQuotaSites != null && overQuotaSites.Count > 0)
		{
			Guid guid = Guid.Empty;
			for (int i = 0; i < overQuotaSites.Count; i++)
			{
				if (overQuotaSites[i] is object[] array)
				{
					guid = (Guid)array[0];
					using (SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("SingleSiteNotify", TaggingUtilities.ReserveTag(6850648u), TaggingUtilities.ReserveTag(6850649u), TaggingUtilities.ReserveTag(6850650u), SPLogType.Diagnostic))
					{
						try
						{
							SPQuotaEmail.SendOverQuotaEmail(guid);
							ULS.SendTraceTag(5837343u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Daily over quota email sent for site: {0}", guid);
							sPReliabilityMonitor2.Success();
						}
						catch (Exception ex)
						{
							string output = $"Cannot send daily over quota notification email to site {guid}.";
							ULS.SendTraceTag(5837342u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, output);
							sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(6850651u), ex);
						}
					}
					lastSiteId = guid;
					if (jobState.ShouldStop)
					{
						return;
					}
				}
				else
				{
					ULS.SendTraceTag(3503635u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot send daily over quota notification email for site: {0}. DB result is null", guid);
				}
			}
			overQuotaSites = GetOverQuotaSites(db, lastSiteId);
		}
		sPReliabilityMonitor.Success();
	}

	private static ArrayList GetOverQuotaSites(SPContentDatabase db, Guid lastSiteId)
	{
		if (db == null)
		{
			return null;
		}
		ArrayList arrayList = null;
		string sqlstrCmd = sqlOverQuotaQuery;
		try
		{
			using SqlCommand sqlCommand = SPSqlCommandFactory.Make(sqlstrCmd);
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
			sqlCommand.Parameters["@SiteId"].Value = lastSiteId;
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand);
			arrayList = new ArrayList();
			while (sqlDataReader.Read())
			{
				object[] array = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array);
				arrayList.Add(array);
			}
		}
		catch (DbException ex)
		{
			ULS.SendTraceTag(3503636u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get sites that are over quota for database: {0} after site id: {1} in over quota daily timer job. Error message:{2}", db.Id, lastSiteId, ex.Message);
		}
		return arrayList;
	}
}
