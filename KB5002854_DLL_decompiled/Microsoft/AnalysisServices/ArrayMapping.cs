using System;

namespace Microsoft.AnalysisServices;

internal sealed class ArrayMapping : TypeMapping
{
	public Type MemberType;

	public bool IsMemberNullable;

	public string MemberName;

	public string MemberNamespace;
}
