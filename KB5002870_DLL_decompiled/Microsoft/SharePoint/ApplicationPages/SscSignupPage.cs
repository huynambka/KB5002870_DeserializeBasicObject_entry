using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SscSignupPage : WebAdminPageBase
{
	private const string KEY_PREFIX = "SscPrefix";

	private const string KEY_REQUIRE_SECONDARY_CONTACT = "RequireSecondaryContact";

	private const string KEY_DATA_FROM_OTHER_PRODUCT = "Data";

	private const string KEY_RETURN_URL = "ReturnUrl";

	private const string KEY_CALLED_FROM_OTHER_PRODUCT = "CalledFromOtherProduct";

	private const string KEY_TITLE = "Title";

	private const string KEY_DESCRIPTION = "Description";

	private const string KEY_SITE_URL = "SiteUrl";

	private const string KEY_PORTAL_NAME = "PortalName";

	private const string KEY_PORTAL_URL = "PortalUrl";

	private const string KEY_LANGUAGE = "Language";

	private const string GlobalMySiteRedirectUrl = "/MySite.aspx?MySiteRedirect={0}&Source=SP";

	protected Label LabelSiteNamePrefix;

	protected Label LabelURLPrefix;

	protected TextBox TxtSiteName;

	protected TextBox TxtTitle;

	protected TextBox TxtDescription;

	protected PlaceHolder PanelPrefix;

	protected PlaceHolder PanelSecondaryContact;

	protected DropDownList DdlPrefix;

	protected Button BtnCreate;

	protected PeopleEditor PickerAdmins;

	protected InputFormRequiredFieldValidator ReqPickerPeople;

	protected TextBox TxtDLAlias;

	protected RadioButton CreateDLTrue;

	protected RadioButton CreateDLFalse;

	protected DelegateControl DelctlCreateSiteCollectionPanel;

	protected TemplatePicker InputFormTemplatePickerControl;

	private bool m_bRequireSecondaryContact;

	protected bool RequireSecondaryContact => m_bRequireSecondaryContact;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4194304;

	private static bool GetCanUserCreateGroup(string spoUrl)
	{
		for (int i = 0; i < 2; i++)
		{
			try
			{
				if (GetCanUserCreateGroupCore(spoUrl))
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24694990u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Silently ignored exception in SscSignupPage.CanUserCreateGroup: '{0}', url {1}", new object[2] { ex, spoUrl });
			}
		}
		return false;
	}

	private static bool GetCanUserCreateGroupCore(string spoUrl)
	{
		string xml = null;
		string uriString = SPUrlUtility.CombineUrl(spoUrl, "_api/GroupSiteManager/CanUserCreateGroup()");
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(uriString));
		httpWebRequest.Method = "GET";
		httpWebRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.Create((string)null, (string)null);
		httpWebRequest.PreAuthenticate = true;
		httpWebRequest.Timeout = 180000;
		httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.ContentLength = 0L;
		using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
		{
			StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
			xml = streamReader.ReadToEnd();
		}
		if (GetCanUserCreateGroupFromXMLString(xml).ToLower(CultureInfo.InvariantCulture) == "true")
		{
			return true;
		}
		return false;
	}

	private static string GetCanUserCreateGroupFromXMLString(string xml)
	{
		if (string.IsNullOrWhiteSpace(xml))
		{
			return string.Empty;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.InnerXml = xml;
		XmlElement documentElement = xmlDocument.DocumentElement;
		if (string.IsNullOrWhiteSpace(documentElement.InnerText))
		{
			return string.Empty;
		}
		return documentElement.InnerText.Trim();
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Invalid comparison between Unknown and I4
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException());
		}
		string originalServerRelativeRequestUrl = SPUtility.OriginalServerRelativeRequestUrl;
		if (!originalServerRelativeRequestUrl.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase))
		{
			SPUtilityInternal.Send403(((Control)(object)this).Context, false);
		}
		SPWebApplication webApplication = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication;
		UserProfile userProfile = null;
		try
		{
			userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33660953u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Cannot load User profile: '{0}'", new object[1] { ex.Message });
		}
		if (userProfile != null)
		{
			Uri hybridRemotePersonalSiteHostUrl = userProfile.HybridRemotePersonalSiteHostUrl;
			if (hybridRemotePersonalSiteHostUrl != null)
			{
				string text = hybridRemotePersonalSiteHostUrl.ToString();
				if (!string.IsNullOrEmpty(text) && webApplication.SelfServiceSiteCreationOnlineEnabled && GetCanUserCreateGroup(text))
				{
					string text2 = SPUrlUtility.CombineUrl(text, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, string.Format(CultureInfo.InvariantCulture, "/MySite.aspx?MySiteRedirect={0}&Source=SP", new object[1] { "SiteCreation" })));
					SPUtility.Redirect(text2, (SPRedirectFlags)1, ((Control)(object)this).Context);
				}
			}
		}
		base.OnLoad(e);
		m_bRequireSecondaryContact = webApplication.RequireContactForSelfServiceSiteCreation;
		if (!webApplication.SelfServiceSiteCreationEnabled)
		{
			throw new SPException(SPResource.GetString("SscIsNotEnabled", new object[0]));
		}
		if (((UnsecuredLayoutsPageBase)this).Web.Site.HostHeaderIsSiteName)
		{
			SPAlternateUrl responseUrl = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.AlternateUrls.GetResponseUrl((SPUrlZone)0);
			if (responseUrl == null)
			{
				throw new SPException(SPResource.GetString("SscIsNotEnabled", new object[0]));
			}
			string incomingUrl = responseUrl.IncomingUrl;
			throw new SPException(SPResource.GetString("SscNotAvailableOnHostHeaderSite", new object[1] { incomingUrl }));
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "Data") && SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "ReturnUrl"))
			{
				((Control)(object)this).ViewState["CalledFromOtherProduct"] = true;
				((Control)(object)this).ViewState["Data"] = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Data");
				((Control)(object)this).ViewState["ReturnUrl"] = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ReturnUrl");
				if (SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "PortalName"))
				{
					((Control)(object)this).ViewState["PortalName"] = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "PortalName");
				}
				if (SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "PortalUrl"))
				{
					((Control)(object)this).ViewState["PortalUrl"] = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "PortalUrl");
				}
			}
			else
			{
				((Control)(object)this).ViewState["CalledFromOtherProduct"] = false;
			}
			SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "SscPrefix");
			string text3 = null;
			StringCollection stringCollection = new StringCollection();
			foreach (SPPrefix item in (SPBaseCollection)webApplication.Prefixes)
			{
				SPPrefix val = item;
				if ((int)val.PrefixType == 1)
				{
					stringCollection.Add(val.Name);
					text3 = val.Name;
				}
			}
			if (stringCollection.Count == 0)
			{
				throw new SPException(SPResource.GetString("NoInclusionDefinedForSsc", new object[0]));
			}
			if (stringCollection.Count == 1)
			{
				((Control)(object)this).ViewState["SscPrefix"] = text3;
				PanelPrefix.Visible = false;
				LabelSiteNamePrefix.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Url + "/" + text3 + "/");
				LabelURLPrefix.Text = LabelSiteNamePrefix.Text;
			}
			else
			{
				StringEnumerator enumerator2 = stringCollection.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current = enumerator2.Current;
						if (current.Length == 0)
						{
							DdlPrefix.Items.Add(new ListItem(SPResource.GetString("RootNone", new object[0]), current));
						}
						else
						{
							DdlPrefix.Items.Add(new ListItem(current, current));
						}
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				LabelSiteNamePrefix.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Url + "/");
				LabelURLPrefix.Text = LabelSiteNamePrefix.Text + stringCollection[0] + "/";
			}
			((Control)(object)this).ViewState["RequireSecondaryContact"] = m_bRequireSecondaryContact;
			if (!m_bRequireSecondaryContact)
			{
				PanelSecondaryContact.Visible = false;
			}
			InputFormTemplatePickerControl.CompatibilityRange = webApplication.CompatibilityRange;
		}
		if (m_bRequireSecondaryContact)
		{
			SPPrincipalSource principalSource = PickerAdmins.PrincipalSource;
			PickerAdmins.PrincipalSource = (SPPrincipalSource)(principalSource & -2);
		}
	}

	protected void BtnCreate_Click(object sender, EventArgs e)
	{
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		string text = (string)((Control)(object)this).ViewState["SscPrefix"];
		string text2 = ((text == null) ? (DdlPrefix.SelectedItem.Value + "/" + TxtSiteName.Text.Trim()) : (text + "/" + TxtSiteName.Text.Trim()));
		if (text2[0] != '/')
		{
			text2 = "/" + text2;
		}
		if (text2.Length > 1024)
		{
			text2 = text2.Substring(0, 1024);
		}
		Uri contextUri = SPAlternateUrl.ContextUri;
		Uri uri = new Uri(contextUri, text2);
		new Uri(contextUri, "/");
		string text3 = ((((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID != 1073741823) ? ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).LoginName : SPUtilityInternal.CurrentUserIdentity.Name);
		string text4 = null;
		string text5 = null;
		string text6 = null;
		string text7 = null;
		string text8 = TxtTitle.Text.Trim();
		string text9 = TxtDescription.Text.Trim();
		SPUserInfo[] array = null;
		if ((bool)((Control)(object)this).ViewState["RequireSecondaryContact"])
		{
			bool flag = false;
			int count = ((EntityEditor)PickerAdmins).ResolvedEntities.Count;
			if (count != 0)
			{
				array = (SPUserInfo[])(object)new SPUserInfo[count];
				count = 0;
				foreach (PickerEntity resolvedEntity in ((EntityEditor)PickerAdmins).ResolvedEntities)
				{
					PickerEntity val = resolvedEntity;
					array[count].LoginName = val.Key;
					if (!flag && !val.Key.Equals(text3, StringComparison.CurrentCultureIgnoreCase))
					{
						flag = true;
					}
					array[count].Email = (string)val.EntityData[PeopleInfo.Email];
					array[count].Name = val.DisplayText;
					array[count].Notes = "";
					count++;
				}
			}
			if (!flag)
			{
				throw new SPException(((UnsecuredLayoutsPageBase)this).GetResourceString("scsignup_admins_error", new object[0]));
			}
			text5 = array[0].LoginName;
			text7 = array[0].Email;
		}
		uint num = uint.Parse(InputFormTemplatePickerControl.SelectedWebLanguage);
		int num2 = int.Parse(InputFormTemplatePickerControl.SelectedSiteCompatibilityLevel, CultureInfo.InvariantCulture);
		SPSite val2 = ((UnsecuredLayoutsPageBase)this).Web.Site.SelfServiceCreateSite(uri.OriginalString, text8, text9, num, num2, (string)null, text3, text4, ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.Email, text5, text6, text7, (string)null);
		SPWeb rootWeb = val2.RootWeb;
		rootWeb.AllowUnsafeUpdates = true;
		if ((bool)((Control)(object)this).ViewState["RequireSecondaryContact"])
		{
			rootWeb.SiteUsers.AddCollection(array);
			foreach (SPUser item in (SPBaseCollection)rootWeb.SiteUsers)
			{
				SPUser val3 = item;
				if (((SPMember)val3).ID != 1073741823 && !val3.IsSiteAdmin)
				{
					val3.IsSiteAdmin = true;
					val3.Update();
				}
			}
		}
		DelctlCreateSiteCollectionPanel.CallFormSaveForChildren((object)val2);
		string text10 = "";
		if (InputFormTemplatePickerControl.SelectedWebTemplate != null && InputFormTemplatePickerControl.SelectedWebTemplate.Length <= 127)
		{
			text10 = InputFormTemplatePickerControl.SelectedWebTemplate;
		}
		if ((bool)((Control)(object)this).ViewState["CalledFromOtherProduct"])
		{
			if (((Control)(object)this).ViewState["PortalName"] != null && ((Control)(object)this).ViewState["PortalUrl"] != null)
			{
				val2.PortalUrl = (string)((Control)(object)this).ViewState["PortalUrl"];
				val2.PortalName = (string)((Control)(object)this).ViewState["PortalName"];
			}
			string text11 = (string)((Control)(object)this).ViewState["ReturnUrl"];
			string text12 = text11;
			text11 = text12 + "?Data=" + ((Page)(object)this).Server.UrlEncode((string)((Control)(object)this).ViewState["Data"]) + "&SiteUrl=" + ((Page)(object)this).Server.UrlEncode(uri.ToString()) + "&Title=" + ((Page)(object)this).Server.UrlEncode(text8) + "&Description=" + ((Page)(object)this).Server.UrlEncode(text9);
			rootWeb.ApplyWebTemplate(text10);
			SPUtility.Redirect(text11, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		else
		{
			TemplatePickerUtil.ApplyWebTemplateAndRedirect(rootWeb, text10, null, bOnTopNav: false, bOnQuickLaunch: false, (Page)(object)this, bDeleteOnError: true);
		}
	}
}
