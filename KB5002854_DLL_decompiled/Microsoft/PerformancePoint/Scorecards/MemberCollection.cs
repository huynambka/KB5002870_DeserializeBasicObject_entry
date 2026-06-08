using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(CalculatedMember))]
[KnownType(typeof(Member))]
[Serializable]
[XmlInclude(typeof(CalculatedMember))]
public class MemberCollection : Collection<Member>, IDiffable
{
	private string stringRepresentation;

	private bool stringRepresentationIsDirty = true;

	protected override void InsertItem(int index, Member value)
	{
		stringRepresentationIsDirty = true;
		base.InsertItem(index, value);
	}

	protected override void RemoveItem(int index)
	{
		stringRepresentationIsDirty = true;
		base.RemoveItem(index);
	}

	protected override void SetItem(int index, Member item)
	{
		stringRepresentationIsDirty = true;
		base.SetItem(index, item);
	}

	public bool ContainsSet()
	{
		if (base.Count == 0)
		{
			return false;
		}
		if (base.Count == 1)
		{
			return base[0].MemberOperation != null;
		}
		string text = null;
		using (IEnumerator<Member> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Member current = enumerator.Current;
				if (text == null)
				{
					text = current.DimensionUniqueName;
				}
				else if (string.Compare(current.DimensionUniqueName, text, StringComparison.OrdinalIgnoreCase) != 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public string GetMdxExpression()
	{
		string[] array = new string[base.Count];
		int num = 0;
		using (IEnumerator<Member> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Member current = enumerator.Current;
				string text = current.UniqueName;
				if (current.MemberOperation != null)
				{
					text = current.MemberOperation.GetMdxExpression(current.UniqueName);
				}
				array[num++] = text;
			}
		}
		return string.Join(",", array);
	}

	public void AddRange(ICollection<Member> c)
	{
		foreach (Member item in c)
		{
			Add(item);
		}
	}

	public virtual object Clone()
	{
		MemberCollection memberCollection = new MemberCollection();
		using IEnumerator<Member> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			Member current = enumerator.Current;
			memberCollection.Add(current.Clone() as Member);
		}
		return memberCollection;
	}

	public string SerializeToXml()
	{
		MemoryStream memoryStream = new MemoryStream();
		XmlTextWriter xmlTextWriter = null;
		string result;
		try
		{
			XmlTextWriter xmlTextWriter2 = new XmlTextWriter(memoryStream, Encoding.Unicode);
			xmlTextWriter2.Formatting = System.Xml.Formatting.Indented;
			xmlTextWriter2.Indentation = 0;
			xmlTextWriter = xmlTextWriter2;
			xmlTextWriter.WriteStartDocument();
			SerializeToXml(xmlTextWriter);
			xmlTextWriter.WriteEndDocument();
			xmlTextWriter.Flush();
		}
		finally
		{
			memoryStream.Seek(0L, SeekOrigin.Begin);
			StreamReader streamReader = new StreamReader(memoryStream);
			result = streamReader.ReadToEnd();
			streamReader.Close();
			xmlTextWriter?.Close();
		}
		return result;
	}

	public void SerializeToXml(XmlTextWriter writer)
	{
		writer.WriteStartElement("msfs");
		using (IEnumerator<Member> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Member current = enumerator.Current;
				current.SerializeToXml(writer);
			}
		}
		writer.WriteEndElement();
	}

