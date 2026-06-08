using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class AspxWriter
{
	private AspxDocument _document;

	private AspxControl _currentControl;

	internal AspxDocument Document => _document;

	internal AspxControl CurrentControl => _currentControl;

	internal AspxWriter()
	{
	}

	internal void WriteStartDocument(CssStyleSheet cssStyleSheet, ConverterLogLocation logLocation)
	{
		_document = new AspxDocument(logLocation);
		_document.CssStyleSheet = cssStyleSheet.Clone();
		_currentControl = _document;
	}

	internal void WriteEndDocument()
	{
		_currentControl = null;
	}

	internal void WriteStartElement(string name, ConverterLogLocation logLocation)
	{
		AspxControl aspxControl = new AspxHtmlControl(_currentControl, name, logLocation);
		_currentControl.ChildControls.Add(aspxControl);
		_currentControl = aspxControl;
	}

	internal void WriteEndElement()
	{
		WriteEndControl();
	}

	internal void WriteInfoPathStartControl(string name, ConverterLogLocation logLocation)
	{
		AspxControl aspxControl = new AspxInfoPathControl(_currentControl, name, logLocation);
		_currentControl.ChildControls.Add(aspxControl);
		_currentControl = aspxControl;
	}

	internal void WriteInfoPathEndControl()
	{
		WriteEndControl();
	}

	internal void WriteAttributeString(string name, string value)
	{
		Dictionary<string, string> attributes = _currentControl.Attributes;
		if (attributes.ContainsKey(name))
		{
			attributes.Remove(name);
		}
		attributes.Add(name, value);
	}

	internal void WriteString(string text, ConverterLogLocation logLocation)
	{
		AspxText item = new AspxText(_currentControl, text, logLocation);
		_currentControl.ChildControls.Add(item);
	}

	private void WriteEndControl()
	{
		_currentControl = _currentControl.Parent;
	}
}
