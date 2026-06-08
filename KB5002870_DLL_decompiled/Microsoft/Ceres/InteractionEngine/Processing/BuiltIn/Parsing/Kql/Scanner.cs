using System;
using System.IO;
using System.Reflection;
using Babel.ParserGenerator;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public sealed class Scanner : ScanBase, IColorScan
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

	public sealed class StringBuff : ScanBuff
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
			if (bPos < sLen)
			{
				return str[bPos++];
			}
			if (bPos == sLen)
			{
				bPos++;
				return 10;
			}
			return -1;
		}

		public override int Peek()
		{
			if (bPos < sLen)
			{
				return str[bPos];
			}
			return 10;
		}

		public override string GetString(int beg, int end)
		{
			if (end > sLen)
			{
				end = sLen;
			}
			if (end <= beg)
			{
				return "";
			}
			return str.Substring(beg, end - beg);
		}
	}

	public sealed class StreamBuff : ScanBuff
	{
		private BufferedStream bStrm;

		private int delta = 1;

		public override int ReadPos => (int)bStrm.Position - delta;

		public override int Pos
		{
			get
			{
				return (int)bStrm.Position;
			}
			set
			{
				bStrm.Position = value;
			}
		}

		public StreamBuff(Stream str)
		{
			bStrm = new BufferedStream(str);
		}

		public override int Read()
		{
			return bStrm.ReadByte();
		}

		public override int Peek()
		{
			int result = bStrm.ReadByte();
			bStrm.Seek(-delta, SeekOrigin.Current);
			return result;
		}

		public override string GetString(int beg, int end)
		{
			if (end - beg <= 0)
			{
				return "";
			}
			long position = bStrm.Position;
			char[] array = new char[end - beg];
			bStrm.Position = beg;
			for (int i = 0; i < end - beg; i++)
			{
				array[i] = (char)bStrm.ReadByte();
			}
			bStrm.Position = position;
			return new string(array);
		}
	}

	public class TextBuff : ScanBuff
	{
		protected BufferedStream bStrm;

		protected int delta = 1;

		public sealed override int ReadPos => (int)bStrm.Position - delta;

		public sealed override int Pos
		{
			get
			{
				return (int)bStrm.Position;
			}
			set
			{
				bStrm.Position = value;
			}
		}

		private Exception BadUTF8()
		{
			return new Exception($"BadUTF8 Character");
		}

		public static TextBuff NewTextBuff(Stream strm)
		{
			int num = strm.ReadByte();
			int num2 = strm.ReadByte();
			if (num == 254 && num2 == 255)
			{
				return new BigEndTextBuff(strm);
			}
			if (num == 255 && num2 == 254)
			{
				return new LittleEndTextBuff(strm);
			}
			int num3 = strm.ReadByte();
			if (num == 239 && num2 == 187 && num3 == 191)
			{
				return new TextBuff(strm);
			}
			strm.Seek(0L, SeekOrigin.Begin);
			return new TextBuff(strm);
		}

		protected TextBuff(Stream str)
		{
			bStrm = new BufferedStream(str);
		}

		public override int Read()
		{
			int num = bStrm.ReadByte();
			if (num < 127)
			{
				delta = ((num != -1) ? 1 : 0);
				return num;
			}
			if ((num & 0xE0) == 192)
			{
				delta = 2;
				int num2 = bStrm.ReadByte();
				if ((num2 & 0xC0) == 128)
				{
					return ((num & 0x1F) << 6) + (num2 & 0x3F);
				}
				throw BadUTF8();
			}
			if ((num & 0xF0) == 224)
			{
				delta = 3;
				int num2 = bStrm.ReadByte();
				int num3 = bStrm.ReadByte();
				if ((num2 & num3 & 0xC0) == 128)
				{
					return ((num & 0xF) << 12) + ((num2 & 0x3F) << 6) + (num3 & 0x3F);
				}
				throw BadUTF8();
			}
			throw BadUTF8();
		}

		public sealed override int Peek()
		{
			int result = Read();
			bStrm.Seek(-delta, SeekOrigin.Current);
			return result;
		}

		public sealed override string GetString(int beg, int end)
		{
			if (end - beg <= 0)
			{
				return "";
			}
			long position = bStrm.Position;
			char[] array = new char[end - beg];
			bStrm.Position = beg;
			int num = 0;
			while (bStrm.Position < end)
			{
				array[num] = (char)Read();
				num++;
			}
			bStrm.Position = position;
			return new string(array, 0, num);
		}
	}

	public sealed class BigEndTextBuff : TextBuff
	{
		internal BigEndTextBuff(Stream str)
			: base(str)
		{
		}

		public override int Read()
		{
			int num = bStrm.ReadByte();
			int num2 = bStrm.ReadByte();
			return (num << 8) + num2;
		}
	}

	public sealed class LittleEndTextBuff : TextBuff
	{
		internal LittleEndTextBuff(Stream str)
			: base(str)
		{
		}

		public override int Read()
		{
			int num = bStrm.ReadByte();
			int num2 = bStrm.ReadByte();
			return (num2 << 8) + num;
		}
	}

	private const int maxAccept = 55;

	private const int initial = 1;

	private const int eofNum = 0;

	private const int goStart = -1;

	private const int INITIAL = 0;

	public ScanBuff buffer;

	private IErrorHandler handler;

	private int scState;

	private static int parserMax;

	private int state;

	private int currentStart = 1;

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

	private int tokECol;

	private int tokELin;

	private string tokTxt;

	private static int[] startState;

	private static sbyte[] map0;

	private static sbyte[] map2;

	private static sbyte[] map4;

	private static sbyte[] map6;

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

	public IErrorHandler Handler
	{
		get
		{
			return handler;
		}
		set
		{
			handler = value;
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
		if (chr < 10079)
		{
			if (chr < 8220)
			{
				if (chr < 224)
				{
					return map0[chr];
				}
				return 65;
			}
			if (chr < 8224)
			{
				return map2[chr - 8220];
			}
			if (chr < 10077)
			{
				return 39;
			}
			return map4[chr - 10077];
		}
		if (chr < 12320)
		{
			if (chr < 12298)
			{
				return 40;
			}
			return map6[chr - 12298];
		}
		if (chr < 65282)
		{
			return 42;
		}
		if (chr < 65283)
		{
			return 34;
		}
		return 0;
	}

	static Scanner()
	{
		parserMax = GetMaxParseToken();
		startState = new int[2] { 1, 0 };
		map0 = new sbyte[224]
		{
			35, 50, 50, 50, 50, 50, 50, 50, 50, 68,
			69, 51, 51, 70, 52, 52, 52, 52, 52, 52,
			52, 52, 52, 52, 52, 52, 52, 52, 52, 52,
			52, 52, 68, 53, 16, 54, 54, 54, 54, 54,
			14, 15, 55, 44, 55, 45, 55, 55, 57, 57,
			57, 57, 57, 57, 57, 57, 57, 57, 46, 56,
			49, 47, 48, 36, 36, 8, 58, 58, 4, 7,
			58, 58, 58, 58, 58, 10, 12, 58, 6, 2,
			58, 58, 3, 5, 11, 58, 58, 1, 9, 13,
			58, 66, 36, 67, 36, 59, 36, 60, 60, 60,
			60, 60, 43, 60, 60, 60, 60, 60, 60, 60,
			60, 60, 60, 60, 60, 60, 60, 60, 60, 60,
			60, 60, 60, 36, 36, 36, 36, 36, 36, 36,
			36, 36, 36, 36, 36, 36, 36, 36, 36, 36,
			36, 36, 36, 36, 36, 36, 36, 36, 36, 36,
			36, 36, 36, 36, 36, 36, 36, 36, 36, 36,
			36, 36, 36, 36, 36, 36, 36, 36, 36, 36,
			61, 17, 37, 37, 37, 37, 37, 37, 37, 37,
			37, 62, 37, 37, 37, 37, 63, 18, 38, 38,
			38, 38, 64, 64, 64, 64, 64, 64, 64, 64,
			64, 64, 64, 64, 64, 64, 64, 64, 64, 64,
			64, 64, 64, 64, 64, 38, 38, 38, 38, 38,
			38, 38, 38, 38
		};
		map2 = new sbyte[4] { 19, 20, 21, 22 };
		map4 = new sbyte[2] { 23, 24 };
		map6 = new sbyte[22]
		{
			25, 26, 27, 28, 29, 30, 41, 41, 41, 41,
			41, 41, 41, 41, 41, 41, 41, 41, 41, 31,
			32, 33
		};
		NxS = new Table[64];
		ref Table reference = ref NxS[0];
		reference = new Table(0, 0, 0, null);
		ref Table reference2 = ref NxS[1];
		reference2 = new Table(35, 52, 10, new sbyte[52]
		{
			11, 12, 12, 12, 2, 2, 2, 2, 2, 13,
			13, 14, 14, 14, 14, 12, 12, 12, 12, 12,
			12, 12, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 15, 12, 16, 16, 16, 2, 3, 4, 2,
			2, 2, 5, 2, 6, 7, 2, 2, 2, 2,
			8, 9
		});
		ref Table reference3 = ref NxS[2];
		reference3 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference4 = ref NxS[3];
		reference4 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 52, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference5 = ref NxS[4];
		reference5 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 47, 2,
			2, 48, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference6 = ref NxS[5];
		reference6 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 40, 2, 2,
			2, 2, 41, 2, 2, 2, 2, 2, 2
		});
		ref Table reference7 = ref NxS[6];
		reference7 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 35, 2, 2, 2, 2, 2, 36, 2
		});
		ref Table reference8 = ref NxS[7];
		reference8 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 31, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference9 = ref NxS[8];
		reference9 = new Table(0, 0, -1, null);
		ref Table reference10 = ref NxS[9];
		reference10 = new Table(0, 0, -1, null);
		ref Table reference11 = ref NxS[10];
		reference11 = new Table(16, 19, 63, new sbyte[19]
		{
			30, 30, 30, 30, 30, 30, 30, 30, 30, 30,
			30, 30, 30, 30, 30, 30, 30, 30, 30
		});
		ref Table reference12 = ref NxS[11];
		reference12 = new Table(0, 0, -1, null);
		ref Table reference13 = ref NxS[12];
		reference13 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
			18, 18, 18, 18, 12, 12, 12, 12, 12, 12,
			12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
			12, 12, -1, -1, -1, 12, 12, 12, 12, 12,
			12, 12, 12, 12, 12, 12, 12, 12, 12
		});
		ref Table reference14 = ref NxS[13];
		reference14 = new Table(35, 52, 61, new sbyte[52]
		{
			-1, 12, 12, 12, 2, 2, 2, 2, 2, 12,
			12, 18, 18, 18, 18, 12, 12, 12, 12, 12,
			12, 12, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 15, 12, -1, -1, -1, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			-1, -1
		});
		ref Table reference15 = ref NxS[14];
		reference15 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
			14, 14, 14, 14, 12, 12, 12, 12, 12, 12,
			12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
			12, 12, -1, -1, -1, 12, 12, 12, 12, 12,
			12, 12, 12, 12, 12, 12, 12, 12, 12
		});
		ref Table reference16 = ref NxS[15];
		reference16 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 17, 17, 17, 17, 17, 12, 12,
			18, 18, 18, 18, 12, 12, 12, 12, 12, 12,
			12, 17, 17, 17, 17, 17, 17, 17, 17, 17,
			12, 12, -1, -1, -1, 17, 17, 17, 17, 17,
			17, 17, 17, 17, 17, 17, 17, 17, 17
		});
		ref Table reference17 = ref NxS[16];
		reference17 = new Table(0, 0, -1, null);
		ref Table reference18 = ref NxS[17];
		reference18 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 17, 17, 17, 17, 17, 12, 12,
			18, 18, 18, 18, 12, 12, 12, 12, 12, 12,
			12, 17, 17, 17, 17, 17, 17, 17, 17, 17,
			12, 19, -1, -1, -1, 17, 17, 17, 17, 17,
			17, 17, 17, 17, 17, 17, 17, 17, 17
		});
		ref Table reference19 = ref NxS[18];
		reference19 = new Table(46, 4, -1, new sbyte[4] { 18, 18, 18, 18 });
		ref Table reference20 = ref NxS[19];
		reference20 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
			12, 12, 56, -1, -1, 12, 12, 12, 12, 12,
			12, 12, 12, 12, 12, 12, 12, 12, 12
		});
		ref Table reference21 = ref NxS[20];
		reference21 = new Table(35, 52, 60, new sbyte[52]
		{
			-1, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 27, 27, 18, 18, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 57, -1, -1, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			28, -1
		});
		ref Table reference22 = ref NxS[21];
		reference22 = new Table(35, 52, 60, new sbyte[52]
		{
			-1, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 27, 27, 18, 18, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 57, -1, -1, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			-1, -1
		});
		ref Table reference23 = ref NxS[22];
		reference23 = new Table(35, 52, 60, new sbyte[52]
		{
			-1, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 27, 21, 18, 18, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 57, -1, -1, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			-1, -1
		});
		ref Table reference24 = ref NxS[23];
		reference24 = new Table(35, 52, 60, new sbyte[52]
		{
			-1, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 27, 21, 21, 18, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 57, -1, -1, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			-1, -1
		});
		ref Table reference25 = ref NxS[24];
		reference25 = new Table(36, 49, -1, new sbyte[49]
		{
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, -1, -1, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, -1, -1, -1, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24
		});
		ref Table reference26 = ref NxS[25];
		reference26 = new Table(35, 52, 60, new sbyte[52]
		{
			-1, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, -1, -1, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 57, -1, -1, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			-1, -1
		});
		ref Table reference27 = ref NxS[26];
		reference27 = new Table(16, 19, -1, new sbyte[19]
		{
			60, 60, 60, 60, 60, 60, 60, 60, 60, 60,
			60, 60, 60, 60, 60, 60, 60, 60, 60
		});
		ref Table reference28 = ref NxS[27];
		reference28 = new Table(36, 49, -1, new sbyte[49]
		{
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			27, 27, 18, 18, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, -1, -1, -1, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24
		});
		ref Table reference29 = ref NxS[28];
		reference29 = new Table(0, 0, -1, null);
		ref Table reference30 = ref NxS[29];
		reference30 = new Table(35, 52, 61, new sbyte[52]
		{
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, 62, 57, 58, 59, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, 56, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1
		});
		ref Table reference31 = ref NxS[30];
		reference31 = new Table(35, 52, 63, new sbyte[52]
		{
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, 62, 57, 58, 59, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, 56, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1
		});
		ref Table reference32 = ref NxS[31];
		reference32 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 32, 2, 2, 2, 2, 2
		});
		ref Table reference33 = ref NxS[32];
		reference33 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 33, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference34 = ref NxS[33];
		reference34 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 34, 2, 2, 2
		});
		ref Table reference35 = ref NxS[34];
		reference35 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference36 = ref NxS[35];
		reference36 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 38,
			2, 2, 2, 2, 2, 2, 2, 2, 39
		});
		ref Table reference37 = ref NxS[36];
		reference37 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 37, 2
		});
		ref Table reference38 = ref NxS[37];
		reference38 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference39 = ref NxS[38];
		reference39 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference40 = ref NxS[39];
		reference40 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference41 = ref NxS[40];
		reference41 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 44, 2, 2, 2, 2, 45, 2, 2
		});
		ref Table reference42 = ref NxS[41];
		reference42 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 42, 2, 2, 2, 2, 2
		});
		ref Table reference43 = ref NxS[42];
		reference43 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 43, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference44 = ref NxS[43];
		reference44 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference45 = ref NxS[44];
		reference45 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 46, 2, 2, 2, 2, 2, 2
		});
		ref Table reference46 = ref NxS[45];
		reference46 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference47 = ref NxS[46];
		reference47 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference48 = ref NxS[47];
		reference48 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference49 = ref NxS[48];
		reference49 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 49, 2, 2, 2, 2, 2, 2
		});
		ref Table reference50 = ref NxS[49];
		reference50 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 50, 2, 2, 2, 2, 2
		});
		ref Table reference51 = ref NxS[50];
		reference51 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 51, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference52 = ref NxS[51];
		reference52 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference53 = ref NxS[52];
		reference53 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 53, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference54 = ref NxS[53];
		reference54 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 54,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference55 = ref NxS[54];
		reference55 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			55, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference56 = ref NxS[55];
		reference56 = new Table(36, 49, -1, new sbyte[49]
		{
			12, 12, 12, 2, 2, 2, 2, 2, 12, 12,
			20, 21, 22, 23, 12, 12, 12, 12, 12, 12,
			12, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			12, 12, 56, -1, -1, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2
		});
		ref Table reference57 = ref NxS[56];
		reference57 = new Table(46, 23, -1, new sbyte[23]
		{
			57, 57, 58, 59, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, 56
		});
		ref Table reference58 = ref NxS[57];
		reference58 = new Table(35, 52, 60, new sbyte[52]
		{
			-1, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, -1, -1, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 57, -1, -1, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			-1, -1
		});
		ref Table reference59 = ref NxS[58];
		reference59 = new Table(35, 52, 60, new sbyte[52]
		{
			-1, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 25, -1, -1, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 57, -1, -1, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			-1, -1
		});
		ref Table reference60 = ref NxS[59];
		reference60 = new Table(35, 52, 60, new sbyte[52]
		{
			-1, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 25, 57, -1, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 57, -1, -1, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			-1, -1
		});
		ref Table reference61 = ref NxS[60];
		reference61 = new Table(16, 19, 60, new sbyte[19]
		{
			26, 26, 26, 26, 26, 26, 26, 26, 26, 26,
			26, 26, 26, 26, 26, 26, 26, 26, 26
		});
		ref Table reference62 = ref NxS[61];
		reference62 = new Table(16, 19, 61, new sbyte[19]
		{
			29, 29, 29, 29, 29, 29, 29, 29, 29, 29,
			29, 29, 29, 29, 29, 29, 29, 29, 29
		});
		ref Table reference63 = ref NxS[62];
		reference63 = new Table(35, 52, 60, new sbyte[52]
		{
			-1, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, -1, -1, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 57, -1, -1, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			28, -1
		});
		ref Table reference64 = ref NxS[63];
		reference64 = new Table(16, 19, 63, new sbyte[19]
		{
			30, 30, 30, 30, 30, 30, 30, 30, 30, 30,
			30, 30, 30, 30, 30, 30, 30, 30, 30
		});
	}

	private int NextState(int qStat)
	{
		if (chr == -1)
		{
			if (qStat > 55 || qStat == currentStart)
			{
				return 0;
			}
			return currentStart;
		}
		int num = Map(chr) - NxS[qStat].min;
		if (num < 0)
		{
			num += 71;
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
			if (state > 55 || state == currentStart)
			{
				return 0;
			}
			return currentStart;
		}
		int num = Map(chr) - NxS[state].min;
		if (num < 0)
		{
			num += 71;
		}
		int num2 = (((uint)num < (uint)NxS[state].rng) ? NxS[state].nxt[num] : NxS[state].dflt);
		if (num2 != -1)
		{
			return num2;
		}
		return currentStart;
	}

	public Scanner(Stream file)
	{
		buffer = TextBuff.NewTextBuff(file);
		cNum = -1;
		chr = 10;
		GetChr();
	}

	public Scanner()
	{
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
		tokELin = lNum;
		tokECol = cNum - lineStartNum;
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
		try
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
					if (flag && num > 55)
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
					if (state <= 55)
					{
						flag = true;
					}
				}
				if (state > 55)
				{
					state = currentStart;
					continue;
				}
				MarkEnd();
				switch (state)
				{
				case 0:
					return 2;
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 12:
				case 13:
				case 14:
				case 15:
				case 17:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 23:
				case 27:
				case 31:
				case 32:
				case 33:
				case 35:
				case 36:
				case 40:
				case 41:
				case 42:
				case 44:
				case 48:
				case 49:
				case 50:
				case 52:
				case 53:
				case 54:
				{
					yylval = new ValueType
					{
						strValue = yytext
					};
					char c = yytext[0];
					return ((c == '+' || c == '-') && yytext.Length > 1) ? 6 : 5;
				}
				case 8:
					return 20;
				case 9:
					return 21;
				case 10:
				case 11:
					throw new ParseException(tokCol, $"unrecognized character or token '{yytext}'");
				case 24:
				case 25:
				case 26:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 8;
				case 28:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 7;
				case 29:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 4;
				case 30:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 3;
				case 34:
					return 13;
				case 37:
					return 16;
				case 38:
					return 14;
				case 39:
					return 17;
				case 43:
					return 10;
				case 45:
					return 12;
				case 46:
					return 18;
				case 47:
					return 15;
				case 51:
					return 11;
				case 55:
					return 9;
				}
			}
		}
		finally
		{
			yylloc = new LexLocation(tokLin, tokCol, tokELin, tokECol);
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
			if (flag && next > 55)
			{
				SaveStateAndPos(ctx);
			}
			state = next;
			if (state == 0)
			{
				return Result.accept;
			}
			GetChr();
			flag = state <= 55;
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
