using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using _003CCppImplementationDetails_003E;
using Microsoft.Office.Server.Diagnostics;
using Mso;

namespace Microsoft.Office.Server.OpenXml.Internal.Excel;

internal sealed class ExcelStringTable : IDisposable
{
	private static readonly string s_strCountPadding = "01234567890123456789";

	private static int MaxStringTableSize = 2000000;

	private static int MaxStringTableKeySize = 256;

	private OfficePart m_part;

	private Stream m_stm;

	private XmlTextWriter m_xmlwrtr;

	private uint m_cStringsUnique;

	private uint m_cStringsUsed;

	private Dictionary<string, string> m_hxStrings;

	internal ExcelStringTable(ExcelPackage package)
	{
		string text = null;
		m_part = null;
		m_stm = null;
		m_xmlwrtr = null;
		m_cStringsUnique = 0u;
		m_cStringsUsed = 0u;
		m_hxStrings = null;
		base._002Ector();
		if (package == null)
		{
			throw new ArgumentNullException("package");
		}
		m_hxStrings = new Dictionary<string, string>();
		text = null;
		(m_stm = (m_part = package.WorkbookPart.EnsureRelatedPart((MetroPartType)166, (MetroContentType)218, out text)).GetStream(FileAccess.Write, fForwardOnly: false)).SetLength(0L);
		m_xmlwrtr = CreateXmlWriter(m_stm);
		WriteStartTable();
	}

	private void _007EExcelStringTable()
	{
		_0021ExcelStringTable();
	}

	private void _0021ExcelStringTable()
	{
		CloseXmlWriter();
		OfficePart part = m_part;
		if (part != null)
		{
			((IDisposable)part).Dispose();
			m_part = null;
		}
	}

	private static XmlTextWriter CreateXmlWriter(Stream stm)
	{
		if (stm == null)
		{
			throw new ArgumentNullException("stm");
		}
		return new XmlTextWriter(stm, Encoding.UTF8);
	}

	private void CloseXmlWriter()
	{
		XmlTextWriter xmlwrtr = m_xmlwrtr;
		if (xmlwrtr != null)
		{
			((IDisposable)xmlwrtr).Dispose();
			m_xmlwrtr = null;
		}
		Stream stm = m_stm;
		if (stm != null)
		{
			((IDisposable)stm).Dispose();
			m_stm = null;
		}
	}

	public string GetStringAtom(string str, [MarshalAs(UnmanagedType.U1)] bool bIsUniqueString)
	{
		string text = null;
		if (str == null)
		{
			throw new ArgumentNullException("str");
		}
		text = null;
		if (!m_hxStrings.TryGetValue(str, out text))
		{
			uint cStringsUnique = m_cStringsUnique;
			if (cStringsUnique == uint.MaxValue)
			{
				throw new OutOfMemoryException();
			}
			uint num = cStringsUnique;
			text = num.ToString(CultureInfo.InvariantCulture);
			uint num2 = ++m_cStringsUnique;
			if (!bIsUniqueString && num2 <= 2000000 && str.Length <= 256)
			{
				m_hxStrings[str] = text;
			}
			str = StrEscapeForExcel(str, fAttribute: false);
			m_xmlwrtr.WriteStartElement("si", ExcelPackage.SpreadsheetMLNS);
			m_xmlwrtr.WriteElementString("t", ExcelPackage.SpreadsheetMLNS, str);
			m_xmlwrtr.WriteEndElement();
		}
		m_cStringsUsed++;
		return text;
	}

	public string GetStringAtom(string str)
	{
		return GetStringAtom(str, bIsUniqueString: false);
	}

	internal void Save()
	{
		uint cStringsUsed = m_cStringsUsed;
		string text = cStringsUsed.ToString(CultureInfo.InvariantCulture);
		uint cStringsUnique = m_cStringsUnique;
		string text2 = cStringsUnique.ToString(CultureInfo.InvariantCulture);
		ULS.SendTraceTag(data: new object[2] { text, text2 }, tagID: 0u, categoryID: ULSCat.msoulscat_OSRV_OpenXml, level: ULSTraceLevel.Medium, output: "ExcelStringTable::Save(strings used={0}, unique strings={1})");
		m_xmlwrtr.WriteEndElement();
		m_xmlwrtr.Flush();
		CloseXmlWriter();
		byte[] array = new byte[256];
		char[] array2 = new char[256];
		(m_stm = m_part.GetStream(FileAccess.ReadWrite, fForwardOnly: false)).Read(array, 0, array.Length);
		int chars = Encoding.UTF8.GetDecoder().GetChars(array, 0, array.Length, array2, 0);
		StringBuilder stringBuilder = new StringBuilder(new string(array2, 0, chars));
		ReplaceCountAttribute(stringBuilder, "count", text);
		ReplaceCountAttribute(stringBuilder, "uniqueCount", text2);
		byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
		m_stm.Position = 0L;
		m_stm.Write(bytes, 0, bytes.Length);
		m_stm.Flush();
		m_stm.Close();
		m_stm = null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe static bool FNeedsExcelEscaping(string str, [MarshalAs(UnmanagedType.U1)] bool fAttribute)
	{
		//IL_0029: Expected I, but got I8
		//IL_0041: Expected I, but got I8
		if (string.IsNullOrEmpty(str))
		{
			return false;
		}
		ref byte reference = ref *(byte*)str;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			char* ptr2 = ptr;
			char* ptr3 = (char*)((long)str.Length * 2L + (nint)ptr2);
			if (ptr2 < ptr3)
			{
				do
				{
					if (global::_003CModule_003E.MsoFXmlNeedsEscaping(ptr2, (int)((nint)((byte*)ptr3 - (nuint)ptr2) >> 1), fAttribute ? 1 : 0) == 0)
					{
						ptr2 = (char*)((ulong)(nint)ptr2 + 2uL);
						continue;
					}
					return true;
				}
				while (ptr2 < ptr3);
			}
			return false;
		}
	}

