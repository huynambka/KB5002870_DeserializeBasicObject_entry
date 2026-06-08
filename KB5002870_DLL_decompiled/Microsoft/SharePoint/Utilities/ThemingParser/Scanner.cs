using System;
using System.Reflection;

namespace Microsoft.SharePoint.Utilities.ThemingParser;

internal sealed class Scanner : ScanBase, IColorScan
{
	private enum Result
	{
		accept,
		noMatch,
		contextFound
	}

	private struct Table
	{
		public int min;

		public int rng;

		public int dflt;

		public sbyte[] nxt;

		public Table(int m, int x, int d, sbyte[] n)
		{
			min = m;
			rng = x;
			dflt = d;
			nxt = n;
		}
	}

	internal class Context
	{
		public int bPos;

		public int cNum;

		public int state;

		public int cChr;
	}

	internal sealed class StringBuff : ScanBuff
	{
		private string str;

		private int bPos;

		private int sLen;

		public override int ReadPos => bPos - 1;

		public override int Pos
		{
			get
			{
				return bPos;
			}
			set
			{
				bPos = value;
			}
		}

		public StringBuff(string str)
		{
			this.str = str;
			sLen = str.Length;
		}

		public override int Read()
		{
			int result = Peek();
			bPos++;
			return result;
		}

		public override int Peek()
		{
			if (bPos < sLen)
			{
				return str[bPos];
			}
			return -1;
		}

		public override string GetString(int beg, int end)
		{
			if (end > sLen)
			{
				end = sLen;
			}
			if (end <= beg)
			{
				return string.Empty;
			}
			return str.Substring(beg, end - beg);
		}
	}

	private const int maxAccept = 35;

	private const int initial = 36;

	private const int eofNum = 0;

	private const int goStart = -1;

	private const int INITIAL = 0;

	public ScanBuff buffer;

	private int scState;

	private static int parserMax;

	private int state;

	private int currentStart = 36;

	private int chr;

	private int cNum;

	private int lNum;

	private int lineStartNum;

	private int tokPos;

	private int tokNum;

	private int tokLen;

	private int tokCol;

	private int tokLin;

	private int tokEPos;

	private string tokTxt;

	private AttributeCollection _ac = new AttributeCollection();

	private ThemingTable _table;

	private ThemingProcessor _processor;

	private static int[] startState;

	private static sbyte[] map0;

	private static Table[] NxS;

	protected override int CurrentSc
	{
		get
		{
			return scState;
		}
		set
		{
			scState = value;
			currentStart = startState[value];
		}
	}

	private int yyleng => tokLen;

	private int yypos => tokPos;

	private int yyline => tokLin;

	private int yycol => tokCol;

	public string yytext
	{
		get
		{
			if (tokTxt == null)
			{
				tokTxt = buffer.GetString(tokPos, tokEPos);
			}
			return tokTxt;
		}
	}

	internal int YY_START
	{
		get
		{
			return CurrentSc;
		}
		set
		{
			CurrentSc = value;
		}
	}

	private static int GetMaxParseToken()
	{
		FieldInfo field = typeof(Tokens).GetField("maxParseToken");
		if (!(field == null))
		{
			return (int)field.GetValue(null);
		}
		return int.MaxValue;
	}

	private sbyte Map(int chr)
	{
		if (chr < 128)
		{
			return map0[chr];
		}
		if (chr < 256)
		{
			return 16;
		}
		return 4;
	}

