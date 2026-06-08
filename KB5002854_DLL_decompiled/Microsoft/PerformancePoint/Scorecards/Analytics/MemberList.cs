using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

public class MemberList : MemberSet, IXmlSerializable
{
	private StringCollection memberList = new StringCollection();

	private readonly XmlSerializer memberListSerializer = new XmlSerializer(typeof(StringCollection));

	public int Count => memberList.Count;

	public MemberList()
	{
	}

	public MemberList(string hierarchyName)
		: base(hierarchyName)
	{
	}

	public void CopyTo(string[] array, int index)
	{
		memberList.CopyTo(array, index);
	}

	public void Add(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		memberList.Add(memberName);
	}

	public void AddSet(MemberList memberSet)
	{
		if (this != memberSet)
		{
			if (memberSet == null)
			{
				throw new ArgumentNullException("memberSet");
			}
			string text = memberSet.HierarchyName;
			if (text != base.HierarchyName)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("QueryState_HierarchyMismatch", Helper.GetCurrentUICulture())));
			}
			for (int i = 0; i < memberSet.Count; i++)
			{
				memberList.Add(memberSet.GetMember(i));
			}
		}
	}

	public void Remove(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		memberList.Remove(memberName);
	}

	public bool Contains(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		return memberList.Contains(memberName);
	}

	public string GetMember(int index)
	{
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		return memberList[index];
	}

	protected virtual void CopyFrom(MemberList element)
	{
		base.CopyFrom(element);
		StringEnumerator enumerator = element.memberList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				memberList.Add(current);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	public override object Clone()
	{
		MemberList memberList = new MemberList();
		memberList.CopyFrom(this);
		return memberList;
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		if (reader.IsEmptyElement)
		{
			reader.Read();
			return;
		}
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			switch (reader.Name)
			{
			case "MemberList":
				if (reader.HasAttributes)
				{
					base.HierarchyName = reader.GetAttribute("HierarchyName");
					string attribute = reader.GetAttribute("HierarchyType");
					base.HierarchyType = (QueryState.HierarchyType)Enum.Parse(typeof(QueryState.HierarchyType), attribute);
					base.Hierarchize = bool.Parse(reader.GetAttribute("Hierarchize"));
					base.Distinct = bool.Parse(reader.GetAttribute("Distinct"));
					base.FilterEmpty = bool.Parse(reader.GetAttribute("FilterEmpty"));
					reader.MoveToElement();
				}
				break;
			case "ArrayOfString":
				memberList = (StringCollection)memberListSerializer.Deserialize(reader);
				break;
			}
			reader.Read();
		}
	}

	public void WriteXml(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteAttributeString("HierarchyName", base.HierarchyName);
		writer.WriteAttributeString("HierarchyType", base.HierarchyType.ToString());
		writer.WriteAttributeString("Hierarchize", base.Hierarchize.ToString());
		writer.WriteAttributeString("Distinct", base.Distinct.ToString());
		writer.WriteAttributeString("FilterEmpty", base.FilterEmpty.ToString());
		memberListSerializer.Serialize(writer, memberList);
	}
}
