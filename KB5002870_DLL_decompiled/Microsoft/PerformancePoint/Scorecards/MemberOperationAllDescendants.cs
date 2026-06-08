using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class MemberOperationAllDescendants : MemberOperation
{
	public override string GetDisplayName(string memberDisplayName)
	{
		if (!string.IsNullOrEmpty(memberDisplayName))
		{
			return string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("AllOperationTemplate"), new object[1] { memberDisplayName });
		}
		return string.Empty;
	}

	public override string GetMdxExpression(string memberUniqueName)
	{
		if (!string.IsNullOrEmpty(memberUniqueName))
		{
			return string.Format(CultureInfo.InvariantCulture, "DESCENDANTS({0},  0, AFTER)", new object[1] { memberUniqueName });
		}
		return string.Empty;
	}

	public override object Clone()
	{
		return new MemberOperationAllDescendants();
	}

	public override DiffCollection Diff(object oldValue)
	{
		DiffCollection diffCollection = new DiffCollection();
		if (oldValue != null && oldValue.GetType() != GetType())
		{
			diffCollection.Add(new Diff(ClientResources.GetString("MemberOperation_TypeMismatch"), oldValue.GetType().AssemblyQualifiedName, GetType().AssemblyQualifiedName));
		}
		return diffCollection;
	}
}
