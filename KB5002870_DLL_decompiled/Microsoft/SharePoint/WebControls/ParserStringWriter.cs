using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal sealed class ParserStringWriter : StringWriter
{
	private enum ParserState
	{
		Ready,
		ReadHiddenFieldNameValue,
		ReadHiddenFieldIdAttribute,
		ReadHiddenFieldIdValue,
		ReadHiddenFieldValueAttribute,
		ReadHiddenFieldValueValue
	}

	private bool _parseWrites;

	private List<string> _pendingWrites = new List<string>();

	private ParserState _parserState;

	private bool _secondTry;

	private string _proposedHiddenFieldName = string.Empty;

	private string _matchingHiddenFieldName = string.Empty;

	private StringBuilder _proposedHiddenFieldValue = new StringBuilder();

	private Dictionary<string, string> _hiddenFields = new Dictionary<string, string>();

	public IDictionary<string, string> HiddenFields => _hiddenFields;

	public bool ParseWrites
	{
		get
		{
			return _parseWrites;
		}
		set
		{
			_parseWrites = value;
		}
	}

	public ParserStringWriter()
		: base(CultureInfo.CurrentCulture)
	{
	}

	private void FlushPendingWrites()
	{
		if (_pendingWrites.Count <= 0)
		{
			return;
		}
		foreach (string pendingWrite in _pendingWrites)
		{
			base.Write(pendingWrite);
		}
		_pendingWrites.Clear();
	}

	private void ParseString(string s)
	{
		switch (_parserState)
		{
		case ParserState.Ready:
			if (s == "<input type=\"hidden\" name=\"" || s == "\r\n<input type=\"hidden\" name=\"")
			{
				_parserState = ParserState.ReadHiddenFieldNameValue;
				_pendingWrites.Add(s);
				return;
			}
			break;
		case ParserState.ReadHiddenFieldNameValue:
			_proposedHiddenFieldName += s;
			_pendingWrites.Add(s);
			_parserState = ParserState.ReadHiddenFieldIdAttribute;
			return;
		case ParserState.ReadHiddenFieldIdAttribute:
			if (s == "\" id=\"")
			{
				_parserState = ParserState.ReadHiddenFieldIdValue;
				_pendingWrites.Add(s);
				_secondTry = false;
				return;
			}
			if (!_secondTry)
			{
				_secondTry = true;
				goto case ParserState.ReadHiddenFieldNameValue;
			}
			_parserState = ParserState.Ready;
			break;
		case ParserState.ReadHiddenFieldIdValue:
			_matchingHiddenFieldName += s;
			_pendingWrites.Add(s);
			_parserState = ParserState.ReadHiddenFieldValueAttribute;
			return;
		case ParserState.ReadHiddenFieldValueAttribute:
			if (_matchingHiddenFieldName == _proposedHiddenFieldName && s == "\" value=\"")
			{
				_parserState = ParserState.ReadHiddenFieldValueValue;
				_pendingWrites.Add(s);
				_secondTry = false;
				return;
			}
			if (_matchingHiddenFieldName == _proposedHiddenFieldName && s == "\" value=\"\" />")
			{
				_parserState = ParserState.ReadHiddenFieldValueValue;
				_secondTry = false;
				_proposedHiddenFieldValue.Append("");
				_pendingWrites.Clear();
				if (!_hiddenFields.ContainsKey(_proposedHiddenFieldName))
				{
					string value2 = SPEncode.HtmlDecode(_proposedHiddenFieldValue.ToString());
					_hiddenFields.Add(_proposedHiddenFieldName, value2);
				}
				_proposedHiddenFieldName = string.Empty;
				_matchingHiddenFieldName = string.Empty;
				_proposedHiddenFieldValue = new StringBuilder();
				_parserState = ParserState.Ready;
				return;
			}
			if (!_secondTry)
			{
				_secondTry = true;
				goto case ParserState.ReadHiddenFieldIdValue;
			}
			_parserState = ParserState.Ready;
			break;
		case ParserState.ReadHiddenFieldValueValue:
			if (s != "\" />")
			{
				_proposedHiddenFieldValue.Append(s);
				return;
			}
			_pendingWrites.Clear();
			if (!_hiddenFields.ContainsKey(_proposedHiddenFieldName))
			{
				string value = SPEncode.HtmlDecode(_proposedHiddenFieldValue.ToString());
				_hiddenFields.Add(_proposedHiddenFieldName, value);
			}
			_proposedHiddenFieldName = string.Empty;
			_matchingHiddenFieldName = string.Empty;
			_proposedHiddenFieldValue = new StringBuilder();
			_parserState = ParserState.Ready;
			return;
		}
		_secondTry = false;
		FlushPendingWrites();
		base.Write(s);
	}

	public override void Write(string s)
	{
		if (!ParseWrites)
		{
			base.Write(s);
		}
		else
		{
			ParseString(s);
		}
	}

	public override void Write(char c)
	{
		if (!ParseWrites)
		{
			base.Write(c);
		}
		else
		{
			ParseString(c.ToString());
		}
	}

	public override void WriteLine(string value)
	{
		if (!ParseWrites)
		{
			base.WriteLine(value);
			return;
		}
		ParseString(value);
		ParseString(NewLine);
	}
}
