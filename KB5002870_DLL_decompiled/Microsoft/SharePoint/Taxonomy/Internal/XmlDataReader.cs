using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class XmlDataReader : IDataReader, IDisposable
{
	public const string EmptyChangeResult = "<?xml version=\"1.0\" encoding=\"utf-16\"?><Root />";

	private Dictionary<string, string> attributes;

	private bool initialized;

	private XmlTextReader reader;

	private string xmlData;

	public string LocalName
	{
		get
		{
			Validate();
			return Reader.LocalName;
		}
	}

	internal bool IsNextResult
	{
		get
		{
			if (Reader == null)
			{
				throw new InvalidOperationException();
			}
			return Reader.LocalName.Equals("NextResult", StringComparison.OrdinalIgnoreCase);
		}
	}

	private XmlTextReader Reader
	{
		get
		{
			if (reader == null)
			{
				reader = new XmlTextReader(new StringReader(xmlData));
				reader.DtdProcessing = DtdProcessing.Prohibit;
			}
			return reader;
		}
	}

	public XmlDataReader(XmlTextReader xmlReader)
	{
		CommonUtilities.ConfirmNotNull(xmlReader, "xmlReader");
		reader = xmlReader;
	}

	public XmlDataReader(string xmlData)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(xmlData, "xmlData");
		this.xmlData = xmlData;
	}

	public bool Contains(string name)
	{
		Validate();
		return attributes.ContainsKey(name);
	}

	public bool GetBoolean(string name)
	{
		Validate();
		string text = attributes[name];
		if (!bool.TryParse(text, out var result))
		{
			throw new InvalidCastException(Resources.GetFormattedString("ErrorXmlAttributeInvalidCastBoolean", text, name));
		}
		return result;
	}

	public DateTime GetDateTime(string name)
	{
		Validate();
		string text = attributes[name];
		try
		{
			return XmlConvert.ToDateTime(text, XmlDateTimeSerializationMode.Utc);
		}
		catch (ArgumentException)
		{
			throw new InvalidCastException(Resources.GetFormattedString("ErrorXmlAttributeInvalidCastDateTime", text, name));
		}
	}

	public Guid GetGuid(string name)
	{
		Validate();
		string text = attributes[name];
		try
		{
			return new Guid(text);
		}
		catch (FormatException innerException)
		{
			throw new InvalidCastException(Resources.GetFormattedString("ErrorXmlAttributeInvalidCastGuid", text, name), innerException);
		}
		catch (OverflowException innerException2)
		{
			throw new InvalidCastException(Resources.GetFormattedString("ErrorXmlAttributeInvalidCastGuid", text, name), innerException2);
		}
	}

	public int GetInt(string name)
	{
		Validate();
		string text = attributes[name];
		if (!int.TryParse(text, out var result))
		{
			throw new InvalidCastException(Resources.GetFormattedString("ErrorXmlAttributeInvalidCastInteger", text, name));
		}
		return result;
	}

	public string GetString(string name)
	{
		Validate();
		return attributes[name];
	}

	public bool TryGetBoolean(string name, bool defaultValue)
	{
		if (Contains(name))
		{
			return GetBoolean(name);
		}
		return defaultValue;
	}

	public DateTime TryGetDateTime(string name, DateTime defaultValue)
	{
		if (Contains(name))
		{
			return GetDateTime(name);
		}
		return defaultValue;
	}

	public Guid TryGetGuid(string name, Guid defaultValue)
	{
		if (Contains(name))
		{
			return GetGuid(name);
		}
		return defaultValue;
	}

	public int TryGetInt(string name, int defaultValue)
	{
		if (Contains(name))
		{
			return GetInt(name);
		}
		return defaultValue;
	}

	public string TryGetString(string name, string defaultValue)
	{
		if (Contains(name))
		{
			return GetString(name);
		}
		return defaultValue;
	}

	public bool IsNull(string name)
	{
		if (attributes.ContainsKey(name))
		{
			return attributes[name] == null;
		}
		return true;
	}

	public bool NextResult()
	{
		bool flag = false;
		if (!IsNextResult)
		{
			while (Reader.Read() && !IsNextResult)
			{
			}
		}
		return IsNextResult;
	}

	public bool Read()
	{
		bool flag = false;
		do
		{
			flag = Reader.Read();
		}
		while (flag && Reader.NodeType != XmlNodeType.Element && !IsNextResult);
		if (IsNextResult)
		{
			return false;
		}
		if (flag)
		{
			ReadRow();
		}
		return flag;
	}

	public string ReadAll()
	{
		return xmlData;
	}

	public void Dispose()
	{
		if (reader != null)
		{
			reader.Close();
			reader = null;
		}
	}

	private void ReadRow()
	{
		attributes = new Dictionary<string, string>();
		if (Reader.MoveToFirstAttribute())
		{
			attributes.Add(Reader.LocalName, Reader.Value);
			while (Reader.MoveToNextAttribute())
			{
				attributes.Add(Reader.LocalName, Reader.Value);
			}
		}
		Reader.MoveToElement();
		initialized = true;
	}

	private void Validate()
	{
		if (!initialized || Reader == null)
		{
			throw new InvalidOperationException();
		}
	}
}
