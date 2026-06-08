using System;
using System.Collections;
using System.Threading;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class AdminConfigJoinFarmIntro : AdminConfigIntro
{
	private SPServer TargetMachine;

	protected override bool AccessibleBySharePointAdminGroup => false;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		WelcomeTextBody.Text = SPHttpUtility.NoEncode(SPHttpUtility.HtmlDecode(GetResource("farmconfigurationwizard_welcomejoinbody")));
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905480u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			throw new SPException(SPResource.GetString("farmconfigurationwizard_standalonenotsupported", new object[0]));
		}
		Guid empty = Guid.Empty;
		try
		{
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(Page.Request, "targetmachine");
			if (!value.HasValue)
			{
				throw new SPException(SPResource.GetString("farmconfigurationwizard_joinfarm_targetmissing", new object[0]));
			}
			empty = value.Value;
		}
		catch (Exception ex)
		{
			throw new SPException(SPResource.GetString("farmconfigurationwizard_joinfarm_targetmissing", new object[0]), ex);
		}
		TargetMachine = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.LocalOrThrow.Servers).GetValue<SPServer>(empty);
		if ((SPPersistedObject)(object)TargetMachine == (SPPersistedObject)null)
		{
			throw new SPException(SPResource.GetString("farmconfigurationwizard_joinfarm_serverdoesnotexist", new object[0]));
		}
	}

	protected new void BtnOk_Click(object sender, EventArgs args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			val.Begin();
			SPAdminConfigUtil.DeleteAllExistingDataObjects();
			SPAdminConfigData val2 = new SPAdminConfigData(Guid.NewGuid().ToString(), (SPPersistedObject)(object)SPTimerServiceInstance.Local);
			((SPPersistedObject)val2).Update();
			RunServiceInstancesProvisioningJob(val2);
			string text = SPAdminConfigUtil.TransitionToNextPage((Page)this, false, val2);
			val.End(text);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RunServiceInstancesProvisioningJob(SPAdminConfigData dataObject)
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		ArrayList arrayList = new ArrayList();
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services)
		{
			try
			{
				IServiceAdministration val = (IServiceAdministration)(object)((item is IServiceAdministration) ? item : null);
				if (val == null)
				{
					continue;
				}
				Type[] applicationTypes = val.GetApplicationTypes();
				Type[] array = applicationTypes;
				foreach (Type type in array)
				{
					if (!(type != null))
					{
						continue;
					}
					foreach (SPServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)item.Applications)
					{
						if (!(((object)item2).GetType() == type))
						{
							continue;
						}
						foreach (SPServiceInstance item3 in (SPPersistedObjectCollection<SPServiceInstance>)(object)item.Instances)
						{
							Type type2 = ((object)item3).GetType();
							if (!arrayList.Contains(type2))
							{
								arrayList.Add(type2);
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1630888825u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Farm Configuration Wizard (join farm): Failure occured while preparing to provision service instances required by service: {0}", new object[1] { ((object)item).ToString() });
			}
		}
		SPTimerService timerService = SPFarm.Local.TimerService;
		SPAdminConfigServicesJob val2 = new SPAdminConfigServicesJob("Initial Configuration Wizard Job", (SPService)(object)timerService, TargetMachine, (SPJobLockType)0);
		SPOneTimeSchedule schedule = new SPOneTimeSchedule(DateTime.Now);
		((SPJobDefinition)val2).Schedule = (SPSchedule)(object)schedule;
		string name = "Initial Farm Configuration (" + ((SPPersistedObject)TargetMachine).Name + ")";
		((SPPersistedObject)val2).Name = name;
		val2.bProvisionServiceApplications = false;
		val2.ServiceInstances = arrayList;
		val2.ResultObectId = ((SPPersistedObject)dataObject).Id;
		((SPPersistedObject)val2).Update();
		dataObject.JobId = ((SPPersistedObject)val2).Id;
		((SPPersistedObject)dataObject).Update();
		WaitForJobCompletion((SPJobDefinition)(object)val2);
	}

	private static void WaitForJobCompletion(SPJobDefinition job)
	{
		if (!((SPPersistedObject)(object)job != (SPPersistedObject)null))
		{
			return;
		}
		Guid id = ((SPPersistedObject)job).Id;
		SPSite site = SPContext.Current.Site;
		try
		{
			while (true)
			{
				job = (SPJobDefinition)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)site.WebApplication.JobDefinitions).GetValue<SPAdminConfigServicesJob>(id);
				if ((SPPersistedObject)(object)job != (SPPersistedObject)null && DateTime.Compare(job.LastRunTime, DateTime.MinValue) == 0)
				{
					Thread.Sleep(1000);
					continue;
				}
				break;
			}
		}
		finally
		{
			((IDisposable)site)?.Dispose();
		}
	}
}
