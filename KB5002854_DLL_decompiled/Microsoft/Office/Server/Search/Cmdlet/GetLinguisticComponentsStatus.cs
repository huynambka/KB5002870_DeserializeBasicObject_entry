using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchLinguisticComponentsStatus")]
internal sealed class GetLinguisticComponentsStatus : SPGetCmdletBase<LinguisticComponentsStatusProperties>
{
	private SearchServiceApplication _searchApp;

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

	[Parameter(Mandatory = false, Position = 0)]
	public LinguisticComponentsStatusPipeBind Identity
	{
		get
		{
			return (LinguisticComponentsStatusPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	protected override void InternalValidate()
	{
		if (SearchApplication == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo((LocStringId)2056, CultureInfo.InvariantCulture));
		}
		_searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication);
		}
	}

	protected override IEnumerable<LinguisticComponentsStatusProperties> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		LinguisticComponentsStatusProperties lingComponentsStatusProperties = new LinguisticComponentsStatusProperties(_searchApp);
		if (lingComponentsStatusProperties.FailedToRetrieve)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(StringResourceManager.GetString((LocStringId)2002)), (ErrorCategory)21, (object)this);
		}
		yield return lingComponentsStatusProperties;
	}
}
