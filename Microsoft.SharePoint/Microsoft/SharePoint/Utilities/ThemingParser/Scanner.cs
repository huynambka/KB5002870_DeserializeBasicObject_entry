using System;
using System.Reflection;

namespace Microsoft.SharePoint.Utilities.ThemingParser
{
	// Token: 0x02002CB0 RID: 11440
	internal sealed class Scanner : ScanBase, IColorScan
	{
		// Token: 0x0601BC00 RID: 113664 RVA: 0x0096EADC File Offset: 0x0096CCDC
		private static int GetMaxParseToken()
		{
			FieldInfo field = typeof(Tokens).GetField("maxParseToken");
			if (!(field == null))
			{
				return (int)field.GetValue(null);
			}
			return int.MaxValue;
		}

		// Token: 0x170090CC RID: 37068
		// (get) Token: 0x0601BC01 RID: 113665 RVA: 0x0096EB19 File Offset: 0x0096CD19
		// (set) Token: 0x0601BC02 RID: 113666 RVA: 0x0096EB21 File Offset: 0x0096CD21
		protected override int CurrentSc
		{
			get
			{
				return this.scState;
			}
			set
			{
				this.scState = value;
				this.currentStart = Scanner.startState[value];
			}
		}

		// Token: 0x0601BC03 RID: 113667 RVA: 0x0096EB37 File Offset: 0x0096CD37
		private sbyte Map(int chr)
		{
			if (chr < 128)
			{
				return Scanner.map0[chr];
			}
			if (chr < 256)
			{
				return 16;
			}
			return 4;
		}

