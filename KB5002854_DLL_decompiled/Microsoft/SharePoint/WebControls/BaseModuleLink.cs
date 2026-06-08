using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public abstract class BaseModuleLink : SPControl, IModuleLinkForCSP
{
	private const string LoaderContextScriptBlockFormat = "window[\"_spModuleLink\"]={0};";

	protected string baseUrl;

	protected string loaderContextScriptBlock = string.Empty;

	protected string requirePath;

	private static readonly Guid FixOnPremSideBySide = new Guid("71355ABE-F476-4949-9B82-EFED50E6F062");

	public string ManifestName { get; set; }

	public string ScenarioName { get; set; }

	public bool BypassManifestCache
	{
		get
		{
			bool flag = false;
			if (!flag)
			{
				flag = SPBaseManifest.UsingRedirectCookie;
			}
			return flag;
		}
	}

	public string CSPNonce { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
	}

	protected virtual void LoadManifest()
	{
	}

	protected string GetRequireJSPath()
	{
		if (!string.IsNullOrEmpty(requirePath))
		{
			return SPUrlUtility.CombineUrl(baseUrl, requirePath);
		}
		return ScriptLink.GetScriptUrl(Page, "require.js", localizable: false);
	}

	protected override void Render(HtmlTextWriter writer)
	{
	}

	internal static string GetLoaderContextScriptBlock(SPResourceManifest manifest, string manifestName, string scenarioName, bool usingRedirectCookie)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		var obj = new
		{
			buildNumber = ((manifest != null) ? manifest.BuildNumber : string.Empty),
			manifestName = manifestName,
			scenarioName = scenarioName,
			usingRedirectCookie = usingRedirectCookie
		};
		return string.Format(CultureInfo.InvariantCulture, "window[\"_spModuleLink\"]={0};", new object[1] { javaScriptSerializer.Serialize(obj) });
	}

	internal static string GetScriptUrl(SPResourceManifest manifest, string scriptPath)
	{
		if (manifest.Cdns != null || SPBaseManifest.UsingRedirectCookie)
		{
			return scriptPath;
		}
		string value = scriptPath;
		if (!string.IsNullOrEmpty(manifest.ScriptPath))
		{
			scriptPath = SPUrlUtility.CombineUrl(manifest.ScriptPath, scriptPath);
		}
		scriptPath = ScriptLink.GetScriptUrl(scriptPath, localizable: false);
		string text = manifest.DefaultBaseUri.ToString();
		if (SPKillSwitch.IsActivated(FixOnPremSideBySide, "12/05/2017", "FixOnPremSideBySide"))
		{
			if (!string.IsNullOrEmpty(text))
			{
				scriptPath = scriptPath.Substring(text.Length);
			}
		}
		else
		{
			int num = scriptPath.IndexOf(value, StringComparison.OrdinalIgnoreCase);
			if (string.IsNullOrEmpty(text))
			{
				manifest.DefaultBaseUri = new Uri(scriptPath.Substring(0, num), UriKind.Relative);
			}
			scriptPath = scriptPath.Substring(num);
		}
		return scriptPath;
	}

	protected virtual void RenderPreconnectLink(HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(baseUrl) && writer != null)
		{
			if (Uri.TryCreate(baseUrl, UriKind.RelativeOrAbsolute, out var result) && result.IsAbsoluteUri)
			{
				writer.AddAttribute("rel", "preconnect");
				writer.AddAttribute("href", result.Scheme + "://" + result.Host);
				writer.AddAttribute("crossorigin", null);
				writer.RenderBeginTag(HtmlTextWriterTag.Link);
				writer.RenderEndTag();
			}
			else
			{
				ULS.SendTraceTag(34928098u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Error encountered when creating uri from baseUrl {0}.", baseUrl);
			}
		}
	}
}
