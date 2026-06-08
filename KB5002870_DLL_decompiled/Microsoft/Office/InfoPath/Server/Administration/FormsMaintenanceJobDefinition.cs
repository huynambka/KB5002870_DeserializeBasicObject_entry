using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("A164F335-6585-4d67-BB48-D77034C79271")]
internal sealed class FormsMaintenanceJobDefinition : SPServiceJobDefinition
{
	internal const string DefaultName = "FormsMaintenanceJobDefinition";

	private const int NumberOfFilesToCopy = 20;

	public override string DisplayName => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormsMaintenanceJobName);

	public override string Description => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormsMaintenanceDescription);

	public FormsMaintenanceJobDefinition()
	{
	}

	private FormsMaintenanceJobDefinition(string name, SPService service)
		: base(name, service)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		PersistedFileCache.CacheNewFiles(((SPPersistedObject)this).Farm);
	}

	internal static void EnsureJob(SPFarm farm)
	{
		if ((SPPersistedObject)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)farm.TimerService).JobDefinitions).GetValue<FormsMaintenanceJobDefinition>("FormsMaintenanceJobDefinition") == (SPPersistedObject)null)
		{
			FormsMaintenanceJobDefinition formsMaintenanceJobDefinition = new FormsMaintenanceJobDefinition("FormsMaintenanceJobDefinition", (SPService)(object)farm.TimerService);
			((SPJobDefinition)formsMaintenanceJobDefinition).Schedule = SPSchedule.FromString("daily between 01:00:00 and 23:30:00");
			((SPJobDefinition)formsMaintenanceJobDefinition).Title = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormsMaintenanceJobName);
			try
			{
				((SPPersistedObject)formsMaintenanceJobDefinition).Update(true);
				ULS.SendTraceTag(1832005746u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormsMaintenanceJobDefinition created.");
			}
			catch (SPConcurrencyException)
			{
				ULS.SendTraceTag(1832005747u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Ignoring SPConcurrencyException. FormsMaintenanceJobDefinition created somewhere else.");
			}
			catch (SPDuplicateObjectException)
			{
				ULS.SendTraceTag(1832005749u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "EnsureJob - Ignoring SPDuplicateObjectException. FormsMaintenanceJobDefinition created somewhere else.");
			}
		}
	}

	internal static void EnsureOneTimeJob(SPFarm farm)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		EnsureJob(farm);
		DateTime dateTime = DateTime.Now.AddMinutes(2.0);
		dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, 0);
		string text = "FormsMaintenanceJobDefinition" + dateTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
		FormsMaintenanceJobDefinition formsMaintenanceJobDefinition = new FormsMaintenanceJobDefinition(text, (SPService)(object)farm.TimerService);
		SPOneTimeSchedule schedule = new SPOneTimeSchedule(dateTime);
		((SPJobDefinition)formsMaintenanceJobDefinition).Schedule = (SPSchedule)(object)schedule;
		((SPJobDefinition)formsMaintenanceJobDefinition).Title = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormsMaintenanceJobName);
		try
		{
			((SPPersistedObject)formsMaintenanceJobDefinition).Update();
			ULS.SendTraceTag(1832005750u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormsMaintenanceJobDefinition created.");
		}
		catch (SPDuplicateObjectException)
		{
			ULS.SendTraceTag(1832005751u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "EnsureOneTimeJob - Ignoring SPDuplicateObjectException. FormsMaintenanceJobDefinition created somewhere else to run at the same time. JobName={0}.", text);
		}
	}
}
