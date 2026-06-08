using Babel.ParserGenerator;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public class KqlToAstParser : ShiftReduceParser<ValueType, LexLocation>
{
	private static int singletonErrToken;

	private static int singletonEofToken;

	private static State[] singletonStates;

	private static Rule[] singletonRules;

	private static string[] singletonNonTerminals;

	public AstNode Result { get; private set; }

	public bool FoundOperator { get; private set; }

	public AstNode CreateAndNode(int pos, AstNode first, AstNode second)
	{
		AstAndNode astAndNode = first as AstAndNode;
		if (astAndNode != null)
		{
			astAndNode.AddOperand(second);
		}
		else
		{
			astAndNode = new AstAndNode(TokenPosition(), first, second);
		}
		return astAndNode;
	}

	public AstNode CreateImplicitNode(int pos, AstNode first, AstNode second)
	{
		AstImplicitNode astImplicitNode = first as AstImplicitNode;
		AstImplicitNode astImplicitNode2 = second as AstImplicitNode;
		if (astImplicitNode != null)
		{
			if (astImplicitNode2 != null)
			{
				astImplicitNode.AddOperands(astImplicitNode2.Operands);
			}
			else
			{
				astImplicitNode.AddOperand(second);
			}
			return astImplicitNode;
		}
		if (astImplicitNode2 != null)
		{
			astImplicitNode2.InsertOperand(0, first);
			return astImplicitNode2;
		}
		return new AstImplicitNode(TokenPosition(), first, second);
	}

	public AstNode CreateOrNode(int pos, AstNode first, AstNode second)
	{
		AstOrNode astOrNode = first as AstOrNode;
		if (astOrNode != null)
		{
			astOrNode.AddOperand(second);
		}
		else
		{
			astOrNode = new AstOrNode(TokenPosition(), first, second);
		}
		return astOrNode;
	}

	protected override void Initialize()
	{
		errToken = singletonErrToken;
		eofToken = singletonEofToken;
		states = singletonStates;
		rules = singletonRules;
		nonTerminals = singletonNonTerminals;
	}

	static KqlToAstParser()
	{
		singletonErrToken = 1;
		singletonEofToken = 2;
		singletonStates = new State[87];
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 0, new State(new int[26]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63, 1, 86
		}, new int[28]
		{
			-1, 1, -2, 3, -3, 5, -4, 27, -20, 29,
			-14, 30, -15, 32, -17, 34, -11, 36, -12, 46,
			-13, 51, -21, 56, -16, 61, -8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 1, new State(new int[2] { 2, 2 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 2, new State(-1));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 3, new State(new int[2] { 2, 4 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 4, new State(-2));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 5, new State(new int[28]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63, 2, -4, 21, -4
		}, new int[22]
		{
			-4, 6, -20, 29, -14, 30, -15, 32, -17, 34,
			-11, 36, -12, 46, -13, 51, -21, 56, -16, 61,
			-8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 6, new State(new int[38]
		{
			15, 7, 14, 9, 13, 11, 10, 16, 11, 18,
			12, -7, 20, -7, 3, -7, 4, -7, 6, -7,
			16, -7, 17, -7, 18, -7, 8, -7, 7, -7,
			5, -7, 9, -7, 2, -7, 21, -7
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 7, new State(new int[38]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63, 15, -9, 14, -9, 13, -9,
			10, -9, 11, -9, 2, -9, 21, -9
		}, new int[22]
		{
			-4, 8, -20, 29, -14, 30, -15, 32, -17, 34,
			-11, 36, -12, 46, -13, 51, -21, 56, -16, 61,
			-8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 8, new State(new int[38]
		{
			15, -8, 14, 9, 13, 11, 10, 16, 11, 18,
			12, -8, 20, -8, 3, -8, 4, -8, 6, -8,
			16, -8, 17, -8, 18, -8, 8, -8, 7, -8,
			5, -8, 9, -8, 2, -8, 21, -8
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 9, new State(new int[38]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63, 15, -11, 14, -11, 13, -11,
			10, -11, 11, -11, 2, -11, 21, -11
		}, new int[22]
		{
			-4, 10, -20, 29, -14, 30, -15, 32, -17, 34,
			-11, 36, -12, 46, -13, 51, -21, 56, -16, 61,
			-8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 10, new State(new int[38]
		{
			15, -10, 14, -10, 13, 11, 10, 16, 11, 18,
			12, -10, 20, -10, 3, -10, 4, -10, 6, -10,
			16, -10, 17, -10, 18, -10, 8, -10, 7, -10,
			5, -10, 9, -10, 2, -10, 21, -10
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 11, new State(new int[2] { 20, 12 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 12, new State(new int[8] { 5, 43, 6, 35, 8, 57, 7, 58 }, new int[10] { -5, 13, -6, 85, -16, 82, -17, 83, -21, 84 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 13, new State(new int[10] { 21, 14, 5, 43, 6, 35, 8, 57, 7, 58 }, new int[8] { -6, 81, -16, 82, -17, 83, -21, 84 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 14, new State(new int[24]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63
		}, new int[22]
		{
			-4, 15, -20, 29, -14, 30, -15, 32, -17, 34,
			-11, 36, -12, 46, -13, 51, -21, 56, -16, 61,
			-8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 15, new State(new int[38]
		{
			15, -12, 14, -12, 13, 11, 10, 16, 11, 18,
			12, -12, 20, -12, 3, -12, 4, -12, 6, -12,
			16, -12, 17, -12, 18, -12, 8, -12, 7, -12,
			5, -12, 9, -12, 2, -12, 21, -12
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 16, new State(new int[24]
		{
			12, 22, 20, 73, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63
		}, new int[24]
		{
			-4, 17, -7, 79, -20, 29, -14, 30, -15, 32,
			-17, 34, -11, 36, -12, 46, -13, 51, -21, 56,
			-16, 61, -8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 17, new State(new int[38]
		{
			15, -13, 14, -13, 13, -13, 10, -13, 11, 18,
			12, -13, 20, -13, 3, -13, 4, -13, 6, -13,
			16, -13, 17, -13, 18, -13, 8, -13, 7, -13,
			5, -13, 9, -13, 2, -13, 21, -13
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 18, new State(new int[24]
		{
			12, 22, 20, 73, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63
		}, new int[24]
		{
			-4, 19, -7, 20, -20, 29, -14, 30, -15, 32,
			-17, 34, -11, 36, -12, 46, -13, 51, -21, 56,
			-16, 61, -8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 19, new State(-15));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 20, new State(new int[24]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63
		}, new int[22]
		{
			-4, 21, -20, 29, -14, 30, -15, 32, -17, 34,
			-11, 36, -12, 46, -13, 51, -21, 56, -16, 61,
			-8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 21, new State(-16));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 22, new State(new int[24]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63
		}, new int[22]
		{
			-4, 23, -20, 29, -14, 30, -15, 32, -17, 34,
			-11, 36, -12, 46, -13, 51, -21, 56, -16, 61,
			-8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 23, new State(-17));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 24, new State(new int[24]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63
		}, new int[26]
		{
			-2, 25, -3, 5, -4, 27, -20, 29, -14, 30,
			-15, 32, -17, 34, -11, 36, -12, 46, -13, 51,
			-21, 56, -16, 61, -8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 25, new State(new int[2] { 21, 26 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 26, new State(-18));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 27, new State(new int[38]
		{
			15, 7, 14, 9, 13, 11, 10, 16, 11, 18,
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63, 2, -5, 21, -5
		}, new int[22]
		{
			-4, 28, -20, 29, -14, 30, -15, 32, -17, 34,
			-11, 36, -12, 46, -13, 51, -21, 56, -16, 61,
			-8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 28, new State(new int[38]
		{
			15, 7, 14, 9, 13, 11, 10, 16, 11, 18,
			12, -6, 20, -6, 3, -6, 4, -6, 6, -6,
			16, -6, 17, -6, 18, -6, 8, -6, 7, -6,
			5, -6, 9, -6, 2, -6, 21, -6
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 29, new State(-19));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 30, new State(-28));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 31, new State(-51));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 32, new State(-29));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 33, new State(-52));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 34, new State(-30));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 35, new State(-54));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 36, new State(-31));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 37, new State(new int[2] { 20, 38 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 38, new State(new int[4] { 5, 43, 3, 31 }, new int[8] { -18, 39, -19, 45, -16, 42, -14, 44 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 39, new State(new int[6] { 21, 40, 5, 43, 3, 31 }, new int[6] { -19, 41, -16, 42, -14, 44 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 40, new State(-44));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 41, new State(-48));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 42, new State(-49));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 43, new State(-53));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 44, new State(-50));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 45, new State(-47));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 46, new State(-32));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 47, new State(new int[2] { 20, 48 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 48, new State(new int[4] { 5, 43, 3, 31 }, new int[8] { -18, 49, -19, 45, -16, 42, -14, 44 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 49, new State(new int[6] { 21, 50, 5, 43, 3, 31 }, new int[6] { -19, 41, -16, 42, -14, 44 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 50, new State(-45));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 51, new State(-33));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 52, new State(new int[2] { 20, 53 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 53, new State(new int[4] { 5, 43, 3, 31 }, new int[8] { -18, 54, -19, 45, -16, 42, -14, 44 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 54, new State(new int[6] { 21, 55, 5, 43, 3, 31 }, new int[6] { -19, 41, -16, 42, -14, 44 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 55, new State(-46));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 56, new State(-34));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 57, new State(-55));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 58, new State(new int[24]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63
		}, new int[26]
		{
			-2, 59, -3, 5, -4, 27, -20, 29, -14, 30,
			-15, 32, -17, 34, -11, 36, -12, 46, -13, 51,
			-21, 56, -16, 61, -8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 59, new State(new int[2] { 21, 60 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 60, new State(-56));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 61, new State(-35));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 62, new State(-36));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 63, new State(new int[2] { 20, 64 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 64, new State(new int[8] { 5, 43, 6, 35, 3, 31, 4, 33 }, new int[12]
		{
			-9, 65, -10, 72, -16, 68, -17, 69, -14, 70,
			-15, 71
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 65, new State(new int[10] { 21, 66, 5, 43, 6, 35, 3, 31, 4, 33 }, new int[10] { -10, 67, -16, 68, -17, 69, -14, 70, -15, 71 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 66, new State(-37));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 67, new State(-39));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 68, new State(-40));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 69, new State(-41));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 70, new State(-42));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 71, new State(-43));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 72, new State(-38));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 73, new State(new int[26]
		{
			21, 78, 12, 22, 20, 24, 3, 31, 4, 33,
			6, 35, 16, 37, 17, 47, 18, 52, 8, 57,
			7, 58, 5, 43, 9, 63
		}, new int[26]
		{
			-2, 25, -16, 74, -21, 76, -3, 5, -4, 27,
			-20, 29, -14, 30, -15, 32, -17, 34, -11, 36,
			-12, 46, -13, 51, -8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 74, new State(new int[36]
		{
			21, 75, 15, -35, 14, -35, 13, -35, 10, -35,
			11, -35, 12, -35, 20, -35, 3, -35, 4, -35,
			6, -35, 16, -35, 17, -35, 18, -35, 8, -35,
			7, -35, 5, -35, 9, -35
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 75, new State(-25));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 76, new State(new int[36]
		{
			21, 77, 15, -34, 14, -34, 13, -34, 10, -34,
			11, -34, 12, -34, 20, -34, 3, -34, 4, -34,
			6, -34, 16, -34, 17, -34, 18, -34, 8, -34,
			7, -34, 5, -34, 9, -34
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 77, new State(-26));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 78, new State(-27));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 79, new State(new int[24]
		{
			12, 22, 20, 24, 3, 31, 4, 33, 6, 35,
			16, 37, 17, 47, 18, 52, 8, 57, 7, 58,
			5, 43, 9, 63
		}, new int[22]
		{
			-4, 80, -20, 29, -14, 30, -15, 32, -17, 34,
			-11, 36, -12, 46, -13, 51, -21, 56, -16, 61,
			-8, 62
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 80, new State(new int[38]
		{
			15, -14, 14, -14, 13, -14, 10, -14, 11, 18,
			12, -14, 20, -14, 3, -14, 4, -14, 6, -14,
			16, -14, 17, -14, 18, -14, 8, -14, 7, -14,
			5, -14, 9, -14, 2, -14, 21, -14
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 81, new State(-21));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 82, new State(-22));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 83, new State(-23));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 84, new State(-24));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 85, new State(-20));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 86, new State(-3));
		singletonRules = new Rule[57];
		singletonRules[1] = new Rule(-22, new int[2] { -1, 2 });
		singletonRules[2] = new Rule(-1, new int[2] { -2, 2 });
		singletonRules[3] = new Rule(-1, new int[1] { 1 });
		singletonRules[4] = new Rule(-2, new int[1] { -3 });
		singletonRules[5] = new Rule(-2, new int[1] { -4 });
		singletonRules[6] = new Rule(-3, new int[2] { -4, -4 });
		singletonRules[7] = new Rule(-3, new int[2] { -3, -4 });
		singletonRules[8] = new Rule(-4, new int[3] { -4, 15, -4 });
		singletonRules[9] = new Rule(-4, new int[2] { -4, 15 });
		singletonRules[10] = new Rule(-4, new int[3] { -4, 14, -4 });
		singletonRules[11] = new Rule(-4, new int[2] { -4, 14 });
		singletonRules[12] = new Rule(-4, new int[6] { -4, 13, 20, -5, 21, -4 });
		singletonRules[13] = new Rule(-4, new int[3] { -4, 10, -4 });
		singletonRules[14] = new Rule(-4, new int[4] { -4, 10, -7, -4 });
		singletonRules[15] = new Rule(-4, new int[3] { -4, 11, -4 });
		singletonRules[16] = new Rule(-4, new int[4] { -4, 11, -7, -4 });
		singletonRules[17] = new Rule(-4, new int[2] { 12, -4 });
		singletonRules[18] = new Rule(-4, new int[3] { 20, -2, 21 });
		singletonRules[19] = new Rule(-4, new int[1] { -20 });
		singletonRules[20] = new Rule(-5, new int[1] { -6 });
		singletonRules[21] = new Rule(-5, new int[2] { -5, -6 });
		singletonRules[22] = new Rule(-6, new int[1] { -16 });
		singletonRules[23] = new Rule(-6, new int[1] { -17 });
		singletonRules[24] = new Rule(-6, new int[1] { -21 });
		singletonRules[25] = new Rule(-7, new int[3] { 20, -16, 21 });
		singletonRules[26] = new Rule(-7, new int[3] { 20, -21, 21 });
		singletonRules[27] = new Rule(-7, new int[2] { 20, 21 });
		singletonRules[28] = new Rule(-20, new int[1] { -14 });
		singletonRules[29] = new Rule(-20, new int[1] { -15 });
		singletonRules[30] = new Rule(-20, new int[1] { -17 });
		singletonRules[31] = new Rule(-20, new int[1] { -11 });
		singletonRules[32] = new Rule(-20, new int[1] { -12 });
		singletonRules[33] = new Rule(-20, new int[1] { -13 });
		singletonRules[34] = new Rule(-20, new int[1] { -21 });
		singletonRules[35] = new Rule(-20, new int[1] { -16 });
		singletonRules[36] = new Rule(-20, new int[1] { -8 });
		singletonRules[37] = new Rule(-8, new int[4] { 9, 20, -9, 21 });
		singletonRules[38] = new Rule(-9, new int[1] { -10 });
		singletonRules[39] = new Rule(-9, new int[2] { -9, -10 });
		singletonRules[40] = new Rule(-10, new int[1] { -16 });
		singletonRules[41] = new Rule(-10, new int[1] { -17 });
		singletonRules[42] = new Rule(-10, new int[1] { -14 });
		singletonRules[43] = new Rule(-10, new int[1] { -15 });
		singletonRules[44] = new Rule(-11, new int[4] { 16, 20, -18, 21 });
		singletonRules[45] = new Rule(-12, new int[4] { 17, 20, -18, 21 });
		singletonRules[46] = new Rule(-13, new int[4] { 18, 20, -18, 21 });
		singletonRules[47] = new Rule(-18, new int[1] { -19 });
		singletonRules[48] = new Rule(-18, new int[2] { -18, -19 });
		singletonRules[49] = new Rule(-19, new int[1] { -16 });
		singletonRules[50] = new Rule(-19, new int[1] { -14 });
		singletonRules[51] = new Rule(-14, new int[1] { 3 });
		singletonRules[52] = new Rule(-15, new int[1] { 4 });
		singletonRules[53] = new Rule(-16, new int[1] { 5 });
		singletonRules[54] = new Rule(-17, new int[1] { 6 });
		singletonRules[55] = new Rule(-21, new int[1] { 8 });
		singletonRules[56] = new Rule(-21, new int[3] { 7, -2, 21 });
		singletonNonTerminals = new string[23]
		{
			"", "kql_expression", "expression", "expression_list", "operator_expression", "xrank_parameter_list", "xrank_parameter", "proximity_param", "synonym", "syn_list",
			"term", "all_restriction", "any_restriction", "none_restriction", "phrase", "qualified_phrase", "token", "qualified_token", "arg_list", "arg",
			"basic_expression", "property_restriction", "$accept"
		};
	}

	protected override void DoAction(int action)
	{
		switch (action)
		{
		case 2:
			Result = value_stack.array[value_stack.top - 2].nodeValue;
			break;
		case 6:
			yyval.nodeValue = CreateImplicitNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 7:
			yyval.nodeValue = CreateImplicitNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 8:
			FoundOperator = true;
			yyval.nodeValue = CreateOrNode(TokenPosition(), value_stack.array[value_stack.top - 3].nodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 9:
			FoundOperator = true;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].nodeValue;
			break;
		case 10:
			FoundOperator = true;
			yyval.nodeValue = CreateAndNode(TokenPosition(), value_stack.array[value_stack.top - 3].nodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 11:
			FoundOperator = true;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].nodeValue;
			break;
		case 12:
			yyval.nodeValue = new AstXrankNode(TokenPosition(), value_stack.array[value_stack.top - 3].strValue, value_stack.array[value_stack.top - 6].nodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			FoundOperator = true;
			break;
		case 13:
			yyval.nodeValue = new AstNearNode(TokenPosition(), new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 3].nodeValue, value_stack.array[value_stack.top - 1].nodeValue), null);
			FoundOperator = true;
			break;
		case 14:
			yyval.nodeValue = new AstNearNode(TokenPosition(), new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 4].nodeValue, value_stack.array[value_stack.top - 1].nodeValue), value_stack.array[value_stack.top - 2].argumentsValue);
			FoundOperator = true;
			break;
		case 15:
			yyval.nodeValue = new AstOnearNode(TokenPosition(), new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 3].nodeValue, value_stack.array[value_stack.top - 1].nodeValue), null);
			FoundOperator = true;
			break;
		case 16:
			yyval.nodeValue = new AstOnearNode(TokenPosition(), new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 4].nodeValue, value_stack.array[value_stack.top - 1].nodeValue), value_stack.array[value_stack.top - 2].argumentsValue);
			FoundOperator = true;
			break;
		case 17:
			FoundOperator = true;
			yyval.nodeValue = new AstNotNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 18:
			yyval.nodeValue = value_stack.array[value_stack.top - 2].nodeValue;
			break;
		case 19:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 20:
			yyval.strValue = value_stack.array[value_stack.top - 1].strValue;
			break;
		case 21:
			if (value_stack.array[value_stack.top - 2].strValue.EndsWith("=") || value_stack.array[value_stack.top - 1].strValue.StartsWith("="))
			{
				yyval.strValue = value_stack.array[value_stack.top - 2].strValue + value_stack.array[value_stack.top - 1].strValue;
			}
			else
			{
				yyval.strValue = value_stack.array[value_stack.top - 2].strValue + " " + value_stack.array[value_stack.top - 1].strValue;
			}
			break;
		case 22:
			yyval.strValue = value_stack.array[value_stack.top - 1].stringNodeValue.TextValue;
			break;
		case 23:
		{
			AstStringNode stringNodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			switch (stringNodeValue.Qualified)
			{
			case QualifiedMode.Plus:
				yyval.strValue = '+' + value_stack.array[value_stack.top - 1].stringNodeValue.TextValue;
				break;
			case QualifiedMode.Minus:
				yyval.strValue = '-' + value_stack.array[value_stack.top - 1].stringNodeValue.TextValue;
				break;
			default:
				yyval.strValue = value_stack.array[value_stack.top - 1].stringNodeValue.TextValue;
				break;
			}
			break;
		}
		case 24:
			yyval.strValue = value_stack.array[value_stack.top - 1].nodeValue.TextValue;
			break;
		case 25:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 2].stringNodeValue);
			break;
		case 26:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue);
			break;
		case 27:
			yyval.argumentsValue = null;
			break;
		case 28:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 29:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 30:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 31:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 32:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 33:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 34:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 35:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 36:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 37:
			FoundOperator = true;
			yyval.nodeValue = new AstWordsNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 38:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 39:
			yyval.argumentsValue = value_stack.array[value_stack.top - 2].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 40:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 41:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 42:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 43:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 44:
			yyval.nodeValue = new AstAllNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			FoundOperator = true;
			break;
		case 45:
			yyval.nodeValue = new AstAnyNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			FoundOperator = true;
			break;
		case 46:
			yyval.nodeValue = new AstNoneNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			FoundOperator = true;
			break;
		case 47:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 48:
			yyval.argumentsValue = value_stack.array[value_stack.top - 2].argumentsValue.Add(value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 49:
			yyval.stringNodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 50:
			yyval.stringNodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 51:
		{
			string str = value_stack.array[value_stack.top - 1].strValue.Substring(1, value_stack.array[value_stack.top - 1].strValue.Length - 2);
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), StringUtils.Unescape(str), quoted: true, QualifiedMode.None);
			break;
		}
		case 52:
		{
			string text2 = value_stack.array[value_stack.top - 1].strValue;
			char c = text2[0];
			QualifiedMode mode2 = QualifiedMode.None;
			switch (c)
			{
			case '+':
				mode2 = QualifiedMode.Plus;
				text2 = text2.Substring(2, text2.Length - 3);
				break;
			case '-':
				mode2 = QualifiedMode.Minus;
				text2 = text2.Substring(2, text2.Length - 3);
				break;
			}
			yyval.nodeValue = new AstStringNode(TokenPosition(), StringUtils.Unescape(text2), quoted: true, mode2);
			break;
		}
		case 53:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: false, QualifiedMode.None);
			break;
		case 54:
		{
			QualifiedMode mode = QualifiedMode.None;
			string text = value_stack.array[value_stack.top - 1].strValue;
			switch (text[0])
			{
			case '+':
				mode = QualifiedMode.Plus;
				text = text.Substring(1);
				break;
			case '-':
				mode = QualifiedMode.Minus;
				text = text.Substring(1);
				break;
			}
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), text, quoted: false, mode);
			break;
		}
		case 55:
			yyval.nodeValue = new AstPropertyNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 56:
			yyval.nodeValue = new AstPropertyNode(TokenPosition(), value_stack.array[value_stack.top - 3].strValue, value_stack.array[value_stack.top - 2].nodeValue);
			break;
		case 3:
		case 4:
		case 5:
			break;
		}
	}

	protected override string TerminalToString(int terminal)
	{
		if (((Tokens)terminal).ToString() != terminal.ToString())
		{
			return ((Tokens)terminal).ToString();
		}
		return CharToString((char)terminal);
	}
}
