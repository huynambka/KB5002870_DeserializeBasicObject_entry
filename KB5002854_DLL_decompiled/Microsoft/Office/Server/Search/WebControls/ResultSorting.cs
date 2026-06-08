using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

public class ResultSorting
{
	private List<SortableField> fields = new List<SortableField>();

	public List<SortableField> SortableFields => fields;

	internal SortableField FieldById(string fieldId)
	{
		foreach (SortableField field in fields)
		{
			if (field.FieldID.Equals(fieldId, StringComparison.InvariantCultureIgnoreCase))
			{
				return field;
			}
		}
		return null;
	}

	internal SortableField DefaultSortField()
	{
		if (fields == null)
		{
			return null;
		}
		foreach (SortableField field in fields)
		{
			if (field.IsDefault)
			{
				return field;
			}
		}
		return null;
	}

	internal bool ContainsFieldID(string sort)
	{
		foreach (SortableField field in fields)
		{
			if (field.FieldID.Equals(sort, StringComparison.InvariantCultureIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public override string ToString()
	{
		if (fields != null)
		{
			string text = "";
			{
				foreach (SortableField field in fields)
				{
					object obj = text;
					text = string.Concat(obj, " ", field, "\n");
				}
				return text;
			}
		}
		return base.ToString();
	}

	internal static ResultSorting GetResultSorting(string xmlConfiguration)
	{
		if (xmlConfiguration == null || string.IsNullOrEmpty(xmlConfiguration.Trim()))
		{
			return new ResultSorting();
		}
		try
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ResultSorting));
			using XmlReader xmlReader = XmlReader.Create(new StringReader(xmlConfiguration));
			return xmlSerializer.Deserialize(xmlReader) as ResultSorting;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684943978u, ULSCat.msoulscat_SEARCH_Query, ex);
		}
		return new ResultSorting();
	}

	internal static string GetResultSortingXML(ResultSorting resultSorting)
	{
		try
		{
			string text = null;
			MemoryStream w = new MemoryStream();
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ResultSorting));
			XmlTextWriter xmlTextWriter = new XmlTextWriter(w, Encoding.UTF8);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlSerializer.Serialize(xmlTextWriter, resultSorting);
			w = (MemoryStream)xmlTextWriter.BaseStream;
			return UTF8ByteArrayToString(w.ToArray());
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684943979u, ULSCat.msoulscat_SEARCH_Query, ex);
			return null;
		}
	}

	internal static string UTF8ByteArrayToString(byte[] characters)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return uTF8Encoding.GetString(characters);
	}

	internal static byte[] StringToUTF8ByteArray(string pXmlString)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return uTF8Encoding.GetBytes(pXmlString);
	}
}
