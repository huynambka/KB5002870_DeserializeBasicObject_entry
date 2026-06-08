using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DeploySettingsPage : ContentDeploymentPageBase
{
	protected RadioButton acceptJobSetRadioButton;

	protected RadioButton rejectJobSetRadioButton;

	protected DropDownList importSettingsDropDown;

	protected DropDownList exportSettingsDropDown;

	protected RadioButton encryptSetRadioButton;

	protected RadioButton exposeSetRadioButton;

	protected TextBox tempFilePath;

	protected TextBox reportCount;

	protected RadioButton enableSourceStatusCheck;

	protected RadioButton disableSourceStatusCheck;

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
		ULS.SendTraceTag(862616164u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeploySettingsPage.OnInit", null);
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadValues();
		}
	}

	protected void LoadValues()
	{
		ContentDeploymentConfiguration instance = ContentDeploymentConfiguration.GetInstance();
		LoadDeploySettings(instance);
	}

	protected void DeploySetOkButtonClick(object sender, EventArgs e)
	{
		ContentDeploymentConfiguration instance = ContentDeploymentConfiguration.GetInstance();
		SubmitValues(instance);
		((GlobalAdminPageBase)this).RedirectOnOK();
	}

	private void LoadDeploySettings(ContentDeploymentConfiguration settings)
	{
		if (settings.AcceptIncomingJobs)
		{
			acceptJobSetRadioButton.Checked = true;
		}
		else
		{
			rejectJobSetRadioButton.Checked = true;
		}
		PopulateServerDropDowns();
		importSettingsDropDown.SelectedValue = settings.ImportWebServer;
		exportSettingsDropDown.SelectedValue = settings.ExportWebServer;
		if (settings.RequiresSecureConnection)
		{
			encryptSetRadioButton.Checked = true;
		}
		else
		{
			exposeSetRadioButton.Checked = true;
		}
		tempFilePath.Text = settings.TemporaryFolderOrDefault;
		reportCount.Text = settings.DefaultReportsPerJob.ToString(CultureInfo.InvariantCulture);
		if (settings.EnableSourceStatusCheck)
		{
			enableSourceStatusCheck.Checked = true;
		}
		else
		{
			disableSourceStatusCheck.Checked = true;
		}
	}

	private void SubmitValues(ContentDeploymentConfiguration settings)
	{
		if (acceptJobSetRadioButton.Checked)
		{
			settings.AcceptIncomingJobs = true;
		}
		else
		{
			settings.AcceptIncomingJobs = false;
		}
		settings.ImportWebServer = importSettingsDropDown.SelectedValue;
		settings.ExportWebServer = exportSettingsDropDown.SelectedValue;
		if (encryptSetRadioButton.Checked)
		{
			settings.RequiresSecureConnection = true;
		}
		else
		{
			settings.RequiresSecureConnection = false;
		}
		settings.TemporaryFolder = tempFilePath.Text.Trim();
		settings.DefaultReportsPerJob = Convert.ToUInt32(reportCount.Text.Trim(), CultureInfo.InvariantCulture);
		if (enableSourceStatusCheck.Checked)
		{
			settings.EnableSourceStatusCheck = true;
		}
		else
		{
			settings.EnableSourceStatusCheck = false;
		}
		((SPPersistedObject)settings).Update();
	}

	private void PopulateServerDropDowns()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)SPFarm.Local.TimerService == (SPPersistedObject)null)
		{
			return;
		}
		foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances)
		{
			if ((SPPersistedObject)(object)item != (SPPersistedObject)null && (SPPersistedObject)(object)item.Server != (SPPersistedObject)null && (int)((SPPersistedObject)item).Status == 0 && !string.IsNullOrEmpty(((SPPersistedObject)item.Server).Name) && IsRunningAdminWebApp(item.Server))
			{
				importSettingsDropDown.Items.Add(((SPPersistedObject)item.Server).Name);
				exportSettingsDropDown.Items.Add(((SPPersistedObject)item.Server).Name);
			}
		}
	}

	private static bool IsRunningAdminWebApp(SPServer server)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		bool result = false;
		if ((SPPersistedObject)(object)server != (SPPersistedObject)null)
		{
			Guid id = ((SPPersistedObject)SPWebService.AdministrationService).Id;
			SPServiceInstance val = null;
			foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances)
			{
				if ((SPPersistedObject)(object)item.Service != (SPPersistedObject)null && ((SPPersistedObject)item.Service).Id == id)
				{
					val = item;
					break;
				}
			}
			result = (SPPersistedObject)(object)val != (SPPersistedObject)null && (int)((SPPersistedObject)val).Status == 0;
		}
		return result;
	}
}
