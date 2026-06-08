namespace System.Diagnostics.Contracts;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
[Conditional("CONTRACTS_FULL")]
internal sealed class ContractArgumentValidatorAttribute : Attribute
{
}
