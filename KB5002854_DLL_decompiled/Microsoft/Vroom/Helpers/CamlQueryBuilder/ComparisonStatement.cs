using System;
using System.Xml;

namespace Microsoft.Vroom.Helpers.CamlQueryBuilder;

internal abstract class ComparisonStatement : ICamlQueryMember
{
	public abstract void AddToXmlWriter(XmlWriter writer);
}
internal class ComparisonStatement<T> : ComparisonStatement
{
	public string Field { get; private set; }

	public string Value { get; private set; }

	public ComparisonType ComparisonType { get; private set; }

	public ComparisonStatement(ComparisonType comparisonType, string fieldName, string fieldValue)
	{
		Field = fieldName;
		Value = fieldValue;
		ComparisonType = comparisonType;
	}

	public override void AddToXmlWriter(XmlWriter xmlWriter)
	{
		if (ComparisonType == ComparisonType.Equals)
		{
			string localName = "Eq";
			xmlWriter.WriteStartElement(localName);
			xmlWriter.WriteStartElement("FieldRef");
			xmlWriter.WriteAttributeString("Name", Field);
			xmlWriter.WriteEndElement();
			string value;
			if (typeof(T) == typeof(string))
			{
				value = "Text";
			}
			else if (typeof(T) == typeof(int))
			{
				value = "Integer";
			}
			else
			{
				if (!(typeof(T) == typeof(Guid)))
				{
					throw new ArgumentException($"The type {typeof(T).FullName} is not supported as a value type.");
				}
				value = "GUID";
			}
			xmlWriter.WriteStartElement("Value");
			xmlWriter.WriteAttributeString("Type", value);
			xmlWriter.WriteString(Value);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			return;
		}
		throw new ArgumentException($"The comparison type {ComparisonType} is not supported.");
	}
}