		// Token: 0x0601BC04 RID: 113668 RVA: 0x0096F580 File Offset: 0x0096D780
		static Scanner()
		{
			int[] array = new int[2];
			array[0] = 36;
			Scanner.startState = array;
			Scanner.map0 = new sbyte[]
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
			Scanner.NxS = new Scanner.Table[126];
			Scanner.NxS[0] = new Scanner.Table(0, 0, 0, null);
			Scanner.NxS[1] = new Scanner.Table(0, 0, -1, null);
			Scanner.NxS[2] = new Scanner.Table(2, 1, -1, new sbyte[] { 124 });
			Scanner.NxS[3] = new Scanner.Table(0, 8, 115, new sbyte[] { -1, 115, 115, 34, 115, 116, -1, -1 });
			Scanner.NxS[4] = new Scanner.Table(27, 29, 4, new sbyte[]
			{
				-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
				4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
				-1, -1, 4, 4, 4, -1, -1, -1, -1
			});
			Scanner.NxS[5] = new Scanner.Table(0, 11, 106, new sbyte[]
			{
				-1, 106, 106, 106, 106, 107, -1, -1, 106, 106,
				34
			});
			Scanner.NxS[6] = new Scanner.Table(27, 29, 4, new sbyte[]
			{
				-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
				4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
				-1, -1, 4, 30, 4, -1, -1, -1, -1
			});
			Scanner.NxS[7] = new Scanner.Table(27, 29, 4, new sbyte[]
			{
				-1, -1, -1, 25, 4, -1, -1, -1, -1, -1,
				4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
				-1, -1, 4, 4, 4, -1, -1, -1, -1
			});
			Scanner.NxS[8] = new Scanner.Table(0, 0, -1, null);
			Scanner.NxS[9] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
				4, 14, 4, 4, 4, 4, 4, 4, 4, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[10] = new Scanner.Table(0, 0, -1, null);
			Scanner.NxS[11] = new Scanner.Table(8, 28, -1, new sbyte[]
			{
				37, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				37, -1, -1, -1, -1, 37, -1, -1, -1, -1,
				-1, -1, -1, 37, 37, -1, -1, 37
			});
			Scanner.NxS[12] = new Scanner.Table(8, 28, -1, new sbyte[]
			{
				39, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				39, -1, -1, -1, -1, 39, -1, -1, -1, -1,
				-1, -1, -1, 39, 39, -1, -1, 39
			});
			Scanner.NxS[13] = new Scanner.Table(0, 0, -1, null);
			Scanner.NxS[14] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
				4, 4, 15, 4, 4, 4, 4, 4, 4, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[15] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
				4, 4, 4, 16, 4, 4, 4, 4, 4, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[16] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
				4, 4, 4, 4, 17, 4, 4, 4, 4, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[17] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
				18, 4, 4, 4, 4, 4, 4, 4, 4, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[18] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
				4, 4, 4, 4, 4, 19, 4, 4, 4, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[19] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
				4, 4, 4, 4, 4, 4, 20, 4, 4, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[20] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
				4, 4, 4, 4, 4, 4, 4, 21, 4, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[21] = new Scanner.Table(27, 29, 4, new sbyte[]
			{
				-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
				4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
				-1, -1, 4, 4, 22, -1, -1, -1, -1
			});
			Scanner.NxS[22] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, -1, -1, -1, -1,
				4, 4, 4, 4, 4, 4, 4, 4, 23, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[23] = new Scanner.Table(27, 29, 4, new sbyte[]
			{
				24, -1, -1, 4, 4, -1, -1, -1, -1, -1,
				4, 41, -1, -1, -1, -1, -1, 41, 41, 4,
				41, -1, 4, 4, 4, -1, -1, -1, -1
			});
			Scanner.NxS[24] = new Scanner.Table(15, 1, 24, new sbyte[] { -1 });
			Scanner.NxS[25] = new Scanner.Table(27, 29, 4, new sbyte[]
			{
				-1, -1, -1, 4, 26, -1, -1, -1, -1, -1,
				4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
				-1, -1, 4, 4, 4, -1, -1, -1, -1
			});
			Scanner.NxS[26] = new Scanner.Table(8, 30, -1, new sbyte[]
			{
				4, -1, -1, 4, 4, 4, 42, -1, -1, -1,
				4, 4, 4, 4, 4, 27, 4, 4, 4, -1,
				-1, -1, 4, 4, -1, -1, -1, -1, -1, 4
			});
			Scanner.NxS[27] = new Scanner.Table(27, 29, 4, new sbyte[]
			{
				-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
				4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
				-1, -1, 4, 4, 4, 43, -1, -1, -1
			});
			Scanner.NxS[28] = new Scanner.Table(0, 0, -1, null);
			Scanner.NxS[29] = new Scanner.Table(0, 0, -1, null);
			Scanner.NxS[30] = new Scanner.Table(27, 29, 4, new sbyte[]
			{
				-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
				4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
				-1, -1, 4, 4, 31, -1, -1, -1, -1
			});
			Scanner.NxS[31] = new Scanner.Table(27, 29, 4, new sbyte[]
			{
				-1, -1, -1, 4, 4, -1, -1, -1, -1, -1,
				4, -1, -1, -1, -1, -1, -1, -1, -1, 4,
				-1, -1, 4, 4, 4, 77, -1, -1, -1
			});
			Scanner.NxS[32] = new Scanner.Table(0, 0, -1, null);
			Scanner.NxS[33] = new Scanner.Table(0, 18, 78, new sbyte[]
			{
				82, 78, 78, -1, -1, 80, 82, 82, 78, 82,
				-1, 78, 78, 78, -1, 78, 78, 32
			});
			Scanner.NxS[34] = new Scanner.Table(0, 0, -1, null);
			Scanner.NxS[35] = new Scanner.Table(0, 0, -1, null);
			Scanner.NxS[36] = new Scanner.Table(27, 30, 4, new sbyte[]
			{
				10, 1, 11, 4, 4, 1, 1, 1, 1, 1,
				4, 1, 2, 1, 3, 1, 1, -1, 1, 4,
				1, 5, 6, 7, 4, 1, 8, 1, 1, 9
			});
			Scanner.NxS[37] = new Scanner.Table(8, 28, -1, new sbyte[]
			{
				38, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				38, -1, -1, -1, -1, 38, -1, -1, -1, -1,
				-1, -1, -1, 38, 38, -1, -1, 38
			});
			Scanner.NxS[38] = new Scanner.Table(8, 28, -1, new sbyte[]
			{
				12, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				12, -1, -1, -1, -1, 12, -1, -1, -1, -1,
				-1, -1, -1, 12, 12, -1, -1, 12
			});
			Scanner.NxS[39] = new Scanner.Table(8, 28, -1, new sbyte[]
			{
				40, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				40, -1, -1, -1, -1, 40, -1, -1, -1, -1,
				-1, -1, -1, 40, 40, -1, -1, 40
			});
			Scanner.NxS[40] = new Scanner.Table(8, 28, -1, new sbyte[]
			{
				13, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				13, -1, -1, -1, -1, 13, -1, -1, -1, -1,
				-1, -1, -1, 13, 13, -1, -1, 13
			});
			Scanner.NxS[41] = new Scanner.Table(27, 21, -1, new sbyte[]
			{
				24, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				-1, 41, -1, -1, -1, -1, -1, 41, 41, -1,
				41
			});
			Scanner.NxS[42] = new Scanner.Table(32, 16, -1, new sbyte[]
			{
				63, -1, -1, 63, -1, -1, 42, -1, -1, -1,
				-1, -1, 42, 42, -1, 42
			});
			Scanner.NxS[43] = new Scanner.Table(32, 16, -1, new sbyte[]
			{
				44, -1, -1, 44, -1, -1, 43, -1, -1, -1,
				-1, -1, 43, 43, -1, 43
			});
			Scanner.NxS[44] = new Scanner.Table(32, 4, -1, new sbyte[] { 45, 46, 47, 45 });
			Scanner.NxS[45] = new Scanner.Table(32, 4, -1, new sbyte[] { 62, 46, 47, 62 });
			Scanner.NxS[46] = new Scanner.Table(34, 1, -1, new sbyte[] { 47 });
			Scanner.NxS[47] = new Scanner.Table(32, 16, -1, new sbyte[]
			{
				48, -1, -1, 48, -1, -1, 47, -1, -1, -1,
				-1, -1, 47, 47, -1, 47
			});
			Scanner.NxS[48] = new Scanner.Table(32, 4, -1, new sbyte[] { 49, 50, 51, 49 });
			Scanner.NxS[49] = new Scanner.Table(32, 4, -1, new sbyte[] { 61, 50, 51, 61 });
			Scanner.NxS[50] = new Scanner.Table(34, 1, -1, new sbyte[] { 51 });
			Scanner.NxS[51] = new Scanner.Table(32, 16, -1, new sbyte[]
			{
				52, -1, -1, 52, -1, -1, 51, -1, -1, -1,
				-1, -1, 51, 51, -1, 51
			});
			Scanner.NxS[52] = new Scanner.Table(32, 4, -1, new sbyte[] { 53, 54, 55, 53 });
			Scanner.NxS[53] = new Scanner.Table(32, 4, -1, new sbyte[] { 60, 54, 55, 60 });
			Scanner.NxS[54] = new Scanner.Table(34, 1, -1, new sbyte[] { 55 });
			Scanner.NxS[55] = new Scanner.Table(32, 16, -1, new sbyte[]
			{
				56, -1, -1, 57, 58, -1, 55, -1, -1, -1,
				-1, -1, 55, 55, -1, 55
			});
			Scanner.NxS[56] = new Scanner.Table(32, 24, -1, new sbyte[]
			{
				56, -1, -1, 56, -1, -1, 59, -1, -1, -1,
				-1, -1, 59, 59, -1, 59, -1, -1, -1, -1,
				-1, -1, -1, 28
			});
			Scanner.NxS[57] = new Scanner.Table(32, 24, -1, new sbyte[]
			{
				56, -1, -1, 56, 58, -1, 59, -1, -1, -1,
				-1, -1, 59, 59, -1, 59, -1, -1, -1, -1,
				-1, -1, -1, 28
			});
			Scanner.NxS[58] = new Scanner.Table(32, 4, -1, new sbyte[] { 56, -1, -1, 56 });
			Scanner.NxS[59] = new Scanner.Table(0, 18, -1, new sbyte[]
			{
				59, -1, -1, -1, -1, -1, 59, 59, -1, 59,
				-1, -1, -1, -1, -1, -1, -1, 28
			});
			Scanner.NxS[60] = new Scanner.Table(33, 2, -1, new sbyte[] { 54, 55 });
			Scanner.NxS[61] = new Scanner.Table(33, 2, -1, new sbyte[] { 50, 51 });
			Scanner.NxS[62] = new Scanner.Table(33, 2, -1, new sbyte[] { 46, 47 });
			Scanner.NxS[63] = new Scanner.Table(32, 4, -1, new sbyte[] { 64, 65, 66, 64 });
			Scanner.NxS[64] = new Scanner.Table(32, 4, -1, new sbyte[] { 76, 65, 66, 76 });
			Scanner.NxS[65] = new Scanner.Table(34, 1, -1, new sbyte[] { 66 });
			Scanner.NxS[66] = new Scanner.Table(32, 16, -1, new sbyte[]
			{
				67, -1, -1, 67, -1, -1, 66, -1, -1, -1,
				-1, -1, 66, 66, -1, 66
			});
			Scanner.NxS[67] = new Scanner.Table(32, 4, -1, new sbyte[] { 68, 69, 70, 68 });
			Scanner.NxS[68] = new Scanner.Table(32, 4, -1, new sbyte[] { 75, 69, 70, 75 });
			Scanner.NxS[69] = new Scanner.Table(34, 1, -1, new sbyte[] { 70 });
			Scanner.NxS[70] = new Scanner.Table(32, 16, -1, new sbyte[]
			{
				71, -1, -1, 71, -1, -1, 70, -1, -1, -1,
				-1, -1, 70, 70, -1, 70
			});
			Scanner.NxS[71] = new Scanner.Table(32, 24, -1, new sbyte[]
			{
				73, 72, -1, 73, -1, -1, 72, -1, -1, -1,
				-1, -1, 72, 72, -1, 72, -1, -1, -1, -1,
				-1, -1, -1, 29
			});
			Scanner.NxS[72] = new Scanner.Table(0, 18, -1, new sbyte[]
			{
				72, -1, -1, -1, -1, -1, 72, 72, -1, 72,
				-1, -1, -1, -1, -1, -1, -1, 29
			});
			Scanner.NxS[73] = new Scanner.Table(32, 24, -1, new sbyte[]
			{
				74, 72, -1, 74, -1, -1, 72, -1, -1, -1,
				-1, -1, 72, 72, -1, 72, -1, -1, -1, -1,
				-1, -1, -1, 29
			});
			Scanner.NxS[74] = new Scanner.Table(33, 23, -1, new sbyte[]
			{
				72, -1, -1, -1, -1, 72, -1, -1, -1, -1,
				-1, 72, 72, -1, 72, -1, -1, -1, -1, -1,
				-1, -1, 29
			});
			Scanner.NxS[75] = new Scanner.Table(33, 2, -1, new sbyte[] { 69, 70 });
			Scanner.NxS[76] = new Scanner.Table(33, 2, -1, new sbyte[] { 65, 66 });
			Scanner.NxS[77] = new Scanner.Table(0, 18, 78, new sbyte[]
			{
				77, 78, 78, 79, -1, 80, 77, 77, 78, 77,
				81, 78, 78, 78, -1, 78, 78, 32
			});
			Scanner.NxS[78] = new Scanner.Table(0, 18, 78, new sbyte[]
			{
				82, 78, 78, -1, -1, 80, 82, 82, 78, 82,
				-1, 78, 78, 78, -1, 78, 78, 32
			});
			Scanner.NxS[79] = new Scanner.Table(0, 8, 79, new sbyte[] { -1, 79, 79, 82, 79, 98, -1, -1 });
			Scanner.NxS[80] = new Scanner.Table(17, 30, 78, new sbyte[]
			{
				33, 91, 78, 78, 78, 78, 91, 78, 78, 78,
				78, 78, 78, 78, 91, 91, 78, 78, 91, 78,
				78, 82, 78, 78, 78, 78, 80, 82, 82, 91
			});
			Scanner.NxS[81] = new Scanner.Table(0, 11, 81, new sbyte[]
			{
				-1, 81, 81, 81, 81, 83, -1, -1, 81, 81,
				82
			});
			Scanner.NxS[82] = new Scanner.Table(0, 18, -1, new sbyte[]
			{
				82, -1, -1, -1, -1, -1, 82, 82, -1, 82,
				-1, -1, -1, -1, -1, -1, -1, 32
			});
			Scanner.NxS[83] = new Scanner.Table(18, 29, 81, new sbyte[]
			{
				84, 81, 81, 81, 81, 84, 81, 81, 81, 81,
				81, 81, 81, 84, 84, 81, 81, 84, 81, 81,
				81, 81, 81, 81, 81, 81, 81, 85, 84
			});
			Scanner.NxS[84] = new Scanner.Table(18, 31, 81, new sbyte[]
			{
				86, 81, 81, 81, 81, 86, 81, 81, 81, 81,
				81, 81, 81, 86, 86, 81, 81, 86, 81, 81,
				81, 81, 81, 81, 81, 83, 81, 85, 86, 81,
				82
			});
			Scanner.NxS[85] = new Scanner.Table(0, 11, 81, new sbyte[]
			{
				-1, 81, 81, 81, 81, 83, 81, -1, 81, 81,
				82
			});
			Scanner.NxS[86] = new Scanner.Table(18, 31, 81, new sbyte[]
			{
				87, 81, 81, 81, 81, 87, 81, 81, 81, 81,
				81, 81, 81, 87, 87, 81, 81, 87, 81, 81,
				81, 81, 81, 81, 81, 83, 81, 85, 87, 81,
				82
			});
			Scanner.NxS[87] = new Scanner.Table(18, 31, 81, new sbyte[]
			{
				88, 81, 81, 81, 81, 88, 81, 81, 81, 81,
				81, 81, 81, 88, 88, 81, 81, 88, 81, 81,
				81, 81, 81, 81, 81, 83, 81, 85, 88, 81,
				82
			});
			Scanner.NxS[88] = new Scanner.Table(18, 31, 81, new sbyte[]
			{
				89, 81, 81, 81, 81, 89, 81, 81, 81, 81,
				81, 81, 81, 89, 89, 81, 81, 89, 81, 81,
				81, 81, 81, 81, 81, 83, 81, 85, 89, 81,
				82
			});
			Scanner.NxS[89] = new Scanner.Table(18, 31, 81, new sbyte[]
			{
				90, 81, 81, 81, 81, 90, 81, 81, 81, 81,
				81, 81, 81, 90, 90, 81, 81, 90, 81, 81,
				81, 81, 81, 81, 81, 83, 81, 85, 90, 81,
				82
			});
			Scanner.NxS[90] = new Scanner.Table(5, 6, 81, new sbyte[] { 83, 81, 85, 81, 81, 82 });
			Scanner.NxS[91] = new Scanner.Table(31, 31, 78, new sbyte[]
			{
				93, 93, 78, 78, 93, 78, 78, 78, 78, 78,
				-1, -1, 80, 78, 92, 93, 78, -1, 78, 78,
				78, -1, 78, 78, 32, 93, 78, 78, 78, 78,
				93
			});
			Scanner.NxS[92] = new Scanner.Table(0, 18, 78, new sbyte[]
			{
				82, 78, 78, -1, -1, 80, 78, 82, 78, 82,
				-1, 78, 78, 78, -1, 78, 78, 32
			});
			Scanner.NxS[93] = new Scanner.Table(31, 31, 78, new sbyte[]
			{
				94, 94, 78, 78, 94, 78, 78, 78, 78, 78,
				-1, -1, 80, 78, 92, 94, 78, -1, 78, 78,
				78, -1, 78, 78, 32, 94, 78, 78, 78, 78,
				94
			});
			Scanner.NxS[94] = new Scanner.Table(31, 31, 78, new sbyte[]
			{
				95, 95, 78, 78, 95, 78, 78, 78, 78, 78,
				-1, -1, 80, 78, 92, 95, 78, -1, 78, 78,
				78, -1, 78, 78, 32, 95, 78, 78, 78, 78,
				95
			});
			Scanner.NxS[95] = new Scanner.Table(31, 31, 78, new sbyte[]
			{
				96, 96, 78, 78, 96, 78, 78, 78, 78, 78,
				-1, -1, 80, 78, 92, 96, 78, -1, 78, 78,
				78, -1, 78, 78, 32, 96, 78, 78, 78, 78,
				96
			});
			Scanner.NxS[96] = new Scanner.Table(31, 31, 78, new sbyte[]
			{
				97, 97, 78, 78, 97, 78, 78, 78, 78, 78,
				-1, -1, 80, 78, 92, 97, 78, -1, 78, 78,
				78, -1, 78, 78, 32, 97, 78, 78, 78, 78,
				97
			});
			Scanner.NxS[97] = new Scanner.Table(3, 15, 78, new sbyte[]
			{
				-1, -1, 80, 78, 92, 78, 78, -1, 78, 78,
				78, -1, 78, 78, 32
			});
			Scanner.NxS[98] = new Scanner.Table(18, 29, 79, new sbyte[]
			{
				99, 79, 79, 79, 79, 99, 79, 79, 79, 79,
				79, 79, 79, 99, 99, 79, 79, 99, 79, 79,
				79, 79, 79, 79, 79, 79, 79, 100, 99
			});
			Scanner.NxS[99] = new Scanner.Table(18, 29, 79, new sbyte[]
			{
				101, 79, 79, 79, 79, 101, 79, 79, 79, 79,
				79, 79, 79, 101, 101, 79, 79, 101, 79, 79,
				79, 79, 79, 82, 79, 98, 79, 100, 101
			});
			Scanner.NxS[100] = new Scanner.Table(0, 8, 79, new sbyte[] { -1, 79, 79, 82, 79, 98, 79, -1 });
			Scanner.NxS[101] = new Scanner.Table(18, 29, 79, new sbyte[]
			{
				102, 79, 79, 79, 79, 102, 79, 79, 79, 79,
				79, 79, 79, 102, 102, 79, 79, 102, 79, 79,
				79, 79, 79, 82, 79, 98, 79, 100, 102
			});
			Scanner.NxS[102] = new Scanner.Table(18, 29, 79, new sbyte[]
			{
				103, 79, 79, 79, 79, 103, 79, 79, 79, 79,
				79, 79, 79, 103, 103, 79, 79, 103, 79, 79,
				79, 79, 79, 82, 79, 98, 79, 100, 103
			});
			Scanner.NxS[103] = new Scanner.Table(18, 29, 79, new sbyte[]
			{
				104, 79, 79, 79, 79, 104, 79, 79, 79, 79,
				79, 79, 79, 104, 104, 79, 79, 104, 79, 79,
				79, 79, 79, 82, 79, 98, 79, 100, 104
			});
			Scanner.NxS[104] = new Scanner.Table(18, 29, 79, new sbyte[]
			{
				105, 79, 79, 79, 79, 105, 79, 79, 79, 79,
				79, 79, 79, 105, 105, 79, 79, 105, 79, 79,
				79, 79, 79, 82, 79, 98, 79, 100, 105
			});
			Scanner.NxS[105] = new Scanner.Table(3, 5, 79, new sbyte[] { 82, 79, 98, 79, 100 });
			Scanner.NxS[106] = new Scanner.Table(0, 11, 106, new sbyte[]
			{
				-1, 106, 106, 106, 106, 107, -1, -1, 106, 106,
				34
			});
			Scanner.NxS[107] = new Scanner.Table(18, 29, 106, new sbyte[]
			{
				108, 106, 106, 106, 106, 108, 106, 106, 106, 106,
				106, 106, 106, 108, 108, 106, 106, 108, 106, 106,
				106, 106, 106, 106, 106, 106, 106, 109, 108
			});
			Scanner.NxS[108] = new Scanner.Table(18, 31, 106, new sbyte[]
			{
				110, 106, 106, 106, 106, 110, 106, 106, 106, 106,
				106, 106, 106, 110, 110, 106, 106, 110, 106, 106,
				106, 106, 106, 106, 106, 107, 106, 109, 110, 106,
				34
			});
			Scanner.NxS[109] = new Scanner.Table(0, 11, 106, new sbyte[]
			{
				-1, 106, 106, 106, 106, 107, 106, -1, 106, 106,
				34
			});
			Scanner.NxS[110] = new Scanner.Table(18, 31, 106, new sbyte[]
			{
				111, 106, 106, 106, 106, 111, 106, 106, 106, 106,
				106, 106, 106, 111, 111, 106, 106, 111, 106, 106,
				106, 106, 106, 106, 106, 107, 106, 109, 111, 106,
				34
			});
			Scanner.NxS[111] = new Scanner.Table(18, 31, 106, new sbyte[]
			{
				112, 106, 106, 106, 106, 112, 106, 106, 106, 106,
				106, 106, 106, 112, 112, 106, 106, 112, 106, 106,
				106, 106, 106, 106, 106, 107, 106, 109, 112, 106,
				34
			});
			Scanner.NxS[112] = new Scanner.Table(18, 31, 106, new sbyte[]
			{
				113, 106, 106, 106, 106, 113, 106, 106, 106, 106,
				106, 106, 106, 113, 113, 106, 106, 113, 106, 106,
				106, 106, 106, 106, 106, 107, 106, 109, 113, 106,
				34
			});
			Scanner.NxS[113] = new Scanner.Table(18, 31, 106, new sbyte[]
			{
				114, 106, 106, 106, 106, 114, 106, 106, 106, 106,
				106, 106, 106, 114, 114, 106, 106, 114, 106, 106,
				106, 106, 106, 106, 106, 107, 106, 109, 114, 106,
				34
			});
			Scanner.NxS[114] = new Scanner.Table(5, 6, 106, new sbyte[] { 107, 106, 109, 106, 106, 34 });
			Scanner.NxS[115] = new Scanner.Table(0, 8, 115, new sbyte[] { -1, 115, 115, 34, 115, 116, -1, -1 });
			Scanner.NxS[116] = new Scanner.Table(18, 29, 115, new sbyte[]
			{
				117, 115, 115, 115, 115, 117, 115, 115, 115, 115,
				115, 115, 115, 117, 117, 115, 115, 117, 115, 115,
				115, 115, 115, 115, 115, 115, 115, 118, 117
			});
			Scanner.NxS[117] = new Scanner.Table(18, 29, 115, new sbyte[]
			{
				119, 115, 115, 115, 115, 119, 115, 115, 115, 115,
				115, 115, 115, 119, 119, 115, 115, 119, 115, 115,
				115, 115, 115, 34, 115, 116, 115, 118, 119
			});
			Scanner.NxS[118] = new Scanner.Table(0, 8, 115, new sbyte[] { -1, 115, 115, 34, 115, 116, 115, -1 });
			Scanner.NxS[119] = new Scanner.Table(18, 29, 115, new sbyte[]
			{
				120, 115, 115, 115, 115, 120, 115, 115, 115, 115,
				115, 115, 115, 120, 120, 115, 115, 120, 115, 115,
				115, 115, 115, 34, 115, 116, 115, 118, 120
			});
			Scanner.NxS[120] = new Scanner.Table(18, 29, 115, new sbyte[]
			{
				121, 115, 115, 115, 115, 121, 115, 115, 115, 115,
				115, 115, 115, 121, 121, 115, 115, 121, 115, 115,
				115, 115, 115, 34, 115, 116, 115, 118, 121
			});
			Scanner.NxS[121] = new Scanner.Table(18, 29, 115, new sbyte[]
			{
				122, 115, 115, 115, 115, 122, 115, 115, 115, 115,
				115, 115, 115, 122, 122, 115, 115, 122, 115, 115,
				115, 115, 115, 34, 115, 116, 115, 118, 122
			});
			Scanner.NxS[122] = new Scanner.Table(18, 29, 115, new sbyte[]
			{
				123, 115, 115, 115, 115, 123, 115, 115, 115, 115,
				115, 115, 115, 123, 123, 115, 115, 123, 115, 115,
				115, 115, 115, 34, 115, 116, 115, 118, 123
			});
			Scanner.NxS[123] = new Scanner.Table(3, 5, 115, new sbyte[] { 34, 115, 116, 115, 118 });
			Scanner.NxS[124] = new Scanner.Table(2, 1, 124, new sbyte[] { 125 });
			Scanner.NxS[125] = new Scanner.Table(1, 2, 124, new sbyte[] { 35, 125 });
		}

