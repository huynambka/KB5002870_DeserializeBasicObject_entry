namespace System;

[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event, Inherited = true, AllowMultiple = false)]
internal sealed class PreserveCaseAttribute : PreserveNameAttribute
{
}
