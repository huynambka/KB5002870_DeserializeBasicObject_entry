using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DesignPreview : LayoutsPageBase
{
	private const string KEY_ApplyMasterpageSettingToSystemMasterpage = "__ApplyMasterpageSettingToSystemMasterpage";

	protected DelegateControl designPreviewDelegate;

	protected DelegateControl designPreviewPackageDelegate;

	private string m_layoutUrl;

	private string m_newThemedCssFolderUrl;

	private string m_shareGenerated;

	private string m_themeUrl;

	private string m_imageUrl;

	private string m_themeOutputImageUrl;

	private string m_fontSchemeUrl;

	private string m_designGuid;

	private string m_designVersion;

	private string m_source;

	private bool m_overrideThemesLocation;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1769505;

	protected override void OnLoad(EventArgs e)
	{
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		designPreviewDelegate.CallFormInitForChildren((object)Tuple.Create<SPWeb, StateBag>(((UnsecuredLayoutsPageBase)this).Web, ((Control)(object)this).ViewState));
		designPreviewPackageDelegate.CallFormInitForChildren((object)Tuple.Create<SPWeb, StateBag>(((UnsecuredLayoutsPageBase)this).Web, ((Control)(object)this).ViewState));
		m_overrideThemesLocation = false;
		object obj = ((Control)(object)this).ViewState["__OverrideThemesLocation"];
		if (obj != null)
		{
			m_overrideThemesLocation = (bool)obj;
		}
		m_layoutUrl = ((Page)this).Request["layoutUrl"];
		m_newThemedCssFolderUrl = ((Page)this).Request["newThemedCssFolderUrl"];
		m_shareGenerated = ((Page)this).Request["shareGenerated"];
		m_shareGenerated = (string.IsNullOrEmpty(m_shareGenerated) ? "TRUE" : m_shareGenerated.ToUpperInvariant());
		m_themeUrl = ((Page)this).Request["themeUrl"];
		m_imageUrl = ((Page)this).Request["imageUrl"];
		m_themeOutputImageUrl = ((Page)this).Request["themeOutputImageUrl"];
		m_fontSchemeUrl = ((Page)this).Request["fontSchemeUrl"];
		m_source = ((Page)this).Request["Source"];
		if (m_overrideThemesLocation)
		{
			m_designGuid = ((Page)this).Request["designGuid"];
			m_designVersion = ((Page)this).Request["designVersion"];
		}
		if (m_layoutUrl == null || !SPUrlUtility.IsUrlRelative(m_layoutUrl) || !((UnsecuredLayoutsPageBase)this).Site.IsValidWebUrl(m_layoutUrl))
		{
			ULS.SendTraceTag(910357u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The layout URL submitted to the design preview  page is invalid.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DesignPreviewInvalidLayoutUrl", new object[0]));
		}
		if (!string.IsNullOrEmpty(m_newThemedCssFolderUrl) && (!SPUrlUtility.IsUrlRelative(m_newThemedCssFolderUrl) || !((UnsecuredLayoutsPageBase)this).Site.IsValidWebUrl(m_newThemedCssFolderUrl)))
		{
			ULS.SendTraceTag(910358u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The new themed CSS URL submitted to the design preview page is invalid.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DesignPreviewInvalidThemeUrl", new object[0]));
		}
		if (!(m_shareGenerated == "TRUE") && !(m_shareGenerated == "FALSE"))
		{
			ULS.SendTraceTag(910359u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The value for shareGenerated that was submitted to the design preview page is invalid.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DesignPreviewInvalidShareGenerated", new object[0]));
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		string text = ((UnsecuredLayoutsPageBase)this).Web.RootFolder.WelcomePage;
		if (string.IsNullOrEmpty(text))
		{
			text = ((UnsecuredLayoutsPageBase)this).Web.WelcomePage;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "/default.aspx";
		}
		string text2 = SPUrlUtility.CombineUrl(((UnsecuredLayoutsPageBase)this).Web.Url, text);
		text2 = DeltaPage.ConvertMDSURLtoRegularURL(text2);
		UriBuilder uriBuilder = new UriBuilder(new Uri(text2));
		NameValueCollection nameValueCollection = new NameValueCollection(3);
		nameValueCollection["MasterPageOverride"] = m_layoutUrl;
		nameValueCollection["ThemeOverride"] = (string.IsNullOrEmpty(m_newThemedCssFolderUrl) ? "none" : m_newThemedCssFolderUrl);
		nameValueCollection["ShareGenerated"] = m_shareGenerated;
		uriBuilder.Query = SPUtility.BuildQueryString(nameValueCollection);
		string text3 = string.Format(CultureInfo.InvariantCulture, "DesignPreviewOnLoad(\"{0}\");", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(uriBuilder.ToString()) });
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__WSS_DESIGNPREVIEW_PREVIEWURL__", text3);
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		string newThemedCssFolderUrl = m_newThemedCssFolderUrl;
		string webThemedCssFolderUrl = ((UnsecuredLayoutsPageBase)this).Web.AllProperties["DesignPreviewThemedCssFolderUrl"] as string;
		if (newThemedCssFolderUrl != null && !newThemedCssFolderUrl.Equals(webThemedCssFolderUrl))
		{
			ULS.SendTraceTag(910360u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "The value of newThemedCssFolderUrl in the query string does not match the value of SPWeb.AllProperties[\"{0}\"]. This is not allowed.", new object[1] { "DesignPreviewThemedCssFolderUrl" });
			throw new InvalidOperationException();
		}
		if (!m_shareGenerated.Equals("TRUE") && !string.IsNullOrEmpty(webThemedCssFolderUrl))
		{
			ThemingSecurity.ElevatePrivileges(((UnsecuredLayoutsPageBase)this).Web, (Action<SPWeb, SPSite>)delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				ThmxTheme.DeleteThemeFiles(elevatedWeb, webThemedCssFolderUrl);
			});
		}
		NameValueCollection nameValueCollection = new NameValueCollection(7);
		nameValueCollection["masterUrl"] = m_layoutUrl;
		nameValueCollection["themeUrl"] = m_themeUrl;
		nameValueCollection["imageUrl"] = m_imageUrl;
		nameValueCollection["fontSchemeUrl"] = m_fontSchemeUrl;
		if (m_designGuid != null && m_designVersion != null && Guid.TryParse(m_designGuid, out var _) && Version.TryParse(m_designVersion.Replace("v", ""), out var _))
		{
			nameValueCollection["designGuid"] = m_designGuid;
			nameValueCollection["designVersion"] = m_designVersion;
		}
		if (m_source != null)
		{
			nameValueCollection["Source"] = m_source;
		}
		SPUtility.Redirect("DesignBuilder.aspx", (SPRedirectFlags)261, ((Control)(object)this).Context, SPUtility.BuildQueryString(nameValueCollection));
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		CodeToRunWithElevatedSite val = null;
		CodeToRunWithElevatedSite val2 = null;
		string newThemedCssFolderUrl = m_newThemedCssFolderUrl;
		string text = ((UnsecuredLayoutsPageBase)this).Web.AllProperties["DesignPreviewThemedCssFolderUrl"] as string;
		if (newThemedCssFolderUrl != null && !newThemedCssFolderUrl.Equals(text))
		{
			ULS.SendTraceTag(910361u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "The value of newThemedCssFolderUrl in the query string does not match the value of SPWeb.AllProperties[\"{0}\"]. This is not allowed.", new object[1] { "DesignPreviewThemedCssFolderUrl" });
			throw new InvalidOperationException();
		}
		string layoutUrl = m_layoutUrl;
		string webLayoutUrl = ((UnsecuredLayoutsPageBase)this).Web.AllProperties["DesignPreviewLayoutUrl"] as string;
		if (layoutUrl != null && !layoutUrl.Equals(webLayoutUrl))
		{
			ULS.SendTraceTag(910362u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "The value of layoutUrl in the query string does not match the value of SPWeb.AllProperties[\"{0}\"]. This is not allowed.", new object[1] { "DesignPreviewLayoutUrl" });
			throw new InvalidOperationException();
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		string decodedWebLayoutUrl = SPEncode.UrlDecodeAsUrl(webLayoutUrl);
		bool shouldSetMasterUrl = ((Control)(object)this).ViewState["__ApplyMasterpageSettingToSystemMasterpage"] == null || (bool)((Control)(object)this).ViewState["__ApplyMasterpageSettingToSystemMasterpage"];
		DesignPreviewSaveData val3 = new DesignPreviewSaveData(((UnsecuredLayoutsPageBase)this).Web, decodedWebLayoutUrl, shouldSetMasterUrl, text);
		designPreviewDelegate.CallFormSaveForChildren((object)val3);
		if (!val3.PropertiesAppliedToWeb)
		{
			if (((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1572864) && (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1073741824) || !((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)262144)))
			{
				SPWeb web = ((UnsecuredLayoutsPageBase)this).Web;
				if (val == null)
				{
					val = (CodeToRunWithElevatedSite)delegate(SPSite elevatedSite, SPWeb elevatedWeb)
					{
						elevatedWeb.CustomMasterUrl = decodedWebLayoutUrl;
						if (shouldSetMasterUrl)
						{
							elevatedWeb.MasterUrl = decodedWebLayoutUrl;
						}
						elevatedWeb.Update();
					};
				}
				SPSecurity.RunWithElevatedSiteAndWeb(web, val);
			}
			else
			{
				((UnsecuredLayoutsPageBase)this).Web.CustomMasterUrl = decodedWebLayoutUrl;
				if (shouldSetMasterUrl)
				{
					((UnsecuredLayoutsPageBase)this).Web.MasterUrl = decodedWebLayoutUrl;
				}
				((UnsecuredLayoutsPageBase)this).Web.Update();
			}
			SPTheme.ApplyGeneratedTheme(((UnsecuredLayoutsPageBase)this).Web, text, ((UnsecuredLayoutsPageBase)this).Web.ThemedCssFolderUrl);
		}
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)262144))
		{
			SPWeb web2 = ((UnsecuredLayoutsPageBase)this).Web;
			if (val2 == null)
			{
				val2 = (CodeToRunWithElevatedSite)delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					UpdateCurrentComposedLookItem(elevatedWeb, webLayoutUrl);
				};
			}
			SPSecurity.RunWithElevatedSiteAndWeb(web2, val2);
		}
		else
		{
			UpdateCurrentComposedLookItem(((UnsecuredLayoutsPageBase)this).Web, webLayoutUrl);
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)277, ((Control)(object)this).Context);
	}

	private void UpdateCurrentComposedLookItem(SPWeb web, string webLayoutUrl)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SPList catalog = web.GetCatalog((SPListTemplateType)124);
		if (catalog == null)
		{
			ULS.SendTraceTag(910363u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Cannot find design gallery.");
			throw new SPException();
		}
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.Query = "<Where><Eq><FieldRef Name='DisplayOrder'/><Value Type='Number'>0</Value></Eq></Where>";
		val.ViewFields = "<FieldRef Name='DisplayOrder'/>";
		val.ViewFieldsOnly = true;
		SPListItemCollection items = catalog.GetItems(val);
		if (((SPBaseCollection)items).Count == 1)
		{
			((SPItem)items[0]).Delete();
		}
		SPListItem val2 = catalog.AddItem();
		((SPItem)val2)["Name"] = SPResource.GetString(CultureInfo.CurrentUICulture, "DesignGalleryCurrentItemName", new object[0]);
		((SPItem)val2)["Title"] = SPResource.GetString(CultureInfo.CurrentUICulture, "DesignGalleryCurrentItemName", new object[0]);
		((SPItem)val2)["MasterPageUrl"] = webLayoutUrl;
		((SPItem)val2)["ThemeUrl"] = m_themeUrl;
		((SPItem)val2)["ImageUrl"] = m_themeOutputImageUrl;
		((SPItem)val2)["FontSchemeUrl"] = ((string.IsNullOrEmpty(m_fontSchemeUrl) || m_fontSchemeUrl.Equals("default", StringComparison.OrdinalIgnoreCase)) ? string.Empty : m_fontSchemeUrl);
		((SPItem)val2)["DisplayOrder"] = 0;
		designPreviewPackageDelegate.CallFormSaveForChildren((object)Tuple.Create<SPWeb, StateBag, SPListItem>(((UnsecuredLayoutsPageBase)this).Web, ((Control)(object)this).ViewState, val2));
		((SPItem)val2).Update();
	}
}
