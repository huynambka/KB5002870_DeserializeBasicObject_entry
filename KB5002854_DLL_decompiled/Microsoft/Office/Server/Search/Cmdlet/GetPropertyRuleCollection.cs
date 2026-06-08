using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchPropertyRuleCollection")]
internal sealed class GetPropertyRuleCollection : SPGetCmdletBase<PropertyRuleCollection>
{
	protected override void InternalValidate()
	{
	}

	protected override IEnumerable<PropertyRuleCollection> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
		}
		else
		{
			yield return new PropertyRuleCollection();
		}
	}
}
