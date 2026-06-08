using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Utility;

internal static class SharePointExtensions
{
	public static SPWeb PJOpenWeb(this SPSite site)
	{
		return DoPJOpenWeb(() => site.OpenWeb(), "PJOpenWeb failed to open the default web");
	}

	public static SPWeb PJOpenWeb(this SPSite site, Guid guid)
	{
		return DoPJOpenWeb(() => site.OpenWeb(guid), "PJOpenWeb failed to open the web with [guid: {0}]", guid);
	}

	public static SPWeb PJOpenWeb(this SPSite site, string url)
	{
		return DoPJOpenWeb(() => site.OpenWeb(url), "PJOpenWeb failed to open the web with [url: \"{0}\"]", url);
	}

	public static SPWeb PJOpenWeb(this SPSite site, string url, bool requireExactUrl)
	{
		return DoPJOpenWeb(() => site.OpenWeb(url, requireExactUrl), "PJOpenWeb failed to open the web with [url: \"{0}\", requireExactUrl: {1}]", url, requireExactUrl);
	}

	public static bool HasMppInDocLib(this SPWeb web)
	{
		return AdminProjectSiteAllocator.HasMppInDocLib(web);
	}

	public static SPList GetTaskList(this SPWeb web)
	{
		return AdminProjectSiteAllocator.GetTaskList(web);
	}

	private static SPWeb DoPJOpenWeb(Func<SPWeb> opener, string errorMessageFormat, params object[] errorMessageArgs)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return opener();
		}
		catch (ArgumentException ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, errorMessageFormat, errorMessageArgs);
			throw new SPException(text, (Exception)ex);
		}
		catch (FileNotFoundException ex2)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, errorMessageFormat, errorMessageArgs);
			throw new SPException(text2, (Exception)ex2);
		}
	}
}
