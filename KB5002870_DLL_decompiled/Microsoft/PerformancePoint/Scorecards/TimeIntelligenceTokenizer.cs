using System;
using System.Globalization;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards;

public class TimeIntelligenceTokenizer
{
	private string _formula;

	private char[] _characters;

	private int _nextCharacter;

	private TimeIntelligenceToken _currentToken;

	private TimeIntelligenceToken _previousToken;

	public string Formula
	{
		get
		{
			return _formula;
		}
		set
		{
			_formula = string.Empty;
			_nextCharacter = 0;
			_characters = new char[0];
			_previousToken = null;
			_currentToken = null;
			if (string.IsNullOrEmpty(value))
			{
				throw CreateFormulaEmptyException();
			}
			if (value.Length > Constants.MaxTimeIntelligenceFormula)
			{
				throw CreateFormulaTooLongException();
			}
			_formula = value;
			_characters = _formula.ToCharArray();
		}
	}

	public TimeIntelligenceToken Current => _currentToken;

	public TimeIntelligenceToken Previous => _previousToken;

	public TimeIntelligenceTokenizer()
	{
	}

	public TimeIntelligenceTokenizer(string formula)
	{
		Formula = formula;
	}

	public virtual void MoveFirst()
	{
		_nextCharacter = 0;
		MoveNext();
	}

	public virtual void MoveNext()
	{
		try
		{
			_previousToken = _currentToken;
			do
			{
				_currentToken = GetNext();
				if (_currentToken != null && !(_currentToken is TimeIntelligenceEofToken))
				{
					_nextCharacter = _currentToken.LastPosition + 1;
				}
			}
			while (_currentToken != null && _currentToken is TimeIntelligenceWhiteSpaceToken);
		}
		catch (Exception ex)
		{
			if (ex is BpmException)
			{
				throw;
			}
			throw CreateUnexpectedException(ex);
		}
	}

