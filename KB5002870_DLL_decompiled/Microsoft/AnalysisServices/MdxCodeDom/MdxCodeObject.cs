using System;
using System.CodeDom;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal abstract class MdxCodeObject : CodeObject
{
	internal MdxCodeParser m_Parser;

	internal unsafe static string strComma = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15JOGBDECP_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040));

	internal unsafe static string strSemiColon = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15IALCAGAM_0040_003F_0024AA_003F_0024DL_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040));

	internal unsafe static string strDot = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13JOFGPIOO_0040_003F_0024AA_003F4_003F_0024AA_003F_0024AA_0040));

	protected unsafe PCLocator* m_Locator;

	protected string m_strComment;

	protected string m_strText;

	protected bool m_fIsModified;

	internal unsafe PCLocator* Locator
	{
		get
		{
			return m_Locator;
		}
		set
		{
			global::_003CModule_003E.PCLocator_002E_003D(m_Locator, value);
		}
	}

	public int EndOffset => StartOffset + TextLength;

	public unsafe int StartOffset
	{
		get
		{
			PCLocator* locator = m_Locator;
			return (int)(*(long*)((ulong)(nint)locator + 8uL) + *(long*)((ulong)(nint)locator + 40uL) - 1);
		}
	}

	public unsafe int EndLine => (int)(*(long*)((ulong)(nint)m_Locator + 16uL));

	public unsafe int EndColumn => (int)(*(long*)((ulong)(nint)m_Locator + 24uL));

	public unsafe int StartLine => (int)(*(long*)m_Locator);

	public unsafe int StartColumn => (int)(*(long*)((ulong)(nint)m_Locator + 8uL));

	public unsafe int TextLength => (int)(*(long*)((ulong)(nint)m_Locator + 32uL));

	public string Comment
	{
		get
		{
			return m_strComment;
		}
		set
		{
			m_strComment = value;
		}
	}

	public virtual string Text
	{
		get
		{
			return m_strText;
		}
		set
		{
			m_strText = value;
		}
	}

	public unsafe MdxCodeObject()
	{
		//IL_001e: Expected I, but got I8
		PCLocator* ptr = (PCLocator*)global::_003CModule_003E.@new(56uL);
		PCLocator* ptr2;
		try
		{
			ptr2 = ((ptr == null) ? null : global::_003CModule_003E.PCLocator_002E_007Bctor_007D(ptr));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(ptr);
			throw;
		}
		m_Locator = ptr2;
		*(long*)ptr2 = 0L;
		*(long*)((ulong)(nint)m_Locator + 8uL) = 0L;
		*(long*)((ulong)(nint)m_Locator + 16uL) = 0L;
		*(long*)((ulong)(nint)m_Locator + 24uL) = 0L;
		*(long*)((ulong)(nint)m_Locator + 32uL) = 0L;
		*(long*)((ulong)(nint)m_Locator + 40uL) = 0L;
		m_Parser = null;
		m_strText = string.Empty;
		m_fIsModified = false;
	}

	public unsafe MdxCodeObject(PCASTDMLNode* in_pStmt, MdxCodeParser in_pParser)
	{
		//IL_0030: Expected I, but got I8
		//IL_0089: Expected I, but got I8
		//IL_009e: Expected I, but got I8
		if (in_pStmt == null)
		{
			throw new ArgumentException();
		}
		if (in_pParser == null)
		{
			throw new ArgumentException();
		}
		PCLocator* ptr = (PCLocator*)global::_003CModule_003E.@new(56uL);
		PCLocator* locator;
		try
		{
			locator = ((ptr == null) ? null : global::_003CModule_003E.PCLocator_002E_007Bctor_007D(ptr));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(ptr);
			throw;
		}
		m_Locator = locator;
		if (0 != global::_003CModule_003E._003FGetFormulaSource_0040PCQueryFragment_0040_0040_0024_0024FQEAA_003FAW4PC_FormulaSource_0040_0040XZ(global::_003CModule_003E.PCLocator_002EGetQueryFragment(global::_003CModule_003E.PCASTNode_002EGetLocator((PCASTNode*)in_pStmt))))
		{
			global::_003CModule_003E.PCLocator_002E_003D(m_Locator, global::_003CModule_003E.PCASTNode_002EGetLocator((PCASTNode*)in_pStmt));
		}
		else
		{
			PCQueryFragment* ptr2 = global::_003CModule_003E.PCLocator_002EGetQueryFragment(global::_003CModule_003E.PCASTNode_002EGetLocator((PCASTNode*)in_pStmt));
			global::_003CModule_003E.PCLocator_002E_003D(m_Locator, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCLocator*>)(*(ulong*)(*(long*)ptr2 + 424)))((nint)ptr2));
		}
		global::_003CModule_003E.PFComPtrWithParent_003CPCQueryFragment_003E_002ERelease((PFComPtrWithParent_003CPCQueryFragment_003E*)((ulong)(nint)m_Locator + 48uL));
		m_Parser = in_pParser;
		m_strText = StringFromLocator(in_pParser.ScriptText, m_Locator);
		m_fIsModified = false;
	}

	protected unsafe virtual void Finalize()
	{
		try
		{
			PCLocator* locator = m_Locator;
			if (locator != null)
			{
				global::_003CModule_003E.PCLocator_002E_007Bdtor_007D(locator);
				global::_003CModule_003E.delete(locator);
			}
		}
		catch
		{
			//try-fault
			base.Finalize();
			throw;
		}
		base.Finalize();
	}

	public virtual string Generate()
	{
		StringBuilder stringBuilder = new StringBuilder();
		GenerateTo(stringBuilder);
		return stringBuilder.ToString();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsModified()
	{
		return m_fIsModified;
	}

	internal unsafe static string StringFromLocator(string in_Str, PCLocator* in_pLoc)
	{
		return in_Str.Substring((int)(*(long*)((ulong)(nint)in_pLoc + 8uL) + *(long*)((ulong)(nint)in_pLoc + 40uL) - 1), (int)(*(long*)((ulong)(nint)in_pLoc + 32uL)));
	}

	internal static string ParseComment(string in_strStatement, int in_iStart)
	{
		int num = 0;
		int num2 = 0;
		int num3 = in_iStart;
		int length = in_strStatement.Length;
		if (in_iStart < length)
		{
			while (num2 == 0)
			{
				switch (in_strStatement[num3])
				{
				case '/':
				{
					int num5 = num3 + 1;
					if (num5 < length)
					{
						switch (in_strStatement[num5])
						{
						case '*':
							num = num3;
							num3 += 2;
							if (num3 < length)
							{
								int num6 = num3 + 1;
								do
								{
									if (in_strStatement[num3] != '*' || num6 >= length || in_strStatement[num6] != '/')
									{
										num3++;
										num6++;
										continue;
									}
									num2 = num3 + 1;
									break;
								}
								while (num3 < length);
							}
							goto IL_00ad;
						case '/':
							break;
						default:
							return string.Empty;
						}
						num = num3;
						break;
					}
					return string.Empty;
				}
				case '\t':
				case '\n':
				case '\r':
				case ' ':
					goto IL_00ad;
				case '-':
				{
					int num4 = num3 + 1;
					if (num4 < length && in_strStatement[num4] == '-')
					{
						num = num3;
						break;
					}
					return string.Empty;
				}
				default:
					return string.Empty;
				}
				break;
				IL_00ad:
				num3++;
				if (num3 >= length)
				{
					break;
				}
			}
			if (num != 0)
			{
				if (num2 == 0)
				{
					num3 += 2;
					if (num3 < length)
					{
						do
						{
							char c = in_strStatement[num3];
							if (c != '\n' && c != '\r')
							{
								num3++;
								continue;
							}
							num2 = num3;
							break;
						}
						while (num3 < length);
					}
					if (num3 == length)
					{
						num2 = length - 1;
					}
				}
				return in_strStatement.Substring(num, num2 - num + 1);
			}
		}
		return string.Empty;
	}

	internal unsafe string GetComment()
	{
		string result = string.Empty;
		string strComment = m_strComment;
		if (strComment != null && strComment.Length > 0)
		{
			result = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01CLKCMJKC_0040_003F5_003F_0024AA_0040)) + m_strComment + new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01CLKCMJKC_0040_003F5_003F_0024AA_0040));
		}
		return result;
	}

	internal virtual void GenerateTo(StringBuilder in_pStringBuilder)
	{
		in_pStringBuilder.Append(Text);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
