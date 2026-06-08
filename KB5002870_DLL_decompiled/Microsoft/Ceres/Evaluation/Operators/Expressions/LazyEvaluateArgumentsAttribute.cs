using System;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

[AttributeUsage(AttributeTargets.Method, Inherited = true)]
public sealed class LazyEvaluateArgumentsAttribute : Attribute
{
}
