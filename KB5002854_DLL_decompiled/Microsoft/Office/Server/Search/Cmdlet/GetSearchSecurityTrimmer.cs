using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchSecurityTrimmer")]
internal sealed class GetSearchSecurityTrimmer : SPGetCmdletBase<SecurityTrimmer>
{
	private SearchServiceApplication _searchApp;

	[Parameter(Mandatory = false, Position = 0)]
	public SecurityTrimmerPipeBind Identity
	{
		get
		{
			return (SecurityTrimmerPipeBind)((SPCmdlet)this).Fields["Identity"];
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
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchServiceApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchServiceApplication"] = value;
		}
	}

	protected override void InternalValidate()
	{
		_searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication);
		}
	}

	protected override IEnumerable<SecurityTrimmer> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		Content content = new Content(_searchApp);
		for (int i = 0; i < _searchApp.PluggableSecurityTrimmerIds.Count; i++)
		{
			yield return new SecurityTrimmer(content, _searchApp, i);
		}
	}
}
