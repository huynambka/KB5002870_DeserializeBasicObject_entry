using System;
using System.Collections;
using System.IO;
using System.Web;
using System.Web.Compilation;
using System.Web.Hosting;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal abstract class SPVirtualFile : VirtualFile
{
	private bool _calculatingDependencies;

	private string _virtualPathLookupKey;

	internal virtual bool IsSafeForBuildProvider => true;

	internal virtual bool ContainsUnsafeServerSideIncludes => false;

	internal abstract bool IsLocalFile { get; }

	internal string VirtualPathLookupKey
	{
		get
		{
			if (_virtualPathLookupKey == null)
			{
				_virtualPathLookupKey = base.VirtualPath.ToUpperInvariant();
			}
			return _virtualPathLookupKey;
		}
	}

	private bool CalculatingDependencies
	{
		get
		{
			return _calculatingDependencies;
		}
		set
		{
			_calculatingDependencies = value;
		}
	}

	internal SPVirtualFile(string virtualPath)
		: base(virtualPath)
	{
	}

	private static SPRequestModuleData GetRequestData(HttpContext context, string virtualPath, bool allowCreate, bool throwOnNoRequestData)
	{
		SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(context, allowCreate);
		if (requestData == null && throwOnNoRequestData)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", virtualPath);
			throw new FileNotFoundException(message);
		}
		return requestData;
	}

	internal static string GetVirtualPathProviderCacheKey(string virtualPath)
	{
		HttpContext current = HttpContext.Current;
		SPRequestModuleData requestData = GetRequestData(current, virtualPath, allowCreate: true, throwOnNoRequestData: true);
		if (requestData == null)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", virtualPath);
			throw new FileNotFoundException(message);
		}
		SPVirtualFile webPartPageData = requestData.GetWebPartPageData(current, virtualPath, throwIfFileNotFound: true);
		return webPartPageData.GetVirtualPathProviderCacheKey(current, requestData);
	}

	internal static string GetVirtualPathProviderFileHash(string virtualPath)
	{
		HttpContext current = HttpContext.Current;
		SPRequestModuleData requestData = GetRequestData(current, virtualPath, allowCreate: true, throwOnNoRequestData: true);
		SPVirtualFile webPartPageData = requestData.GetWebPartPageData(current, virtualPath, throwIfFileNotFound: true);
		return webPartPageData.GetVirtualPathProviderFileHash(current, requestData);
	}

	internal static bool FileExists(string virtualPath)
	{
		bool result = false;
		HttpContext current = HttpContext.Current;
		SPRequestModuleData requestData = GetRequestData(current, virtualPath, allowCreate: true, throwOnNoRequestData: false);
		if (requestData != null)
		{
			result = requestData.FileExists(current, virtualPath);
		}
		return result;
	}

	internal static SPVirtualFile GetFile(string virtualPath)
	{
		return GetFile(virtualPath, fetchContent: true);
	}

	internal static SPVirtualFile GetFile(string virtualPath, bool fetchContent)
	{
		HttpContext current = HttpContext.Current;
		SPRequestModuleData requestData = GetRequestData(current, virtualPath, allowCreate: true, throwOnNoRequestData: true);
		SPVirtualFile webPartPageData = requestData.GetWebPartPageData(current, virtualPath, throwIfFileNotFound: true);
		if (fetchContent)
		{
			webPartPageData?.EnsureContentFetched(current, requestData);
		}
		return webPartPageData;
	}

	internal static PageParserSettings GetEffectivePageParserSettings(string virtualPath, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb)
	{
		HttpContext current = HttpContext.Current;
		SPRequestModuleData requestData = GetRequestData(current, virtualPath, allowCreate: true, throwOnNoRequestData: true);
		SPVirtualFile webPartPageData = requestData.GetWebPartPageData(current, virtualPath, throwIfFileNotFound: true);
		return webPartPageData.GetEffectivePageParserSettings(current, requestData, out safeControls, out cacheKeyParam, out isAppWeb);
	}

	internal abstract string GetVirtualPathProviderCacheKey(HttpContext context, SPRequestModuleData basicRequestData);

	internal abstract string GetVirtualPathProviderFileHash(HttpContext context, SPRequestModuleData requestData);

	internal abstract PageParserSettings GetEffectivePageParserSettings(HttpContext context, SPRequestModuleData basicRequestData, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb);

	internal abstract string GetFileCacheKey(HttpContext context, SPRequestModuleData basicRequestData);

	internal abstract string GetFileHash(HttpContext context, SPRequestModuleData basicRequestData);

	internal abstract ICollection GetDirectDependencies(HttpContext context, SPRequestModuleData basicRequestData);

	internal abstract ICollection GetChildDependencies(HttpContext context, SPRequestModuleData basicRequestData);

	internal abstract void EnsureContentFetched(HttpContext context, SPRequestModuleData requestData);

	protected void CalculateFileDependencies(HttpContext context, SPRequestModuleData basicRequestData, out ICollection directDependencies, out ICollection childDependencies)
	{
		SortedList sortedList;
		SortedList sortedList2;
		SortedList sortedList3;
		if (IsLocalFile)
		{
			sortedList = new SortedList(Comparer.DefaultInvariant, 10);
			sortedList2 = new SortedList(1);
			sortedList3 = sortedList;
		}
		else
		{
			sortedList = new SortedList(Comparer.DefaultInvariant, 5);
			sortedList2 = new SortedList(Comparer.DefaultInvariant, 10);
			sortedList3 = sortedList2;
		}
		if (CalculatingDependencies)
		{
			CalculatingDependencies = false;
			throw new WebPartPageUserException(SPResource.GetString("CircularFileDependencyExceptionMessage"));
		}
		try
		{
			CalculatingDependencies = true;
			if (IsLocalFile)
			{
				sortedList[VirtualPathLookupKey] = base.VirtualPath;
			}
			ICollection collection = null;
			try
			{
				collection = BuildManager.GetVirtualPathDependencies(base.VirtualPath);
			}
			catch (Exception ex)
			{
				if (ex is UnauthorizedAccessException || ex is IOException)
				{
					ULS.SendTraceTag(1714777459u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "An Exception occured getting build dependencies for {0}. Exception: {1}", base.VirtualPath, ex.ToString());
					string message = SPResource.GetString("FileNotFound");
					throw new FileNotFoundException(message);
				}
				throw;
			}
			if (collection != null)
			{
				string[] array = new string[collection.Count];
				collection.CopyTo(array, 0);
				string[] array2 = array;
				foreach (string text in array2)
				{
					SPVirtualFile webPartPageData = basicRequestData.GetWebPartPageData(context, text, throwIfFileNotFound: true);
					sortedList[webPartPageData.VirtualPathLookupKey] = text;
					ICollection directDependencies2 = webPartPageData.GetDirectDependencies(context, basicRequestData);
					foreach (string item in directDependencies2)
					{
						SPVirtualFile webPartPageData2 = basicRequestData.GetWebPartPageData(context, item, throwIfFileNotFound: true);
						sortedList3[webPartPageData2.VirtualPathLookupKey] = item;
					}
					directDependencies2 = webPartPageData.GetChildDependencies(context, basicRequestData);
					foreach (string item2 in directDependencies2)
					{
						SPVirtualFile webPartPageData3 = basicRequestData.GetWebPartPageData(context, item2, throwIfFileNotFound: true);
						sortedList3[webPartPageData3.VirtualPathLookupKey] = item2;
					}
				}
			}
		}
		finally
		{
			CalculatingDependencies = false;
		}
		foreach (string key in sortedList.Keys)
		{
			if (sortedList2.Contains(key))
			{
				sortedList2.Remove(key);
			}
		}
		directDependencies = sortedList.Values;
		childDependencies = sortedList2.Values;
	}
}
