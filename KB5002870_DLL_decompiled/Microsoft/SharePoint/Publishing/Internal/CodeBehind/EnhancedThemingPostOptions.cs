using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Serialization;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class EnhancedThemingPostOptions : UserControl, IFormDelegateControlSource, ICallbackEventHandler
{
	internal struct CallbackEventArgument
	{
		private string method;

		private object[] args;

		public string Method
		{
			get
			{
				return method;
			}
			set
			{
				method = value;
			}
		}

		public object[] Args
		{
			get
			{
				return args;
			}
			set
			{
				args = value;
			}
		}
	}

	internal const string TemplateThemeFileName = "Template.thmx";

	internal const string CustomThemeFolderUrl = "_themes";

	internal const string CustomThemeFileName = "Custom.thmx";

	internal const string CustomThemeName = "Custom";

	internal const string CustomPreviewThemeFileName = "CustomPreview.thmx";

	protected string webThemeUrl;

	protected ThmxTheme customTheme;

	protected EnhancedThemingPreOptions preOptions;

	protected HtmlSelect thmxThemes;

	protected internal HtmlInputHidden customThemeDirty;

	protected internal HtmlInputHidden dark1;

	protected internal HtmlInputHidden light1;

	protected internal HtmlInputHidden dark2;

	protected internal HtmlInputHidden light2;

	protected internal HtmlInputHidden accent1;

	protected internal HtmlInputHidden accent2;

	protected internal HtmlInputHidden accent3;

	protected internal HtmlInputHidden accent4;

	protected internal HtmlInputHidden accent5;

	protected internal HtmlInputHidden accent6;

	protected internal HtmlInputHidden hlink;

	protected internal HtmlInputHidden folHlink;

	protected internal HtmlSelect font1;

	protected internal HtmlSelect font2;

	protected InputFormSection customizeThemeSection;

	protected HtmlInputButton preview;

	protected InputFormSection applyThemeSection;

	protected HtmlInputRadioButton onlyThis;

	protected HtmlInputRadioButton thisAndBelow;

	private CallbackEventArgument eventArgument;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		foreach (Control control in Parent.Parent.Controls)
		{
			if (control.Controls.Count > 0 && control.Controls[0] is EnhancedThemingPreOptions enhancedThemingPreOptions)
			{
				preOptions = enhancedThemingPreOptions;
				break;
			}
		}
		thmxThemes = Page.FindControl("ctl00$placeholderMain$ctl01$thmxThemes") as HtmlSelect;
		SPWeb web = SPContext.Current.Web;
		webThemeUrl = ThmxTheme.GetThemeUrlForWeb(web);
		string customThemeServerRelativeUrl = GetCustomThemeServerRelativeUrl(web, "Custom.thmx");
		customTheme = ThmxTheme.Open(SPContext.Current.Site, customThemeServerRelativeUrl);
		if (!base.IsPostBack)
		{
			if (webThemeUrl != null)
			{
				thmxThemes.Value = webThemeUrl;
			}
			font1.DataSource = new InstalledFontCollection().Families;
			font1.DataTextField = "Name";
			font1.DataValueField = "Name";
			font1.DataBind();
			font2.DataSource = new InstalledFontCollection().Families;
			font2.DataTextField = "Name";
			font2.DataValueField = "Name";
			font2.DataBind();
			ThmxTheme val = null;
			val = ((webThemeUrl == null) ? ThmxTheme.Open(GetTemplateThemeFileStream(SPContext.Current.Site)) : ThmxTheme.Open(SPContext.Current.Site, webThemeUrl));
			if (val != null)
			{
				dark1.Value = ColorTranslator.ToHtml(val.DarkColor1.DefaultColor);
				light1.Value = ColorTranslator.ToHtml(val.LightColor1.DefaultColor);
				dark2.Value = ColorTranslator.ToHtml(val.DarkColor2.DefaultColor);
				light2.Value = ColorTranslator.ToHtml(val.LightColor2.DefaultColor);
				accent1.Value = ColorTranslator.ToHtml(val.AccentColor1.DefaultColor);
				accent2.Value = ColorTranslator.ToHtml(val.AccentColor2.DefaultColor);
				accent3.Value = ColorTranslator.ToHtml(val.AccentColor3.DefaultColor);
				accent4.Value = ColorTranslator.ToHtml(val.AccentColor4.DefaultColor);
				accent5.Value = ColorTranslator.ToHtml(val.AccentColor5.DefaultColor);
				accent6.Value = ColorTranslator.ToHtml(val.AccentColor6.DefaultColor);
				hlink.Value = ColorTranslator.ToHtml(val.HyperlinkColor.DefaultColor);
				folHlink.Value = ColorTranslator.ToHtml(val.FollowedHyperlinkColor.DefaultColor);
				if (font1.Items.FindByValue(val.MajorFont.LatinFontFace.Name) == null)
				{
					font1.Items.Add(new ListItem(val.MajorFont.LatinFontFace.Name, val.MajorFont.LatinFontFace.Name));
				}
				font1.Value = val.MajorFont.LatinFontFace.Name;
				if (font2.Items.FindByValue(val.MinorFont.LatinFontFace.Name) == null)
				{
					font2.Items.Add(new ListItem(val.MinorFont.LatinFontFace.Name, val.MinorFont.LatinFontFace.Name));
				}
				font2.Value = val.MinorFont.LatinFontFace.Name;
			}
		}
		if (web.Site.Features[FeatureIds.PublishingResources] != null)
		{
			if (preOptions.inheritTheme.Checked)
			{
				thmxThemes.Disabled = true;
			}
		}
		else
		{
			((Control)(object)applyThemeSection).Visible = false;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		SPPageContentManager.RegisterStartupScript(Page, typeof(EnhancedThemingPostOptions), ClientID, "function init_" + ClientID + "() {$create(SP.UI.Publishing.LayoutsPages.EnhancedThemingOptions, { inheritTheme: $get('" + preOptions.inheritTheme.ClientID + "'), selectTheme: $get('" + preOptions.selectTheme.ClientID + "'), customizeThemeSection: $get('" + ((Control)(object)customizeThemeSection).ClientID + "'), dark1: $get('" + dark1.ClientID + "'), light1: $get('" + light1.ClientID + "'), dark2: $get('" + dark2.ClientID + "'), light2: $get('" + light2.ClientID + "'), accent1: $get('" + accent1.ClientID + "'), accent2: $get('" + accent2.ClientID + "'), accent3: $get('" + accent3.ClientID + "'), accent4: $get('" + accent4.ClientID + "'), accent5: $get('" + accent5.ClientID + "'), accent6: $get('" + accent6.ClientID + "'), hlink: $get('" + hlink.ClientID + "'), folHlink: $get('" + folHlink.ClientID + "'), font1: $get('" + font1.ClientID + "'), font2: $get('" + font2.ClientID + "'), previewButton: $get('" + preview.ClientID + "')}, null, null, $get('" + customThemeDirty.ClientID + "'));}ExecuteOrDelayUntilScriptLoaded(init_" + ClientID + ", 'sp.js');\n");
	}

	public void OnFormInit(object objOfInterest)
	{
	}

	public void OnFormSave(object objOfInterest)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPWeb web = (SPWeb)((objOfInterest is SPWeb) ? objOfInterest : null);
		if (web.Site.Features[FeatureIds.PublishingResources] == null)
		{
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected O, but got Unknown
				SPSite val2 = null;
				SPWeb val3 = null;
				try
				{
					val2 = new SPSite(web.Site.ID);
					val3 = val2.OpenWeb(web.ID);
					PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val3);
					if (preOptions.inheritTheme.Checked && !publishingWeb.ThemedCssFolderUrl.IsInheriting)
					{
						publishingWeb.ThemedCssFolderUrl.SetInherit(inherit: true, thisAndBelow.Checked);
					}
					else if (!preOptions.inheritTheme.Checked)
					{
						publishingWeb.ThemedCssFolderUrl.SetValue(publishingWeb.Web.ThemedCssFolderUrl, thisAndBelow.Checked);
					}
				}
				finally
				{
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
	}

	protected string WriteCustomJsonTheme()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ThmxTheme val = null;
		val = ((customTheme == null) ? ThmxTheme.Open(GetTemplateThemeFileStream(SPContext.Current.Site)) : customTheme);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.RegisterConverters(new JavaScriptConverter[1]
		{
			new JavaScriptColorConverter()
		});
		string customThemeServerRelativeUrl = GetCustomThemeServerRelativeUrl(SPContext.Current.Web, "Custom.thmx");
		stringBuilder.Append("themes['" + SPHttpUtility.EcmaScriptStringLiteralEncode(customThemeServerRelativeUrl) + "'] = ");
		javaScriptSerializer.Serialize(val, stringBuilder);
		stringBuilder.Append(";");
		return stringBuilder.ToString();
	}

	internal static string GetCustomThemeServerRelativeUrl(SPWeb web, string customThemeFileName)
	{
		return SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUrlUtility.CombineUrl("_themes", customThemeFileName));
	}

	internal static ThmxTheme GetCustomThemeForWrite(SPWeb web, string customThemeFileName)
	{
		string customThemeServerRelativeUrl = GetCustomThemeServerRelativeUrl(SPContext.Current.Web, customThemeFileName);
		SPFile val = web.GetFile(customThemeServerRelativeUrl);
		if (!val.Exists)
		{
			SPFolder subFolder = SPFolderHierarchy.GetSubFolder(web.RootFolder, "_themes", fEnsure: true);
			using Stream stream = GetTemplateThemeFileStream(web.Site);
			val = subFolder.Files.Add(customThemeFileName, stream);
		}
		return ThmxTheme.Open(val, false, FileMode.Open, FileAccess.ReadWrite);
	}

	internal static Stream GetTemplateThemeFileStream(SPSite site)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		string path = Path.Combine(site.Features[FeatureIds.EnhancedTheming].Definition.RootDirectory, "Template.thmx");
		Stream stream = null;
		if (File.Exists(path))
		{
			return File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		throw new SPException(Resources.GetString("ErrorUnableToFetchTemplateThemeFile"));
	}

	internal void UpdateThemeFromForm(ThmxTheme themeToUpdate)
	{
		themeToUpdate.DarkColor1.DefaultColor = ColorTranslator.FromHtml(dark1.Value);
		themeToUpdate.LightColor1.DefaultColor = ColorTranslator.FromHtml(light1.Value);
		themeToUpdate.DarkColor2.DefaultColor = ColorTranslator.FromHtml(dark2.Value);
		themeToUpdate.LightColor2.DefaultColor = ColorTranslator.FromHtml(light2.Value);
		themeToUpdate.AccentColor1.DefaultColor = ColorTranslator.FromHtml(accent1.Value);
		themeToUpdate.AccentColor2.DefaultColor = ColorTranslator.FromHtml(accent2.Value);
		themeToUpdate.AccentColor3.DefaultColor = ColorTranslator.FromHtml(accent3.Value);
		themeToUpdate.AccentColor4.DefaultColor = ColorTranslator.FromHtml(accent4.Value);
		themeToUpdate.AccentColor5.DefaultColor = ColorTranslator.FromHtml(accent5.Value);
		themeToUpdate.AccentColor6.DefaultColor = ColorTranslator.FromHtml(accent6.Value);
		themeToUpdate.HyperlinkColor.DefaultColor = ColorTranslator.FromHtml(hlink.Value);
		themeToUpdate.FollowedHyperlinkColor.DefaultColor = ColorTranslator.FromHtml(folHlink.Value);
		themeToUpdate.MajorFont.LatinFontFace = ThemeFontFace.Create(font1.Value);
		themeToUpdate.MinorFont.LatinFontFace = ThemeFontFace.Create(font2.Value);
		themeToUpdate.Save();
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		this.eventArgument = javaScriptSerializer.Deserialize<CallbackEventArgument>(eventArgument);
	}

	public string GetCallbackResult()
	{
		if (eventArgument.Method == null || (string.Compare(eventArgument.Method, "GetShadesForColor", StringComparison.Ordinal) != 0 && string.Compare(eventArgument.Method, "PrepareForThemePreview", StringComparison.Ordinal) != 0))
		{
			throw new InvalidOperationException(Resources.GetFormattedString("ErrorUnknownCallbackMethod", eventArgument.Method));
		}
		SPUtility.ValidateFormDigest();
		try
		{
			object obj = GetType().InvokeMember(eventArgument.Method, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.InvokeMethod, null, this, eventArgument.Args, CultureInfo.InvariantCulture);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.RegisterConverters(new JavaScriptConverter[1]
			{
				new JavaScriptColorConverter()
			});
			return javaScriptSerializer.Serialize(obj);
		}
		catch (MissingMethodException innerException)
		{
			throw new InvalidOperationException(Resources.GetFormattedString("ErrorUnknownCallbackMethod", eventArgument.Method), innerException);
		}
	}

	public static IEnumerable<Color> GetShadesForColor(string htmlColor)
	{
		Color color = ColorTranslator.FromHtml(htmlColor);
		return ThemeColor.GetShadesForColor(color);
	}

	public void PrepareForThemePreview(string themeUrl)
	{
		if (string.IsNullOrEmpty(themeUrl))
		{
			return;
		}
		string customThemeServerRelativeUrl = GetCustomThemeServerRelativeUrl(SPContext.Current.Web, "Custom.thmx");
		if (themeUrl.Equals(customThemeServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			ThmxTheme customThemeForWrite = GetCustomThemeForWrite(SPContext.Current.Web, "CustomPreview.thmx");
			try
			{
				UpdateThemeFromForm(customThemeForWrite);
				customThemeForWrite.GenerateThemedStyles(true, SPContext.Current.Web);
				return;
			}
			finally
			{
				((IDisposable)customThemeForWrite)?.Dispose();
			}
		}
		ThmxTheme val = ThmxTheme.Open(SPContext.Current.Site, themeUrl);
		try
		{
			val.GenerateThemedStyles(true, SPContext.Current.Web);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
