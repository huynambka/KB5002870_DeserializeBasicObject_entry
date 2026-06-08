using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public abstract class MemberSet
{
	private string hierarchyName;

	private QueryState.HierarchyType hierarchyType;

	private bool filterEmptyMembers;

	private bool hierarchizeSet;

	private bool membersDistinct;

	[XmlAttribute]
	public bool FilterEmpty
	{
		get
		{
			return filterEmptyMembers;
		}
		set
		{
			filterEmptyMembers = value;
		}
	}

	[XmlAttribute]
	public QueryState.HierarchyType HierarchyType
	{
		get
		{
			return hierarchyType;
		}
		set
		{
			hierarchyType = value;
		}
	}

	[XmlAttribute]
	public bool Hierarchize
	{
		get
		{
			return hierarchizeSet;
		}
		set
		{
			hierarchizeSet = value;
		}
	}

	[XmlAttribute]
	public bool Distinct
	{
		get
		{
			return membersDistinct;
		}
		set
		{
			membersDistinct = value;
		}
	}

	[XmlAttribute]
	public string HierarchyName
	{
		get
		{
			return hierarchyName;
		}
		set
		{
			hierarchyName = value;
		}
	}

	protected MemberSet()
	{
	}

	protected MemberSet(string hierarchyName)
	{
		if (string.IsNullOrEmpty(hierarchyName))
		{
			throw new ArgumentNullException("hierarchyName");
		}
		HierarchyName = hierarchyName;
	}

	protected virtual void CopyFrom(MemberSet element)
	{
		FilterEmpty = element.FilterEmpty;
		HierarchyType = element.HierarchyType;
		Hierarchize = element.Hierarchize;
		Distinct = element.Distinct;
		HierarchyName = element.HierarchyName;
	}

	public abstract object Clone();
}
