using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AppCacheManifestPage : Page
{
	protected ExpFeatureId featureId;

	protected string manifestName;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		base.ContentType = "text/cache-manifest";
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("App Cache Manifest", TaggingUtilities.ReserveTag(8992865u), TaggingUtilities.ReserveTag(8992866u), TaggingUtilities.ReserveTag(8992867u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			bool flag = false;
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "ExpFeature");
			if (!string.IsNullOrEmpty(value) && ((Enum.TryParse<ExpFeatureId>(value, out featureId) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, featureId)) || (SPContext.Current == null && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(featureId))))
			{
				flag = true;
			}
			if (flag)
			{
				manifestName = SPRequestParameterUtility.GetValue<string>(Page.Request, "ManifestName");
				writer.Write("CACHE MANIFEST\n");
				RenderManifest(writer);
				writer.Write("\nNETWORK:\n*\n");
				writer.Write("\nFALLBACK:\n");
			}
			else
			{
				Send404(HttpContext.Current);
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected virtual void RenderManifest(HtmlTextWriter writer)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(manifestName))
		{
			bool flag = default(bool);
			SPResourceManifest resourceManifest = SPResourceManifest.GetResourceManifest(manifestName, ref flag, SPBaseManifest.UsingRedirectCookie);
			ResourceManifestInformation resourceManifestInformation = ModuleLink.GetResourceManifestInformation(resourceManifest, flag, (string)null);
			string text = default(string);
			List<string> list = default(List<string>);
			IDictionary<string, string> scriptPathData = ModuleLink.GetScriptPathData(resourceManifest, flag, ref text, ref list, (string)null);
			string requireJsScriptBlock = resourceManifestInformation.RequireJsScriptBlock;
			string text2 = string.Empty;
			if (!string.IsNullOrEmpty(requireJsScriptBlock))
			{
				if (!string.IsNullOrEmpty(text))
				{
					text2 = text;
				}
				byte[] bytes = Encoding.Unicode.GetBytes(requireJsScriptBlock + text2);
				byte[] inArray = null;
				MD5HashProvider val = new MD5HashProvider();
				try
				{
					inArray = val.GetHash(bytes);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				writer.Write("#" + Convert.ToBase64String(inArray));
			}
			foreach (string value in scriptPathData.Values)
			{
				EmitScript(writer, resourceManifestInformation.BaseUrl, value);
			}
			if (!string.IsNullOrEmpty(text))
			{
				EmitScript(writer, resourceManifestInformation.BaseUrl, text);
			}
			writer.Write("\n");
		}
		else
		{
			writer.Write("#16.0.10417.20128");
		}
	}

	protected void Send404(HttpContext context)
	{
		SPUtilityInternal.Send404(context);
	}

	protected static void RenderODBListSettingsForManifest(TextWriter writer, SPWeb web)
	{
		if (web.SiteSubscriptionSettingsCache.IsEnabled)
		{
			writer.Write(GenerateAppCacheCommentLine("HideSyncButtonOnODB", web.SiteSubscriptionSettingsCache.HideSyncButtonOnODB));
			writer.Write(GenerateAppCacheCommentLine("ShowNGSCDialogForSyncOnODB", MySiteUtility.ShouldSyncButtonUseNGSC(web)));
		}
	}

	private static string GenerateAppCacheCommentLine(string name, object value)
	{
		return string.Format(CultureInfo.InvariantCulture, "# {0}={1}\n", new object[2]
		{
			name,
			value.ToString()
		});
	}

	private void EmitScript(HtmlTextWriter writer, string baseUrl, string scriptUrl)
	{
		writer.Write("\n");
		writer.Write(baseUrl);
		writer.Write(scriptUrl);
		if (!scriptUrl.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
		{
			writer.Write(".js");
		}
	}
}
