using System.Globalization;
using Babel.ParserGenerator;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql;

public class GqlToAstParser : ShiftReduceParser<ValueType, LexLocation>
{
	public AstNode result;

	private static int singletonErrToken;

	private static int singletonEofToken;

	private static State[] singletonStates;

	private static Rule[] singletonRules;

	private static string[] singletonNonTerminals;

	public AstNode AstIntegerOrStringNode(int pos, string text)
	{
		if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
		{
			return new AstIntegerNode(pos, text, number);
		}
		return new AstStringNode(pos, text);
	}

	protected override void Initialize()
	{
		errToken = singletonErrToken;
		eofToken = singletonEofToken;
		states = singletonStates;
		rules = singletonRules;
		nonTerminals = singletonNonTerminals;
	}

	static GqlToAstParser()
	{
		singletonErrToken = 1;
		singletonEofToken = 2;
		singletonStates = new State[205];
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 0, new State(new int[18]
		{
			8, 9, 9, 11, 16, 15, 17, 22, 18, 30,
			19, 35, 21, 196, 26, 201, 1, 204
		}, new int[20]
		{
			-1, 1, -2, 3, -50, 4, -3, 13, -12, 14,
			-13, 21, -14, 29, -20, 34, -15, 195, -4, 200
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 1, new State(new int[2] { 2, 2 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 2, new State(-1));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 3, new State(-2));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 4, new State(new int[12]
		{
			26, 6, 16, 15, 17, 22, 18, 30, 19, 35,
			21, 196
		}, new int[12]
		{
			-3, 5, -12, 14, -13, 21, -14, 29, -20, 34,
			-15, 195
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 5, new State(-5));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 6, new State(new int[18]
		{
			8, 9, 9, 11, 16, 15, 17, 22, 18, 30,
			19, 35, 21, 196, 26, 201, 1, 204
		}, new int[20]
		{
			-1, 7, -2, 3, -50, 4, -3, 13, -12, 14,
			-13, 21, -14, 29, -20, 34, -15, 195, -4, 200
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 7, new State(new int[2] { 27, 8 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 8, new State(-13));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 9, new State(new int[2] { 25, 10 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 10, new State(-115));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 11, new State(new int[2] { 25, 12 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 12, new State(-116));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 13, new State(-6));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 14, new State(-7));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 15, new State(new int[2] { 26, 16 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 16, new State(new int[18]
		{
			8, 9, 9, 11, 16, 15, 17, 22, 18, 30,
			19, 35, 21, 196, 26, 201, 1, 204
		}, new int[22]
		{
			-51, 17, -1, 26, -2, 3, -50, 4, -3, 13,
			-12, 14, -13, 21, -14, 29, -20, 34, -15, 195,
			-4, 200
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 17, new State(new int[4] { 27, 18, 28, 19 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 18, new State(-22));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 19, new State(new int[18]
		{
			8, 9, 9, 11, 16, 15, 17, 22, 18, 30,
			19, 35, 21, 196, 26, 201, 1, 204
		}, new int[20]
		{
			-1, 20, -2, 3, -50, 4, -3, 13, -12, 14,
			-13, 21, -14, 29, -20, 34, -15, 195, -4, 200
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 20, new State(-118));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 21, new State(-8));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 22, new State(new int[2] { 26, 23 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 23, new State(new int[18]
		{
			8, 9, 9, 11, 16, 15, 17, 22, 18, 30,
			19, 35, 21, 196, 26, 201, 1, 204
		}, new int[22]
		{
			-51, 24, -1, 26, -2, 3, -50, 4, -3, 13,
			-12, 14, -13, 21, -14, 29, -20, 34, -15, 195,
			-4, 200
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 24, new State(new int[4] { 27, 25, 28, 19 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 25, new State(-23));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 26, new State(new int[2] { 28, 27 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 27, new State(new int[18]
		{
			8, 9, 9, 11, 16, 15, 17, 22, 18, 30,
			19, 35, 21, 196, 26, 201, 1, 204
		}, new int[20]
		{
			-1, 28, -2, 3, -50, 4, -3, 13, -12, 14,
			-13, 21, -14, 29, -20, 34, -15, 195, -4, 200
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 28, new State(-117));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 29, new State(-9));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 30, new State(new int[2] { 26, 31 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 31, new State(new int[18]
		{
			8, 9, 9, 11, 16, 15, 17, 22, 18, 30,
			19, 35, 21, 196, 26, 201, 1, 204
		}, new int[22]
		{
			-51, 32, -1, 26, -2, 3, -50, 4, -3, 13,
			-12, 14, -13, 21, -14, 29, -20, 34, -15, 195,
			-4, 200
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 32, new State(new int[4] { 27, 33, 28, 19 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 33, new State(-24));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 34, new State(-10));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 35, new State(new int[2] { 26, 36 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 36, new State(new int[12]
		{
			8, 9, 9, 11, 10, 128, 3, 146, 7, 193,
			20, 194
		}, new int[14]
		{
			-21, 37, -22, 188, -10, 189, -50, 190, -27, 192,
			-28, 127, -29, 145
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 37, new State(new int[4] { 27, 38, 28, 39 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 38, new State(-42));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 39, new State(new int[36]
		{
			9, 46, 8, 53, 16, 56, 17, 63, 18, 71,
			21, 76, 26, 81, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168, 1, 187
		}, new int[60]
		{
			-44, 40, -5, 41, -54, 42, -6, 47, -50, 48,
			-7, 54, -16, 55, -17, 62, -18, 70, -19, 75,
			-8, 80, -9, 84, -11, 85, -23, 86, -24, 87,
			-25, 97, -32, 99, -34, 100, -33, 110, -35, 112,
			-37, 113, -36, 124, -27, 126, -28, 127, -29, 145,
			-46, 147, -38, 166, -42, 167, -43, 183, -53, 184
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 40, new State(-44));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 41, new State(-45));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 42, new State(new int[6] { 29, 43, 27, -62, 28, -62 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 43, new State(new int[2] { 3, 45 }, new int[2] { -45, 44 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 44, new State(-63));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 45, new State(-64));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 46, new State(new int[8] { 25, 12, 29, -122, 27, -122, 28, -122 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 47, new State(-30));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 48, new State(new int[34]
		{
			26, 50, 16, 56, 17, 63, 18, 71, 21, 76,
			13, 88, 6, 98, 11, 101, 4, 111, 12, 114,
			5, 125, 10, 128, 3, 146, 22, 148, 15, 168,
			8, 93, 9, 141
		}, new int[48]
		{
			-7, 49, -11, 182, -16, 55, -17, 62, -18, 70,
			-19, 75, -23, 86, -24, 87, -25, 97, -32, 99,
			-34, 100, -33, 110, -35, 112, -37, 113, -36, 124,
			-27, 126, -28, 127, -29, 145, -46, 147, -38, 166,
			-42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 49, new State(-34));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 50, new State(new int[36]
		{
			8, 53, 9, 46, 16, 56, 17, 63, 18, 71,
			21, 76, 26, 81, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168, 1, 187
		}, new int[58]
		{
			-5, 51, -6, 47, -50, 48, -7, 54, -16, 55,
			-17, 62, -18, 70, -19, 75, -8, 80, -9, 84,
			-11, 85, -23, 86, -24, 87, -25, 97, -32, 99,
			-34, 100, -33, 110, -35, 112, -37, 113, -36, 124,
			-27, 126, -28, 127, -29, 145, -46, 147, -38, 166,
			-42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 51, new State(new int[2] { 27, 52 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 52, new State(-41));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 53, new State(new int[6] { 25, 10, 27, -121, 28, -121 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 54, new State(-35));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 55, new State(-36));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 56, new State(new int[2] { 26, 57 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 57, new State(new int[36]
		{
			8, 53, 9, 46, 16, 56, 17, 63, 18, 71,
			21, 76, 26, 81, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168, 1, 187
		}, new int[60]
		{
			-52, 58, -5, 67, -6, 47, -50, 48, -7, 54,
			-16, 55, -17, 62, -18, 70, -19, 75, -8, 80,
			-9, 84, -11, 85, -23, 86, -24, 87, -25, 97,
			-32, 99, -34, 100, -33, 110, -35, 112, -37, 113,
			-36, 124, -27, 126, -28, 127, -29, 145, -46, 147,
			-38, 166, -42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 58, new State(new int[4] { 27, 59, 28, 60 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 59, new State(-26));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 60, new State(new int[36]
		{
			8, 53, 9, 46, 16, 56, 17, 63, 18, 71,
			21, 76, 26, 81, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168, 1, 187
		}, new int[58]
		{
			-5, 61, -6, 47, -50, 48, -7, 54, -16, 55,
			-17, 62, -18, 70, -19, 75, -8, 80, -9, 84,
			-11, 85, -23, 86, -24, 87, -25, 97, -32, 99,
			-34, 100, -33, 110, -35, 112, -37, 113, -36, 124,
			-27, 126, -28, 127, -29, 145, -46, 147, -38, 166,
			-42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 61, new State(-120));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 62, new State(-37));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 63, new State(new int[2] { 26, 64 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 64, new State(new int[36]
		{
			8, 53, 9, 46, 16, 56, 17, 63, 18, 71,
			21, 76, 26, 81, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168, 1, 187
		}, new int[60]
		{
			-52, 65, -5, 67, -6, 47, -50, 48, -7, 54,
			-16, 55, -17, 62, -18, 70, -19, 75, -8, 80,
			-9, 84, -11, 85, -23, 86, -24, 87, -25, 97,
			-32, 99, -34, 100, -33, 110, -35, 112, -37, 113,
			-36, 124, -27, 126, -28, 127, -29, 145, -46, 147,
			-38, 166, -42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 65, new State(new int[4] { 27, 66, 28, 60 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 66, new State(-27));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 67, new State(new int[2] { 28, 68 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 68, new State(new int[36]
		{
			8, 53, 9, 46, 16, 56, 17, 63, 18, 71,
			21, 76, 26, 81, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168, 1, 187
		}, new int[58]
		{
			-5, 69, -6, 47, -50, 48, -7, 54, -16, 55,
			-17, 62, -18, 70, -19, 75, -8, 80, -9, 84,
			-11, 85, -23, 86, -24, 87, -25, 97, -32, 99,
			-34, 100, -33, 110, -35, 112, -37, 113, -36, 124,
			-27, 126, -28, 127, -29, 145, -46, 147, -38, 166,
			-42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 69, new State(-119));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 70, new State(-38));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 71, new State(new int[2] { 26, 72 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 72, new State(new int[36]
		{
			8, 53, 9, 46, 16, 56, 17, 63, 18, 71,
			21, 76, 26, 81, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168, 1, 187
		}, new int[60]
		{
			-52, 73, -5, 67, -6, 47, -50, 48, -7, 54,
			-16, 55, -17, 62, -18, 70, -19, 75, -8, 80,
			-9, 84, -11, 85, -23, 86, -24, 87, -25, 97,
			-32, 99, -34, 100, -33, 110, -35, 112, -37, 113,
			-36, 124, -27, 126, -28, 127, -29, 145, -46, 147,
			-38, 166, -42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 73, new State(new int[4] { 27, 74, 28, 60 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 74, new State(-28));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 75, new State(-39));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 76, new State(new int[2] { 26, 77 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 77, new State(new int[36]
		{
			8, 53, 9, 46, 16, 56, 17, 63, 18, 71,
			21, 76, 26, 81, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168, 1, 187
		}, new int[58]
		{
			-5, 78, -6, 47, -50, 48, -7, 54, -16, 55,
			-17, 62, -18, 70, -19, 75, -8, 80, -9, 84,
			-11, 85, -23, 86, -24, 87, -25, 97, -32, 99,
			-34, 100, -33, 110, -35, 112, -37, 113, -36, 124,
			-27, 126, -28, 127, -29, 145, -46, 147, -38, 166,
			-42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 78, new State(new int[2] { 27, 79 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 79, new State(-29));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 80, new State(-31));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 81, new State(new int[36]
		{
			8, 53, 9, 46, 16, 56, 17, 63, 18, 71,
			21, 76, 26, 81, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168, 1, 187
		}, new int[58]
		{
			-5, 82, -6, 47, -50, 48, -7, 54, -16, 55,
			-17, 62, -18, 70, -19, 75, -8, 80, -9, 84,
			-11, 85, -23, 86, -24, 87, -25, 97, -32, 99,
			-34, 100, -33, 110, -35, 112, -37, 113, -36, 124,
			-27, 126, -28, 127, -29, 145, -46, 147, -38, 166,
			-42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 82, new State(new int[2] { 27, 83 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 83, new State(-40));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 84, new State(-32));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 85, new State(-15));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 86, new State(-16));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 87, new State(-95));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 88, new State(new int[2] { 26, 89 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 89, new State(new int[8] { 8, 93, 24, 94, 23, 95, 6, 96 }, new int[4] { -26, 90, -53, 92 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 90, new State(new int[2] { 27, 91 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 91, new State(-97));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 92, new State(-99));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 93, new State(-121));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 94, new State(-100));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 95, new State(-101));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 96, new State(-102));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 97, new State(-96));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 98, new State(-98));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 99, new State(-17));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 100, new State(-65));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 101, new State(new int[2] { 26, 102 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 102, new State(new int[10] { 4, 105, 3, 106, 24, 107, 23, 108, 8, 109 }, new int[2] { -56, 103 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 103, new State(new int[2] { 27, 104 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 104, new State(-68));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 105, new State(-69));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 106, new State(-70));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 107, new State(-71));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 108, new State(-72));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 109, new State(-73));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 110, new State(-66));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 111, new State(-67));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 112, new State(-18));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 113, new State(-74));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 114, new State(new int[2] { 26, 115 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 115, new State(new int[12]
		{
			5, 118, 4, 119, 3, 120, 24, 121, 23, 122,
			8, 123
		}, new int[2] { -57, 116 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 116, new State(new int[2] { 27, 117 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 117, new State(-77));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 118, new State(-78));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 119, new State(-79));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 120, new State(-80));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 121, new State(-81));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 122, new State(-82));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 123, new State(-83));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 124, new State(-75));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 125, new State(-76));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 126, new State(-19));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 127, new State(-84));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 128, new State(new int[2] { 26, 129 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 129, new State(new int[10] { 3, 132, 24, 133, 23, 134, 8, 93, 9, 141 }, new int[8] { -30, 130, -53, 135, -31, 142, -54, 138 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 130, new State(new int[2] { 27, 131 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 131, new State(-87));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 132, new State(-88));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 133, new State(-89));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 134, new State(-90));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 135, new State(new int[4] { 28, 136, 27, -91 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 136, new State(new int[2] { 9, 141 }, new int[4] { -31, 137, -54, 138 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 137, new State(-92));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 138, new State(new int[2] { 29, 139 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 139, new State(new int[2] { 8, 93 }, new int[2] { -53, 140 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 140, new State(-94));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 141, new State(-122));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 142, new State(new int[2] { 28, 143 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 143, new State(new int[2] { 8, 93 }, new int[2] { -53, 144 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 144, new State(-93));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 145, new State(-85));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 146, new State(-86));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 147, new State(-20));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 148, new State(new int[2] { 26, 149 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 149, new State(new int[22]
		{
			9, 141, 13, 88, 6, 98, 11, 101, 4, 111,
			12, 114, 5, 125, 10, 128, 3, 146, 24, 163,
			23, 164
		}, new int[32]
		{
			-47, 150, -48, 165, -54, 154, -49, 158, -23, 159,
			-24, 87, -25, 97, -32, 160, -34, 100, -33, 110,
			-35, 161, -37, 113, -36, 124, -27, 162, -28, 127,
			-29, 145
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 150, new State(new int[4] { 27, 151, 28, 152 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 151, new State(-103));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 152, new State(new int[22]
		{
			9, 141, 13, 88, 6, 98, 11, 101, 4, 111,
			12, 114, 5, 125, 10, 128, 3, 146, 24, 163,
			23, 164
		}, new int[30]
		{
			-48, 153, -54, 154, -49, 158, -23, 159, -24, 87,
			-25, 97, -32, 160, -34, 100, -33, 110, -35, 161,
			-37, 113, -36, 124, -27, 162, -28, 127, -29, 145
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 153, new State(-105));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 154, new State(new int[2] { 29, 155 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 155, new State(new int[4] { 9, 141, 8, 93 }, new int[4] { -54, 156, -53, 157 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 156, new State(-106));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 157, new State(-107));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 158, new State(-108));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 159, new State(-109));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 160, new State(-110));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 161, new State(-111));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 162, new State(-112));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 163, new State(-113));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 164, new State(-114));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 165, new State(-104));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 166, new State(-21));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 167, new State(-51));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 168, new State(new int[2] { 26, 169 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 169, new State(new int[24]
		{
			9, 46, 8, 53, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168
		}, new int[46]
		{
			-39, 170, -40, 186, -54, 174, -9, 180, -50, 181,
			-11, 85, -23, 86, -24, 87, -25, 97, -32, 99,
			-34, 100, -33, 110, -35, 112, -37, 113, -36, 124,
			-27, 126, -28, 127, -29, 145, -46, 147, -38, 166,
			-42, 167, -43, 183, -53, 184
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 170, new State(new int[4] { 27, 171, 28, 172 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 171, new State(-60));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 172, new State(new int[24]
		{
			9, 46, 8, 53, 13, 88, 6, 98, 11, 101,
			4, 111, 12, 114, 5, 125, 10, 128, 3, 146,
			22, 148, 15, 168
		}, new int[44]
		{
			-40, 173, -54, 174, -9, 180, -50, 181, -11, 85,
			-23, 86, -24, 87, -25, 97, -32, 99, -34, 100,
			-33, 110, -35, 112, -37, 113, -36, 124, -27, 126,
			-28, 127, -29, 145, -46, 147, -38, 166, -42, 167,
			-43, 183, -53, 184
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 173, new State(-54));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 174, new State(new int[6] { 29, 175, 27, -62, 28, -62 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 175, new State(new int[6] { 8, 93, 9, 141, 3, 179 }, new int[6] { -41, 176, -53, 177, -54, 178 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 176, new State(-55));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 177, new State(-57));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 178, new State(-58));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 179, new State(-59));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 180, new State(-56));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 181, new State(new int[24]
		{
			13, 88, 6, 98, 11, 101, 4, 111, 12, 114,
			5, 125, 10, 128, 3, 146, 22, 148, 15, 168,
			8, 93, 9, 141
		}, new int[38]
		{
			-11, 182, -23, 86, -24, 87, -25, 97, -32, 99,
			-34, 100, -33, 110, -35, 112, -37, 113, -36, 124,
			-27, 126, -28, 127, -29, 145, -46, 147, -38, 166,
			-42, 167, -43, 183, -53, 184, -54, 185
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 182, new State(-14));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 183, new State(-52));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 184, new State(-61));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 185, new State(-62));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 186, new State(-53));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 187, new State(-33));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 188, new State(-43));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 189, new State(-50));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 190, new State(new int[4] { 10, 128, 3, 146 }, new int[6] { -27, 191, -28, 127, -29, 145 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 191, new State(-46));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 192, new State(-47));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 193, new State(-48));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 194, new State(-49));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 195, new State(-11));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 196, new State(new int[2] { 26, 197 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 197, new State(new int[18]
		{
			8, 9, 9, 11, 16, 15, 17, 22, 18, 30,
			19, 35, 21, 196, 26, 201, 1, 204
		}, new int[20]
		{
			-1, 198, -2, 3, -50, 4, -3, 13, -12, 14,
			-13, 21, -14, 29, -20, 34, -15, 195, -4, 200
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 198, new State(new int[2] { 27, 199 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 199, new State(-25));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 200, new State(-3));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 201, new State(new int[18]
		{
			8, 9, 9, 11, 16, 15, 17, 22, 18, 30,
			19, 35, 21, 196, 26, 201, 1, 204
		}, new int[20]
		{
			-1, 202, -2, 3, -50, 4, -3, 13, -12, 14,
			-13, 21, -14, 29, -20, 34, -15, 195, -4, 200
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 202, new State(new int[2] { 27, 203 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 203, new State(-12));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 204, new State(-4));
		singletonRules = new Rule[123];
		singletonRules[1] = new Rule(-55, new int[2] { -1, 2 });
		singletonRules[2] = new Rule(-1, new int[1] { -2 });
		singletonRules[3] = new Rule(-1, new int[1] { -4 });
		singletonRules[4] = new Rule(-1, new int[1] { 1 });
		singletonRules[5] = new Rule(-2, new int[2] { -50, -3 });
		singletonRules[6] = new Rule(-2, new int[1] { -3 });
		singletonRules[7] = new Rule(-3, new int[1] { -12 });
		singletonRules[8] = new Rule(-3, new int[1] { -13 });
		singletonRules[9] = new Rule(-3, new int[1] { -14 });
		singletonRules[10] = new Rule(-3, new int[1] { -20 });
		singletonRules[11] = new Rule(-3, new int[1] { -15 });
		singletonRules[12] = new Rule(-4, new int[3] { 26, -1, 27 });
		singletonRules[13] = new Rule(-4, new int[4] { -50, 26, -1, 27 });
		singletonRules[14] = new Rule(-9, new int[2] { -50, -11 });
		singletonRules[15] = new Rule(-9, new int[1] { -11 });
		singletonRules[16] = new Rule(-11, new int[1] { -23 });
		singletonRules[17] = new Rule(-11, new int[1] { -32 });
		singletonRules[18] = new Rule(-11, new int[1] { -35 });
		singletonRules[19] = new Rule(-11, new int[1] { -27 });
		singletonRules[20] = new Rule(-11, new int[1] { -46 });
		singletonRules[21] = new Rule(-11, new int[1] { -38 });
		singletonRules[22] = new Rule(-12, new int[4] { 16, 26, -51, 27 });
		singletonRules[23] = new Rule(-13, new int[4] { 17, 26, -51, 27 });
		singletonRules[24] = new Rule(-14, new int[4] { 18, 26, -51, 27 });
		singletonRules[25] = new Rule(-15, new int[4] { 21, 26, -1, 27 });
		singletonRules[26] = new Rule(-16, new int[4] { 16, 26, -52, 27 });
		singletonRules[27] = new Rule(-17, new int[4] { 17, 26, -52, 27 });
		singletonRules[28] = new Rule(-18, new int[4] { 18, 26, -52, 27 });
		singletonRules[29] = new Rule(-19, new int[4] { 21, 26, -5, 27 });
		singletonRules[30] = new Rule(-5, new int[1] { -6 });
		singletonRules[31] = new Rule(-5, new int[1] { -8 });
		singletonRules[32] = new Rule(-5, new int[1] { -9 });
		singletonRules[33] = new Rule(-5, new int[1] { 1 });
		singletonRules[34] = new Rule(-6, new int[2] { -50, -7 });
		singletonRules[35] = new Rule(-6, new int[1] { -7 });
		singletonRules[36] = new Rule(-7, new int[1] { -16 });
		singletonRules[37] = new Rule(-7, new int[1] { -17 });
		singletonRules[38] = new Rule(-7, new int[1] { -18 });
		singletonRules[39] = new Rule(-7, new int[1] { -19 });
		singletonRules[40] = new Rule(-8, new int[3] { 26, -5, 27 });
		singletonRules[41] = new Rule(-8, new int[4] { -50, 26, -5, 27 });
		singletonRules[42] = new Rule(-20, new int[4] { 19, 26, -21, 27 });
		singletonRules[43] = new Rule(-21, new int[1] { -22 });
		singletonRules[44] = new Rule(-21, new int[3] { -21, 28, -44 });
		singletonRules[45] = new Rule(-21, new int[3] { -21, 28, -5 });
		singletonRules[46] = new Rule(-10, new int[2] { -50, -27 });
		singletonRules[47] = new Rule(-10, new int[1] { -27 });
		singletonRules[48] = new Rule(-10, new int[1] { 7 });
		singletonRules[49] = new Rule(-10, new int[1] { 20 });
		singletonRules[50] = new Rule(-22, new int[1] { -10 });
		singletonRules[51] = new Rule(-38, new int[1] { -42 });
		singletonRules[52] = new Rule(-38, new int[1] { -43 });
		singletonRules[53] = new Rule(-39, new int[1] { -40 });
		singletonRules[54] = new Rule(-39, new int[3] { -39, 28, -40 });
		singletonRules[55] = new Rule(-40, new int[3] { -54, 29, -41 });
		singletonRules[56] = new Rule(-40, new int[1] { -9 });
		singletonRules[57] = new Rule(-41, new int[1] { -53 });
		singletonRules[58] = new Rule(-41, new int[1] { -54 });
		singletonRules[59] = new Rule(-41, new int[1] { 3 });
		singletonRules[60] = new Rule(-42, new int[4] { 15, 26, -39, 27 });
		singletonRules[61] = new Rule(-43, new int[1] { -53 });
		singletonRules[62] = new Rule(-43, new int[1] { -54 });
		singletonRules[63] = new Rule(-44, new int[3] { -54, 29, -45 });
		singletonRules[64] = new Rule(-45, new int[1] { 3 });
		singletonRules[65] = new Rule(-32, new int[1] { -34 });
		singletonRules[66] = new Rule(-32, new int[1] { -33 });
		singletonRules[67] = new Rule(-33, new int[1] { 4 });
		singletonRules[68] = new Rule(-34, new int[4] { 11, 26, -56, 27 });
		singletonRules[69] = new Rule(-56, new int[1] { 4 });
		singletonRules[70] = new Rule(-56, new int[1] { 3 });
		singletonRules[71] = new Rule(-56, new int[1] { 24 });
		singletonRules[72] = new Rule(-56, new int[1] { 23 });
		singletonRules[73] = new Rule(-56, new int[1] { 8 });
		singletonRules[74] = new Rule(-35, new int[1] { -37 });
		singletonRules[75] = new Rule(-35, new int[1] { -36 });
		singletonRules[76] = new Rule(-36, new int[1] { 5 });
		singletonRules[77] = new Rule(-37, new int[4] { 12, 26, -57, 27 });
		singletonRules[78] = new Rule(-57, new int[1] { 5 });
		singletonRules[79] = new Rule(-57, new int[1] { 4 });
		singletonRules[80] = new Rule(-57, new int[1] { 3 });
		singletonRules[81] = new Rule(-57, new int[1] { 24 });
		singletonRules[82] = new Rule(-57, new int[1] { 23 });
		singletonRules[83] = new Rule(-57, new int[1] { 8 });
		singletonRules[84] = new Rule(-27, new int[1] { -28 });
		singletonRules[85] = new Rule(-27, new int[1] { -29 });
		singletonRules[86] = new Rule(-29, new int[1] { 3 });
		singletonRules[87] = new Rule(-28, new int[4] { 10, 26, -30, 27 });
		singletonRules[88] = new Rule(-30, new int[1] { 3 });
		singletonRules[89] = new Rule(-30, new int[1] { 24 });
		singletonRules[90] = new Rule(-30, new int[1] { 23 });
		singletonRules[91] = new Rule(-30, new int[1] { -53 });
		singletonRules[92] = new Rule(-30, new int[3] { -53, 28, -31 });
		singletonRules[93] = new Rule(-30, new int[3] { -31, 28, -53 });
		singletonRules[94] = new Rule(-31, new int[3] { -54, 29, -53 });
		singletonRules[95] = new Rule(-23, new int[1] { -24 });
		singletonRules[96] = new Rule(-23, new int[1] { -25 });
		singletonRules[97] = new Rule(-24, new int[4] { 13, 26, -26, 27 });
		singletonRules[98] = new Rule(-25, new int[1] { 6 });
		singletonRules[99] = new Rule(-26, new int[1] { -53 });
		singletonRules[100] = new Rule(-26, new int[1] { 24 });
		singletonRules[101] = new Rule(-26, new int[1] { 23 });
		singletonRules[102] = new Rule(-26, new int[1] { 6 });
		singletonRules[103] = new Rule(-46, new int[4] { 22, 26, -47, 27 });
		singletonRules[104] = new Rule(-47, new int[1] { -48 });
		singletonRules[105] = new Rule(-47, new int[3] { -47, 28, -48 });
		singletonRules[106] = new Rule(-48, new int[3] { -54, 29, -54 });
		singletonRules[107] = new Rule(-48, new int[3] { -54, 29, -53 });
		singletonRules[108] = new Rule(-48, new int[1] { -49 });
		singletonRules[109] = new Rule(-49, new int[1] { -23 });
		singletonRules[110] = new Rule(-49, new int[1] { -32 });
		singletonRules[111] = new Rule(-49, new int[1] { -35 });
		singletonRules[112] = new Rule(-49, new int[1] { -27 });
		singletonRules[113] = new Rule(-49, new int[1] { 24 });
		singletonRules[114] = new Rule(-49, new int[1] { 23 });
		singletonRules[115] = new Rule(-50, new int[2] { 8, 25 });
		singletonRules[116] = new Rule(-50, new int[2] { 9, 25 });
		singletonRules[117] = new Rule(-51, new int[3] { -1, 28, -1 });
		singletonRules[118] = new Rule(-51, new int[3] { -51, 28, -1 });
		singletonRules[119] = new Rule(-52, new int[3] { -5, 28, -5 });
		singletonRules[120] = new Rule(-52, new int[3] { -52, 28, -5 });
		singletonRules[121] = new Rule(-53, new int[1] { 8 });
		singletonRules[122] = new Rule(-54, new int[1] { 9 });
		singletonNonTerminals = new string[58]
		{
			"", "gql_expression", "operator_expression", "basic_operator_expression", "paren_expression", "filter_expression", "filter_operator_expression", "filter_basic_operator_expression", "filter_paren_expression", "token",
			"actor_token", "basic_token", "and", "andnot", "or", "not", "filter_and", "filter_andnot", "filter_or", "filter_not",
			"actor", "actor_params", "actor_param", "datetime_token", "explicit_datetime_token", "implicit_datetime_token", "datetime_arg", "int_token", "explicit_int_token", "implicit_int_token",
			"int_arg", "int_param", "float_token", "implicit_float_token", "explicit_float_token", "decimal_token", "implicit_decimal_token", "explicit_decimal_token", "string_token", "string_token_params",
			"string_token_param", "string_token_param_value", "explicit_string_token", "implicit_string_token", "token_param", "token_param_value", "range_token", "range_token_params", "range_token_param", "range_limit",
			"in_expression", "multiple_gql_params", "filter_multiple_gql_params", "quoted_string", "unquoted_string", "$accept", "float_arg", "decimal_arg"
		};
	}

	protected override void DoAction(int action)
	{
		switch (action)
		{
		case 2:
			result = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 3:
			result = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 5:
			value_stack.array[value_stack.top - 2].scopeValue.Expression = value_stack.array[value_stack.top - 1].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].scopeValue;
			break;
		case 12:
			yyval.nodeValue = value_stack.array[value_stack.top - 2].nodeValue;
			break;
		case 13:
			value_stack.array[value_stack.top - 4].scopeValue.Expression = value_stack.array[value_stack.top - 2].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 4].scopeValue;
			break;
		case 14:
			value_stack.array[value_stack.top - 2].scopeValue.Expression = value_stack.array[value_stack.top - 1].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].scopeValue;
			break;
		case 22:
			yyval.nodeValue = new AstAndNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 23:
			yyval.nodeValue = new AstAndNotNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 24:
			yyval.nodeValue = new AstOrNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 25:
			yyval.nodeValue = new AstNotNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue);
			break;
		case 26:
			yyval.nodeValue = new AstAndNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 27:
			yyval.nodeValue = new AstAndNotNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 28:
			yyval.nodeValue = new AstOrNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 29:
			yyval.nodeValue = new AstNotNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue);
			break;
		case 30:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 31:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 32:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 34:
			value_stack.array[value_stack.top - 2].scopeValue.Expression = value_stack.array[value_stack.top - 1].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].scopeValue;
			break;
		case 40:
			yyval.nodeValue = value_stack.array[value_stack.top - 2].nodeValue;
			break;
		case 41:
			value_stack.array[value_stack.top - 4].scopeValue.Expression = value_stack.array[value_stack.top - 2].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 4].scopeValue;
			break;
		case 42:
			yyval.nodeValue = new AstActorNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 43:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 44:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 45:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 46:
			value_stack.array[value_stack.top - 2].scopeValue.Expression = value_stack.array[value_stack.top - 1].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].scopeValue;
			break;
		case 48:
			yyval.nodeValue = new AstGuidNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 49:
			yyval.nodeValue = new AstMeNode(TokenPosition());
			break;
		case 53:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 54:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 55:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 57:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 58:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 59:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 60:
			yyval.nodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 61:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 62:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 63:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 64:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 67:
			yyval.nodeValue = new AstFloatNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 68:
			yyval.nodeValue = new AstFloatNode(TokenPosition(), value_stack.array[value_stack.top - 2].strValue);
			break;
		case 76:
			yyval.nodeValue = new AstDecimalNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 77:
			yyval.nodeValue = new AstDecimalNode(TokenPosition(), value_stack.array[value_stack.top - 2].strValue);
			break;
		case 86:
			yyval.nodeValue = AstIntegerOrStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 87:
			yyval.nodeValue = value_stack.array[value_stack.top - 2].nodeValue;
			break;
		case 88:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue));
			break;
		case 89:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, long.MinValue);
			break;
		case 90:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, long.MaxValue);
			break;
		case 91:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 92:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].parameterValue);
			break;
		case 93:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].stringNodeValue, value_stack.array[value_stack.top - 3].parameterValue);
			break;
		case 94:
			yyval.parameterValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 97:
			yyval.nodeValue = new AstDateTimeNode(TokenPosition(), value_stack.array[value_stack.top - 2].stringNodeValue);
			break;
		case 98:
			yyval.nodeValue = new AstDateTimeNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 99:
			yyval.stringNodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 100:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: false);
			break;
		case 101:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: false);
			break;
		case 102:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: false);
			break;
		case 103:
			yyval.nodeValue = new AstRangeNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 104:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 105:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 106:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 107:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 113:
			yyval.nodeValue = new AstRangeMinNode(TokenPosition());
			break;
		case 114:
			yyval.nodeValue = new AstRangeMaxNode(TokenPosition());
			break;
		case 115:
			yyval.scopeValue = new AstScopeNode(TokenPosition(), value_stack.array[value_stack.top - 2].strValue);
			break;
		case 116:
			yyval.scopeValue = new AstScopeNode(TokenPosition(), value_stack.array[value_stack.top - 2].strValue);
			break;
		case 117:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 3].nodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 118:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 119:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 3].nodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 120:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 121:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: true);
			break;
		case 122:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: false);
			break;
		case 4:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 33:
		case 35:
		case 36:
		case 37:
		case 38:
		case 39:
		case 47:
		case 50:
		case 51:
		case 52:
		case 56:
		case 65:
		case 66:
		case 69:
		case 70:
		case 71:
		case 72:
		case 73:
		case 74:
		case 75:
		case 78:
		case 79:
		case 80:
		case 81:
		case 82:
		case 83:
		case 84:
		case 85:
		case 95:
		case 96:
		case 108:
		case 109:
		case 110:
		case 111:
		case 112:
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
