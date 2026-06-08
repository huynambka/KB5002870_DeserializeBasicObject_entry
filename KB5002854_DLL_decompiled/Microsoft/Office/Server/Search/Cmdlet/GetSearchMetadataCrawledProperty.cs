using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchMetadataCrawledProperty")]
internal sealed class GetSearchMetadataCrawledProperty : SPGetCmdletBase<CrawledProperty>
{
	private SearchServiceApplication searchApp;

	private string m_Limit;

	private Guid m_Tenant;

	private Guid m_SiteCollection;

	[Parameter(Mandatory = false, Position = 0)]
	public string Name
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Name"];
		}
		set
		{
			((SPCmdlet)this).Fields["Name"] = value;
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

	[Alias(new string[] { "p" })]
	[Parameter(Mandatory = false)]
	public Guid? PropSet
	{
		get
		{
			return (Guid?)((SPCmdlet)this).Fields["PropSet"];
		}
		set
		{
			((SPCmdlet)this).Fields["PropSet"] = value;
		}
	}

	[Alias(new string[] { "vt" })]
	[Obsolete]
	[Parameter(Mandatory = false)]
	public int? VariantType
	{
		get
		{
			return (int?)((SPCmdlet)this).Fields["VariantType"];
		}
		set
		{
			((SPCmdlet)this).Fields["VariantType"] = value;
		}
	}

	[Alias(new string[] { "c" })]
	[Parameter(Mandatory = false)]
	public CategoryPipeBind Category
	{
		get
		{
			return (CategoryPipeBind)((SPCmdlet)this).Fields["Category"];
		}
		set
		{
			((SPCmdlet)this).Fields["Category"] = value;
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
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
	}

	protected override IEnumerable<CrawledProperty> RetrieveDataObjects()
	{
		Category category = ((Category != null) ? Category.Read(SearchApplication) : null);
		Schema schema = new Schema(searchApp, m_Tenant, m_SiteCollection);
		if (((int?)((SPCmdlet)this).Fields["VariantType"]).HasValue)
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2127), new object[1] { "-VariantType" });
			((Cmdlet)this).WriteWarning(text);
			yield break;
		}
		if (!string.IsNullOrEmpty(Name) && PropSet.HasValue)
		{
			CrawledProperty property = schema.GetCrawledProperty(PropSet.Value, Name);
			if (property != null && (category == null || (category != null && string.Compare(category.Name, property.CategoryName) != 0)))
			{
				yield return property;
			}
			yield break;
		}
		if (category != null)
		{
			foreach (CrawledProperty prop in category.GetAllCrawledProperties())
			{
				if (MatchProperty(prop, Name, PropSet))
				{
					yield return prop;
				}
			}
			yield break;
		}
		foreach (Category cat in schema.AllCategories)
		{
			foreach (CrawledProperty prop2 in cat.GetAllCrawledProperties())
			{
				if (MatchProperty(prop2, Name, PropSet))
				{
					yield return prop2;
				}
			}
		}
	}

	private bool MatchProperty(CrawledProperty prop, string Name, Guid? propSet)
	{
		if (!string.IsNullOrEmpty(Name) && string.Compare(Name, prop.Name, StringComparison.CurrentCultureIgnoreCase) != 0)
		{
			return false;
		}
		if (propSet.HasValue)
		{
			Guid propset = prop.Propset;
			Guid? guid = propSet;
			if (propset != guid)
			{
				return false;
			}
		}
		return true;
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
