using System;
using System.IO;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchIndexComponent", SupportsShouldProcess = true)]
internal sealed class NewSearchIndexComponent : SPNewCmdletBase<IndexComponent>
{
	private ISearchTopology searchTopology;

	private SearchServiceInstance searchServiceInstance;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchTopologyPipeBind SearchTopology
	{
		get
		{
			return (SearchTopologyPipeBind)((SPCmdlet)this).Fields["SearchTopology"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchTopology"] = value;
		}
	}

	[Parameter(Mandatory = true)]
	public SearchServiceInstancePipeBind SearchServiceInstance
	{
		get
		{
			return (SearchServiceInstancePipeBind)((SPCmdlet)this).Fields["SearchServiceInstance"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchServiceInstance"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public uint IndexPartition
	{
		get
		{
			return (uint)((SPCmdlet)this).Fields["IndexPartition"];
		}
		set
		{
			((SPCmdlet)this).Fields["IndexPartition"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string RootDirectory
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["RootDirectory"];
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentException("New index location is null");
			}
			if (!IsEmptyLocation(value))
			{
				throw new ArgumentException("New index location must be empty");
			}
			((SPCmdlet)this).Fields["RootDirectory"] = value;
		}
	}

	protected override void InternalValidate()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		searchTopology = SearchTopology.Read(SearchApplication);
		searchServiceInstance = ((SPCmdletPipeBind<SearchServiceInstance>)SearchServiceInstance).Read();
		if ((int)((SPPersistedObject)searchServiceInstance).Status != 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1632));
		}
		SPServerRole role = ((SPServiceInstance)searchServiceInstance).Server.Role;
		if (!SearchAdminUtils.IsSupportedSearchServerRole(role))
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)4164));
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
		if (!string.IsNullOrEmpty(RootDirectory) && !Path.IsPathRooted(RootDirectory))
		{
			throw new ArgumentException("Root directory must be an absolute directory");
		}
	}

	protected override IndexComponent CreateDataObject()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		IndexComponent val = new IndexComponent(((SPPersistedObject)((SPServiceInstance)searchServiceInstance).Server).Name, (((SPCmdlet)this).Fields["IndexPartition"] != null) ? IndexPartition : 0u);
		val.RootDirectory = ((((SPCmdlet)this).Fields["RootDirectory"] != null) ? RootDirectory : "");
		searchTopology.AddComponent((ISearchComponent)(object)val);
		searchTopology.Store();
		return val;
	}

	private static bool IsEmptyLocation(string path)
	{
		int num = Directory.GetFiles(path).Length;
		if (num > 0)
		{
			return false;
		}
		string[] directories = Directory.GetDirectories(path);
		string[] array = directories;
		foreach (string path2 in array)
		{
			if (!IsEmptyLocation(path2))
			{
				return false;
			}
		}
		return true;
	}
}
