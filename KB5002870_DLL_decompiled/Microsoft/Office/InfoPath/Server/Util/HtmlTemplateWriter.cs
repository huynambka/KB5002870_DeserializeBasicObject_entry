using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class HtmlTemplateWriter
{
	private enum HtmlTemplateWriterState
	{
		Uninitialized,
		TopOfTemplate,
		InElementDefinition,
		InAttributeDefinition,
		InElementContent,
		Closed
	}

	private const string SpecialValueMarkerStart = "&quot;[[";

	private const string SpecialValueMarkerEnd = "]]&quot;";

	protected ScriptWriter _scriptWriter;

	private StringWriter _stringWriter;

	private HtmlTemplateWriterState _state;

	private Stack<HtmlElement> _elementNesting;

	private bool _useSafeHtml;

	private TextWriter _textWriter;

	private Dictionary<string, int> _specialValueDictionary;

	private ConverterLog _converterLog;

	private View _view;

	private static int _guidLength = Guid.NewGuid().ToString().Length;

	internal HtmlTemplateWriter(ScriptWriter scriptWriter)
	{
		Initialize(scriptWriter, useSafeHtml: false, null, null);
	}

	internal HtmlTemplateWriter(ScriptWriter scriptWriter, bool useSafeHtml, ConverterLog converterLog, View view)
	{
		Initialize(scriptWriter, useSafeHtml, converterLog, view);
	}

	private void Initialize(ScriptWriter scriptWriter, bool useSafeHtml, ConverterLog converterLog, View view)
	{
		_scriptWriter = scriptWriter;
		_stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		_state = HtmlTemplateWriterState.Uninitialized;
		_elementNesting = new Stack<HtmlElement>(255);
		_useSafeHtml = useSafeHtml;
		if (useSafeHtml)
		{
			_textWriter = new StringWriter(CultureInfo.InvariantCulture);
			_specialValueDictionary = new Dictionary<string, int>(StringComparer.Ordinal);
			_converterLog = converterLog;
			_view = view;
		}
	}

	internal void WriteStartTemplate()
	{
		_scriptWriter.WriteStartArray();
		_state = HtmlTemplateWriterState.TopOfTemplate;
	}

	internal void WriteEndTemplate()
	{
		WriteCurrentHtmlFragment();
		if (_useSafeHtml)
		{
			WriteSafeTemplate(_textWriter, _scriptWriter);
		}
		_scriptWriter.WriteEndArray();
		_state = HtmlTemplateWriterState.Closed;
	}

	internal void WriteStartCondition(int specialValue)
	{
		WriteCurrentHtmlFragment();
		if (!_useSafeHtml)
		{
			_scriptWriter.WriteStartArray();
			WriteEncodedSpecialValueRaw(EncodeSpecialValue(specialValue, HtmlEncodingType.NoEncoding));
		}
	}

	internal HtmlEncodingType GetDefaultHtmlEncoding()
	{
		return _state switch
		{
			HtmlTemplateWriterState.InAttributeDefinition => HtmlEncodingType.AttributeValueEncoding, 
			HtmlTemplateWriterState.InElementContent => HtmlEncodingType.ElementContentEncoding, 
			_ => HtmlEncodingType.ElementContentEncoding, 
		};
	}

	internal void WriteEndCondition()
	{
		if (!_useSafeHtml)
		{
			WriteCurrentHtmlFragment();
			_scriptWriter.WriteEndArray();
		}
	}

	internal void WriteStartElement(HtmlElement key)
	{
		Html.ElementInformation elementInformation = Html.GetElementInformation(key);
		EnsureStartElementIsClosed();
		_stringWriter.Write("<");
		_stringWriter.Write(elementInformation.Name);
		_elementNesting.Push(key);
		_state = HtmlTemplateWriterState.InElementDefinition;
	}

	internal void WriteEndElement()
	{
		if (_elementNesting.Count != 0)
		{
			if (_state != HtmlTemplateWriterState.InElementDefinition && _state != HtmlTemplateWriterState.InElementContent)
			{
				throw new InvalidOperationException();
			}
			Html.ElementInformation elementInformation = Html.GetElementInformation(_elementNesting.Pop());
			if (elementInformation.ElementType == Html.ElementType.NonClosing)
			{
				_stringWriter.Write(" />");
			}
			else
			{
				EnsureStartElementIsClosed();
				_stringWriter.Write("</");
				_stringWriter.Write(elementInformation.Name);
				_stringWriter.Write(">");
			}
			_state = HtmlTemplateWriterState.InElementContent;
		}
	}

	private void EnsureStartElementIsClosed()
	{
		if (_state == HtmlTemplateWriterState.InElementDefinition)
		{
			_stringWriter.Write(">");
		}
	}

	internal void WriteElementValue(string value)
	{
		EnsureStartElementIsClosed();
		SPHttpUtility.HtmlEncode(value, (TextWriter)_stringWriter);
		_state = HtmlTemplateWriterState.InElementContent;
	}

	internal void WriteAttribute(HtmlAttribute name, string value)
	{
		Html.AttributeInformation attributeInformation = Html.GetAttributeInformation(name);
		if (attributeInformation.IsUrl)
		{
			if (SPUrlUtility.IsProtocolAllowed(value))
			{
				HttpEncodingUtility.HtmlUrlAttributeEncode(attributeInformation.Name, value, _stringWriter);
			}
			else if (!_view.ConverterData.UnsafeHtmlWarningLogged)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IFSSAFEHTMLCAUGHTMALICIOUSHTML);
				_converterLog.Add(ConverterLogId.ConverterHtmlUnsafe, ConverterLogLocation.Create(_view.OriginalFile.Name), _view.Name);
				_view.ConverterData.UnsafeHtmlWarningLogged = true;
			}
		}
		else
		{
			if (attributeInformation.IsScript)
			{
				value = SPHttpUtility.NoEncode(value);
			}
			HttpEncodingUtility.HtmlAttributeEncode(attributeInformation.Name, value, _stringWriter);
		}
	}

	internal void WriteStartAttribute(HtmlAttribute key)
	{
		WriteStartAttribute(key, verifiedSafeValue: false);
	}

	internal void WriteStartAttribute(HtmlAttribute key, bool verifiedSafeValue)
	{
		if (_state != HtmlTemplateWriterState.InElementDefinition)
		{
			throw new InvalidOperationException();
		}
		Html.AttributeInformation attributeInformation = Html.GetAttributeInformation(key);
		if (attributeInformation.IsScript && !verifiedSafeValue)
		{
			throw new ArgumentException(string.Empty, "key");
		}
		_stringWriter.Write(" ");
		_stringWriter.Write(attributeInformation.Name);
		_stringWriter.Write("=\"");
		_state = HtmlTemplateWriterState.InAttributeDefinition;
	}

	internal void WriteEndAttribute()
	{
		if (_state != HtmlTemplateWriterState.InAttributeDefinition)
		{
			throw new InvalidOperationException();
		}
		_stringWriter.Write('"');
		_state = HtmlTemplateWriterState.InElementDefinition;
	}

	internal void WriteAttributeValue(string value)
	{
		if (_state != HtmlTemplateWriterState.InAttributeDefinition)
		{
			throw new InvalidOperationException();
		}
		HttpEncodingUtility.HtmlAttributeEncode(value, _stringWriter);
	}

	internal void WriteControlPlaceHolder(int specialValue)
	{
		WriteSpecialElementValue(specialValue, HtmlEncodingType.NoEncoding);
	}

	internal void WriteSpecialElementValue(int specialValue)
	{
		WriteSpecialElementValueInitialization();
		int encodedSpecialValue = EncodeSpecialValue(specialValue, GetDefaultHtmlEncoding());
		WriteEncodedSpecialValueRaw(encodedSpecialValue);
	}

	internal void WriteSpecialElementValue(int specialValue, HtmlEncodingType encodingType)
	{
		WriteSpecialElementValueInitialization();
		WriteEncodedSpecialValueRaw(EncodeSpecialValue(specialValue, encodingType));
	}

	private void WriteSpecialElementValueInitialization()
	{
		if (_state != HtmlTemplateWriterState.InElementDefinition && _state != HtmlTemplateWriterState.InElementContent)
		{
			throw new InvalidOperationException();
		}
		EnsureStartElementIsClosed();
		_state = HtmlTemplateWriterState.InElementContent;
	}

	private static int EncodeSpecialValue(int specialValue, HtmlEncodingType encodingType)
	{
		return (int)(specialValue + encodingType);
	}

	internal void WriteSpecialAttributeValue(int specialValue)
	{
		WriteSpecialAttributeValue(specialValue, HtmlEncodingType.AttributeValueEncoding);
	}

	internal void WriteSpecialAttributeValue(int specialValue, HtmlEncodingType encodingType)
	{
		if (_state != HtmlTemplateWriterState.InAttributeDefinition)
		{
			throw new InvalidOperationException();
		}
		WriteEncodedSpecialValueRaw(EncodeSpecialValue(specialValue, encodingType));
	}

	internal void WriteBreak()
	{
		WriteCurrentHtmlFragment();
	}

	private void WriteEncodedSpecialValueRaw(int encodedSpecialValue)
	{
		WriteCurrentHtmlFragment();
		if (_useSafeHtml)
		{
			string text = Guid.NewGuid().ToString();
			string value = "&quot;[[" + text + "]]&quot;";
			_textWriter.Write(value);
			_specialValueDictionary.Add(text, encodedSpecialValue);
		}
		else
		{
			_scriptWriter.WriteValue(encodedSpecialValue);
		}
	}

	protected void WriteCurrentHtmlFragment()
	{
		string value = _stringWriter.GetStringBuilder().ToString();
		if (!string.IsNullOrEmpty(value))
		{
			if (_useSafeHtml)
			{
				_textWriter.Write(value);
			}
			else
			{
				_scriptWriter.WriteValue(value);
			}
			_stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		}
	}

	private void WriteSafeTemplate(TextWriter textWriter, ScriptWriter scriptWriter)
	{
		string[] separator = new string[2] { "&quot;[[", "]]&quot;" };
		textWriter.Flush();
		string text = _textWriter.ToString();
		if (text.Length == 0)
		{
			return;
		}
		string safeHtmlStandardSecurity = SafeHtml.GetSafeHtmlStandardSecurity(text);
		if (safeHtmlStandardSecurity == null)
		{
			_converterLog.Add(ConverterLogId.InvalidHtmlTemplateSafeHtmlTemplate, ConverterLogLocation.Create(_view.OriginalFile.Name), _view.Name);
			return;
		}
		string[] array = safeHtmlStandardSecurity.Split(separator, StringSplitOptions.None);
		if (array.Length % 2 != 1 || array.Length > _specialValueDictionary.Count * 2 + 1)
		{
			_converterLog.Add(ConverterLogId.InvalidHtmlTemplateMarkersDoesntMatchOnFixedUpHtml, ConverterLogLocation.Create(_view.OriginalFile.Name), _view.Name);
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (i % 2 == 0)
			{
				scriptWriter.WriteValue(array[i]);
				continue;
			}
			int value = 0;
			string text2 = array[i];
			if (text2.Length == _guidLength && _specialValueDictionary.TryGetValue(text2, out value))
			{
				scriptWriter.WriteValue(value);
				continue;
			}
			_converterLog.Add(ConverterLogId.InvalidHtmlTemplateCouldNotFindControlGuid, ConverterLogLocation.Create(_view.OriginalFile.Name), _view.Name);
		}
	}
}
