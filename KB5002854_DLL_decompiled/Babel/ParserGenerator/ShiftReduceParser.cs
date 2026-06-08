using System;
using System.Text;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

namespace Babel.ParserGenerator;

public abstract class ShiftReduceParser<YYSTYPE, YYLTYPE> where YYSTYPE : struct where YYLTYPE : IMerge<YYLTYPE>
{
	public bool Trace;

	public AScanner<YYSTYPE, YYLTYPE> scanner;

	protected YYSTYPE yyval;

	protected YYLTYPE yyloc;

	protected YYLTYPE lastL;

	private int next;

	private State current_state;

	private bool recovering;

	private int tokensSinceLastError;

	private ParserStack<State> state_stack = new ParserStack<State>();

	protected ParserStack<YYSTYPE> value_stack = new ParserStack<YYSTYPE>();

	protected ParserStack<YYLTYPE> location_stack = new ParserStack<YYLTYPE>();

	protected string[] nonTerminals;

	protected State[] states;

	protected Rule[] rules;

	protected int errToken;

	protected int eofToken;

	protected abstract void Initialize();

	public bool Parse()
	{
		Initialize();
		next = 0;
		current_state = states[0];
		state_stack.Push(current_state);
		value_stack.Push(yyval);
		location_stack.Push(yyloc);
		while (true)
		{
			if (Trace)
			{
				Console.Error.WriteLine("Entering state {0} ", current_state.num);
			}
			int num = current_state.defaultAction;
			if (current_state.parser_table != null)
			{
				if (next == 0)
				{
					if (Trace)
					{
						Console.Error.Write("Reading a token: ");
					}
					lastL = scanner.yylloc;
					next = scanner.yylex();
				}
				if (Trace)
				{
					Console.Error.WriteLine("Next token is {0}", TerminalToString(next));
				}
				if (current_state.parser_table.ContainsKey(next))
				{
					num = current_state.parser_table[next];
				}
			}
			if (num > 0)
			{
				Shift(num);
			}
			else if (num < 0)
			{
				Reduce(-num);
				if (num == -1)
				{
					return true;
				}
			}
			else if (num == 0 && !ErrorRecovery())
			{
				break;
			}
		}
		return false;
	}

	protected void Shift(int state_nr)
	{
		if (Trace)
		{
			Console.Error.Write("Shifting token {0}, ", TerminalToString(next));
		}
		current_state = states[state_nr];
		value_stack.Push(scanner.yylval);
		state_stack.Push(current_state);
		location_stack.Push(scanner.yylloc);
		if (recovering)
		{
			if (next != errToken)
			{
				tokensSinceLastError++;
			}
			if (tokensSinceLastError > 5)
			{
				recovering = false;
			}
		}
		if (next != eofToken)
		{
			next = 0;
		}
	}

	protected void Reduce(int rule_nr)
	{
		if (Trace)
		{
			DisplayRule(rule_nr);
		}
		Rule rule = rules[rule_nr];
		if (rule.rhs.Length == 1)
		{
			yyval = value_stack.Top();
		}
		else
		{
			yyval = default(YYSTYPE);
		}
		if (rule.rhs.Length == 1)
		{
			yyloc = location_stack.Top();
		}
		else if (rule.rhs.Length == 0)
		{
			object obj;
			if (scanner.yylloc == null)
			{
				obj = default(YYLTYPE);
			}
			else
			{
				ref YYLTYPE yylloc = ref scanner.yylloc;
				YYLTYPE last = lastL;
				obj = yylloc.Merge(last);
			}
			yyloc = (YYLTYPE)obj;
		}
		else
		{
			YYLTYPE val = location_stack.array[location_stack.top - rule.rhs.Length];
			YYLTYPE val2 = location_stack.Top();
			if (val != null && val2 != null)
			{
				yyloc = val.Merge(val2);
			}
		}
		DoAction(rule_nr);
		for (int i = 0; i < rule.rhs.Length; i++)
		{
			state_stack.Pop();
			value_stack.Pop();
			location_stack.Pop();
		}
		if (Trace)
		{
			DisplayStack();
		}
		current_state = state_stack.Top();
		if (current_state.Goto.ContainsKey(rule.lhs))
		{
			current_state = states[current_state.Goto[rule.lhs]];
		}
		state_stack.Push(current_state);
		value_stack.Push(yyval);
		location_stack.Push(yyloc);
	}

	protected abstract void DoAction(int action_nr);

	public bool ErrorRecovery()
	{
		if (!recovering)
		{
			ReportError();
		}
		if (!FindErrorRecoveryState())
		{
			return false;
		}
		ShiftErrorToken();
		bool result = DiscardInvalidTokens();
		recovering = true;
		tokensSinceLastError = 0;
		return result;
	}

