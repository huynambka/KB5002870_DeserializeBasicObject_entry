using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ThemeWebForm : WebAdminPageBase
{
	private class RegisterScriptControl : Control
	{
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			ThemeWebForm themeWebForm = (ThemeWebForm)(object)Page;
			SPPageContentManager.RegisterStartupScript(Page, typeof(ThemeWebForm), ((Control)(object)themeWebForm).ClientID, "function init_" + ClientID + "() {$create(SP.Application.UI.ThemeWebPage, { thmxThemes: $get('" + themeWebForm.thmxThemes.ClientID + "')}, null, null, document.body);}ExecuteOrDelayUntilScriptLoaded(init_" + ClientID + ", 'sp.js');\n");
		}
	}

	private const string CurrentlySelectedThemeValue = "_current";

	protected SPThemes dsSPThemes;

	protected HtmlInputHidden themes;

	protected HtmlInputHidden currentTheme;

	protected DataList lstTemplates;

	public string[] sa;

	public string[] sb;

	public string[] sc;

	public string[] sd;

	public int themeIndex;

	public int selectedThemeIndex;

	protected ThmxTheme webThmxTheme;

	protected HtmlSelect thmxThemes;

	protected bool shareGenerated;

	protected HyperLink themeGalleryLink;

	protected StringBuilder jsonThemes;

	protected HashSet<string> blacklistedThemes;

	protected DelegateControl preExtensibility;

	protected DelegateControl postExtensibility;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)524288;

	private void LoadV4Page()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPWeb web = SPContext.Current.Web;
		preExtensibility.CallFormInitForChildren((object)web);
		if (!((Page)(object)this).IsPostBack)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Expected O, but got Unknown
					SPSite val2 = null;
					SPWeb val3 = null;
					ReadOnlyCollection<ThmxTheme> readOnlyCollection = null;
					try
					{
						val2 = new SPSite(web.Site.ID);
						val3 = val2.OpenWeb(web.ID);
						string themeUrlForWeb = ThmxTheme.GetThemeUrlForWeb(val3);
						if (!string.IsNullOrEmpty(themeUrlForWeb))
						{
							webThmxTheme = ThmxTheme.Open(val3.Site, themeUrlForWeb);
						}
						readOnlyCollection = ThmxTheme.GetManagedThemes(val2);
						blacklistedThemes = new HashSet<string>();
						AddThemeToList(SPResource.GetString("DefaultThemeDisableTheming", new object[0]), string.Empty, null, isDefault: true);
						MakeJsonThemes(readOnlyCollection);
						if (webThmxTheme != null && !blacklistedThemes.Contains("_current"))
						{
							AddThemeToList(SPResource.GetString("CurrentlyAppliedTheme", new object[1] { GetThemeTitle(webThmxTheme, includeUrl: false) }), "_current", null, isDefault: false);
						}
						foreach (DisplayTheme displayTheme in GetDisplayThemes(readOnlyCollection))
						{
							AddThemeToList(displayTheme.Title, displayTheme.Url, displayTheme.Description, isDefault: false);
						}
						if (themeUrlForWeb != null)
						{
							thmxThemes.Value = "_current";
						}
					}
					finally
					{
						foreach (ThmxTheme item in readOnlyCollection)
						{
							item.Close();
						}
						if (val3 != null)
						{
							val3.Dispose();
						}
						if (val2 != null)
						{
							val2.Dispose();
						}
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			MakeGalleryLink();
		}
		postExtensibility.CallFormInitForChildren((object)web);
	}

	private void AddThemeToList(string text, string value, string title, bool isDefault)
	{
		ListItem listItem = new ListItem(text, value);
		if (title != null)
		{
			listItem.Attributes.Add("title", title);
		}
		if (isDefault)
		{
			listItem.Selected = true;
		}
		thmxThemes.Items.Add(listItem);
	}

	private void MakeGalleryLink()
	{
		SPList catalog = ((UnsecuredLayoutsPageBase)this).Site.GetCatalog((SPListTemplateType)123, true);
		string defaultViewUrl;
		if (catalog != null && !string.IsNullOrEmpty(defaultViewUrl = catalog.DefaultViewUrl) && !string.IsNullOrEmpty(catalog.Title))
		{
			themeGalleryLink.Text = SPHttpUtility.HtmlEncode(catalog.Title);
			themeGalleryLink.NavigateUrl = SPHttpUtility.UrlPathEncode(defaultViewUrl, false, false);
		}
		else
		{
			themeGalleryLink.Text = SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,themegalleryList;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (((Control)(object)this).Page != null && ((Control)(object)this).Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel <= 14)
		{
			LoadV4Page();
		}
		else
		{
			SPUtility.Redirect("designgallery.aspx", (SPRedirectFlags)5, HttpContext.Current);
		}
	}

	public void Submit1_Click(object sender, EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPLongOperation.Begin((BeginOperation)delegate(SPLongOperation longOperation)
		{
			SPUtility.ValidateFormDigest();
			preExtensibility.CallFormSaveForChildren((object)((UnsecuredLayoutsPageBase)this).Web);
			if (HttpContext.Current.Items.Contains("ShareThemedCss"))
			{
				shareGenerated = (bool)HttpContext.Current.Items["ShareThemedCss"];
			}
			string text = ((Page)(object)this).Request.Params[thmxThemes.Name];
			if ("_current" != text)
			{
				ThmxTheme.SetThemeUrlForWeb(((UnsecuredLayoutsPageBase)this).Web, (!string.IsNullOrEmpty(text)) ? text : null, shareGenerated);
			}
			postExtensibility.CallFormSaveForChildren((object)((UnsecuredLayoutsPageBase)this).Web);
			longOperation.End("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, (string)null);
		});
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((Page)(object)this).Form.Controls.Add(new RegisterScriptControl());
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}

	private IEnumerable<DisplayTheme> GetDisplayThemes(ReadOnlyCollection<ThmxTheme> managedThemes)
	{
		Dictionary<string, DisplayTheme> dictionary = new Dictionary<string, DisplayTheme>();
		List<DisplayTheme> list = new List<DisplayTheme>();
		foreach (ThmxTheme managedTheme in managedThemes)
		{
			if (!blacklistedThemes.Contains(managedTheme.ServerRelativeUrl))
			{
				string themeTitle = GetThemeTitle(managedTheme, includeUrl: false);
				if (dictionary.ContainsKey(themeTitle))
				{
					DisplayTheme displayTheme = dictionary[themeTitle];
					displayTheme.UpdateDisplayTheme(includeUrl: true);
					displayTheme = new DisplayTheme(managedTheme, includeUrl: true);
					list.Add(displayTheme);
				}
				else
				{
					DisplayTheme displayTheme2 = new DisplayTheme(managedTheme, includeUrl: false);
					dictionary.Add(themeTitle, displayTheme2);
					list.Add(displayTheme2);
				}
			}
		}
		return list;
	}

	internal static string GetThemeTitle(ThmxTheme theme, bool includeUrl)
	{
		return GetLocalizedThemeName(theme) + ((!includeUrl) ? string.Empty : (" " + SPResource.GetString("DuplicateThemeTitleUrlParenthesis", new object[1] { theme.ServerRelativeUrl })));
	}

	internal static string GetThemeDescription(ThmxTheme theme)
	{
		if (theme.File != null && theme.File.Exists && theme.File.Item != null)
		{
			try
			{
				return theme.File.Item[SPBuiltInFieldId.Comments] as string;
			}
			catch (ArgumentException)
			{
			}
		}
		return null;
	}

	private static string GetLocalizedThemeName(ThmxTheme theme)
	{
		string text = SPResource.GetString("ThemeName_" + theme.Name.Replace(" ", string.Empty), new object[0]);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return theme.Name;
	}

	protected void MakeJsonThemes(ReadOnlyCollection<ThmxTheme> managedThemes)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (jsonThemes == null)
		{
			jsonThemes = new StringBuilder("var themes = {};");
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.RegisterConverters(new JavaScriptConverter[1] { (JavaScriptConverter)new JavaScriptColorConverter(false) });
		if (webThmxTheme != null)
		{
			try
			{
				WriteJsonTheme("_current", javaScriptSerializer.Serialize(webThmxTheme));
			}
			catch
			{
				blacklistedThemes.Add("_current");
			}
		}
		foreach (ThmxTheme managedTheme in managedThemes)
		{
			try
			{
				WriteJsonTheme(SPHttpUtility.EcmaScriptStringLiteralEncode(managedTheme.ServerRelativeUrl), javaScriptSerializer.Serialize(managedTheme));
			}
			catch
			{
				blacklistedThemes.Add(managedTheme.ServerRelativeUrl);
			}
		}
	}

	private void WriteJsonTheme(string name, string theme)
	{
		jsonThemes.Append("themes['");
		jsonThemes.Append(name);
		jsonThemes.Append("'] = ");
		jsonThemes.Append(theme);
		jsonThemes.Append(";");
	}

	protected string WriteJsonThemes()
	{
		if (jsonThemes != null)
		{
			return jsonThemes.ToString();
		}
		return string.Empty;
	}
}