	static Scanner()
	{
		parserMax = GetMaxParseToken();
		startState = new int[2] { 36, 0 };
		map0 = new sbyte[128]
		{
			4, 4, 4, 4, 4, 4, 4, 4, 4, 9,
			6, 4, 0, 7, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 9, 28, 3, 29, 28, 33, 28, 10,
			14, 17, 2, 28, 34, 22, 36, 1, 35, 35,
			32, 32, 32, 32, 32, 32, 32, 32, 27, 15,
			28, 28, 28, 28, 28, 8, 8, 8, 8, 8,
			8, 37, 37, 37, 37, 37, 37, 37, 37, 37,
			37, 37, 37, 37, 37, 37, 37, 37, 37, 37,
			37, 28, 5, 28, 28, 28, 28, 23, 31, 8,
			8, 8, 18, 30, 37, 25, 37, 37, 13, 24,
			20, 19, 37, 37, 12, 37, 21, 11, 37, 37,
			37, 26, 37, 28, 28, 15, 28, 4
		};
		NxS = new Table[126];
		ref Table reference = ref NxS[0];
		reference = new Table(0, 0, 0, null);
		ref Table reference2 = ref NxS[1];
		reference2 = new Table(0, 0, -1, null);
		ref Table reference3 = ref NxS[2];
		reference3 = new Table(2, 1, -1, new sbyte[1] { 124 });
		ref Table reference4 = ref NxS[3];
		reference4 = new Table(0, 8, 115, new sbyte[8] { -1, 115, 115, 34, 115, 116, -1, -1 });
		ref Table reference5 = ref NxS[4];
		reference5 = new Table(27, 29, 4, new sbyte[29]
		{
			-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
			4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
			-1, -1, 4, 4, 4, -1, -1, -1, -1
		});
		ref Table reference6 = ref NxS[5];
		reference6 = new Table(0, 11, 106, new sbyte[11]
		{
			-1, 106, 106, 106, 106, 107, -1, -1, 106, 106,
			34
		});
		ref Table reference7 = ref NxS[6];
		reference7 = new Table(27, 29, 4, new sbyte[29]
		{
			-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
			4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
			-1, -1, 4, 30, 4, -1, -1, -1, -1
		});
		ref Table reference8 = ref NxS[7];
		reference8 = new Table(27, 29, 4, new sbyte[29]
		{
			-1, -1, -1, 25, 4, -1, -1, -1, -1, -1,
			4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
			-1, -1, 4, 4, 4, -1, -1, -1, -1
		});
		ref Table reference9 = ref NxS[8];
		reference9 = new Table(0, 0, -1, null);
		ref Table reference10 = ref NxS[9];
		reference10 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
			4, 14, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference11 = ref NxS[10];
		reference11 = new Table(0, 0, -1, null);
		ref Table reference12 = ref NxS[11];
		reference12 = new Table(8, 28, -1, new sbyte[28]
		{
			37, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			37, -1, -1, -1, -1, 37, -1, -1, -1, -1,
			-1, -1, -1, 37, 37, -1, -1, 37
		});
		ref Table reference13 = ref NxS[12];
		reference13 = new Table(8, 28, -1, new sbyte[28]
		{
			39, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			39, -1, -1, -1, -1, 39, -1, -1, -1, -1,
			-1, -1, -1, 39, 39, -1, -1, 39
		});
		ref Table reference14 = ref NxS[13];
		reference14 = new Table(0, 0, -1, null);
		ref Table reference15 = ref NxS[14];
		reference15 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
			4, 4, 15, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference16 = ref NxS[15];
		reference16 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
			4, 4, 4, 16, 4, 4, 4, 4, 4, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference17 = ref NxS[16];
		reference17 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
			4, 4, 4, 4, 17, 4, 4, 4, 4, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference18 = ref NxS[17];
		reference18 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
			18, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference19 = ref NxS[18];
		reference19 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
			4, 4, 4, 4, 4, 19, 4, 4, 4, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference20 = ref NxS[19];
		reference20 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
			4, 4, 4, 4, 4, 4, 20, 4, 4, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference21 = ref NxS[20];
		reference21 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
			4, 4, 4, 4, 4, 4, 4, 21, 4, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference22 = ref NxS[21];
		reference22 = new Table(27, 29, 4, new sbyte[29]
		{
			-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
			4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
			-1, -1, 4, 4, 22, -1, -1, -1, -1
		});
		ref Table reference23 = ref NxS[22];
		reference23 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 23, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference24 = ref NxS[23];
		reference24 = new Table(27, 29, 4, new sbyte[29]
		{
			24, -1, -1, 4, 4, -1, -1, -1, -1, -1,
			4, 41, -1, -1, -1, -1, -1, 41, 41, 4,
			41, -1, 4, 4, 4, -1, -1, -1, -1
		});
		ref Table reference25 = ref NxS[24];
		reference25 = new Table(15, 1, 24, new sbyte[1] { -1 });
		ref Table reference26 = ref NxS[25];
		reference26 = new Table(27, 29, 4, new sbyte[29]
		{
			-1, -1, -1, 4, 26, -1, -1, -1, -1, -1,
			4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
			-1, -1, 4, 4, 4, -1, -1, -1, -1
		});
		ref Table reference27 = ref NxS[26];
		reference27 = new Table(8, 30, -1, new sbyte[30]
		{
			4, -1, -1, 4, 4, 4, 42, -1, -1, -1,
			4, 4, 4, 4, 4, 27, 4, 4, 4, -1,
			-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
		});
		ref Table reference28 = ref NxS[27];
		reference28 = new Table(27, 29, 4, new sbyte[29]
		{
			-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
			4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
			-1, -1, 4, 4, 4, 43, -1, -1, -1
		});
		ref Table reference29 = ref NxS[28];
		reference29 = new Table(0, 0, -1, null);
		ref Table reference30 = ref NxS[29];
		reference30 = new Table(0, 0, -1, null);
		ref Table reference31 = ref NxS[30];
		reference31 = new Table(27, 29, 4, new sbyte[29]
		{
			-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
			4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
			-1, -1, 4, 4, 31, -1, -1, -1, -1
		});
		ref Table reference32 = ref NxS[31];
		reference32 = new Table(27, 29, 4, new sbyte[29]
		{
			-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
			4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
			-1, -1, 4, 4, 4, 77, -1, -1, -1
		});
		ref Table reference33 = ref NxS[32];
		reference33 = new Table(0, 0, -1, null);
		ref Table reference34 = ref NxS[33];
		reference34 = new Table(0, 18, 78, new sbyte[18]
		{
			82, 78, 78, -1, -1, 80, 82, 82, 78, 82,
			-1, 78, 78, 78, -1, 78, 78, 32
		});
		ref Table reference35 = ref NxS[34];
		reference35 = new Table(0, 0, -1, null);
		ref Table reference36 = ref NxS[35];
		reference36 = new Table(0, 0, -1, null);
		ref Table reference37 = ref NxS[36];
		reference37 = new Table(27, 30, 4, new sbyte[30]
		{
			10, 1, 11, 4, 4, 1, 1, 1, 1, 1,
			4, 1, 2, 1, 3, 1, 1, -1, 1, 4,
			1, 5, 6, 7, 4, 1, 8, 1, 1, 9
		});
		ref Table reference38 = ref NxS[37];
		reference38 = new Table(8, 28, -1, new sbyte[28]
		{
			38, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			38, -1, -1, -1, -1, 38, -1, -1, -1, -1,
			-1, -1, -1, 38, 38, -1, -1, 38
		});
		ref Table reference39 = ref NxS[38];
		reference39 = new Table(8, 28, -1, new sbyte[28]
		{
			12, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			12, -1, -1, -1, -1, 12, -1, -1, -1, -1,
			-1, -1, -1, 12, 12, -1, -1, 12
		});
		ref Table reference40 = ref NxS[39];
		reference40 = new Table(8, 28, -1, new sbyte[28]
		{
			40, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			40, -1, -1, -1, -1, 40, -1, -1, -1, -1,
			-1, -1, -1, 40, 40, -1, -1, 40
		});
		ref Table reference41 = ref NxS[40];
		reference41 = new Table(8, 28, -1, new sbyte[28]
		{
			13, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			13, -1, -1, -1, -1, 13, -1, -1, -1, -1,
			-1, -1, -1, 13, 13, -1, -1, 13
		});
		ref Table reference42 = ref NxS[41];
		reference42 = new Table(27, 21, -1, new sbyte[21]
		{
			24, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, 41, -1, -1, -1, -1, -1, 41, 41, -1,
			41
		});
		ref Table reference43 = ref NxS[42];
		reference43 = new Table(32, 16, -1, new sbyte[16]
		{
			63, -1, -1, 63, -1, -1, 42, -1, -1, -1,
			-1, -1, 42, 42, -1, 42
		});
		ref Table reference44 = ref NxS[43];
		reference44 = new Table(32, 16, -1, new sbyte[16]
		{
			44, -1, -1, 44, -1, -1, 43, -1, -1, -1,
			-1, -1, 43, 43, -1, 43
		});
		ref Table reference45 = ref NxS[44];
		reference45 = new Table(32, 4, -1, new sbyte[4] { 45, 46, 47, 45 });
		ref Table reference46 = ref NxS[45];
		reference46 = new Table(32, 4, -1, new sbyte[4] { 62, 46, 47, 62 });
		ref Table reference47 = ref NxS[46];
		reference47 = new Table(34, 1, -1, new sbyte[1] { 47 });
		ref Table reference48 = ref NxS[47];
		reference48 = new Table(32, 16, -1, new sbyte[16]
		{
			48, -1, -1, 48, -1, -1, 47, -1, -1, -1,
			-1, -1, 47, 47, -1, 47
		});
		ref Table reference49 = ref NxS[48];
		reference49 = new Table(32, 4, -1, new sbyte[4] { 49, 50, 51, 49 });
		ref Table reference50 = ref NxS[49];
		reference50 = new Table(32, 4, -1, new sbyte[4] { 61, 50, 51, 61 });
		ref Table reference51 = ref NxS[50];
		reference51 = new Table(34, 1, -1, new sbyte[1] { 51 });
		ref Table reference52 = ref NxS[51];
		reference52 = new Table(32, 16, -1, new sbyte[16]
		{
			52, -1, -1, 52, -1, -1, 51, -1, -1, -1,
			-1, -1, 51, 51, -1, 51
		});
		ref Table reference53 = ref NxS[52];
		reference53 = new Table(32, 4, -1, new sbyte[4] { 53, 54, 55, 53 });
		ref Table reference54 = ref NxS[53];
		reference54 = new Table(32, 4, -1, new sbyte[4] { 60, 54, 55, 60 });
		ref Table reference55 = ref NxS[54];
		reference55 = new Table(34, 1, -1, new sbyte[1] { 55 });
		ref Table reference56 = ref NxS[55];
		reference56 = new Table(32, 16, -1, new sbyte[16]
		{
			56, -1, -1, 57, 58, -1, 55, -1, -1, -1,
			-1, -1, 55, 55, -1, 55
		});
		ref Table reference57 = ref NxS[56];
		reference57 = new Table(32, 24, -1, new sbyte[24]
		{
			56, -1, -1, 56, -1, -1, 59, -1, -1, -1,
			-1, -1, 59, 59, -1, 59, -1, -1, -1, -1,
			-1, -1, -1, 28
		});
		ref Table reference58 = ref NxS[57];
		reference58 = new Table(32, 24, -1, new sbyte[24]
		{
			56, -1, -1, 56, 58, -1, 59, -1, -1, -1,
			-1, -1, 59, 59, -1, 59, -1, -1, -1, -1,
			-1, -1, -1, 28
		});
		ref Table reference59 = ref NxS[58];
		reference59 = new Table(32, 4, -1, new sbyte[4] { 56, -1, -1, 56 });
		ref Table reference60 = ref NxS[59];
		reference60 = new Table(0, 18, -1, new sbyte[18]
		{
			59, -1, -1, -1, -1, -1, 59, 59, -1, 59,
			-1, -1, -1, -1, -1, -1, -1, 28
		});
		ref Table reference61 = ref NxS[60];
		reference61 = new Table(33, 2, -1, new sbyte[2] { 54, 55 });
		ref Table reference62 = ref NxS[61];
		reference62 = new Table(33, 2, -1, new sbyte[2] { 50, 51 });
		ref Table reference63 = ref NxS[62];
		reference63 = new Table(33, 2, -1, new sbyte[2] { 46, 47 });
		ref Table reference64 = ref NxS[63];
		reference64 = new Table(32, 4, -1, new sbyte[4] { 64, 65, 66, 64 });
		ref Table reference65 = ref NxS[64];
		reference65 = new Table(32, 4, -1, new sbyte[4] { 76, 65, 66, 76 });
		ref Table reference66 = ref NxS[65];
		reference66 = new Table(34, 1, -1, new sbyte[1] { 66 });
		ref Table reference67 = ref NxS[66];
		reference67 = new Table(32, 16, -1, new sbyte[16]
		{
			67, -1, -1, 67, -1, -1, 66, -1, -1, -1,
			-1, -1, 66, 66, -1, 66
		});
		ref Table reference68 = ref NxS[67];
		reference68 = new Table(32, 4, -1, new sbyte[4] { 68, 69, 70, 68 });
		ref Table reference69 = ref NxS[68];
		reference69 = new Table(32, 4, -1, new sbyte[4] { 75, 69, 70, 75 });
		ref Table reference70 = ref NxS[69];
		reference70 = new Table(34, 1, -1, new sbyte[1] { 70 });
		ref Table reference71 = ref NxS[70];
		reference71 = new Table(32, 16, -1, new sbyte[16]
		{
			71, -1, -1, 71, -1, -1, 70, -1, -1, -1,
			-1, -1, 70, 70, -1, 70
		});
		ref Table reference72 = ref NxS[71];
		reference72 = new Table(32, 24, -1, new sbyte[24]
		{
			73, 72, -1, 73, -1, -1, 72, -1, -1, -1,
			-1, -1, 72, 72, -1, 72, -1, -1, -1, -1,
			-1, -1, -1, 29
		});
		ref Table reference73 = ref NxS[72];
		reference73 = new Table(0, 18, -1, new sbyte[18]
		{
			72, -1, -1, -1, -1, -1, 72, 72, -1, 72,
			-1, -1, -1, -1, -1, -1, -1, 29
		});
		ref Table reference74 = ref NxS[73];
		reference74 = new Table(32, 24, -1, new sbyte[24]
		{
			74, 72, -1, 74, -1, -1, 72, -1, -1, -1,
			-1, -1, 72, 72, -1, 72, -1, -1, -1, -1,
			-1, -1, -1, 29
		});
		ref Table reference75 = ref NxS[74];
		reference75 = new Table(33, 23, -1, new sbyte[23]
		{
			72, -1, -1, -1, -1, 72, -1, -1, -1, -1,
			-1, 72, 72, -1, 72, -1, -1, -1, -1, -1,
			-1, -1, 29
		});
		ref Table reference76 = ref NxS[75];
		reference76 = new Table(33, 2, -1, new sbyte[2] { 69, 70 });
		ref Table reference77 = ref NxS[76];
		reference77 = new Table(33, 2, -1, new sbyte[2] { 65, 66 });
		ref Table reference78 = ref NxS[77];
		reference78 = new Table(0, 18, 78, new sbyte[18]
		{
			77, 78, 78, 79, -1, 80, 77, 77, 78, 77,
			81, 78, 78, 78, -1, 78, 78, 32
		});
		ref Table reference79 = ref NxS[78];
		reference79 = new Table(0, 18, 78, new sbyte[18]
		{
			82, 78, 78, -1, -1, 80, 82, 82, 78, 82,
			-1, 78, 78, 78, -1, 78, 78, 32
		});
		ref Table reference80 = ref NxS[79];
		reference80 = new Table(0, 8, 79, new sbyte[8] { -1, 79, 79, 82, 79, 98, -1, -1 });
		ref Table reference81 = ref NxS[80];
		reference81 = new Table(17, 30, 78, new sbyte[30]
		{
			33, 91, 78, 78, 78, 78, 91, 78, 78, 78,
			78, 78, 78, 78, 91, 91, 78, 78, 91, 78,
			78, 82, 78, 78, 78, 78, 80, 82, 82, 91
		});
		ref Table reference82 = ref NxS[81];
		reference82 = new Table(0, 11, 81, new sbyte[11]
		{
			-1, 81, 81, 81, 81, 83, -1, -1, 81, 81,
			82
		});
		ref Table reference83 = ref NxS[82];
		reference83 = new Table(0, 18, -1, new sbyte[18]
		{
			82, -1, -1, -1, -1, -1, 82, 82, -1, 82,
			-1, -1, -1, -1, -1, -1, -1, 32
		});
		ref Table reference84 = ref NxS[83];
		reference84 = new Table(18, 29, 81, new sbyte[29]
		{
			84, 81, 81, 81, 81, 84, 81, 81, 81, 81,
			81, 81, 81, 84, 84, 81, 81, 84, 81, 81,
			81, 81, 81, 81, 81, 81, 81, 85, 84
		});
		ref Table reference85 = ref NxS[84];
		reference85 = new Table(18, 31, 81, new sbyte[31]
		{
			86, 81, 81, 81, 81, 86, 81, 81, 81, 81,
			81, 81, 81, 86, 86, 81, 81, 86, 81, 81,
			81, 81, 81, 81, 81, 83, 81, 85, 86, 81,
			82
		});
		ref Table reference86 = ref NxS[85];
		reference86 = new Table(0, 11, 81, new sbyte[11]
		{
			-1, 81, 81, 81, 81, 83, 81, -1, 81, 81,
			82
		});
		ref Table reference87 = ref NxS[86];
		reference87 = new Table(18, 31, 81, new sbyte[31]
		{
			87, 81, 81, 81, 81, 87, 81, 81, 81, 81,
			81, 81, 81, 87, 87, 81, 81, 87, 81, 81,
			81, 81, 81, 81, 81, 83, 81, 85, 87, 81,
			82
		});
		ref Table reference88 = ref NxS[87];
		reference88 = new Table(18, 31, 81, new sbyte[31]
		{
			88, 81, 81, 81, 81, 88, 81, 81, 81, 81,
			81, 81, 81, 88, 88, 81, 81, 88, 81, 81,
			81, 81, 81, 81, 81, 83, 81, 85, 88, 81,
			82
		});
		ref Table reference89 = ref NxS[88];
		reference89 = new Table(18, 31, 81, new sbyte[31]
		{
			89, 81, 81, 81, 81, 89, 81, 81, 81, 81,
			81, 81, 81, 89, 89, 81, 81, 89, 81, 81,
			81, 81, 81, 81, 81, 83, 81, 85, 89, 81,
			82
		});
		ref Table reference90 = ref NxS[89];
		reference90 = new Table(18, 31, 81, new sbyte[31]
		{
			90, 81, 81, 81, 81, 90, 81, 81, 81, 81,
			81, 81, 81, 90, 90, 81, 81, 90, 81, 81,
			81, 81, 81, 81, 81, 83, 81, 85, 90, 81,
			82
		});
		ref Table reference91 = ref NxS[90];
		reference91 = new Table(5, 6, 81, new sbyte[6] { 83, 81, 85, 81, 81, 82 });
		ref Table reference92 = ref NxS[91];
		reference92 = new Table(31, 31, 78, new sbyte[31]
		{
			93, 93, 78, 78, 93, 78, 78, 78, 78, 78,
			-1, -1, 80, 78, 92, 93, 78, -1, 78, 78,
			78, -1, 78, 78, 32, 93, 78, 78, 78, 78,
			93
		});
		ref Table reference93 = ref NxS[92];
		reference93 = new Table(0, 18, 78, new sbyte[18]
		{
			82, 78, 78, -1, -1, 80, 78, 82, 78, 82,
			-1, 78, 78, 78, -1, 78, 78, 32
		});
		ref Table reference94 = ref NxS[93];
		reference94 = new Table(31, 31, 78, new sbyte[31]
		{
			94, 94, 78, 78, 94, 78, 78, 78, 78, 78,
			-1, -1, 80, 78, 92, 94, 78, -1, 78, 78,
			78, -1, 78, 78, 32, 94, 78, 78, 78, 78,
			94
		});
		ref Table reference95 = ref NxS[94];
		reference95 = new Table(31, 31, 78, new sbyte[31]
		{
			95, 95, 78, 78, 95, 78, 78, 78, 78, 78,
			-1, -1, 80, 78, 92, 95, 78, -1, 78, 78,
			78, -1, 78, 78, 32, 95, 78, 78, 78, 78,
			95
		});
		ref Table reference96 = ref NxS[95];
		reference96 = new Table(31, 31, 78, new sbyte[31]
		{
			96, 96, 78, 78, 96, 78, 78, 78, 78, 78,
			-1, -1, 80, 78, 92, 96, 78, -1, 78, 78,
			78, -1, 78, 78, 32, 96, 78, 78, 78, 78,
			96
		});
		ref Table reference97 = ref NxS[96];
		reference97 = new Table(31, 31, 78, new sbyte[31]
		{
			97, 97, 78, 78, 97, 78, 78, 78, 78, 78,
			-1, -1, 80, 78, 92, 97, 78, -1, 78, 78,
			78, -1, 78, 78, 32, 97, 78, 78, 78, 78,
			97
		});
		ref Table reference98 = ref NxS[97];
		reference98 = new Table(3, 15, 78, new sbyte[15]
		{
			-1, -1, 80, 78, 92, 78, 78, -1, 78, 78,
			78, -1, 78, 78, 32
		});
		ref Table reference99 = ref NxS[98];
		reference99 = new Table(18, 29, 79, new sbyte[29]
		{
			99, 79, 79, 79, 79, 99, 79, 79, 79, 79,
			79, 79, 79, 99, 99, 79, 79, 99, 79, 79,
			79, 79, 79, 79, 79, 79, 79, 100, 99
		});
		ref Table reference100 = ref NxS[99];
		reference100 = new Table(18, 29, 79, new sbyte[29]
		{
			101, 79, 79, 79, 79, 101, 79, 79, 79, 79,
			79, 79, 79, 101, 101, 79, 79, 101, 79, 79,
			79, 79, 79, 82, 79, 98, 79, 100, 101
		});
		ref Table reference101 = ref NxS[100];
		reference101 = new Table(0, 8, 79, new sbyte[8] { -1, 79, 79, 82, 79, 98, 79, -1 });
		ref Table reference102 = ref NxS[101];
		reference102 = new Table(18, 29, 79, new sbyte[29]
		{
			102, 79, 79, 79, 79, 102, 79, 79, 79, 79,
			79, 79, 79, 102, 102, 79, 79, 102, 79, 79,
			79, 79, 79, 82, 79, 98, 79, 100, 102
		});
		ref Table reference103 = ref NxS[102];
		reference103 = new Table(18, 29, 79, new sbyte[29]
		{
			103, 79, 79, 79, 79, 103, 79, 79, 79, 79,
			79, 79, 79, 103, 103, 79, 79, 103, 79, 79,
			79, 79, 79, 82, 79, 98, 79, 100, 103
		});
		ref Table reference104 = ref NxS[103];
		reference104 = new Table(18, 29, 79, new sbyte[29]
		{
			104, 79, 79, 79, 79, 104, 79, 79, 79, 79,
			79, 79, 79, 104, 104, 79, 79, 104, 79, 79,
			79, 79, 79, 82, 79, 98, 79, 100, 104
		});
		ref Table reference105 = ref NxS[104];
		reference105 = new Table(18, 29, 79, new sbyte[29]
		{
			105, 79, 79, 79, 79, 105, 79, 79, 79, 79,
			79, 79, 79, 105, 105, 79, 79, 105, 79, 79,
			79, 79, 79, 82, 79, 98, 79, 100, 105
		});
		ref Table reference106 = ref NxS[105];
		reference106 = new Table(3, 5, 79, new sbyte[5] { 82, 79, 98, 79, 100 });
		ref Table reference107 = ref NxS[106];
		reference107 = new Table(0, 11, 106, new sbyte[11]
		{
			-1, 106, 106, 106, 106, 107, -1, -1, 106, 106,
			34
		});
		ref Table reference108 = ref NxS[107];
		reference108 = new Table(18, 29, 106, new sbyte[29]
		{
			108, 106, 106, 106, 106, 108, 106, 106, 106, 106,
			106, 106, 106, 108, 108, 106, 106, 108, 106, 106,
			106, 106, 106, 106, 106, 106, 106, 109, 108
		});
		ref Table reference109 = ref NxS[108];
		reference109 = new Table(18, 31, 106, new sbyte[31]
		{
			110, 106, 106, 106, 106, 110, 106, 106, 106, 106,
			106, 106, 106, 110, 110, 106, 106, 110, 106, 106,
			106, 106, 106, 106, 106, 107, 106, 109, 110, 106,
			34
		});
		ref Table reference110 = ref NxS[109];
		reference110 = new Table(0, 11, 106, new sbyte[11]
		{
			-1, 106, 106, 106, 106, 107, 106, -1, 106, 106,
			34
		});
		ref Table reference111 = ref NxS[110];
		reference111 = new Table(18, 31, 106, new sbyte[31]
		{
			111, 106, 106, 106, 106, 111, 106, 106, 106, 106,
			106, 106, 106, 111, 111, 106, 106, 111, 106, 106,
			106, 106, 106, 106, 106, 107, 106, 109, 111, 106,
			34
		});
		ref Table reference112 = ref NxS[111];
		reference112 = new Table(18, 31, 106, new sbyte[31]
		{
			112, 106, 106, 106, 106, 112, 106, 106, 106, 106,
			106, 106, 106, 112, 112, 106, 106, 112, 106, 106,
			106, 106, 106, 106, 106, 107, 106, 109, 112, 106,
			34
		});
		ref Table reference113 = ref NxS[112];
		reference113 = new Table(18, 31, 106, new sbyte[31]
		{
			113, 106, 106, 106, 106, 113, 106, 106, 106, 106,
			106, 106, 106, 113, 113, 106, 106, 113, 106, 106,
			106, 106, 106, 106, 106, 107, 106, 109, 113, 106,
			34
		});
		ref Table reference114 = ref NxS[113];
		reference114 = new Table(18, 31, 106, new sbyte[31]
		{
			114, 106, 106, 106, 106, 114, 106, 106, 106, 106,
			106, 106, 106, 114, 114, 106, 106, 114, 106, 106,
			106, 106, 106, 106, 106, 107, 106, 109, 114, 106,
			34
		});
		ref Table reference115 = ref NxS[114];
		reference115 = new Table(5, 6, 106, new sbyte[6] { 107, 106, 109, 106, 106, 34 });
		ref Table reference116 = ref NxS[115];
		reference116 = new Table(0, 8, 115, new sbyte[8] { -1, 115, 115, 34, 115, 116, -1, -1 });
		ref Table reference117 = ref NxS[116];
		reference117 = new Table(18, 29, 115, new sbyte[29]
		{
			117, 115, 115, 115, 115, 117, 115, 115, 115, 115,
			115, 115, 115, 117, 117, 115, 115, 117, 115, 115,
			115, 115, 115, 115, 115, 115, 115, 118, 117
		});
		ref Table reference118 = ref NxS[117];
		reference118 = new Table(18, 29, 115, new sbyte[29]
		{
			119, 115, 115, 115, 115, 119, 115, 115, 115, 115,
			115, 115, 115, 119, 119, 115, 115, 119, 115, 115,
			115, 115, 115, 34, 115, 116, 115, 118, 119
		});
		ref Table reference119 = ref NxS[118];
		reference119 = new Table(0, 8, 115, new sbyte[8] { -1, 115, 115, 34, 115, 116, 115, -1 });
		ref Table reference120 = ref NxS[119];
		reference120 = new Table(18, 29, 115, new sbyte[29]
		{
			120, 115, 115, 115, 115, 120, 115, 115, 115, 115,
			115, 115, 115, 120, 120, 115, 115, 120, 115, 115,
			115, 115, 115, 34, 115, 116, 115, 118, 120
		});
		ref Table reference121 = ref NxS[120];
		reference121 = new Table(18, 29, 115, new sbyte[29]
		{
			121, 115, 115, 115, 115, 121, 115, 115, 115, 115,
			115, 115, 115, 121, 121, 115, 115, 121, 115, 115,
			115, 115, 115, 34, 115, 116, 115, 118, 121
		});
		ref Table reference122 = ref NxS[121];
		reference122 = new Table(18, 29, 115, new sbyte[29]
		{
			122, 115, 115, 115, 115, 122, 115, 115, 115, 115,
			115, 115, 115, 122, 122, 115, 115, 122, 115, 115,
			115, 115, 115, 34, 115, 116, 115, 118, 122
		});
		ref Table reference123 = ref NxS[122];
		reference123 = new Table(18, 29, 115, new sbyte[29]
		{
			123, 115, 115, 115, 115, 123, 115, 115, 115, 115,
			115, 115, 115, 123, 123, 115, 115, 123, 115, 115,
			115, 115, 115, 34, 115, 116, 115, 118, 123
		});
		ref Table reference124 = ref NxS[123];
		reference124 = new Table(3, 5, 115, new sbyte[5] { 34, 115, 116, 115, 118 });
		ref Table reference125 = ref NxS[124];
		reference125 = new Table(2, 1, 124, new sbyte[1] { 125 });
		ref Table reference126 = ref NxS[125];
		reference126 = new Table(1, 2, 124, new sbyte[2] { 35, 125 });
	}

