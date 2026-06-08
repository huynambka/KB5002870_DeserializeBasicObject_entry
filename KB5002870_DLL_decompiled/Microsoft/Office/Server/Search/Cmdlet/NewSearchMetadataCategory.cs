using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchMetadataCategory", SupportsShouldProcess = true)]
internal sealed class NewSearchMetadataCategory : SPNewCmdletBase<Category>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, Position = 0)]
	public string Name { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Alias(new string[] { "p" })]
	[Parameter(Mandatory = false)]
	public Guid? PropSet { get; set; }

	[Alias(new string[] { "d" })]
	[Parameter(Mandatory = false)]
	public bool? DiscoverNewProperties { get; set; }

	[Alias(new string[] { "m" })]
	[Parameter(Mandatory = false)]
	public bool? MapToContents { get; set; }

	[Alias(new string[] { "auto" })]
	[Parameter(Mandatory = false)]
	public bool? AutoCreateNewManagedProperties { get; set; }

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override Category CreateDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		Schema val = new Schema(searchApp);
		Guid guid = Guid.Empty;
		if (PropSet.HasValue)
		{
			guid = PropSet.Value;
		}
		Category val2 = val.AllCategories.Create(Name, guid);
		bool flag = false;
		if (DiscoverNewProperties.HasValue)
		{
			val2.DiscoverNewProperties = DiscoverNewProperties.Value;
			flag = true;
		}
		if (MapToContents.HasValue)
		{
			val2.MapToContents = MapToContents.Value;
			flag = true;
		}
		if (AutoCreateNewManagedProperties.HasValue)
		{
			val2.AutoCreateNewManagedProperties = AutoCreateNewManagedProperties.Value;
			flag = true;
		}
		if (flag)
		{
			val2.Update();
		}
		return val2;
	}
}
