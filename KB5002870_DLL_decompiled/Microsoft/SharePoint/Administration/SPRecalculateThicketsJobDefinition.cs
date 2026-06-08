using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("B8CC0445-5282-4F3B-A0C1-BBBD0CB5D5DA")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPRecalculateThicketsJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-recalc-thickets";

	private const string c_DBInfoSiteIdToStartField = "RecalcThicketsJobSiteIdToStart";

	private const string c_DBInfoLastProcessedTimeField = "RecalThicketsJobLastProcessedTime";

	private const int c_refreshInternalInDays = 30;

	private const string c_refreshInternalFarmPropertyName = "RecalculateThicketsRefreshInternal";

	public override string DisplayName => SPResource.GetString("TimerJobTitleRecalculateThickets");

	public override string Description => SPResource.GetString("TimerJobDescriptionRecalculateThickets");

	public override bool EnableBackup => true;

	public SPRecalculateThicketsJobDefinition()
	{
	}

	public SPRecalculateThicketsJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || !db.SupportsRecalculateThickets)
		{
			return;
		}
		if (!db.AcquireUnsafeHighActivityLock("SPRecalculateThicketsJobDefinition"))
		{
			ULS.SendTraceTag(17650133u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Skipping SPRecalculateThicketsJobDefinition job for database {0}, because it was unable to acquire HighActivityLock.", db.Name);
			return;
		}
		try
		{
			string databaseInformation = db.GetDatabaseInformation("RecalThicketsJobLastProcessedTime");
			long.TryParse(databaseInformation, out var result);
			string databaseInformation2 = db.GetDatabaseInformation("RecalcThicketsJobSiteIdToStart");
			if (result != 0 && string.IsNullOrEmpty(databaseInformation2))
			{
				int num = 30;
				SPFarm local = SPFarm.Local;
				if (local != null && local.Properties.ContainsKey("RecalculateThicketsRefreshInternal") && local.Properties["RecalculateThicketsRefreshInternal"] is string s && int.TryParse(s, out var result2))
				{
					num = result2;
				}
				DateTime dateTime = new DateTime(result, DateTimeKind.Utc);
				if (dateTime.AddDays(num) > DateTime.UtcNow)
				{
					TimeSpan timeSpan = DateTime.UtcNow - dateTime;
					ULS.SendTraceTag(17897353u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRecalculateThickets.Execute: Skipping database {0} Id: {1} because it was processed {2} days ago.", db.Name, db.Id.ToString(), timeSpan.Days);
					return;
				}
			}
			Guid.TryParse(databaseInformation2, out var result3);
			SPSiteQuery sPSiteQuery = new SPSiteQuery(db);
			sPSiteQuery.SiteIdStart = result3;
			sPSiteQuery.DatabaseIdStart = db.Id;
			sPSiteQuery.NotSiteFlags2 = SPSite.SiteFlags2Field.ThicketSupportDisabled;
			SPSiteInfoCollection sPSiteInfoCollection = sPSiteQuery.Execute();
			int num2 = 0;
			int num3 = 0;
			foreach (SPSiteInfo item in sPSiteInfoCollection)
			{
				ULS.SendTraceTag(17650134u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Currently recalculating thicket enable state in site ID: {0}", item.SiteId.ToString());
				if (!RecalculateThicketEnabledState(item.SiteId))
				{
					ULS.SendTraceTag(17897354u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: Stopping due to failure on content database {0} Id: {1} Sites Processed: {2}", db.Name, db.Id.ToString(), num3);
					return;
				}
				num3++;
				if (++num2 >= base.FetchLimit)
				{
					db.SetDatabaseInformation("RecalcThicketsJobSiteIdToStart", item.SiteId.ToString());
					db.SetDatabaseInformation("RecalThicketsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
					ULS.SendTraceTag(17650135u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: Batch finished on content database {0} Id: {1} DatabaseInformation: RecalcThicketsJobSiteIdToStart: {2} ", db.Name, db.Id.ToString(), item.SiteId.ToString());
					num2 = 0;
					if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
					{
						ULS.SendTraceTag(17650136u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: System asks for stop on content database {0} Id: {1} Sites Processed: {2}", db.Name, db.Id.ToString(), num3);
						return;
					}
				}
			}
			db.SetDatabaseInformation("RecalcThicketsJobSiteIdToStart", null);
			db.SetDatabaseInformation("RecalThicketsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
			ULS.SendTraceTag(17650137u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: Finished on content database {0} Id: {1} Sites Processed: {2}", db.Name, db.Id.ToString(), num3);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17650138u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: Exception: {0}", ex.ToString());
		}
		finally
		{
			db.ReleaseUnsafeHighActivityLock("SPRecalculateThicketsJobDefinition");
		}
	}

	private bool RecalculateThicketEnabledState(Guid siteId)
	{
		try
		{
			using SPSite sPSite = new SPSite(siteId);
			sPSite.RecalculateThicketEnabledState();
		}
		catch (SqlException ex)
		{
			switch (ex.Number)
			{
			case -2:
			case 2:
			case 17:
			case 3906:
			case 17142:
				ULS.SendTraceTag(17650139u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.RecalculateThicketEnabledState: Failure on site: {0}; Exception: {1}", siteId, ex);
				return false;
			default:
				ULS.SendTraceTag(17650140u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.RecalculateThicketEnabledState: Failure on site: {0}; Exception: {1}", siteId, ex);
				break;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17650141u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.RecalculateThicketEnabledState: Failure on site: {0}; Exception: {1}", siteId, ex2);
		}
		return true;
	}
}