		// Token: 0x0601BC05 RID: 113669 RVA: 0x00970B04 File Offset: 0x0096ED04
		private int NextState(int qStat)
		{
			if (this.chr == -1)
			{
				if (qStat > 35 || qStat == this.currentStart)
				{
					return 0;
				}
				return this.currentStart;
			}
			else
			{
				int num = (int)this.Map(this.chr) - Scanner.NxS[qStat].min;
				if (num < 0)
				{
					num += 38;
				}
				int num2;
				if (num >= Scanner.NxS[qStat].rng)
				{
					num2 = Scanner.NxS[qStat].dflt;
				}
				else
				{
					num2 = (int)Scanner.NxS[qStat].nxt[num];
				}
				if (num2 != -1)
				{
					return num2;
				}
				return this.currentStart;
			}
		}

		// Token: 0x0601BC06 RID: 113670 RVA: 0x00970BA0 File Offset: 0x0096EDA0
		private int NextState()
		{
			if (this.chr == -1)
			{
				if (this.state > 35 || this.state == this.currentStart)
				{
					return 0;
				}
				return this.currentStart;
			}
			else
			{
				int num = (int)this.Map(this.chr) - Scanner.NxS[this.state].min;
				if (num < 0)
				{
					num += 38;
				}
				int num2;
				if (num >= Scanner.NxS[this.state].rng)
				{
					num2 = Scanner.NxS[this.state].dflt;
				}
				else
				{
					num2 = (int)Scanner.NxS[this.state].nxt[num];
				}
				if (num2 != -1)
				{
					return num2;
				}
				return this.currentStart;
			}
		}

