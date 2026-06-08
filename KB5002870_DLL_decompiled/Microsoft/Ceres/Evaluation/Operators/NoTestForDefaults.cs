using System;

namespace Microsoft.Ceres.Evaluation.Operators;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
public sealed class NoTestForDefaults : Attribute
{
}
