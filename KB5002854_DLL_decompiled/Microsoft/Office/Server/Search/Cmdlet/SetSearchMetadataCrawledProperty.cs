using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchMetadataCrawledProperty", SupportsShouldProcess = true)]
internal sealed class SetSearchMetadataCrawledProperty : SPSetCmdletBase<CrawledProperty>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public CrawledPropertyPipeBind Identity
	{
		get
		{
			return (CrawledPropertyPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Alias(new string[] { "im" })]
	[Parameter(Mandatory = true)]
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

	protected override void InternalValidate()
	{
		base.DataObject = ((SPCmdletPipeBind<CrawledProperty>)Identity).Read();
	}

	protected override void UpdateDataObject()
	{
		if (IsMappedToContents.HasValue)
		{
			base.DataObject.IsMappedToContents = IsMappedToContents.Value;
			base.DataObject.Update();
		}
	}
}
