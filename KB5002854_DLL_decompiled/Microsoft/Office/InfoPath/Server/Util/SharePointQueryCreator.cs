using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class SharePointQueryCreator
{
	internal class QueryComponent
	{
		internal enum Operator
		{
			Equal,
			NotEqual,
			Greater,
			Less
		}

		[Flags]
		internal enum FieldFlags
		{
			None = 0,
			UseLookupById = 1
		}

		private Operator _operation;

		private string _fieldName;

		private string _fieldType;

		private bool _queryByLookupId;

		private string _value;

		internal string FieldName => _fieldName;

		internal string FieldType => _fieldType;

		internal bool QueryByLookupId => _queryByLookupId;

		internal string Value => _value;

		internal Operator Operation => _operation;

		internal QueryComponent(string fieldName, Operator operation, string value, string fieldType, FieldFlags flags)
		{
			_fieldName = fieldName;
			_operation = operation;
			if ((flags & FieldFlags.UseLookupById) == FieldFlags.UseLookupById && fieldType.Equals("Lookup"))
			{
				_fieldType = "int";
				_queryByLookupId = true;
			}
			else
			{
				_queryByLookupId = false;
				_fieldType = fieldType;
			}
			if (fieldType != null && fieldType.Equals("Boolean"))
			{
				string text = value.Trim();
				if (text.Equals("true", StringComparison.OrdinalIgnoreCase))
				{
					value = "1";
				}
				else if (text.Equals("false", StringComparison.OrdinalIgnoreCase))
				{
					value = "0";
				}
			}
			_value = value;
		}

		internal static QueryComponent FieldEquals(string fieldName, string value, string fieldType)
		{
			return new QueryComponent(fieldName, Operator.Equal, value, fieldType, FieldFlags.None);
		}

		internal static QueryComponent FieldEquals(string fieldName, string value, string fieldType, FieldFlags flags)
		{
			return new QueryComponent(fieldName, Operator.Equal, value, fieldType, flags);
		}

		internal static QueryComponent FieldRef(string fieldName)
		{
			return new QueryComponent(fieldName, Operator.Equal, null, null, FieldFlags.None);
		}
	}

	internal static SPQuery CreateSimpleQuery(string fieldName, string fieldValue, string orderByClause)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = CreateSimpleQueryString(fieldName, fieldValue, "Text") + orderByClause;
		return val;
	}

	private static string CreateSimpleQueryString(string fieldName, string fieldValue, string fieldType)
	{
		List<QueryComponent> list = new List<QueryComponent>();
		list.Add(QueryComponent.FieldEquals(fieldName, fieldValue, fieldType));
		return BuildQuery(list);
	}

	internal static string CreateQueryString(string fieldName, string fieldValue, string fieldType, string field2Name, string field2Value, string field2Type)
	{
		List<QueryComponent> list = new List<QueryComponent>();
		list.Add(QueryComponent.FieldEquals(fieldName, fieldValue, fieldType));
		list.Add(QueryComponent.FieldEquals(field2Name, field2Value, field2Type));
		return BuildQuery(list);
	}

	internal static SPQuery CreateQueryAll(uint rowLimit)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = "<Query></Query>";
		if (rowLimit != 0 && rowLimit < 200)
		{
			val.RowLimit = rowLimit;
		}
		else
		{
			val.RowLimit = 200u;
		}
		return val;
	}

	internal static string CreateOrderBy(string fieldName, bool ascending)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = false;
		xmlWriterSettings.OmitXmlDeclaration = true;
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings))
		{
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("OrderBy");
			xmlWriter.WriteStartElement("FieldRef");
			xmlWriter.WriteAttributeString("Name", fieldName);
			xmlWriter.WriteAttributeString("Ascending", ascending ? "TRUE" : "FALSE");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		return stringWriter.ToString();
	}

	internal static string BuildQuery(List<QueryComponent> components)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.OmitXmlDeclaration = true;
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings))
		{
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("Where");
			int startIndex = 0;
			int count = components.Count;
			WriteSegment(components, startIndex, count, xmlWriter);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		return stringWriter.ToString();
	}

	internal static string BuildViewFields(List<QueryComponent> components)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		int count = components.Count;
		for (int i = 0; i < count; i++)
		{
			stringWriter.Write("<FieldRef Name=\"");
			stringWriter.Write(components[i].FieldName);
			stringWriter.Write("\" />");
		}
		return stringWriter.ToString();
	}

	private static void WriteSegment(List<QueryComponent> components, int startIndex, int count, XmlWriter xmlWriter)
	{
		switch (count)
		{
		case 0:
			return;
		case 1:
			WriteComponent(xmlWriter, components[startIndex]);
			return;
		}
		xmlWriter.WriteStartElement("And");
		WriteSegment(components, startIndex, count / 2, xmlWriter);
		WriteSegment(components, startIndex + count / 2, count - count / 2, xmlWriter);
		xmlWriter.WriteEndElement();
	}

	private static string TagByOperator(QueryComponent.Operator comparisonOperator)
	{
		string text = null;
		return comparisonOperator switch
		{
			QueryComponent.Operator.Equal => "Eq", 
			QueryComponent.Operator.NotEqual => "Neq", 
			QueryComponent.Operator.Greater => "Gt", 
			QueryComponent.Operator.Less => "Lt", 
			_ => throw new NotSupportedException(), 
		};
	}

	private static void WriteComponent(XmlWriter xmlWriter, QueryComponent component)
	{
		xmlWriter.WriteStartElement(TagByOperator(component.Operation));
		xmlWriter.WriteStartElement("FieldRef");
		xmlWriter.WriteAttributeString("Name", component.FieldName);
		if (component.QueryByLookupId)
		{
			xmlWriter.WriteAttributeString("LookupId", "true");
		}
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("Value");
		xmlWriter.WriteAttributeString("Type", component.FieldType);
		xmlWriter.WriteString(component.Value);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}
}
