using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchMetadataManagedProperty")]
internal sealed class GetSearchMetadataManagedProperty : SPGetCmdletBase<ManagedProperty>
{
	private SearchServiceApplication searchApp;

	private string m_Limit;

	private Guid m_Tenant;

	private Guid m_SiteCollection;

	[Parameter(Mandatory = false, Position = 0)]
	public ManagedPropertyPipeBind Identity
	{
		get
		{
			return (ManagedPropertyPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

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

	[Parameter(Mandatory = false)]
	public string Limit
	{
		get
		{
			return m_Limit;
		}
		set
		{
			m_Limit = value;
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
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication, m_Tenant, m_SiteCollection);
		}
	}

	protected override IEnumerable<ManagedProperty> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		Schema schema = new Schema(searchApp, m_Tenant, m_SiteCollection);
		foreach (ManagedProperty allManagedProperty in schema.AllManagedProperties)
		{
			yield return allManagedProperty;
		}
	}

	protected override void InternalBeginProcessing()
	{
		((SPCmdlet)this).InternalBeginProcessing();
		if (Limit != null)
		{
			base.ResultSize = base.ParseLimit(Limit);
		}
	}
}
