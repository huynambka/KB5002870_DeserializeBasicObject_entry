using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("41A7E1CB-03ED-41F4-BDB7-6FAC3A5D66DD")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPActivitiesAutoCleanJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-activities-autoclean";

	private const string c_DBInfoActivitiesAutoCleanJobField = "DBInfoActivitiesAutoCleanJobField";

	private const int c_NoDaysKeepActivities = 60;

	public override string DisplayName => SPResource.GetString("TimerJobTitleActivitiesAutoClean");

	public override string Description => SPResource.GetString("ActivitiesAutoCleanJobDescription");

	public override bool EnableBackup => true;

	public SPActivitiesAutoCleanJobDefinition()
	{
	}

	public SPActivitiesAutoCleanJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
		base.Schedule = SPSchedule.FromString("weekly at sat 05:00:00");
		base.IsDisabled = false;
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!db.SupportsOutputNewActivity || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop)
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ActivitiesAutoCleanJob", TaggingUtilities.ReserveTag(21537356u), TaggingUtilities.ReserveTag(21537357u), TaggingUtilities.ReserveTag(21537358u));
		string databaseInformation = db.GetDatabaseInformation("DBInfoActivitiesAutoCleanJobField");
		int value = (int.TryParse(databaseInformation, out value) ? value : 60);
		try
		{
			using (new SPMonitoredScope("ActivitiesAutoCleanJob"))
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteAllSitesActivities(value);
				db.SqlSession.ExecuteNonQuery(sPSqlCommand);
			}
		}
		catch (Exception arg)
		{
			string text = $"Activities auto clean exception: {arg} for database: {db.Name} with Id: {db.Id}";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21537359u), text);
			ULS.SendTraceTag(20525208u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			return;
		}
		sPReliabilityMonitor.Success();
	}
}
