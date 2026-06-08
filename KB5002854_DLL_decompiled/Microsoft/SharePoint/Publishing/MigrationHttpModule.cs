using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MigrationHttpModule : IHttpModule
{
	internal const string Name = "MigrationHttpModule";

	internal const string ConfigurationName = "add[@name='MigrationHttpModule']";

	private int perfHandle;

	private static Regex regex = new Regex("/([\\w\\s%]+).htm($|[\\s\\?#])", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IHttpModule.Dispose()
	{
		if (perfHandle > 0)
		{
			ULS.PerfmonInstanceClose(perfHandle);
			perfHandle = 0;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IHttpModule.Init(HttpApplication context)
	{
		context.BeginRequest += context_BeginRequest;
		perfHandle = ULS.PerfmonInstanceCreate(POID.CmsMigration_Obj, "CMS Migration URL Redirection instance");
	}

	private void context_BeginRequest(object sender, EventArgs e)
	{
		HttpApplication httpApplication = sender as HttpApplication;
		HttpContext context = httpApplication.Context;
		if (context.Request.Path.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
		{
			string migratedPath = GetMigratedPath(context);
			if (!string.IsNullOrEmpty(migratedPath))
			{
				ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsMigrationRequest_Count, 1L);
				ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsMigrationRequest_Rate, 1L);
				SPUtility.Redirect(migratedPath, (SPRedirectFlags)1, context);
			}
		}
	}

	private static string GetMigratedPath(HttpContext context)
	{
		CommonUtilities.ConfirmNotNull(context, "context");
		string path = context.Request.Path;
		string text = path.Trim().Replace('+', ' ');
		Match match = regex.Match(text);
		Group obj = match.Groups[1];
		if (string.IsNullOrEmpty(obj.Value))
		{
			return null;
		}
		string text2 = text.Substring(0, checked(obj.Index - 1));
		if (string.IsNullOrEmpty(text2))
		{
			text2 = "/";
		}
		Dictionary<string, string> urlMap = MigrationUrlMap.GetUrlMap(CommonUtilities.CurrentUri.ToString());
		if (urlMap == null || !urlMap.ContainsKey(text2))
		{
			return null;
		}
		text2 = urlMap[text2];
		return CommonUtilities.ConcatUrls(text2, obj.Value + ".aspx");
	}
}