		// Token: 0x0601BC07 RID: 113671 RVA: 0x00970C57 File Offset: 0x0096EE57
		public Scanner(ThemingTable table, ThemingProcessor processor)
		{
			this._table = table;
			this._processor = processor;
		}

		// Token: 0x0601BC08 RID: 113672 RVA: 0x00970C80 File Offset: 0x0096EE80
		private void GetChr()
		{
			if (this.chr == 10)
			{
				this.lineStartNum = this.cNum + 1;
				this.lNum++;
			}
			this.chr = this.buffer.Read();
			this.cNum++;
		}

		// Token: 0x0601BC09 RID: 113673 RVA: 0x00970CD2 File Offset: 0x0096EED2
		private void MarkToken()
		{
			this.tokPos = this.buffer.ReadPos;
			this.tokNum = this.cNum;
			this.tokLin = this.lNum;
			this.tokCol = this.cNum - this.lineStartNum;
		}

		// Token: 0x0601BC0A RID: 113674 RVA: 0x00970D10 File Offset: 0x0096EF10
		private void MarkEnd()
		{
			this.tokTxt = null;
			this.tokLen = this.cNum - this.tokNum;
			this.tokEPos = this.buffer.ReadPos;
		}

		// Token: 0x0601BC0B RID: 113675 RVA: 0x00970D3D File Offset: 0x0096EF3D
		public void SetSource(string source, int offset)
		{
			this.buffer = new Scanner.StringBuff(source);
			this.buffer.Pos = offset;
			this.cNum = offset - 1;
			this.chr = 10;
			this.GetChr();
		}

