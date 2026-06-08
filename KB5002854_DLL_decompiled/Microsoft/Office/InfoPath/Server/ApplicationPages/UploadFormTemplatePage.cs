using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class UploadFormTemplatePage : AdminPageBase
{
	private enum UploadPageMode
	{
		Upload,
		Verify,
		UploadDone
	}

	private delegate void HandleFile(string sourceName);

	private InputFormSection _uploadSection;

	private HtmlInputFile _textFileName;

	private InputFormSection _upgradeSection;

	private Label _labelMessage;

	private Label _labelErrorMessage;

	private System.Web.UI.WebControls.CheckBox _upgradeChoice;

	private RadioButtonList _upgradeTypeChoice;

	private InputFormSection _deploymentReportSection;

	private Label _successFailureLabel;

	private Label _errorsAndWarningsLabel;

	private InputFormSection _deploymentDetailsSection;

	private Panel _converterLogVisualizerPanel;

	private InputFormSection _uploadDoneReportSection;

	private Label _uploadStatusLabel;

	private ButtonSection _uploadButtons;

	private ButtonSection _verifyButtons;

	private ButtonSection _doneButtons;

	protected override bool RequireMachineAdminRights => true;

	protected override string HelpOverrideKey => "IFSUploadFormTemplateHelp";

	protected InputFormSection UploadSection
	{
		get
		{
			return _uploadSection;
		}
		set
		{
			_uploadSection = value;
		}
	}

	protected HtmlInputFile TextFileName
	{
		get
		{
			return _textFileName;
		}
		set
		{
			_textFileName = value;
		}
	}

	protected InputFormSection UpgradeSection
	{
		get
		{
			return _upgradeSection;
		}
		set
		{
			_upgradeSection = value;
		}
	}

	protected Label LabelMessage
	{
		get
		{
			return _labelMessage;
		}
		set
		{
			_labelMessage = value;
		}
	}

	protected Label LabelErrorMessage
	{
		get
		{
			return _labelErrorMessage;
		}
		set
		{
			_labelErrorMessage = value;
		}
	}

	protected System.Web.UI.WebControls.CheckBox UpgradeChoice
	{
		get
		{
			return _upgradeChoice;
		}
		set
		{
			_upgradeChoice = value;
		}
	}

	protected RadioButtonList UpgradeTypeChoice
	{
		get
		{
			return _upgradeTypeChoice;
		}
		set
		{
			_upgradeTypeChoice = value;
		}
	}

	protected InputFormSection DeploymentReportSection
	{
		get
		{
			return _deploymentReportSection;
		}
		set
		{
			_deploymentReportSection = value;
		}
	}

	protected Label SuccessFailureLabel
	{
		get
		{
			return _successFailureLabel;
		}
		set
		{
			_successFailureLabel = value;
		}
	}

	protected Label ErrorsAndWarningsLabel
	{
		get
		{
			return _errorsAndWarningsLabel;
		}
		set
		{
			_errorsAndWarningsLabel = value;
		}
	}

	protected InputFormSection DeploymentDetailsSection
	{
		get
		{
			return _deploymentDetailsSection;
		}
		set
		{
			_deploymentDetailsSection = value;
		}
	}

	protected Panel ConverterLogVisualizerPanel
	{
		get
		{
			return _converterLogVisualizerPanel;
		}
		set
		{
			_converterLogVisualizerPanel = value;
		}
	}

	protected InputFormSection UploadDoneReportSection
	{
		get
		{
			return _uploadDoneReportSection;
		}
		set
		{
			_uploadDoneReportSection = value;
		}
	}

	protected Label UploadStatusLabel
	{
		get
		{
			return _uploadStatusLabel;
		}
		set
		{
			_uploadStatusLabel = value;
		}
	}

	protected ButtonSection UploadButtons
	{
		get
		{
			return _uploadButtons;
		}
		set
		{
			_uploadButtons = value;
		}
	}

	protected ButtonSection VerifyButtons
	{
		get
		{
			return _verifyButtons;
		}
		set
		{
			_verifyButtons = value;
		}
	}

	protected ButtonSection DoneButtons
	{
		get
		{
			return _doneButtons;
		}
		set
		{
			_doneButtons = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			UpgradeChoice.Checked = true;
			UpgradeTypeChoice.SelectedIndex = 0;
			if (string.Equals(((Page)(object)this).Request.QueryString["Success"], "T", StringComparison.OrdinalIgnoreCase))
			{
				SetVisibilityMode(UploadPageMode.UploadDone);
			}
			else
			{
				SetVisibilityMode(UploadPageMode.Upload);
			}
		}
	}

	protected void UpgradeChoiceChanged(object sender, EventArgs e)
	{
		bool enabled = UpgradeChoice.Checked;
		UpgradeTypeChoice.Enabled = enabled;
	}

	protected void ButtonOkClick(object sender, EventArgs e)
	{
		using (new GlobalStorageSingleContext())
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCLICKUPLOAD);
			bool upgradeFormTemplate = false;
			bool succeeded = true;
			if (!((Page)(object)this).IsValid)
			{
				return;
			}
			FormsService formService = FormsService.GetLocal();
			HandleFiles(delegate(string sourceName)
			{
				SolutionInformation solutionInformation = null;
				try
				{
					solutionInformation = FormTemplate.GetSolutionInformation(sourceName);
				}
				catch (InfoPathException)
				{
					ConverterLog converterLog = new ConverterLog();
					converterLog.Add(ConverterLogId.AdminOMErrorCorruptXsnNoThrow, ConverterLogLocation.NoInformation());
					converterLog.FilterForWebUI();
					ShowConverterLog(converterLog);
					succeeded = false;
					return;
				}
				FormTemplate formTemplate = null;
				if (UpgradeChoice.Checked)
				{
					formTemplate = formService.FormTemplates.Item(solutionInformation.Name.ToString());
					if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
					{
						upgradeFormTemplate = true;
					}
				}
				if (!upgradeFormTemplate)
				{
					if (!formService.FormTemplates.TryAdd(sourceName, out var converterLog2))
					{
						converterLog2.FilterForWebUI();
						ShowConverterLog(converterLog2);
						succeeded = false;
					}
					return;
				}
				FormTemplateCollection.UpgradeType upgradeType = FormTemplateCollection.UpgradeType.Gradual;
				upgradeType = ((UpgradeTypeChoice.SelectedIndex != 0) ? FormTemplateCollection.UpgradeType.Overwrite : FormTemplateCollection.UpgradeType.Gradual);
				try
				{
					formService.FormTemplates.UpgradeFormTemplate(sourceName, upgradeType);
				}
				catch (ConverterException ex2)
				{
					ConverterLog converterLog3 = ex2.ConverterLog;
					ShowConverterLog(converterLog3);
					succeeded = false;
				}
				catch (InfoPathLocalizedException ex3)
				{
					ConverterLog converterLog4 = new ConverterLog { 
					{
						ConverterLogId.ConverterUnhandledExceptionWithDetailsNoThrow,
						ConverterLogLocation.NoInformation(),
						ex3.Message
					} };
					ShowConverterLog(converterLog4);
					succeeded = false;
				}
			});
			if (succeeded)
			{
				SPUtility.Redirect(upgradeFormTemplate ? "/_admin/UploadFormTemplate.aspx?Success=T&Upgrade=T" : "/_admin/UploadFormTemplate.aspx?Success=T", (SPRedirectFlags)17, ((Control)(object)this).Context);
			}
		}
	}

	protected void ButtonVerifyClick(object server, EventArgs e)
	{
		using (new GlobalStorageSingleContext())
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSVERIFYCLICK);
			if (!((Page)(object)this).IsValid)
			{
				return;
			}
			HandleFiles(delegate(string sourceName)
			{
				ConverterLog converterLog;
				using (ThreadCultureManager.PreserveCurrent())
				{
					FormTemplateCollection.VerifyFormTemplateInternal(sourceName, out converterLog);
				}
				converterLog.FilterForWebUI();
				if (converterLog.Failed())
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSVERIFYFAILURE);
				}
				else if (converterLog.Count == 0)
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSVERIFYSUCCESS);
				}
				else
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSVERIFYSUCCESSWITHWARNINGS);
				}
				ShowConverterLog(converterLog);
			});
		}
	}

	private void ShowConverterLog(ConverterLog converterLog)
	{
		DeploymentReportSection.Description = (converterLog.Failed() ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.VerifyPageActivationReportFailureSectionDetailsAdmin) : InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.VerifyPageActivationReportSuccessSectionDetailsAdmin));
		ConverterLogVisualizer converterLogVisualizer = new ConverterLogVisualizer(converterLog);
		converterLogVisualizer.ID = "Errors";
		converterLogVisualizer.Visualize(ConverterLogVisualizer.Mode.Admin, DeploymentDetailsSection, ConverterLogVisualizerPanel, SuccessFailureLabel, ErrorsAndWarningsLabel);
		SetVisibilityMode(UploadPageMode.Verify);
	}

	protected void ButtonVerifyOkClick(object server, EventArgs e)
	{
		if (((Page)(object)this).IsValid)
		{
			SetVisibilityMode(UploadPageMode.Upload);
		}
	}

	protected void DoneButtonOkClick(object server, EventArgs e)
	{
		HandleFinish();
	}

	private void HandleFiles(HandleFile fileHandler)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		HttpFileCollection files = ((Control)(object)this).Context.Request.Files;
		if (files.Count == 0)
		{
			AdminPageBase.ReportError(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminPagesErrorNoFilesToUpload));
		}
		if (files.Count > 0)
		{
			for (int i = 0; i < files.Count; i++)
			{
				HttpPostedFile httpPostedFile = files[i];
				if (httpPostedFile.ContentLength <= 0)
				{
					continue;
				}
				byte[] buffer = new byte[httpPostedFile.ContentLength];
				int num = httpPostedFile.InputStream.Read(buffer, 0, httpPostedFile.ContentLength);
				if (num != httpPostedFile.ContentLength)
				{
					throw new SPException(SPResource.GetString("CouldNotUploadFile", new object[1] { httpPostedFile.FileName }));
				}
				using (TemporaryFolder temporaryFolder = TemporaryFolder.Create())
				{
					string fileName = Path.GetFileName(httpPostedFile.FileName);
					string text = Path.Combine(temporaryFolder.Location, fileName);
					using (FileStream output = new FileStream(text, FileMode.Create))
					{
						StreamUtils.CopyBinaryStream(new MemoryStream(buffer), output);
					}
					fileHandler(text);
				}
				flag = false;
			}
		}
		if (flag)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminPagesErrorNoFilesToUpload);
		}
	}

	private void SetVisibilityMode(UploadPageMode mode)
	{
		switch (mode)
		{
		case UploadPageMode.Upload:
			((Control)(object)UploadSection).Visible = true;
			((Control)(object)UpgradeSection).Visible = true;
			((Control)(object)DeploymentReportSection).Visible = false;
			((Control)(object)DeploymentDetailsSection).Visible = false;
			((Control)(object)UploadButtons).Visible = true;
			((Control)(object)VerifyButtons).Visible = false;
			((Control)(object)UploadDoneReportSection).Visible = false;
			((Control)(object)DoneButtons).Visible = false;
			break;
		case UploadPageMode.Verify:
			((Control)(object)UploadSection).Visible = false;
			((Control)(object)UpgradeSection).Visible = false;
			((Control)(object)DeploymentReportSection).Visible = true;
			((Control)(object)UploadButtons).Visible = false;
			((Control)(object)VerifyButtons).Visible = true;
			((Control)(object)UploadDoneReportSection).Visible = false;
			((Control)(object)DoneButtons).Visible = false;
			break;
		case UploadPageMode.UploadDone:
			((Control)(object)UploadSection).Visible = false;
			((Control)(object)UpgradeSection).Visible = false;
			((Control)(object)DeploymentReportSection).Visible = false;
			((Control)(object)DeploymentDetailsSection).Visible = false;
			((Control)(object)UploadButtons).Visible = false;
			((Control)(object)VerifyButtons).Visible = false;
			((Control)(object)UploadDoneReportSection).Visible = true;
			if (string.Equals(((Page)(object)this).Request.QueryString["Upgrade"], "T", StringComparison.OrdinalIgnoreCase))
			{
				if (!FormTemplateCollection.UseLocalDeployment(FormTemplateCollection.DeploymentOperation.Upgrade) && !FormTemplateCollection.IsAdminServiceRunningOnLocalBox())
				{
					UploadStatusLabel.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMWarningUpgradeNoAdminService));
				}
				else
				{
					UploadStatusLabel.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.UploadFormPageUpgradeSuccess));
				}
			}
			else if (!FormTemplateCollection.UseLocalDeployment(FormTemplateCollection.DeploymentOperation.Upload) && !FormTemplateCollection.IsAdminServiceRunningOnLocalBox())
			{
				UploadStatusLabel.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMWarningUpgradeNoAdminService));
			}
			else
			{
				UploadStatusLabel.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMUploadFormSuccessDetails));
			}
			((Control)(object)DoneButtons).Visible = true;
			break;
		}
	}
}
