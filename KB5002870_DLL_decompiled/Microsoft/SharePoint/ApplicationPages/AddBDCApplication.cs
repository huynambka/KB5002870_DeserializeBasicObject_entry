using System;
using System.Globalization;
using System.ServiceModel;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AddBDCApplication : BDCBasePage
{
	protected HtmlInputFile applicationDefinitionFile;

	protected Button importButton;

	protected RadioButton modelRadioButton;

	protected RadioButton resourceRadioButton;

	protected CheckBox locCheckBox;

	protected CheckBox propsCheckBox;

	protected CheckBox permsCheckBox;

	protected Label LabelErrorMessage;

	protected TextBox TextBoxResourceSetting;

	private string checkBoxValidationScript;

	private string CheckBoxValidationScript
	{
		get
		{
			if (string.IsNullOrEmpty(checkBoxValidationScript))
			{
				checkBoxValidationScript = "\r\n\r\nfunction ValidateCheckBoxes()\r\n{\r\n    var resourceRadioButton = document.getElementById('" + resourceRadioButton.ClientID + "');\r\n    \r\n    if (resourceRadioButton.checked)\r\n    {\r\n        var locCheckBox = document.getElementById('" + locCheckBox.ClientID + "');\r\n        var propsCheckBox = document.getElementById('" + propsCheckBox.ClientID + "');\r\n        var permsCheckBox = document.getElementById('" + permsCheckBox.ClientID + "');\r\n        if (locCheckBox.checked || propsCheckBox.checked || permsCheckBox.checked)\r\n        {\r\n            return true;\r\n        }\r\n        else\r\n        {\r\n            alert(\"" + SPResource.GetString("BDC_SelectResourcesToImport", new object[0]) + "\");\r\n            return false;\r\n        }\r\n    }\r\n    else\r\n    {\r\n        return true;\r\n    }\r\n}\r\n                    ";
			}
			return checkBoxValidationScript;
		}
	}

	public override string PageToRedirectOnCancel => "BDCApplications.aspx?AppId=" + base.ServiceAppIdUrlKeyValue;

	public AddBDCApplication()
		: base(preventMultiPost: false)
	{
	}

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		try
		{
			if (!Page.IsPostBack)
			{
				if (string.IsNullOrEmpty(base.ServiceApplicationId))
				{
					LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("BDC_ServiceAppIdNotFound", new object[0]));
					EnableControls(enabled: false);
				}
				else if ((SPPersistedObject)(object)base.ServiceApplicationProxy == (SPPersistedObject)null)
				{
					LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ServiceAppNotFound", new object[0]), new object[1] { base.ServiceApplicationId }));
					EnableControls(enabled: false);
				}
				else if (base.AdminCatalog == null)
				{
					LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("BDC_ServiceAppNotFound", new object[0]));
					EnableControls(enabled: false);
				}
				else if (((AccessControlledMetadataObject)base.AdminCatalog).GetAccessControlList().AccessCheck((BdcRights)2))
				{
					base.DefaultControlName = importButton.UniqueID;
					SPPageContentManager.RegisterClientScriptBlock((Page)this, GetType(), "CheckBoxValidationScript", CheckBoxValidationScript);
					importButton.Attributes.Add("onclick", "return ValidateCheckBoxes();");
					base.OnLoad(args);
					applicationDefinitionFile.Focus();
				}
				else
				{
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				}
			}
		}
		catch (CommunicationException e)
		{
			BDCBasePage.LogException(e, "AddBDCApplication.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				BDCBasePage.LogException(ex, "AddBDCApplication.OnLoad");
				RedirectToErrorPage(ex.Message);
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Page.IsPostBack)
		{
			SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), "startup", "DisableResourceSettingSection(true);");
		}
	}

	private void EnableControls(bool enabled)
	{
		importButton.Enabled = enabled;
		modelRadioButton.Enabled = enabled;
		resourceRadioButton.Enabled = enabled;
		locCheckBox.Enabled = enabled;
		propsCheckBox.Enabled = enabled;
		permsCheckBox.Enabled = enabled;
	}

	public virtual void Import(object sender, EventArgs args)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (((AccessControlledMetadataObject)base.AdminCatalog).GetAccessControlList().AccessCheck((BdcRights)2))
			{
				if (BDCBasePage.ValidateFormDigest())
				{
					Page.Validate();
					if (Page.IsValid)
					{
						PackageContents val = (PackageContents)0;
						if (modelRadioButton.Checked)
						{
							val = (PackageContents)(val | 1);
						}
						if (locCheckBox.Checked)
						{
							val = (PackageContents)(val | 2);
						}
						if (propsCheckBox.Checked)
						{
							val = (PackageContents)(val | 8);
						}
						if (permsCheckBox.Checked)
						{
							val = (PackageContents)(val | 4);
						}
						string stringId = null;
						if (!string.IsNullOrEmpty(TextBoxResourceSetting.Text))
						{
							stringId = TextBoxResourceSetting.Text;
						}
						PackageImporter packageImporter = new PackageImporter(base.Request.Files[0].InputStream, val, base.SiteUrl, base.AdminCatalog, base.ServiceApplicationId, stringId);
						packageImporter.ImportIdentity = Thread.CurrentPrincipal;
						SPSite site = base.Web.Site;
						try
						{
							((LongRunningOperationJob)packageImporter).Start(site);
						}
						finally
						{
							((IDisposable)site)?.Dispose();
						}
						SPUtility.Redirect(((LongRunningOperationJob)packageImporter).StatusPageUrl, (SPRedirectFlags)64, Context);
					}
				}
				else
				{
					RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]), showRefreshLink: true);
				}
			}
			else
			{
				SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
			}
		}
		catch (CommunicationException e)
		{
			BDCBasePage.LogException(e, "AddBDCApplication.Import");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
	}

	protected void ValidateFile(object source, ServerValidateEventArgs args)
	{
		if (source == null || args == null)
		{
			return;
		}
		CustomValidator customValidator = (CustomValidator)source;
		HtmlInputFile htmlInputFile = (HtmlInputFile)customValidator.FindControl(customValidator.ControlToValidate);
		if (htmlInputFile.PostedFile != null && htmlInputFile.PostedFile.ContentLength > 0)
		{
			if (!IsLegalFileName(GetLeafName(htmlInputFile.PostedFile.FileName)))
			{
				args.IsValid = false;
			}
			else
			{
				args.IsValid = true;
			}
		}
		else
		{
			args.IsValid = false;
		}
	}

	private static string GetLeafName(string s)
	{
		int num = s.LastIndexOf('\\');
		if (num >= 0)
		{
			return s.Substring(num + 1);
		}
		return s;
	}

	private static bool IsLegalFileName(string name)
	{
		int num = -1;
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		for (int i = 0; i < name.Length; i++)
		{
			if (!SPUrlUtility.IsLegalCharInUrl(name[i]))
			{
				return false;
			}
			if (name[i] == '.')
			{
				if (i == 0 || i == name.Length - 1)
				{
					return false;
				}
				if (num != -1 && num == i - 1)
				{
					return false;
				}
				num = i;
			}
		}
		return true;
	}
}
