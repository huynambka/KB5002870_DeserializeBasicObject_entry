using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Administration;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.ServerAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SiteDirectorySettings : GlobalAdminPageBase
{
	protected TextBox TxtSiteDirPath;

	protected CheckBox SiteDirEnforceNewListing;

	protected RadioButton SiteDirEntryReqCatOptionalRadioBttn;

	protected RadioButton SiteDirEntryReqOneCatMandatoryRadioBttn;

	protected RadioButton SiteDirEntryReqAllCatMandatoryRadioButton;

	protected PageLevelError pageLevelError;

	private PortalService m_portalService;

	private SPFarm farm = SPFarm.Local;

	private string referrerUrl = "";

	protected override void OnInit(EventArgs e)
	{
		((Page)this).OnInit(e);
		m_portalService = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<PortalService>(string.Empty);
		if ((SPPersistedObject)(object)m_portalService == (SPPersistedObject)null)
		{
			m_portalService = new PortalService(string.Empty, farm);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string masterSiteDirectoryLocation = SiteDirectoryUtil.GetMasterSiteDirectoryLocation(m_portalService);
			if (!string.IsNullOrEmpty(masterSiteDirectoryLocation))
			{
				TxtSiteDirPath.Text = masterSiteDirectoryLocation;
			}
			SiteDirEnforceNewListing.Checked = m_portalService.EnforceNewListingForSites;
			if (!string.IsNullOrEmpty(m_portalService.SiteDirectoryEntryRequirements))
			{
				if (m_portalService.SiteDirectoryEntryRequirements.Equals(SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					SiteDirEntryReqCatOptionalRadioBttn.Checked = true;
					SiteDirEntryReqOneCatMandatoryRadioBttn.Checked = false;
					SiteDirEntryReqAllCatMandatoryRadioButton.Checked = false;
				}
				if (m_portalService.SiteDirectoryEntryRequirements.Equals(SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					SiteDirEntryReqCatOptionalRadioBttn.Checked = false;
					SiteDirEntryReqOneCatMandatoryRadioBttn.Checked = true;
					SiteDirEntryReqAllCatMandatoryRadioButton.Checked = false;
				}
				if (m_portalService.SiteDirectoryEntryRequirements.Equals(SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					SiteDirEntryReqCatOptionalRadioBttn.Checked = false;
					SiteDirEntryReqOneCatMandatoryRadioBttn.Checked = false;
					SiteDirEntryReqAllCatMandatoryRadioButton.Checked = true;
				}
			}
			else
			{
				SiteDirEntryReqCatOptionalRadioBttn.Checked = true;
			}
			SiteDirEntryReqCatOptionalRadioBttn.Enabled = SiteDirEnforceNewListing.Checked;
			SiteDirEntryReqOneCatMandatoryRadioBttn.Enabled = SiteDirEnforceNewListing.Checked;
			SiteDirEntryReqAllCatMandatoryRadioButton.Enabled = SiteDirEnforceNewListing.Checked;
			if (((Page)this).Request.UrlReferrer != null)
			{
				referrerUrl = ((Page)this).Request.UrlReferrer.PathAndQuery;
				((Control)(object)this).ViewState["SiteDirectorySettingsPage_CentralAdmin_ReferrerUrl"] = referrerUrl;
			}
		}
		else
		{
			referrerUrl = ((Control)(object)this).ViewState["SiteDirectorySettingsPage_CentralAdmin_ReferrerUrl"] as string;
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_001c: Expected O, but got Unknown
		//IL_0058: Expected O, but got Unknown
		//IL_00d5: Expected O, but got Unknown
		if (((Control)(object)this).Page.IsValid)
		{
			try
			{
				DoValidation();
			}
			catch (SoapServerException ex)
			{
				SoapServerException ex2 = ex;
				pageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)7212);
				ULS.SendTraceTag(946108269u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Exception encountered validating the Url. Exception: " + ((object)ex2).ToString());
				return;
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				pageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)7212);
				ULS.SendTraceTag(946108270u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Exception encountered validating the Url. Exception: " + ((object)ex4).ToString());
				return;
			}
			catch (Exception ex5)
			{
				pageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)7212);
				ULS.SendTraceTag(946108271u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Exception encountered validating the Url. Exception: " + ex5.ToString());
				return;
			}
			try
			{
				WriteToPortalService();
			}
			catch (SPException ex6)
			{
				SPException ex7 = ex6;
				pageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)7213);
				ULS.SendTraceTag(946108272u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Exception encountered trying to update virtual server properties. Exception: " + ((object)ex7).ToString());
				return;
			}
			if (!string.IsNullOrEmpty(referrerUrl))
			{
				SPUtility.Redirect(referrerUrl, (SPRedirectFlags)1, ((Control)(object)this).Context);
			}
		}
	}

	protected void CusValSiteDirPath_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e != null)
		{
			e.IsValid = ValidateUrl();
		}
	}

	private bool ValidateUrl()
	{
		if (!string.IsNullOrEmpty(TxtSiteDirPath.Text))
		{
			string text = TxtSiteDirPath.Text;
			if (SPUrlUtility.IsUrlFull(text))
			{
				return SPUrlUtility.IsProtocolAllowed(text);
			}
			return false;
		}
		return true;
	}

	private void DoValidation()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(TxtSiteDirPath.Text))
		{
			return;
		}
		string text = TxtSiteDirPath.Text;
		string text2 = EnsureUrlIsValid(text);
		string listName = null;
		string captureViewName = null;
		using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
		{
			using Webs webs = new Webs();
			webs.Credentials = CredentialCache.DefaultCredentials;
			webs.Url = StringUtils.ConcatUrls(text2, "_vti_bin/webs.asmx");
			text2 = webs.WebUrlFromPageUrl(text);
		}
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		SiteDirectoryUtil.GetSiteDirectoryListInfo(text2, out listName, out captureViewName);
		if (string.IsNullOrEmpty(listName))
		{
			throw new SPException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7055), new object[1] { text2 }));
		}
		if (string.IsNullOrEmpty(captureViewName))
		{
			throw new SPException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7054), new object[1] { text2 }));
		}
		Lists lists = new Lists();
		XmlNode xmlNode = null;
		using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
		{
			lists.Credentials = CredentialCache.DefaultCredentials;
			lists.Url = StringUtils.ConcatUrls(text2, "_vti_bin/lists.asmx");
			xmlNode = lists.GetList(listName);
		}
		if (xmlNode != null)
		{
			Views views = new Views();
			XmlNode xmlNode2 = null;
			bool flag = false;
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				views.Credentials = CredentialCache.DefaultCredentials;
				views.Url = StringUtils.ConcatUrls(text2, "_vti_bin/views.asmx");
				xmlNode2 = views.GetViewCollection(listName);
			}
			if (xmlNode2 == null)
			{
				return;
			}
			XmlNodeList childNodes = xmlNode2.ChildNodes;
			for (int i = 0; i < childNodes.Count; i = checked(i + 1))
			{
				if (childNodes[i].Attributes["DisplayName"].Value.Equals(captureViewName))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new SPException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7054), new object[1] { text2 }));
			}
			return;
		}
		throw new SPException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7055), new object[1] { text2 }));
	}

	private static string EnsureUrlIsValid(string strUrl)
	{
		try
		{
			Uri uri = new Uri(strUrl);
			if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) && !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException("Only http and https URLs are allowed for Site Directory Path.");
			}
			string host = uri.Host;
			if (!SPFarm.Local.ContainsGenericAllowedListValue(SPFarm.AdditionalValidSPFarmHosts, host) && !SPUtility.IsFarmServerHost(host))
			{
				ULS.SendTraceTag(504889439u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "Site Directory Path host {0} must be one of the current SharePoint farm server hosts.", host);
				throw new ArgumentException("Site Directory Path must be a URL on a current SharePoint farm server host.");
			}
		}
		catch (Exception ex)
		{
			throw new ArgumentException("Invalid Site Directory Path host: " + ex.Message);
		}
		if (strUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
		{
			int length = strUrl.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
			strUrl = strUrl.Substring(0, length);
		}
		return strUrl;
	}

	private void WriteMasterSiteDirectoryLocation(string MasterSiteDirLoc)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (string.IsNullOrEmpty(MasterSiteDirLoc))
		{
			m_portalService.MasterSiteDirectorySiteId = string.Empty;
			m_portalService.MasterSiteDirectoryWebId = string.Empty;
			return;
		}
		try
		{
			SPSite val = new SPSite(MasterSiteDirLoc);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					m_portalService.MasterSiteDirectorySiteId = val.ID.ToString("D", CultureInfo.InvariantCulture);
					m_portalService.MasterSiteDirectoryWebId = val2.ID.ToString("D", CultureInfo.InvariantCulture);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
		}
	}

	private void WriteToPortalService()
	{
		WriteMasterSiteDirectoryLocation(TxtSiteDirPath.Text);
		ULS.SendTraceTag(946108273u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Ssettings being updated. Site Directory Path set to: " + TxtSiteDirPath.Text);
		m_portalService.EnforceNewListingForSites = SiteDirEnforceNewListing.Checked;
		ULS.SendTraceTag(946108274u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Settings being updated. Enforce Listing New sites set to: " + SiteDirEnforceNewListing.Checked);
		if (SiteDirEnforceNewListing.Checked)
		{
			foreach (string key in ((Control)(object)this).Page.Request.Form.Keys)
			{
				if (key.Contains("SiteDirEntryRequirementsRadioGroup"))
				{
					if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)1).Equals("SiteDirEntryReqCatOptionalRadioBttn"))
					{
						m_portalService.SiteDirectoryEntryRequirements = SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional.ToString();
						ULS.SendTraceTag(946108275u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Settings being updated. SiteDirectory Entry requirements set to: No Site Categories are mandatory. ");
						break;
					}
					if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)1).Equals("SiteDirEntryReqOneCatMandatoryRadioBttn"))
					{
						m_portalService.SiteDirectoryEntryRequirements = SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString();
						ULS.SendTraceTag(946108276u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Settings being updated. SiteDirectory Entry requirements set to: One Site Category is mandatory. ");
						break;
					}
					if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)1).Equals("SiteDirEntryReqAllCatMandatoryRadioButton"))
					{
						m_portalService.SiteDirectoryEntryRequirements = SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString();
						ULS.SendTraceTag(946108277u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Settings being updated. SiteDirectory Entry requirements set to: All Site Categories are mandatory. ");
						break;
					}
				}
			}
		}
		else
		{
			m_portalService.SiteDirectoryEntryRequirements = SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional.ToString();
		}
		((SPPersistedObject)m_portalService).Update();
		ULS.SendTraceTag(946108278u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "MasterSiteDirectorySettingsPage: Settings successfully updated.");
	}
}
