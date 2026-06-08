using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using bling;
using std;

namespace Bling;

public class LanguageScoreboard : IDisposable
{
	private unsafe BlingLanguageScoreboard* m_pScoreboard = null;

	public unsafe LanguageScoreboard()
	{
		//IL_0008: Expected I, but got I8
		//IL_0029: Expected I, but got I8
		BlingLanguageScoreboard* ptr = (BlingLanguageScoreboard*)global::_003CModule_003E.@new(8728uL);
		BlingLanguageScoreboard* ptr2;
		try
		{
			ptr2 = ((ptr == null) ? null : global::_003CModule_003E.bling_002EBlingLanguageScoreboard_002E_007Bctor_007D(ptr));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(ptr);
			throw;
		}
		m_pScoreboard = ptr2;
		if (0L == (nint)ptr2)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GD_0040HDGHDNNO_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 14, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BG_0040HOMNDPAH_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pScoreboard_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
	}

	private void _007ELanguageScoreboard()
	{
		_0021LanguageScoreboard();
	}

	private unsafe void _0021LanguageScoreboard()
	{
		//IL_001a: Expected I, but got I8
		BlingLanguageScoreboard* pScoreboard = m_pScoreboard;
		if (0L != (nint)pScoreboard)
		{
			global::_003CModule_003E.delete(pScoreboard);
			m_pScoreboard = null;
		}
	}

	public unsafe BlingLanguageScoreboard* GetScoreboard()
	{
		return m_pScoreboard;
	}

	public unsafe void Reset()
	{
		BlingLanguageScoreboard* pScoreboard = m_pScoreboard;
		if (0L == (nint)pScoreboard)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GD_0040HDGHDNNO_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 36, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BG_0040HOMNDPAH_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pScoreboard_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		global::_003CModule_003E.bling_002EBlingLanguageScoreboard_002EReset(pScoreboard);
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007ELanguageScoreboard();
			return;
		}
		try
		{
			_0021LanguageScoreboard();
		}
		finally
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~LanguageScoreboard()
	{
		Dispose(A_0: false);
	}
}
