using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.SiteAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SiteDirectorySettings : SiteAdminPage
{
	private const string SiteDir_LocalSiteDirectoryPath = "DefaultSiteDirectoryLocation";

	protected TextBox TxtSiteDirPath;

	protected CheckBox SiteDirEnforceNewListing;

	protected RadioButton SiteDirEntryReqCatOptionalRadioBttn;

	protected RadioButton SiteDirEntryReqOneCatMandatoryRadioBttn;

	protected RadioButton SiteDirEntryReqAllCatMandatoryRadioButton;

	protected InputFormCheckBox SiteDirAllowSiteCollectionCreation;

	private SPWeb currentWeb;

	private SPWeb rootWeb;

	private string referrerUrl = "";

	private string _LocalSiteDirectoryLocation = string.Empty;

	private string LocalSiteDirectoryLocation
	{
		get
		{
			if (!string.IsNullOrEmpty(_LocalSiteDirectoryLocation))
			{
				return _LocalSiteDirectoryLocation;
			}
			_LocalSiteDirectoryLocation = SiteDirectoryUtil.GetLocalSiteDirectoryLocation(rootWeb);
			return _LocalSiteDirectoryLocation;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		currentWeb = SPControl.GetContextWeb(Context);
		if (currentWeb != null)
		{
			rootWeb = currentWeb.Site.RootWeb;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		if (currentUser == null || (currentUser != null && !currentUser.IsSiteAdmin))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		if (rootWeb == null)
		{
			return;
		}
		if (!Page.IsPostBack)
		{
			if (!string.IsNullOrEmpty(LocalSiteDirectoryLocation))
			{
				TxtSiteDirPath.Text = HttpUtility.HtmlEncode(LocalSiteDirectoryLocation);
			}
			else if (rootWeb.AllProperties.ContainsKey("DefaultSiteDirectoryLocation"))
			{
				TxtSiteDirPath.Text = HttpUtility.HtmlEncode(rootWeb.AllProperties["DefaultSiteDirectoryLocation"] as string);
			}
			if (rootWeb.AllProperties.ContainsKey(LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString()))
			{
				SiteDirEnforceNewListing.Checked = Convert.ToBoolean(rootWeb.AllProperties[LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString()], CultureInfo.InvariantCulture);
			}
			if (rootWeb.AllProperties.ContainsKey(LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()))
			{
				string text = rootWeb.AllProperties[LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()] as string;
				if (text.Equals(SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					SiteDirEntryReqCatOptionalRadioBttn.Checked = true;
					SiteDirEntryReqOneCatMandatoryRadioBttn.Checked = false;
					SiteDirEntryReqAllCatMandatoryRadioButton.Checked = false;
				}
				if (text.Equals(SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					SiteDirEntryReqCatOptionalRadioBttn.Checked = false;
					SiteDirEntryReqOneCatMandatoryRadioBttn.Checked = true;
					SiteDirEntryReqAllCatMandatoryRadioButton.Checked = false;
				}
				if (text.Equals(SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString(), StringComparison.OrdinalIgnoreCase))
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
			SPWebApplication webApplication = currentWeb.Site.WebApplication;
			if (!webApplication.SelfServiceSiteCreationEnabled)
			{
				if (rootWeb.AllProperties.ContainsKey(LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString()))
				{
					if (Convert.ToBoolean(rootWeb.AllProperties[LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString()], CultureInfo.InvariantCulture))
					{
						((WebControl)(object)SiteDirAllowSiteCollectionCreation).Enabled = true;
						((CheckBox)(object)SiteDirAllowSiteCollectionCreation).Checked = true;
					}
					else
					{
						((WebControl)(object)SiteDirAllowSiteCollectionCreation).Enabled = false;
					}
				}
				else
				{
					((WebControl)(object)SiteDirAllowSiteCollectionCreation).Enabled = false;
				}
			}
			else
			{
				((WebControl)(object)SiteDirAllowSiteCollectionCreation).Enabled = true;
				if (rootWeb.AllProperties.ContainsKey(LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString()))
				{
					((CheckBox)(object)SiteDirAllowSiteCollectionCreation).Checked = Convert.ToBoolean(rootWeb.AllProperties[LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString()], CultureInfo.InvariantCulture);
				}
			}
			if (base.Request.UrlReferrer != null)
			{
				referrerUrl = base.Request.UrlReferrer.PathAndQuery;
				ViewState["SiteDirectorySettingsPage_SiteAdmin_ReferrerUrl"] = referrerUrl;
			}
		}
		else
		{
			referrerUrl = ViewState["SiteDirectorySettingsPage_SiteAdmin_ReferrerUrl"] as string;
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		if (Page.IsValid)
		{
			WriteToWebPropertyBag();
			if (!string.IsNullOrEmpty(referrerUrl))
			{
				SPUtility.Redirect(referrerUrl, (SPRedirectFlags)1, Context);
			}
			else
			{
				SPUtility.Redirect(rootWeb.ServerRelativeUrl, (SPRedirectFlags)1, Context);
			}
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}

	protected void CusValSiteDirPath_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = ValidateRootWebRelativeUrl() && IsValidSiteDirectoryLocation(TxtSiteDirPath.Text);
	}

	private bool ValidateRootWebRelativeUrl()
	{
		if (!string.IsNullOrEmpty(TxtSiteDirPath.Text))
		{
			string text = TxtSiteDirPath.Text;
			if (!text.StartsWith("/", StringComparison.CurrentCultureIgnoreCase))
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private static bool IsValidSiteDirectoryLocation(string SiteDirectoryLoc)
	{
		if (!string.IsNullOrEmpty(SiteDirectoryLoc))
		{
			Guid SiteId = Guid.Empty;
			Guid WebId = Guid.Empty;
			SiteDirectoryUtil.GetSiteDirectoryIds(SiteDirectoryLoc, out SiteId, out WebId);
			if (SiteId == Guid.Empty || WebId == Guid.Empty)
			{
				return false;
			}
		}
		return true;
	}

	private void WriteToWebPropertyBag()
	{
		//IL_061a: Expected O, but got Unknown
		try
		{
			if (rootWeb == null)
			{
				return;
			}
			Guid SiteId = Guid.Empty;
			Guid WebId = Guid.Empty;
			SiteDirectoryUtil.GetSiteDirectoryIds(TxtSiteDirPath.Text, out SiteId, out WebId);
			if (!rootWeb.AllProperties.ContainsKey("DefaultSiteDirectorySiteId"))
			{
				rootWeb.AllProperties.Add("DefaultSiteDirectorySiteId", SiteId.ToString("D", CultureInfo.InvariantCulture));
			}
			else
			{
				rootWeb.AllProperties["DefaultSiteDirectorySiteId"] = SiteId.ToString("D", CultureInfo.InvariantCulture);
			}
			ULS.SendTraceTag(946108279u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings being updated. Local Site Directory Path set to: " + TxtSiteDirPath.Text);
			if (!rootWeb.AllProperties.ContainsKey("DefaultSiteDirectoryWebId"))
			{
				rootWeb.AllProperties.Add("DefaultSiteDirectoryWebId", WebId.ToString("D", CultureInfo.InvariantCulture));
			}
			else
			{
				rootWeb.AllProperties["DefaultSiteDirectoryWebId"] = WebId.ToString("D", CultureInfo.InvariantCulture);
			}
			if (!rootWeb.AllProperties.ContainsKey("DefaultSiteDirectoryLocation"))
			{
				rootWeb.AllProperties.Remove("DefaultSiteDirectoryLocation");
			}
			if (!rootWeb.AllProperties.ContainsKey(LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString()))
			{
				rootWeb.AllProperties.Add(LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString(), SiteDirEnforceNewListing.Checked.ToString());
			}
			else
			{
				rootWeb.AllProperties[LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString()] = SiteDirEnforceNewListing.Checked.ToString();
			}
			ULS.SendTraceTag(946108280u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings being updated. Enforce New Listing for sites set to: " + SiteDirEnforceNewListing.Checked);
			if (((WebControl)(object)SiteDirAllowSiteCollectionCreation).Enabled)
			{
				if (!rootWeb.AllProperties.ContainsKey(LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString()))
				{
					rootWeb.AllProperties.Add(LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString(), ((CheckBox)(object)SiteDirAllowSiteCollectionCreation).Checked.ToString());
				}
				else
				{
					rootWeb.AllProperties[LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString()] = ((CheckBox)(object)SiteDirAllowSiteCollectionCreation).Checked.ToString();
				}
			}
			ULS.SendTraceTag(946108281u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings being updated. Allow site collection creation in Site directory set to: " + ((CheckBox)(object)SiteDirAllowSiteCollectionCreation).Checked);
			if (SiteDirEnforceNewListing.Checked)
			{
				if (!rootWeb.AllProperties.ContainsKey(LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()))
				{
					foreach (string key in Page.Request.Form.Keys)
					{
						if (key.Contains("SiteDirEntryRequirementsRadioGroup"))
						{
							if (SPRequestParameterUtility.GetValue<string>(Page.Request, key, (SPRequestParameterSource)1).Equals("SiteDirEntryReqCatOptionalRadioBttn"))
							{
								rootWeb.AllProperties.Add(LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString(), SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional.ToString());
								ULS.SendTraceTag(946108282u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings being updated. SiteDirectory Entry requirements set to: No Site Categories are mandatory. ");
								break;
							}
							if (SPRequestParameterUtility.GetValue<string>(Page.Request, key, (SPRequestParameterSource)1).Equals("SiteDirEntryReqOneCatMandatoryRadioBttn"))
							{
								rootWeb.AllProperties.Add(LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString(), SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString());
								ULS.SendTraceTag(946108464u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings being updated. SiteDirectory Entry requirements set to: One Site Category is mandatory. ");
								break;
							}
							if (SPRequestParameterUtility.GetValue<string>(Page.Request, key, (SPRequestParameterSource)1).Equals("SiteDirEntryReqAllCatMandatoryRadioButton"))
							{
								rootWeb.AllProperties.Add(LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString(), SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString());
								ULS.SendTraceTag(946108465u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings being updated. SiteDirectory Entry requirements set to: All Site Categories are mandatory. ");
								break;
							}
						}
					}
				}
				else
				{
					foreach (string key2 in Page.Request.Form.Keys)
					{
						if (key2.Contains("SiteDirEntryRequirementsRadioGroup"))
						{
							if (SPRequestParameterUtility.GetValue<string>(Page.Request, key2, (SPRequestParameterSource)1).Equals("SiteDirEntryReqCatOptionalRadioBttn"))
							{
								rootWeb.AllProperties[LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()] = SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional.ToString();
								ULS.SendTraceTag(946108466u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings being updated. SiteDirectory Entry requirements set to: No Site Categories are mandatory. ");
								break;
							}
							if (SPRequestParameterUtility.GetValue<string>(Page.Request, key2, (SPRequestParameterSource)1).Equals("SiteDirEntryReqOneCatMandatoryRadioBttn"))
							{
								rootWeb.AllProperties[LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()] = SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString();
								ULS.SendTraceTag(946108467u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings being updated. SiteDirectory Entry requirements set to: One Site Category is mandatory. ");
								break;
							}
							if (SPRequestParameterUtility.GetValue<string>(Page.Request, key2, (SPRequestParameterSource)1).Equals("SiteDirEntryReqAllCatMandatoryRadioButton"))
							{
								rootWeb.AllProperties[LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()] = SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString();
								ULS.SendTraceTag(946108468u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings being updated. SiteDirectory Entry requirements set to: All Site Categories are mandatory. ");
								break;
							}
						}
					}
				}
			}
			else
			{
				rootWeb.AllProperties[LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()] = SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional.ToString();
			}
			rootWeb.Update();
			ULS.SendTraceTag(946108469u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Settings successfully updated.");
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(946108470u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectorySettingsPage: Exception encountered trying to update rootweb properties. Exception: " + ((Exception)(object)ex2).StackTrace);
		}
	}
}