		// Token: 0x0601BC0C RID: 113676 RVA: 0x00970D70 File Offset: 0x0096EF70
		public int GetNext(ref int state, out int start, out int end)
		{
			this.EolState = state;
			Tokens tokens = (Tokens)this.Scan();
			state = this.EolState;
			start = this.tokPos;
			end = this.tokEPos - 1;
			return (int)tokens;
		}

		// Token: 0x0601BC0D RID: 113677 RVA: 0x00970DA8 File Offset: 0x0096EFA8
		public override int yylex()
		{
			int num;
			do
			{
				num = this.Scan();
			}
			while (num >= Scanner.parserMax);
			return num;
		}

		// Token: 0x170090CD RID: 37069
		// (get) Token: 0x0601BC0E RID: 113678 RVA: 0x00970DC5 File Offset: 0x0096EFC5
		private int yyleng
		{
			get
			{
				return this.tokLen;
			}
		}

		// Token: 0x170090CE RID: 37070
		// (get) Token: 0x0601BC0F RID: 113679 RVA: 0x00970DCD File Offset: 0x0096EFCD
		private int yypos
		{
			get
			{
				return this.tokPos;
			}
		}

		// Token: 0x170090CF RID: 37071
		// (get) Token: 0x0601BC10 RID: 113680 RVA: 0x00970DD5 File Offset: 0x0096EFD5
		private int yyline
		{
			get
			{
				return this.tokLin;
			}
		}

