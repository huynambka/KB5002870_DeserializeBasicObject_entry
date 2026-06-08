using System;

namespace Microsoft.Office.Web.Common.CrossCompiled.Attributes;

[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event, AllowMultiple = false, Inherited = false)]
public sealed class PreserveCaseAttribute : Attribute
{
}
