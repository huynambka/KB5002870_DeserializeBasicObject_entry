using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web.Caching;
using System.Web.Hosting;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SPLayoutsMappedFile : VirtualFile
{
	private VirtualFile m_mappedVirtualFile;

	internal SPLayoutsMappedFile(string virtualPath, VirtualFile mappedVirtualFile)
		: base(virtualPath)
	{
		m_mappedVirtualFile = mappedVirtualFile;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override Stream Open()
	{
		return m_mappedVirtualFile.Open();
	}

	internal static SPLayoutsMappedFile GetFile(string virtualPath, VirtualPathProvider prevProvider)
	{
		SPLayoutsMappedFile result = null;
		string text = MapLayoutsVirtualPath(virtualPath);
		if (!string.IsNullOrEmpty(text))
		{
			VirtualFile file = prevProvider.GetFile(text);
			result = new SPLayoutsMappedFile(virtualPath, file);
		}
		return result;
	}

	internal static bool FileExists(string virtualPath, VirtualPathProvider prevProvider)
	{
		string text = MapLayoutsVirtualPath(virtualPath);
		bool flag;
		if (!string.IsNullOrEmpty(text))
		{
			flag = prevProvider.FileExists(text);
			if (!flag)
			{
				string message = SPResource.GetString("FileNotFoundExceptionMessage", text);
				throw new FileNotFoundException(message);
			}
		}
		else
		{
			flag = prevProvider.FileExists(virtualPath);
		}
		return flag;
	}

	internal static string GetLayoutsMappedFileCacheKey(string virtualPath)
	{
		string result = null;
		string value = MapLayoutsVirtualPath(virtualPath);
		string.IsNullOrEmpty(value);
		return result;
	}

	private static List<string> GetMappedDependencies(string mappedVirtualPath, string virtualPath, VirtualPathProvider prevProvider, IEnumerable pathDependencies)
	{
		List<string> list = new List<string>();
		bool flag = true;
		foreach (string pathDependency in pathDependencies)
		{
			if (string.Compare(pathDependency, virtualPath, StringComparison.OrdinalIgnoreCase) != 0)
			{
				list.Add(pathDependency);
				if (string.Compare(pathDependency, mappedVirtualPath, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			list.Add(mappedVirtualPath);
		}
		return list;
	}

	internal static string GetLayoutsMappedFileHash(string virtualPath, VirtualPathProvider prevProvider, IEnumerable pathDependencies)
	{
		string result = null;
		string text = MapLayoutsVirtualPath(virtualPath);
		if (!string.IsNullOrEmpty(text))
		{
			List<string> mappedDependencies = GetMappedDependencies(text, virtualPath, prevProvider, pathDependencies);
			result = prevProvider.GetFileHash(text, mappedDependencies);
		}
		return result;
	}

	internal static CacheDependency GetCacheDependency(VirtualPathProvider prevProvider, string virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
	{
		CacheDependency result = null;
		string text = MapLayoutsVirtualPath(virtualPath);
		if (!string.IsNullOrEmpty(text))
		{
			List<string> mappedDependencies = GetMappedDependencies(text, virtualPath, prevProvider, virtualPathDependencies);
			result = prevProvider.GetCacheDependency(text, mappedDependencies, utcStart);
		}
		return result;
	}

	private static string MapLayoutsVirtualPath(string virtualPath)
	{
		string result = null;
		if (virtualPath != null)
		{
			SPWebApplication context = SPWebApplication.Context;
			if (context == null)
			{
				return null;
			}
			result = context.GetMappedPage(virtualPath);
		}
		return result;
	}
}