	private int NextState(int qStat)
	{
		if (chr == -1)
		{
			if (qStat > 35 || qStat == currentStart)
			{
				return 0;
			}
			return currentStart;
		}
		int num = Map(chr) - NxS[qStat].min;
		if (num < 0)
		{
			num += 38;
		}
		int num2 = (((uint)num < (uint)NxS[qStat].rng) ? NxS[qStat].nxt[num] : NxS[qStat].dflt);
		if (num2 != -1)
		{
			return num2;
		}
		return currentStart;
	}

	private int NextState()
	{
		if (chr == -1)
		{
			if (state > 35 || state == currentStart)
			{
				return 0;
			}
			return currentStart;
		}
		int num = Map(chr) - NxS[state].min;
		if (num < 0)
		{
			num += 38;
		}
		int num2 = (((uint)num < (uint)NxS[state].rng) ? NxS[state].nxt[num] : NxS[state].dflt);
		if (num2 != -1)
		{
			return num2;
		}
		return currentStart;
	}

	public Scanner(ThemingTable table, ThemingProcessor processor)
	{
		_table = table;
		_processor = processor;
	}

	private void GetChr()
	{
		if (chr == 10)
		{
			lineStartNum = cNum + 1;
			lNum++;
		}
		chr = buffer.Read();
		cNum++;
	}

