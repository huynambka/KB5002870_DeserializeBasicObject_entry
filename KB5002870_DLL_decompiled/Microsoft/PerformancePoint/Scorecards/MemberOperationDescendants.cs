using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class MemberOperationDescendants : MemberOperation
{
	[XmlAttribute]
	public string LevelUniqueName { get; set; }

	[XmlAttribute]
	public string LevelDisplayName { get; set; }

	public MemberOperationDescendants()
	{
	}

	public MemberOperationDescendants(string levelUniqueName, string levelDisplayName)
	{
		LevelUniqueName = levelUniqueName;
		LevelDisplayName = levelDisplayName;
	}

	public override string GetDisplayName(string memberDisplayName)
	{
		if (!string.IsNullOrEmpty(memberDisplayName))
		{
			return string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("DescendantsOperationTemplate"), new object[2] { LevelDisplayName, memberDisplayName });
		}
		return string.Empty;
	}

	public override string GetMdxExpression(string memberUniqueName)
	{
		if (!string.IsNullOrEmpty(memberUniqueName))
		{
			return string.Format(CultureInfo.InvariantCulture, "Descendants ({0}, {1}, SELF)", new object[2] { memberUniqueName, LevelUniqueName });
		}
		return string.Empty;
	}

	public override object Clone()
	{
		return new MemberOperationDescendants(LevelUniqueName, LevelDisplayName);
	}

	public override DiffCollection Diff(object oldValue)
	{
		DiffCollection diffCollection = new DiffCollection();
		if (oldValue != null && oldValue.GetType() != GetType())
		{
			diffCollection.Add(new Diff(ClientResources.GetString("MemberOperation_TypeMismatch"), oldValue.GetType().AssemblyQualifiedName, GetType().AssemblyQualifiedName));
		}
		else if (oldValue is MemberOperationDescendants memberOperationDescendants)
		{
			if (memberOperationDescendants.LevelUniqueName != LevelUniqueName)
			{
				diffCollection.Add(new Diff(ClientResources.GetString("MemberOperationDescendants_LevelUniqueNameMismatch"), memberOperationDescendants.LevelUniqueName, LevelUniqueName));
			}
			if (memberOperationDescendants.LevelDisplayName != LevelDisplayName)
			{
				diffCollection.Add(new Diff(ClientResources.GetString("MemberOperationDescendants_LevelDisplayNameMismatch"), memberOperationDescendants.LevelDisplayName, LevelDisplayName));
			}
		}
		return diffCollection;
	}
}
