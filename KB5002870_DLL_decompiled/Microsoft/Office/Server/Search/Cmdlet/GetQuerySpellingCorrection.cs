using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchQuerySpellingCorrection")]
internal sealed class GetQuerySpellingCorrection : SPGetCmdletBase<QuerySpellingCorrectionProperties>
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
	public QuerySpellingCorrectionPipeBind Identity
	{
		get
		{
			return (QuerySpellingCorrectionPipeBind)((SPCmdlet)this).Fields["Identity"];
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

	protected override IEnumerable<QuerySpellingCorrectionProperties> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		QuerySpellingCorrectionProperties qscProperties = new QuerySpellingCorrectionProperties(_searchApp);
		if (qscProperties.FailedToRetrieve)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(StringResourceManager.GetString((LocStringId)2003)), (ErrorCategory)21, (object)this);
		}
		LinguisticComponentsStatusProperties properties = new LinguisticComponentsStatusProperties(_searchApp);
		if (properties.FailedToRetrieve)
		{
			((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)2002));
		}
		else if (!properties.QuerySpellingEnabled)
		{
			((Cmdlet)this).WriteWarning(StringResourceManager.GetStringWithCultureInfo((LocStringId)2058, CultureInfo.InvariantCulture));
		}
		yield return qscProperties;
	}
}