	private void MarkToken()
	{
		tokPos = buffer.ReadPos;
		tokNum = cNum;
		tokLin = lNum;
		tokCol = cNum - lineStartNum;
	}

	private void MarkEnd()
	{
		tokTxt = null;
		tokLen = cNum - tokNum;
		tokEPos = buffer.ReadPos;
	}

	public void SetSource(string source, int offset)
	{
		buffer = new StringBuff(source);
		buffer.Pos = offset;
		cNum = offset - 1;
		chr = 10;
		GetChr();
	}

	public int GetNext(ref int state, out int start, out int end)
	{
		EolState = state;
		Tokens result = (Tokens)Scan();
		state = EolState;
		start = tokPos;
		end = tokEPos - 1;
		return (int)result;
	}

	public override int yylex()
	{
		int num;
		do
		{
			num = Scan();
		}
		while (num >= parserMax);
		return num;
	}

	private void yyless(int n)
	{
		buffer.Pos = tokPos;
		cNum = tokNum;
		for (int i = 0; i <= n; i++)
		{
			GetChr();
		}
		MarkEnd();
	}

	private int Scan()
	{
		while (true)
		{
			bool flag = false;
			Result result = Result.noMatch;
			state = currentStart;
			while (NextState() == state)
			{
				GetChr();
			}
			MarkToken();
			int num;
			while ((num = NextState()) != currentStart)
			{
				if (flag && num > 35)
				{
					Context ctx = new Context();
					result = Recurse2(ctx, num);
					if (result == Result.noMatch)
					{
						RestoreStateAndPos(ctx);
					}
					break;
				}
				state = num;
				GetChr();
				if (state <= 35)
				{
					flag = true;
				}
			}
			if (state > 35)
			{
				state = currentStart;
				continue;
			}
			MarkEnd();
			switch (state)
			{
			case 0:
				return 0;
			case 1:
			case 2:
			case 3:
			case 5:
			case 11:
				_table.AddText(yytext);
				break;
			case 4:
			case 6:
			case 7:
			case 9:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 25:
			case 26:
			case 27:
			case 30:
			case 31:
				if (ThemingProcessor.IsNamedColor(yytext))
				{
					_table.AddText(_processor.ReplaceColor(yytext, _ac, ThemingColorType.ColorValue));
				}
				else
				{
					_table.AddText(yytext);
				}
				break;
			case 8:
				_table.AddText(yytext);
				_ac.Clear();
				break;
			case 10:
				_table.AddText(yytext);
				_ac.Commit();
				break;
			case 12:
			case 13:
				_table.AddText(_processor.ReplaceColor(yytext, _ac, ThemingColorType.ColorValue));
				break;
			case 24:
				_ac.Commit();
				_table.AddText(_processor.ReplaceFont(yytext, _ac));
				break;
			case 28:
				_table.AddText(_processor.ReplaceColor(yytext, _ac, ThemingColorType.ColorRGBA));
				break;
			case 29:
				_table.AddText(_processor.ReplaceColor(yytext, _ac, ThemingColorType.ColorRGB));
				break;
			case 32:
			case 33:
				if (_ac.ReplaceBGImageAttribute != null)
				{
					_table.AddText(_processor.ReplaceBGImage(yytext, _ac));
				}
				else if (_ac.RecolorImageAttribute != null)
				{
					_table.AddImage(yytext.Substring(4, yytext.Length - 5), _ac.RecolorImageAttribute);
				}
				else
				{
					_table.AddText(yytext);
				}
				break;
			case 34:
				_table.AddText(_processor.ReplaceString(yytext, _ac));
				break;
			case 35:
				if (!_processor.CommentIsAttribute(yytext, _ac))
				{
					_table.AddText(yytext);
				}
				break;
			}
		}
	}

	private Result Recurse2(Context ctx, int next)
	{
		SaveStateAndPos(ctx);
		state = next;
		if (state == 0)
		{
			return Result.accept;
		}
		GetChr();
		bool flag = false;
		while ((next = NextState()) != currentStart)
		{
			if (flag && next > 35)
			{
				SaveStateAndPos(ctx);
			}
			state = next;
			if (state == 0)
			{
				return Result.accept;
			}
			GetChr();
			flag = state <= 35;
		}
		if (flag)
		{
			return Result.accept;
		}
		return Result.noMatch;
	}

	private void SaveStateAndPos(Context ctx)
	{
		ctx.bPos = buffer.Pos;
		ctx.cNum = cNum;
		ctx.state = state;
		ctx.cChr = chr;
	}

	private void RestoreStateAndPos(Context ctx)
	{
		buffer.Pos = ctx.bPos;
		cNum = ctx.cNum;
		state = ctx.state;
		chr = ctx.cChr;
	}

	private void RestorePos(Context ctx)
	{
		buffer.Pos = ctx.bPos;
		cNum = ctx.cNum;
	}

	internal void BEGIN(int next)
	{
		CurrentSc = next;
	}

	internal void ECHO()
	{
		Console.Out.Write(yytext);
	}
}
