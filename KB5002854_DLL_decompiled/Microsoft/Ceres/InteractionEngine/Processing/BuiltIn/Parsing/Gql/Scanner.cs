using System;
using System.IO;
using System.Reflection;
using Babel.ParserGenerator;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql;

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

		public short[] nxt;

		public Table(int m, int x, int d, short[] n)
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

	private const int maxAccept = 138;

	private const int initial = 139;

	private const int eofNum = 0;

	private const int goStart = -1;

	private const int INITIAL = 0;

	public ScanBuff buffer;

	private IErrorHandler handler;

	private int scState;

	private static int parserMax;

	private int state;

	private int currentStart = 139;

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
		if (chr < 121)
		{
			return map0[chr];
		}
		return 55;
	}

	static Scanner()
	{
		parserMax = GetMaxParseToken();
		startState = new int[2] { 139, 0 };
		map0 = new sbyte[121]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 62,
			61, 0, 0, 62, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 45, 56, 40, 57, 57, 57, 57, 42,
			17, 18, 58, 32, 19, 23, 30, 59, 24, 25,
			26, 27, 29, 29, 22, 22, 22, 22, 16, 60,
			60, 20, 46, 46, 46, 35, 33, 38, 34, 36,
			37, 52, 46, 47, 46, 46, 49, 48, 7, 50,
			46, 46, 13, 51, 28, 53, 46, 46, 54, 46,
			31, 46, 41, 55, 55, 55, 55, 2, 39, 11,
			1, 4, 8, 14, 55, 5, 55, 55, 9, 6,
			43, 10, 55, 55, 44, 12, 3, 15, 55, 55,
			21
		};
		NxS = new Table[148];
		ref Table reference = ref NxS[0];
		reference = new Table(0, 0, 0, null);
		ref Table reference2 = ref NxS[1];
		reference2 = new Table(0, 0, -1, null);
		ref Table reference3 = ref NxS[2];
		reference3 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 25, 73, 4, 74, 4, 4, 4,
			25, 4, 4, 25, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 25, 4, 25, 25, 25, 25,
			4, 25, 4, 4, 4, 25, 25, 73, 74, 25,
			25, 25, -1, 4, 4, 4, 4, -1
		});
		ref Table reference4 = ref NxS[3];
		reference4 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 25, 25, 4, 25, 4, 4, 64,
			25, 4, 4, 65, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 25, 4, 25, 25, 25, 25,
			4, 25, 4, 4, 4, 25, 25, 25, 25, 25,
			65, 25, -1, 4, 4, 64, 4, -1
		});
		ref Table reference5 = ref NxS[4];
		reference5 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference6 = ref NxS[5];
		reference6 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 25, 25, 4, 25, 4, 4, 4,
			25, 4, 4, 25, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 25, 4, 25, 25, 25, 25,
			4, 25, 4, 4, 4, 25, 25, 25, 25, 25,
			25, 25, -1, 4, 4, 4, 4, -1
		});
		ref Table reference7 = ref NxS[6];
		reference7 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 137, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			137, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference8 = ref NxS[7];
		reference8 = new Table(35, 49, 4, new short[49]
		{
			132, 133, 4, 4, 4, -1, 4, 4, 4, 4,
			-1, 4, 134, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, -1, -1, -1, 4,
			132, 4, 133, 134, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, -1, -1, -1, -1
		});
		ref Table reference9 = ref NxS[8];
		reference9 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			130, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 130, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference10 = ref NxS[9];
		reference10 = new Table(61, 52, 4, new short[52]
		{
			-1, -1, -1, 25, 25, 4, 25, 4, 4, 4,
			25, 26, 4, 25, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 25, 4, 25, 25, 25, 25,
			4, 25, 4, 4, 4, 25, 25, 25, 25, 25,
			25, 25, -1, 4, 4, 4, 4, -1, 4, 4,
			4, 26
		});
		ref Table reference11 = ref NxS[10];
		reference11 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 129, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 129, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference12 = ref NxS[11];
		reference12 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 124, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			124, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference13 = ref NxS[12];
		reference13 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 120, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 120, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference14 = ref NxS[13];
		reference14 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 117, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 117, -1,
			-1, -1, -1, -1
		});
		ref Table reference15 = ref NxS[14];
		reference15 = new Table(0, 0, -1, null);
		ref Table reference16 = ref NxS[15];
		reference16 = new Table(0, 0, -1, null);
		ref Table reference17 = ref NxS[16];
		reference17 = new Table(0, 0, -1, null);
		ref Table reference18 = ref NxS[17];
		reference18 = new Table(0, 0, -1, null);
		ref Table reference19 = ref NxS[18];
		reference19 = new Table(0, 0, -1, null);
		ref Table reference20 = ref NxS[19];
		reference20 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 25, 25, 4, 25, 4, 88, 4,
			25, 4, 4, 25, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 89, 4, 89, 89, 89, 89,
			4, 89, 21, 4, 4, 25, 25, 25, 25, 25,
			25, 25, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference21 = ref NxS[20];
		reference21 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 86, 4, 86, 86,
			86, 86, 4, 86, 21, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference22 = ref NxS[21];
		reference22 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 87, 4, 87, 87,
			87, 87, 4, 87, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference23 = ref NxS[22];
		reference23 = new Table(40, 24, 140, new short[24]
		{
			-1, 141, 140, 140, 140, 140, 140, 140, 140, 140,
			140, 140, 140, 140, 140, 140, 140, 140, 140, 140,
			140, -1, -1, -1
		});
		ref Table reference24 = ref NxS[23];
		reference24 = new Table(0, 0, -1, null);
		ref Table reference25 = ref NxS[24];
		reference25 = new Table(0, 0, -1, null);
		ref Table reference26 = ref NxS[25];
		reference26 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 27, 27, 4, 27, 4, 4, 4,
			27, 4, 4, 27, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 27, 4, 27, 27, 27, 27,
			4, 27, 4, 4, 4, 27, 27, 27, 27, 27,
			27, 27, -1, 4, 4, 4, 4, -1
		});
		ref Table reference27 = ref NxS[26];
		reference27 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			61, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 61, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference28 = ref NxS[27];
		reference28 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 28, 28, 4, 28, 4, 4, 4,
			28, 4, 4, 28, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 28, 4, 28, 28, 28, 28,
			4, 28, 4, 4, 4, 28, 28, 28, 28, 28,
			28, 28, -1, 4, 4, 4, 4, -1
		});
		ref Table reference29 = ref NxS[28];
		reference29 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 29, 29, 4, 29, 4, 4, 4,
			29, 4, 4, 29, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 29, 4, 29, 29, 29, 29,
			4, 29, 4, 4, 4, 29, 29, 29, 29, 29,
			29, 29, -1, 4, 4, 4, 4, -1
		});
		ref Table reference30 = ref NxS[29];
		reference30 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 30, 30, 4, 30, 4, 4, 4,
			30, 4, 4, 30, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 30, 4, 30, 30, 30, 30,
			4, 30, 4, 4, 4, 30, 30, 30, 30, 30,
			30, 30, -1, 4, 4, 4, 4, -1
		});
		ref Table reference31 = ref NxS[30];
		reference31 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 31, 31, 4, 31, 4, 4, 4,
			31, 4, 4, 31, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 31, 4, 31, 31, 31, 31,
			4, 31, 4, 4, 4, 31, 31, 31, 31, 31,
			31, 31, -1, 4, 4, 4, 4, -1
		});
		ref Table reference32 = ref NxS[31];
		reference32 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 32, 32, 4, 32, 4, 4, 4,
			32, 4, 4, 32, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 32, 4, 32, 32, 32, 32,
			4, 32, 4, 4, 4, 32, 32, 32, 32, 32,
			32, 32, -1, 4, 4, 4, 4, -1
		});
		ref Table reference33 = ref NxS[32];
		reference33 = new Table(40, 47, 4, new short[47]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1, 4, 4, 33
		});
		ref Table reference34 = ref NxS[33];
		reference34 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 34, 34, 4, 34, 4, 4, 4,
			34, 4, 4, 34, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 34, 4, 34, 34, 34, 34,
			4, 34, 4, 4, 4, 34, 34, 34, 34, 34,
			34, 34, -1, 4, 4, 4, 4, -1
		});
		ref Table reference35 = ref NxS[34];
		reference35 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 35, 35, 4, 35, 4, 4, 4,
			35, 4, 4, 35, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 35, 4, 35, 35, 35, 35,
			4, 35, 4, 4, 4, 35, 35, 35, 35, 35,
			35, 35, -1, 4, 4, 4, 4, -1
		});
		ref Table reference36 = ref NxS[35];
		reference36 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 36, 36, 4, 36, 4, 4, 4,
			36, 4, 4, 36, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 36, 4, 36, 36, 36, 36,
			4, 36, 4, 4, 4, 36, 36, 36, 36, 36,
			36, 36, -1, 4, 4, 4, 4, -1
		});
		ref Table reference37 = ref NxS[36];
		reference37 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 37, 37, 4, 37, 4, 4, 4,
			37, 4, 4, 37, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 37, 4, 37, 37, 37, 37,
			4, 37, 4, 4, 4, 37, 37, 37, 37, 37,
			37, 37, -1, 4, 4, 4, 4, -1
		});
		ref Table reference38 = ref NxS[37];
		reference38 = new Table(40, 47, 4, new short[47]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1, 4, 4, 38
		});
		ref Table reference39 = ref NxS[38];
		reference39 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 39, 39, 4, 39, 4, 4, 4,
			39, 4, 4, 39, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 39, 4, 39, 39, 39, 39,
			4, 39, 4, 4, 4, 39, 39, 39, 39, 39,
			39, 39, -1, 4, 4, 4, 4, -1
		});
		ref Table reference40 = ref NxS[39];
		reference40 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 40, 40, 4, 40, 4, 4, 4,
			40, 4, 4, 40, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 40, 4, 40, 40, 40, 40,
			4, 40, 4, 4, 4, 40, 40, 40, 40, 40,
			40, 40, -1, 4, 4, 4, 4, -1
		});
		ref Table reference41 = ref NxS[40];
		reference41 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 41, 41, 4, 41, 4, 4, 4,
			41, 4, 4, 41, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 41, 4, 41, 41, 41, 41,
			4, 41, 4, 4, 4, 41, 41, 41, 41, 41,
			41, 41, -1, 4, 4, 4, 4, -1
		});
		ref Table reference42 = ref NxS[41];
		reference42 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 42, 42, 4, 42, 4, 4, 4,
			42, 4, 4, 42, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 42, 4, 42, 42, 42, 42,
			4, 42, 4, 4, 4, 42, 42, 42, 42, 42,
			42, 42, -1, 4, 4, 4, 4, -1
		});
		ref Table reference43 = ref NxS[42];
		reference43 = new Table(40, 47, 4, new short[47]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1, 4, 4, 43
		});
		ref Table reference44 = ref NxS[43];
		reference44 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 44, 44, 4, 44, 4, 4, 4,
			44, 4, 4, 44, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 44, 4, 44, 44, 44, 44,
			4, 44, 4, 4, 4, 44, 44, 44, 44, 44,
			44, 44, -1, 4, 4, 4, 4, -1
		});
		ref Table reference45 = ref NxS[44];
		reference45 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 45, 45, 4, 45, 4, 4, 4,
			45, 4, 4, 45, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 45, 4, 45, 45, 45, 45,
			4, 45, 4, 4, 4, 45, 45, 45, 45, 45,
			45, 45, -1, 4, 4, 4, 4, -1
		});
		ref Table reference46 = ref NxS[45];
		reference46 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 46, 46, 4, 46, 4, 4, 4,
			46, 4, 4, 46, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 46, 4, 46, 46, 46, 46,
			4, 46, 4, 4, 4, 46, 46, 46, 46, 46,
			46, 46, -1, 4, 4, 4, 4, -1
		});
		ref Table reference47 = ref NxS[46];
		reference47 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 47, 47, 4, 47, 4, 4, 4,
			47, 4, 4, 47, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 47, 4, 47, 47, 47, 47,
			4, 47, 4, 4, 4, 47, 47, 47, 47, 47,
			47, 47, -1, 4, 4, 4, 4, -1
		});
		ref Table reference48 = ref NxS[47];
		reference48 = new Table(40, 47, 4, new short[47]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1, 4, 4, 48
		});
		ref Table reference49 = ref NxS[48];
		reference49 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 49, 49, 4, 49, 4, 4, 4,
			49, 4, 4, 49, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 49, 4, 49, 49, 49, 49,
			4, 49, 4, 4, 4, 49, 49, 49, 49, 49,
			49, 49, -1, 4, 4, 4, 4, -1
		});
		ref Table reference50 = ref NxS[49];
		reference50 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 50, 50, 4, 50, 4, 4, 4,
			50, 4, 4, 50, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 50, 4, 50, 50, 50, 50,
			4, 50, 4, 4, 4, 50, 50, 50, 50, 50,
			50, 50, -1, 4, 4, 4, 4, -1
		});
		ref Table reference51 = ref NxS[50];
		reference51 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 51, 51, 4, 51, 4, 4, 4,
			51, 4, 4, 51, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 51, 4, 51, 51, 51, 51,
			4, 51, 4, 4, 4, 51, 51, 51, 51, 51,
			51, 51, -1, 4, 4, 4, 4, -1
		});
		ref Table reference52 = ref NxS[51];
		reference52 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 52, 52, 4, 52, 4, 4, 4,
			52, 4, 4, 52, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 52, 4, 52, 52, 52, 52,
			4, 52, 4, 4, 4, 52, 52, 52, 52, 52,
			52, 52, -1, 4, 4, 4, 4, -1
		});
		ref Table reference53 = ref NxS[52];
		reference53 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 53, 53, 4, 53, 4, 4, 4,
			53, 4, 4, 53, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 53, 4, 53, 53, 53, 53,
			4, 53, 4, 4, 4, 53, 53, 53, 53, 53,
			53, 53, -1, 4, 4, 4, 4, -1
		});
		ref Table reference54 = ref NxS[53];
		reference54 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 54, 54, 4, 54, 4, 4, 4,
			54, 4, 4, 54, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 54, 4, 54, 54, 54, 54,
			4, 54, 4, 4, 4, 54, 54, 54, 54, 54,
			54, 54, -1, 4, 4, 4, 4, -1
		});
		ref Table reference55 = ref NxS[54];
		reference55 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 55, 55, 4, 55, 4, 4, 4,
			55, 4, 4, 55, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 55, 4, 55, 55, 55, 55,
			4, 55, 4, 4, 4, 55, 55, 55, 55, 55,
			55, 55, -1, 4, 4, 4, 4, -1
		});
		ref Table reference56 = ref NxS[55];
		reference56 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 56, 56, 4, 56, 4, 4, 4,
			56, 4, 4, 56, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 56, 4, 56, 56, 56, 56,
			4, 56, 4, 4, 4, 56, 56, 56, 56, 56,
			56, 56, -1, 4, 4, 4, 4, -1
		});
		ref Table reference57 = ref NxS[56];
		reference57 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 57, 57, 4, 57, 4, 4, 4,
			57, 4, 4, 57, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 57, 4, 57, 57, 57, 57,
			4, 57, 4, 4, 4, 57, 57, 57, 57, 57,
			57, 57, -1, 4, 4, 4, 4, -1
		});
		ref Table reference58 = ref NxS[57];
		reference58 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 58, 58, 4, 58, 4, 4, 4,
			58, 4, 4, 58, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 58, 4, 58, 58, 58, 58,
			4, 58, 4, 4, 4, 58, 58, 58, 58, 58,
			58, 58, -1, 4, 4, 4, 4, -1
		});
		ref Table reference59 = ref NxS[58];
		reference59 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 59, 59, 4, 59, 4, 4, 4,
			59, 4, 4, 59, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 59, 4, 59, 59, 59, 59,
			4, 59, 4, 4, 4, 59, 59, 59, 59, 59,
			59, 59, -1, 4, 4, 4, 4, -1
		});
		ref Table reference60 = ref NxS[59];
		reference60 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 60, 60, 4, 60, 4, 4, 4,
			60, 4, 4, 60, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 60, 4, 60, 60, 60, 60,
			4, 60, 4, 4, 4, 60, 60, 60, 60, 60,
			60, 60, -1, 4, 4, 4, 4, -1
		});
		ref Table reference61 = ref NxS[60];
		reference61 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference62 = ref NxS[61];
		reference62 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 62, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 62, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference63 = ref NxS[62];
		reference63 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 63, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			63, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference64 = ref NxS[63];
		reference64 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference65 = ref NxS[64];
		reference65 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 69, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 69, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference66 = ref NxS[65];
		reference66 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 27, 27, 66, 27, 4, 4, 4,
			27, 4, 4, 27, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 27, 4, 27, 27, 27, 27,
			66, 27, 4, 4, 4, 27, 27, 27, 27, 27,
			27, 27, -1, 4, 4, 4, 4, -1
		});
		ref Table reference67 = ref NxS[66];
		reference67 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			67, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 67, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference68 = ref NxS[67];
		reference68 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 68, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 68, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference69 = ref NxS[68];
		reference69 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference70 = ref NxS[69];
		reference70 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 70, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			70, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference71 = ref NxS[70];
		reference71 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			71, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 71, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference72 = ref NxS[71];
		reference72 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 72, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			72, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference73 = ref NxS[72];
		reference73 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference74 = ref NxS[73];
		reference74 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 27, 27, 80, 27, 4, 4, 4,
			27, 4, 4, 27, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 27, 4, 27, 27, 27, 27,
			80, 27, 4, 4, 4, 27, 27, 27, 27, 27,
			27, 27, -1, 4, 4, 4, 4, -1
		});
		ref Table reference75 = ref NxS[74];
		reference75 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 27, 27, 4, 27, 4, 4, 4,
			27, 4, 4, 75, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 27, 4, 27, 27, 27, 27,
			4, 27, 4, 4, 4, 27, 27, 27, 27, 27,
			75, 27, -1, 4, 4, 4, 4, -1
		});
		ref Table reference76 = ref NxS[75];
		reference76 = new Table(61, 50, 4, new short[50]
		{
			-1, -1, -1, 28, 28, 4, 28, 76, 4, 4,
			28, 4, 4, 28, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 28, 4, 28, 28, 28, 28,
			4, 28, 4, 4, 4, 28, 28, 28, 28, 28,
			28, 28, -1, 4, 4, 4, 4, -1, 4, 76
		});
		ref Table reference77 = ref NxS[76];
		reference77 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 77, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 77,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference78 = ref NxS[77];
		reference78 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 78, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 78, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference79 = ref NxS[78];
		reference79 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 79,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 79, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference80 = ref NxS[79];
		reference80 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference81 = ref NxS[80];
		reference81 = new Table(36, 48, 4, new short[48]
		{
			81, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1, 4, 4,
			4, 81, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, -1, -1
		});
		ref Table reference82 = ref NxS[81];
		reference82 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 82, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			82, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference83 = ref NxS[82];
		reference83 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 83, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 83, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference84 = ref NxS[83];
		reference84 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 84, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 84,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference85 = ref NxS[84];
		reference85 = new Table(36, 48, 4, new short[48]
		{
			85, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1, 4, 4,
			4, 85, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, -1, -1
		});
		ref Table reference86 = ref NxS[85];
		reference86 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference87 = ref NxS[86];
		reference87 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 88, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 86, 4, 86, 86, 86, 86,
			4, 86, 21, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference88 = ref NxS[87];
		reference88 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 88, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 87, 4, 87, 87, 87, 87,
			4, 87, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference89 = ref NxS[88];
		reference89 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference90 = ref NxS[89];
		reference90 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 27, 27, 4, 27, 4, 88, 4,
			27, 4, 4, 27, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 90, 4, 90, 90, 90, 90,
			4, 90, 21, 4, 4, 27, 27, 27, 27, 27,
			27, 27, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference91 = ref NxS[90];
		reference91 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 28, 28, 4, 28, 4, 88, 4,
			28, 4, 4, 28, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 91, 4, 91, 91, 91, 91,
			4, 91, 21, 4, 4, 28, 28, 28, 28, 28,
			28, 28, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference92 = ref NxS[91];
		reference92 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 29, 29, 4, 29, 4, 88, 4,
			29, 4, 4, 29, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 92, 93, 92, 92, 92, 92,
			4, 92, 21, 4, 4, 29, 29, 29, 29, 29,
			29, 29, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference93 = ref NxS[92];
		reference93 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 30, 30, 4, 30, 4, 88, 4,
			30, 4, 4, 30, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 114, 4, 114, 114, 114, 114,
			4, 114, 21, 4, 4, 30, 30, 30, 30, 30,
			30, 30, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference94 = ref NxS[93];
		reference94 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 4, 4, 94, 95,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference95 = ref NxS[94];
		reference95 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 96, 4, 96, 96,
			96, 96, 4, 96, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference96 = ref NxS[95];
		reference96 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 4, 4, 96, 96,
			96, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference97 = ref NxS[96];
		reference97 = new Table(40, 47, 4, new short[47]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1, 4, 4, 97
		});
		ref Table reference98 = ref NxS[97];
		reference98 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 4, 4, 98, 98,
			98, 99, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference99 = ref NxS[98];
		reference99 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 100, 4, 100, 100,
			100, 100, 4, 100, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference100 = ref NxS[99];
		reference100 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 4, 4, 100, 100,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference101 = ref NxS[100];
		reference101 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 4, 4, 4, 4,
			4, 4, 101, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference102 = ref NxS[101];
		reference102 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 4, 4, 102, 102,
			103, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference103 = ref NxS[102];
		reference103 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 104, 4, 104, 104,
			104, 104, 4, 104, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference104 = ref NxS[103];
		reference104 = new Table(16, 48, 4, new short[48]
		{
			-1, -1, -1, -1, -1, 4, 4, 4, 104, 104,
			104, 104, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1
		});
		ref Table reference105 = ref NxS[104];
		reference105 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 142,
			-1, -1, -1, -1
		});
		ref Table reference106 = ref NxS[105];
		reference106 = new Table(30, 2, -1, new short[2] { 147, 106 });
		ref Table reference107 = ref NxS[106];
		reference107 = new Table(0, 0, -1, null);
		ref Table reference108 = ref NxS[107];
		reference108 = new Table(22, 10, -1, new short[10] { 108, -1, 108, 108, 108, 108, -1, 108, -1, 106 });
		ref Table reference109 = ref NxS[108];
		reference109 = new Table(22, 10, -1, new short[10] { 109, -1, 109, 109, 109, 109, -1, 109, -1, 106 });
		ref Table reference110 = ref NxS[109];
		reference110 = new Table(22, 10, -1, new short[10] { 110, -1, 110, 110, 110, 110, -1, 110, -1, 106 });
		ref Table reference111 = ref NxS[110];
		reference111 = new Table(22, 10, -1, new short[10] { 111, -1, 111, 111, 111, 111, -1, 111, -1, 106 });
		ref Table reference112 = ref NxS[111];
		reference112 = new Table(22, 10, -1, new short[10] { 112, -1, 112, 112, 112, 112, -1, 112, -1, 106 });
		ref Table reference113 = ref NxS[112];
		reference113 = new Table(22, 10, -1, new short[10] { 113, -1, 113, 113, 113, 113, -1, 113, -1, 106 });
		ref Table reference114 = ref NxS[113];
		reference114 = new Table(31, 1, -1, new short[1] { 106 });
		ref Table reference115 = ref NxS[114];
		reference115 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 31, 31, 4, 31, 4, 88, 4,
			31, 4, 4, 31, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 115, 4, 115, 115, 115, 115,
			4, 115, 21, 4, 4, 31, 31, 31, 31, 31,
			31, 31, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference116 = ref NxS[115];
		reference116 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 32, 32, 4, 32, 4, 88, 4,
			32, 4, 4, 32, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 116, 4, 116, 116, 116, 116,
			4, 116, 21, 4, 4, 32, 32, 32, 32, 32,
			32, 32, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference117 = ref NxS[116];
		reference117 = new Table(61, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 88, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 86, 33, 86, 86, 86, 86,
			4, 86, 21, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1, 4, 4,
			88
		});
		ref Table reference118 = ref NxS[117];
		reference118 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 118, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 118, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference119 = ref NxS[118];
		reference119 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 119, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 119, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference120 = ref NxS[119];
		reference120 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference121 = ref NxS[120];
		reference121 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 121, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			121, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference122 = ref NxS[121];
		reference122 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 122, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 122, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference123 = ref NxS[122];
		reference123 = new Table(36, 48, 4, new short[48]
		{
			123, 4, 4, 4, -1, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1, 4, 4,
			4, 123, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, -1, -1
		});
		ref Table reference124 = ref NxS[123];
		reference124 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference125 = ref NxS[124];
		reference125 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 125, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 125, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference126 = ref NxS[125];
		reference126 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 126, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 126, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference127 = ref NxS[126];
		reference127 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 127, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			127, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference128 = ref NxS[127];
		reference128 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 128, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 128, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference129 = ref NxS[128];
		reference129 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference130 = ref NxS[129];
		reference130 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference131 = ref NxS[130];
		reference131 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 131, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			131, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference132 = ref NxS[131];
		reference132 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference133 = ref NxS[132];
		reference133 = new Table(40, 45, 4, new short[45]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 136, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1, 136
		});
		ref Table reference134 = ref NxS[133];
		reference134 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference135 = ref NxS[134];
		reference135 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 135, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			135, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference136 = ref NxS[135];
		reference136 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference137 = ref NxS[136];
		reference137 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference138 = ref NxS[137];
		reference138 = new Table(61, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 138, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			138, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, -1
		});
		ref Table reference139 = ref NxS[138];
		reference139 = new Table(40, 44, 4, new short[44]
		{
			-1, 4, 4, 4, 4, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, -1, -1
		});
		ref Table reference140 = ref NxS[139];
		reference140 = new Table(61, 55, 4, new short[55]
		{
			23, 23, 1, 2, 3, 4, 5, 6, 7, 8,
			9, 4, 10, 5, 11, 12, 13, 4, 14, 15,
			16, 17, 18, 4, 19, 20, 19, 19, 19, 19,
			4, 19, 21, 4, 20, 5, 2, 3, 5, 9,
			5, 5, 22, 4, 4, 8, 12, 23, 4, 6,
			7, 4, 10, 11, 13
		});
		ref Table reference141 = ref NxS[140];
		reference141 = new Table(40, 24, 140, new short[24]
		{
			24, 141, 140, 140, 140, 140, 140, 140, 140, 140,
			140, 140, 140, 140, 140, 140, 140, 140, 140, 140,
			140, -1, -1, -1
		});
		ref Table reference142 = ref NxS[141];
		reference142 = new Table(39, 33, -1, new short[33]
		{
			140, 140, 140, 140, 140, 140, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, 140, -1, -1,
			-1, -1, 140
		});
		ref Table reference143 = ref NxS[142];
		reference143 = new Table(24, 6, -1, new short[6] { 143, 143, 143, 143, -1, 143 });
		ref Table reference144 = ref NxS[143];
		reference144 = new Table(22, 8, -1, new short[8] { 144, -1, 144, 144, 144, 144, -1, 144 });
		ref Table reference145 = ref NxS[144];
		reference145 = new Table(16, 1, -1, new short[1] { 145 });
		ref Table reference146 = ref NxS[145];
		reference146 = new Table(24, 6, -1, new short[6] { 146, 146, 146, 146, -1, 146 });
		ref Table reference147 = ref NxS[146];
		reference147 = new Table(22, 8, -1, new short[8] { 105, -1, 105, 105, 105, 105, -1, 105 });
		ref Table reference148 = ref NxS[147];
		reference148 = new Table(22, 8, -1, new short[8] { 107, -1, 107, 107, 107, 107, -1, 107 });
	}

	private int NextState(int qStat)
	{
		if (chr == -1)
		{
			if (qStat > 138 || qStat == currentStart)
			{
				return 0;
			}
			return currentStart;
		}
		int num = Map(chr) - NxS[qStat].min;
		if (num < 0)
		{
			num += 63;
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
			if (state > 138 || state == currentStart)
			{
				return 0;
			}
			return currentStart;
		}
		int num = Map(chr) - NxS[state].min;
		if (num < 0)
		{
			num += 63;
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
					if (flag && num > 138)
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
					if (state <= 138)
					{
						flag = true;
					}
				}
				if (state > 138)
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
				case 22:
					throw new ParseException(tokCol, $"unrecognized character or token '{yytext}'");
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
				case 13:
				case 20:
				case 21:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
				case 32:
				case 33:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 40:
				case 41:
				case 42:
				case 43:
				case 44:
				case 45:
				case 46:
				case 47:
				case 48:
				case 49:
				case 50:
				case 51:
				case 52:
				case 53:
				case 54:
				case 55:
				case 56:
				case 57:
				case 58:
				case 59:
				case 61:
				case 62:
				case 64:
				case 65:
				case 66:
				case 67:
				case 70:
				case 71:
				case 73:
				case 74:
				case 75:
				case 76:
				case 77:
				case 78:
				case 80:
				case 81:
				case 82:
				case 83:
				case 84:
				case 93:
				case 94:
				case 95:
				case 96:
				case 97:
				case 98:
				case 99:
				case 101:
				case 102:
				case 103:
				case 104:
				case 117:
				case 118:
				case 120:
				case 121:
				case 122:
				case 124:
				case 125:
				case 126:
				case 127:
				case 130:
				case 132:
				case 134:
				case 137:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 9;
				case 14:
					return 25;
				case 15:
					return 26;
				case 16:
					return 27;
				case 17:
					return 28;
				case 18:
					return 29;
				case 19:
				case 86:
				case 89:
				case 90:
				case 91:
				case 92:
				case 114:
				case 115:
				case 116:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 3;
				case 24:
					yylval = new ValueType
					{
						strValue = StringUtils.Unescape(yytext.Substring(1, yytext.Length - 2))
					};
					return 8;
				case 60:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 7;
				case 63:
					return 11;
				case 68:
					return 19;
				case 69:
					return 16;
				case 72:
					return 17;
				case 79:
					return 12;
				case 85:
					return 13;
				case 87:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 4;
				case 88:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 5;
				case 100:
				case 105:
				case 106:
				case 107:
				case 108:
				case 109:
				case 110:
				case 111:
				case 112:
				case 113:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 6;
				case 119:
					return 14;
				case 123:
					return 22;
				case 128:
					return 15;
				case 129:
					return 18;
				case 131:
					return 21;
				case 133:
					return 20;
				case 135:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 24;
				case 136:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 23;
				case 138:
					return 10;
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
			if (flag && next > 138)
			{
				SaveStateAndPos(ctx);
			}
			state = next;
			if (state == 0)
			{
				return Result.accept;
			}
			GetChr();
			flag = state <= 138;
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
