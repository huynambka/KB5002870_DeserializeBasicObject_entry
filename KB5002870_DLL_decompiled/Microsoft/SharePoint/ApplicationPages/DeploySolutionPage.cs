using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DeploySolutionPage : SolutionPageBase
{
	protected Label LabelSolutionName;

	protected Label LabelSolutionLocale;

	protected Label LabelDeploymentLocations;

	protected Label LabelDeploymentStatus;

	protected Label LabelGlobalAssemblyWarning;

	protected Label LabelCasPolicyWarning;

	protected RadioButton radDeployTimeNow;

	protected DropDownList ddlTargetWebApplication;

	protected Label LabelWppackDllTarget;

	protected Label LabelWppackGacWarning;

	protected RadioButton radWppackDllTargetBin;

	protected RadioButton radWppackDllTargetGac;

	protected DateTimeControl dtcTime;

	protected InputFormSection sectionTarget;

	protected InputFormControl ctlInputTarget;

	protected InputFormControl ctlWppackTarget;

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		bool localDeployment = false;
		if (!base.IsValid)
		{
			return;
		}
		bool globalInstall = false;
		string strSelectedWeb = string.Empty;
		if (base.CurrentLangPack.GlobalDeployment)
		{
			globalInstall = true;
		}
		else
		{
			strSelectedWeb = ddlTargetWebApplication.SelectedItem.Value;
			if (base.CurrentLangPack.IsWebPartPackage)
			{
				globalInstall = radWppackDllTargetGac.Checked;
			}
		}
		DateTime dateTime;
		if (radDeployTimeNow.Checked)
		{
			dateTime = DateTime.Now;
			if ((int)SPServer.LocalServerRole == 3 || (int)SPServer.LocalServerRole == 4 || ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances).Count == 1)
			{
				localDeployment = true;
			}
		}
		else
		{
			dateTime = dtcTime.SelectedDate;
			if (DateTime.Compare(dateTime, DateTime.Now) <= 0)
			{
				throw new ArgumentException(SPResource.GetString("SolutionDeploymentTimePast", new object[0]));
			}
		}
		if (!CreateDeploymentJob(deploy: true, strSelectedWeb, globalInstall, dateTime, localDeployment))
		{
			SPUtility.Redirect("/_admin/Solutions.aspx", (SPRedirectFlags)1, Context);
		}
	}

	private void FillWebApplicationsDropDown()
	{
		bool flag = !base.CurrentLangPack.Deployed;
		if (flag)
		{
			ListItem listItem = new ListItem(SPHttpUtility.NoEncode(GetResource("jobdeployment_targetAll_text")), SPHttpUtility.NoEncode(GetResource("jobdeployment_targetAll_text")));
			listItem.Selected = false;
			ddlTargetWebApplication.Items.Add(listItem);
		}
		SPWebService contentService = SPWebService.ContentService;
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
		{
			if (SPSolution.IsWebApplicationReady(item) && (flag || !base.CurrentLangPack.IsDeployedToWebApplication(((SPPersistedObject)item).Id)))
			{
				ListItem listItem2 = new ListItem(SPHttpUtility.NoEncode((object)item.GetResponseUri((SPUrlZone)0)), SPHttpUtility.NoEncode((object)((SPPersistedObject)item).Id));
				listItem2.Selected = false;
				ddlTargetWebApplication.Items.Add(listItem2);
			}
		}
		SPWebService administrationService = SPWebService.AdministrationService;
		foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)administrationService.WebApplications)
		{
			if (SPSolution.IsWebApplicationReady(item2) && (flag || !base.CurrentLangPack.IsDeployedToWebApplication(((SPPersistedObject)item2).Id)))
			{
				ListItem listItem3 = new ListItem(SPHttpUtility.NoEncode((object)item2.GetResponseUri((SPUrlZone)0)), SPHttpUtility.NoEncode((object)((SPPersistedObject)item2).Id));
				listItem3.Selected = false;
				ddlTargetWebApplication.Items.Add(listItem3);
			}
		}
		if (ddlTargetWebApplication.Items.Count > 0)
		{
			ddlTargetWebApplication.Items[0].Selected = true;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SetDateTimeSettings(dtcTime);
		if (!base.IsPostBack)
		{
			LabelSolutionName.Text = SPHttpUtility.HtmlEncode(base.CurrentSolution.Name);
			LabelSolutionLocale.Text = base.CurrentLangPack.LocaleId.ToString(NumberFormatInfo.InvariantInfo);
			LabelDeploymentLocations.Text = SPHttpUtility.HtmlEncode(base.DeploymentLocations);
			string displayStatus = null;
			SolutionPageBase.GetDeploymentStatus(base.CurrentLangPack, base.Web, out displayStatus);
			LabelDeploymentStatus.Text = displayStatus;
			radDeployTimeNow.Checked = true;
			SetDefaultTime(dtcTime);
			LabelGlobalAssemblyWarning.Visible = base.CurrentLangPack.ContainsGlobalAssembly;
			LabelCasPolicyWarning.Visible = base.CurrentLangPack.ContainsCasPolicy;
			if (base.CurrentLangPack.GlobalDeployment)
			{
				ctlInputTarget.LabelText = SPHttpUtility.NoEncode(GetResource("deploySolution_target_global_Label"));
				ddlTargetWebApplication.Visible = false;
				sectionTarget.Description = SPHttpUtility.NoEncode(GetResource("deploySolution_target_global_description"));
			}
			else
			{
				ctlInputTarget.LabelText = SPHttpUtility.NoEncode(GetResource("deploySolution_target_webapp_Label"));
				FillWebApplicationsDropDown();
			}
			if (base.CurrentLangPack.IsWebPartPackage)
			{
				SetWppackTargetOptions(show: true);
			}
			else
			{
				SetWppackTargetOptions(show: false);
			}
		}
	}

	private void SetWppackTargetOptions(bool show)
	{
		LabelWppackDllTarget.Visible = show;
		radWppackDllTargetBin.Visible = show;
		radWppackDllTargetGac.Visible = show;
		LabelWppackGacWarning.Visible = show;
		if (show)
		{
			LabelGlobalAssemblyWarning.Visible = false;
			LabelCasPolicyWarning.Visible = false;
			if (base.CurrentLangPack.LocaleId == 0)
			{
				radWppackDllTargetBin.Checked = true;
				return;
			}
			radWppackDllTargetBin.Visible = false;
			radWppackDllTargetGac.Checked = true;
		}
	}
}
