using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

public class TimeIntelligenceParser
{
	private TimeIntelligenceTokenizer _tokenizer;

	private TimeIntelligenceTokenCollection _tokens;

	public string Formula
	{
		get
		{
			return _tokenizer.Formula;
		}
		set
		{
			_tokenizer.Formula = value;
		}
	}

	public TimeIntelligenceTokenizer Tokenizer
	{
		get
		{
			return _tokenizer;
		}
		set
		{
			_tokenizer = value;
		}
	}

	public TimeIntelligenceTokenCollection Tokens => _tokens;

	public TimeIntelligenceParser()
		: this(new TimeIntelligenceTokenizer())
	{
	}

	public TimeIntelligenceParser(string formula)
		: this(new TimeIntelligenceTokenizer(formula))
	{
	}

	public TimeIntelligenceParser(TimeIntelligenceTokenizer tokenizer)
	{
		_tokenizer = tokenizer;
	}

	public virtual void Parse()
	{
		try
		{
			_tokens = new TimeIntelligenceTokenCollection();
			_tokenizer.MoveNext();
			if (!(_tokenizer.Current is TimeIntelligenceEofToken))
			{
				ParseFormula();
			}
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

	protected virtual void ParseFormula()
	{
		TimeIntelligenceStack<TimeIntelligenceToken> timeIntelligenceStack = new TimeIntelligenceStack<TimeIntelligenceToken>();
		while (!(_tokenizer.Current is TimeIntelligenceEofToken))
		{
			if (_tokenizer.Current is TimeIntelligenceOperandToken)
			{
				_tokens.Add(_tokenizer.Current);
			}
			else if (_tokenizer.Current is TimeIntelligenceOperatorToken)
			{
				while (timeIntelligenceStack.Count > 0 && timeIntelligenceStack.Peek() is TimeIntelligenceOperatorToken && TimeIntelligenceOperatorToken.Compare((TimeIntelligenceOperatorToken)timeIntelligenceStack.Peek(), (TimeIntelligenceOperatorToken)_tokenizer.Current) == 1)
				{
					_tokens.Add(timeIntelligenceStack.Pop());
				}
				timeIntelligenceStack.Push(_tokenizer.Current);
			}
			else if (_tokenizer.Current is TimeIntelligenceOpenParenthesesToken)
			{
				timeIntelligenceStack.Push(_tokenizer.Current);
			}
			else if (_tokenizer.Current is TimeIntelligenceCloseParenthesesToken)
			{
				while (timeIntelligenceStack.Count > 0 && !(timeIntelligenceStack.Peek() is TimeIntelligenceOpenParenthesesToken))
				{
					_tokens.Add(timeIntelligenceStack.Pop());
				}
				if (timeIntelligenceStack.Count <= 0 || !(timeIntelligenceStack.Peek() is TimeIntelligenceOpenParenthesesToken))
				{
					throw CreateUnexpectedException(_tokenizer.Current, null);
				}
				timeIntelligenceStack.Pop();
			}
			_tokenizer.MoveNext();
		}
		while (timeIntelligenceStack.Count > 0)
		{
			TimeIntelligenceToken timeIntelligenceToken = timeIntelligenceStack.Pop();
			if (timeIntelligenceToken is TimeIntelligenceParenthesesToken || !(timeIntelligenceToken is TimeIntelligenceOperatorToken))
			{
				throw CreateUnexpectedException(_tokenizer.Current, null);
			}
			_tokens.Add(timeIntelligenceToken);
		}
		_tokens.Add(_tokenizer.Current);
	}

	protected static BpmException CreateUnexpectedException(Exception innerException)
	{
		return new BpmException(ClientResources.GetString("TimeIntelligence_FormulaUnexpectedException"), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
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
