using System;
using System.Drawing;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal.Xml;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DeployPathPage : ContentDeploymentPageBase
{
	public enum PageMode
	{
		Create,
		Edit
	}

	protected const string DeployManagePage = "/_admin/Deployment.aspx";

	internal const string RootSiteUrl = "/";

	private const string BasicAuthType = "Basic";

	private const string WindowsAuthType = "NTLM";

	private const string QueryStringGuidParam = "Id";

	private const string BaseUrl = "/_admin/DeploymentPath.aspx";

	private const string EditUrlFormat = "{0}?{1}";

	protected Literal pathTitleInTitle;

	protected Literal pathPageDescription;

	protected Literal pathPageTitle;

	protected TextBox pathName;

	protected InputFormRequiredFieldValidator pathNameValidator;

	protected TextBox pathDescription;

	protected DropDownList sourceVirtualServerDropDown;

	protected InputFormRequiredFieldValidator sourceVirtualServerValidator;

	protected DropDownList sourceSiteCollectionDropDown;

	protected InputFormRequiredFieldValidator sourceSiteCollectionValidator;

	protected Label sourceUrlValue;

	protected DropDownList destVirtualServerDropDown;

	protected CustomValidator destVirtualServerValidatorAuth;

	protected DropDownList destSiteCollectionDropDown;

	protected CustomValidator destSiteCollectionValidatorAuth;

	protected Label destUrlValue;

	protected TextBox pathDestinationAdminServerUrl;

	protected CustomValidator pathDestinationAdminServerUrlValidtorAuth;

	protected CustomValidator pathDestinationAdminServerUrlValidtorAll;

	protected RadioButton authWindowsRadioButton;

	protected RadioButton authBasicRadioButton;

	protected TextBox pathAuthUser;

	protected CustomValidator pathAuthUserCustomValidatorAll;

	protected PasswordTextBox pathAuthPass;

	protected Button pathAuthConnectButton;

	protected Label pathAuthConnectStatusMessage;

	protected CheckBox deployUserSet;

	protected DropDownList securityInformationDropDown;

	private ContentDeploymentPath currentPath;

	public override string PageToRedirectOnOK => "/_admin/Deployment.aspx";

	private PageMode Mode
	{
		get
		{
			if (currentPath == null)
			{
				string text = HttpContext.Current.Request.QueryString["Id"];
				if (text == null)
				{
					return PageMode.Create;
				}
				Guid guid = new Guid(text);
				currentPath = ContentDeploymentPath.GetInstance(guid);
				if (currentPath == null)
				{
					throw new ContentDeploymentException(Resources.GetFormattedString("DeployNoSuchPath", guid));
				}
			}
			return PageMode.Edit;
		}
	}

	public static string GetUrl()
	{
		return "/_admin/DeploymentPath.aspx";
	}

	public static string GetUrl(Guid pathId)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}?{1}", new object[2]
		{
			HttpEncodingUtility.UrlPathEncode("/_admin/DeploymentPath.aspx"),
			SPHttpUtility.UrlKeyValueEncode("Id", pathId.ToString())
		});
	}

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
		ULS.SendTraceTag(862616120u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeployPathPage.OnInit", null);
		((Page)(object)this).MaintainScrollPositionOnPostBack = true;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadValues();
		}
		else if (!authWindowsRadioButton.Checked && !authBasicRadioButton.Checked)
		{
			authWindowsRadioButton.Checked = true;
		}
	}

	protected void LoadValues()
	{
		if (Mode != PageMode.Edit)
		{
			LoadCreateValues();
			return;
		}
		ContentDeploymentPath path = currentPath;
		LoadEditValues(path);
	}

	protected void OnDestVirtualServerDropDownChanged(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(destVirtualServerDropDown.SelectedValue))
		{
			string virtualServerUrl = destVirtualServerDropDown.SelectedItem.Value.Trim();
			string text = pathDestinationAdminServerUrl.Text.Trim();
			string[] siteCollectionNames = ContentDeploymentPath.GetSiteCollectionNames(virtualServerUrl, text, GetCredentialsToUse(text));
			if (siteCollectionNames != null && siteCollectionNames.GetLength(0) > 0)
			{
				PopulateSiteCollections(siteCollectionNames, destSiteCollectionDropDown);
				destSiteCollectionDropDown.Enabled = true;
				destSiteCollectionDropDown.SelectedValue = string.Empty;
			}
		}
		else
		{
			destSiteCollectionDropDown.Items.Add(new ListItem(Resources.GetString("DeployJobSiteCollectionDropDownDefault"), string.Empty));
			destSiteCollectionDropDown.SelectedValue = string.Empty;
			destSiteCollectionDropDown.Enabled = false;
		}
	}

	protected void OnSourceVirtualServerDropDownChanged(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(sourceVirtualServerDropDown.SelectedValue))
		{
			string uriString = sourceVirtualServerDropDown.SelectedItem.Value.Trim();
			SPWebApplication val = SPWebApplication.Lookup(new Uri(uriString));
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				sourceSiteCollectionDropDown.Enabled = true;
				PopulateSiteCollections(val, sourceSiteCollectionDropDown);
				sourceSiteCollectionDropDown.SelectedValue = string.Empty;
			}
		}
		else
		{
			sourceSiteCollectionDropDown.Items.Add(new ListItem(Resources.GetString("DeployJobSiteCollectionDropDownDefault"), string.Empty));
			sourceSiteCollectionDropDown.SelectedValue = string.Empty;
			sourceSiteCollectionDropDown.Enabled = false;
		}
	}

	protected void OnConnectButtonClick(object sender, EventArgs e)
	{
		((Page)(object)this).Validate("Authentication");
		if (((Control)(object)this).Page.IsValid)
		{
			try
			{
				string text = pathDestinationAdminServerUrl.Text.Trim();
				VirtualServerInformation[] virtualServersInformation = ContentDeploymentPath.GetVirtualServersInformation(text, GetCredentialsToUse(text));
				PopulateVirtualServers(virtualServersInformation, destVirtualServerDropDown);
				string[] siteCollections = new string[0];
				PopulateSiteCollections(siteCollections, destSiteCollectionDropDown);
				destSiteCollectionDropDown.Enabled = false;
				destVirtualServerDropDown.Enabled = true;
				pathAuthConnectButton.Enabled = false;
				pathAuthConnectStatusMessage.Visible = true;
				pathAuthConnectStatusMessage.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployPathConnectSucceeded"));
				pathAuthConnectStatusMessage.ForeColor = Color.Green;
				return;
			}
			catch (WebException ex)
			{
				ContentDeploymentJob.GetExceptionInformationForJob(ex, getDetails: false, out var exceptionMessage, out var _, out var _);
				pathAuthConnectStatusMessage.Visible = true;
				pathAuthConnectStatusMessage.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("DeployPathConnectFailed", exceptionMessage));
				pathAuthConnectStatusMessage.ForeColor = Color.Red;
				ULS.SendExceptionTag(946759731u, ULSCat.msoulscat_CMS_ContentPropagation, ex, exceptionMessage);
				return;
			}
			catch (SoapException ex2)
			{
				ContentDeploymentJob.GetExceptionInformationForJob(ex2, getDetails: false, out var exceptionMessage2, out var _, out var _);
				pathAuthConnectStatusMessage.Visible = true;
				pathAuthConnectStatusMessage.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("DeployPathConnectFailed", exceptionMessage2));
				pathAuthConnectStatusMessage.ForeColor = Color.Red;
				ULS.SendExceptionTag(946759732u, ULSCat.msoulscat_CMS_ContentPropagation, ex2, exceptionMessage2);
				return;
			}
		}
		pathAuthConnectButton.Enabled = true;
	}

	protected void DeployPathOkButton_Click(object sender, EventArgs e)
	{
		((Page)(object)this).Validate("All");
		if (!((Control)(object)this).Page.IsValid)
		{
			ULS.SendTraceTag(862616162u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeployPathPage.DeployPathOkButton_Click:  Page.IsValid == false");
			if (Mode != PageMode.Edit && (!pathDestinationAdminServerUrlValidtorAll.IsValid || !pathAuthUserCustomValidatorAll.IsValid || !destVirtualServerDropDown.Enabled))
			{
				pathAuthConnectButton.Enabled = true;
			}
			return;
		}
		ContentDeploymentPath contentDeploymentPath = null;
		if (Mode != PageMode.Edit)
		{
			ContentDeploymentPathCollection allPaths = ContentDeploymentPath.GetAllPaths();
			contentDeploymentPath = allPaths.Add();
			if (string.IsNullOrEmpty(sourceVirtualServerDropDown.SelectedValue) || string.IsNullOrEmpty(sourceSiteCollectionDropDown.SelectedValue))
			{
				throw new ContentDeploymentException(Resources.GetString("ErrorDeployPathSourceNotSpecified"));
			}
			contentDeploymentPath.SourceServerUri = new Uri(sourceVirtualServerDropDown.SelectedValue.Trim());
			contentDeploymentPath.SourceSiteCollection = sourceSiteCollectionDropDown.SelectedValue.Trim();
			string uriString = pathDestinationAdminServerUrl.Text.Trim();
			contentDeploymentPath.DestinationAdminServerUri = new Uri(uriString);
			if (string.IsNullOrEmpty(destVirtualServerDropDown.SelectedValue) || string.IsNullOrEmpty(destSiteCollectionDropDown.SelectedValue))
			{
				throw new ContentDeploymentException(Resources.GetString("ErrorDeployPathDestinationNotSpecified"));
			}
			string uriString2 = destVirtualServerDropDown.SelectedItem.Value.Trim();
			contentDeploymentPath.DestinationServerUri = new Uri(uriString2);
			string destinationSiteCollection = destSiteCollectionDropDown.SelectedItem.Value.Trim();
			contentDeploymentPath.DestinationSiteCollection = destinationSiteCollection;
		}
		else
		{
			contentDeploymentPath = currentPath;
		}
		SubmitValues(contentDeploymentPath);
		((GlobalAdminPageBase)this).RedirectOnOK();
	}

	protected void DeployPathCancelButton_Click(object sender, EventArgs e)
	{
		((GlobalAdminPageBase)this).RedirectOnOK();
	}

	protected void OnValidateUserName(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = pathAuthUser.Text.Trim().Length > 0;
	}

	protected void OnValidateDestinationAdminServerUrl(object sender, ServerValidateEventArgs e)
	{
		CustomValidator validator = sender as CustomValidator;
		e.IsValid = false;
		try
		{
			string text = pathDestinationAdminServerUrl.Text.Trim();
			ContentDeploymentPath.GetVirtualServersInformation(text, GetCredentialsToUse(text));
			e.IsValid = true;
		}
		catch (WebException ex)
		{
			LogValidationException(ex, validator, "DeployPathDestinationAdminVServerUrlValidateFailed");
		}
		catch (SoapException ex2)
		{
			LogValidationException(ex2, validator, "DeployPathDestinationAdminVServerUrlValidateFailed");
		}
	}

	protected void OnValidateDestinationVirtualServer(object sender, ServerValidateEventArgs e)
	{
		CustomValidator customValidator = sender as CustomValidator;
		if (destVirtualServerDropDown.SelectedValue.Trim().Length > 0)
		{
			e.IsValid = false;
			try
			{
				string text = pathDestinationAdminServerUrl.Text.Trim();
				Uri uri = new Uri(destVirtualServerDropDown.SelectedValue.Trim());
				VirtualServerInformation[] virtualServersInformation = ContentDeploymentPath.GetVirtualServersInformation(text, GetCredentialsToUse(text));
				VirtualServerInformation[] array = virtualServersInformation;
				foreach (VirtualServerInformation virtualServerInformation in array)
				{
					if (uri.Equals(virtualServerInformation.VirtualServerUrl))
					{
						e.IsValid = true;
						break;
					}
				}
				return;
			}
			catch (WebException ex)
			{
				LogValidationException(ex, customValidator, "DeployPathDestinationVServerValidateFailed");
				return;
			}
			catch (SoapException ex2)
			{
				LogValidationException(ex2, customValidator, "DeployPathDestinationVServerValidateFailed");
				return;
			}
		}
		if (customValidator == destVirtualServerValidatorAuth)
		{
			e.IsValid = true;
		}
	}

	protected void OnValidateDestinationSiteCollection(object sender, ServerValidateEventArgs e)
	{
		CustomValidator customValidator = sender as CustomValidator;
		if (destVirtualServerDropDown.SelectedValue.Trim().Length > 0 && destSiteCollectionDropDown.SelectedValue.Trim().Length > 0)
		{
			e.IsValid = false;
			string text = pathDestinationAdminServerUrl.Text.Trim();
			string virtualServerUrl = destVirtualServerDropDown.SelectedValue.Trim();
			string strB = destSiteCollectionDropDown.SelectedValue.Trim();
			try
			{
				string[] siteCollectionNames = ContentDeploymentPath.GetSiteCollectionNames(virtualServerUrl, text, GetCredentialsToUse(text));
				string[] array = siteCollectionNames;
				foreach (string text2 in array)
				{
					if (string.Compare(string.IsNullOrEmpty(text2) ? "/" : text2, strB, StringComparison.OrdinalIgnoreCase) == 0)
					{
						e.IsValid = true;
						break;
					}
				}
				return;
			}
			catch (WebException ex)
			{
				LogValidationException(ex, customValidator, "DeployPathDestinationSiteCollectionValidateFailed");
				return;
			}
			catch (SoapException ex2)
			{
				LogValidationException(ex2, customValidator, "DeployPathDestinationSiteCollectionValidateFailed");
				return;
			}
		}
		if (customValidator == destSiteCollectionValidatorAuth)
		{
			e.IsValid = true;
		}
	}

	private void LoadCreateValues()
	{
		sourceVirtualServerDropDown.Items.Add(new ListItem(Resources.GetString("DeployJobVirtualServerDropDownDefault"), string.Empty));
		GetSourceVirtualServers();
		sourceSiteCollectionDropDown.Items.Add(new ListItem(Resources.GetString("DeployJobSiteCollectionDropDownDefault"), string.Empty));
		sourceSiteCollectionDropDown.Enabled = false;
		pathTitleInTitle.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployPathCreatePageTitle"));
		pathPageDescription.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployPathCreatePageDescription"));
		pathPageTitle.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployPathCreatePageTitle"));
		authWindowsRadioButton.Checked = true;
		destVirtualServerDropDown.Items.Add(new ListItem(Resources.GetString("DeployJobVirtualServerDropDownDefault"), string.Empty));
		destSiteCollectionDropDown.Items.Add(new ListItem(Resources.GetString("DeployJobSiteCollectionDropDownDefault"), string.Empty));
		PopulateSecurityDropDown();
		securityInformationDropDown.SelectedValue = 2.ToString(CultureInfo.InvariantCulture);
		deployUserSet.Checked = true;
		pathAuthConnectButton.Enabled = false;
		destVirtualServerDropDown.Enabled = false;
		destSiteCollectionDropDown.Enabled = false;
	}

	private void LoadEditValues(ContentDeploymentPath path)
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Invalid comparison between Unknown and I4
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected I4, but got Unknown
		pathTitleInTitle.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployPathEditPageTitle"));
		pathPageDescription.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployPathEditPageDescription"));
		pathPageTitle.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployPathEditPageTitle"));
		pathName.Text = path.Name;
		pathDescription.Text = path.Description;
		sourceVirtualServerDropDown.Items.Add(new ListItem(path.SourceServerUri.OriginalString, path.SourceServerUri.OriginalString));
		sourceVirtualServerDropDown.Enabled = false;
		sourceSiteCollectionDropDown.Items.Add(path.SourceSiteCollection);
		sourceSiteCollectionDropDown.Enabled = false;
		pathDestinationAdminServerUrl.Text = path.DestinationAdminServerUri.ToString();
		destVirtualServerDropDown.Items.Add(path.DestinationServerUri.ToString());
		destVirtualServerDropDown.Enabled = false;
		destSiteCollectionDropDown.Items.Add(path.DestinationSiteCollection);
		destSiteCollectionDropDown.Enabled = false;
		if (path.AuthenticationType.Equals("NTLM"))
		{
			authWindowsRadioButton.Checked = true;
		}
		else
		{
			authBasicRadioButton.Checked = true;
		}
		pathAuthUser.Text = path.UserId;
		deployUserSet.Checked = (int)path.IncludeUserInfoDateTime == 2;
		PopulateSecurityDropDown();
		securityInformationDropDown.SelectedValue = ((int)path.IncludeSecurity).ToString(CultureInfo.InvariantCulture);
		pathAuthConnectButton.Visible = false;
	}

	private void SubmitValues(ContentDeploymentPath path)
	{
		path.Name = pathName.Text.Trim();
		path.Description = pathDescription.Text.Trim();
		if (authWindowsRadioButton.Checked)
		{
			path.AuthenticationType = "NTLM";
		}
		else
		{
			path.AuthenticationType = "Basic";
		}
		path.UserId = pathAuthUser.Text.Trim();
		path.Password = pathAuthPass.Password;
		path.IncludeUserInfoDateTime = (SPImportUserInfoDateTimeOption)((!deployUserSet.Checked) ? 1 : 2);
		path.IncludeSecurity = (SPIncludeSecurity)Convert.ToInt32(securityInformationDropDown.SelectedValue, CultureInfo.InvariantCulture);
		path.Update();
	}

	private void GetSourceVirtualServers()
	{
		SPWebService contentService = SPWebService.ContentService;
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
		{
			sourceVirtualServerDropDown.Items.Add(new ListItem(string.IsNullOrEmpty(((SPPersistedObject)item).Name) ? item.DefaultServerComment : ((SPPersistedObject)item).Name, item.GetResponseUri((SPUrlZone)0).ToString()));
		}
	}

	private static void PopulateSiteCollections(SPWebApplication webApp, DropDownList list)
	{
		list.Items.Clear();
		list.Items.Add(new ListItem(Resources.GetString("DeployJobSiteCollectionDropDownDefault"), string.Empty));
		if (!((SPPersistedObject)(object)webApp != (SPPersistedObject)null))
		{
			return;
		}
		SPSiteCollection sites = webApp.Sites;
		if (sites == null)
		{
			return;
		}
		for (int i = 0; i < ((SPBaseCollection)sites).Count; i = checked(i + 1))
		{
			if (sites[i].CompatibilityLevel < 15 || sites[i].Features[FeatureIds.ContentDeploymentSource] != null)
			{
				if (string.IsNullOrEmpty(sites.Names[i]))
				{
					list.Items.Add("/");
				}
				else
				{
					list.Items.Add(sites.Names[i]);
				}
			}
		}
	}

	private static void PopulateSiteCollections(string[] siteCollections, DropDownList list)
	{
		if (siteCollections == null)
		{
			return;
		}
		list.Items.Clear();
		list.Items.Add(new ListItem(Resources.GetString("DeployJobSiteCollectionDropDownDefault"), string.Empty));
		foreach (string text in siteCollections)
		{
			if (string.IsNullOrEmpty(text))
			{
				list.Items.Add("/");
			}
			else
			{
				list.Items.Add(text);
			}
		}
	}

	private static void PopulateVirtualServers(VirtualServerInformation[] vservers, DropDownList list)
	{
		list.Items.Clear();
		list.Items.Add(new ListItem(Resources.GetString("DeployJobVirtualServerDropDownDefault"), string.Empty));
		foreach (VirtualServerInformation virtualServerInformation in vservers)
		{
			list.Items.Add(new ListItem(virtualServerInformation.VirtualServerName, virtualServerInformation.VirtualServerUrl));
		}
	}

	private void PopulateSecurityDropDown()
	{
		securityInformationDropDown.Items.Add(new ListItem(Resources.GetString("DeployPathSecurityInformationAll"), 2.ToString(CultureInfo.InvariantCulture)));
		securityInformationDropDown.Items.Add(new ListItem(Resources.GetString("DeployPathSecurityInformationRoleDefinitionsOnly"), 1.ToString(CultureInfo.InvariantCulture)));
		securityInformationDropDown.Items.Add(new ListItem(Resources.GetString("DeployPathSecurityInformationNone"), 0.ToString(CultureInfo.InvariantCulture)));
	}

	private ICredentials GetCredentialsToUse(string remoteAdminUrl)
	{
		ICredentials credentials = null;
		string text = null;
		string text2 = null;
		string text3 = "NTLM";
		text3 = ((!authWindowsRadioButton.Checked) ? "Basic" : "NTLM");
		text = pathAuthUser.Text.Trim();
		text2 = pathAuthPass.Password;
		try
		{
			return ContentDeploymentPath.GetCredentialCache(remoteAdminUrl, text, text2, text3);
		}
		catch (UriFormatException ex)
		{
			throw new SoapException(ex.Message, SoapException.ClientFaultCode, ex);
		}
	}

	private static void LogValidationException(Exception ex, BaseValidator validator, string formatMessageId)
	{
		ContentDeploymentJob.GetExceptionInformationForJob(ex, getDetails: false, out var exceptionMessage, out var _, out var _);
		validator.Text = SPHttpUtility.NoEncode(Resources.GetFormattedString(formatMessageId, exceptionMessage));
		ULS.SendExceptionTag(946759733u, ULSCat.msoulscat_CMS_ContentPropagation, ex, exceptionMessage);
	}
}
