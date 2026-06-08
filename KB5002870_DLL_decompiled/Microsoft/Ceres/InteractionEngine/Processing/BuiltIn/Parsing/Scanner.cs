using System;
using System.IO;
using System.Reflection;
using Babel.ParserGenerator;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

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

	private const int maxAccept = 147;

	private const int initial = 148;

	private const int eofNum = 0;

	private const int goStart = -1;

	private const int INITIAL = 0;

	public ScanBuff buffer;

	private IErrorHandler handler;

	private int scState;

	private static int parserMax;

	private int state;

	private int currentStart = 148;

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
		if (chr < 122)
		{
			return map0[chr];
		}
		return 66;
	}

	static Scanner()
	{
		parserMax = GetMaxParseToken();
		startState = new int[2] { 148, 0 };
		map0 = new sbyte[122]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 73,
			72, 0, 0, 73, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 45, 67, 39, 68, 68, 68, 68, 65,
			16, 17, 69, 38, 18, 26, 36, 70, 30, 31,
			32, 33, 35, 35, 29, 29, 29, 29, 15, 71,
			71, 19, 46, 46, 46, 48, 46, 54, 47, 49,
			8, 56, 60, 50, 46, 61, 52, 51, 7, 53,
			59, 63, 13, 55, 34, 64, 46, 58, 62, 57,
			37, 46, 40, 66, 66, 66, 66, 2, 41, 11,
			1, 4, 43, 14, 23, 5, 66, 24, 9, 6,
			42, 10, 22, 27, 44, 12, 3, 28, 66, 21,
			25, 20
		};
		NxS = new Table[157];
		ref Table reference = ref NxS[0];
		reference = new Table(0, 0, 0, null);
		ref Table reference2 = ref NxS[1];
		reference2 = new Table(0, 0, -1, null);
		ref Table reference3 = ref NxS[2];
		reference3 = new Table(72, 52, 4, new short[52]
		{
			-1, -1, -1, 4, 135, 4, 136, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			135, 136
		});
		ref Table reference4 = ref NxS[3];
		reference4 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 129,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 129, 4, 4, -1
		});
		ref Table reference5 = ref NxS[4];
		reference5 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference6 = ref NxS[5];
		reference6 = new Table(63, 57, 4, new short[57]
		{
			117, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 116, 4,
			4, 4, 4, 4, 4, 4, -1, -1, -1, -1,
			-1, 4, 4, 4, 4, 4, 4, 4, 117, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			-1, 4, 4, 116, 4, 4, -1
		});
		ref Table reference7 = ref NxS[6];
		reference7 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 114,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 114, 4, 4, -1
		});
		ref Table reference8 = ref NxS[7];
		reference8 = new Table(72, 53, 4, new short[53]
		{
			-1, -1, -1, 4, 110, 4, 4, 111, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			110, 4, 111
		});
		ref Table reference9 = ref NxS[8];
		reference9 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			105, 4, 4, 4, 106, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 105,
			4, 4, 4, 4, 4, 106, 4, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference10 = ref NxS[9];
		reference10 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 96, 4, 97, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			96, 4, 4, 4, 97, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference11 = ref NxS[10];
		reference11 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 91,
			4, 4, 4, 4, 4, 92, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 91, 4, 92, -1
		});
		ref Table reference12 = ref NxS[11];
		reference12 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 87, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 87, 4, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference13 = ref NxS[12];
		reference13 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 73, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 73, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference14 = ref NxS[13];
		reference14 = new Table(72, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 68, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			68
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
		reference20 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 64, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 64, 4, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference21 = ref NxS[20];
		reference21 = new Table(39, 59, 4, new short[59]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 59, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1, 4, 4, 4, 59
		});
		ref Table reference22 = ref NxS[21];
		reference22 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 55, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 55, -1
		});
		ref Table reference23 = ref NxS[22];
		reference23 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 28, 28, 28, 28, 28, 4, 28, 24, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference24 = ref NxS[23];
		reference24 = new Table(72, 54, 4, new short[54]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 30, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 31, 31, 31, 31, 31, 4, 31, 24, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 4, 30
		});
		ref Table reference25 = ref NxS[24];
		reference25 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 29, 29, 29, 29, 29, 4, 29, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference26 = ref NxS[25];
		reference26 = new Table(39, 36, 149, new short[36]
		{
			-1, 150, 149, 149, 149, 149, 149, 149, 149, 149,
			149, 149, 149, 149, 149, 149, 149, 149, 149, 149,
			149, 149, 149, 149, 149, 149, 149, 149, 149, 149,
			149, 149, 149, -1, -1, -1
		});
		ref Table reference27 = ref NxS[26];
		reference27 = new Table(0, 0, -1, null);
		ref Table reference28 = ref NxS[27];
		reference28 = new Table(0, 0, -1, null);
		ref Table reference29 = ref NxS[28];
		reference29 = new Table(72, 54, 4, new short[54]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 30, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 28, 28, 28, 28, 28, 4, 28, 24, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 4, 30
		});
		ref Table reference30 = ref NxS[29];
		reference30 = new Table(72, 54, 4, new short[54]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 30, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 29, 29, 29, 29, 29, 4, 29, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 4, 30
		});
		ref Table reference31 = ref NxS[30];
		reference31 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference32 = ref NxS[31];
		reference32 = new Table(72, 54, 4, new short[54]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 30, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 32, 32, 32, 32, 32, 4, 32, 24, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 4, 30
		});
		ref Table reference33 = ref NxS[32];
		reference33 = new Table(72, 54, 4, new short[54]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 30, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 33, 33, 33, 33, 33, 4, 33, 24, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 4, 30
		});
		ref Table reference34 = ref NxS[33];
		reference34 = new Table(72, 54, 4, new short[54]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 30, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 34, 4,
			4, 28, 28, 28, 28, 28, 4, 28, 24, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 4, 30
		});
		ref Table reference35 = ref NxS[34];
		reference35 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 35, 36, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference36 = ref NxS[35];
		reference36 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 37, 37, 37, 37, 37, 4, 37, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference37 = ref NxS[36];
		reference37 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 37, 37, 37, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference38 = ref NxS[37];
		reference38 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 38, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference39 = ref NxS[38];
		reference39 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 39, 39, 39, 40, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference40 = ref NxS[39];
		reference40 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 41, 41, 41, 41, 41, 4, 41, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference41 = ref NxS[40];
		reference41 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 41, 41, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference42 = ref NxS[41];
		reference42 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 42, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference43 = ref NxS[42];
		reference43 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 43, 43, 44, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference44 = ref NxS[43];
		reference44 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 45, 45, 45, 45, 45, 4, 45, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference45 = ref NxS[44];
		reference45 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 45, 45, 45, 45, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference46 = ref NxS[45];
		reference46 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 151, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference47 = ref NxS[46];
		reference47 = new Table(36, 2, -1, new short[2] { 156, 47 });
		ref Table reference48 = ref NxS[47];
		reference48 = new Table(0, 0, -1, null);
		ref Table reference49 = ref NxS[48];
		reference49 = new Table(29, 9, -1, new short[9] { 49, 49, 49, 49, 49, -1, 49, -1, 47 });
		ref Table reference50 = ref NxS[49];
		reference50 = new Table(29, 9, -1, new short[9] { 50, 50, 50, 50, 50, -1, 50, -1, 47 });
		ref Table reference51 = ref NxS[50];
		reference51 = new Table(29, 9, -1, new short[9] { 51, 51, 51, 51, 51, -1, 51, -1, 47 });
		ref Table reference52 = ref NxS[51];
		reference52 = new Table(29, 9, -1, new short[9] { 52, 52, 52, 52, 52, -1, 52, -1, 47 });
		ref Table reference53 = ref NxS[52];
		reference53 = new Table(29, 9, -1, new short[9] { 53, 53, 53, 53, 53, -1, 53, -1, 47 });
		ref Table reference54 = ref NxS[53];
		reference54 = new Table(29, 9, -1, new short[9] { 54, 54, 54, 54, 54, -1, 54, -1, 47 });
		ref Table reference55 = ref NxS[54];
		reference55 = new Table(37, 1, -1, new short[1] { 47 });
		ref Table reference56 = ref NxS[55];
		reference56 = new Table(72, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 56, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			56
		});
		ref Table reference57 = ref NxS[56];
		reference57 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 57,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 57, 4, 4, -1
		});
		ref Table reference58 = ref NxS[57];
		reference58 = new Table(61, 59, 4, new short[59]
		{
			58, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, -1, -1, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, -1, -1, 4, 4, 4, 4, 58, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference59 = ref NxS[58];
		reference59 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference60 = ref NxS[59];
		reference60 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 60, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 60, -1
		});
		ref Table reference61 = ref NxS[60];
		reference61 = new Table(72, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 61, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			61
		});
		ref Table reference62 = ref NxS[61];
		reference62 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 62, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 62, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference63 = ref NxS[62];
		reference63 = new Table(72, 52, 4, new short[52]
		{
			-1, -1, -1, 4, 4, 4, 63, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 63
		});
		ref Table reference64 = ref NxS[63];
		reference64 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference65 = ref NxS[64];
		reference65 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 65, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 65, -1
		});
		ref Table reference66 = ref NxS[65];
		reference66 = new Table(72, 50, 4, new short[50]
		{
			-1, -1, -1, 66, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 66
		});
		ref Table reference67 = ref NxS[66];
		reference67 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 67, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 67, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference68 = ref NxS[67];
		reference68 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference69 = ref NxS[68];
		reference69 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 69,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 69, 4, 4, -1
		});
		ref Table reference70 = ref NxS[69];
		reference70 = new Table(39, 60, 4, new short[60]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 70, 4, 4,
			4, 4, 71, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 70,
			-1, -1, -1, -1, -1, 4, 4, 4, 4, 71
		});
		ref Table reference71 = ref NxS[70];
		reference71 = new Table(72, 52, 4, new short[52]
		{
			-1, -1, -1, 4, 4, 4, 72, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 72
		});
		ref Table reference72 = ref NxS[71];
		reference72 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference73 = ref NxS[72];
		reference73 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference74 = ref NxS[73];
		reference74 = new Table(72, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 74, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 75, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 75, -1, 4, 4,
			74
		});
		ref Table reference75 = ref NxS[74];
		reference75 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 79, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 79, -1
		});
		ref Table reference76 = ref NxS[75];
		reference76 = new Table(72, 53, 4, new short[53]
		{
			-1, -1, -1, 4, 4, 4, 4, 76, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 76
		});
		ref Table reference77 = ref NxS[76];
		reference77 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 77,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 77, 4, 4, -1
		});
		ref Table reference78 = ref NxS[77];
		reference78 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 78, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 78,
			-1, -1, -1, -1, -1
		});
		ref Table reference79 = ref NxS[78];
		reference79 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference80 = ref NxS[79];
		reference80 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 80, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 80, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference81 = ref NxS[80];
		reference81 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 81, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 81, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference82 = ref NxS[81];
		reference82 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 82, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference83 = ref NxS[82];
		reference83 = new Table(39, 57, 4, new short[57]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 83,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1, 4, 83
		});
		ref Table reference84 = ref NxS[83];
		reference84 = new Table(72, 53, 4, new short[53]
		{
			-1, -1, -1, 4, 4, 4, 4, 84, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 84
		});
		ref Table reference85 = ref NxS[84];
		reference85 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 85, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 85, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference86 = ref NxS[85];
		reference86 = new Table(39, 59, 4, new short[59]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 86, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1, 4, 4, 4, 86
		});
		ref Table reference87 = ref NxS[86];
		reference87 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference88 = ref NxS[87];
		reference88 = new Table(64, 56, 4, new short[56]
		{
			88, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1, -1, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 88, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, -1
		});
		ref Table reference89 = ref NxS[88];
		reference89 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 89,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 89, 4, 4, -1
		});
		ref Table reference90 = ref NxS[89];
		reference90 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 90, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 90, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference91 = ref NxS[90];
		reference91 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference92 = ref NxS[91];
		reference92 = new Table(72, 52, 4, new short[52]
		{
			-1, -1, -1, 4, 4, 4, 93, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 93
		});
		ref Table reference93 = ref NxS[92];
		reference93 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference94 = ref NxS[93];
		reference94 = new Table(72, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 94, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			94
		});
		ref Table reference95 = ref NxS[94];
		reference95 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 95, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 95, -1
		});
		ref Table reference96 = ref NxS[95];
		reference96 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference97 = ref NxS[96];
		reference97 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 101, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 101, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference98 = ref NxS[97];
		reference98 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 98, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 98, 4, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference99 = ref NxS[98];
		reference99 = new Table(72, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 99, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			99
		});
		ref Table reference100 = ref NxS[99];
		reference100 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 100, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 100, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference101 = ref NxS[100];
		reference101 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference102 = ref NxS[101];
		reference102 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 102, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 102, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference103 = ref NxS[102];
		reference103 = new Table(72, 52, 4, new short[52]
		{
			-1, -1, -1, 4, 4, 4, 103, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 103
		});
		ref Table reference104 = ref NxS[103];
		reference104 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 104, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 104, -1
		});
		ref Table reference105 = ref NxS[104];
		reference105 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference106 = ref NxS[105];
		reference106 = new Table(72, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 108, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			108
		});
		ref Table reference107 = ref NxS[106];
		reference107 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 107, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 107, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference108 = ref NxS[107];
		reference108 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference109 = ref NxS[108];
		reference109 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 109, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 109, -1
		});
		ref Table reference110 = ref NxS[109];
		reference110 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference111 = ref NxS[110];
		reference111 = new Table(62, 58, 4, new short[58]
		{
			113, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 113, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference112 = ref NxS[111];
		reference112 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 112,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 112, 4, 4, -1
		});
		ref Table reference113 = ref NxS[112];
		reference113 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference114 = ref NxS[113];
		reference114 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference115 = ref NxS[114];
		reference115 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 115, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 115, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference116 = ref NxS[115];
		reference116 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference117 = ref NxS[116];
		reference117 = new Table(72, 50, 4, new short[50]
		{
			-1, -1, -1, 122, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 122
		});
		ref Table reference118 = ref NxS[117];
		reference118 = new Table(64, 56, 4, new short[56]
		{
			118, 4, 4, 4, 4, 4, 4, 4, -1, -1,
			-1, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, -1, -1, -1, -1, -1,
			4, 4, 4, 4, 4, 4, 4, 4, 118, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, -1,
			4, 4, 4, 4, 4, -1
		});
		ref Table reference119 = ref NxS[118];
		reference119 = new Table(72, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 119, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			119
		});
		ref Table reference120 = ref NxS[119];
		reference120 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 120, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 120, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference121 = ref NxS[120];
		reference121 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 121, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 121, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference122 = ref NxS[121];
		reference122 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference123 = ref NxS[122];
		reference123 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 123, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 123, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference124 = ref NxS[123];
		reference124 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 124, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference125 = ref NxS[124];
		reference125 = new Table(39, 57, 4, new short[57]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 125,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1, 4, 125
		});
		ref Table reference126 = ref NxS[125];
		reference126 = new Table(72, 53, 4, new short[53]
		{
			-1, -1, -1, 4, 4, 4, 4, 126, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 126
		});
		ref Table reference127 = ref NxS[126];
		reference127 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 127, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 127, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference128 = ref NxS[127];
		reference128 = new Table(39, 59, 4, new short[59]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 128, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1, 4, 4, 4, 128
		});
		ref Table reference129 = ref NxS[128];
		reference129 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference130 = ref NxS[129];
		reference130 = new Table(39, 56, 4, new short[56]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 130, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 131, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 130, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1, 131
		});
		ref Table reference131 = ref NxS[130];
		reference131 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 132,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 132, 4, 4, -1
		});
		ref Table reference132 = ref NxS[131];
		reference132 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference133 = ref NxS[132];
		reference133 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 133, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 133, 4, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference134 = ref NxS[133];
		reference134 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 134, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 134, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference135 = ref NxS[134];
		reference135 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference136 = ref NxS[135];
		reference136 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 142, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 142, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference137 = ref NxS[136];
		reference137 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 4, 4, 137, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 137, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference138 = ref NxS[137];
		reference138 = new Table(72, 53, 4, new short[53]
		{
			-1, -1, -1, 4, 4, 4, 4, 138, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 138
		});
		ref Table reference139 = ref NxS[138];
		reference139 = new Table(72, 54, 4, new short[54]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 139, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 4, 139
		});
		ref Table reference140 = ref NxS[139];
		reference140 = new Table(72, 51, 4, new short[51]
		{
			-1, -1, -1, 4, 140, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			140
		});
		ref Table reference141 = ref NxS[140];
		reference141 = new Table(39, 55, 4, new short[55]
		{
			-1, 4, 4, 4, 4, 4, -1, 4, 4, 4,
			4, 4, 4, 141, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, -1, -1, -1, 4, 4, 4, 4,
			4, 4, 4, 4, 141, 4, 4, 4, 4, 4,
			-1, -1, -1, -1, -1
		});
		ref Table reference142 = ref NxS[141];
		reference142 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference143 = ref NxS[142];
		reference143 = new Table(72, 52, 4, new short[52]
		{
			-1, -1, -1, 4, 4, 4, 143, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 143
		});
		ref Table reference144 = ref NxS[143];
		reference144 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 144, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 144, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference145 = ref NxS[144];
		reference145 = new Table(72, 53, 4, new short[53]
		{
			-1, -1, -1, 4, 4, 4, 4, 145, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 145
		});
		ref Table reference146 = ref NxS[145];
		reference146 = new Table(72, 54, 4, new short[54]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 146, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 4, 4, 146
		});
		ref Table reference147 = ref NxS[146];
		reference147 = new Table(72, 52, 4, new short[52]
		{
			-1, -1, -1, 4, 4, 4, 147, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1, 4, 4,
			4, 147
		});
		ref Table reference148 = ref NxS[147];
		reference148 = new Table(72, 48, 4, new short[48]
		{
			-1, -1, -1, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, -1, -1, -1,
			-1, -1, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, -1, 4, 4, 4, 4, 4, -1
		});
		ref Table reference149 = ref NxS[148];
		reference149 = new Table(72, 65, 4, new short[65]
		{
			26, 26, 1, 2, 3, 4, 5, 6, 7, 8,
			9, 4, 10, 11, 12, 13, 4, 14, 15, 16,
			17, 18, 4, 19, 20, 4, 4, 21, 22, 4,
			4, 23, 23, 23, 23, 23, 4, 23, 24, 4,
			22, 25, 4, 4, 8, 9, 13, 26, 4, 2,
			3, 5, 6, 7, 4, 10, 11, 12, 4, 4,
			19, 20, 4, 4, 21
		});
		ref Table reference150 = ref NxS[149];
		reference150 = new Table(39, 36, 149, new short[36]
		{
			27, 150, 149, 149, 149, 149, 149, 149, 149, 149,
			149, 149, 149, 149, 149, 149, 149, 149, 149, 149,
			149, 149, 149, 149, 149, 149, 149, 149, 149, 149,
			149, 149, 149, -1, -1, -1
		});
		ref Table reference151 = ref NxS[150];
		reference151 = new Table(39, 39, -1, new short[39]
		{
			149, 149, 149, 149, 149, 149, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, 149, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, 149
		});
		ref Table reference152 = ref NxS[151];
		reference152 = new Table(30, 6, -1, new short[6] { 152, 152, 152, 152, -1, 152 });
		ref Table reference153 = ref NxS[152];
		reference153 = new Table(29, 7, -1, new short[7] { 153, 153, 153, 153, 153, -1, 153 });
		ref Table reference154 = ref NxS[153];
		reference154 = new Table(15, 1, -1, new short[1] { 154 });
		ref Table reference155 = ref NxS[154];
		reference155 = new Table(30, 6, -1, new short[6] { 155, 155, 155, 155, -1, 155 });
		ref Table reference156 = ref NxS[155];
		reference156 = new Table(29, 7, -1, new short[7] { 46, 46, 46, 46, 46, -1, 46 });
		ref Table reference157 = ref NxS[156];
		reference157 = new Table(29, 7, -1, new short[7] { 48, 48, 48, 48, 48, -1, 48 });
	}

	private int NextState(int qStat)
	{
		if (chr == -1)
		{
			if (qStat > 147 || qStat == currentStart)
			{
				return 0;
			}
			return currentStart;
		}
		int num = Map(chr) - NxS[qStat].min;
		if (num < 0)
		{
			num += 74;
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
			if (state > 147 || state == currentStart)
			{
				return 0;
			}
			return currentStart;
		}
		int num = Map(chr) - NxS[state].min;
		if (num < 0)
		{
			num += 74;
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
					if (flag && num > 147)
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
					if (state <= 147)
					{
						flag = true;
					}
				}
				if (state > 147)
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
				case 25:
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
				case 19:
				case 20:
				case 21:
				case 22:
				case 24:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 40:
				case 42:
				case 43:
				case 44:
				case 45:
				case 55:
				case 56:
				case 57:
				case 59:
				case 60:
				case 61:
				case 62:
				case 64:
				case 65:
				case 66:
				case 68:
				case 69:
				case 70:
				case 73:
				case 74:
				case 75:
				case 76:
				case 77:
				case 79:
				case 80:
				case 81:
				case 82:
				case 83:
				case 84:
				case 85:
				case 87:
				case 88:
				case 89:
				case 91:
				case 93:
				case 94:
				case 96:
				case 97:
				case 98:
				case 99:
				case 101:
				case 102:
				case 103:
				case 105:
				case 106:
				case 108:
				case 110:
				case 111:
				case 114:
				case 116:
				case 117:
				case 118:
				case 119:
				case 120:
				case 122:
				case 123:
				case 124:
				case 125:
				case 126:
				case 127:
				case 129:
				case 132:
				case 133:
				case 135:
				case 136:
				case 137:
				case 138:
				case 139:
				case 140:
				case 142:
				case 143:
				case 144:
				case 145:
				case 146:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 8;
				case 14:
					return 33;
				case 15:
					return 34;
				case 16:
					return 35;
				case 17:
					return 36;
				case 18:
					return 37;
				case 23:
				case 28:
				case 31:
				case 32:
				case 33:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 3;
				case 27:
					yylval = new ValueType
					{
						strValue = StringUtils.Unescape(yytext.Substring(1, yytext.Length - 2))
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
					return 5;
				case 41:
				case 46:
				case 47:
				case 48:
				case 49:
				case 50:
				case 51:
				case 52:
				case 53:
				case 54:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 6;
				case 58:
					return 20;
				case 63:
					return 29;
				case 67:
					return 17;
				case 71:
					return 19;
				case 72:
					return 30;
				case 78:
					return 13;
				case 86:
					return 26;
				case 90:
					return 24;
				case 92:
					return 18;
				case 95:
					return 22;
				case 100:
					return 10;
				case 104:
					return 28;
				case 107:
					return 23;
				case 109:
					return 21;
				case 112:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 32;
				case 113:
					yylval = new ValueType
					{
						strValue = yytext
					};
					return 31;
				case 115:
					return 9;
				case 121:
					return 25;
				case 128:
					return 27;
				case 130:
					return 14;
				case 131:
					return 16;
				case 134:
					return 15;
				case 141:
					return 11;
				case 147:
					return 12;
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
			if (flag && next > 147)
			{
				SaveStateAndPos(ctx);
			}
			state = next;
			if (state == 0)
			{
				return Result.accept;
			}
			GetChr();
			flag = state <= 147;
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