	private TimeIntelligenceToken GetNext()
	{
		if (_nextCharacter >= 0 && _nextCharacter < _characters.Length)
		{
			char c = _characters[_nextCharacter];
			if (IsWhiteSpaceCharacter(c))
			{
				return new TimeIntelligenceWhiteSpaceToken(_nextCharacter, c);
			}
			if (IsCommaCharacter(c))
			{
				return new TimeIntelligenceCommaOperatorToken(_nextCharacter, c);
			}
			if (IsLeadOperatorCharacter(c))
			{
				return new TimeIntelligenceLeadOperatorToken(_nextCharacter, c);
			}
			if (IsLagOperatorCharacter(c))
			{
				return new TimeIntelligenceLagOperatorToken(_nextCharacter, c);
			}
			if (IsFunctionOperatorCharacter(c))
			{
				return new TimeIntelligenceFunctionOperatorToken(_nextCharacter, c);
			}
			if (IsRangeOperatorCharacter(c))
			{
				return new TimeIntelligenceRangeOperatorToken(_nextCharacter, c);
			}
			if (IsOpenParenthesesCharacter(c))
			{
				return new TimeIntelligenceOpenParenthesesToken(_nextCharacter, c);
			}
			if (IsCloseParenthesesCharacter(c))
			{
				return new TimeIntelligenceCloseParenthesesToken(_nextCharacter, c);
			}
			if (IsIntegerFirstCharacter(c))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(c);
				int i;
				for (i = _nextCharacter + 1; i < _characters.Length && IsIntegerOperandCharacter(_characters[i]); i++)
				{
					stringBuilder.Append(_characters[i]);
				}
				i--;
				if (i >= _nextCharacter)
				{
					string textValue = stringBuilder.ToString();
					TimeIntelligenceIntegerToken timeIntelligenceIntegerToken = new TimeIntelligenceIntegerToken(_nextCharacter, i, textValue);
					if (timeIntelligenceIntegerToken.IsValid)
					{
						return timeIntelligenceIntegerToken;
					}
				}
			}
			if (IsIdentifierFirstCharacter(c))
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(c);
				int j;
				for (j = _nextCharacter + 1; j < _characters.Length && IsIdentifierOperandCharacter(_characters[j]); j++)
				{
					stringBuilder2.Append(_characters[j]);
				}
				j--;
				if (j >= _nextCharacter)
				{
					string text = stringBuilder2.ToString();
					bool flag = false;
					string[] names = Enum.GetNames(typeof(TimeIntelligenceFunction));
					foreach (string text2 in names)
					{
						if (string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
						{
							TimeIntelligenceFunction function = (TimeIntelligenceFunction)Enum.Parse(typeof(TimeIntelligenceFunction), text2);
							flag = TimeIntelligenceFunctionToken.IsOffsetableFunction(function);
							break;
						}
					}
					if (_previousToken is TimeIntelligenceFunctionOperatorToken || flag)
					{
						TimeIntelligenceFunctionToken timeIntelligenceFunctionToken = new TimeIntelligenceFunctionToken(_nextCharacter, j, text);
						if (timeIntelligenceFunctionToken.IsValid)
						{
							return timeIntelligenceFunctionToken;
						}
					}
					TimeIntelligenceMemberToken timeIntelligenceMemberToken = new TimeIntelligenceMemberToken(_nextCharacter, j, text);
					if (timeIntelligenceMemberToken.IsValid)
					{
						return timeIntelligenceMemberToken;
					}
					TimeIntelligenceIdentifierToken token = new TimeIntelligenceIdentifierToken(_nextCharacter, j, stringBuilder2.ToString());
					throw CreateUnexpectedException(token, null);
				}
			}
			throw CreateUnexpectedException(c, _nextCharacter, null);
		}
		return new TimeIntelligenceEofToken(_nextCharacter);
	}

	protected virtual bool IsWhiteSpaceCharacter(char ch)
	{
		return char.IsWhiteSpace(ch);
	}

	protected virtual bool IsLeadOperatorCharacter(char ch)
	{
		return ch == '+';
	}

	protected virtual bool IsLagOperatorCharacter(char ch)
	{
		return ch == '-';
	}

	protected virtual bool IsFunctionOperatorCharacter(char ch)
	{
		return ch == '.';
	}

	protected virtual bool IsRangeOperatorCharacter(char ch)
	{
		return ch == ':';
	}

	protected virtual bool IsCommaCharacter(char ch)
	{
		return ch == ',';
	}

	protected virtual bool IsIntegerOperandCharacter(char ch)
	{
		return char.IsDigit(ch);
	}

	protected virtual bool IsIntegerFirstCharacter(char ch)
	{
		return char.IsDigit(ch);
	}

	protected virtual bool IsIdentifierFirstCharacter(char ch)
	{
		if (ch != '_')
		{
			return char.IsLetter(ch);
		}
		return true;
	}

	protected virtual bool IsIdentifierOperandCharacter(char ch)
	{
		if (ch != '_')
		{
			return char.IsLetterOrDigit(ch);
		}
		return true;
	}

	protected virtual bool IsOpenParenthesesCharacter(char ch)
	{
		return ch == '(';
	}

	protected virtual bool IsCloseParenthesesCharacter(char ch)
	{
		return ch == ')';
	}

	protected static BpmException CreateFormulaEmptyException()
	{
		return new BpmException(ClientResources.GetString("TimeIntelligence_FormulaEmpty"), ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected static BpmException CreateFormulaTooLongException()
	{
		return new BpmException(ClientResources.GetString("TimeIntelligence_FormulaTooLong"), ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected static BpmException CreateUnexpectedException(Exception innerException)
	{
		return new BpmException(ClientResources.GetString("TimeIntelligence_FormulaUnexpectedException"), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected static BpmException CreateUnexpectedException(char character, int position, Exception innerException)
	{
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_FormulaInvalidCharacter"), new object[2] { character, position }), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected static BpmException CreateUnexpectedException(TimeIntelligenceToken token, Exception innerException)
	{
		if (token == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("TimeIntelligence_Token"));
		}
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_FormulaInvalidToken"), token.DisplayName, token.TextValue, token.FirstPosition, token.LastPosition), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
	}
}
