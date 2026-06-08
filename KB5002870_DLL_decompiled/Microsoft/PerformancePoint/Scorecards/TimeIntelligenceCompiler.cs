using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

public class TimeIntelligenceCompiler
{
	private TimeIntelligenceProductionCollection _productions;

	private TimeIntelligenceParser _parser;

	public string Formula
	{
		get
		{
			return _parser.Formula;
		}
		set
		{
			_parser.Formula = value;
		}
	}

	public TimeIntelligenceParser Parser
	{
		get
		{
			return _parser;
		}
		set
		{
			_parser = value;
		}
	}

	public TimeIntelligenceTokenizer Tokenizer
	{
		get
		{
			return _parser.Tokenizer;
		}
		set
		{
			_parser.Tokenizer = value;
		}
	}

	public TimeIntelligenceProductionCollection Productions => _productions;

	public TimeIntelligenceCompiler()
		: this(new TimeIntelligenceParser())
	{
	}

	public TimeIntelligenceCompiler(string formula)
		: this(new TimeIntelligenceParser(formula))
	{
	}

	public TimeIntelligenceCompiler(TimeIntelligenceTokenizer tokenizer)
		: this(new TimeIntelligenceParser(tokenizer))
	{
	}

	public TimeIntelligenceCompiler(TimeIntelligenceParser parser)
	{
		_parser = parser;
		_productions = new TimeIntelligenceProductionCollection();
	}

