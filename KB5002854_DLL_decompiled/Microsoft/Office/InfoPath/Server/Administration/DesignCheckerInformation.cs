using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Administration;

public sealed class DesignCheckerInformation : IXmlSerializable
{
	private ConverterLog _converterLog;

	private string _applicationId;

	private int _lcid;

	private ConverterCategoryCollection _converterCategoryCollection;

	private ConverterMessageCollection _converterMessages;

	public string ApplicationId
	{
		get
		{
			return _applicationId;
		}
		set
		{
			EnsureWritable();
			_applicationId = value;
		}
	}

	public int Lcid
	{
		get
		{
			return _lcid;
		}
		set
		{
			EnsureWritable();
			_lcid = value;
		}
	}

	public ConverterCategoryCollection Categories
	{
		get
		{
			if (_converterLog != null && _converterCategoryCollection == null)
			{
				_converterCategoryCollection = ConverterCategoryCollection.BuildConverterCategoryCollection();
			}
			return _converterCategoryCollection;
		}
		set
		{
			EnsureWritable();
			_converterCategoryCollection = value;
		}
	}

	public ConverterMessageCollection Messages
	{
		get
		{
			if (_converterLog != null && _converterMessages == null)
			{
				_converterMessages = new ConverterMessageCollection(_converterLog, filterForDesignChecker: true);
			}
			return _converterMessages;
		}
		set
		{
			EnsureWritable();
			_converterMessages = value;
		}
	}

	internal DesignCheckerInformation(ConverterLog converterLog, string applicationId, int lcid)
	{
		_applicationId = applicationId;
		_lcid = lcid;
		_converterLog = converterLog;
	}

	public DesignCheckerInformation()
	{
	}

	private void EnsureWritable()
	{
		if (_converterLog != null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ReadOnlyInvalidOperation)));
		}
	}

	internal void Serialize(XmlWriter writer)
	{
		writer.WriteStartElement("ApplicationId", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
		writer.WriteString(ApplicationId);
		writer.WriteEndElement();
		writer.WriteStartElement("Lcid", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
		writer.WriteString(Lcid.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
		Categories.Serialize(writer);
		Messages.Serialize(writer);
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
