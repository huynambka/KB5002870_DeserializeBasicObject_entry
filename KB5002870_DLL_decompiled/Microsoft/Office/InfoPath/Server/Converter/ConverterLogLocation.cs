using System;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Converter;

[Serializable]
internal sealed class ConverterLogLocation
{
	private string _controlId;

	private string _fileName;

	private int _lineNumber = -1;

	private int _linePosition = -1;

	public string ControlId
	{
		get
		{
			return _controlId;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				_controlId = value;
			}
		}
	}

	public string FileName
	{
		get
		{
			return _fileName;
		}
		set
		{
			_fileName = value;
		}
	}

	public int LineNumber
	{
		get
		{
			return _lineNumber;
		}
		set
		{
			_lineNumber = value;
		}
	}

	public int LinePosition
	{
		get
		{
			return _linePosition;
		}
		set
		{
			_linePosition = value;
		}
	}

	private ConverterLogLocation()
	{
	}

	private ConverterLogLocation(string controlId, string fileName, int lineNumber, int linePosition)
	{
		_controlId = controlId;
		_fileName = fileName;
		_lineNumber = lineNumber;
		_linePosition = linePosition;
	}

	internal static ConverterLogLocation Create(string fileName, ConverterLogLocation logLocation)
	{
		ConverterLogLocation converterLogLocation = logLocation.Clone();
		converterLogLocation.FileName = fileName;
		return converterLogLocation;
	}

	internal static ConverterLogLocation Create(string controlId, string fileName, int lineNumber, int linePosition)
	{
		return new ConverterLogLocation(controlId, fileName, lineNumber, linePosition);
	}

	internal static ConverterLogLocation Create(string fileName)
	{
		return Create(null, fileName, -1, -1);
	}

	internal static ConverterLogLocation Create(string fileName, XmlReader reader)
	{
		IXmlLineInfo lineInfo = reader as IXmlLineInfo;
		return Create(fileName, lineInfo);
	}

	internal static ConverterLogLocation Create(string fileName, IXmlLineInfo lineInfo)
	{
		if (lineInfo != null && lineInfo.HasLineInfo())
		{
			return Create(null, fileName, lineInfo.LineNumber, lineInfo.LinePosition);
		}
		return Create(fileName);
	}

	internal static ConverterLogLocation Create(XslElement xslElement)
	{
		ConverterLogLocation logLocation = xslElement.LogLocation;
		if (!string.IsNullOrEmpty(logLocation.ControlId))
		{
			return logLocation;
		}
		string controlId = ConverterUtils.GetControlId(xslElement);
		ConverterLogLocation converterLogLocation = logLocation.Clone();
		converterLogLocation.ControlId = controlId;
		return converterLogLocation;
	}

	internal static ConverterLogLocation Create(BaseControl baseControl)
	{
		return baseControl.LogLocation;
	}

	internal static ConverterLogLocation Create()
	{
		return new ConverterLogLocation();
	}

	internal static ConverterLogLocation Manifest(XPathNavigator navigator)
	{
		return Create("manifest.xsf");
	}

	internal static ConverterLogLocation NoInformation()
	{
		return new ConverterLogLocation();
	}

	internal ConverterLogLocation Clone()
	{
		return new ConverterLogLocation(_controlId, _fileName, _lineNumber, _linePosition);
	}

	internal string BuildLocationInfo()
	{
		if (string.IsNullOrEmpty(ControlId))
		{
			if (LineNumber >= 0 && LinePosition >= 0)
			{
				return string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterLogVisualizerFileAndLineFormat)), new object[3]
				{
					SPHttpUtility.HtmlEncode(FileName),
					LineNumber,
					LinePosition
				});
			}
			if (!string.IsNullOrEmpty(FileName))
			{
				return SPHttpUtility.HtmlEncode(FileName);
			}
			return string.Empty;
		}
		if (LineNumber >= 0 && LinePosition >= 0)
		{
			return string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterLogVisualizerFileAndLineAndControlIdFormat)), SPHttpUtility.HtmlEncode(FileName), LineNumber, LinePosition, SPHttpUtility.HtmlEncode(ControlId));
		}
		if (!string.IsNullOrEmpty(FileName))
		{
			return string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterLogVisualizerFileAndControlIdFormat)), new object[2]
			{
				SPHttpUtility.HtmlEncode(FileName),
				SPHttpUtility.HtmlEncode(ControlId)
			});
		}
		return string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterLogVisualizerControlIdFormat)), new object[1] { SPHttpUtility.HtmlEncode(ControlId) });
	}
}
