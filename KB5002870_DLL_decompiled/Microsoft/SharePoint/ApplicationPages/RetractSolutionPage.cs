using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RetractSolutionPage : SolutionPageBase
{
	protected Label LabelSolutionLocale;

	protected Label LabelDeploymentStatus;

	protected RadioButton RetractTimeNow;

	protected DropDownList ddlTargetWebApplication;

	protected DateTimeControl dtcTime;

	protected InputFormSection sectionTarget;

	protected InputFormControl ctlInputTarget;

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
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
		}
		DateTime dateTime;
		if (RetractTimeNow.Checked)
		{
			dateTime = DateTime.Now;
		}
		else
		{
			dateTime = dtcTime.SelectedDate;
			if (DateTime.Compare(dateTime, DateTime.Now) <= 0)
			{
				throw new ArgumentException(SPResource.GetString("SolutionDeploymentTimePast", new object[0]));
			}
		}
		CreateDeploymentJob(deploy: false, strSelectedWeb, globalInstall, dateTime, localDeployment: false);
		SPUtility.Redirect("/_admin/Solutions.aspx", (SPRedirectFlags)1, Context);
	}

	private void FillWebApplicationsDropDown()
	{
		ListItem listItem = new ListItem(SPHttpUtility.NoEncode(GetResource("jobdeployment_targetAll_text")), SPHttpUtility.NoEncode(GetResource("jobdeployment_targetAll_text")));
		listItem.Selected = false;
		ddlTargetWebApplication.Items.Add(listItem);
		foreach (SPWebApplication deployedWebApplication in base.CurrentLangPack.DeployedWebApplications)
		{
			ListItem listItem2 = new ListItem(SPHttpUtility.NoEncode((object)deployedWebApplication.GetResponseUri((SPUrlZone)0)), SPHttpUtility.NoEncode((object)((SPPersistedObject)deployedWebApplication).Id));
			listItem2.Selected = false;
			ddlTargetWebApplication.Items.Add(listItem2);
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
			LabelSolutionLocale.Text = SPHttpUtility.NoEncode(base.CurrentLangPack.LocaleId.ToString(NumberFormatInfo.InvariantInfo));
			string displayStatus = null;
			SolutionPageBase.GetDeploymentStatus(base.CurrentLangPack, base.Web, out displayStatus);
			LabelDeploymentStatus.Text = displayStatus;
			RetractTimeNow.Checked = true;
			SetDefaultTime(dtcTime);
			if (base.CurrentLangPack.GlobalDeployment)
			{
				ctlInputTarget.LabelText = SPHttpUtility.NoEncode(GetResource("retractSolution_target_global_Label"));
				ddlTargetWebApplication.Visible = false;
				sectionTarget.Description = SPHttpUtility.NoEncode(GetResource("retractSolution_target_global_description"));
			}
			else
			{
				ctlInputTarget.LabelText = SPHttpUtility.NoEncode(GetResource("retractSolution_target_webapp_Label"));
				FillWebApplicationsDropDown();
			}
		}
	}
}
