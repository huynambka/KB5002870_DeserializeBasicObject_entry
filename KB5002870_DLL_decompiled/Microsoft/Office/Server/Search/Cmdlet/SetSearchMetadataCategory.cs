using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchMetadataCategory", SupportsShouldProcess = true)]
internal sealed class SetSearchMetadataCategory : SPSetCmdletBase<Category>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public CategoryPipeBind Identity
	{
		get
		{
			return (CategoryPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = true)]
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

	[Alias(new string[] { "n" })]
	[Parameter(Mandatory = false)]
	public string Name
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["propertyName"];
		}
		set
		{
			((SPCmdlet)this).Fields["propertyName"] = value;
		}
	}

	[Alias(new string[] { "d" })]
	[Parameter(Mandatory = false)]
	public bool? DiscoverNewProperties
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["DiscoverNewProperties"];
		}
		set
		{
			((SPCmdlet)this).Fields["DiscoverNewProperties"] = value;
		}
	}

	[Alias(new string[] { "m" })]
	[Parameter(Mandatory = false)]
	public bool? MapToContents
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["MapToContents"];
		}
		set
		{
			((SPCmdlet)this).Fields["MapToContents"] = value;
		}
	}

	[Alias(new string[] { "auto" })]
	[Parameter(Mandatory = false)]
	public bool? AutoCreateNewManagedProperties
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["AutoCreateNewManagedProperties"];
		}
		set
		{
			((SPCmdlet)this).Fields["AutoCreateNewManagedProperties"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void UpdateDataObject()
	{
		if (!string.IsNullOrEmpty(Name))
		{
			base.DataObject.Name = Name;
		}
		if (DiscoverNewProperties.HasValue)
		{
			base.DataObject.DiscoverNewProperties = DiscoverNewProperties.Value;
		}
		if (MapToContents.HasValue)
		{
			base.DataObject.MapToContents = MapToContents.Value;
		}
		if (AutoCreateNewManagedProperties.HasValue)
		{
			base.DataObject.AutoCreateNewManagedProperties = AutoCreateNewManagedProperties.Value;
		}
		base.DataObject.Update();
	}
}
