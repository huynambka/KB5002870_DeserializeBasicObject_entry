using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("B21F7A3A-BEAE-465A-928A-890E1F4FBE92")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class SPSiteQuerySitesJobDefinition : SPContentDatabaseJobDefinition
{
	private const string c_DBInfoSiteIdToStartPrefix = "SiteQueryJobDefinitionSiteIdToStart_";

	private const string c_DBInfoLastProcessedTimePrefix = "SiteQueryJobDefinitionLastProcessedTime_";

	private const int c_refreshInternalInDays = 30;

	private const int c_checkpointThreshold = 25;

	private const string c_refreshInternalFarmPropertyPrefix = "SiteQueryJobDefinitionRefreshInternal_";

	private string DBInfoLastProcessedTimeKey => "SiteQueryJobDefinitionLastProcessedTime_" + JobName;

	private string DBInfoSiteIdToStartKey => "SiteQueryJobDefinitionSiteIdToStart_" + JobName;

	private string RefreshInternalFarmPropertyKey => "SiteQueryJobDefinitionRefreshInternal_" + JobName;

	public abstract string JobName { get; }

	public virtual bool UseHighAvailabilityLock => false;

	public virtual int RefreshInternalInDays => 30;

	public virtual int CheckpointThreshold => 25;

	protected SPSiteQuerySitesJobDefinition()
	{
	}

	protected SPSiteQuerySitesJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (db == null)
		{
			throw new ArgumentException("db");
		}
		if (jobState == null)
		{
			throw new ArgumentException("jobState");
		}
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || !FlightEnabled(db))
		{
			return;
		}
		string activityName = "SiteQueryJobDefinition_" + JobName;
		if (UseHighAvailabilityLock && !db.AcquireUnsafeHighActivityLock(activityName))
		{
			ULS.SendTraceTag(19796548u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Skipping {0} job for database {1}, because it was unable to acquire HighActivityLock.", JobName, db.Name);
			return;
		}
		try
		{
			long dBInfoLastProcessedTime = GetDBInfoLastProcessedTime(db, DBInfoLastProcessedTimeKey);
			string databaseInformation = db.GetDatabaseInformation(DBInfoSiteIdToStartKey);
			if (dBInfoLastProcessedTime != 0 && string.IsNullOrEmpty(databaseInformation))
			{
				int num = RefreshInternalInDays;
				SPFarm local = SPFarm.Local;
				if (local != null && local.Properties.ContainsKey(RefreshInternalFarmPropertyKey) && local.Properties[RefreshInternalFarmPropertyKey] is string s && int.TryParse(s, out var result))
				{
					num = result;
				}
				DateTime dateTime = new DateTime(dBInfoLastProcessedTime, DateTimeKind.Utc);
				if (dateTime.AddDays(num) > DateTime.UtcNow)
				{
					TimeSpan timeSpan = DateTime.UtcNow - dateTime;
					ULS.SendTraceTag(19796549u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: Skipping database {1} Id: {2} because it was processed {3} days ago.", JobName, db.Name, db.Id.ToString(), timeSpan.Days);
					return;
				}
			}
			Guid.TryParse(databaseInformation, out var result2);
			SPSiteQuery sPSiteQuery = new SPSiteQuery(db);
			ModifySiteQuery(sPSiteQuery);
			sPSiteQuery.SiteIdStart = result2;
			sPSiteQuery.DatabaseIdStart = db.Id;
			SPSiteInfoCollection sPSiteInfoCollection = sPSiteQuery.Execute();
			int num2 = 0;
			int num3 = 0;
			foreach (SPSiteInfo item in sPSiteInfoCollection)
			{
				ULS.SendTraceTag(19796550u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Processing site ID: {0}", item.SiteId.ToString());
				if (!ProcessSite(db, item.SiteId, jobState))
				{
					ULS.SendTraceTag(19796551u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: Stopping due to failure on content database {1} Id: {2} Sites Processed: {3}", JobName, db.Name, db.Id.ToString(), num3);
					return;
				}
				num3++;
				if (++num2 >= CheckpointThreshold)
				{
					db.SetDatabaseInformation(DBInfoSiteIdToStartKey, item.SiteId.ToString());
					SetDBInfoLastProcessedTimeValue(db, DBInfoLastProcessedTimeKey);
					ULS.SendTraceTag(19796552u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: Batch finished on content database {1} Id: {2} DatabaseInformation: RecalcThicketsJobSiteIdToStart: {3} ", JobName, db.Name, db.Id.ToString(), item.SiteId.ToString());
					num2 = 0;
					if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
					{
						ULS.SendTraceTag(19796553u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: System asks for stop on content database {1} Id: {2} Sites Processed: {3}", JobName, db.Name, db.Id.ToString(), num3);
						return;
					}
				}
			}
			db.SetDatabaseInformation(DBInfoSiteIdToStartKey, null);
			SetDBInfoLastProcessedTimeValue(db, DBInfoLastProcessedTimeKey);
			ULS.SendTraceTag(19796554u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: Finished on content database {1} Id: {2} Sites Processed: {3}", JobName, db.Name, db.Id.ToString(), num3);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19796555u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0} Execute: Exception: {1}", JobName, ex.ToString());
		}
		finally
		{
			if (UseHighAvailabilityLock)
			{
				db.ReleaseUnsafeHighActivityLock(activityName);
			}
		}
	}

	internal static long GetDBInfoLastProcessedTime(SPContentDatabase db, string strDBInfoLastProcessedTimeField)
	{
		long result = 0L;
		if (SPKillSwitch.IsActivated(new Guid("6EFF7173-39A8-46F8-8D15-A1BD3DDAA03B"), "10/19/2017", "SNAP_DBInfoLastProcessedV2"))
		{
			string databaseInformation = db.GetDatabaseInformation(strDBInfoLastProcessedTimeField);
			long.TryParse(databaseInformation, out result);
		}
		else
		{
			string databaseInformation2 = db.GetDatabaseInformation(strDBInfoLastProcessedTimeField);
			if (databaseInformation2 != null)
			{
				char[] separator = new char[1] { ',' };
				string[] array = databaseInformation2.Split(separator);
				long.TryParse(array[0], out result);
			}
		}
		return result;
	}

	internal static void SetDBInfoLastProcessedTimeValue(SPContentDatabase db, string strDBInfoLastProcessedTimeField)
	{
		string value = ((!SPKillSwitch.IsActivated(new Guid("6EFF7173-39A8-46F8-8D15-A1BD3DDAA03B"), "10/19/2017", "SNAP_DBInfoLastProcessedV2")) ? $"{DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture)},{DateTime.UtcNow.ToString(CultureInfo.InvariantCulture)},{Environment.MachineName},{ULS.CorrelationGetVisibleID().ToString()}" : DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
		db.SetDatabaseInformation(strDBInfoLastProcessedTimeField, value);
	}

	public abstract bool ProcessSite(SPContentDatabase db, Guid siteId, SPJobState jobState);

	public virtual void ModifySiteQuery(SPSiteQuery query)
	{
	}

	public virtual bool FlightEnabled(SPContentDatabase db)
	{
		return true;
	}
}
