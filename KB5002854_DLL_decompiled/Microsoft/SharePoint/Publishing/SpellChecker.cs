using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Services;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/publishing/spelling/", Name = "Spelling Service", Description = "This web service identifies spelling mistakes and recommends suggestions for correction.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class SpellChecker : WebService
{
	private delegate List<FlaggedWord> SpellCheckChunkDelegate(string chunk, Dictionary<string, SpellingSuggestions> suggestionsList);

	[ComImport]
	[Guid("00020400-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IDispatch
	{
		int GetTypeInfoCount();

		[return: MarshalAs(UnmanagedType.Interface)]
		ITypeInfo GetTypeInfo([In][MarshalAs(UnmanagedType.U4)] int itinfo, [In][MarshalAs(UnmanagedType.U4)] int lcid);

		[PreserveSig]
		int GetIDsOfNames([In] ref Guid riid, [In][MarshalAs(UnmanagedType.LPArray)] string[] rgszNames, [In][MarshalAs(UnmanagedType.U4)] int namesCount, [In][MarshalAs(UnmanagedType.U4)] int lcid, [MarshalAs(UnmanagedType.LPArray)][Out] int[] rgdispId);

		[PreserveSig]
		int Invoke(int dispIdMember, [In] ref Guid riid, [In][MarshalAs(UnmanagedType.U4)] int lcid, [In][MarshalAs(UnmanagedType.U4)] int dwflags, [In][Out] tagDISPPARAMS pdispParams, [MarshalAs(UnmanagedType.LPArray)][Out] object[] pvarResult, [In][Out] tagEXCEPINFO pexcepInfo, [MarshalAs(UnmanagedType.LPArray)][Out] IntPtr[] pargErr);
	}

	[StructLayout(LayoutKind.Sequential)]
	private class tagEXCEPINFO
	{
		[MarshalAs(UnmanagedType.U2)]
		public short wcode;

		[MarshalAs(UnmanagedType.U2)]
		public short wreserved;

		[MarshalAs(UnmanagedType.BStr)]
		public string bstrSource;

		[MarshalAs(UnmanagedType.BStr)]
		public string bstrDescription;

		[MarshalAs(UnmanagedType.BStr)]
		public string bstrHelpFile;

		[MarshalAs(UnmanagedType.U4)]
		public int dwhelpContext;

		public IntPtr pvreserved = IntPtr.Zero;

		public IntPtr pfnDeferredFillIn = IntPtr.Zero;

		[MarshalAs(UnmanagedType.U4)]
		public int scode;
	}

	[StructLayout(LayoutKind.Sequential)]
	private sealed class tagDISPPARAMS
	{
		public IntPtr rgvarg = IntPtr.Zero;

		public IntPtr rgdispidNamedArgs = IntPtr.Zero;

		[MarshalAs(UnmanagedType.U4)]
		public int cargs;

		[MarshalAs(UnmanagedType.U4)]
		public int cnamedArgs;
	}

	[StructLayout(LayoutKind.Sequential)]
	private sealed class VARIANT
	{
		[MarshalAs(UnmanagedType.I2)]
		public short vt;

		[MarshalAs(UnmanagedType.I2)]
		public short reserved1;

		[MarshalAs(UnmanagedType.I2)]
		public short reserved2;

		[MarshalAs(UnmanagedType.I2)]
		public short reserved3;

		public IntPtr data1;

		public IntPtr data2;

		public bool Byref => 0 != (vt & 0x4000);

		public void Clear()
		{
			if ((vt == 13 || vt == 9) && data1 != IntPtr.Zero)
			{
				Marshal.Release(data1);
			}
			if (vt == 8 && data1 != IntPtr.Zero)
			{
				NativeMethods.SysFreeString(data1);
			}
			data1 = (data2 = IntPtr.Zero);
			vt = 0;
		}

		~VARIANT()
		{
			Clear();
		}

		public void SuppressFinalize()
		{
			GC.SuppressFinalize(this);
		}

		public static VARIANT FromObject(object var)
		{
			VARIANT vARIANT = new VARIANT();
			if (var == null)
			{
				vARIANT.vt = 0;
			}
			else if (Convert.IsDBNull(var))
			{
				ULS.SendTraceTag(913323384u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Do nothing if var is DB null");
			}
			else
			{
				Type type = var.GetType();
				if (type == typeof(bool))
				{
					vARIANT.vt = 11;
				}
				else if (type == typeof(byte))
				{
					vARIANT.vt = 17;
					vARIANT.data1 = (IntPtr)Convert.ToByte(var, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(char))
				{
					vARIANT.vt = 18;
					vARIANT.data1 = (IntPtr)Convert.ToChar(var, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(string))
				{
					vARIANT.vt = 8;
					vARIANT.data1 = NativeMethods.SysAllocString(Convert.ToString(var, CultureInfo.InvariantCulture));
				}
				else if (type == typeof(short))
				{
					vARIANT.vt = 2;
					vARIANT.data1 = (IntPtr)Convert.ToInt16(var, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(int))
				{
					vARIANT.vt = 3;
					vARIANT.data1 = (IntPtr)Convert.ToInt32(var, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(long))
				{
					vARIANT.vt = 20;
					vARIANT.SetLong(Convert.ToInt64(var, CultureInfo.InvariantCulture));
				}
				else if (type == typeof(decimal))
				{
					vARIANT.vt = 6;
					decimal d = (decimal)var;
					vARIANT.SetLong(decimal.ToInt64(d));
				}
				else if (type == typeof(decimal))
				{
					vARIANT.vt = 14;
					decimal d2 = Convert.ToDecimal(var, CultureInfo.InvariantCulture);
					vARIANT.SetLong(decimal.ToInt64(d2));
				}
				else if (type == typeof(double))
				{
					vARIANT.vt = 5;
				}
				else if (type == typeof(float) || type == typeof(float))
				{
					vARIANT.vt = 4;
				}
				else if (type == typeof(DateTime))
				{
					vARIANT.vt = 7;
					vARIANT.SetLong(Convert.ToDateTime(var, DateTimeFormatInfo.InvariantInfo).ToFileTime());
				}
				else if (type == typeof(sbyte))
				{
					vARIANT.vt = 16;
					vARIANT.data1 = (IntPtr)Convert.ToSByte(var, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(ushort))
				{
					vARIANT.vt = 18;
					vARIANT.data1 = (IntPtr)Convert.ToUInt16(var, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(uint))
				{
					vARIANT.vt = 19;
					vARIANT.data1 = (IntPtr)Convert.ToUInt32(var, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(ulong))
				{
					vARIANT.vt = 21;
					vARIANT.SetLong(checked((long)Convert.ToUInt64(var, CultureInfo.InvariantCulture)));
				}
				else if (type == typeof(object) || type == typeof(IDispatch) || type.IsCOMObject)
				{
					vARIANT.vt = (short)((type == typeof(IDispatch)) ? 9 : 13);
					vARIANT.data1 = Marshal.GetIUnknownForObject(var);
				}
				else
				{
					ULS.SendTraceTag(913323385u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Unsupported object type!");
				}
			}
			return vARIANT;
		}

		public void SetLong(long lval)
		{
			data1 = (IntPtr)(lval & 0xFFFFFFFFu);
			data2 = (IntPtr)((lval >> 32) & 0xFFFFFFFFu);
		}

		public IntPtr ToCoTaskMemPtr()
		{
			IntPtr intPtr = Marshal.AllocCoTaskMem(16);
			Marshal.WriteInt16(intPtr, vt);
			Marshal.WriteInt16(intPtr, 2, reserved1);
			Marshal.WriteInt16(intPtr, 4, reserved2);
			Marshal.WriteInt16(intPtr, 6, reserved3);
			Marshal.WriteInt32(intPtr, 8, (int)data1);
			Marshal.WriteInt32(intPtr, 12, (int)data2);
			return intPtr;
		}

		public object ToObject()
		{
			IntPtr intPtr = data1;
			int num = vt & 0xFFF;
			checked
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return Convert.DBNull;
				case 16:
					if (Byref)
					{
						intPtr = (IntPtr)Marshal.ReadByte(intPtr);
					}
					return (sbyte)(0xFF & (sbyte)(int)intPtr);
				case 17:
					if (Byref)
					{
						intPtr = (IntPtr)Marshal.ReadByte(intPtr);
					}
					return (byte)(0xFF & (byte)(int)intPtr);
				case 2:
					if (Byref)
					{
						intPtr = (IntPtr)Marshal.ReadInt16(intPtr);
					}
					return (short)(0xFFFF & (short)(int)intPtr);
				case 18:
					if (Byref)
					{
						intPtr = (IntPtr)Marshal.ReadInt16(intPtr);
					}
					return (ushort)(0xFFFF & (ushort)(int)intPtr);
				case 3:
				case 22:
					if (Byref)
					{
						intPtr = (IntPtr)Marshal.ReadInt32(intPtr);
					}
					return (int)intPtr;
				case 19:
				case 23:
					if (Byref)
					{
						intPtr = (IntPtr)Marshal.ReadInt32(intPtr);
					}
					return (uint)(int)intPtr;
				case 20:
				case 21:
				{
					long ticks = ((!Byref) ? (((uint)(int)data1 & 0xFFFFFFFFu) | (uint)(int)data2) : Marshal.ReadInt64(intPtr));
					if (vt == 20)
					{
						return ticks;
					}
					return (ulong)ticks;
				}
				default:
					if (Byref)
					{
						intPtr = GetRefInt(intPtr);
					}
					switch (num)
					{
					case 4:
					case 5:
						throw new FormatException();
					case 6:
					{
						long ticks = ((uint)(int)data1 & 0xFFFFFFFFu) | (uint)(int)data2;
						return new decimal(ticks);
					}
					case 7:
						throw new FormatException();
					case 8:
					case 31:
						return Marshal.PtrToStringUni(intPtr);
					case 30:
						return Marshal.PtrToStringAnsi(intPtr);
					case 9:
					case 13:
						return Marshal.GetObjectForIUnknown(intPtr);
					case 25:
						return intPtr;
					case 14:
					{
						long ticks = ((uint)(int)data1 & 0xFFFFFFFFu) | (uint)(int)data2;
						return new decimal(ticks);
					}
					case 11:
						return intPtr != IntPtr.Zero;
					case 12:
					{
						VARIANT vARIANT = (VARIANT)Marshal.PtrToStructure(intPtr, typeof(VARIANT));
						return vARIANT.ToObject();
					}
					case 64:
					{
						long ticks = ((uint)(int)data1 & 0xFFFFFFFFu) | (uint)(int)data2;
						return new DateTime(ticks);
					}
					default:
						return null;
					}
				}
			}
		}

		private static IntPtr GetRefInt(IntPtr value)
		{
			return Marshal.ReadIntPtr(value);
		}
	}

	private enum tagVT
	{
		VT_EMPTY = 0,
		VT_NULL = 1,
		VT_I2 = 2,
		VT_I4 = 3,
		VT_R4 = 4,
		VT_R8 = 5,
		VT_CY = 6,
		VT_DATE = 7,
		VT_BSTR = 8,
		VT_DISPATCH = 9,
		VT_ERROR = 10,
		VT_BOOL = 11,
		VT_VARIANT = 12,
		VT_UNKNOWN = 13,
		VT_DECIMAL = 14,
		VT_I1 = 16,
		VT_UI1 = 17,
		VT_UI2 = 18,
		VT_UI4 = 19,
		VT_I8 = 20,
		VT_UI8 = 21,
		VT_INT = 22,
		VT_UINT = 23,
		VT_VOID = 24,
		VT_HRESULT = 25,
		VT_PTR = 26,
		VT_SAFEARRAY = 27,
		VT_CARRAY = 28,
		VT_USERDEFINED = 29,
		VT_LPSTR = 30,
		VT_LPWSTR = 31,
		VT_RECORD = 36,
		VT_FILETIME = 64,
		VT_BLOB = 65,
		VT_STREAM = 66,
		VT_STORAGE = 67,
		VT_STREAMED_OBJECT = 68,
		VT_STORED_OBJECT = 69,
		VT_BLOB_OBJECT = 70,
		VT_CF = 71,
		VT_CLSID = 72,
		VT_BSTR_BLOB = 4095,
		VT_VECTOR = 4096,
		VT_ARRAY = 8192,
		VT_BYREF = 16384,
		VT_RESERVED = 32768,
		VT_ILLEGAL = 65535,
		VT_ILLEGALMASKED = 4095,
		VT_TYPEMASK = 4095
	}

	internal static class NativeMethods
	{
		[ComImport]
		[Guid("00020404-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface IEnumVariant
		{
			[PreserveSig]
			int Next([In][MarshalAs(UnmanagedType.U4)] int celt, [In][Out] IntPtr rgvar, [MarshalAs(UnmanagedType.LPArray)][Out] int[] pceltFetched);

			void Skip([In][MarshalAs(UnmanagedType.U4)] int celt);

			void Reset();

			void Clone([MarshalAs(UnmanagedType.LPArray)][Out] IEnumVariant[] ppenum);
		}

		[ComImport]
		[Guid("B6797CC0-11AE-4047-A438-26C0C916EB8D")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface ITextContext
		{
			void stub_get_PropertyCount();

			void stub_get_Property();

			void stub_put_Property();

			void stub_get_DefaultDialectCount();

			void stub_get_DefaultDialect();

			void stub_AddDefaultDialect();

			void stub_RemoveDefaultDialect();

			void stub_get_LexiconCount();

			void stub_get_Lexicon();

			void AddLexicon(ILexicon lexicon);

			void stub_RemoveLexicon();

			void stub_get_Version();

			void stub_get_ResourceLoader();

			void stub_put_ResourceLoader();

			void get_Options([MarshalAs(UnmanagedType.Interface)] out IProcessingOptions options);

			void get_Capabilities(int locale, [MarshalAs(UnmanagedType.Interface)] out IProcessingOptions val);

			void stub_get_Lexicons();

			void stub_put_Lexicons();

			void stub_get_MaxSentences();

			void stub_put_MaxSentences();

			void stub_get_IsSingleLanguage();

			void put_IsSingleLanguage(bool val);

			void stub_get_IsSimpleWordBreaking();

			void put_IsSimpleWordBreaking(bool val);

			void stub_get_UseRelativeTimes();

			void stub_put_UseRelativeTimes();

			void stub_get_IgnorePunctuation();

			void stub_put_IgnorePunctuation();

			void stub_get_IsCaching();

			void stub_put_IsCaching();

			void stub_get_IsShowingGaps();

			void stub_put_IsShowingGaps();

			void stub_get_IsShowingCharacterNormalizations();

			void stub_put_IsShowingCharacterNormalizations();

			void stub_get_IsShowingWordNormalizations();

			void put_IsShowingWordNormalizations(bool val);

			void stub_get_IsComputingCompounds();

			void stub_put_IsComputingCompounds();

			void stub_get_IsComputingInflections();

			void stub_put_IsComputingInflections();

			void stub_get_IsComputingLemmas();

			void stub_put_IsComputingLemmas();

			void stub_get_IsComputingExpansions();

			void stub_put_IsComputingExpansions();

			void stub_get_IsComputingBases();

			void stub_put_IsComputingBases();

			void stub_get_IsComputingPartOfSpeechTags();

			void stub_put_IsComputingPartOfSpeechTags();

			void stub_get_IsFindingDefinitions();

			void stub_put_IsFindingDefinitions();

			void stub_get_IsFindingDateTimeMeasures();

			void stub_put_IsFindingDateTimeMeasures();

			void stub_get_IsFindingPersons();

			void stub_put_IsFindingPersons();

			void stub_get_IsFindingLocations();

			void stub_put_IsFindingLocations();

			void stub_get_IsFindingOrganizations();

			void stub_put_IsFindingOrganizations();

			void stub_get_IsFindingPhrases();

			void stub_put_IsFindingPhrases();
		}

		[ComImport]
		[Guid("549F997E-0EC3-43d4-B443-2BF8021010CF")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface ITextChunk
		{
			void stub_get_InputText();

			void stub_put_InputText();

			void SetInputArray([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] char[] str, int size);

			void stub_RegisterEngine();

			void stub_UnregisterEngine();

			void stub_get_InputArray();

			void stub_get_InputArrayRange();

			void stub_put_InputArrayRange();

			void get_Count(out int val);

			void get_Item(int index, [MarshalAs(UnmanagedType.Interface)] out ISentence val);

			void stub_get__NewEnum();

			void get_Sentences([MarshalAs(UnmanagedType.Interface)] out IEnumVariant val);

			void stub_get_PropertyCount();

			void stub_get_Property();

			void stub_put_Property();

			void get_Context([MarshalAs(UnmanagedType.Interface)] out ITextContext val);

			void put_Context([MarshalAs(UnmanagedType.Interface)] ITextContext val);

			void get_Locale(out int locale);

			void put_Locale(int val);

			void stub_get_IsLocaleReliable();

			void stub_put_IsLocaleReliable();

			void stub_get_IsEndOfDocument();

			void stub_put_IsEndOfDocument();

			void GetEnumerator([MarshalAs(UnmanagedType.Interface)] out IEnumerator val);

			void stub_ToString();

			void stub_ProcessStream();

			void get_ReuseObjects(out bool val);

			void put_ReuseObjects(bool val);
		}

		[ComImport]
		[Guid("F0C13A7A-199B-44be-8492-F91EAA50F943")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface ISentence
		{
			void stub_get_PropertyCount();

			void stub_get_Property();

			void stub_put_Property();

			void get_Count(out int val);

			void stub_get_Parent();

			void get_Item(int index, [MarshalAs(UnmanagedType.Interface)] out ITextSegment val);

			void stub_get__NewEnum();

			void stub_get_Segments();

			void stub_GetEnumerator();

			void stub_get_IsEndOfParagraph();

			void stub_get_IsUnfinished();

			void stub_get_IsUnfinishedAtEnd();

			void stub_get_Locale();

			void stub_get_IsLocaleReliable();

			void stub_get_Range();

			void stub_get_RequiresNormalization();

			void stub_ToString();

			void stub_CopyToString();
		}

		[ComImport]
		[Guid("AF4656B8-5E5E-4fb2-A2D8-1E977E549A56")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface ITextSegment
		{
			void stub_get_IsSurfaceString();

			void get_Range([MarshalAs(UnmanagedType.Struct)] out STextRange val);

			void stub_get_Identifier();

			void stub_get_Unit();

			void get_Count(out int val);

			void get_Item(int index, [MarshalAs(UnmanagedType.Interface)] out ITextSegment val);

			void stub_get_Expansions();

			void stub_get_Bases();

			void stub_get_SuggestionScores();

			void stub_get_PropertyCount();

			void stub_get_Property();

			void stub_put_Property();

			void stub_CopyToString();

			void get_Role(out RangeRole val);

			void stub_get_PrimaryType();

			void stub_get_SecondaryType();

			void stub_get_SpellingVariations();

			void stub_get_CharacterNormalizations();

			void stub_get_Representations();

			void stub_get_Inflections();

			void get_Suggestions([MarshalAs(UnmanagedType.Interface)] out IEnumVariant val);

			void stub_get_Lemmas();

			void stub_get_SubSegments();

			void stub_get_Alternatives();

			void stub_ToString();

			void stub_get_IsPossiblePhraseStart();

			void stub_get_SpellingScore();

			void stub_get_IsPunctuation();

			void stub_get_IsEndPunctuation();

			void stub_get_IsSpace();

			void stub_get_IsAbbreviation();

			void stub_get_IsSmiley();
		}

		[ComImport]
		[Guid("C090356B-A6A5-442a-A204-CFD5415B5902")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface IProcessingOptions
		{
			void stub_get__NewEnum();

			void stub_GetEnumerator();

			void stub_get_Locale();

			void stub_get_Count();

			void stub_get_Name();

			void stub_get_Item();

			void put_Item(object index, object val);

			void stub_get_IsReadOnly();
		}

		[ComImport]
		[Guid("004CD7E2-8B63-4ef9-8D46-080CDBBE47AF")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		internal interface ILexicon
		{
			void ReadFrom([MarshalAs(UnmanagedType.BStr)] string filename);

			void stub_WriteTo();

			void stub_GetEnumerator();

			void stub_IndexOf();

			void stub_TagFor();

			void stub_ContainsPrefix();

			void stub_Add();

			void stub_Remove();

			void stub_get_Version();

			void stub_get_Count();

			void stub_get__NewEnum();

			void stub_get_Item();

			void stub_put_Item();

			void stub_get_ItemByName();

			void stub_put_ItemByName();

			void stub_get_PropertyCount();

			void stub_get_Property();

			void stub_put_Property();

			void stub_get_IsSealed();

			void stub_get_IsReadOnly();
		}

		internal struct STextRange
		{
			private int start;

			private int length;

			internal int Start => start;

			internal int Length => length;
		}

		internal enum RangeRole
		{
			ecrrSimpleSegment,
			ecrrAlternativeForm,
			ecrrIncorrect,
			ecrrAutoReplaceForm,
			ecrrCorrectForm,
			ecrrPreferredForm,
			ecrrNormalizedForm,
			ecrrCompoundSegment,
			ecrrPhraseSegment,
			ecrrNamedEntity,
			ecrrCompoundWord,
			ecrrPhrase,
			ecrrUnknownWord,
			ecrrContraction,
			ecrrHyphenatedWord,
			ecrrContractionSegment,
			ecrrHyphenatedSegment,
			ecrrCapitalization,
			ecrrAccent,
			ecrrRepeated,
			ecrrDefinition,
			ecrrDerivSegment,
			ecrrOutOfContext
		}

		private delegate int DllGetClassObject(ref Guid classId, ref Guid interfaceId, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

		[ComImport]
		[Guid("00000001-0000-0000-c000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		private interface IClassFactory
		{
			void CreateInstance([MarshalAs(UnmanagedType.Interface)] object punkOuter, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out object instance);

			void stub_LockServer();
		}

		public const int SOK = 0;

		public const int SFALSE = 1;

		private static readonly Guid IIDIClassFactory = new Guid(1, 0, 0, 192, 0, 0, 0, 0, 0, 0, 70);

		private static readonly Guid CLSIDITextContext = new Guid(859728164, 17235, 18740, 167, 190, 95, 181, 189, 221, 178, 214);

		private static readonly Guid IIDITextContext = new Guid(3061415104u, 4526, 16455, 164, 56, 38, 192, 201, 22, 235, 141);

		private static readonly Guid CLSIDITextChunk = new Guid(2313837402u, 53276, 17760, 168, 116, 159, 201, 42, 251, 14, 250);

		private static readonly Guid IIDITextChunk = new Guid(1419745662, 3779, 17364, 180, 67, 43, 248, 2, 16, 16, 207);

		private static readonly Guid CLSIDILexicon = new Guid(3548773805u, 54164, 18450, 156, 236, 198, 87, 92, 11, 43, 56);

		private static readonly Guid IIDILexicon = new Guid(5036002u, 35683, 20217, 141, 70, 8, 12, 219, 190, 71, 175);

		internal static ITextContext CreateTextContext()
		{
			return (ITextContext)CreateInstance(CLSIDITextContext, IIDITextContext);
		}

		internal static ITextChunk CreateTextChunk()
		{
			return (ITextChunk)CreateInstance(CLSIDITextChunk, IIDITextChunk);
		}

		internal static ILexicon CreateLexicon()
		{
			return (ILexicon)CreateInstance(CLSIDILexicon, IIDILexicon);
		}

		[DllImport("Oleaut32.dll", CharSet = CharSet.Auto)]
		internal static extern IntPtr SysAllocString([In][MarshalAs(UnmanagedType.LPWStr)] string s);

		[DllImport("Oleaut32.dll", CharSet = CharSet.Auto)]
		internal static extern void SysFreeString(IntPtr pbstr);

		private static object CreateInstance(Guid clsid, Guid iid)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			int num = -1;
			object ppunk = null;
			object instance = null;
			string installPath = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				installPath = SetupUtility.InstallLocationBinPath;
			});
			string fileName = Path.Combine(installPath, "naturallanguage6.dll");
			IntPtr intPtr = SecureLibrary.Load(fileName);
			num = Marshal.GetLastWin32Error();
			if (intPtr != IntPtr.Zero)
			{
				IntPtr procAddress = Microsoft.SharePoint.Publishing.NativeMethods.GetProcAddress(intPtr, "DllGetClassObject");
				num = Marshal.GetLastWin32Error();
				if (procAddress != IntPtr.Zero)
				{
					DllGetClassObject dllGetClassObject = (DllGetClassObject)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(DllGetClassObject));
					Guid interfaceId = IIDIClassFactory;
					num = dllGetClassObject(ref clsid, ref interfaceId, out ppunk);
				}
			}
			if (num != 0 || ppunk == null)
			{
				Win32Exception ex = new Win32Exception(num);
				ULSEvent.eventCmsSpellCheckerCouldNotLoadObject_ssss.Send(ex.ErrorCode.ToString(CultureInfo.InvariantCulture), iid.ToString(), clsid.ToString(), ex.Message);
				throw new ArgumentException(Resources.GetFormattedString("GetClassObjectFailed", clsid.ToString()), ex);
			}
			((IClassFactory)ppunk).CreateInstance(null, ref iid, out instance);
			return instance;
		}
	}

	private const int MinimumChunkSizeForLanguageAutoDetect = 1000;

	private const string PortugueseSpellerAppSettingName = "PortugueseSpeller";

	private const string PortuguesePreReform = "PRE";

	private const string PortuguesePostReform = "POST";

	private const string PortugueseBoth = "BOTH";

	internal const int InvalidLanguageID = -1;

	private const int MaxCustomDictionaryEntryLength = 128;

	private int languageID;

	private LanguageIdServices langIdHelper;

	private static readonly Guid tempCustomDictionaryName = new Guid("668C4DB6-B5B4-4de5-8BF7-136BD6960918");

	[WebMethod]
	public SpellCheckResults SpellCheck(string[] chunksToSpell, int declaredLanguage, bool useLad)
	{
		ULS.SendTraceTag(2453596u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Entering Spellcheck");
		SpellCheckResults result = default(SpellCheckResults);
		try
		{
			if (!HttpContext.Current.User.Identity.IsAuthenticated)
			{
				result.errorCode = SpellCheckErrorCode.UserNotAuthenticated;
				ULS.SendTraceTag(2453597u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Current User {0} is not authenticated, exiting spellcheck", HttpContext.Current.User.Identity.Name);
				return result;
			}
			if (chunksToSpell.Length == 0)
			{
				ULS.SendTraceTag(2453598u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "No chunks to spell, exiting spellcheck");
				return result;
			}
			if (useLad || declaredLanguage == -1)
			{
				if (declaredLanguage == -1)
				{
					languageID = SpellerLanguages.Default;
				}
				else
				{
					languageID = declaredLanguage;
				}
			}
			else
			{
				languageID = declaredLanguage;
			}
			result.detectedLanguage = languageID;
			langIdHelper = new LanguageIdServices();
			List<SpellingErrors> list = new List<SpellingErrors>();
			Dictionary<string, SpellingSuggestions> dictionary = new Dictionary<string, SpellingSuggestions>();
			SpellCheckChunkDelegate spellCheckChunkDelegate;
			switch (langIdHelper.GetSpellerType(languageID))
			{
			case SpellerType.Nlg:
				ULS.SendTraceTag(2453599u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Using Nlg speller");
				spellCheckChunkDelegate = SpellCheckChunkNlg;
				break;
			case SpellerType.V3:
				ULS.SendTraceTag(2453600u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Using V3 speller");
				spellCheckChunkDelegate = SpellCheckChunkV3;
				break;
			default:
				ULS.SendTraceTag(2453601u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Spell checker language not installed, exiting spell checker");
				result.errorCode = SpellCheckErrorCode.SpellCheckerNotInstalled;
				return result;
			}
			for (int i = 0; i < chunksToSpell.Length; i = checked(i + 1))
			{
				if (!base.Context.Response.IsClientConnected)
				{
					ULS.SendTraceTag(2453602u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Client is disconnected, exiting spell checker");
					return default(SpellCheckResults);
				}
				List<FlaggedWord> list2 = spellCheckChunkDelegate(chunksToSpell[i], dictionary);
				if (list2 != null && list2.Count > 0)
				{
					list.Add(new SpellingErrors
					{
						chunkIndex = i,
						flaggedWords = list2.ToArray()
					});
				}
			}
			result.spellingErrors = list.ToArray();
			result.spellingSuggestions = new SpellingSuggestions[dictionary.Count];
			dictionary.Values.CopyTo(result.spellingSuggestions, 0);
		}
		catch (SpellCheckerException ex)
		{
			ULS.SendTraceTag(2453603u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Error during spellchecking, exiting spell checker, ex: {0} at: {1}", ex.Message, ex.StackTrace);
			result.errorCode = SpellCheckErrorCode.UnexpectedError;
			return result;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2453632u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Error {0} during spellchecking at {1}", ex2.Message, ex2.StackTrace);
			throw;
		}
		ULS.SendTraceTag(2453633u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Finished spellchecking, exiting spell checker");
		return result;
	}

	private List<FlaggedWord> SpellCheckChunkNlg(string chunk, Dictionary<string, SpellingSuggestions> suggestionsList)
	{
		if (string.IsNullOrEmpty(chunk))
		{
			return null;
		}
		List<FlaggedWord> list = new List<FlaggedWord>();
		NativeMethods.ITextContext textContext = NativeMethods.CreateTextContext();
		textContext.get_Options(out var options);
		options.put_Item("IsSpellChecking", true);
		string customDictionary = GetCustomDictionary();
		if (!string.IsNullOrEmpty(customDictionary))
		{
			NativeMethods.ILexicon lexicon = NativeMethods.CreateLexicon();
			lexicon.ReadFrom(customDictionary);
			textContext.AddLexicon(lexicon);
		}
		NativeMethods.ITextChunk textChunk = NativeMethods.CreateTextChunk();
		textChunk.put_Locale(languageID);
		textChunk.put_Context(textContext);
		textChunk.put_ReuseObjects(val: true);
		textChunk.SetInputArray(chunk.ToCharArray(), chunk.Length);
		textChunk.GetEnumerator(out var val);
		val.Reset();
		while (val.MoveNext())
		{
			NativeMethods.ISentence sentence = (NativeMethods.ISentence)val.Current;
			sentence.get_Count(out var val2);
			for (int i = 0; i < val2; i = checked(i + 1))
			{
				sentence.get_Item(i, out var val3);
				val3.get_Range(out var val4);
				val3.get_Role(out var val5);
				switch (val5)
				{
				case NativeMethods.RangeRole.ecrrIncorrect:
				case NativeMethods.RangeRole.ecrrAutoReplaceForm:
				case NativeMethods.RangeRole.ecrrUnknownWord:
				case NativeMethods.RangeRole.ecrrAccent:
				{
					FlaggedWord item2 = new FlaggedWord(chunk, val4, SpellingErrorType.UnknownWord);
					list.Add(item2);
					if (!suggestionsList.ContainsKey(item2.word))
					{
						List<string> list2 = new List<string>();
						if (GetSuggestions(val3, list2))
						{
							SpellingSuggestions value = new SpellingSuggestions
							{
								word = item2.word,
								sug = list2.ToArray()
							};
							suggestionsList[item2.word] = value;
						}
					}
					break;
				}
				case NativeMethods.RangeRole.ecrrRepeated:
				{
					FlaggedWord item = new FlaggedWord(chunk, val4, SpellingErrorType.RepeatWord);
					list.Add(item);
					break;
				}
				}
			}
		}
		return list;
	}

	private List<FlaggedWord> SpellCheckChunkV3(string chunk, Dictionary<string, SpellingSuggestions> suggestionsList)
	{
		SpellerInputBuffer spellerInputBuffer = default(SpellerInputBuffer);
		spellerInputBuffer.prglex = IntPtr.Zero;
		SpellerReturnBuffer spellerReturnBuffer = default(SpellerReturnBuffer);
		spellerReturnBuffer.pwsz = IntPtr.Zero;
		spellerReturnBuffer.prgsugg = IntPtr.Zero;
		List<FlaggedWord> list = new List<FlaggedWord>();
		string pathToSpellerLex = langIdHelper.GetPathToSpellerLex(languageID);
		string pathToSpellerDll = langIdHelper.GetPathToSpellerDll(languageID);
		string customDictionary = GetCustomDictionary();
		ProofParams pxpar = SpellerWrapper.ConstructProofParams();
		checked
		{
			ProofLexIn plxin = SpellerWrapper.ConstructProofLexIn(pathToSpellerLex, (ushort)languageID, ProofLexType.Main);
			ProofLexOut plxout = SpellerWrapper.ConstructProofLexOut();
			ProofLexOut[] array = ((!string.IsNullOrEmpty(customDictionary)) ? new ProofLexOut[2] : new ProofLexOut[1]);
			spellerReturnBuffer = SpellerWrapper.ConstructSpellerReturnBuffer();
			SpellerWrapper spellerWrapper = new SpellerWrapper(pathToSpellerDll);
			uint num = spellerWrapper.SpellerInit(out var pid, ref pxpar);
			if (IsError(num))
			{
				string formattedString = Resources.GetFormattedString("SpellCheckerSpellerWrapperError", "SpellerInit", num);
				ULS.SendTraceTag(913846630u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, formattedString);
				throw new SpellCheckerException(formattedString);
			}
			num = spellerWrapper.SpellerOpenLex(pid, ref plxin, ref plxout);
			if (IsError(num))
			{
				string formattedString2 = Resources.GetFormattedString("SpellCheckerSpellerWrapperError", "SpellerOpenLex", num);
				ULS.SendTraceTag(913846631u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, formattedString2);
				throw new SpellCheckerException(formattedString2);
			}
			array[0] = plxout;
			ProofLexOut plxout2 = default(ProofLexOut);
			plxout2.lex = IntPtr.Zero;
			if (!string.IsNullOrEmpty(customDictionary))
			{
				ProofLexIn plxin2 = SpellerWrapper.ConstructProofLexIn(customDictionary, (ushort)languageID, ProofLexType.User);
				plxout2 = SpellerWrapper.ConstructProofLexOut();
				num = spellerWrapper.SpellerOpenLex(pid, ref plxin2, ref plxout2);
				if (IsError(num))
				{
					string formattedString3 = Resources.GetFormattedString("SpellCheckerSpellerWrapperError", "SpellerOpenLex", num);
					ULS.SendTraceTag(929460278u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, formattedString3);
					throw new SpellCheckerException(formattedString3);
				}
				array[1] = plxout2;
			}
			if (languageID == 2070 || languageID == 1046)
			{
				bool flag = false;
				bool flag2 = true;
				bool flag3 = false;
				string value = WebConfigurationManager.AppSettings["PortugueseSpeller" + languageID];
				if (!string.IsNullOrEmpty(value))
				{
					flag = "PRE".Equals(value, StringComparison.OrdinalIgnoreCase);
					flag2 = "POST".Equals(value, StringComparison.OrdinalIgnoreCase);
					flag3 = "BOTH".Equals(value, StringComparison.OrdinalIgnoreCase);
					if (!flag && !flag2 && !flag3)
					{
						flag2 = true;
					}
				}
				SpellerOptionBit value2 = SpellerOptionBit.HebrewFullScript;
				num = spellerWrapper.SpellerGetOptions(pid, SpellerOptionSelect.Bits, ref value2);
				if (IsError(num))
				{
					string formattedString4 = Resources.GetFormattedString("SpellCheckerSpellerWrapperError", "SpellerGetOptions", num);
					ULS.SendTraceTag(2200521u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, formattedString4);
					throw new SpellCheckerException(formattedString4);
				}
				value2 = ((flag || flag3) ? (value2 | SpellerOptionBit.HebrewPartialScript) : (value2 & (SpellerOptionBit)(-268435457)));
				value2 = ((flag2 || flag3) ? (value2 | SpellerOptionBit.HebrewMixedScript) : (value2 & (SpellerOptionBit)(-536870913)));
				num = spellerWrapper.SpellerSetOptions(pid, SpellerOptionSelect.Bits, value2);
				if (IsError(num))
				{
					string formattedString5 = Resources.GetFormattedString("SpellCheckerSpellerWrapperError", "SpellerSetOptions", num);
					ULS.SendTraceTag(2200522u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, formattedString5);
					throw new SpellCheckerException(formattedString5);
				}
			}
			spellerInputBuffer = SpellerWrapper.ConstructSpellerInputBuffer(array);
			spellerInputBuffer.pwsz = chunk;
			spellerInputBuffer.Cch = (uint)spellerInputBuffer.pwsz.Length;
			spellerInputBuffer.CchUse = (uint)spellerInputBuffer.pwsz.Length;
			while (spellerInputBuffer.CchUse != 0)
			{
				num = spellerWrapper.SpellerCheck(pid, SpellerCommand.VerifyBuffer, ref spellerInputBuffer, ref spellerReturnBuffer);
				if (IsError(num))
				{
					string formattedString6 = Resources.GetFormattedString("SpellCheckerSpellerWrapperError", "SpellerCheck", num);
					ULS.SendTraceTag(913846632u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, formattedString6);
					throw new SpellCheckerException(formattedString6);
				}
				if (spellerReturnBuffer.sstat == SpellerStatus.NoErrors)
				{
					spellerInputBuffer.CchUse = 0u;
				}
				else if (spellerReturnBuffer.sstat == SpellerStatus.RepeatWord)
				{
					spellerInputBuffer.ichStart = spellerReturnBuffer.ichError;
					spellerInputBuffer.CchUse = spellerReturnBuffer.cchError;
					list.Add(new FlaggedWord(spellerInputBuffer, SpellingErrorType.RepeatWord));
					spellerInputBuffer.ichStart--;
					spellerInputBuffer.CchUse = spellerInputBuffer.Cch - spellerInputBuffer.ichStart;
				}
				else if (spellerReturnBuffer.sstat == SpellerStatus.ReturningChangeAlways || spellerReturnBuffer.sstat == SpellerStatus.ReturningAutoReplace)
				{
					spellerInputBuffer.ichStart = spellerReturnBuffer.ichError;
					spellerInputBuffer.CchUse = spellerReturnBuffer.cchError;
					FlaggedWord item = new FlaggedWord(spellerInputBuffer, SpellingErrorType.UnknownWord);
					list.Add(item);
					if (!suggestionsList.ContainsKey(item.word))
					{
						SpellerSuggestion[] array2 = SpellerWrapper.UnmarshalSpellerReturnBuffer(spellerReturnBuffer);
						SpellingSuggestions value3 = new SpellingSuggestions
						{
							word = item.word,
							sug = new string[spellerReturnBuffer.csz]
						};
						for (int i = 0; i < spellerReturnBuffer.csz; i++)
						{
							value3.sug[i] = array2[i].pwsz;
						}
						suggestionsList[item.word] = value3;
					}
					spellerInputBuffer.ichStart += spellerInputBuffer.CchUse;
					spellerInputBuffer.CchUse = spellerInputBuffer.Cch - spellerInputBuffer.ichStart;
				}
				else
				{
					if (spellerReturnBuffer.sstat != SpellerStatus.UnknownInputWord && spellerReturnBuffer.sstat != SpellerStatus.ErrorAccent && spellerReturnBuffer.sstat != SpellerStatus.ErrorCapitalization && spellerReturnBuffer.sstat != SpellerStatus.ReturningChangeOnce)
					{
						continue;
					}
					spellerInputBuffer.ichStart = spellerReturnBuffer.ichError;
					spellerInputBuffer.CchUse = spellerReturnBuffer.cchError;
					FlaggedWord item2 = new FlaggedWord(spellerInputBuffer, SpellingErrorType.UnknownWord);
					list.Add(item2);
					if (!suggestionsList.ContainsKey(item2.word))
					{
						num = spellerWrapper.SpellerCheck(pid, SpellerCommand.Suggest, ref spellerInputBuffer, ref spellerReturnBuffer);
						if (IsError(num))
						{
							string formattedString7 = Resources.GetFormattedString("SpellCheckerSpellerWrapperError", "SpellerCheck", num);
							ULS.SendTraceTag(913846633u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, formattedString7);
							throw new SpellCheckerException(formattedString7);
						}
						SpellerSuggestion[] array2 = SpellerWrapper.UnmarshalSpellerReturnBuffer(spellerReturnBuffer);
						SpellingSuggestions value4 = new SpellingSuggestions
						{
							word = item2.word,
							sug = new string[spellerReturnBuffer.csz]
						};
						for (int i = 0; i < spellerReturnBuffer.csz; i++)
						{
							value4.sug[i] = array2[i].pwsz;
						}
						suggestionsList[item2.word] = value4;
					}
					spellerInputBuffer.ichStart += spellerInputBuffer.CchUse;
					spellerInputBuffer.CchUse = spellerInputBuffer.Cch - spellerInputBuffer.ichStart;
				}
			}
			if (plxout2.lex != IntPtr.Zero)
			{
				spellerWrapper.SpellerCloseLex(pid, plxout2.lex, 1u);
			}
			if (plxout.lex != IntPtr.Zero)
			{
				spellerWrapper.SpellerCloseLex(pid, plxout.lex, 1u);
			}
			spellerWrapper.SpellerTerminate(pid, 0u);
			return list;
		}
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	private static bool GetSuggestions(NativeMethods.ITextSegment textSegment, List<string> suggestions)
	{
		bool result = false;
		textSegment.get_Suggestions(out var val);
		if (val != null)
		{
			VARIANT vARIANT = new VARIANT();
			int[] array = new int[1];
			while (true)
			{
				vARIANT.Clear();
				if (EnumVariantNext(val, vARIANT, array) != 0 || array[0] == 0)
				{
					break;
				}
				result = true;
				if (suggestions == null)
				{
					break;
				}
				suggestions.Add(Marshal.PtrToStringUni(vARIANT.data1));
			}
		}
		return result;
	}

	private unsafe static int EnumVariantNext(NativeMethods.IEnumVariant variantEnumerator, VARIANT variant, int[] fetched)
	{
		int result;
		fixed (IntPtr* vt = &System.Runtime.CompilerServices.Unsafe.As<short, IntPtr>(ref variant.vt))
		{
			result = variantEnumerator.Next(1, (IntPtr)vt, fetched);
		}
		return result;
	}

	private static int GetAutoDetectedLanguage(string textForLAD, int declaredLanguage)
	{
		int locale = -1;
		NativeMethods.ITextContext textContext = NativeMethods.CreateTextContext();
		textContext.put_IsSingleLanguage(val: true);
		NativeMethods.ITextChunk textChunk = NativeMethods.CreateTextChunk();
		textChunk.put_Locale(-1);
		textChunk.put_Context(textContext);
		textChunk.put_ReuseObjects(val: true);
		textChunk.SetInputArray(textForLAD.ToCharArray(), textForLAD.Length);
		textChunk.get_Locale(out locale);
		if (locale == -1 || locale == 0)
		{
			ULS.SendTraceTag(913323383u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetAutoDetectedLanguage: LAD failed");
			locale = ((declaredLanguage != -1) ? declaredLanguage : checked((int)SPContext.Current.Web.Language));
		}
		return locale;
	}

	private static string GetCustomDictionary()
	{
		SPFile val = null;
		SPWeb rootWeb = ConsoleUtilities.ContextualWeb.Site.RootWeb;
		rootWeb.BypassUseRemoteApis();
		if (((SPSecurableObject)rootWeb).DoesUserHavePermissions((SPBasePermissions)65536))
		{
			bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
			SPSecurity.CatchAccessDeniedException = false;
			try
			{
				val = rootWeb.GetFile(CommonUtilities.ConcatUrls("Spelling", "Custom Dictionary.txt"));
				if (!val.Exists)
				{
					val = null;
				}
			}
			catch (FileNotFoundException)
			{
				val = null;
			}
			catch (DirectoryNotFoundException)
			{
				val = null;
			}
			catch (ArgumentException)
			{
				val = null;
			}
			catch (UnauthorizedAccessException)
			{
				val = null;
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(929460279u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "No custom dictionary found in library");
			return null;
		}
		string tempFolder = null;
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			tempFolder = Path.GetTempPath();
		});
		if (string.IsNullOrEmpty(tempFolder))
		{
			ULS.SendTraceTag(929460280u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "No temp folder defined in environment");
			return null;
		}
		string text = tempFolder + "\\" + tempCustomDictionaryName.ToString() + rootWeb.ID.ToString() + ".txt";
		if (!File.Exists(text) || val.TimeLastModified.CompareTo(File.GetLastWriteTime(text).ToUniversalTime()) > 0)
		{
			try
			{
				CopyLibraryFileToDisk(val, text);
			}
			catch (IOException ex5)
			{
				ULS.SendTraceTag(929460281u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Exception writing custom dictionary to temp folder at {0}", ex5.ToString());
				return null;
			}
		}
		return text;
	}

	private static void CopyLibraryFileToDisk(SPFile libraryFile, string fileName)
	{
		StreamReader sr = new StreamReader(libraryFile.OpenBinaryStream(), detectEncodingFromByteOrderMarks: true);
		try
		{
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				using (StreamWriter streamWriter = new StreamWriter(fileName, append: false, Encoding.Unicode))
				{
					string text;
					while ((text = sr.ReadLine()) != null)
					{
						if (text.Length < 128)
						{
							streamWriter.WriteLine(text);
						}
					}
				}
				FileSecurity fileSecurity = new FileSecurity(fileName, AccessControlSections.Access);
				string value = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
				fileSecurity.AddAccessRule(new FileSystemAccessRule(value, FileSystemRights.Read, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
				File.SetAccessControl(fileName, fileSecurity);
			});
		}
		finally
		{
			if (sr != null)
			{
				((IDisposable)sr).Dispose();
			}
		}
	}

	private static bool IsError(uint result)
	{
		return checked((int)(result & 0xFF)) != 0;
	}
}
