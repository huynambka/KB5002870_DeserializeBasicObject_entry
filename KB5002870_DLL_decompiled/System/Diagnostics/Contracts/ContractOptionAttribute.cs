namespace System.Diagnostics.Contracts;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
[Conditional("CONTRACTS_FULL")]
internal sealed class ContractOptionAttribute : Attribute
{
	public ContractOptionAttribute(string category, string setting, bool toggle)
	{
	}

	public ContractOptionAttribute(string category, string setting, string value)
	{
	}
}