	private unsafe static string StrEscapeForExcel(string str, [MarshalAs(UnmanagedType.U1)] bool fAttribute)
	{
		//Discarded unreachable code: IL_00c1
		//IL_0030: Expected I, but got I8
		//IL_007d: Expected I, but got I8
		//IL_00a6: Expected I, but got I8
		if (!FNeedsExcelEscaping(str, fAttribute))
		{
			return str;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0BAAA_0040_W _0024ArrayType_0024_0024_0024BY0BAAA_0040_W);
		char* ptr = (char*)(&_0024ArrayType_0024_0024_0024BY0BAAA_0040_W);
		int num = 4096;
		ref byte reference = ref *(byte*)str;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			if (str.Length > num)
			{
				ptr = null;
				num = 0;
			}
			if (global::_003CModule_003E.MsoHrEscapeXmlRgwch(ptr2, str.Length, ptr, &num, fAttribute ? 1 : 0) >= 0 && ptr != null)
			{
				str = new string(ptr, 0, num);
			}
			else
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MemoryPtr_003Cwchar_t_002C0_003E memoryPtr_003Cwchar_t_002C0_003E);
				*(long*)(&memoryPtr_003Cwchar_t_002C0_003E) = 0L;
				try
				{
					ulong cb = (ulong)(((long)num + 1L) * 2);
					if (!global::_003CModule_003E.Mso_002EMemoryPtr_003Cwchar_t_002C0_003E_002EAllocBytes(&memoryPtr_003Cwchar_t_002C0_003E, cb))
					{
						throw new OutOfMemoryException();
					}
					char* ptr3 = (char*)(*(ulong*)(&memoryPtr_003Cwchar_t_002C0_003E));
					if (global::_003CModule_003E.MsoHrEscapeXmlRgwch(ptr2, str.Length, ptr3, &num, fAttribute ? 1 : 0) < 0)
					{
						throw new ArgumentException("str");
					}
					str = new string((char*)(*(ulong*)(&memoryPtr_003Cwchar_t_002C0_003E)), 0, num);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MemoryPtr_003Cwchar_t_002C0_003E*, void>)(&global::_003CModule_003E.Mso_002EMemoryPtr_003Cwchar_t_002C0_003E_002E_007Bdtor_007D), &memoryPtr_003Cwchar_t_002C0_003E);
					throw;
				}
				global::_003CModule_003E.Mso_002ETHolder_003Cwchar_t_0020_002A_002CMso_003A_003AMemoryPtrHelper_003Cwchar_t_003E_002CMso_003A_003AEmptyTraits_003Cwchar_t_0020_002A_003E_0020_003E_002EEmptySafe((THolder_003Cwchar_t_0020_002A_002CMso_003A_003AMemoryPtrHelper_003Cwchar_t_003E_002CMso_003A_003AEmptyTraits_003Cwchar_t_0020_002A_003E_0020_003E*)(&memoryPtr_003Cwchar_t_002C0_003E));
			}
			return str;
		}
	}

	private void WriteStartTable()
	{
		m_xmlwrtr.WriteStartDocument(standalone: true);
		m_xmlwrtr.WriteStartElement("sst", ExcelPackage.SpreadsheetMLNS);
		m_xmlwrtr.WriteAttributeString("count", s_strCountPadding);
		m_xmlwrtr.WriteAttributeString("uniqueCount", s_strCountPadding);
		m_xmlwrtr.WriteAttributeString("xml", "space", null, "preserve");
	}

	private static void ReplaceCountAttribute(StringBuilder sb, string strAttribute, string strCount)
	{
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		if (strAttribute == null)
		{
			throw new ArgumentNullException("strAttribute");
		}
		if (string.IsNullOrEmpty(strCount))
		{
			throw new ArgumentNullException("strCount");
		}
		if (strCount.Length > s_strCountPadding.Length)
		{
			throw new ArgumentOutOfRangeException("strCount");
		}
		sb.Replace($"{strAttribute}=\"{s_strCountPadding}\"", $"{strAttribute}=\"{strCount}\"{new string(' ', s_strCountPadding.Length - strCount.Length)}");
	}

	[HandleProcessCorruptedStateExceptions]
	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021ExcelStringTable();
			return;
		}
		try
		{
			_0021ExcelStringTable();
		}
		finally
		{
			base.Finalize();
		}
	}

	public sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~ExcelStringTable()
	{
		Dispose(A_0: false);
	}
}
