using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class CssScanner
{
	internal class CssScannerCheckpoint
	{
		private CssLineInfo _lineInfo;

		private string _fileName;

		private string _cssExpression;

		private int _cssExpressionIndex;

		private char _currentChar;

		private bool _skippedWhite;

		private LexKind _kind;

		private string _stringValue;

		private double _numberValue = double.NaN;

		private bool _canBeFunction;

		internal void Backup(CssScanner scanner)
		{
			_lineInfo = new CssLineInfo(scanner._lineInfo);
			_fileName = scanner._fileName;
			_cssExpression = scanner._cssExpression;
			_cssExpressionIndex = scanner._cssExpressionIndex;
			_currentChar = scanner._currentChar;
			_skippedWhite = scanner._skippedWhite;
			_kind = scanner._kind;
			_stringValue = scanner._stringValue;
			_numberValue = scanner._numberValue;
			_canBeFunction = scanner._canBeFunction;
		}

		internal void Restore(CssScanner scanner)
		{
			scanner._lineInfo = new CssLineInfo(_lineInfo);
			scanner._fileName = _fileName;
			scanner._cssExpression = _cssExpression;
			scanner._cssExpressionIndex = _cssExpressionIndex;
			scanner._currentChar = _currentChar;
			scanner._skippedWhite = _skippedWhite;
			scanner._kind = _kind;
			scanner._stringValue = _stringValue;
			scanner._numberValue = _numberValue;
			scanner._canBeFunction = _canBeFunction;
		}
	}

	internal enum LexKind
	{
		Colon = 58,
		SemiColon = 59,
		LCurly = 123,
		RCurly = 125,
		LParens = 40,
		RParens = 41,
		LBracket = 91,
		RBracket = 93,
		Comma = 44,
		Dot = 46,
		Slash = 47,
		Plus = 43,
		Minus = 45,
		Gt = 62,
		Percent = 37,
		Hash = 35,
		At = 64,
		Star = 42,
		MinusMinus = 95,
		Eq = 61,
		Important = 33,
		LXmlComment = 120,
		RXmlComment = 88,
		ColorNumber = 99,
		Number = 100,
		Identifier = 105,
		String = 115,
		Eof = 69,
		Invalid = 126
	}

	private ConverterLog _converterLog;

	private CssLineInfo _lineInfo;

	private string _fileName;

	private string _cssExpression;

	private int _cssExpressionIndex;

	private char _currentChar;

	private bool _skippedWhite;

	private LexKind _kind;

	private string _stringValue;

	private double _numberValue = double.NaN;

	private bool _canBeFunction;

	internal ConverterLogLocation LogLocation
	{
		get
		{
			IXmlLineInfo lineInfo = _lineInfo;
			return ConverterLogLocation.Create(null, _fileName, lineInfo.LineNumber, lineInfo.LinePosition);
		}
	}

	internal string SourceText => _cssExpression;

	private char CurrentChar => _currentChar;

	internal LexKind Kind => _kind;

	internal bool SkippedWhiteSpace => _skippedWhite;

	internal string StringValue => _stringValue;

	internal double NumberValue => _numberValue;

	internal bool CanBeFunction => _canBeFunction;

	internal ConverterLog ConverterLog => _converterLog;

	internal CssScanner(ConverterLog converterLog, ConverterLogLocation logLocation, string cssExpression)
	{
		if (converterLog == null)
		{
			throw new ArgumentNullException("converterLog");
		}
		if (logLocation == null)
		{
			throw new ArgumentNullException("lineInfo");
		}
		if (cssExpression == null)
		{
			throw new ArgumentNullException("cssExpression");
		}
		_converterLog = converterLog;
		_lineInfo = new CssLineInfo(logLocation.LineNumber, logLocation.LinePosition);
		_fileName = logLocation.FileName;
		_cssExpression = cssExpression;
		NextChar();
		NextLex();
	}

	private bool NextChar()
	{
		if (_cssExpressionIndex < _cssExpression.Length)
		{
			_currentChar = _cssExpression[_cssExpressionIndex++];
			_lineInfo.NextChar(_currentChar);
			return true;
		}
		_currentChar = '\0';
		return false;
	}

	private void SkipSpace()
	{
		_skippedWhite = false;
		while (char.IsWhiteSpace(CurrentChar))
		{
			_skippedWhite = true;
			NextChar();
		}
	}

	internal bool NextLex()
	{
		bool flag = false;
		SkipSpace();
		switch (CurrentChar)
		{
		case '\0':
			_kind = LexKind.Eof;
			return false;
		case '!':
		case '#':
		case '%':
		case '(':
		case ')':
		case '*':
		case '+':
		case ',':
		case '/':
		case ':':
		case ';':
		case '=':
		case '>':
		case '@':
		case '[':
		case ']':
		case '{':
		case '}':
			_kind = (LexKind)Convert.ToInt32(CurrentChar, CultureInfo.InvariantCulture);
			NextChar();
			break;
		case '<':
			NextChar();
			if (CurrentChar != '!')
			{
				ConverterLog.Add(ConverterLogId.ConverterCssUnexpectedCharacterNotBangOfComment, LogLocation, CurrentChar.ToString(), "!");
			}
			NextChar();
			if (CurrentChar != '-')
			{
				ConverterLog.Add(ConverterLogId.ConverterCssUnexpectedCharacterNotDashOfComment, LogLocation, CurrentChar.ToString(), "-");
			}
			NextChar();
			if (CurrentChar != '-')
			{
				ConverterLog.Add(ConverterLogId.ConverterCssUnexpectedCharacterNotSecondDashOfComment, LogLocation, CurrentChar.ToString(), "-");
			}
			_kind = LexKind.LXmlComment;
			break;
		case '-':
			_kind = LexKind.Minus;
			NextChar();
			if (CurrentChar == '-')
			{
				_kind = LexKind.MinusMinus;
				NextChar();
				if (CurrentChar == '>')
				{
					_kind = LexKind.RXmlComment;
					NextChar();
				}
				break;
			}
			if (!char.IsLetter(CurrentChar))
			{
				break;
			}
			flag = true;
			goto default;
		case '.':
			_kind = LexKind.Dot;
			NextChar();
			if (char.IsDigit(CurrentChar))
			{
				_kind = LexKind.Number;
				_numberValue = ScanFraction();
			}
			break;
		case '"':
		case '\'':
			_kind = LexKind.String;
			_stringValue = ScanString();
			break;
		default:
			if (char.IsDigit(CurrentChar))
			{
				_kind = LexKind.Number;
				_stringValue = ScanNumber();
				_numberValue = Convert.ToDouble(_stringValue, CultureInfo.InvariantCulture);
			}
			else if (char.IsLetter(CurrentChar))
			{
				_kind = LexKind.Identifier;
				_stringValue = ScanIdentifier();
				if (flag)
				{
					_stringValue = '-' + _stringValue;
				}
				_canBeFunction = CurrentChar == '(';
			}
			else
			{
				ConverterLog.Add(ConverterLogId.ConverterCssUnexpectedCharacter, LogLocation, CurrentChar.ToString());
				NextChar();
			}
			break;
		}
		return true;
	}

	private string ScanNumber()
	{
		int startIndex = _cssExpressionIndex - 1;
		int num = 0;
		while (char.IsDigit(CurrentChar))
		{
			NextChar();
			num++;
		}
		if (CurrentChar == '.')
		{
			NextChar();
			num++;
			while (char.IsDigit(CurrentChar))
			{
				NextChar();
				num++;
			}
		}
		return _cssExpression.Substring(startIndex, num);
	}

	private double ScanFraction()
	{
		int startIndex = _cssExpressionIndex - 2;
		int num = 1;
		while (char.IsDigit(CurrentChar))
		{
			NextChar();
			num++;
		}
		return Convert.ToDouble(_cssExpression.Substring(startIndex, num), CultureInfo.InvariantCulture);
	}

	private string ScanString()
	{
		char currentChar = CurrentChar;
		NextChar();
		int startIndex = _cssExpressionIndex - 1;
		int num = 0;
		while (CurrentChar != currentChar)
		{
			if (!NextChar())
			{
				ConverterLog.Add(ConverterLogId.ConverterCssUnterminatedString, LogLocation);
			}
			num++;
		}
		NextChar();
		return _cssExpression.Substring(startIndex, num);
	}

	private string ScanIdentifier()
	{
		int startIndex = _cssExpressionIndex - 1;
		int num = 0;
		while (char.IsLetterOrDigit(CurrentChar) || CurrentChar == '-' || CurrentChar == '_' || CurrentChar == '\\')
		{
			NextChar();
			num++;
		}
		string text = _cssExpression.Substring(startIndex, num);
		if (text.Contains("\\"))
		{
			ConverterLog.Add(ConverterLogId.ConverterCssUnexpectedEncodedIdentifier, LogLocation, text);
		}
		return text;
	}

	internal CssScannerCheckpoint Backup()
	{
		CssScannerCheckpoint cssScannerCheckpoint = new CssScannerCheckpoint();
		cssScannerCheckpoint.Backup(this);
		return cssScannerCheckpoint;
	}

	internal void Restore(CssScannerCheckpoint checkPoint)
	{
		checkPoint.Restore(this);
	}
}
