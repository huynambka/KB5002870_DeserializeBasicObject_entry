using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using bling;
using msclr.interop;

namespace Bling;

public class UnicodeScript
{
	private BlingUnicodeScript m_script = (BlingUnicodeScript)(-1);

	public unsafe string ShortName
	{
		get
		{
			marshal_context marshal_context = null;
			marshal_context marshal_context2 = new marshal_context();
			string result;
			try
			{
				marshal_context = marshal_context2;
				sbyte* ptr = global::_003CModule_003E.bling_002EBlingUnicode_002EGetScriptShortName(m_script);
				result = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr);
			}
			catch
			{
				//try-fault
				((IDisposable)marshal_context).Dispose();
				throw;
			}
			((IDisposable)marshal_context).Dispose();
			return result;
		}
	}

	public string Name => ToString();

	public unsafe UnicodeScript([MarshalAs(UnmanagedType.U2)] char ch)
	{
		//IL_0022: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_002a: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY03E _0024ArrayType_0024_0024_0024BY03E);
		int num = global::_003CModule_003E.WideCharToMultiByte(65001u, 0u, &ch, 1, (sbyte*)(&_0024ArrayType_0024_0024_0024BY03E), 4, null, null);
		if (num > 0)
		{
			byte* ptr = null;
			m_script = global::_003CModule_003E.bling_002EBlingUtf8Char_002EGetScript((byte*)(&_0024ArrayType_0024_0024_0024BY03E), (ulong)num, &ptr);
		}
	}

	public UnicodeScript()
	{
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public override bool Equals(object obj)
	{
		if (null != obj && (object)GetType() == obj.GetType())
		{
			return m_script == (obj as UnicodeScript).m_script;
		}
		return false;
	}

	public unsafe override string ToString()
	{
		marshal_context marshal_context = null;
		marshal_context marshal_context2 = new marshal_context();
		string result;
		try
		{
			marshal_context = marshal_context2;
			sbyte* ptr = global::_003CModule_003E.bling_002EBlingUnicode_002EGetScriptName(m_script);
			result = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr);
		}
		catch
		{
			//try-fault
			((IDisposable)marshal_context).Dispose();
			throw;
		}
		((IDisposable)marshal_context).Dispose();
		return result;
	}
}
