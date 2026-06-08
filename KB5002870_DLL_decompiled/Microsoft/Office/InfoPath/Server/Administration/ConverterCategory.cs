using System.Globalization;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Administration;

public sealed class ConverterCategory
{
	private bool _initializedFromStruct;

	private ConverterLogEntry.ConverterCategoryInfo _categoryInfo;

	private ConverterMessage.Category _id;

	private string _localizedLabel;

	private bool _hideWarningsByDefault;

	public ConverterMessage.Category Id
	{
		get
		{
			if (!_initializedFromStruct)
			{
				return _id;
			}
			return _categoryInfo.Id;
		}
		set
		{
			EnsureWritable();
			_id = value;
		}
	}

	public string Label
	{
		get
		{
			if (!_initializedFromStruct)
			{
				return _localizedLabel;
			}
			return InfoPathResourceManager.GetString(_categoryInfo.Text);
		}
		set
		{
			EnsureWritable();
			_localizedLabel = value;
		}
	}

	public bool HideWarningsByDefault
	{
		get
		{
			if (!_initializedFromStruct)
			{
				return _hideWarningsByDefault;
			}
			return _categoryInfo.HideWarningsByDefault;
		}
		set
		{
			EnsureWritable();
			_hideWarningsByDefault = value;
		}
	}

	internal ConverterCategory(ConverterLogEntry.ConverterCategoryInfo categoryInfo)
	{
		_initializedFromStruct = true;
		_categoryInfo = categoryInfo;
	}

	public ConverterCategory()
	{
	}

	private void EnsureWritable()
	{
		if (_initializedFromStruct)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ReadOnlyInvalidOperation)));
		}
	}

	internal void Serialize(XmlWriter writer)
	{
		if (_initializedFromStruct)
		{
			writer.WriteStartElement("Category", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
			writer.WriteStartElement("Id", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
			writer.WriteString(_categoryInfo.SerializationValue);
			writer.WriteEndElement();
			writer.WriteStartElement("Label", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
			writer.WriteString(Label);
			writer.WriteEndElement();
			writer.WriteStartElement("HideWarningsByDefault", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
			writer.WriteString(HideWarningsByDefault ? "true" : "false");
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}
}
