using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DesignEditor : LayoutsPageBase
{
	private const string KeySelectedPalette = "hidSelectedPalette";

	private const string KeySelectedImage = "hidSelectedImage";

	private const string KeySelectedLayout = "hidSelectedLayout";

	private const string KeySelectedFontScheme = "hidSelectedFontScheme";

	private const string KeySelectedLayoutDefaultTheme = "hidSelectedLayoutDefaultTheme";

	private const string KeySelectedLayoutDefaultFontScheme = "hidSelectedLayoutDefaultFontScheme";

	private const string SPCommonThemeKey = "spcommon";

	private const string DesignGuidPropertyName = "DesignGuid";

	private const string DesignVersionPropertyName = "DesignVersion";

	protected SPDirectionalHoverLinkButton btnLivePreview;

	protected DelegateControl designBuilderDelegate;

	protected ClusteredDirectionalImage imgBackToGalleryArrow;

	protected ClusteredDirectionalImage imgLivePreviewArrow;

	private bool m_shareGenerated;

	private string m_masterUrl;

	private string m_themeUrl;

	private string m_imageUrl;

	private string m_fontSchemeUrl;

	private string m_designGuid;

	private string m_designVersion;

	private bool m_overrideThemesLocation;

	public string DesignGuid
	{
		get
		{
			if (((Control)(object)this).ViewState["DesignGuid"] != null)
			{
				return (string)((Control)(object)this).ViewState["DesignGuid"];
			}
			return string.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["DesignGuid"] = value;
		}
	}

	public string DesignVersion
	{
		get
		{
			if (((Control)(object)this).ViewState["DesignVersion"] != null)
			{
				return (string)((Control)(object)this).ViewState["DesignVersion"];
			}
			return string.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["DesignVersion"] = value;
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1769505;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		designBuilderDelegate.CallFormInitForChildren((object)Tuple.Create<SPWeb, StateBag>(((UnsecuredLayoutsPageBase)this).Web, ((Control)(object)this).ViewState));
		m_overrideThemesLocation = false;
		object obj = ((Control)(object)this).ViewState["__OverrideThemesLocation"];
		if (obj != null)
		{
			m_overrideThemesLocation = (bool)obj;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		PrepareArrowImages();
		ThemingUtils.HideRibbonForPage(((Control)(object)this).Page);
		RegisterDesignGalleryHashScript();
		ParseQueryStringVariables();
		RegisterInitCUIScript();
		RegisterImagePickerScript();
	}

	private void PrepareArrowImages()
	{
		if (imgBackToGalleryArrow != null)
		{
			((Image)(object)imgBackToGalleryArrow).ImageUrl = SPUtility.GetThemedImageUrl(((Image)(object)imgBackToGalleryArrow).ImageUrl, "spcommon");
		}
		if (imgLivePreviewArrow != null)
		{
			((Image)(object)imgLivePreviewArrow).ImageUrl = SPUtility.GetThemedImageUrl(((Image)(object)imgLivePreviewArrow).ImageUrl, "spcommon");
		}
	}

	private void RegisterDesignGalleryHashScript()
	{
		string designDataUrlScript = ThemingUtils.GetDesignDataUrlScript(((UnsecuredLayoutsPageBase)this).Web, ((Control)(object)this).ViewState);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "DesignGalleryHashCode", designDataUrlScript);
	}

	private void ParseQueryStringVariables()
	{
		m_masterUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "masterUrl");
		m_themeUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "themeUrl");
		m_imageUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "imageUrl");
		m_fontSchemeUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "fontSchemeUrl");
		if (m_overrideThemesLocation)
		{
			m_designGuid = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "designGuid");
			m_designVersion = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "designVersion");
			DesignGuid = m_designGuid;
			DesignVersion = m_designVersion;
		}
		if (m_masterUrl != null && m_themeUrl != null)
		{
			string text = (string.IsNullOrEmpty(m_fontSchemeUrl) ? "null" : ((!m_fontSchemeUrl.Equals("default", StringComparison.OrdinalIgnoreCase)) ? ('"' + SPHttpUtility.EcmaScriptStringLiteralEncode(m_fontSchemeUrl) + '"') : "\"default\""));
			StringBuilder stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "var g_desbld_masterUrl=\"{0}\", g_desbld_themeUrl=\"{1}\", g_desbld_fontSchemeUrl={2};", new object[3]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(m_masterUrl),
				SPHttpUtility.EcmaScriptStringLiteralEncode(m_themeUrl),
				text
			}));
			if (m_designGuid != null && m_designVersion != null && Guid.TryParse(m_designGuid, out var result) && Version.TryParse(m_designVersion.Replace("v", ""), out var _))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "var g_desbld_designGuid=\"{0}\", g_desbld_designVersion=\"{1}\";", new object[2]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(result.ToString("D")),
					SPHttpUtility.EcmaScriptStringLiteralEncode(m_designVersion)
				});
			}
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__WSS_DESIGNBUILDER_DESIGNVARIABLES__", stringBuilder.ToString());
		}
		else
		{
			SPUtility.Redirect("DesignGallery.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	private void RegisterInitCUIScript()
	{
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		string text = currentUICulture.Name.ToLowerInvariant();
		string numberDecimalSeparator = currentUICulture.NumberFormat.NumberDecimalSeparator;
		string text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue", new object[0]);
		string text3 = ((!string.IsNullOrEmpty(m_imageUrl)) ? ('"' + SPHttpUtility.EcmaScriptStringLiteralEncode(m_imageUrl) + '"') : "null");
		string format = "\r\nEnsureScriptFunc(\"ribbon\", \"SP.Ribbon.PageManager\", function() {{\r\n    SP.Ribbon.DesignBuilderPageComponent.registerWithPageManager();\r\n    InitializeDesignBuilderCUI(\"{0}\", \"{1}\", \"{2}\", \"{3}\");\r\n    DesignBuilderOnLoad({4});\r\n}});\r\n";
		format = string.Format(CultureInfo.InvariantCulture, format, SPHttpUtility.EcmaScriptStringLiteralEncode(currentUICulture.LCID.ToString(CultureInfo.InvariantCulture)), SPHttpUtility.EcmaScriptStringLiteralEncode(text), SPHttpUtility.EcmaScriptStringLiteralEncode(numberDecimalSeparator), SPHttpUtility.EcmaScriptStringLiteralEncode(text2), text3);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__WSS_DESIGNBUILDER_INITCUI__", format);
	}

	private void RegisterImagePickerScript()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		SPList val = null;
		bool allowUnsafeUpdates = ((UnsecuredLayoutsPageBase)this).Web.AllowUnsafeUpdates;
		try
		{
			((UnsecuredLayoutsPageBase)this).Web.AllowUnsafeUpdates = true;
			val = ((UnsecuredLayoutsPageBase)this).Web.Lists.EnsureSiteAssetsLibrary();
		}
		finally
		{
			((UnsecuredLayoutsPageBase)this).Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		if (val == null)
		{
			ULS.SendTraceTag(910345u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Cannot find or create Site Assets library");
			throw new SPException();
		}
		string serverRelativeUrl = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
		serverRelativeUrl = (serverRelativeUrl.Equals("/", StringComparison.OrdinalIgnoreCase) ? string.Empty : serverRelativeUrl);
		string url = val.RootFolder.Url;
		url = (url.StartsWith("/", StringComparison.OrdinalIgnoreCase) ? url : ("/" + url));
		string text = SPUrlUtility.CombineUrl(serverRelativeUrl, url);
		text = (text.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? text : (text + "/"));
		bool flag = val.DoesUserHavePermissionsForUI((SPBasePermissions)2);
		string format = "\r\nvar ctx = {{}};\r\nctx.ListSchema = {{}};\r\nctx.ListSchema.ListRight_AddListItems = {0};\r\nvar g_desbld_imageFolderServerRelativeUrl = \"{1}\";\r\nEnsureScriptFunc(\"{2}\", \"registerDragUpload\", function() {{\r\n    InitializeDesignBuilderImageControl(\"{3}\", \"{4}\", \"{5}\", \"{6}\");\r\n}});\r\n";
		format = string.Format(CultureInfo.InvariantCulture, format, flag ? "\"1\"" : "null", SPHttpUtility.EcmaScriptStringLiteralEncode(text), SPHttpUtility.EcmaScriptStringLiteralEncode("DragDrop.js"), SPHttpUtility.EcmaScriptStringLiteralEncode(((UnsecuredLayoutsPageBase)this).Web.Site.ServerUrl), SPHttpUtility.EcmaScriptStringLiteralEncode(serverRelativeUrl), SPHttpUtility.EcmaScriptStringLiteralEncode(val.InternalName), SPHttpUtility.EcmaScriptStringLiteralEncode(url));
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "DragDrop.js", false);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__WSS_DESIGNBUILDER_INITIMAGEPICKER__", format);
	}

	protected void BtnLivePreview_Click(object sender, EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPLongOperation.Begin((BeginOperation)delegate(SPLongOperation longOperation)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
			}
			string text = ((Page)this).Request.Params["hidSelectedPalette"];
			string text2 = ((Page)this).Request.Params["hidSelectedImage"];
			string text3 = ((Page)this).Request.Params["hidSelectedLayout"];
			string text4 = ((Page)this).Request.Params["hidSelectedLayoutDefaultTheme"];
			string text5 = ((Page)this).Request.Params["hidSelectedFontScheme"];
			string value = ((Page)this).Request.Params["hidSelectedLayoutDefaultFontScheme"];
			text2 = (text2.Equals("none", StringComparison.OrdinalIgnoreCase) ? string.Empty : text2);
			if (text5.Equals("default", StringComparison.OrdinalIgnoreCase) || text5.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				text5 = null;
			}
			if (!SPUrlUtility.IsUrlRelative(text))
			{
				ULS.SendTraceTag(910346u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The palette URI passed to the Design Builder was invalid. It must be a well-formed relative URI.");
				throw new SPException();
			}
			if (!string.IsNullOrEmpty(text2) && !SPUrlUtility.IsUrlRelative(text2))
			{
				ULS.SendTraceTag(1407011u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The image URI passed to the Design Builder was invalid. It must be a well-formed relative URI.");
				throw new SPException();
			}
			if (!SPUrlUtility.IsUrlRelative(text3))
			{
				ULS.SendTraceTag(1407040u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The layout URI passed to the Design Builder was invalid. It must be a well-formed relative URI.");
				throw new SPException();
			}
			if (!string.IsNullOrEmpty(text5) && !SPUrlUtility.IsUrlRelative(text5))
			{
				ULS.SendTraceTag(1407041u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The font scheme URI passed to the Design Builder was invalid. It must be a well-formed relative URI.");
				throw new SPException();
			}
			text = SPEncode.UrlDecodeAsUrl(text);
			text3 = SPEncode.UrlDecodeAsUrl(text3);
			text4 = SPEncode.UrlDecodeAsUrl(text4);
			if (!string.IsNullOrEmpty(text5))
			{
				text5 = SPEncode.UrlDecodeAsUrl(text5);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = SPEncode.UrlDecodeAsUrl(text2);
			}
			EnsureMasterPageIsValid(text3);
			string text6 = string.Empty;
			bool flag = text.Equals(text4, StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(text2) && null == text5;
			string themeOutputImageUrl = string.Empty;
			if (flag)
			{
				text = text4;
			}
			else
			{
				text6 = CreateThemeAndGenerateThemedFiles(text, text2, text5, out themeOutputImageUrl);
			}
			designBuilderDelegate.CallFormSaveForChildren((object)((UnsecuredLayoutsPageBase)this).Web);
			SetPreviewPropertiesOnWeb(text6, text3);
			NameValueCollection nameValueCollection = new NameValueCollection(10)
			{
				["layoutUrl"] = text3,
				["newThemedCssFolderUrl"] = text6,
				["shareGenerated"] = m_shareGenerated.ToString(CultureInfo.InvariantCulture),
				["themeUrl"] = text,
				["imageUrl"] = (string.IsNullOrEmpty(text2) ? "none" : text2),
				["fontSchemeUrl"] = (string.IsNullOrEmpty(text5) ? "default" : text5)
			};
			if (m_overrideThemesLocation)
			{
				nameValueCollection["designGuid"] = DesignGuid;
				nameValueCollection["designVersion"] = DesignVersion;
			}
			if (!flag && !string.IsNullOrEmpty(themeOutputImageUrl))
			{
				nameValueCollection["themeOutputImageUrl"] = SPUrlUtility.CombineUrl(text6, themeOutputImageUrl);
			}
			string value2 = ((Page)this).Request["Source"];
			if (!string.IsNullOrEmpty(value2))
			{
				nameValueCollection["Source"] = value2;
			}
			longOperation.End("DesignPreview.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, SPUtility.BuildQueryString(nameValueCollection));
		});
	}

	private void EnsureMasterPageIsValid(string layoutUrl)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPFile val = (SPKillSwitch.IsActivated(new Guid("EFE40730-822B-4140-B741-98F801D6E130"), "09/05/2016", "Use SPResourcePath KillSwitch") ? ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb.GetFile(layoutUrl) : ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb.GetFile(SPResourcePath.FromDecodedUrl(layoutUrl)));
			if (val == null || !val.Exists)
			{
				throw new FileNotFoundException();
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(910347u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (Exception)ex, "The layout URL submitted to the Design Builder is invalid.", new object[0]);
			throw new SPException();
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendExceptionTag(910348u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (Exception)ex2, "The layout URL submitted to the Design Builder refers to a file that cannot be found.", new object[0]);
			throw new SPException();
		}
	}

	private string CreateThemeAndGenerateThemedFiles(string paletteUrl, string imageUrl, string fontSchemeUrl, out string themeOutputImageUrl)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		SPTheme val = null;
		string empty = string.Empty;
		SPFile val2 = null;
		try
		{
			SPWeb val3;
			if (paletteUrl.StartsWith(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				val3 = ((UnsecuredLayoutsPageBase)this).Web;
			}
			else
			{
				if (!paletteUrl.StartsWith(((UnsecuredLayoutsPageBase)this).Site.RootWeb.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(1669337u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The palette URL must be in either the current web or in the site collection root web.");
					throw new SPException();
				}
				val3 = ((UnsecuredLayoutsPageBase)this).Site.RootWeb;
			}
			val2 = (SPKillSwitch.IsActivated(new Guid("B4700AB1-799A-4CC1-AD86-A6853B8E6762"), "09/05/2016", "Use SPResourcePath KillSwitch") ? val3.GetFile(paletteUrl) : val3.GetFile(SPResourcePath.FromDecodedUrl(paletteUrl)));
			if (val2 == null || !val2.Exists)
			{
				ULS.SendTraceTag(1669338u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The palette URL submitted to the Design Builder refers to a file that cannot be found.");
				throw new SPException();
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(910353u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (Exception)ex, "The palette URL submitted to the Design Builder is invalid.", new object[0]);
			throw new SPException();
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendExceptionTag(910354u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (Exception)ex2, "The palette URL submitted to the Design Builder refers to a file that cannot be found.", new object[0]);
			throw new SPException();
		}
		Uri result = null;
		if (!string.IsNullOrEmpty(imageUrl) && !Uri.TryCreate(imageUrl, UriKind.RelativeOrAbsolute, out result))
		{
			ULS.SendTraceTag(1669339u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The image URL submitted to the Design Builder is invalid.");
			throw new SPException();
		}
		SPFile val4 = null;
		try
		{
			if (!string.IsNullOrEmpty(fontSchemeUrl))
			{
				SPWeb val3;
				if (fontSchemeUrl.StartsWith(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
				{
					val3 = ((UnsecuredLayoutsPageBase)this).Web;
				}
				else
				{
					if (!fontSchemeUrl.StartsWith(((UnsecuredLayoutsPageBase)this).Site.RootWeb.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(1669340u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The font scheme URL must be in either the current web or in the site collection root web.");
						throw new SPException();
					}
					val3 = ((UnsecuredLayoutsPageBase)this).Site.RootWeb;
				}
				val4 = (SPKillSwitch.IsActivated(new Guid("A1DD29CF-EF6D-43F7-8EF8-0FF5B0B82838"), "09/05/2016", "Use SPResourcePath KillSwitch") ? val3.GetFile(fontSchemeUrl) : val3.GetFile(SPResourcePath.FromDecodedUrl(fontSchemeUrl)));
				if (val4 == null || !val4.Exists)
				{
					ULS.SendTraceTag(1669341u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "The font scheme URL submitted to the Design Builder refers to a file that cannot be found.");
					throw new SPException();
				}
			}
		}
		catch (ArgumentException ex3)
		{
			ULS.SendExceptionTag(1407043u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (Exception)ex3, "The font scheme URL submitted to the Design Builder is invalid.", new object[0]);
			throw new SPException();
		}
		catch (FileNotFoundException ex4)
		{
			ULS.SendExceptionTag(1407044u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (Exception)ex4, "The font scheme URL submitted to the Design Builder refers to a file that cannot be found.", new object[0]);
			throw new SPException();
		}
		val = SPTheme.Open(SPResource.GetString(CultureInfo.CurrentUICulture, "DesignGalleryCurrentItemName", new object[0]), val2, val4, result);
		m_shareGenerated = true;
		empty = val.ApplyToInternal(((UnsecuredLayoutsPageBase)this).Web, m_shareGenerated, false, (string)null);
		themeOutputImageUrl = (val.BackgroundImageProcessed ? val.BackgroundImageOutputFileName : string.Empty);
		return empty;
	}

	private void SetPreviewPropertiesOnWeb(string newThemedCssFolderUrl, string layoutUrl)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		CodeToRunWithElevatedSite val = null;
		if (((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1572864) && (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1073741824) || !((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)262144)))
		{
			SPWeb web = ((UnsecuredLayoutsPageBase)this).Web;
			if (val == null)
			{
				val = (CodeToRunWithElevatedSite)delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					elevatedWeb.AllProperties["DesignPreviewThemedCssFolderUrl"] = newThemedCssFolderUrl;
					elevatedWeb.AllProperties["DesignPreviewLayoutUrl"] = layoutUrl;
					elevatedWeb.Update();
				};
			}
			SPSecurity.RunWithElevatedSiteAndWeb(web, val);
		}
		else
		{
			((UnsecuredLayoutsPageBase)this).Web.AllProperties["DesignPreviewThemedCssFolderUrl"] = newThemedCssFolderUrl;
			((UnsecuredLayoutsPageBase)this).Web.AllProperties["DesignPreviewLayoutUrl"] = layoutUrl;
			((UnsecuredLayoutsPageBase)this).Web.Update();
		}
	}
}
