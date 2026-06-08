using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Method, AllowMultiple = true)]
public sealed class ClientCallableExceptionConstraintAttribute : Attribute
{
	public int ErrorCode { get; set; }

	public string Condition { get; set; }

	public object[] ConditionParams { get; set; }

	public Type ErrorType { get; set; }

	public string ErrorValue { get; set; }

	public string Id { get; set; }

	public string ReferenceTo { get; set; }

	public string FixedId { get; set; }
}
