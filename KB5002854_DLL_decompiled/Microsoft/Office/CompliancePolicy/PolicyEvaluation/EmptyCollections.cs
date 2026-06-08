using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal static class EmptyCollections<T>
{
	public static readonly List<T> EmptyList = new List<T>(0);

	public static readonly T[] EmptyArray = new T[0];
}