		// Token: 0x170090D0 RID: 37072
		// (get) Token: 0x0601BC11 RID: 113681 RVA: 0x00970DDD File Offset: 0x0096EFDD
		private int yycol
		{
			get
			{
				return this.tokCol;
			}
		}

		// Token: 0x170090D1 RID: 37073
		// (get) Token: 0x0601BC12 RID: 113682 RVA: 0x00970DE5 File Offset: 0x0096EFE5
		public string yytext
		{
			get
			{
				if (this.tokTxt == null)
				{
					this.tokTxt = this.buffer.GetString(this.tokPos, this.tokEPos);
				}
				return this.tokTxt;
			}
		}

		// Token: 0x0601BC13 RID: 113683 RVA: 0x00970E14 File Offset: 0x0096F014
		private void yyless(int n)
		{
			this.buffer.Pos = this.tokPos;
			this.cNum = this.tokNum;
			for (int i = 0; i <= n; i++)
			{
				this.GetChr();
			}
			this.MarkEnd();
		}

		// Token: 0x170090D2 RID: 37074
		// (get) Token: 0x0601BC14 RID: 113684 RVA: 0x00970E56 File Offset: 0x0096F056
		// (set) Token: 0x0601BC15 RID: 113685 RVA: 0x00970E5E File Offset: 0x0096F05E
		internal int YY_START
		{
			get
			{
				return this.CurrentSc;
			}
			set
			{
				this.CurrentSc = value;
			}
		}

