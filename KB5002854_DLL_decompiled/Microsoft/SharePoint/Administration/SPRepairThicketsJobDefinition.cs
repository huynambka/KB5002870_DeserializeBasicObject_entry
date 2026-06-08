using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Administration;

[Guid("B23E0903-54D0-4359-9068-9EE98033CCC8")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPRepairThicketsJobDefinition : SPContentDatabaseJobDefinition
{
	private enum OrphanThicketFields
	{
		Min = 0,
		SubscriptionId = 0,
		SiteId = 1,
		WebId = 2,
		UniqueId = 3,
		DirName = 4,
		LeafName = 5,
		Max = 6
	}

	internal const string DefaultName = "job-repair-thickets";

	private const string c_DBInfoLastProcessedTimeField = "RepairThicketsJobLastProcessedTime";

	private const string c_DBInfoPagingField = "RepairThicketsJobPaging";

	private const int c_refreshInternalInDays = 180;

	private const string c_refreshInternalFarmPropertyName = "RepairThicketsRefreshInternal";

	private const string sqlstrDetectOrphans = "\r\n            SELECT TOP (@FetchLimit)\r\n                CAST(S.SubscriptionId as uniqueidentifier) AS SubscriptionIdGuid,\r\n                D.SiteId,\r\n                D.WebId,\r\n                D.Id,\r\n                D.DirName,\r\n                D.LeafName\r\n            FROM\r\n                AllDocs AS D WITH(NOLOCK)\r\n            CROSS APPLY\r\n                TVF_Docs_NoLock_Id(D.SiteId, D.ParentId) AS DP\r\n            CROSS APPLY\r\n                TVF_Sites_NoLock_Id(D.SiteId) AS S\r\n            WHERE\r\n                D.IsCurrentVersion = 1 AND D.DoclibRowId IS NULL AND\r\n                D.DeleteTransactionId = 0x AND\r\n                D.ThicketFlag IS NULL AND\r\n                D.Type = 0 AND\r\n                D.ScopeId = DP.ScopeId AND\r\n                DP.IsCurrentVersion = 1 AND\r\n                DP.ThicketFlag = 0 AND\r\n                S.Flags2 & 8 = 8 AND\r\n                (@SubscriptionIdStart IS NULL OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) > @SubscriptionIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId > @SiteIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId = @SiteIdStart AND D.WebId > @WebIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId = @SiteIdStart AND D.WebId = @WebIdStart AND D.Id > @UniqueIdStart))\r\n            ORDER BY\r\n                SubscriptionIdGuid, D.SiteId, D.WebId, D.Id\r\n            ";

	public override string DisplayName => SPResource.GetString("TimerJobTitleRepairThickets");

	public override string Description => SPResource.GetString("TimerJobDescriptionRepairThickets");

	public override bool EnableBackup => true;

	public SPRepairThicketsJobDefinition()
	{
	}

	public SPRepairThicketsJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
		{
			return;
		}
		if (!db.AcquireUnsafeHighActivityLock("SPRepairThicketsJobDefinition"))
		{
			ULS.SendTraceTag(19529876u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Skipping SPRepairThicketsJobDefinition job for database {0}, because it was unable to acquire HighActivityLock.", db.Name);
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		try
		{
			string databaseInformation = db.GetDatabaseInformation("RepairThicketsJobLastProcessedTime");
			long result = 0L;
			long.TryParse(databaseInformation, out result);
			if (result != 0)
			{
				int num7 = 180;
				SPFarm local = SPFarm.Local;
				if (local != null && local.Properties.ContainsKey("RepairThicketsRefreshInternal") && local.Properties["RepairThicketsRefreshInternal"] is string s && int.TryParse(s, out var result2))
				{
					num7 = result2;
				}
				DateTime dateTime = new DateTime(result, DateTimeKind.Utc);
				if (dateTime.AddDays(num7) > DateTime.UtcNow && !SPFarm.CheckFlag((ServerDebugFlags)1083))
				{
					TimeSpan timeSpan = DateTime.UtcNow - dateTime;
					ULS.SendTraceTag(19529877u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: Skipping database {0} Id: {1} because it was processed {2} days ago.", db.Name, db.Id.ToString(), timeSpan.Days);
					return;
				}
			}
			ArrayList orphanFileBatch = GetOrphanFileBatch(db);
			ULS.SendTraceTag(19529878u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: QueryResults content database {0} Id: {1} File Count: {2}", db.Name, db.Id.ToString(), orphanFileBatch.Count);
			if (orphanFileBatch.Count >= base.FetchLimit)
			{
				ULS.SendTraceTag(19529879u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.Execute: FetchLimit reached on content database {0} Id: {1} File Count: {2}", db.Name, db.Id.ToString(), orphanFileBatch.Count);
			}
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			bool flag = false;
			Guid guid3 = Guid.Empty;
			Guid guid4 = Guid.Empty;
			Guid guid5 = Guid.Empty;
			Guid guid6 = Guid.Empty;
			SPSite sPSite = null;
			SPWeb sPWeb = null;
			try
			{
				for (int i = 0; i < orphanFileBatch.Count; i++)
				{
					try
					{
						object[] array = (object[])orphanFileBatch[i];
						guid = ((!(array[0].GetType() == typeof(Guid))) ? Guid.Empty : ((Guid)array[0]));
						guid3 = (Guid)array[1];
						guid5 = (Guid)array[2];
						guid6 = (Guid)array[3];
						if (sPWeb != null && sPWeb.ID != guid5)
						{
							sPWeb.Dispose();
							sPWeb = null;
						}
						if (guid4 != Guid.Empty && guid4 != guid3)
						{
							LogSiteResults(sPSite, guid4, num4, num6);
							num4 = 0;
							num6 = 0;
						}
						if (flag && guid2 != guid)
						{
							LogTenantResults(sPSite, guid2, num5);
							num5 = 0;
						}
						if (sPSite != null && sPSite.ID != guid3)
						{
							if (sPWeb != null)
							{
								sPWeb.Dispose();
								sPWeb = null;
							}
							sPSite.Dispose();
							sPSite = null;
						}
						num4++;
						num5++;
						if (EnableThicketRepairSubscription(guid))
						{
							string text = (string)array[4];
							string text2 = (string)array[5];
							string strUrl = ((text.Length != 0) ? ("/" + text + "/" + text2) : ("/" + text2));
							try
							{
								if (sPSite == null)
								{
									sPSite = new SPSite(guid3);
									num++;
								}
								if (sPWeb == null)
								{
									sPWeb = sPSite.OpenWeb(guid5);
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(19529880u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.Execute. Failure during web initialization. SiteId: {0} WebId: {1} Exception: {2}", guid3.ToString(), guid5.ToString(), ex.ToString());
							}
							if (sPSite != null && sPWeb != null && RepairThicketSupportingFile(sPWeb, guid6, strUrl))
							{
								num2++;
							}
							else
							{
								num3++;
								num6++;
							}
						}
						else if (guid != Guid.Empty && guid != guid2)
						{
							ULS.SendTraceTag(19529881u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: Tenant being skipped because it is not enabled. SubscriptionId: {0}", guid.ToString());
						}
						if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
						{
							ULS.SendTraceTag(19529882u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: System asks for stop on content database {0} Id: {1} Sites Processed: {2} Files Repaired: {3} Errors: {4}", db.Name, db.Id.ToString(), num, num2, num3);
							if (SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
							{
								CommitPagingToken(db, guid, guid3, guid5, guid6);
							}
							return;
						}
						if (i % 25 == 0)
						{
							CommitPagingToken(db, guid, guid3, guid5, guid6);
						}
						guid2 = guid;
						flag = true;
						guid4 = guid3;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(19529883u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.Execute. Failure during orphan repair. SiteId: {0} WebId: {1} UniqueId: {2} Exception: {3}", guid3.ToString(), guid5.ToString(), guid6.ToString(), ex2.ToString());
					}
				}
			}
			finally
			{
				if (sPWeb != null)
				{
					sPWeb.Dispose();
					sPWeb = null;
				}
				LogSiteResults(sPSite, guid3, num4, num6);
				num4 = 0;
				num6 = 0;
				LogTenantResults(sPSite, guid, num5);
				num5 = 0;
				if (sPSite != null)
				{
					sPSite.Dispose();
					sPSite = null;
				}
			}
			if (orphanFileBatch.Count < base.FetchLimit)
			{
				ULS.SendTraceTag(19529884u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: Completed content database {0} Id: {1}", db.Name, db.Id.ToString());
				ClearPagingToken(db);
				db.SetDatabaseInformation("RepairThicketsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				ULS.SendTraceTag(19529885u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRepairThickets.Execute: Not completed content database {0} Id: {1}", db.Name, db.Id.ToString());
				CommitPagingToken(db, guid, guid3, guid5, guid6);
			}
			ULS.SendTraceTag(19529886u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: Finished on content database {0} Id: {1} Sites Processed: {2} Files Repaired: {3} Errors: {4}", db.Name, db.Id.ToString(), num, num2, num3);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(19529887u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.Execute: Exception: {0}", ex3.ToString());
		}
		finally
		{
			db.ReleaseUnsafeHighActivityLock("SPRepairThicketsJobDefinition");
		}
	}

	private static void LogSiteResults(SPSite site, Guid siteId, int cFilesInSite, int cErrorsInSite)
	{
		if (site != null)
		{
			ULS.SendTraceTag(19529888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.LogSiteResults: Finished repairs on site Id: {0} Url: {1} Files Processed: {2} Errors: {3}", siteId.ToString(), site.Url, cFilesInSite, cErrorsInSite);
		}
		else
		{
			ULS.SendTraceTag(19529889u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.LogSiteResults: Finished scanning on site Id: {0} Files Detected: {1}", siteId.ToString(), cFilesInSite);
		}
	}

	private static void LogTenantResults(SPSite site, Guid subscriptionId, int cFilesInTenant)
	{
		if (site != null)
		{
			ULS.SendTraceTag(19529890u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.LogTenantResults: Finished repairs on tenant Id: {0} Files Processed: {1}", subscriptionId.ToString(), cFilesInTenant);
		}
		else
		{
			ULS.SendTraceTag(19529891u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.LogTenantResults: Finished scanning on tenant Id: {0} Files Detected: {1}", subscriptionId.ToString(), cFilesInTenant);
		}
	}

	private ArrayList GetOrphanFileBatch(SPContentDatabase db)
	{
		bool flag = true;
		ArrayList arrayList = new ArrayList();
		Guid result = Guid.Empty;
		Guid result2 = Guid.Empty;
		Guid result3 = Guid.Empty;
		Guid result4 = Guid.Empty;
		string databaseInformation = db.GetDatabaseInformation("RepairThicketsJobPaging");
		if (!string.IsNullOrEmpty(databaseInformation))
		{
			string[] array = databaseInformation.Split(',');
			if (array.Length == 4)
			{
				bool flag2 = false;
				flag2 = Guid.TryParse(array[0], out result);
				if (flag2)
				{
					flag2 = Guid.TryParse(array[1], out result2);
				}
				if (flag2)
				{
					flag2 = Guid.TryParse(array[2], out result3);
				}
				if (flag2)
				{
					flag2 = Guid.TryParse(array[3], out result4);
				}
				flag = !flag2;
			}
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("\r\n            SELECT TOP (@FetchLimit)\r\n                CAST(S.SubscriptionId as uniqueidentifier) AS SubscriptionIdGuid,\r\n                D.SiteId,\r\n                D.WebId,\r\n                D.Id,\r\n                D.DirName,\r\n                D.LeafName\r\n            FROM\r\n                AllDocs AS D WITH(NOLOCK)\r\n            CROSS APPLY\r\n                TVF_Docs_NoLock_Id(D.SiteId, D.ParentId) AS DP\r\n            CROSS APPLY\r\n                TVF_Sites_NoLock_Id(D.SiteId) AS S\r\n            WHERE\r\n                D.IsCurrentVersion = 1 AND D.DoclibRowId IS NULL AND\r\n                D.DeleteTransactionId = 0x AND\r\n                D.ThicketFlag IS NULL AND\r\n                D.Type = 0 AND\r\n                D.ScopeId = DP.ScopeId AND\r\n                DP.IsCurrentVersion = 1 AND\r\n                DP.ThicketFlag = 0 AND\r\n                S.Flags2 & 8 = 8 AND\r\n                (@SubscriptionIdStart IS NULL OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) > @SubscriptionIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId > @SiteIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId = @SiteIdStart AND D.WebId > @WebIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId = @SiteIdStart AND D.WebId = @WebIdStart AND D.Id > @UniqueIdStart))\r\n            ORDER BY\r\n                SubscriptionIdGuid, D.SiteId, D.WebId, D.Id\r\n            ");
			sqlCommand.Parameters.Add("@FetchLimit", SqlDbType.Int).Value = base.FetchLimit;
			if (flag)
			{
				sqlCommand.Parameters.Add("@SubscriptionIdStart", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sqlCommand.Parameters.Add("@SubscriptionIdStart", SqlDbType.UniqueIdentifier).Value = result;
			}
			sqlCommand.Parameters.Add("@SiteIdStart", SqlDbType.UniqueIdentifier).Value = result2;
			sqlCommand.Parameters.Add("@WebIdStart", SqlDbType.UniqueIdentifier).Value = result3;
			sqlCommand.Parameters.Add("@UniqueIdStart", SqlDbType.UniqueIdentifier).Value = result4;
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				object[] array2 = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array2);
				arrayList.Add(array2);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19529921u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.GetOrphanFileBatch: Failure on content database {0} Id: {1}; Exception: {2}", db.Name, db.Id.ToString(), ex);
		}
		return arrayList;
	}

	private void CommitPagingToken(SPContentDatabase db, Guid subscriptionIdStart, Guid siteIdStart, Guid webIdStart, Guid uniqueIdStart)
	{
		string value = string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", subscriptionIdStart.ToString(), siteIdStart.ToString(), webIdStart.ToString(), uniqueIdStart.ToString());
		db.SetDatabaseInformation("RepairThicketsJobPaging", value);
	}

	private void ClearPagingToken(SPContentDatabase db)
	{
		db.SetDatabaseInformation("RepairThicketsJobPaging", null);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089", "a87ae0f8-dfb2-4a68-b320-d94a97bd1f34", "7aa0d937-f635-40c3-a0ac-bdc420e1062e", "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	private bool RepairThicketSupportingFile(SPWeb web, Guid uniqueId, string strUrl)
	{
		bool flag = false;
		try
		{
			ULS.SendTraceTag(19529922u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPRepairThickets.RepairThicketSupportingFile: Attempting to repair file. SiteId: {0} WebId: {1} UniqueId: {2}", web.Site.ID.ToString(), web.ID.ToString(), uniqueId.ToString());
			SPFile file = web.GetFile(strUrl);
			SPFolder parentFolder = file.ParentFolder;
			string uniqueFilename = parentFolder.GetUniqueFilename(file.Name, string.Empty, string.Empty);
			SPFile sPFile = parentFolder.Files.Add(uniqueFilename, file.OpenBinaryStream());
			string url = sPFile.Url;
			try
			{
				sPFile.MoveTo(file.Url, bOverWrite: true);
				flag = true;
			}
			catch (Exception ex)
			{
				SPFile file2 = web.GetFile(url);
				file2.Recycle();
				ULS.SendTraceTag(19529923u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRepairThickets.RepairThicketSupportingFile: Failure during file rename. SiteId: {0} UniqueId: {1} Url: {2} Exception: {3}", web.Site.ID.ToString(), uniqueId.ToString(), file.FullUrl, ex.ToString());
			}
			if (flag)
			{
				ULS.SendTraceTag(19529924u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.RepairThicketSupportingFile: Repair successful. SiteId: {0} Old UniqueId: {1} New UniqueId: {2} Url: {3}", web.Site.ID.ToString(), uniqueId.ToString(), sPFile.UniqueId.ToString(), file.FullUrl);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19529925u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRepairThickets.RepairThicketSupportingFile: Failure during orphan repair. SiteId: {0} WebId: {1} UniqueId: {2} Exception: {3}", web.Site.ID.ToString(), web.ID.ToString(), uniqueId.ToString(), ex2.ToString());
		}
		return flag;
	}

	private bool EnableThicketRepairSubscription(Guid siteSubscriptionId)
	{
		if (!(siteSubscriptionId != Guid.Empty))
		{
			return !SPFarm.IsSPO;
		}
		return true;
	}
}
