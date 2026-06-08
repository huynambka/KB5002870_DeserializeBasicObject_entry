using System;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Visio.Server.Administration;

public abstract class SettingsBase<T>
{
	private Guid id;

	public Guid Id
	{
		get
		{
			if (id == Guid.Empty)
			{
				id = Guid.NewGuid();
			}
			return id;
		}
		set
		{
			id = value;
		}
	}

	public static T Deserialize(string xml)
	{
		if (string.IsNullOrEmpty(xml))
		{
			throw new ArgumentNullException("xml");
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		using StringReader input = new StringReader(xml);
		try
		{
			XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				XmlResolver = null
			});
			return (T)xmlSerializer.Deserialize(xmlReader);
		}
		catch (InvalidOperationException)
		{
			throw;
		}
	}

	public string Serialize()
	{
		XmlSerializer xmlSerializer = new XmlSerializer(GetType());
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		try
		{
			xmlSerializer.Serialize(stringWriter, this);
		}
		catch (InvalidOperationException)
		{
			throw;
		}
		stringWriter.Flush();
		string text = stringWriter.ToString();
		text = text.Replace("xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"", "");
		text = text.Replace("xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"", "");
		return text.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "").Trim();
	}

	internal static bool IsValidStringSetting(string value)
	{
		return !string.IsNullOrEmpty(value);
	}

	internal static bool IsValidIntegerSetting(int value)
	{
		return value > 0;
	}
}
