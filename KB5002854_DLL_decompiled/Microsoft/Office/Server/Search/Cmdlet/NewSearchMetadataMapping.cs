using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchMetadataMapping", SupportsShouldProcess = true)]
internal sealed class NewSearchMetadataMapping : SPNewCmdletBase<Mapping>
{
	private SearchServiceApplication searchApp;

	private ManagedProperty managedProperty;

	private CrawledProperty crawledProperty;

	private Guid m_Tenant;

	private Guid m_SiteCollection;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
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

	[Parameter(Mandatory = true)]
	public ManagedPropertyPipeBind ManagedProperty
	{
		get
		{
			return (ManagedPropertyPipeBind)((SPCmdlet)this).Fields["ManagedProperty"];
		}
		set
		{
			((SPCmdlet)this).Fields["ManagedProperty"] = value;
		}
	}

	[Parameter(Mandatory = true)]
	public CrawledPropertyPipeBind CrawledProperty
	{
		get
		{
			return (CrawledPropertyPipeBind)((SPCmdlet)this).Fields["CrawledProperty"];
		}
		set
		{
			((SPCmdlet)this).Fields["CrawledProperty"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public Guid Tenant
	{
		get
		{
			return m_Tenant;
		}
		set
		{
			m_Tenant = value;
		}
	}

	[Parameter(Mandatory = false)]
	public Guid SiteCollection
	{
		get
		{
			return m_SiteCollection;
		}
		set
		{
			m_SiteCollection = value;
		}
	}

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		managedProperty = ManagedProperty.Read(SearchApplication, m_Tenant, m_SiteCollection);
		crawledProperty = ((SPCmdletPipeBind<CrawledProperty>)CrawledProperty).Read();
	}

	protected override Mapping CreateDataObject()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		string name = crawledProperty.Name;
		Guid propset = crawledProperty.Propset;
		int pID = managedProperty.PID;
		MappingCollection mappings = managedProperty.GetMappings();
		Mapping val = new Mapping();
		val.CrawledPropset = propset;
		val.CrawledPropertyName = name;
		val.ManagedPid = pID;
		Mapping val2 = val;
		mappings.Add(val2);
		managedProperty.SetMappings(mappings);
		return val2;
	}
}
