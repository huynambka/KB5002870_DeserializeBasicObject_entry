using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchMetadataCrawledProperty", SupportsShouldProcess = true)]
internal sealed class NewSearchMetadataCrawledProperty : SPNewCmdletBase<CrawledProperty>
{
	private Category category;

	private CrawledProperty property;

	private Guid m_Tenant;

	private Guid m_SiteCollection;

	[Parameter(Mandatory = true)]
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

	[Alias(new string[] { "c" })]
	[Parameter(Mandatory = true)]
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

	[Alias(new string[] { "ie" })]
	[Parameter(Mandatory = true)]
	public bool IsNameEnum
	{
		get
		{
			return (bool)((SPCmdlet)this).Fields["IsNameEnum"];
		}
		set
		{
			((SPCmdlet)this).Fields["IsNameEnum"] = value;
		}
	}

	[Alias(new string[] { "vt" })]
	[Obsolete]
	[Parameter(Mandatory = true)]
	public int VariantType
	{
		get
		{
			return (int)((SPCmdlet)this).Fields["VariantType"];
		}
		set
		{
			((SPCmdlet)this).Fields["VariantType"] = value;
		}
	}

	[Alias(new string[] { "p" })]
	[Parameter(Mandatory = true)]
	public Guid PropSet
	{
		get
		{
			return (Guid)((SPCmdlet)this).Fields["PropSet"];
		}
		set
		{
			((SPCmdlet)this).Fields["PropSet"] = value;
		}
	}

	[Alias(new string[] { "im" })]
	[Parameter(Mandatory = false)]
	public bool? IsMappedToContents
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["IsMappedToContents"];
		}
		set
		{
			((SPCmdlet)this).Fields["IsMappedToContents"] = value;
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
		category = Category.Read(SearchApplication, m_Tenant, m_SiteCollection);
		property = category.CreateCrawledProperty(Name, IsNameEnum, PropSet);
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override CrawledProperty CreateDataObject()
	{
		bool flag = false;
		if (((int?)((SPCmdlet)this).Fields["VariantType"]).HasValue)
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2127), new object[1] { "-VariantType" });
			((Cmdlet)this).WriteWarning(text);
		}
		if (IsMappedToContents.HasValue)
		{
			property.IsMappedToContents = IsMappedToContents.Value;
			flag = true;
		}
		if (flag)
		{
			property.Update();
		}
		return property;
	}
}
