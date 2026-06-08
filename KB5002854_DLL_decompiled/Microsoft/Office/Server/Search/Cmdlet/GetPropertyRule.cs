using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchPropertyRule")]
internal sealed class GetPropertyRule : SPGetCmdletBase<PropertyRule>
{
	[Parameter(Mandatory = true, Position = 0)]
	public string PropertyName { get; set; }

	[Parameter(Mandatory = true, Position = 1)]
	public DefaultOperator Operator { get; set; }

	protected override void InternalValidate()
	{
	}

	protected override IEnumerable<PropertyRule> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		PropertyRule rule = new PropertyRule();
		if (!string.IsNullOrEmpty(PropertyName))
		{
			rule.PropertyName = PropertyName;
		}
		_ = Operator;
		rule.PropertyOperator = PropertyRuleOperator.DefaultOperators[Operator];
		yield return rule;
	}
}
