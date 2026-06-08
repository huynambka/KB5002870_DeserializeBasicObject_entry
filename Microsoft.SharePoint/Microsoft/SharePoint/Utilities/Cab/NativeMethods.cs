using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02003522 RID: 13602
	internal static class NativeMethods
	{
		// Token: 0x02003523 RID: 13603
		internal static class FCI
		{
			// Token: 0x0601FB60 RID: 129888
			[DllImport("cabinet.dll", BestFitMapping = false, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "FCICreate", ThrowOnUnmappableChar = true)]
			internal static extern IntPtr Create(IntPtr perf, NativeMethods.FCI.PFNFILEPLACED pfnfcifp, NativeMethods.FCI.PFNALLOC pfna, NativeMethods.FCI.PFNFREE pfnf, NativeMethods.FCI.PFNOPEN pfnopen, NativeMethods.FCI.PFNREAD pfnread, NativeMethods.FCI.PFNWRITE pfnwrite, NativeMethods.FCI.PFNCLOSE pfnclose, NativeMethods.FCI.PFNSEEK pfnseek, NativeMethods.FCI.PFNDELETE pfndelete, NativeMethods.FCI.PFNGETTEMPFILE pfnfcigtf, [MarshalAs(UnmanagedType.LPStruct)] NativeMethods.FCI.CCAB pccab, IntPtr pv);

			// Token: 0x0601FB61 RID: 129889
			[DllImport("cabinet.dll", BestFitMapping = false, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "FCIAddFile", ThrowOnUnmappableChar = true)]
			internal static extern int AddFile(IntPtr hfci, string pszSourceFile, IntPtr pszFileName, [MarshalAs(UnmanagedType.Bool)] bool fExecute, NativeMethods.FCI.PFNGETNEXTCABINET pfnfcignc, NativeMethods.FCI.PFNSTATUS pfnfcis, NativeMethods.FCI.PFNGETOPENINFO pfnfcigoi, NativeMethods.FCI.TCOMP typeCompress);

			// Token: 0x0601FB62 RID: 129890
			[DllImport("cabinet.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "FCIFlushCabinet")]
			internal static extern int FlushCabinet(IntPtr hfci, [MarshalAs(UnmanagedType.Bool)] bool fGetNextCab, NativeMethods.FCI.PFNGETNEXTCABINET pfnfcignc, NativeMethods.FCI.PFNSTATUS pfnfcis);

			// Token: 0x0601FB63 RID: 129891
			[DllImport("cabinet.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "FCIFlushFolder")]
			internal static extern int FlushFolder(IntPtr hfci, NativeMethods.FCI.PFNGETNEXTCABINET pfnfcignc, NativeMethods.FCI.PFNSTATUS pfnfcis);

			// Token: 0x0601FB64 RID: 129892
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[SuppressUnmanagedCodeSecurity]
			[DllImport("cabinet.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "FCIDestroy")]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool Destroy(IntPtr hfci);

			// Token: 0x0601FB65 RID: 129893
			[DllImport("kernel32.dll", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool FileTimeToDosDateTime(ref long fileTime, out short wFatDate, out short wFatTime);

			// Token: 0x0601FB66 RID: 129894 RVA: 0x00AFE590 File Offset: 0x00AFC790
			internal static void DateTimeToCabDateAndTime(DateTime dateTime, out short cabDate, out short cabTime)
			{
				long num = dateTime.ToLocalTime().ToFileTime();
				NativeMethods.FCI.FileTimeToDosDateTime(ref num, out cabDate, out cabTime);
			}

			// Token: 0x04019EA3 RID: 106147
			internal const int MAX_CHUNK = 32768;

			// Token: 0x04019EA4 RID: 106148
			internal const int MIN_DISK = 32768;

			// Token: 0x04019EA5 RID: 106149
			internal const int MAX_DISK = 2147483647;

			// Token: 0x04019EA6 RID: 106150
			internal const int MAX_FILENAME = 256;

			// Token: 0x04019EA7 RID: 106151
			internal const int MAX_CABINET_NAME = 256;

			// Token: 0x04019EA8 RID: 106152
			internal const int MAX_CAB_PATH = 256;

			// Token: 0x04019EA9 RID: 106153
			internal const int MAX_DISK_NAME = 256;

			// Token: 0x04019EAA RID: 106154
			internal const int CPU_80386 = 1;

			// Token: 0x02003524 RID: 13604
			// (Invoke) Token: 0x0601FB68 RID: 129896
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate IntPtr PFNALLOC(int cb);

			// Token: 0x02003525 RID: 13605
			// (Invoke) Token: 0x0601FB6C RID: 129900
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate void PFNFREE(IntPtr pv);

			// Token: 0x02003526 RID: 13606
			// (Invoke) Token: 0x0601FB70 RID: 129904
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNOPEN(string path, int oflag, int pmode, out int err, IntPtr pv);

			// Token: 0x02003527 RID: 13607
			// (Invoke) Token: 0x0601FB74 RID: 129908
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNREAD(int fileHandle, IntPtr memory, int cb, out int err, IntPtr pv);

			// Token: 0x02003528 RID: 13608
			// (Invoke) Token: 0x0601FB78 RID: 129912
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNWRITE(int fileHandle, IntPtr memory, int cb, out int err, IntPtr pv);

			// Token: 0x02003529 RID: 13609
			// (Invoke) Token: 0x0601FB7C RID: 129916
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNCLOSE(int fileHandle, out int err, IntPtr pv);

			// Token: 0x0200352A RID: 13610
			// (Invoke) Token: 0x0601FB80 RID: 129920
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNSEEK(int fileHandle, int dist, int seekType, out int err, IntPtr pv);

			// Token: 0x0200352B RID: 13611
			// (Invoke) Token: 0x0601FB84 RID: 129924
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNDELETE(string path, out int err, IntPtr pv);

			// Token: 0x0200352C RID: 13612
			// (Invoke) Token: 0x0601FB88 RID: 129928
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNGETNEXTCABINET(IntPtr pccab, uint cbPrevCab, IntPtr pv);

			// Token: 0x0200352D RID: 13613
			// (Invoke) Token: 0x0601FB8C RID: 129932
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNFILEPLACED(IntPtr pccab, string path, long fileSize, int continuation, IntPtr pv);

			// Token: 0x0200352E RID: 13614
			// (Invoke) Token: 0x0601FB90 RID: 129936
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNGETOPENINFO(string path, out short date, out short time, out short pattribs, out int err, IntPtr pv);

			// Token: 0x0200352F RID: 13615
			// (Invoke) Token: 0x0601FB94 RID: 129940
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNSTATUS(NativeMethods.FCI.STATUS typeStatus, uint cb1, uint cb2, IntPtr pv);

			// Token: 0x02003530 RID: 13616
			// (Invoke) Token: 0x0601FB98 RID: 129944
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNGETTEMPFILE(IntPtr tempNamePtr, int tempNameSize, IntPtr pv);

			// Token: 0x02003531 RID: 13617
			internal enum ERROR
			{
				// Token: 0x04019EAC RID: 106156
				NONE,
				// Token: 0x04019EAD RID: 106157
				OPEN_SRC,
				// Token: 0x04019EAE RID: 106158
				READ_SRC,
				// Token: 0x04019EAF RID: 106159
				ALLOC_FAIL,
				// Token: 0x04019EB0 RID: 106160
				TEMP_FILE,
				// Token: 0x04019EB1 RID: 106161
				BAD_COMPR_TYPE,
				// Token: 0x04019EB2 RID: 106162
				CAB_FILE,
				// Token: 0x04019EB3 RID: 106163
				USER_ABORT,
				// Token: 0x04019EB4 RID: 106164
				MCI_FAIL
			}

			// Token: 0x02003532 RID: 13618
			internal enum TCOMP : ushort
			{
				// Token: 0x04019EB6 RID: 106166
				MASK_TYPE = 15,
				// Token: 0x04019EB7 RID: 106167
				TYPE_NONE = 0,
				// Token: 0x04019EB8 RID: 106168
				TYPE_MSZIP,
				// Token: 0x04019EB9 RID: 106169
				TYPE_QUANTUM,
				// Token: 0x04019EBA RID: 106170
				TYPE_LZX,
				// Token: 0x04019EBB RID: 106171
				BAD = 15,
				// Token: 0x04019EBC RID: 106172
				MASK_LZX_WINDOW = 7936,
				// Token: 0x04019EBD RID: 106173
				LZX_WINDOW_LO = 3840,
				// Token: 0x04019EBE RID: 106174
				LZX_WINDOW_HI = 5376,
				// Token: 0x04019EBF RID: 106175
				SHIFT_LZX_WINDOW = 8,
				// Token: 0x04019EC0 RID: 106176
				MASK_QUANTUM_LEVEL = 240,
				// Token: 0x04019EC1 RID: 106177
				QUANTUM_LEVEL_LO = 16,
				// Token: 0x04019EC2 RID: 106178
				QUANTUM_LEVEL_HI = 112,
				// Token: 0x04019EC3 RID: 106179
				SHIFT_QUANTUM_LEVEL = 4,
				// Token: 0x04019EC4 RID: 106180
				MASK_QUANTUM_MEM = 7936,
				// Token: 0x04019EC5 RID: 106181
				QUANTUM_MEM_LO = 2560,
				// Token: 0x04019EC6 RID: 106182
				QUANTUM_MEM_HI = 5376,
				// Token: 0x04019EC7 RID: 106183
				SHIFT_QUANTUM_MEM = 8,
				// Token: 0x04019EC8 RID: 106184
				MASK_RESERVED = 57344
			}

			// Token: 0x02003533 RID: 13619
			internal enum STATUS : uint
			{
				// Token: 0x04019ECA RID: 106186
				FILE,
				// Token: 0x04019ECB RID: 106187
				FOLDER,
				// Token: 0x04019ECC RID: 106188
				CABINET
			}

			// Token: 0x02003534 RID: 13620
			[StructLayout(LayoutKind.Sequential)]
			internal class CCAB
			{
				// Token: 0x04019ECD RID: 106189
				internal int cb = int.MaxValue;

				// Token: 0x04019ECE RID: 106190
				internal int cbFolderThresh = int.MaxValue;

				// Token: 0x04019ECF RID: 106191
				internal int cbReserveCFHeader;

				// Token: 0x04019ED0 RID: 106192
				internal int cbReserveCFFolder;

				// Token: 0x04019ED1 RID: 106193
				internal int cbReserveCFData;

				// Token: 0x04019ED2 RID: 106194
				internal int iCab;

				// Token: 0x04019ED3 RID: 106195
				internal int iDisk;

				// Token: 0x04019ED4 RID: 106196
				internal int fFailOnIncompressible;

				// Token: 0x04019ED5 RID: 106197
				internal short setID;

				// Token: 0x04019ED6 RID: 106198
				[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
				internal string szDisk = string.Empty;

				// Token: 0x04019ED7 RID: 106199
				[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
				internal string szCab = string.Empty;

				// Token: 0x04019ED8 RID: 106200
				[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
				internal string szCabPath = string.Empty;
			}
		}

		// Token: 0x02003535 RID: 13621
		internal static class FDI
		{
			// Token: 0x0601FB9C RID: 129948
			[DllImport("cabinet.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "FDICreate")]
			internal static extern IntPtr Create([MarshalAs(UnmanagedType.FunctionPtr)] NativeMethods.FDI.PFNALLOC pfnalloc, [MarshalAs(UnmanagedType.FunctionPtr)] NativeMethods.FDI.PFNFREE pfnfree, NativeMethods.FDI.PFNOPEN pfnopen, NativeMethods.FDI.PFNREAD pfnread, NativeMethods.FDI.PFNWRITE pfnwrite, NativeMethods.FDI.PFNCLOSE pfnclose, NativeMethods.FDI.PFNSEEK pfnseek, int cpuType, IntPtr perf);

			// Token: 0x0601FB9D RID: 129949
			[DllImport("cabinet.dll", BestFitMapping = false, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "FDICopy", ThrowOnUnmappableChar = true)]
			internal static extern int Copy(IntPtr hfdi, string pszCabinet, string pszCabPath, int flags, NativeMethods.FDI.PFNNOTIFY pfnfdin, IntPtr pfnfdid, IntPtr pvUser);

			// Token: 0x0601FB9E RID: 129950
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[SuppressUnmanagedCodeSecurity]
			[DllImport("cabinet.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "FDIDestroy")]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool Destroy(IntPtr hfdi);

			// Token: 0x0601FB9F RID: 129951
			[DllImport("cabinet.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "FDIIsCabinet")]
			internal static extern int IsCabinet(IntPtr hfdi, int hf, out NativeMethods.FDI.CABINFO pfdici);

			// Token: 0x0601FBA0 RID: 129952
			[DllImport("kernel32.dll", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool DosDateTimeToFileTime(short wFatDate, short wFatTime, out long fileTime);

			// Token: 0x0601FBA1 RID: 129953 RVA: 0x00AFE5F8 File Offset: 0x00AFC7F8
			internal static void CabDateAndTimeToDateTime(short cabDate, short cabTime, out DateTime dateTime)
			{
				if (cabDate == 0 && cabTime == 0)
				{
					dateTime = DateTime.MinValue;
					return;
				}
				long num;
				NativeMethods.FDI.DosDateTimeToFileTime(cabDate, cabTime, out num);
				dateTime = DateTime.FromFileTime(num);
			}

			// Token: 0x04019ED9 RID: 106201
			internal const int MAX_CHUNK = 32768;

			// Token: 0x04019EDA RID: 106202
			internal const int MAX_DISK = 2147483647;

			// Token: 0x04019EDB RID: 106203
			internal const int MAX_FILENAME = 256;

			// Token: 0x04019EDC RID: 106204
			internal const int MAX_CABINET_NAME = 256;

			// Token: 0x04019EDD RID: 106205
			internal const int MAX_CAB_PATH = 256;

			// Token: 0x04019EDE RID: 106206
			internal const int MAX_DISK_NAME = 256;

			// Token: 0x04019EDF RID: 106207
			internal const int CPU_80386 = 1;

			// Token: 0x02003536 RID: 13622
			// (Invoke) Token: 0x0601FBA3 RID: 129955
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate IntPtr PFNALLOC(int cb);

			// Token: 0x02003537 RID: 13623
			// (Invoke) Token: 0x0601FBA7 RID: 129959
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate void PFNFREE(IntPtr pv);

			// Token: 0x02003538 RID: 13624
			// (Invoke) Token: 0x0601FBAB RID: 129963
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNOPEN(string path, int oflag, int pmode);

			// Token: 0x02003539 RID: 13625
			// (Invoke) Token: 0x0601FBAF RID: 129967
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNREAD(int hf, IntPtr pv, int cb);

			// Token: 0x0200353A RID: 13626
			// (Invoke) Token: 0x0601FBB3 RID: 129971
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNWRITE(int hf, IntPtr pv, int cb);

			// Token: 0x0200353B RID: 13627
			// (Invoke) Token: 0x0601FBB7 RID: 129975
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNCLOSE(int hf);

			// Token: 0x0200353C RID: 13628
			// (Invoke) Token: 0x0601FBBB RID: 129979
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNSEEK(int hf, int dist, int seektype);

			// Token: 0x0200353D RID: 13629
			// (Invoke) Token: 0x0601FBBF RID: 129983
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			internal delegate int PFNNOTIFY(NativeMethods.FDI.NOTIFICATIONTYPE fdint, NativeMethods.FDI.NOTIFICATION fdin);

			// Token: 0x0200353E RID: 13630
			internal enum ERROR
			{
				// Token: 0x04019EE1 RID: 106209
				NONE,
				// Token: 0x04019EE2 RID: 106210
				CABINET_NOT_FOUND,
				// Token: 0x04019EE3 RID: 106211
				NOT_A_CABINET,
				// Token: 0x04019EE4 RID: 106212
				UNKNOWN_CABINET_VERSION,
				// Token: 0x04019EE5 RID: 106213
				CORRUPT_CABINET,
				// Token: 0x04019EE6 RID: 106214
				ALLOC_FAIL,
				// Token: 0x04019EE7 RID: 106215
				BAD_COMPR_TYPE,
				// Token: 0x04019EE8 RID: 106216
				MDI_FAIL,
				// Token: 0x04019EE9 RID: 106217
				TARGET_FILE,
				// Token: 0x04019EEA RID: 106218
				RESERVE_MISMATCH,
				// Token: 0x04019EEB RID: 106219
				WRONG_CABINET,
				// Token: 0x04019EEC RID: 106220
				USER_ABORT
			}

			// Token: 0x0200353F RID: 13631
			internal enum NOTIFICATIONTYPE
			{
				// Token: 0x04019EEE RID: 106222
				CABINET_INFO,
				// Token: 0x04019EEF RID: 106223
				PARTIAL_FILE,
				// Token: 0x04019EF0 RID: 106224
				COPY_FILE,
				// Token: 0x04019EF1 RID: 106225
				CLOSE_FILE_INFO,
				// Token: 0x04019EF2 RID: 106226
				NEXT_CABINET,
				// Token: 0x04019EF3 RID: 106227
				ENUMERATE
			}

			// Token: 0x02003540 RID: 13632
			internal struct CABINFO
			{
				// Token: 0x04019EF4 RID: 106228
				internal int cbCabinet;

				// Token: 0x04019EF5 RID: 106229
				internal short cFolders;

				// Token: 0x04019EF6 RID: 106230
				internal short cFiles;

				// Token: 0x04019EF7 RID: 106231
				internal short setID;

				// Token: 0x04019EF8 RID: 106232
				internal short iCabinet;

				// Token: 0x04019EF9 RID: 106233
				internal int fReserve;

				// Token: 0x04019EFA RID: 106234
				internal int hasprev;

				// Token: 0x04019EFB RID: 106235
				internal int hasnext;
			}

			// Token: 0x02003541 RID: 13633
			[StructLayout(LayoutKind.Sequential)]
			internal class NOTIFICATION
			{
				// Token: 0x1700A31F RID: 41759
				// (get) Token: 0x0601FBC2 RID: 129986 RVA: 0x00AFE62D File Offset: 0x00AFC82D
				internal int hf
				{
					get
					{
						return (int)this.hf_ptr;
					}
				}

				// Token: 0x04019EFC RID: 106236
				internal int cb;

				// Token: 0x04019EFD RID: 106237
				internal IntPtr psz1;

				// Token: 0x04019EFE RID: 106238
				internal IntPtr psz2;

				// Token: 0x04019EFF RID: 106239
				internal IntPtr psz3;

				// Token: 0x04019F00 RID: 106240
				internal IntPtr pv;

				// Token: 0x04019F01 RID: 106241
				internal IntPtr hf_ptr;

				// Token: 0x04019F02 RID: 106242
				internal short date;

				// Token: 0x04019F03 RID: 106243
				internal short time;

				// Token: 0x04019F04 RID: 106244
				internal short attribs;

				// Token: 0x04019F05 RID: 106245
				internal short setID;

				// Token: 0x04019F06 RID: 106246
				internal short iCabinet;

				// Token: 0x04019F07 RID: 106247
				internal short iFolder;

				// Token: 0x04019F08 RID: 106248
				internal int fdie;
			}
		}

		// Token: 0x02003542 RID: 13634
		[StructLayout(LayoutKind.Sequential)]
		internal class ERF
		{
			// Token: 0x1700A320 RID: 41760
			// (get) Token: 0x0601FBC4 RID: 129988 RVA: 0x00AFE642 File Offset: 0x00AFC842
			// (set) Token: 0x0601FBC5 RID: 129989 RVA: 0x00AFE64A File Offset: 0x00AFC84A
			internal int Oper
			{
				get
				{
					return this.erfOper;
				}
				set
				{
					this.erfOper = value;
				}
			}

			// Token: 0x1700A321 RID: 41761
			// (get) Token: 0x0601FBC6 RID: 129990 RVA: 0x00AFE653 File Offset: 0x00AFC853
			// (set) Token: 0x0601FBC7 RID: 129991 RVA: 0x00AFE65B File Offset: 0x00AFC85B
			internal int Type
			{
				get
				{
					return this.erfType;
				}
				set
				{
					this.erfType = value;
				}
			}

			// Token: 0x1700A322 RID: 41762
			// (get) Token: 0x0601FBC8 RID: 129992 RVA: 0x00AFE664 File Offset: 0x00AFC864
			// (set) Token: 0x0601FBC9 RID: 129993 RVA: 0x00AFE672 File Offset: 0x00AFC872
			internal bool Error
			{
				get
				{
					return this.fError != 0;
				}
				set
				{
					this.fError = (value ? 1 : 0);
				}
			}

			// Token: 0x0601FBCA RID: 129994 RVA: 0x00AFE681 File Offset: 0x00AFC881
			internal void Clear()
			{
				this.Oper = 0;
				this.Type = 0;
				this.Error = false;
			}

			// Token: 0x04019F09 RID: 106249
			private int erfOper;

			// Token: 0x04019F0A RID: 106250
			private int erfType;

			// Token: 0x04019F0B RID: 106251
			private int fError;
		}
	}
}