	public virtual void Compile()
	{
		try
		{
			Productions.Clear();
			Parser.Parse();
			Compile(Parser.Tokens);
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

	protected virtual void Compile(TimeIntelligenceTokenCollection tokens)
	{
		TimeIntelligenceStack<TimeIntelligenceProduction> timeIntelligenceStack = new TimeIntelligenceStack<TimeIntelligenceProduction>();
		TimeIntelligenceQueue<TimeIntelligenceToken> timeIntelligenceQueue = new TimeIntelligenceQueue<TimeIntelligenceToken>();
		for (int i = 0; i < tokens.Count; i++)
		{
			TimeIntelligenceToken timeIntelligenceToken = tokens[i];
			try
			{
				if (timeIntelligenceToken is TimeIntelligenceEofToken && timeIntelligenceStack.Count > 0)
				{
					Productions.Insert(0, timeIntelligenceStack.Pop());
					continue;
				}
				if (timeIntelligenceToken is TimeIntelligenceCommaOperatorToken && timeIntelligenceStack.Count > 0)
				{
					Productions.Insert(0, timeIntelligenceStack.Pop());
					continue;
				}
				if (timeIntelligenceToken is TimeIntelligenceIntegerToken)
				{
					timeIntelligenceQueue.Enqueue(timeIntelligenceToken);
					continue;
				}
				if (timeIntelligenceToken is TimeIntelligenceFunctionToken)
				{
					if (((TimeIntelligenceFunctionToken)timeIntelligenceToken).IsOffsetable)
					{
						TimeIntelligenceFunctionToken timeIntelligenceFunctionToken = (TimeIntelligenceFunctionToken)timeIntelligenceToken;
						TimeIntelligenceMemberProduction timeIntelligenceMemberProduction = CreateOffsetableFunctionProduction(timeIntelligenceFunctionToken);
						timeIntelligenceMemberProduction.DisplayExpression = timeIntelligenceFunctionToken.TextValue;
						timeIntelligenceStack.Push(timeIntelligenceMemberProduction);
					}
					else
					{
						timeIntelligenceQueue.Enqueue(timeIntelligenceToken);
					}
					continue;
				}
				if (timeIntelligenceToken is TimeIntelligenceMemberToken)
				{
					TimeIntelligenceMemberToken timeIntelligenceMemberToken = (TimeIntelligenceMemberToken)timeIntelligenceToken;
					TimeIntelligenceMemberProduction timeIntelligenceMemberProduction2 = CreateMemberProduction(timeIntelligenceMemberToken);
					timeIntelligenceMemberProduction2.DisplayExpression = timeIntelligenceMemberToken.TextValue;
					timeIntelligenceStack.Push(timeIntelligenceMemberProduction2);
					continue;
				}
				if (timeIntelligenceToken is TimeIntelligenceLagOperatorToken && timeIntelligenceStack.Count > 0 && timeIntelligenceStack.Peek() is TimeIntelligenceMemberProduction && timeIntelligenceQueue.Count > 0 && timeIntelligenceQueue.Peek() is TimeIntelligenceIntegerToken)
				{
					TimeIntelligenceLagOperatorToken timeIntelligenceLagOperatorToken = (TimeIntelligenceLagOperatorToken)timeIntelligenceToken;
					TimeIntelligenceIntegerToken timeIntelligenceIntegerToken = (TimeIntelligenceIntegerToken)timeIntelligenceQueue.Dequeue();
					TimeIntelligenceMemberProduction timeIntelligenceMemberProduction3 = (TimeIntelligenceMemberProduction)timeIntelligenceStack.Pop();
					if (timeIntelligenceMemberProduction3.ProduceCalculatedMember && (TimeIntelligenceCalculatedMemberConstructType.Full == (timeIntelligenceMemberProduction3.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Full) || TimeIntelligenceCalculatedMemberConstructType.Parallel == (timeIntelligenceMemberProduction3.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Parallel)))
					{
						throw CreateUnexpectedException(timeIntelligenceToken, null);
					}
					TimeIntelligenceMemberProduction timeIntelligenceMemberProduction4 = CreateLagProduction(timeIntelligenceLagOperatorToken, timeIntelligenceMemberProduction3, timeIntelligenceIntegerToken);
					timeIntelligenceMemberProduction4.DisplayExpression = timeIntelligenceMemberProduction3.DisplayExpression + timeIntelligenceLagOperatorToken.TextValue + timeIntelligenceIntegerToken.TextValue;
					timeIntelligenceMemberProduction4.CalculatedMemberConstructType = timeIntelligenceMemberProduction3.CalculatedMemberConstructType;
					timeIntelligenceStack.Push(timeIntelligenceMemberProduction4);
					continue;
				}
				if (timeIntelligenceToken is TimeIntelligenceLeadOperatorToken && timeIntelligenceStack.Count > 0 && timeIntelligenceStack.Peek() is TimeIntelligenceMemberProduction && timeIntelligenceQueue.Count > 0 && timeIntelligenceQueue.Peek() is TimeIntelligenceIntegerToken)
				{
					TimeIntelligenceLeadOperatorToken timeIntelligenceLeadOperatorToken = (TimeIntelligenceLeadOperatorToken)timeIntelligenceToken;
					TimeIntelligenceIntegerToken timeIntelligenceIntegerToken2 = (TimeIntelligenceIntegerToken)timeIntelligenceQueue.Dequeue();
					TimeIntelligenceMemberProduction timeIntelligenceMemberProduction5 = (TimeIntelligenceMemberProduction)timeIntelligenceStack.Pop();
					if (timeIntelligenceMemberProduction5.ProduceCalculatedMember && (TimeIntelligenceCalculatedMemberConstructType.Full == (timeIntelligenceMemberProduction5.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Full) || TimeIntelligenceCalculatedMemberConstructType.Parallel == (timeIntelligenceMemberProduction5.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Parallel)))
					{
						throw CreateUnexpectedException(timeIntelligenceToken, null);
					}
					TimeIntelligenceProduction timeIntelligenceProduction = CreateLeadProduction(timeIntelligenceLeadOperatorToken, timeIntelligenceMemberProduction5, timeIntelligenceIntegerToken2);
					timeIntelligenceProduction.DisplayExpression = timeIntelligenceMemberProduction5.DisplayExpression + timeIntelligenceLeadOperatorToken.TextValue + timeIntelligenceIntegerToken2.TextValue;
					((TimeIntelligenceMemberProduction)timeIntelligenceProduction).CalculatedMemberConstructType = timeIntelligenceMemberProduction5.CalculatedMemberConstructType;
					timeIntelligenceStack.Push(timeIntelligenceProduction);
					continue;
				}
				if (timeIntelligenceToken is TimeIntelligenceRangeOperatorToken && timeIntelligenceStack.Count > 1)
				{
					TimeIntelligenceRangeOperatorToken timeIntelligenceRangeOperatorToken = (TimeIntelligenceRangeOperatorToken)timeIntelligenceToken;
					if (!(timeIntelligenceStack.Pop() is TimeIntelligenceMemberProduction { Level: not DateAggregationTypes.None } timeIntelligenceMemberProduction6))
					{
						throw CreateUnexpectedException(timeIntelligenceToken, null);
					}
					if (!(timeIntelligenceStack.Pop() is TimeIntelligenceMemberProduction { Level: not DateAggregationTypes.None } timeIntelligenceMemberProduction7))
					{
						throw CreateUnexpectedException(timeIntelligenceToken, null);
					}
					if (timeIntelligenceMemberProduction7.Level != timeIntelligenceMemberProduction6.Level)
					{
						throw CreateInconsistentLevelsException(timeIntelligenceToken, timeIntelligenceMemberProduction7, timeIntelligenceMemberProduction6, null);
					}
					if (timeIntelligenceMemberProduction6.ProduceCalculatedMember || timeIntelligenceMemberProduction6.ProduceCalculatedMember)
					{
						throw CreateUnexpectedException(timeIntelligenceToken, null);
					}
					TimeIntelligenceSetProduction timeIntelligenceSetProduction = CreateRangeProduction(timeIntelligenceRangeOperatorToken, timeIntelligenceMemberProduction7, timeIntelligenceMemberProduction6);
					timeIntelligenceSetProduction.DisplayExpression = timeIntelligenceMemberProduction7.DisplayExpression + timeIntelligenceRangeOperatorToken.TextValue + timeIntelligenceMemberProduction6.DisplayExpression;
					timeIntelligenceStack.Push(timeIntelligenceSetProduction);
					continue;
				}
				if (timeIntelligenceToken is TimeIntelligenceFunctionOperatorToken && timeIntelligenceStack.Count > 0 && timeIntelligenceStack.Peek() is TimeIntelligenceMemberProduction && timeIntelligenceQueue.Count > 0 && timeIntelligenceQueue.Peek() is TimeIntelligenceFunctionToken)
				{
					TimeIntelligenceFunctionOperatorToken timeIntelligenceFunctionOperatorToken = (TimeIntelligenceFunctionOperatorToken)timeIntelligenceToken;
					if (((TimeIntelligenceFunctionToken)timeIntelligenceQueue.Peek()).IsOffsetable || ((TimeIntelligenceMemberProduction)timeIntelligenceStack.Peek()).ProduceCalculatedMember)
					{
						throw CreateUnexpectedException(timeIntelligenceToken, null);
					}
					TimeIntelligenceFunctionToken timeIntelligenceFunctionToken2 = (TimeIntelligenceFunctionToken)timeIntelligenceQueue.Dequeue();
					TimeIntelligenceMemberProduction timeIntelligenceMemberProduction8 = (TimeIntelligenceMemberProduction)timeIntelligenceStack.Pop();
					TimeIntelligenceMemberProduction timeIntelligenceMemberProduction9 = CreateFunctionProduction(timeIntelligenceFunctionOperatorToken, timeIntelligenceMemberProduction8, timeIntelligenceFunctionToken2);
					timeIntelligenceMemberProduction9.DisplayExpression = timeIntelligenceMemberProduction8.DisplayExpression + timeIntelligenceFunctionOperatorToken.TextValue + timeIntelligenceFunctionToken2.TextValue;
					timeIntelligenceStack.Push(timeIntelligenceMemberProduction9);
					continue;
				}
				if (timeIntelligenceToken is TimeIntelligenceFunctionOperatorToken && timeIntelligenceStack.Count > 1 && timeIntelligenceStack.Peek(0) is TimeIntelligenceMemberProduction && timeIntelligenceStack.Peek(1) is TimeIntelligenceMemberProduction)
				{
					TimeIntelligenceFunctionOperatorToken timeIntelligenceFunctionOperatorToken2 = (TimeIntelligenceFunctionOperatorToken)timeIntelligenceToken;
					TimeIntelligenceMemberProduction timeIntelligenceMemberProduction10 = (TimeIntelligenceMemberProduction)timeIntelligenceStack.Pop();
					TimeIntelligenceMemberProduction timeIntelligenceMemberProduction11 = (TimeIntelligenceMemberProduction)timeIntelligenceStack.Pop();
					TimeIntelligenceMemberProduction timeIntelligenceMemberProduction12 = null;
					if (timeIntelligenceMemberProduction11.ProduceCalculatedMember)
					{
						if (TimeIntelligenceCalculatedMemberConstructType.Full != (timeIntelligenceMemberProduction10.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Full))
						{
							throw CreateUnexpectedException(timeIntelligenceToken, null);
						}
						timeIntelligenceMemberProduction12 = CreateOffsetableFunctionChainProduction(timeIntelligenceFunctionOperatorToken2, timeIntelligenceMemberProduction11, timeIntelligenceMemberProduction10);
						timeIntelligenceMemberProduction12.CalculatedMemberConstructType |= TimeIntelligenceCalculatedMemberConstructType.Full;
					}
					else
					{
						if (TimeIntelligenceCalculatedMemberConstructType.Full == (timeIntelligenceMemberProduction11.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Full) || TimeIntelligenceCalculatedMemberConstructType.Full == (timeIntelligenceMemberProduction10.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Full) || timeIntelligenceMemberProduction10.ProduceCalculatedMember)
						{
							throw CreateUnexpectedException(timeIntelligenceToken, null);
						}
						timeIntelligenceMemberProduction12 = CreateParallelProduction(timeIntelligenceFunctionOperatorToken2, timeIntelligenceMemberProduction11, timeIntelligenceMemberProduction10);
					}
					timeIntelligenceMemberProduction12.DisplayExpression = timeIntelligenceMemberProduction11.DisplayExpression + timeIntelligenceFunctionOperatorToken2.TextValue + timeIntelligenceMemberProduction10.DisplayExpression;
					timeIntelligenceStack.Push(timeIntelligenceMemberProduction12);
					continue;
				}
				throw CreateUnexpectedException(timeIntelligenceToken, null);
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
		if (timeIntelligenceQueue.Count > 0)
		{
			throw CreateUnexpectedException(timeIntelligenceQueue.Dequeue(), null);
		}
		if (timeIntelligenceStack.Count > 0)
		{
			throw CreateUnexpectedException(null);
		}
	}

	protected virtual TimeIntelligenceMemberProduction CreateMemberProduction(TimeIntelligenceMemberToken token)
	{
		TimeIntelligenceMemberProduction timeIntelligenceMemberProduction = new TimeIntelligenceMemberProduction();
		timeIntelligenceMemberProduction.Level = token.AggregationLevel;
		return timeIntelligenceMemberProduction;
	}

	protected virtual TimeIntelligenceMemberProduction CreateOffsetableFunctionProduction(TimeIntelligenceFunctionToken token)
	{
		TimeIntelligenceMemberProduction timeIntelligenceMemberProduction = new TimeIntelligenceMemberProduction();
		timeIntelligenceMemberProduction.Level = token.Level;
		return timeIntelligenceMemberProduction;
	}

	protected virtual TimeIntelligenceMemberProduction CreateLagProduction(TimeIntelligenceLagOperatorToken op, TimeIntelligenceMemberProduction lhs, TimeIntelligenceIntegerToken rhs)
	{
		TimeIntelligenceMemberProduction timeIntelligenceMemberProduction = new TimeIntelligenceMemberProduction();
		timeIntelligenceMemberProduction.Level = lhs.Level;
		return timeIntelligenceMemberProduction;
	}

	protected virtual TimeIntelligenceMemberProduction CreateLeadProduction(TimeIntelligenceLeadOperatorToken op, TimeIntelligenceMemberProduction lhs, TimeIntelligenceIntegerToken rhs)
	{
		TimeIntelligenceMemberProduction timeIntelligenceMemberProduction = new TimeIntelligenceMemberProduction();
		timeIntelligenceMemberProduction.Level = lhs.Level;
		return timeIntelligenceMemberProduction;
	}

	protected virtual TimeIntelligenceSetProduction CreateRangeProduction(TimeIntelligenceRangeOperatorToken op, TimeIntelligenceMemberProduction lhs, TimeIntelligenceMemberProduction rhs)
	{
		TimeIntelligenceSetProduction timeIntelligenceSetProduction = new TimeIntelligenceSetProduction();
		timeIntelligenceSetProduction.Level = lhs.Level;
		return timeIntelligenceSetProduction;
	}

	protected virtual TimeIntelligenceMemberProduction CreateFunctionProduction(TimeIntelligenceFunctionOperatorToken op, TimeIntelligenceMemberProduction lhs, TimeIntelligenceFunctionToken rhs)
	{
		DateAggregationTypes dateAggregationTypes = DateAggregationTypes.None;
		switch (rhs.Function)
		{
		case TimeIntelligenceFunction.Parent:
			dateAggregationTypes = DateAggregationUtil.GetAncestor(lhs.Level, 1);
			break;
		case TimeIntelligenceFunction.FirstChild:
			dateAggregationTypes = DateAggregationUtil.GetDescendant(lhs.Level, 1);
			break;
		case TimeIntelligenceFunction.LastChild:
			dateAggregationTypes = DateAggregationUtil.GetDescendant(lhs.Level, 1);
			break;
		case TimeIntelligenceFunction.FirstSemester:
		case TimeIntelligenceFunction.LastSemester:
		case TimeIntelligenceFunction.FirstQuarter:
		case TimeIntelligenceFunction.LastQuarter:
		case TimeIntelligenceFunction.FirstMonth:
		case TimeIntelligenceFunction.LastMonth:
		case TimeIntelligenceFunction.FirstWeek:
		case TimeIntelligenceFunction.LastWeek:
		case TimeIntelligenceFunction.FirstDay:
		case TimeIntelligenceFunction.LastDay:
		case TimeIntelligenceFunction.FirstHour:
		case TimeIntelligenceFunction.LastHour:
		case TimeIntelligenceFunction.FirstMinute:
		case TimeIntelligenceFunction.LastMinute:
		case TimeIntelligenceFunction.FirstSecond:
		case TimeIntelligenceFunction.LastSecond:
		case TimeIntelligenceFunction.YearToDate:
		case TimeIntelligenceFunction.SemesterToDate:
		case TimeIntelligenceFunction.QuarterToDate:
		case TimeIntelligenceFunction.MonthToDate:
		case TimeIntelligenceFunction.DayToDate:
		case TimeIntelligenceFunction.FullYear:
		case TimeIntelligenceFunction.FullSemester:
		case TimeIntelligenceFunction.FullQuarter:
		case TimeIntelligenceFunction.FullMonth:
		case TimeIntelligenceFunction.FullWeek:
		case TimeIntelligenceFunction.FullDay:
		case TimeIntelligenceFunction.FullHour:
		case TimeIntelligenceFunction.FullMinute:
		case TimeIntelligenceFunction.FullSecond:
			dateAggregationTypes = rhs.Level;
			if (dateAggregationTypes == DateAggregationTypes.None)
			{
				throw CreateUnexpectedException(rhs, null);
			}
			if (DateAggregationUtil.Compare(dateAggregationTypes, lhs.Level) >= 0)
			{
				throw CreateNoDescendantsException(op, lhs, rhs, null);
			}
			break;
		default:
			throw CreateUnexpectedException(rhs, null);
		}
		if (dateAggregationTypes == DateAggregationTypes.None)
		{
			throw CreateUnexpectedException(rhs, null);
		}
		TimeIntelligenceMemberProduction timeIntelligenceMemberProduction = new TimeIntelligenceMemberProduction();
		timeIntelligenceMemberProduction.Level = dateAggregationTypes;
		return timeIntelligenceMemberProduction;
	}

	protected virtual TimeIntelligenceMemberProduction CreateParallelProduction(TimeIntelligenceFunctionOperatorToken op, TimeIntelligenceMemberProduction lhs, TimeIntelligenceMemberProduction rhs)
	{
		if (DateAggregationUtil.Compare(lhs.Level, rhs.Level) < 0)
		{
			throw CreateNoParallelDescendantsException(op, lhs, rhs, null);
		}
		TimeIntelligenceMemberProduction timeIntelligenceMemberProduction = new TimeIntelligenceMemberProduction();
		timeIntelligenceMemberProduction.Level = rhs.Level;
		return timeIntelligenceMemberProduction;
	}

	protected virtual TimeIntelligenceMemberProduction CreateOffsetableFunctionChainProduction(TimeIntelligenceFunctionOperatorToken op, TimeIntelligenceMemberProduction lhs, TimeIntelligenceMemberProduction rhs)
	{
		TimeIntelligenceMemberProduction timeIntelligenceMemberProduction = new TimeIntelligenceMemberProduction();
		timeIntelligenceMemberProduction.Level = rhs.Level;
		return timeIntelligenceMemberProduction;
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

	protected static BpmException CreateUnexpectedException(TimeIntelligenceToken token, TimeIntelligenceMemberProduction lhs, TimeIntelligenceMemberProduction rhs, Exception innerException)
	{
		if (token == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("TimeIntelligence_Token"));
		}
		if (lhs == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("LHS"));
		}
		if (rhs == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("RHS"));
		}
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_ProductionFormulaInvalidToken"), new object[3] { lhs.DisplayExpression, token.TextValue, rhs.DisplayExpression }), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected virtual BpmException CreateInconsistentLevelsException(TimeIntelligenceToken op, TimeIntelligenceProduction lhs, TimeIntelligenceProduction rhs, Exception innerException)
	{
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_FormulaInconsistentLevels"), lhs.DisplayExpression, rhs.DisplayExpression, op.DisplayName, op.TextValue, op.FirstPosition, op.LastPosition), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected virtual BpmException CreateNoAncestorsException(TimeIntelligenceToken op, TimeIntelligenceProduction lhs, TimeIntelligenceFunctionToken rhs, Exception innerException)
	{
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_FormulaNoAncestors"), lhs.DisplayExpression, rhs.DisplayName, rhs.TextValue, rhs.FirstPosition, rhs.LastPosition), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected virtual BpmException CreateNoDescendantsException(TimeIntelligenceToken op, TimeIntelligenceMemberProduction lhs, TimeIntelligenceFunctionToken rhs, Exception innerException)
	{
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_FormulaNoDescendants"), lhs.DisplayExpression, rhs.DisplayName, rhs.TextValue, rhs.FirstPosition, rhs.LastPosition), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected virtual BpmException CreateNoDescendantsException(TimeIntelligenceToken op, TimeIntelligenceFunctionToken lhs, TimeIntelligenceFunctionToken rhs, Exception innerException)
	{
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_FormulaNoDescendants"), lhs.DisplayName, rhs.DisplayName, rhs.TextValue, rhs.FirstPosition, rhs.LastPosition), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected virtual BpmException CreateNoParallelDescendantsException(TimeIntelligenceToken op, TimeIntelligenceMemberProduction lhs, TimeIntelligenceMemberProduction rhs, Exception innerException)
	{
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_FormulaNoParallelDescendants"), lhs.DisplayExpression, rhs.DisplayExpression, op.FirstPosition, op.LastPosition), innerException, ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected static BpmException CreateNotConfiguredException(TimeIntelligenceToken token)
	{
		if (token == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("TimeIntelligence_Token"));
		}
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_FormulaNotConfigured"), token.DisplayName, token.TextValue, token.FirstPosition, token.LastPosition), ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected static BpmException CreateProductionNotConfiguredException(TimeIntelligenceMemberProduction production)
	{
		if (production == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Production"));
		}
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_ProductionFormulaNotConfigured"), new object[1] { production.DisplayExpression }), ErrorCode.InvalidTimeIntelligenceFormula);
	}

	protected static BpmException CreateMaximumNumberOfGeneratedMembersException(int maxNumMembers)
	{
		return new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_ExceededMaxNumGeneratedMembers"), new object[1] { maxNumMembers.ToString(CultureInfo.CurrentCulture) }), ErrorCode.InvalidTimeIntelligenceFormula);
	}

	public string BuildCalculatedMemberCaption(TimeIntelligenceMemberProduction production, string displayName, bool forDisplayFlag)
	{
		if (production == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Production"));
		}
		string text = string.Empty;
		if (forDisplayFlag)
		{
			if ((production.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Simple) != TimeIntelligenceCalculatedMemberConstructType.None)
			{
				text = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_CalculatedMemberCaptionSimpleConstruct_ForDisplay"), new object[1] { displayName });
			}
			if ((production.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Parallel) != TimeIntelligenceCalculatedMemberConstructType.None)
			{
				text = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_CalculatedMemberCaptionParallelConstruct_ForDisplay"), new object[1] { displayName });
			}
			if ((production.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Chain) != TimeIntelligenceCalculatedMemberConstructType.None)
			{
				text = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TimeIntelligence_CalculatedMemberCaptionParallelChain_ForDisplay"), new object[2] { text, production.CaptionLevel });
			}
		}
		else
		{
			if ((production.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Simple) != TimeIntelligenceCalculatedMemberConstructType.None)
			{
				text = string.Format(CultureInfo.InvariantCulture, Helper.GetString("TimeIntelligence_CalculatedMemberCaptionSimpleConstruct", CultureInfo.InvariantCulture), new object[1] { displayName });
			}
			if ((production.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Parallel) != TimeIntelligenceCalculatedMemberConstructType.None)
			{
				text = string.Format(CultureInfo.InvariantCulture, Helper.GetString("TimeIntelligence_CalculatedMemberCaptionParallelConstruct", CultureInfo.InvariantCulture), new object[1] { displayName });
			}
			if ((production.CalculatedMemberConstructType & TimeIntelligenceCalculatedMemberConstructType.Chain) != TimeIntelligenceCalculatedMemberConstructType.None)
			{
				text = string.Format(CultureInfo.InvariantCulture, Helper.GetString("TimeIntelligence_CalculatedMemberCaptionParallelChain", CultureInfo.InvariantCulture), new object[2] { text, production.CaptionLevel });
			}
		}
		return text;
	}

	protected static DateTime NormalizeDateTime(DateAggregationTypes normalizationLevel, DateTime dateTime)
	{
		int month = dateTime.Month;
		int day = dateTime.Day;
		int hour = dateTime.Hour;
		int minute = dateTime.Minute;
		int second = dateTime.Second;
		int millisecond = dateTime.Millisecond;
		if (normalizationLevel == DateAggregationTypes.Year)
		{
			month = default(DateTime).Month;
		}
		if (normalizationLevel >= DateAggregationTypes.Month)
		{
			day = default(DateTime).Day;
		}
		if (normalizationLevel >= DateAggregationTypes.Day)
		{
			hour = default(DateTime).Hour;
		}
		if (normalizationLevel >= DateAggregationTypes.Hour)
		{
			minute = default(DateTime).Minute;
		}
		if (normalizationLevel >= DateAggregationTypes.Minute)
		{
			second = default(DateTime).Second;
		}
		if (normalizationLevel >= DateAggregationTypes.Second)
		{
			millisecond = default(DateTime).Millisecond;
		}
		return new DateTime(dateTime.Year, month, day, hour, minute, second, millisecond, dateTime.Kind);
	}
}