	public int TokenPosition()
	{
		if (!(lastL is LexLocation lexLocation))
		{
			return 0;
		}
		return lexLocation.eCol;
	}

	public void ReportError()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int pos = TokenPosition();
		stringBuilder.AppendFormat("unexpected {0}", TerminalToString(next));
		if (current_state.parser_table.Count < 7)
		{
			bool flag = true;
			foreach (int key in current_state.parser_table.Keys)
			{
				if (flag)
				{
					stringBuilder.Append(", expecting ");
				}
				else
				{
					stringBuilder.Append(", or ");
				}
				stringBuilder.Append(TerminalToString(key));
				flag = false;
			}
		}
		throw new ParseException(pos, stringBuilder.ToString());
	}

	public void ShiftErrorToken()
	{
		int num = next;
		next = errToken;
		Shift(current_state.parser_table[next]);
		if (Trace)
		{
			Console.Error.WriteLine("Entering state {0} ", current_state.num);
		}
		next = num;
	}

	public bool FindErrorRecoveryState()
	{
		while (true)
		{
			if (current_state.parser_table != null && current_state.parser_table.ContainsKey(errToken) && current_state.parser_table[errToken] > 0)
			{
				return true;
			}
			if (Trace)
			{
				Console.Error.WriteLine("Error: popping state {0}", state_stack.Top().num);
			}
			state_stack.Pop();
			value_stack.Pop();
			location_stack.Pop();
			if (Trace)
			{
				DisplayStack();
			}
			if (state_stack.IsEmpty())
			{
				break;
			}
			current_state = state_stack.Top();
		}
		if (Trace)
		{
			Console.Error.Write("Aborting: didn't find a state that accepts error token");
		}
		return false;
	}

	public bool DiscardInvalidTokens()
	{
		int num = current_state.defaultAction;
		if (current_state.parser_table != null)
		{
			while (true)
			{
				if (next == 0)
				{
					if (Trace)
					{
						Console.Error.Write("Reading a token: ");
					}
					next = scanner.yylex();
				}
				if (Trace)
				{
					Console.Error.WriteLine("Next token is {0}", TerminalToString(next));
				}
				if (next == eofToken)
				{
					return false;
				}
				if (current_state.parser_table.ContainsKey(next))
				{
					num = current_state.parser_table[next];
				}
				if (num != 0)
				{
					break;
				}
				if (Trace)
				{
					Console.Error.WriteLine("Error: Discarding {0}", TerminalToString(next));
				}
				next = 0;
			}
			return true;
		}
		if (recovering && tokensSinceLastError == 0)
		{
			if (Trace)
			{
				Console.Error.WriteLine("Error: panic discard of {0}", TerminalToString(next));
			}
			next = 0;
			return true;
		}
		return true;
	}

	protected void yyclearin()
	{
		next = 0;
	}

	protected void yyerrok()
	{
		recovering = false;
	}

	protected void AddState(int statenr, State state)
	{
		states[statenr] = state;
		state.num = statenr;
	}

	protected static void AddState(State[] states, int statenr, State state)
	{
		states[statenr] = state;
		state.num = statenr;
	}

	private void DisplayStack()
	{
		Console.Error.Write("State now");
		for (int i = 0; i < state_stack.top; i++)
		{
			Console.Error.Write(" {0}", state_stack.array[i].num);
		}
		Console.Error.WriteLine();
	}

	private void DisplayRule(int rule_nr)
	{
		Console.Error.Write("Reducing stack by rule {0}, ", rule_nr);
		DisplayProduction(rules[rule_nr]);
	}

	private void DisplayProduction(Rule rule)
	{
		if (rule.rhs.Length == 0)
		{
			Console.Error.Write("/* empty */ ");
		}
		else
		{
			int[] rhs = rule.rhs;
			foreach (int symbol in rhs)
			{
				Console.Error.Write("{0} ", SymbolToString(symbol));
			}
		}
		Console.Error.WriteLine("-> {0}", SymbolToString(rule.lhs));
	}

	protected abstract string TerminalToString(int terminal);

	private string SymbolToString(int symbol)
	{
		if (symbol < 0)
		{
			return nonTerminals[-symbol];
		}
		return TerminalToString(symbol);
	}

	protected string CharToString(char ch)
	{
		return ch switch
		{
			'\a' => "'\\a'", 
			'\b' => "'\\b'", 
			'\f' => "'\\f'", 
			'\n' => "'\\n'", 
			'\r' => "'\\r'", 
			'\t' => "'\\t'", 
			'\v' => "'\\v'", 
			'\0' => "'\\0'", 
			_ => $"'{ch}'", 
		};
	}
}
