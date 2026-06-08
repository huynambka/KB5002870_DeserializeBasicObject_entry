using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration.Health;

[Guid("DEFA34BB-57A0-4af7-A08B-278A5DDABE27")]
internal sealed class RuleExecutionParameters : SPAutoSerializingObject
{
	[Persisted]
	public string ClassName;

	[Persisted]
	public bool RepairErrorsAutomatically;

	[Persisted]
	public string RuleListItemUrl;

	public SPService Service { get; set; }
}
