using System.Collections;
using System.Security.Permissions;
using System.Web.Hosting;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SPRootVirtualDirectory : VirtualDirectory
{
	private SPVirtualDirectory _databaseRoot;

	private VirtualDirectory _previousProviderDirectory;

	private ArrayList _combinedDirectories;

	private ArrayList _combinedFiles;

	public override IEnumerable Directories
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (_combinedDirectories == null)
			{
				_combinedDirectories = new ArrayList();
				if (_databaseRoot != null)
				{
					AddObjectsToArray(_databaseRoot.Directories, _combinedDirectories, checkExclusion: true, isExcludedPath: false);
				}
				if (_previousProviderDirectory != null)
				{
					AddObjectsToArray(_previousProviderDirectory.Directories, _combinedDirectories, checkExclusion: true, isExcludedPath: true);
				}
			}
			return _combinedDirectories;
		}
	}

	public override IEnumerable Files
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (_combinedFiles == null)
			{
				_combinedFiles = new ArrayList();
				if (_databaseRoot != null)
				{
					AddObjectsToArray(_databaseRoot.Files, _combinedFiles, checkExclusion: true, isExcludedPath: false);
				}
				if (_previousProviderDirectory != null)
				{
					AddObjectsToArray(_previousProviderDirectory.Files, _combinedFiles, checkExclusion: true, isExcludedPath: true);
				}
			}
			return _combinedFiles;
		}
	}

	public override IEnumerable Children
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			ArrayList arrayList = new ArrayList();
			AddObjectsToArray(Directories, arrayList, checkExclusion: false, isExcludedPath: false);
			AddObjectsToArray(Files, arrayList, checkExclusion: true, isExcludedPath: false);
			return arrayList;
		}
	}

	internal SPRootVirtualDirectory(string virtualPath, SPVirtualDirectory databaseRoot, VirtualDirectory previousProviderDirectory)
		: base(virtualPath)
	{
		_databaseRoot = databaseRoot;
		_previousProviderDirectory = previousProviderDirectory;
	}

	private void AddObjectsToArray(IEnumerable items, ArrayList arrayList, bool checkExclusion, bool isExcludedPath)
	{
		if (items == null)
		{
			return;
		}
		foreach (VirtualFileBase item in items)
		{
			bool flag = true;
			if (checkExclusion && isExcludedPath != SPRequestModule.IsExcludedPath(item.VirtualPath))
			{
				flag = false;
			}
			if (flag)
			{
				arrayList.Add(item);
			}
		}
	}
}
