using System;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class ExportBDCApplication : BDCBasePage
{
	protected Button exportButton;

	protected RadioButton modelRadioButton;

	protected RadioButton resourceRadioButton;

	protected CheckBox locCheckBox;

	protected CheckBox propsCheckBox;

	protected CheckBox permsCheckBox;

	protected CheckBox proxiesCheckBox;

	protected TextBox TextBoxResourceSetting;

	protected HtmlInputButton BtnExportCancel;

	private string checkBoxValidationScript;

	private Model model;

	private string CheckBoxValidationScript
	{
		get
		{
			if (string.IsNullOrEmpty(checkBoxValidationScript))
			{
				checkBoxValidationScript = "\r\n\r\nfunction Export()\r\n{\r\n    var theForm = document.forms[0];\r\n    if (theForm != null)\r\n    {        \r\n        theForm.submit();    \r\n    }\t\r\n}\r\n\r\nfunction ValidateCheckBoxes()\r\n{\r\n    var resourceRadioButton = document.getElementById('" + resourceRadioButton.ClientID + "');\r\n    \r\n    if (resourceRadioButton.checked)\r\n    {\r\n        var locCheckBox = document.getElementById('" + locCheckBox.ClientID + "');\r\n        var propsCheckBox = document.getElementById('" + propsCheckBox.ClientID + "');\r\n        var permsCheckBox = document.getElementById('" + permsCheckBox.ClientID + "');\r\n        var proxiesCheckBox = document.getElementById('" + proxiesCheckBox.ClientID + "');\r\n        if (locCheckBox.checked || propsCheckBox.checked || permsCheckBox.checked || proxiesCheckBox.checked)\r\n        {\r\n           Export();\r\n           return true;\r\n        }\r\n        else\r\n        {\r\n            alert('" + SPResource.GetString("BDC_SelectResourcesToExport", new object[0]) + "');\r\n            return false;\r\n        }\r\n    }\r\n    else\r\n    {\r\n        Export();\r\n        return true;\r\n    }\r\n}\r\n                    ";
			}
			return checkBoxValidationScript;
		}
	}

	private Model Model
	{
		get
		{
			if (model == null)
			{
				if (base.AdminCatalog == null)
				{
					return null;
				}
				model = base.AdminCatalog.GetModel(base.ModelName);
			}
			return model;
		}
	}

	public ExportBDCApplication()
		: base(preventMultiPost: false)
	{
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_00f7: Expected O, but got Unknown
		//IL_0111: Expected O, but got Unknown
		try
		{
			if (((AccessControlledMetadataObject)Model).GetAccessControlList().AccessCheck((BdcRights)2))
			{
				if (!((Control)(object)this).Page.IsPostBack)
				{
					base.DefaultControlName = exportButton.UniqueID;
					SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "CheckBoxValidationScript", CheckBoxValidationScript);
					exportButton.Attributes.Add("onclick", "return ValidateCheckBoxes();");
					base.AlternatePageToRedirectOnCancel = "TA_BDCApplications.aspx" + base.ServiceAppIdUrlKeyValue;
					BtnExportCancel.Attributes.Add("onclick", SPHttpUtility.NoEncode("window.location='" + SPHttpUtility.EcmaScriptStringLiteralEncode(((UnsecuredLayoutsPageBase)this).PageToRedirectOnCancel) + "' "));
					BtnExportCancel.Attributes.Add("accesskey", SPHttpUtility.HtmlEncode(SPResource.GetString("CancelButtonAccessKey", new object[0])));
				}
				else
				{
					Export();
				}
			}
			else
			{
				SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
			}
		}
		catch (InvalidMetadataObjectException ex)
		{
			InvalidMetadataObjectException ex2 = ex;
			BDCBasePage.LogException((Exception)(object)ex2, "ExportBDCApplication.OnLoad");
			RedirectToErrorPage(((Exception)(object)ex2).Message);
		}
		catch (MetadataObjectNotFoundException ex3)
		{
			MetadataObjectNotFoundException e = ex3;
			BDCBasePage.LogException((Exception)(object)e, "ExportBDCApplication.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_LobSystemNotFound", new object[0]));
		}
		catch (CommunicationException e2)
		{
			BDCBasePage.LogException(e2, "ExportBDCApplication.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
		catch (Exception ex4)
		{
			if (ex4 is ThreadAbortException)
			{
				return;
			}
			BDCBasePage.LogException(ex4, "ExportBDCApplication.OnLoad");
			RedirectToErrorPage(ex4.Message);
		}
		base.OnLoad(args);
	}

	private void Export()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (BDCBasePage.ValidateFormDigest())
			{
				((Control)(object)this).Page.Validate();
				if (((Control)(object)this).Page.IsValid)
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
					if (proxiesCheckBox.Checked)
					{
						val = (PackageContents)(val | 0x10);
					}
					((Page)(object)this).Response.ClearHeaders();
					((Page)(object)this).Response.ClearContent();
					string text = SPHttpUtility.UrlEncodeFilenameForHttpHeader(((MetadataObject)Model).Name);
					text = (((val & 1) != 1) ? (text + ".bdcr") : (text + ".bdcm"));
					((Page)(object)this).Response.AddHeader("Content-Disposition", "attachment; filename=" + text);
					((Page)(object)this).Response.ContentType = "text/xml";
					string text2 = null;
					if (!string.IsNullOrEmpty(TextBoxResourceSetting.Text))
					{
						text2 = TextBoxResourceSetting.Text;
					}
					base.AdminCatalog.ExportPackage(base.ModelName, ((Page)(object)this).Response.OutputStream, Encoding.Unicode, val, text2);
					((Page)(object)this).Response.Flush();
					((Page)(object)this).Response.End();
				}
			}
			else
			{
				RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]), showRefreshLink: true);
			}
		}
		catch (CommunicationException e)
		{
			BDCBasePage.LogException(e, "ExportBDCApplication.Export");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
	}
}