	public static MemberCollection DeserializeFromXml(string xml)
	{
		MemberCollection memberCollection = new MemberCollection();
		if (!string.IsNullOrEmpty(xml))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlReader.Create(new StringReader(xml)))
			{
				xmlDocument.Load(reader);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("msfs/msf");
			if (xmlNodeList != null)
			{
				foreach (XmlNode item in xmlNodeList)
				{
					string text = item.Attributes["UniqueName"]?.Value;
					string text2 = item.Attributes["Caption"]?.Value;
					string dimensionName = item.Attributes["DimensionName"]?.Value;
					string dimensionUniqueName = item.Attributes["DimensionUniqueName"]?.Value;
					string value = item.Attributes["MemberType"]?.Value;
					string text3 = item.Attributes["Expression"]?.Value;
					XmlAttribute xmlAttribute = item.Attributes["HierarchyPath"];
					string hierarchyPath = xmlAttribute?.Value;
					MemberType memberType;
					try
					{
						memberType = ((xmlAttribute != null) ? ((MemberType)Enum.Parse(typeof(MemberType), value, ignoreCase: true)) : MemberType.Regular);
					}
					catch (ArgumentException)
					{
						memberType = MemberType.Regular;
					}
					string levelName = item.Attributes["LevelName"]?.Value;
					MemberOperation memberOperation = null;
					if (MemberType.Operation == memberType && item.HasChildNodes)
					{
						string outerXml = item.FirstChild.OuterXml;
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(MemberOperation));
						XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
						xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
						xmlReaderSettings.IgnoreComments = true;
						xmlReaderSettings.IgnoreWhitespace = true;
						xmlReaderSettings.IgnoreProcessingInstructions = true;
						using XmlReader xmlReader = XmlReader.Create(new StringReader(outerXml), xmlReaderSettings);
						memberOperation = (MemberOperation)xmlSerializer.Deserialize(xmlReader);
					}
					if (text != null && text2 != null)
					{
						Member member = null;
						if (text3 != null)
						{
							CalculatedMember calculatedMember = new CalculatedMember();
							calculatedMember.UniqueName = text;
							calculatedMember.Caption = text2;
							calculatedMember.DimensionName = dimensionName;
							calculatedMember.DimensionUniqueName = dimensionUniqueName;
							calculatedMember.MemberType = memberType;
							calculatedMember.MemberOperation = memberOperation;
							calculatedMember.Expression = text3;
							calculatedMember.LevelName = levelName;
							calculatedMember.HierarchyPath = hierarchyPath;
							member = calculatedMember;
						}
						else
						{
							Member member2 = new Member();
							member2.UniqueName = text;
							member2.Caption = text2;
							member2.DimensionName = dimensionName;
							member2.DimensionUniqueName = dimensionUniqueName;
							member2.MemberType = memberType;
							member2.MemberOperation = memberOperation;
							member2.LevelName = levelName;
							member2.HierarchyPath = hierarchyPath;
							member = member2;
						}
						memberCollection.Add(member);
					}
				}
			}
		}
		return memberCollection;
	}

	public Tuple ToTuple()
	{
		Tuple result = new Tuple();
		using IEnumerator<Member> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			Member current = enumerator.Current;
			Tuple tuple = new Tuple(current);
			result += tuple;
		}
		return result;
	}

	public Member GetByUniqueName(string uniqueName)
	{
		using (IEnumerator<Member> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Member current = enumerator.Current;
				if (current.UniqueName.Equals(uniqueName, StringComparison.OrdinalIgnoreCase))
				{
					stringRepresentationIsDirty = true;
					return current;
				}
			}
		}
		return null;
	}

	public override string ToString()
	{
		if (stringRepresentationIsDirty)
		{
			stringRepresentationIsDirty = false;
			stringRepresentation = GetMdxExpression();
		}
		return stringRepresentation;
	}

	public string DisplayNames()
	{
		string[] array = new string[base.Count];
		int num = 0;
		using (IEnumerator<Member> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Member current = enumerator.Current;
				array[num++] = current.DisplayName;
			}
		}
		return string.Join(", ", array);
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is MemberCollection memberCollection))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		if (base.Count != memberCollection.Count)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("MemberCollection_Count"), memberCollection.Count.ToString(CultureInfo.CurrentCulture), base.Count.ToString(CultureInfo.CurrentCulture)));
			return diffCollection;
		}
		int num = 0;
		using IEnumerator<Member> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			Member current = enumerator.Current;
			diffCollection.AddRange(current.Diff(memberCollection[num]));
			num++;
		}
		return diffCollection;
	}

	public void Sort()
	{
		if (base.Items is List<Member> list)
		{
			list.Sort();
		}
	}
}
