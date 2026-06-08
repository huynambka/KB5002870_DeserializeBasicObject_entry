using System.Globalization;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Administration;

public sealed class ConverterSourceLocation
{
	private ConverterLogLocation _location;

	private string _controlId;

	private string _fileName;

	private int _lineNumber;

	private int _linePosition;

	public string ControlId
	{
		get
		{
			if (_location == null)
			{
				return _controlId;
			}
			return _location.ControlId;
		}
		set
		{
			EnsureWritable();
			_controlId = value;
		}
	}

	public string FileName
	{
		get
		{
			if (_location == null)
			{
				return _fileName;
			}
			return _location.FileName;
		}
		set
		{
			EnsureWritable();
			_fileName = value;
		}
	}

	public int LineNumber
	{
		get
		{
			if (_location == null)
			{
				return _lineNumber;
			}
			return _location.LineNumber;
		}
		set
		{
			EnsureWritable();
			_lineNumber = value;
		}
	}

	public int LinePosition
	{
		get
		{
			if (_location == null)
			{
				return _linePosition;
			}
			return _location.LinePosition;
		}
		set
		{
			EnsureWritable();
			_linePosition = value;
		}
	}

	internal ConverterSourceLocation(ConverterLogLocation location)
	{
		_location = location;
	}

	public ConverterSourceLocation()
	{
	}

	private void EnsureWritable()
	{
		if (_location != null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ReadOnlyInvalidOperation)));
		}
	}

	private bool HasInformation()
	{
		if (_location == null)
		{
			return false;
		}
		if (_location.LineNumber < 0 && _location.LinePosition < 0 && string.IsNullOrEmpty(_location.FileName))
		{
			return !string.IsNullOrEmpty(_location.ControlId);
		}
		return true;
	}

	internal void Serialize(XmlWriter writer)
	{
		if (_location != null && HasInformation())
		{
			writer.WriteStartElement("SourceLocation", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
			if (!string.IsNullOrEmpty(ControlId))
			{
				writer.WriteAttributeString("ControlId", ControlId);
			}
			if (!string.IsNullOrEmpty(FileName))
			{
				writer.WriteAttributeString("FileName", FileName);
			}
			if (LineNumber >= 0)
			{
				writer.WriteAttributeString("LineNumber", LineNumber.ToString(CultureInfo.InvariantCulture));
			}
			if (LinePosition >= 0)
			{
				writer.WriteAttributeString("LinePosition", LinePosition.ToString(CultureInfo.InvariantCulture));
			}
			writer.WriteEndElement();
		}
	}
}
