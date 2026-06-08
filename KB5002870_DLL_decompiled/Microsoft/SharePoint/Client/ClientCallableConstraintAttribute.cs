using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
public sealed class ClientCallableConstraintAttribute : Attribute
{
	public ClientCallableConstraintType Type { get; set; }

	public object Value { get; set; }

	public string Expression { get; set; }

	[DefaultValue(-1)]
	public int Sequence { get; set; }

	public string FixedId { get; set; }
}
