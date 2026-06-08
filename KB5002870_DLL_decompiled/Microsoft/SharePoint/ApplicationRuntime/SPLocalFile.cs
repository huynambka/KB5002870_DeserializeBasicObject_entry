using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Compilation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SPLocalFile : SPVirtualFile
{
	private SPLocalFileInfo _spLocalFileInfo;

	private bool _calculatedDependencies;

	private bool _inEnsureDependencies;

	private Exception _ensureDependenciesException;

	private ICollection _directDependencies;

	private ICollection _childDependencies;

	internal bool Exists => _spLocalFileInfo.Exists;

	internal override bool IsLocalFile => true;

	internal SPLocalFile(string virtualPath, string physicalPath)
		: base(virtualPath)
	{
		_spLocalFileInfo = SPLocalFileInfo.GetSPLocalFileInfo(physicalPath, useFallBackLogic: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override Stream Open()
	{
		return _spLocalFileInfo.OpenRead();
	}

	internal override string GetVirtualPathProviderCacheKey(HttpContext context, SPRequestModuleData requestData)
	{
		string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
		throw new FileNotFoundException(message);
	}

	internal override string GetVirtualPathProviderFileHash(HttpContext context, SPRequestModuleData requestData)
	{
		string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
		throw new FileNotFoundException(message);
	}

	internal override PageParserSettings GetEffectivePageParserSettings(HttpContext context, SPRequestModuleData basicRequestData, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb)
	{
		string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
		throw new FileNotFoundException(message);
	}

	internal override string GetFileCacheKey(HttpContext context, SPRequestModuleData requestData)
	{
		return _spLocalFileInfo.CacheKey;
	}

	internal override string GetFileHash(HttpContext context, SPRequestModuleData requestData)
	{
		return _spLocalFileInfo.Hash;
	}

	internal override ICollection GetChildDependencies(HttpContext context, SPRequestModuleData requestData)
	{
		EnsureDependencies(context, requestData);
		return _childDependencies;
	}

	internal override ICollection GetDirectDependencies(HttpContext context, SPRequestModuleData requestData)
	{
		EnsureDependencies(context, requestData);
		return _directDependencies;
	}

	internal override void EnsureContentFetched(HttpContext context, SPRequestModuleData requestData)
	{
	}

	private void EnsureDependencies(HttpContext context, SPRequestModuleData requestData)
	{
		if (_ensureDependenciesException != null)
		{
			throw _ensureDependenciesException;
		}
		if (_calculatedDependencies || _inEnsureDependencies)
		{
			return;
		}
		try
		{
			BuildDependencySet buildDependencySet = null;
			ArrayList childDependencies = new ArrayList(1);
			ArrayList arrayList = new ArrayList(5);
			try
			{
				_inEnsureDependencies = true;
				_childDependencies = childDependencies;
				_directDependencies = arrayList;
				if (context != null)
				{
					buildDependencySet = BuildManager.GetCachedBuildDependencySet(context, base.VirtualPath);
				}
			}
			finally
			{
				_inEnsureDependencies = false;
			}
			if (buildDependencySet != null)
			{
				IEnumerable virtualPaths = buildDependencySet.VirtualPaths;
				if (virtualPaths != null)
				{
					IEnumerator enumerator = virtualPaths.GetEnumerator();
					while (enumerator.MoveNext())
					{
						string value = enumerator.Current as string;
						arrayList.Add(value);
					}
				}
				_childDependencies = childDependencies;
				_directDependencies = arrayList;
			}
			else
			{
				CalculateFileDependencies(context, requestData, out _directDependencies, out _childDependencies);
			}
		}
		catch (Exception ensureDependenciesException)
		{
			_ensureDependenciesException = ensureDependenciesException;
			throw;
		}
		finally
		{
			_calculatedDependencies = true;
		}
	}
}
