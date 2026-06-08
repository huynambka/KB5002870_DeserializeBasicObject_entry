using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("FieldKey = {FieldKey}, DataValue = {DataValue}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GroupBy
{
	public string FieldKey { get; set; }

	public object DataValue { get; set; }

	public GroupBy(string fieldKey, object dataValue)
	{
		FieldKey = fieldKey;
		DataValue = dataValue;
	}
}