		// Token: 0x0601BC16 RID: 113686 RVA: 0x00970E68 File Offset: 0x0096F068
		private int Scan()
		{
			for (;;)
			{
				bool flag = false;
				this.state = this.currentStart;
				while (this.NextState() == this.state)
				{
					this.GetChr();
				}
				this.MarkToken();
				int num;
				while ((num = this.NextState()) != this.currentStart)
				{
					if (flag && num > 35)
					{
						Scanner.Context context = new Scanner.Context();
						Scanner.Result result = this.Recurse2(context, num);
						if (result == Scanner.Result.noMatch)
						{
							this.RestoreStateAndPos(context);
							break;
						}
						break;
					}
					else
					{
						this.state = num;
						this.GetChr();
						if (this.state <= 35)
						{
							flag = true;
						}
					}
				}
				if (this.state > 35)
				{
					this.state = this.currentStart;
				}
				else
				{
					this.MarkEnd();
					switch (this.state)
					{
					case 0:
						return 0;
					case 1:
					case 2:
					case 3:
					case 5:
					case 11:
						this._table.AddText(this.yytext);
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
						if (ThemingProcessor.IsNamedColor(this.yytext))
						{
							this._table.AddText(this._processor.ReplaceColor(this.yytext, this._ac, ThemingColorType.ColorValue));
						}
						else
						{
							this._table.AddText(this.yytext);
						}
						break;
					case 8:
						this._table.AddText(this.yytext);
						this._ac.Clear();
						break;
					case 10:
						this._table.AddText(this.yytext);
						this._ac.Commit();
						break;
					case 12:
					case 13:
						this._table.AddText(this._processor.ReplaceColor(this.yytext, this._ac, ThemingColorType.ColorValue));
						break;
					case 24:
						this._ac.Commit();
						this._table.AddText(this._processor.ReplaceFont(this.yytext, this._ac));
						break;
					case 28:
						this._table.AddText(this._processor.ReplaceColor(this.yytext, this._ac, ThemingColorType.ColorRGBA));
						break;
					case 29:
						this._table.AddText(this._processor.ReplaceColor(this.yytext, this._ac, ThemingColorType.ColorRGB));
						break;
					case 32:
					case 33:
						if (this._ac.ReplaceBGImageAttribute != null)
						{
							this._table.AddText(this._processor.ReplaceBGImage(this.yytext, this._ac, false));
						}
						else if (this._ac.RecolorImageAttribute != null)
						{
							this._table.AddImage(this.yytext.Substring(4, this.yytext.Length - 5), this._ac.RecolorImageAttribute);
						}
						else
						{
							this._table.AddText(this.yytext);
						}
						break;
					case 34:
						this._table.AddText(this._processor.ReplaceString(this.yytext, this._ac));
						break;
					case 35:
						if (!this._processor.CommentIsAttribute(this.yytext, this._ac))
						{
							this._table.AddText(this.yytext);
						}
						break;
					}
				}
			}
			return 0;
		}

		// Token: 0x0601BC17 RID: 113687 RVA: 0x009711E8 File Offset: 0x0096F3E8
		private Scanner.Result Recurse2(Scanner.Context ctx, int next)
		{
			this.SaveStateAndPos(ctx);
			this.state = next;
			if (this.state == 0)
			{
				return Scanner.Result.accept;
			}
			this.GetChr();
			bool flag = false;
			while ((next = this.NextState()) != this.currentStart)
			{
				if (flag && next > 35)
				{
					this.SaveStateAndPos(ctx);
				}
				this.state = next;
				if (this.state == 0)
				{
					return Scanner.Result.accept;
				}
				this.GetChr();
				flag = this.state <= 35;
			}
			if (flag)
			{
				return Scanner.Result.accept;
			}
			return Scanner.Result.noMatch;
		}

		// Token: 0x0601BC18 RID: 113688 RVA: 0x00971262 File Offset: 0x0096F462
		private void SaveStateAndPos(Scanner.Context ctx)
		{
			ctx.bPos = this.buffer.Pos;
			ctx.cNum = this.cNum;
			ctx.state = this.state;
			ctx.cChr = this.chr;
		}

		// Token: 0x0601BC19 RID: 113689 RVA: 0x00971299 File Offset: 0x0096F499
		private void RestoreStateAndPos(Scanner.Context ctx)
		{
			this.buffer.Pos = ctx.bPos;
			this.cNum = ctx.cNum;
			this.state = ctx.state;
			this.chr = ctx.cChr;
		}

		// Token: 0x0601BC1A RID: 113690 RVA: 0x009712D0 File Offset: 0x0096F4D0
		private void RestorePos(Scanner.Context ctx)
		{
			this.buffer.Pos = ctx.bPos;
			this.cNum = ctx.cNum;
		}

		// Token: 0x0601BC1B RID: 113691 RVA: 0x009712EF File Offset: 0x0096F4EF
		internal void BEGIN(int next)
		{
			this.CurrentSc = next;
		}

