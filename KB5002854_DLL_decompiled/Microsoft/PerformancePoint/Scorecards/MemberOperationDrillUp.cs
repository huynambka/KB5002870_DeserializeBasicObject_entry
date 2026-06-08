using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class MemberOperationDrillUp : MemberOperation
{
	public override string GetDisplayName(string memberDisplayName)
	{
		if (!string.IsNullOrEmpty(memberDisplayName))
		{
			return string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("DrillUpOperationTemplate"), new object[1] { memberDisplayName });
		}
		return string.Empty;
	}

	public override object Clone()
	{
		return new MemberOperationDrillUp();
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
