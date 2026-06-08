using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteLogoImage : ImageRegistration
{
	private string m_strLogoImageUrl = "";

	private static readonly Dictionary<string, string> s_themableLogoWhitelist = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{
			SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "siteicon.png"),
			"siteicon"
		},
		{
			SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "siteicon-sbw.png"),
			"siteicon-sbw"
		},
		{
			SPUrlUtility.CombineUrl("/", SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "/inc/pwa/images/SiteIcon.png")),
			"pwasiteicon"
		}
	};

	[Editor("System.Web.UI.Design.ImageUrlEditor, System.Web.UI.Design.dll", typeof(UITypeEditor))]
	public string LogoImageUrl
	{
		get
		{
			return m_strLogoImageUrl;
		}
		set
		{
			m_strLogoImageUrl = value;
		}
	}

	public bool DisableTheming { get; set; }

	public string ThemeKey { get; set; }

	internal string DefaultLogoImageUrl => GetThemedLogoIfApplicable(LogoImageUrl);

	internal static SiteLogoImage GetFirstInstanceOnPage(Page page)
	{
		return page.Items[typeof(SiteLogoImage)] as SiteLogoImage;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!DeltaPage.IsStartPage && Page.Items[typeof(SiteLogoImage)] == null)
		{
			Page.Items[typeof(SiteLogoImage)] = this;
		}
		Initialize();
		EnableViewState = false;
	}

	private void Initialize()
	{
		SPWeb sPWeb = null;
		sPWeb = ((Context == null) ? SPControl.GetContextWeb(HttpContext.Current) : SPControl.GetContextWeb(Context));
		if (sPWeb == null)
		{
			return;
		}
		string siteLogoUrl = sPWeb.SiteLogoUrl;
		if (string.IsNullOrEmpty(siteLogoUrl))
		{
			if (string.IsNullOrEmpty(LogoImageUrl))
			{
				ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif";
			}
			else
			{
				ImageUrl = GetThemedLogoIfApplicable(LogoImageUrl);
			}
		}
		else
		{
			ImageUrl = GetThemedLogoIfApplicable(siteLogoUrl);
		}
		if (string.IsNullOrEmpty(sPWeb.SiteLogoDescription))
		{
			if (string.IsNullOrEmpty(AlternateText))
			{
				if (string.IsNullOrEmpty(sPWeb.Title))
				{
					GenerateEmptyAlternateText = true;
				}
				else
				{
					AlternateText = sPWeb.Title;
				}
			}
		}
		else
		{
			AlternateText = sPWeb.SiteLogoDescription;
		}
	}

	private string GetThemedLogoIfApplicable(string logoUrl)
	{
		if (!SPUtility.IsCompatibilityLevel15Up || DisableTheming)
		{
			return logoUrl;
		}
		int num = logoUrl.IndexOf("?", StringComparison.OrdinalIgnoreCase);
		string text = ((num >= 0) ? logoUrl.Substring(0, num) : logoUrl);
		int num2 = text.IndexOf("#", StringComparison.OrdinalIgnoreCase);
		text = ((num2 >= 0) ? text.Substring(0, num2) : text);
		if (s_themableLogoWhitelist.ContainsKey(text))
		{
			return SPUtility.GetThemedImageUrl(logoUrl, s_themableLogoWhitelist[text]);
		}
		if (!string.IsNullOrEmpty(ThemeKey))
		{
			return SPUtility.GetThemedImageUrl(logoUrl, ThemeKey);
		}
		return logoUrl;
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (string.IsNullOrEmpty(ImageUrl))
		{
			Initialize();
		}
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(ImageUrl);
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(AlternateText);
		MdsChromeControl.RegisterPageUpdateJson("{\r\n  \"ImageUrl\" : \"" + text + "\", \r\n  \"AlternateText\" : \"" + text2 + "\" \r\n}", this);
		MdsChromeControl.RegisterPageUpdateFunction("SiteLogoImagePageUpdate(ctrl, data);", this);
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (string.IsNullOrEmpty(ImageUrl))
		{
			Initialize();
		}
		try
		{
			base.Render(output);
		}
		catch (HttpException ex)
		{
			ULS.SendTraceTag(2167129u, (ULSCat)2, (ULSTraceLevel)50, string.Format(CultureInfo.CurrentCulture, "Failed to load Site Logo Image from URL {0}. {1}", new object[2] { ImageUrl, ex.Message }), new object[0]);
			ImageUrl = "/null.png";
			base.Render(output);
		}
	}
}