		// Token: 0x0601BC1C RID: 113692 RVA: 0x009712F8 File Offset: 0x0096F4F8
		internal void ECHO()
		{
			Console.Out.Write(this.yytext);
		}

		// Token: 0x040173F9 RID: 95225
		private const int maxAccept = 35;

		// Token: 0x040173FA RID: 95226
		private const int initial = 36;

		// Token: 0x040173FB RID: 95227
		private const int eofNum = 0;

		// Token: 0x040173FC RID: 95228
		private const int goStart = -1;

		// Token: 0x040173FD RID: 95229
		private const int INITIAL = 0;

		// Token: 0x040173FE RID: 95230
		public ScanBuff buffer;

		// Token: 0x040173FF RID: 95231
		private int scState;

		// Token: 0x04017400 RID: 95232
		private static int parserMax = Scanner.GetMaxParseToken();

		// Token: 0x04017401 RID: 95233
		private int state;

		// Token: 0x04017402 RID: 95234
		private int currentStart = 36;

		// Token: 0x04017403 RID: 95235
		private int chr;

		// Token: 0x04017404 RID: 95236
		private int cNum;

		// Token: 0x04017405 RID: 95237
		private int lNum;

		// Token: 0x04017406 RID: 95238
		private int lineStartNum;

		// Token: 0x04017407 RID: 95239
		private int tokPos;

		// Token: 0x04017408 RID: 95240
		private int tokNum;

		// Token: 0x04017409 RID: 95241
		private int tokLen;

		// Token: 0x0401740A RID: 95242
		private int tokCol;

		// Token: 0x0401740B RID: 95243
		private int tokLin;

		// Token: 0x0401740C RID: 95244
		private int tokEPos;

		// Token: 0x0401740D RID: 95245
		private string tokTxt;

		// Token: 0x0401740E RID: 95246
		private AttributeCollection _ac = new AttributeCollection();

		// Token: 0x0401740F RID: 95247
		private ThemingTable _table;

		// Token: 0x04017410 RID: 95248
		private ThemingProcessor _processor;

		// Token: 0x04017411 RID: 95249
		private static int[] startState;

		// Token: 0x04017412 RID: 95250
		private static sbyte[] map0;

		// Token: 0x04017413 RID: 95251
		private static Scanner.Table[] NxS;

		// Token: 0x02002CB1 RID: 11441
		private enum Result
		{
			// Token: 0x04017415 RID: 95253
			accept,
			// Token: 0x04017416 RID: 95254
			noMatch,
			// Token: 0x04017417 RID: 95255
			contextFound
		}

		// Token: 0x02002CB2 RID: 11442
		private struct Table
		{
			// Token: 0x0601BC1D RID: 113693 RVA: 0x0097130A File Offset: 0x0096F50A
			public Table(int m, int x, int d, sbyte[] n)
			{
				this.min = m;
				this.rng = x;
				this.dflt = d;
				this.nxt = n;
			}

			// Token: 0x04017418 RID: 95256
			public int min;

			// Token: 0x04017419 RID: 95257
			public int rng;

			// Token: 0x0401741A RID: 95258
			public int dflt;

			// Token: 0x0401741B RID: 95259
			public sbyte[] nxt;
		}

		// Token: 0x02002CB3 RID: 11443
		internal class Context
		{
			// Token: 0x0401741C RID: 95260
			public int bPos;

			// Token: 0x0401741D RID: 95261
			public int cNum;

			// Token: 0x0401741E RID: 95262
			public int state;

			// Token: 0x0401741F RID: 95263
			public int cChr;
		}

		// Token: 0x02002CB4 RID: 11444
		internal sealed class StringBuff : ScanBuff
		{
			// Token: 0x0601BC1F RID: 113695 RVA: 0x00971331 File Offset: 0x0096F531
			public StringBuff(string str)
			{
				this.str = str;
				this.sLen = str.Length;
			}

			// Token: 0x0601BC20 RID: 113696 RVA: 0x0097134C File Offset: 0x0096F54C
			public override int Read()
			{
				int num = this.Peek();
				this.bPos++;
				return num;
			}

			// Token: 0x170090D3 RID: 37075
			// (get) Token: 0x0601BC21 RID: 113697 RVA: 0x0097136F File Offset: 0x0096F56F
			public override int ReadPos
			{
				get
				{
					return this.bPos - 1;
				}
			}

			// Token: 0x0601BC22 RID: 113698 RVA: 0x00971379 File Offset: 0x0096F579
			public override int Peek()
			{
				if (this.bPos < this.sLen)
				{
					return (int)this.str[this.bPos];
				}
				return -1;
			}

			// Token: 0x0601BC23 RID: 113699 RVA: 0x0097139C File Offset: 0x0096F59C
			public override string GetString(int beg, int end)
			{
				if (end > this.sLen)
				{
					end = this.sLen;
				}
				if (end <= beg)
				{
					return string.Empty;
				}
				return this.str.Substring(beg, end - beg);
			}

			// Token: 0x170090D4 RID: 37076
			// (get) Token: 0x0601BC24 RID: 113700 RVA: 0x009713C8 File Offset: 0x0096F5C8
			// (set) Token: 0x0601BC25 RID: 113701 RVA: 0x009713D0 File Offset: 0x0096F5D0
			public override int Pos
			{
				get
				{
					return this.bPos;
				}
				set
				{
					this.bPos = value;
				}
			}

			// Token: 0x04017420 RID: 95264
			private string str;

			// Token: 0x04017421 RID: 95265
			private int bPos;

			// Token: 0x04017422 RID: 95266
			private int sLen;
		}
	}
}
