using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Administration;

public sealed class ConverterMessageCollection : IEnumerable<ConverterMessage>, IEnumerable, IXmlSerializable
{
	private ConverterLog _log;

	private List<ConverterMessage> _convertedMessages;

	public bool ContainsFailure
	{
		get
		{
			if (_log != null)
			{
				return _log.Failed();
			}
			using (IEnumerator<ConverterMessage> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ConverterMessage current = enumerator.Current;
					if (current != null && current.Type == ConverterMessage.MessageType.Error)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public int Count => _convertedMessages.Count;

	public ConverterMessage this[int index] => _convertedMessages[index];

	internal ConverterMessageCollection(ConverterLog log, bool filterForDesignChecker)
	{
		_log = log;
		_convertedMessages = new List<ConverterMessage>(log.Count);
		foreach (ConverterLogEntry item in _log)
		{
			if (!filterForDesignChecker || item.MessageInfo.ShowInDesignChecker)
			{
				_convertedMessages.Add(new ConverterMessage(item));
			}
		}
	}

	public ConverterMessageCollection()
	{
		_convertedMessages = new List<ConverterMessage>();
	}

	public void Add(ConverterMessage message)
	{
		EnsureWritable();
		_convertedMessages.Add(message);
	}

	public IEnumerator<ConverterMessage> GetEnumerator()
	{
		return _convertedMessages.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _convertedMessages.GetEnumerator();
	}

	private void EnsureWritable()
	{
		if (_log != null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ReadOnlyInvalidOperation)));
		}
	}

	internal void Serialize(XmlWriter writer)
	{
		writer.WriteStartElement("Messages", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
		using (IEnumerator<ConverterMessage> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ConverterMessage current = enumerator.Current;
				current.Serialize(writer);
			}
		}
		writer.WriteEndElement();
	}

	XmlSchema IXmlSerializable.GetSchema()
	{
		return null;
	}

	void IXmlSerializable.ReadXml(XmlReader reader)
	{
	}

	void IXmlSerializable.WriteXml(XmlWriter writer)
	{
		Serialize(writer);
	}
}
