using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Caching;
using System.Web.Hosting;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SPVirtualPathProvider : VirtualPathProvider
{
	private const string siteToken = "~SITE";

	private const string siteCollectionToken = "~SITECOLLECTION";

	private const string masterUrlToken = "~MASTERURL";

	private const string defaultMasterPageType = "/DEFAULT.MASTER";

	private const string customMasterPageType = "/CUSTOM.MASTER";

	private static Regex s_ControlTemplatesAscxRegex = new Regex("^/_controltemplates/(\\d{2}/)?(.+\\.ascx$)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public SPVirtualPathProvider()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetFileHash(string virtualPath, IEnumerable virtualPathDependenciesUnusedByWSS)
	{
		string result = null;
		if (virtualPath == null)
		{
			return result;
		}
		if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath))
		{
			result = SPLayoutsMappedFile.GetLayoutsMappedFileHash(virtualPath, base.Previous, virtualPathDependenciesUnusedByWSS);
			if (result == null)
			{
				result = base.Previous.GetFileHash(virtualPath, virtualPathDependenciesUnusedByWSS);
			}
		}
		else
		{
			result = SPVirtualFile.GetVirtualPathProviderFileHash(virtualPath);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override CacheDependency GetCacheDependency(string virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
	{
		CacheDependency cacheDependency = null;
		if (virtualPath != null && SPRequestModule.IsExcludedPath(virtualPath))
		{
			cacheDependency = SPLayoutsMappedFile.GetCacheDependency(base.Previous, virtualPath, virtualPathDependencies, utcStart);
			if (cacheDependency == null)
			{
				cacheDependency = base.Previous.GetCacheDependency(virtualPath, virtualPathDependencies, utcStart);
			}
		}
		else
		{
			cacheDependency = null;
		}
		return cacheDependency;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string CombineVirtualPaths(string basePath, string relativePath)
	{
		if (basePath != null && relativePath != null && !SPRequestModule.IsExcludedPath(basePath))
		{
			if (relativePath.Length > 1 && relativePath[0] == '~')
			{
				bool flag = false;
				int num = relativePath.IndexOf('/');
				string text;
				if (0 <= num)
				{
					text = relativePath.Substring(0, num);
					flag = true;
				}
				else
				{
					text = relativePath;
					flag = false;
				}
				text = text.ToUpperInvariant();
				switch (text)
				{
				case "~SITE":
				case "~SITECOLLECTION":
				case "~MASTERURL":
				{
					if (!(SPVirtualFile.GetFile(basePath, fetchContent: false) is SPDatabaseFile sPDatabaseFile))
					{
						break;
					}
					bool flag2 = false;
					switch (text)
					{
					case "~SITE":
						basePath = sPDatabaseFile.WebUrl;
						relativePath = ((!flag) ? string.Empty : relativePath.Substring("~SITE".Length + 1));
						flag2 = true;
						break;
					case "~SITECOLLECTION":
						basePath = sPDatabaseFile.SiteUrl;
						relativePath = ((!flag) ? string.Empty : relativePath.Substring("~SITECOLLECTION".Length + 1));
						flag2 = true;
						break;
					case "~MASTERURL":
					{
						if (GetRealMasterPageUrl(relativePath, sPDatabaseFile, out var newBasePath, out var newRelativePath))
						{
							basePath = newBasePath;
							relativePath = newRelativePath;
							flag2 = true;
						}
						break;
					}
					}
					if (flag2 && !basePath.EndsWith("/"))
					{
						basePath += "/";
					}
					break;
				}
				}
			}
			else
			{
				string text2 = relativePath;
				relativePath = s_ControlTemplatesAscxRegex.Replace(text2, "/" + SPUtility.ContextControlTemplatesFolder + "/$2");
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose) && !string.Equals(text2, relativePath, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(2393418u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "relativePath: {0} mapped to {1}", text2, relativePath);
				}
			}
		}
		return base.Previous.CombineVirtualPaths(basePath, relativePath);
	}

	internal bool GetRealMasterPageUrl(string relativePath, SPDatabaseFile spvf, out string newBasePath, out string newRelativePath)
	{
		newBasePath = string.Empty;
		newRelativePath = string.Empty;
		if (!string.IsNullOrEmpty(relativePath) && spvf != null)
		{
			string text = relativePath.Substring("~MASTERURL".Length).ToUpperInvariant();
			string masterPageOverride = SPUtility.GetMasterPageOverride(HttpContext.Current);
			bool flag = !string.IsNullOrEmpty(masterPageOverride);
			if (flag && (SPContext.Current == null || SPContext.Current.Web == null || !SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.ApplyThemeAndBorder | SPBasePermissions.ApplyStyleSheets)))
			{
				flag = false;
			}
			if (text == "/DEFAULT.MASTER")
			{
				newBasePath = spvf.WebUrl;
				newRelativePath = (flag ? masterPageOverride : spvf.MasterPageUrl);
				if (string.IsNullOrEmpty(relativePath))
				{
					string s = SPResource.GetString(CultureInfo.CurrentCulture, "NoDefaultMasterPageForSite");
					throw new WebPartPageUserException(s);
				}
				return true;
			}
			if (text == "/CUSTOM.MASTER")
			{
				newBasePath = spvf.WebUrl;
				newRelativePath = (flag ? masterPageOverride : spvf.CustomMasterPageUrl);
				if (string.IsNullOrEmpty(relativePath))
				{
					string s2 = SPResource.GetString(CultureInfo.CurrentCulture, "NoCustomMasterPageForSite");
					throw new WebPartPageUserException(s2);
				}
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetCacheKey(string virtualPath)
	{
		string text = null;
		if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath))
		{
			text = SPLayoutsMappedFile.GetLayoutsMappedFileCacheKey(virtualPath);
			if (text == null)
			{
				text = base.Previous.GetCacheKey(virtualPath);
			}
		}
		else
		{
			text = SPVirtualFile.GetVirtualPathProviderCacheKey(virtualPath);
		}
		return text;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool FileExists(string virtualPath)
	{
		bool flag = false;
		try
		{
			if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath))
			{
				return SPLayoutsMappedFile.FileExists(virtualPath, base.Previous);
			}
			return SPVirtualFile.FileExists(virtualPath);
		}
		catch (ArgumentException)
		{
			if (virtualPath != null && virtualPath.StartsWith("~/", StringComparison.Ordinal))
			{
				return base.Previous.FileExists(virtualPath);
			}
			throw;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override VirtualFile GetFile(string virtualPath)
	{
		VirtualFile virtualFile = null;
		if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath))
		{
			virtualFile = SPLayoutsMappedFile.GetFile(virtualPath, base.Previous);
			if (virtualFile == null)
			{
				virtualFile = base.Previous.GetFile(virtualPath);
			}
		}
		else
		{
			SPVirtualFile file = SPVirtualFile.GetFile(virtualPath);
			if (file != null)
			{
				if (virtualPath.EndsWith(".resx", StringComparison.InvariantCultureIgnoreCase))
				{
					string message = SPResource.GetString("FileNotFoundExceptionMessage", virtualPath);
					throw new FileNotFoundException(message);
				}
				if (!file.IsSafeForBuildProvider)
				{
					ULS.SendTraceTag(17429344u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Blocking file request for \"{0}\" from ASP.Net VirtualPathProvider", virtualPath);
					string message2 = SPResource.GetString("FileNotFoundExceptionMessage", virtualPath);
					throw new FileNotFoundException(message2);
				}
				if (!SPFarm.CheckFlag((ServerDebugFlags)50007) && file.ContainsUnsafeServerSideIncludes)
				{
					ULS.SendTraceTag(41998300u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Blocking file request for \"{0}\" from ASP.Net VirtualPathProvider due to unsafe server side includes", virtualPath);
					string message3 = SPResource.GetString("FileNotFoundExceptionMessage", virtualPath);
					throw new FileNotFoundException(message3);
				}
			}
			virtualFile = file;
		}
		return virtualFile;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool DirectoryExists(string virtualPath)
	{
		bool flag = false;
		if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath))
		{
			return base.Previous.DirectoryExists(virtualPath);
		}
		if (virtualPath.Length == 1 && virtualPath[0] == '/')
		{
			return true;
		}
		return SPVirtualDirectory.DirectoryExists(virtualPath);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override VirtualDirectory GetDirectory(string virtualPath)
	{
		VirtualDirectory virtualDirectory = null;
		if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath))
		{
			virtualDirectory = base.Previous.GetDirectory(virtualPath);
		}
		else if (virtualPath.Length == 1 && virtualPath[0] == '/')
		{
			VirtualDirectory previousProviderDirectory = null;
			if (base.Previous.DirectoryExists(virtualPath))
			{
				previousProviderDirectory = base.Previous.GetDirectory(virtualPath);
			}
			SPVirtualDirectory directory = SPVirtualDirectory.GetDirectory(virtualPath);
			virtualDirectory = new SPRootVirtualDirectory(virtualPath, directory, previousProviderDirectory);
		}
		else
		{
			virtualDirectory = SPVirtualDirectory.GetDirectory(virtualPath);
			if (virtualDirectory == null)
			{
				string message = SPResource.GetString("DirectoryNotFoundExceptionMessage", virtualPath);
				throw new DirectoryNotFoundException(message);
			}
		}
		return virtualDirectory;
	}
}
