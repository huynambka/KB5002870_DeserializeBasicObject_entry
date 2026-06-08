using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchCrawlExtension")]
internal sealed class GetSearchCrawlExtension : SPGetCmdletBase<Extension>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = false, Position = 0)]
	public ExtensionPipeBind Identity
	{
		get
		{
			return (ExtensionPipeBind)((SPCmdlet)this).Fields["Identity"];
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

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication);
		}
	}

	protected override IEnumerable<Extension> RetrieveDataObjects()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (base.DataObject != null)
		{
			return (IEnumerable<Extension>)(object)new Extension[1] { base.DataObject };
		}
		Content val = new Content(searchApp);
		return (IEnumerable<Extension>)val.ExtensionList;
	}
}
