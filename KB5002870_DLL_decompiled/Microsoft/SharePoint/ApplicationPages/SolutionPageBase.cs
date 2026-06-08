using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.ServiceProcess;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SolutionPageBase : GlobalAdminPageBase
{
	private SPSolution m_solution;

	private SPSolutionLanguagePack m_langpack;

	protected override string[] RequiredPageParameters => new string[1] { "ItemName" };

	protected override string PageToRedirectOnMissingPageParameter => "/_admin/Solutions.aspx";

	public override string PageToRedirectOnCancel => "/_admin/Solutions.aspx";

	protected SPSolution CurrentSolution
	{
		get
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)(object)m_solution == (SPPersistedObject)null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, "ItemName");
				m_solution = ((SPPersistedObjectCollection<SPSolution>)(object)SPFarm.Local.Solutions)[value];
				if ((SPPersistedObject)(object)m_solution == (SPPersistedObject)null)
				{
					throw new SPException(SPResource.GetString("SolutionNotInStore", new object[1] { value }));
				}
			}
			return m_solution;
		}
	}

	protected DateTime DefaultDeploymentTime
	{
		get
		{
			DateTime now = DateTime.Now;
			int minute = now.Minute;
			int num = 60 - minute;
			if (num < 15)
			{
				num += 60;
			}
			return now.AddMinutes(num);
		}
	}

	protected SPSolutionLanguagePack CurrentLangPack
	{
		get
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)(object)m_langpack == (SPPersistedObject)null)
			{
				string text = SPRequestParameterUtility.GetValue<string>(base.Request, "Lcid");
				if (text == null || text.Length == 0)
				{
					text = "0";
				}
				m_langpack = ((SPPersistedObjectCollection<SPSolutionLanguagePack>)(object)CurrentSolution.LanguagePacks)[text];
				if ((SPPersistedObject)(object)m_langpack == (SPPersistedObject)null)
				{
					throw new SPException(SPResource.GetString("SolutionLangPackNotFound", new object[1] { text }));
				}
			}
			return m_langpack;
		}
	}

	protected string SolutionType
	{
		get
		{
			string text = CurrentLangPack.LocaleId.ToString(NumberFormatInfo.InvariantInfo);
			if (CurrentLangPack.LocaleId == 0)
			{
				if (CurrentSolution.IsWebPartPackage)
				{
					return GetResource("SolutionWebpartPackage");
				}
				return GetResource("SolutionCoreSolution");
			}
			return GetResource("SolutionLangPack") + "(" + text + ")";
		}
	}

	protected string DeploymentLocations
	{
		get
		{
			string text = string.Empty;
			if (!CurrentLangPack.Deployed)
			{
				text = GetResource("SolutionDeploymentNone");
			}
			else if (CurrentLangPack.IsWebPartPackage || CurrentLangPack.ContainsWebApplicationResource)
			{
				int num = 0;
				int count = ((SPPersistedObjectCollection<DeploymentConfig>)(object)CurrentLangPack.DeploymentConfigs).Count;
				foreach (DeploymentConfig item in (SPPersistedObjectCollection<DeploymentConfig>)(object)CurrentLangPack.DeploymentConfigs)
				{
					Guid guid = new Guid(((SPPersistedObject)item).Name);
					SPPersistedObject obj = SPFarm.Local.GetObject(guid);
					SPWebApplication val = (SPWebApplication)(object)((obj is SPWebApplication) ? obj : null);
					if (!((SPPersistedObject)(object)val == (SPPersistedObject)null) && item.DeployedToWebApplication(guid))
					{
						num++;
						text += val.GetResponseUri((SPUrlZone)0).ToString();
						if (CurrentLangPack.IsWebPartPackage)
						{
							text = ((!item.GlobalInstall) ? (text + " (bin)") : (text + " (global)"));
						}
						if (num != count)
						{
							text += "; ";
						}
					}
				}
			}
			else
			{
				text = GetResource("SolutionDeploymentGlobal");
			}
			return text;
		}
	}

	internal static string GetDeploymentStatus(SPSolutionLanguagePack langpack, SPWeb web, out string displayStatus)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		bool flag = false;
		displayStatus = string.Empty;
		string empty2 = string.Empty;
		SPSolutionDeploymentJobDefinition val = SPSolutionDeploymentJobDefinition.RetrieveJob(((SPPersistedObject)langpack).Parent.Name, langpack.SolutionId, langpack.LocaleId, SPFarm.Local);
		_ = langpack.LastOperationResult;
		SPRunningJobStatus val2 = (SPRunningJobStatus)0;
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			val2 = val.JobStatus;
			if ((int)val2 == 3)
			{
				empty = AdminUtil.GetResource("solution_Error");
				flag = true;
				empty2 = empty;
			}
			else
			{
				empty = (((int)val.DeploymentType != 1) ? AdminUtil.GetResource("solution_Deploying") : AdminUtil.GetResource("solution_Retracting"));
				empty2 = empty;
				if ((int)val2 == 0)
				{
					string text = SPUtility.FormatDate(web, ((SPOneTimeSchedule)((SPJobDefinition)val).Schedule).Time.ToUniversalTime(), (SPDateFormat)0);
					empty2 += AdminUtil.GetResource("solution_DeploymentScheduledAt", text);
				}
			}
		}
		else
		{
			if (!SPSolution.IsOperationResultError(langpack.LastOperationResult))
			{
				empty = ((!langpack.Deployed) ? AdminUtil.GetResource("solutionStatus_NotDeployed") : AdminUtil.GetResource("solutionStatus_Deployed"));
			}
			else
			{
				empty = AdminUtil.GetResource("solution_Error");
				flag = true;
			}
			empty2 = empty;
		}
		displayStatus = SPHttpUtility.HtmlEncode(empty2);
		if (flag)
		{
			displayStatus = "<font color=\"red\">" + displayStatus + "</font>";
		}
		return empty;
	}

	protected string LinkToLanguagePack(SPSolutionLanguagePack lp)
	{
		string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/SolutionStatus.aspx", "ItemName", ((SPPersistedObject)lp).Parent.Name);
		return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Lcid", lp.LocaleId.ToString(NumberFormatInfo.InvariantInfo));
	}

	protected bool CreateDeploymentJob(bool deploy, string strSelectedWeb, bool globalInstall, DateTime dt, bool localDeployment)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Invalid comparison between Unknown and I4
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		Collection<SPWebApplication> collection = new Collection<SPWebApplication>();
		if (!globalInstall || CurrentLangPack.IsWebPartPackage)
		{
			if (string.Equals(strSelectedWeb, GetResource("jobdeployment_targetAll_text")))
			{
				SPWebService contentService = SPWebService.ContentService;
				foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
				{
					if (SPSolution.IsWebApplicationReady(item))
					{
						collection.Add(item);
					}
				}
			}
			else
			{
				Guid guid = new Guid(strSelectedWeb);
				SPWebApplication val = (SPWebApplication)SPFarm.Local.GetObject(guid);
				if ((SPPersistedObject)(object)val != (SPPersistedObject)null && SPSolution.IsWebApplicationReady(val))
				{
					collection.Add(val);
				}
			}
		}
		if (deploy)
		{
			if (collection.Count > 0)
			{
				if (localDeployment)
				{
					CurrentLangPack.DeployLocal(globalInstall, collection, false);
				}
				else
				{
					CurrentLangPack.Deploy(dt, globalInstall, collection, false);
				}
			}
			else if (localDeployment)
			{
				CurrentLangPack.DeployLocal(globalInstall, false);
			}
			else
			{
				CurrentLangPack.Deploy(dt, globalInstall, false);
			}
		}
		else if (collection.Count > 0)
		{
			CurrentLangPack.Retract(dt, collection);
		}
		else
		{
			CurrentLangPack.Retract(dt);
		}
		if (localDeployment)
		{
			if ((int)CurrentLangPack.DeploymentServerType != 2 && CurrentLangPack.ResetWebServer)
			{
				SPUtility.Redirect("/_admin/Solutions.aspx", (SPRedirectFlags)33, Context);
				result = true;
				Context.Response.Flush();
				if (collection != null)
				{
					SPSolutionDeploymentJobDefinition.RecycleWebApplications(collection);
				}
				else
				{
					SPSolutionDeploymentJobDefinition.RecycleWebServices();
				}
			}
		}
		else if (!AdministrationServiceIsRunning())
		{
			throw new SPException(SPResource.GetString("SolutionTimerJobRequiresAdminSvc", new object[0]));
		}
		return result;
	}

	protected void SetDateTimeSettings(DateTimeControl dtcDateTime)
	{
		dtcDateTime.LocaleId = (int)base.Web.RegionalSettings.LocaleId;
		dtcDateTime.UseTimeZoneAdjustment = false;
		dtcDateTime.HijriAdjustment = base.Web.RegionalSettings.AdjustHijriDays;
		dtcDateTime.HoursMode24 = base.Web.RegionalSettings.Time24;
		dtcDateTime.FirstDayOfWeek = (int)base.Web.RegionalSettings.FirstDayOfWeek;
		dtcDateTime.FirstWeekOfYear = base.Web.RegionalSettings.FirstWeekOfYear;
		dtcDateTime.ShowWeekNumber = base.Web.RegionalSettings.ShowWeeks;
		dtcDateTime.Calendar = (SPCalendarType)base.Web.RegionalSettings.CalendarType;
	}

	protected void SetDefaultTime(DateTimeControl dtcDateTime)
	{
		dtcDateTime.MaxDate = DateTime.Now.AddMonths(1);
		dtcDateTime.MinDate = DateTime.Now;
		dtcDateTime.SelectedDate = DefaultDeploymentTime;
	}

	private static bool AdministrationServiceIsRunning()
	{
		using ServiceController serviceController = new ServiceController("SPAdminV4");
		return serviceController.Status == ServiceControllerStatus.Running;
	}
}
