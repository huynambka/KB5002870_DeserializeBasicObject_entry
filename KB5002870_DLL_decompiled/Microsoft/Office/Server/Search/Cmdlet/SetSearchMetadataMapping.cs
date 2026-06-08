using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchMetadataMapping", SupportsShouldProcess = true)]
internal sealed class SetSearchMetadataMapping : SPSetCmdletBase<Mapping>
{
	private ManagedProperty oldManagedProperty;

	private ManagedProperty managedProperty;

	private CrawledProperty crawledProperty;

	private Guid m_Tenant;

	private Guid m_SiteCollection;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public MappingPipeBind Identity
	{
		get
		{
			return (MappingPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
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

	[Parameter(Mandatory = false)]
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
		base.DataObject = Identity.Read(SearchApplication, ManagedProperty, CrawledProperty, m_Tenant, m_SiteCollection);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		oldManagedProperty = base.DataObject.parent.parent;
		if (ManagedProperty != null)
		{
			managedProperty = ManagedProperty.Read(SearchApplication, m_Tenant, m_SiteCollection);
		}
		if (managedProperty == null)
		{
			managedProperty = oldManagedProperty;
		}
		if (CrawledProperty != null)
		{
			crawledProperty = ((SPCmdletPipeBind<CrawledProperty>)CrawledProperty).Read();
		}
		else
		{
			Schema schema = base.DataObject.parent.parent.Schema;
			crawledProperty = schema.GetCrawledProperty(base.DataObject.CrawledPropset, base.DataObject.CrawledPropertyName);
		}
		if (crawledProperty != null)
		{
			return;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2096));
	}

	protected override void UpdateDataObject()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		_ = base.DataObject.parent.parent.Schema;
		MappingCollection mappings = oldManagedProperty.GetMappings();
		if (mappings.Remove(base.DataObject))
		{
			oldManagedProperty.SetMappings(mappings);
		}
		string name = crawledProperty.Name;
		Guid propset = crawledProperty.Propset;
		int pID = managedProperty.PID;
		mappings = managedProperty.GetMappings();
		Mapping val = new Mapping();
		val.CrawledPropset = propset;
		val.CrawledPropertyName = name;
		val.ManagedPid = pID;
		base.DataObject = val;
		mappings.Add(base.DataObject);
		managedProperty.SetMappings(mappings);
	}
}
