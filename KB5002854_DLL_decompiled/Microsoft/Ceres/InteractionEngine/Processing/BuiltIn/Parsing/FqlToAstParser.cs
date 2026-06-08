using System.Globalization;
using Babel.ParserGenerator;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

public class FqlToAstParser : ShiftReduceParser<ValueType, LexLocation>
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

	static FqlToAstParser()
	{
		singletonErrToken = 1;
		singletonEofToken = 2;
		singletonStates = new State[269];
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 0, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[82]
		{
			-1, 1, -2, 3, -68, 4, -3, 13, -7, 14,
			-8, 21, -9, 29, -10, 34, -11, 39, -12, 44,
			-15, 52, -23, 69, -26, 80, -19, 91, -29, 96,
			-38, 221, -32, 226, -35, 236, -20, 246, -4, 259,
			-5, 263, -6, 193, -39, 120, -40, 121, -41, 130,
			-48, 132, -50, 133, -49, 143, -51, 145, -53, 146,
			-52, 157, -43, 159, -44, 160, -45, 177, -60, 179,
			-64, 194, -54, 213, -55, 104, -56, 214, -70, 215,
			-71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 1, new State(new int[2] { 2, 2 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 2, new State(-1));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 3, new State(-2));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 4, new State(new int[58]
		{
			34, 6, 14, 15, 15, 22, 16, 30, 17, 35,
			18, 40, 19, 45, 20, 53, 21, 70, 22, 81,
			23, 92, 25, 97, 28, 222, 26, 227, 27, 237,
			24, 247, 12, 122, 6, 131, 10, 134, 4, 144,
			11, 147, 5, 158, 9, 161, 3, 178, 29, 180,
			30, 195, 13, 105, 7, 65, 8, 63
		}, new int[72]
		{
			-3, 5, -6, 119, -7, 14, -8, 21, -9, 29,
			-10, 34, -11, 39, -12, 44, -15, 52, -23, 69,
			-26, 80, -19, 91, -29, 96, -38, 221, -32, 226,
			-35, 236, -20, 246, -39, 120, -40, 121, -41, 130,
			-48, 132, -50, 133, -49, 143, -51, 145, -53, 146,
			-52, 157, -43, 159, -44, 160, -45, 177, -60, 179,
			-64, 194, -54, 213, -55, 104, -56, 214, -70, 215,
			-71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 5, new State(-6));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 6, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[82]
		{
			-1, 7, -2, 3, -68, 4, -3, 13, -7, 14,
			-8, 21, -9, 29, -10, 34, -11, 39, -12, 44,
			-15, 52, -23, 69, -26, 80, -19, 91, -29, 96,
			-38, 221, -32, 226, -35, 236, -20, 246, -4, 259,
			-5, 263, -6, 193, -39, 120, -40, 121, -41, 130,
			-48, 132, -50, 133, -49, 143, -51, 145, -53, 146,
			-52, 157, -43, 159, -44, 160, -45, 177, -60, 179,
			-64, 194, -54, 213, -55, 104, -56, 214, -70, 215,
			-71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 7, new State(new int[2] { 35, 8 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 8, new State(-24));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 9, new State(new int[8] { 33, 10, 2, -157, 35, -157, 36, -157 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 10, new State(-153));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 11, new State(new int[10] { 33, 12, 2, -158, 35, -158, 36, -158, 37, -158 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 12, new State(-154));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 13, new State(-7));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 14, new State(-8));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 15, new State(new int[2] { 34, 16 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 16, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[84]
		{
			-69, 17, -1, 26, -2, 3, -68, 4, -3, 13,
			-7, 14, -8, 21, -9, 29, -10, 34, -11, 39,
			-12, 44, -15, 52, -23, 69, -26, 80, -19, 91,
			-29, 96, -38, 221, -32, 226, -35, 236, -20, 246,
			-4, 259, -5, 263, -6, 193, -39, 120, -40, 121,
			-41, 130, -48, 132, -50, 133, -49, 143, -51, 145,
			-53, 146, -52, 157, -43, 159, -44, 160, -45, 177,
			-60, 179, -64, 194, -54, 213, -55, 104, -56, 214,
			-70, 215, -71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 17, new State(new int[4] { 35, 18, 36, 19 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 18, new State(-34));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 19, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[82]
		{
			-1, 20, -2, 3, -68, 4, -3, 13, -7, 14,
			-8, 21, -9, 29, -10, 34, -11, 39, -12, 44,
			-15, 52, -23, 69, -26, 80, -19, 91, -29, 96,
			-38, 221, -32, 226, -35, 236, -20, 246, -4, 259,
			-5, 263, -6, 193, -39, 120, -40, 121, -41, 130,
			-48, 132, -50, 133, -49, 143, -51, 145, -53, 146,
			-52, 157, -43, 159, -44, 160, -45, 177, -60, 179,
			-64, 194, -54, 213, -55, 104, -56, 214, -70, 215,
			-71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 20, new State(-156));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 21, new State(-9));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 22, new State(new int[2] { 34, 23 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 23, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[84]
		{
			-69, 24, -1, 26, -2, 3, -68, 4, -3, 13,
			-7, 14, -8, 21, -9, 29, -10, 34, -11, 39,
			-12, 44, -15, 52, -23, 69, -26, 80, -19, 91,
			-29, 96, -38, 221, -32, 226, -35, 236, -20, 246,
			-4, 259, -5, 263, -6, 193, -39, 120, -40, 121,
			-41, 130, -48, 132, -50, 133, -49, 143, -51, 145,
			-53, 146, -52, 157, -43, 159, -44, 160, -45, 177,
			-60, 179, -64, 194, -54, 213, -55, 104, -56, 214,
			-70, 215, -71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 24, new State(new int[4] { 35, 25, 36, 19 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 25, new State(-35));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 26, new State(new int[2] { 36, 27 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 27, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[82]
		{
			-1, 28, -2, 3, -68, 4, -3, 13, -7, 14,
			-8, 21, -9, 29, -10, 34, -11, 39, -12, 44,
			-15, 52, -23, 69, -26, 80, -19, 91, -29, 96,
			-38, 221, -32, 226, -35, 236, -20, 246, -4, 259,
			-5, 263, -6, 193, -39, 120, -40, 121, -41, 130,
			-48, 132, -50, 133, -49, 143, -51, 145, -53, 146,
			-52, 157, -43, 159, -44, 160, -45, 177, -60, 179,
			-64, 194, -54, 213, -55, 104, -56, 214, -70, 215,
			-71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 28, new State(-155));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 29, new State(-10));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 30, new State(new int[2] { 34, 31 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 31, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[84]
		{
			-69, 32, -1, 26, -2, 3, -68, 4, -3, 13,
			-7, 14, -8, 21, -9, 29, -10, 34, -11, 39,
			-12, 44, -15, 52, -23, 69, -26, 80, -19, 91,
			-29, 96, -38, 221, -32, 226, -35, 236, -20, 246,
			-4, 259, -5, 263, -6, 193, -39, 120, -40, 121,
			-41, 130, -48, 132, -50, 133, -49, 143, -51, 145,
			-53, 146, -52, 157, -43, 159, -44, 160, -45, 177,
			-60, 179, -64, 194, -54, 213, -55, 104, -56, 214,
			-70, 215, -71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 32, new State(new int[4] { 35, 33, 36, 19 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 33, new State(-36));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 34, new State(-11));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 35, new State(new int[2] { 34, 36 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 36, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[84]
		{
			-69, 37, -1, 26, -2, 3, -68, 4, -3, 13,
			-7, 14, -8, 21, -9, 29, -10, 34, -11, 39,
			-12, 44, -15, 52, -23, 69, -26, 80, -19, 91,
			-29, 96, -38, 221, -32, 226, -35, 236, -20, 246,
			-4, 259, -5, 263, -6, 193, -39, 120, -40, 121,
			-41, 130, -48, 132, -50, 133, -49, 143, -51, 145,
			-53, 146, -52, 157, -43, 159, -44, 160, -45, 177,
			-60, 179, -64, 194, -54, 213, -55, 104, -56, 214,
			-70, 215, -71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 37, new State(new int[4] { 35, 38, 36, 19 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 38, new State(-37));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 39, new State(-12));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 40, new State(new int[2] { 34, 41 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 41, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[84]
		{
			-69, 42, -1, 26, -2, 3, -68, 4, -3, 13,
			-7, 14, -8, 21, -9, 29, -10, 34, -11, 39,
			-12, 44, -15, 52, -23, 69, -26, 80, -19, 91,
			-29, 96, -38, 221, -32, 226, -35, 236, -20, 246,
			-4, 259, -5, 263, -6, 193, -39, 120, -40, 121,
			-41, 130, -48, 132, -50, 133, -49, 143, -51, 145,
			-53, 146, -52, 157, -43, 159, -44, 160, -45, 177,
			-60, 179, -64, 194, -54, 213, -55, 104, -56, 214,
			-70, 215, -71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 42, new State(new int[4] { 35, 43, 36, 19 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 43, new State(-38));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 44, new State(-13));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 45, new State(new int[2] { 34, 46 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 46, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[86]
		{
			-13, 47, -14, 268, -1, 51, -2, 3, -68, 4,
			-3, 13, -7, 14, -8, 21, -9, 29, -10, 34,
			-11, 39, -12, 44, -15, 52, -23, 69, -26, 80,
			-19, 91, -29, 96, -38, 221, -32, 226, -35, 236,
			-20, 246, -4, 259, -5, 263, -6, 193, -39, 120,
			-40, 121, -41, 130, -48, 132, -50, 133, -49, 143,
			-51, 145, -53, 146, -52, 157, -43, 159, -44, 160,
			-45, 177, -60, 179, -64, 194, -54, 213, -55, 104,
			-56, 214, -70, 215, -71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 47, new State(new int[4] { 35, 48, 36, 49 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 48, new State(-39));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 49, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[84]
		{
			-14, 50, -1, 51, -2, 3, -68, 4, -3, 13,
			-7, 14, -8, 21, -9, 29, -10, 34, -11, 39,
			-12, 44, -15, 52, -23, 69, -26, 80, -19, 91,
			-29, 96, -38, 221, -32, 226, -35, 236, -20, 246,
			-4, 259, -5, 263, -6, 193, -39, 120, -40, 121,
			-41, 130, -48, 132, -50, 133, -49, 143, -51, 145,
			-53, 146, -52, 157, -43, 159, -44, 160, -45, 177,
			-60, 179, -64, 194, -54, 213, -55, 104, -56, 214,
			-70, 215, -71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 50, new State(-41));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 51, new State(-42));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 52, new State(-14));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 53, new State(new int[2] { 34, 54 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 54, new State(new int[60]
		{
			8, 11, 7, 9, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[86]
		{
			-16, 55, -17, 267, -71, 59, -1, 68, -2, 3,
			-68, 4, -3, 13, -7, 14, -8, 21, -9, 29,
			-10, 34, -11, 39, -12, 44, -15, 52, -23, 69,
			-26, 80, -19, 91, -29, 96, -38, 221, -32, 226,
			-35, 236, -20, 246, -4, 259, -5, 263, -6, 193,
			-39, 120, -40, 121, -41, 130, -48, 132, -50, 133,
			-49, 143, -51, 145, -53, 146, -52, 157, -43, 159,
			-44, 160, -45, 177, -60, 179, -64, 194, -54, 213,
			-55, 104, -56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 55, new State(new int[4] { 35, 56, 36, 57 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 56, new State(-43));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 57, new State(new int[60]
		{
			8, 11, 7, 9, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[84]
		{
			-17, 58, -71, 59, -1, 68, -2, 3, -68, 4,
			-3, 13, -7, 14, -8, 21, -9, 29, -10, 34,
			-11, 39, -12, 44, -15, 52, -23, 69, -26, 80,
			-19, 91, -29, 96, -38, 221, -32, 226, -35, 236,
			-20, 246, -4, 259, -5, 263, -6, 193, -39, 120,
			-40, 121, -41, 130, -48, 132, -50, 133, -49, 143,
			-51, 145, -53, 146, -52, 157, -43, 159, -44, 160,
			-45, 177, -60, 179, -64, 194, -54, 213, -55, 104,
			-56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 58, new State(-45));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 59, new State(new int[6] { 37, 60, 35, -95, 36, -95 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 60, new State(new int[8] { 8, 63, 7, 65, 3, 66, 4, 67 }, new int[6] { -18, 61, -71, 62, -70, 64 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 61, new State(-46));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 62, new State(-48));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 63, new State(-158));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 64, new State(-49));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 65, new State(-157));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 66, new State(-50));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 67, new State(-51));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 68, new State(-47));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 69, new State(-15));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 70, new State(new int[2] { 34, 71 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 71, new State(new int[60]
		{
			8, 11, 7, 9, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[86]
		{
			-24, 72, -25, 266, -71, 76, -1, 79, -2, 3,
			-68, 4, -3, 13, -7, 14, -8, 21, -9, 29,
			-10, 34, -11, 39, -12, 44, -15, 52, -23, 69,
			-26, 80, -19, 91, -29, 96, -38, 221, -32, 226,
			-35, 236, -20, 246, -4, 259, -5, 263, -6, 193,
			-39, 120, -40, 121, -41, 130, -48, 132, -50, 133,
			-49, 143, -51, 145, -53, 146, -52, 157, -43, 159,
			-44, 160, -45, 177, -60, 179, -64, 194, -54, 213,
			-55, 104, -56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 72, new State(new int[4] { 35, 73, 36, 74 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 73, new State(-52));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 74, new State(new int[60]
		{
			8, 11, 7, 9, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[84]
		{
			-25, 75, -71, 76, -1, 79, -2, 3, -68, 4,
			-3, 13, -7, 14, -8, 21, -9, 29, -10, 34,
			-11, 39, -12, 44, -15, 52, -23, 69, -26, 80,
			-19, 91, -29, 96, -38, 221, -32, 226, -35, 236,
			-20, 246, -4, 259, -5, 263, -6, 193, -39, 120,
			-40, 121, -41, 130, -48, 132, -50, 133, -49, 143,
			-51, 145, -53, 146, -52, 157, -43, 159, -44, 160,
			-45, 177, -60, 179, -64, 194, -54, 213, -55, 104,
			-56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 75, new State(-54));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 76, new State(new int[6] { 37, 77, 35, -95, 36, -95 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 77, new State(new int[2] { 3, 78 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 78, new State(-55));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 79, new State(-56));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 80, new State(-16));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 81, new State(new int[2] { 34, 82 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 82, new State(new int[60]
		{
			8, 11, 7, 9, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[86]
		{
			-27, 83, -28, 265, -71, 87, -1, 90, -2, 3,
			-68, 4, -3, 13, -7, 14, -8, 21, -9, 29,
			-10, 34, -11, 39, -12, 44, -15, 52, -23, 69,
			-26, 80, -19, 91, -29, 96, -38, 221, -32, 226,
			-35, 236, -20, 246, -4, 259, -5, 263, -6, 193,
			-39, 120, -40, 121, -41, 130, -48, 132, -50, 133,
			-49, 143, -51, 145, -53, 146, -52, 157, -43, 159,
			-44, 160, -45, 177, -60, 179, -64, 194, -54, 213,
			-55, 104, -56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 83, new State(new int[4] { 35, 84, 36, 85 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 84, new State(-57));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 85, new State(new int[60]
		{
			8, 11, 7, 9, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[84]
		{
			-28, 86, -71, 87, -1, 90, -2, 3, -68, 4,
			-3, 13, -7, 14, -8, 21, -9, 29, -10, 34,
			-11, 39, -12, 44, -15, 52, -23, 69, -26, 80,
			-19, 91, -29, 96, -38, 221, -32, 226, -35, 236,
			-20, 246, -4, 259, -5, 263, -6, 193, -39, 120,
			-40, 121, -41, 130, -48, 132, -50, 133, -49, 143,
			-51, 145, -53, 146, -52, 157, -43, 159, -44, 160,
			-45, 177, -60, 179, -64, 194, -54, 213, -55, 104,
			-56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 86, new State(-59));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 87, new State(new int[6] { 37, 88, 35, -95, 36, -95 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 88, new State(new int[2] { 3, 89 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 89, new State(-60));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 90, new State(-61));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 91, new State(-17));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 92, new State(new int[2] { 34, 93 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 93, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[82]
		{
			-1, 94, -2, 3, -68, 4, -3, 13, -7, 14,
			-8, 21, -9, 29, -10, 34, -11, 39, -12, 44,
			-15, 52, -23, 69, -26, 80, -19, 91, -29, 96,
			-38, 221, -32, 226, -35, 236, -20, 246, -4, 259,
			-5, 263, -6, 193, -39, 120, -40, 121, -41, 130,
			-48, 132, -50, 133, -49, 143, -51, 145, -53, 146,
			-52, 157, -43, 159, -44, 160, -45, 177, -60, 179,
			-64, 194, -54, 213, -55, 104, -56, 214, -70, 215,
			-71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 94, new State(new int[2] { 35, 95 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 95, new State(-62));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 96, new State(-18));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 97, new State(new int[2] { 34, 98 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 98, new State(new int[8] { 7, 9, 8, 11, 13, 105, 29, 180 }, new int[18]
		{
			-30, 99, -68, 101, -31, 220, -54, 103, -55, 104,
			-56, 214, -70, 215, -71, 217, -60, 219
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 99, new State(new int[2] { 35, 100 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 100, new State(-67));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 101, new State(new int[8] { 13, 105, 7, 65, 8, 63, 29, 180 }, new int[14]
		{
			-31, 102, -54, 103, -55, 104, -56, 214, -70, 215,
			-71, 217, -60, 219
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 102, new State(-68));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 103, new State(-70));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 104, new State(-91));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 105, new State(new int[2] { 34, 106 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 106, new State(new int[26]
		{
			8, 11, 7, 9, 12, 122, 6, 131, 10, 134,
			4, 144, 11, 147, 5, 158, 9, 161, 3, 178,
			29, 180, 30, 195, 13, 105
		}, new int[48]
		{
			-57, 107, -58, 218, -71, 111, -5, 117, -68, 118,
			-6, 193, -39, 120, -40, 121, -41, 130, -48, 132,
			-50, 133, -49, 143, -51, 145, -53, 146, -52, 157,
			-43, 159, -44, 160, -45, 177, -60, 179, -64, 194,
			-54, 213, -55, 104, -56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 107, new State(new int[4] { 35, 108, 36, 109 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 108, new State(-93));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 109, new State(new int[26]
		{
			8, 11, 7, 9, 12, 122, 6, 131, 10, 134,
			4, 144, 11, 147, 5, 158, 9, 161, 3, 178,
			29, 180, 30, 195, 13, 105
		}, new int[46]
		{
			-58, 110, -71, 111, -5, 117, -68, 118, -6, 193,
			-39, 120, -40, 121, -41, 130, -48, 132, -50, 133,
			-49, 143, -51, 145, -53, 146, -52, 157, -43, 159,
			-44, 160, -45, 177, -60, 179, -64, 194, -54, 213,
			-55, 104, -56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 110, new State(-97));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 111, new State(new int[6] { 37, 112, 35, -95, 36, -95 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 112, new State(new int[6] { 7, 65, 8, 63, 3, 116 }, new int[6] { -59, 113, -70, 114, -71, 115 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 113, new State(-98));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 114, new State(-100));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 115, new State(-101));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 116, new State(-102));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 117, new State(-99));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 118, new State(new int[26]
		{
			12, 122, 6, 131, 10, 134, 4, 144, 11, 147,
			5, 158, 9, 161, 3, 178, 29, 180, 30, 195,
			13, 105, 7, 65, 8, 63
		}, new int[40]
		{
			-6, 119, -39, 120, -40, 121, -41, 130, -48, 132,
			-50, 133, -49, 143, -51, 145, -53, 146, -52, 157,
			-43, 159, -44, 160, -45, 177, -60, 179, -64, 194,
			-54, 213, -55, 104, -56, 214, -70, 215, -71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 119, new State(-25));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 120, new State(-27));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 121, new State(-133));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 122, new State(new int[2] { 34, 123 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 123, new State(new int[8] { 7, 65, 32, 127, 31, 128, 6, 129 }, new int[4] { -42, 124, -70, 126 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 124, new State(new int[2] { 35, 125 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 125, new State(-135));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 126, new State(-137));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 127, new State(-138));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 128, new State(-139));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 129, new State(-140));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 130, new State(-134));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 131, new State(-136));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 132, new State(-28));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 133, new State(-103));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 134, new State(new int[2] { 34, 135 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 135, new State(new int[10] { 4, 138, 3, 139, 32, 140, 31, 141, 7, 142 }, new int[2] { -73, 136 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 136, new State(new int[2] { 35, 137 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 137, new State(-106));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 138, new State(-107));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 139, new State(-108));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 140, new State(-109));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 141, new State(-110));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 142, new State(-111));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 143, new State(-104));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 144, new State(-105));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 145, new State(-29));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 146, new State(-112));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 147, new State(new int[2] { 34, 148 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 148, new State(new int[12]
		{
			5, 151, 4, 152, 3, 153, 32, 154, 31, 155,
			7, 156
		}, new int[2] { -74, 149 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 149, new State(new int[2] { 35, 150 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 150, new State(-115));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 151, new State(-116));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 152, new State(-117));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 153, new State(-118));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 154, new State(-119));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 155, new State(-120));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 156, new State(-121));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 157, new State(-113));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 158, new State(-114));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 159, new State(-30));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 160, new State(-122));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 161, new State(new int[2] { 34, 162 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 162, new State(new int[10] { 3, 165, 32, 166, 31, 167, 7, 65, 8, 63 }, new int[8] { -46, 163, -70, 168, -47, 174, -71, 171 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 163, new State(new int[2] { 35, 164 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 164, new State(-125));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 165, new State(-126));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 166, new State(-127));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 167, new State(-128));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 168, new State(new int[4] { 36, 169, 35, -129 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 169, new State(new int[2] { 8, 63 }, new int[4] { -47, 170, -71, 171 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 170, new State(-130));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 171, new State(new int[2] { 37, 172 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 172, new State(new int[2] { 7, 65 }, new int[2] { -70, 173 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 173, new State(-132));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 174, new State(new int[2] { 36, 175 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 175, new State(new int[2] { 7, 65 }, new int[2] { -70, 176 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 176, new State(-131));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 177, new State(-123));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 178, new State(-124));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 179, new State(-31));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 180, new State(new int[2] { 34, 181 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 181, new State(new int[26]
		{
			8, 11, 7, 9, 12, 122, 6, 131, 10, 134,
			4, 144, 11, 147, 5, 158, 9, 161, 3, 178,
			29, 180, 30, 195, 13, 105
		}, new int[48]
		{
			-61, 182, -62, 216, -71, 186, -5, 192, -68, 118,
			-6, 193, -39, 120, -40, 121, -41, 130, -48, 132,
			-50, 133, -49, 143, -51, 145, -53, 146, -52, 157,
			-43, 159, -44, 160, -45, 177, -60, 179, -64, 194,
			-54, 213, -55, 104, -56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 182, new State(new int[4] { 35, 183, 36, 184 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 183, new State(-83));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 184, new State(new int[26]
		{
			8, 11, 7, 9, 12, 122, 6, 131, 10, 134,
			4, 144, 11, 147, 5, 158, 9, 161, 3, 178,
			29, 180, 30, 195, 13, 105
		}, new int[46]
		{
			-62, 185, -71, 186, -5, 192, -68, 118, -6, 193,
			-39, 120, -40, 121, -41, 130, -48, 132, -50, 133,
			-49, 143, -51, 145, -53, 146, -52, 157, -43, 159,
			-44, 160, -45, 177, -60, 179, -64, 194, -54, 213,
			-55, 104, -56, 214, -70, 215
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 185, new State(-85));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 186, new State(new int[6] { 37, 187, 35, -95, 36, -95 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 187, new State(new int[6] { 7, 65, 8, 63, 3, 191 }, new int[6] { -63, 188, -70, 189, -71, 190 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 188, new State(-86));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 189, new State(-88));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 190, new State(-89));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 191, new State(-90));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 192, new State(-87));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 193, new State(-26));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 194, new State(-32));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 195, new State(new int[2] { 34, 196 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 196, new State(new int[22]
		{
			8, 63, 12, 122, 6, 131, 10, 134, 4, 144,
			11, 147, 5, 158, 9, 161, 3, 178, 32, 210,
			31, 211
		}, new int[32]
		{
			-65, 197, -66, 212, -71, 201, -67, 205, -39, 206,
			-40, 121, -41, 130, -48, 207, -50, 133, -49, 143,
			-51, 208, -53, 146, -52, 157, -43, 209, -44, 160,
			-45, 177
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 197, new State(new int[4] { 35, 198, 36, 199 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 198, new State(-141));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 199, new State(new int[22]
		{
			8, 63, 12, 122, 6, 131, 10, 134, 4, 144,
			11, 147, 5, 158, 9, 161, 3, 178, 32, 210,
			31, 211
		}, new int[30]
		{
			-66, 200, -71, 201, -67, 205, -39, 206, -40, 121,
			-41, 130, -48, 207, -50, 133, -49, 143, -51, 208,
			-53, 146, -52, 157, -43, 209, -44, 160, -45, 177
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 200, new State(-143));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 201, new State(new int[2] { 37, 202 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 202, new State(new int[4] { 8, 63, 7, 65 }, new int[4] { -71, 203, -70, 204 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 203, new State(-144));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 204, new State(-145));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 205, new State(-146));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 206, new State(-147));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 207, new State(-148));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 208, new State(-149));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 209, new State(-150));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 210, new State(-151));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 211, new State(-152));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 212, new State(-142));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 213, new State(-33));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 214, new State(-92));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 215, new State(-94));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 216, new State(-84));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 217, new State(-95));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 218, new State(-96));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 219, new State(-71));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 220, new State(-69));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 221, new State(-19));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 222, new State(new int[2] { 34, 223 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 223, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[82]
		{
			-1, 224, -2, 3, -68, 4, -3, 13, -7, 14,
			-8, 21, -9, 29, -10, 34, -11, 39, -12, 44,
			-15, 52, -23, 69, -26, 80, -19, 91, -29, 96,
			-38, 221, -32, 226, -35, 236, -20, 246, -4, 259,
			-5, 263, -6, 193, -39, 120, -40, 121, -41, 130,
			-48, 132, -50, 133, -49, 143, -51, 145, -53, 146,
			-52, 157, -43, 159, -44, 160, -45, 177, -60, 179,
			-64, 194, -54, 213, -55, 104, -56, 214, -70, 215,
			-71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 224, new State(new int[2] { 35, 225 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 225, new State(-82));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 226, new State(-20));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 227, new State(new int[2] { 34, 228 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 228, new State(new int[8] { 7, 9, 8, 11, 13, 105, 29, 180 }, new int[18]
		{
			-34, 229, -68, 231, -33, 235, -54, 233, -55, 104,
			-56, 214, -70, 215, -71, 217, -60, 234
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 229, new State(new int[2] { 35, 230 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 230, new State(-72));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 231, new State(new int[8] { 13, 105, 7, 65, 8, 63, 29, 180 }, new int[14]
		{
			-33, 232, -54, 233, -55, 104, -56, 214, -70, 215,
			-71, 217, -60, 234
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 232, new State(-73));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 233, new State(-75));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 234, new State(-76));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 235, new State(-74));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 236, new State(-21));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 237, new State(new int[2] { 34, 238 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 238, new State(new int[8] { 7, 9, 8, 11, 13, 105, 29, 180 }, new int[18]
		{
			-36, 239, -68, 241, -37, 245, -54, 243, -55, 104,
			-56, 214, -70, 215, -71, 217, -60, 244
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 239, new State(new int[2] { 35, 240 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 240, new State(-77));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 241, new State(new int[8] { 13, 105, 7, 65, 8, 63, 29, 180 }, new int[14]
		{
			-37, 242, -54, 243, -55, 104, -56, 214, -70, 215,
			-71, 217, -60, 244
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 242, new State(-78));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 243, new State(-80));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 244, new State(-81));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 245, new State(-79));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 246, new State(-22));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 247, new State(new int[2] { 34, 248 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 248, new State(new int[26]
		{
			7, 9, 8, 11, 12, 122, 6, 131, 10, 134,
			4, 144, 11, 147, 5, 158, 9, 161, 3, 178,
			29, 180, 30, 195, 13, 105
		}, new int[44]
		{
			-5, 249, -68, 118, -6, 193, -39, 120, -40, 121,
			-41, 130, -48, 132, -50, 133, -49, 143, -51, 145,
			-53, 146, -52, 157, -43, 159, -44, 160, -45, 177,
			-60, 179, -64, 194, -54, 213, -55, 104, -56, 214,
			-70, 215, -71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 249, new State(new int[2] { 36, 257 }, new int[2] { -21, 250 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 250, new State(new int[4] { 35, 251, 36, 252 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 251, new State(-63));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 252, new State(new int[2] { 8, 63 }, new int[4] { -22, 253, -71, 254 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 253, new State(-65));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 254, new State(new int[2] { 37, 255 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 255, new State(new int[2] { 3, 256 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 256, new State(-66));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 257, new State(new int[2] { 8, 63 }, new int[4] { -22, 258, -71, 254 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 258, new State(-64));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 259, new State(-3));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 260, new State(new int[60]
		{
			7, 9, 8, 11, 14, 15, 15, 22, 16, 30,
			17, 35, 18, 40, 19, 45, 20, 53, 21, 70,
			22, 81, 23, 92, 25, 97, 28, 222, 26, 227,
			27, 237, 24, 247, 34, 260, 12, 122, 6, 131,
			10, 134, 4, 144, 11, 147, 5, 158, 9, 161,
			3, 178, 29, 180, 30, 195, 13, 105, 1, 264
		}, new int[82]
		{
			-1, 261, -2, 3, -68, 4, -3, 13, -7, 14,
			-8, 21, -9, 29, -10, 34, -11, 39, -12, 44,
			-15, 52, -23, 69, -26, 80, -19, 91, -29, 96,
			-38, 221, -32, 226, -35, 236, -20, 246, -4, 259,
			-5, 263, -6, 193, -39, 120, -40, 121, -41, 130,
			-48, 132, -50, 133, -49, 143, -51, 145, -53, 146,
			-52, 157, -43, 159, -44, 160, -45, 177, -60, 179,
			-64, 194, -54, 213, -55, 104, -56, 214, -70, 215,
			-71, 217
		}));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 261, new State(new int[2] { 35, 262 }));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 262, new State(-23));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 263, new State(-4));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 264, new State(-5));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 265, new State(-58));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 266, new State(-53));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 267, new State(-44));
		ShiftReduceParser<ValueType, LexLocation>.AddState(singletonStates, 268, new State(-40));
		singletonRules = new Rule[159];
		singletonRules[1] = new Rule(-72, new int[2] { -1, 2 });
		singletonRules[2] = new Rule(-1, new int[1] { -2 });
		singletonRules[3] = new Rule(-1, new int[1] { -4 });
		singletonRules[4] = new Rule(-1, new int[1] { -5 });
		singletonRules[5] = new Rule(-1, new int[1] { 1 });
		singletonRules[6] = new Rule(-2, new int[2] { -68, -3 });
		singletonRules[7] = new Rule(-2, new int[1] { -3 });
		singletonRules[8] = new Rule(-3, new int[1] { -7 });
		singletonRules[9] = new Rule(-3, new int[1] { -8 });
		singletonRules[10] = new Rule(-3, new int[1] { -9 });
		singletonRules[11] = new Rule(-3, new int[1] { -10 });
		singletonRules[12] = new Rule(-3, new int[1] { -11 });
		singletonRules[13] = new Rule(-3, new int[1] { -12 });
		singletonRules[14] = new Rule(-3, new int[1] { -15 });
		singletonRules[15] = new Rule(-3, new int[1] { -23 });
		singletonRules[16] = new Rule(-3, new int[1] { -26 });
		singletonRules[17] = new Rule(-3, new int[1] { -19 });
		singletonRules[18] = new Rule(-3, new int[1] { -29 });
		singletonRules[19] = new Rule(-3, new int[1] { -38 });
		singletonRules[20] = new Rule(-3, new int[1] { -32 });
		singletonRules[21] = new Rule(-3, new int[1] { -35 });
		singletonRules[22] = new Rule(-3, new int[1] { -20 });
		singletonRules[23] = new Rule(-4, new int[3] { 34, -1, 35 });
		singletonRules[24] = new Rule(-4, new int[4] { -68, 34, -1, 35 });
		singletonRules[25] = new Rule(-5, new int[2] { -68, -6 });
		singletonRules[26] = new Rule(-5, new int[1] { -6 });
		singletonRules[27] = new Rule(-6, new int[1] { -39 });
		singletonRules[28] = new Rule(-6, new int[1] { -48 });
		singletonRules[29] = new Rule(-6, new int[1] { -51 });
		singletonRules[30] = new Rule(-6, new int[1] { -43 });
		singletonRules[31] = new Rule(-6, new int[1] { -60 });
		singletonRules[32] = new Rule(-6, new int[1] { -64 });
		singletonRules[33] = new Rule(-6, new int[1] { -54 });
		singletonRules[34] = new Rule(-7, new int[4] { 14, 34, -69, 35 });
		singletonRules[35] = new Rule(-8, new int[4] { 15, 34, -69, 35 });
		singletonRules[36] = new Rule(-9, new int[4] { 16, 34, -69, 35 });
		singletonRules[37] = new Rule(-10, new int[4] { 17, 34, -69, 35 });
		singletonRules[38] = new Rule(-11, new int[4] { 18, 34, -69, 35 });
		singletonRules[39] = new Rule(-12, new int[4] { 19, 34, -13, 35 });
		singletonRules[40] = new Rule(-13, new int[1] { -14 });
		singletonRules[41] = new Rule(-13, new int[3] { -13, 36, -14 });
		singletonRules[42] = new Rule(-14, new int[1] { -1 });
		singletonRules[43] = new Rule(-15, new int[4] { 20, 34, -16, 35 });
		singletonRules[44] = new Rule(-16, new int[1] { -17 });
		singletonRules[45] = new Rule(-16, new int[3] { -16, 36, -17 });
		singletonRules[46] = new Rule(-17, new int[3] { -71, 37, -18 });
		singletonRules[47] = new Rule(-17, new int[1] { -1 });
		singletonRules[48] = new Rule(-18, new int[1] { -71 });
		singletonRules[49] = new Rule(-18, new int[1] { -70 });
		singletonRules[50] = new Rule(-18, new int[1] { 3 });
		singletonRules[51] = new Rule(-18, new int[1] { 4 });
		singletonRules[52] = new Rule(-23, new int[4] { 21, 34, -24, 35 });
		singletonRules[53] = new Rule(-24, new int[1] { -25 });
		singletonRules[54] = new Rule(-24, new int[3] { -24, 36, -25 });
		singletonRules[55] = new Rule(-25, new int[3] { -71, 37, 3 });
		singletonRules[56] = new Rule(-25, new int[1] { -1 });
		singletonRules[57] = new Rule(-26, new int[4] { 22, 34, -27, 35 });
		singletonRules[58] = new Rule(-27, new int[1] { -28 });
		singletonRules[59] = new Rule(-27, new int[3] { -27, 36, -28 });
		singletonRules[60] = new Rule(-28, new int[3] { -71, 37, 3 });
		singletonRules[61] = new Rule(-28, new int[1] { -1 });
		singletonRules[62] = new Rule(-19, new int[4] { 23, 34, -1, 35 });
		singletonRules[63] = new Rule(-20, new int[5] { 24, 34, -5, -21, 35 });
		singletonRules[64] = new Rule(-21, new int[2] { 36, -22 });
		singletonRules[65] = new Rule(-21, new int[3] { -21, 36, -22 });
		singletonRules[66] = new Rule(-22, new int[3] { -71, 37, 3 });
		singletonRules[67] = new Rule(-29, new int[4] { 25, 34, -30, 35 });
		singletonRules[68] = new Rule(-30, new int[2] { -68, -31 });
		singletonRules[69] = new Rule(-30, new int[1] { -31 });
		singletonRules[70] = new Rule(-31, new int[1] { -54 });
		singletonRules[71] = new Rule(-31, new int[1] { -60 });
		singletonRules[72] = new Rule(-32, new int[4] { 26, 34, -34, 35 });
		singletonRules[73] = new Rule(-34, new int[2] { -68, -33 });
		singletonRules[74] = new Rule(-34, new int[1] { -33 });
		singletonRules[75] = new Rule(-33, new int[1] { -54 });
		singletonRules[76] = new Rule(-33, new int[1] { -60 });
		singletonRules[77] = new Rule(-35, new int[4] { 27, 34, -36, 35 });
		singletonRules[78] = new Rule(-36, new int[2] { -68, -37 });
		singletonRules[79] = new Rule(-36, new int[1] { -37 });
		singletonRules[80] = new Rule(-37, new int[1] { -54 });
		singletonRules[81] = new Rule(-37, new int[1] { -60 });
		singletonRules[82] = new Rule(-38, new int[4] { 28, 34, -1, 35 });
		singletonRules[83] = new Rule(-60, new int[4] { 29, 34, -61, 35 });
		singletonRules[84] = new Rule(-61, new int[1] { -62 });
		singletonRules[85] = new Rule(-61, new int[3] { -61, 36, -62 });
		singletonRules[86] = new Rule(-62, new int[3] { -71, 37, -63 });
		singletonRules[87] = new Rule(-62, new int[1] { -5 });
		singletonRules[88] = new Rule(-63, new int[1] { -70 });
		singletonRules[89] = new Rule(-63, new int[1] { -71 });
		singletonRules[90] = new Rule(-63, new int[1] { 3 });
		singletonRules[91] = new Rule(-54, new int[1] { -55 });
		singletonRules[92] = new Rule(-54, new int[1] { -56 });
		singletonRules[93] = new Rule(-55, new int[4] { 13, 34, -57, 35 });
		singletonRules[94] = new Rule(-56, new int[1] { -70 });
		singletonRules[95] = new Rule(-56, new int[1] { -71 });
		singletonRules[96] = new Rule(-57, new int[1] { -58 });
		singletonRules[97] = new Rule(-57, new int[3] { -57, 36, -58 });
		singletonRules[98] = new Rule(-58, new int[3] { -71, 37, -59 });
		singletonRules[99] = new Rule(-58, new int[1] { -5 });
		singletonRules[100] = new Rule(-59, new int[1] { -70 });
		singletonRules[101] = new Rule(-59, new int[1] { -71 });
		singletonRules[102] = new Rule(-59, new int[1] { 3 });
		singletonRules[103] = new Rule(-48, new int[1] { -50 });
		singletonRules[104] = new Rule(-48, new int[1] { -49 });
		singletonRules[105] = new Rule(-49, new int[1] { 4 });
		singletonRules[106] = new Rule(-50, new int[4] { 10, 34, -73, 35 });
		singletonRules[107] = new Rule(-73, new int[1] { 4 });
		singletonRules[108] = new Rule(-73, new int[1] { 3 });
		singletonRules[109] = new Rule(-73, new int[1] { 32 });
		singletonRules[110] = new Rule(-73, new int[1] { 31 });
		singletonRules[111] = new Rule(-73, new int[1] { 7 });
		singletonRules[112] = new Rule(-51, new int[1] { -53 });
		singletonRules[113] = new Rule(-51, new int[1] { -52 });
		singletonRules[114] = new Rule(-52, new int[1] { 5 });
		singletonRules[115] = new Rule(-53, new int[4] { 11, 34, -74, 35 });
		singletonRules[116] = new Rule(-74, new int[1] { 5 });
		singletonRules[117] = new Rule(-74, new int[1] { 4 });
		singletonRules[118] = new Rule(-74, new int[1] { 3 });
		singletonRules[119] = new Rule(-74, new int[1] { 32 });
		singletonRules[120] = new Rule(-74, new int[1] { 31 });
		singletonRules[121] = new Rule(-74, new int[1] { 7 });
		singletonRules[122] = new Rule(-43, new int[1] { -44 });
		singletonRules[123] = new Rule(-43, new int[1] { -45 });
		singletonRules[124] = new Rule(-45, new int[1] { 3 });
		singletonRules[125] = new Rule(-44, new int[4] { 9, 34, -46, 35 });
		singletonRules[126] = new Rule(-46, new int[1] { 3 });
		singletonRules[127] = new Rule(-46, new int[1] { 32 });
		singletonRules[128] = new Rule(-46, new int[1] { 31 });
		singletonRules[129] = new Rule(-46, new int[1] { -70 });
		singletonRules[130] = new Rule(-46, new int[3] { -70, 36, -47 });
		singletonRules[131] = new Rule(-46, new int[3] { -47, 36, -70 });
		singletonRules[132] = new Rule(-47, new int[3] { -71, 37, -70 });
		singletonRules[133] = new Rule(-39, new int[1] { -40 });
		singletonRules[134] = new Rule(-39, new int[1] { -41 });
		singletonRules[135] = new Rule(-40, new int[4] { 12, 34, -42, 35 });
		singletonRules[136] = new Rule(-41, new int[1] { 6 });
		singletonRules[137] = new Rule(-42, new int[1] { -70 });
		singletonRules[138] = new Rule(-42, new int[1] { 32 });
		singletonRules[139] = new Rule(-42, new int[1] { 31 });
		singletonRules[140] = new Rule(-42, new int[1] { 6 });
		singletonRules[141] = new Rule(-64, new int[4] { 30, 34, -65, 35 });
		singletonRules[142] = new Rule(-65, new int[1] { -66 });
		singletonRules[143] = new Rule(-65, new int[3] { -65, 36, -66 });
		singletonRules[144] = new Rule(-66, new int[3] { -71, 37, -71 });
		singletonRules[145] = new Rule(-66, new int[3] { -71, 37, -70 });
		singletonRules[146] = new Rule(-66, new int[1] { -67 });
		singletonRules[147] = new Rule(-67, new int[1] { -39 });
		singletonRules[148] = new Rule(-67, new int[1] { -48 });
		singletonRules[149] = new Rule(-67, new int[1] { -51 });
		singletonRules[150] = new Rule(-67, new int[1] { -43 });
		singletonRules[151] = new Rule(-67, new int[1] { 32 });
		singletonRules[152] = new Rule(-67, new int[1] { 31 });
		singletonRules[153] = new Rule(-68, new int[2] { 7, 33 });
		singletonRules[154] = new Rule(-68, new int[2] { 8, 33 });
		singletonRules[155] = new Rule(-69, new int[3] { -1, 36, -1 });
		singletonRules[156] = new Rule(-69, new int[3] { -69, 36, -1 });
		singletonRules[157] = new Rule(-70, new int[1] { 7 });
		singletonRules[158] = new Rule(-71, new int[1] { 8 });
		singletonNonTerminals = new string[75]
		{
			"", "fql_expression", "operator_expression", "basic_operator_expression", "paren_expression", "token", "basic_token", "and", "andnot", "any",
			"words", "or", "rank", "rank_params", "rank_param", "xrank", "xrank_params", "xrank_param", "xrank_param_value", "not",
			"count", "count_params", "count_param", "near", "near_params", "near_param", "onear", "onear_params", "onear_param", "equals",
			"equals_param", "basic_equals_param", "starts_with", "basic_starts_with_param", "starts_with_param", "ends_with", "ends_with_param", "basic_ends_with_param", "filter", "datetime_token",
			"explicit_datetime_token", "implicit_datetime_token", "datetime_arg", "int_token", "explicit_int_token", "implicit_int_token", "int_arg", "int_param", "float_token", "implicit_float_token",
			"explicit_float_token", "decimal_token", "implicit_decimal_token", "explicit_decimal_token", "string_token", "explicit_string_token", "implicit_string_token", "string_token_params", "string_token_param", "string_token_param_value",
			"phrase_token", "phrase_token_params", "phrase_token_param", "phrase_token_param_value", "range_token", "range_token_params", "range_token_param", "range_limit", "in_expression", "multiple_fql_params",
			"quoted_string", "unquoted_string", "$accept", "float_arg", "decimal_arg"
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
		case 4:
			result = value_stack.array[value_stack.top - 1].nodeValue;
			break;
		case 6:
			value_stack.array[value_stack.top - 2].scopeValue.Expression = value_stack.array[value_stack.top - 1].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].scopeValue;
			break;
		case 23:
			yyval.nodeValue = value_stack.array[value_stack.top - 2].nodeValue;
			break;
		case 24:
			value_stack.array[value_stack.top - 4].scopeValue.Expression = value_stack.array[value_stack.top - 2].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 4].scopeValue;
			break;
		case 25:
			value_stack.array[value_stack.top - 2].scopeValue.Expression = value_stack.array[value_stack.top - 1].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].scopeValue;
			break;
		case 34:
			yyval.nodeValue = new AstAndNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 35:
			yyval.nodeValue = new AstAndNotNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 36:
			yyval.nodeValue = new AstAnyNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 37:
			yyval.nodeValue = new AstWordsNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 38:
			yyval.nodeValue = new AstOrNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 39:
			yyval.nodeValue = new AstRankNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 40:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 41:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 43:
			yyval.nodeValue = new AstXrankNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 44:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 45:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 46:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 48:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 49:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 50:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 51:
			yyval.nodeValue = new AstFloatNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 52:
			yyval.nodeValue = new AstNearNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 53:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 54:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 55:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue));
			break;
		case 57:
			yyval.nodeValue = new AstOnearNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 58:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 59:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 60:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue));
			break;
		case 62:
			yyval.nodeValue = new AstNotNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue);
			break;
		case 63:
			yyval.nodeValue = new AstCountNode(TokenPosition(), value_stack.array[value_stack.top - 3].nodeValue, value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 64:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 65:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 66:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue));
			break;
		case 67:
			yyval.nodeValue = new AstEqualsNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue);
			break;
		case 68:
			value_stack.array[value_stack.top - 2].scopeValue.Expression = value_stack.array[value_stack.top - 1].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].scopeValue;
			break;
		case 72:
			yyval.nodeValue = new AstStartsWithNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue);
			break;
		case 73:
			value_stack.array[value_stack.top - 2].scopeValue.Expression = value_stack.array[value_stack.top - 1].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].scopeValue;
			break;
		case 77:
			yyval.nodeValue = new AstEndsWithNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue);
			break;
		case 78:
			value_stack.array[value_stack.top - 2].scopeValue.Expression = value_stack.array[value_stack.top - 1].nodeValue;
			yyval.nodeValue = value_stack.array[value_stack.top - 2].scopeValue;
			break;
		case 82:
			yyval.nodeValue = new AstFilterNode(TokenPosition(), value_stack.array[value_stack.top - 2].nodeValue);
			break;
		case 83:
			yyval.nodeValue = new AstPhraseNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 84:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 85:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 86:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 88:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 89:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 90:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 93:
			yyval.nodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 94:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 95:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 96:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 97:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 98:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 100:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 101:
			yyval.nodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 102:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 105:
			yyval.nodeValue = new AstFloatNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 106:
			yyval.nodeValue = new AstFloatNode(TokenPosition(), value_stack.array[value_stack.top - 2].strValue);
			break;
		case 114:
			yyval.nodeValue = new AstDecimalNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 115:
			yyval.nodeValue = new AstDecimalNode(TokenPosition(), value_stack.array[value_stack.top - 2].strValue);
			break;
		case 124:
			yyval.nodeValue = AstIntegerOrStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 125:
			yyval.nodeValue = value_stack.array[value_stack.top - 2].nodeValue;
			break;
		case 126:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue));
			break;
		case 127:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, long.MinValue);
			break;
		case 128:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, long.MaxValue);
			break;
		case 129:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 130:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].parameterValue);
			break;
		case 131:
			yyval.nodeValue = new AstIntegerNode(TokenPosition(), value_stack.array[value_stack.top - 1].stringNodeValue, value_stack.array[value_stack.top - 3].parameterValue);
			break;
		case 132:
			yyval.parameterValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 135:
			yyval.nodeValue = new AstDateTimeNode(TokenPosition(), value_stack.array[value_stack.top - 2].stringNodeValue);
			break;
		case 136:
			yyval.nodeValue = new AstDateTimeNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue);
			break;
		case 137:
			yyval.stringNodeValue = value_stack.array[value_stack.top - 1].stringNodeValue;
			break;
		case 138:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: false);
			break;
		case 139:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: false);
			break;
		case 140:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: false);
			break;
		case 141:
			yyval.nodeValue = new AstRangeNode(TokenPosition(), value_stack.array[value_stack.top - 2].argumentsValue);
			break;
		case 142:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 143:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 144:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 145:
			yyval.nodeValue = new AstParameterNode(TokenPosition(), value_stack.array[value_stack.top - 3].stringNodeValue, value_stack.array[value_stack.top - 1].stringNodeValue);
			break;
		case 151:
			yyval.nodeValue = new AstRangeMinNode(TokenPosition());
			break;
		case 152:
			yyval.nodeValue = new AstRangeMaxNode(TokenPosition());
			break;
		case 153:
			yyval.scopeValue = new AstScopeNode(TokenPosition(), value_stack.array[value_stack.top - 2].strValue);
			break;
		case 154:
			yyval.scopeValue = new AstScopeNode(TokenPosition(), value_stack.array[value_stack.top - 2].strValue);
			break;
		case 155:
			yyval.argumentsValue = new AstArgumentsNode(TokenPosition(), value_stack.array[value_stack.top - 3].nodeValue, value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 156:
			yyval.argumentsValue = value_stack.array[value_stack.top - 3].argumentsValue.Add(value_stack.array[value_stack.top - 1].nodeValue);
			break;
		case 157:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: true);
			break;
		case 158:
			yyval.stringNodeValue = new AstStringNode(TokenPosition(), value_stack.array[value_stack.top - 1].strValue, quoted: false);
			break;
		case 5:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 26:
		case 27:
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
		case 33:
		case 42:
		case 47:
		case 56:
		case 61:
		case 69:
		case 70:
		case 71:
		case 74:
		case 75:
		case 76:
		case 79:
		case 80:
		case 81:
		case 87:
		case 91:
		case 92:
		case 99:
		case 103:
		case 104:
		case 107:
		case 108:
		case 109:
		case 110:
		case 111:
		case 112:
		case 113:
		case 116:
		case 117:
		case 118:
		case 119:
		case 120:
		case 121:
		case 122:
		case 123:
		case 133:
		case 134:
		case 146:
		case 147:
		case 148:
		case 149:
		case 150:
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
