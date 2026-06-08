using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchMetadataMapping")]
internal sealed class GetSearchMetadataMapping : SPGetCmdletBase<Mapping>
{
	private SearchServiceApplication searchApp;

	private bool checkmngProp;

	private ManagedProperty mngProp;

	private bool checkCrawlProp;

	private CrawledProperty crwProp;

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
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (ManagedProperty != null)
		{
			mngProp = ManagedProperty.Read(SearchApplication, m_Tenant, m_SiteCollection);
			checkmngProp = true;
		}
		if (CrawledProperty != null)
		{
			crwProp = ((SPCmdletPipeBind<CrawledProperty>)CrawledProperty).Read();
			checkCrawlProp = true;
		}
	}

	protected override IEnumerable<Mapping> RetrieveDataObjects()
	{
		Schema schema = new Schema(searchApp, m_Tenant, m_SiteCollection);
		foreach (ManagedProperty manprop in schema.AllManagedProperties)
		{
			foreach (Mapping mapp in manprop.GetMappings())
			{
				if ((!checkmngProp || mngProp.PID == mapp.ManagedPid) && (!checkCrawlProp || (!(crwProp.Propset != mapp.CrawledPropset) && !(crwProp.Name != mapp.CrawledPropertyName))))
				{
					yield return mapp;
				}
			}
		}
	}
}
