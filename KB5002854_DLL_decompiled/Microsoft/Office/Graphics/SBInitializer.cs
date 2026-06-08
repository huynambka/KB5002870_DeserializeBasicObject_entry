using System.Runtime.CompilerServices;

namespace Microsoft.Office.Graphics;

public class SBInitializer
{
	public static bool started = false;

	public unsafe static int StartSB()
	{
		//IL_0026: Expected I, but got I8
		if (!started)
		{
			if (InitGdiplus() < 0)
			{
				return 1;
			}
			if (!global::_003CModule_003E.Mso_002EGraphics_002ECreatePublicFactory() || !global::_003CModule_003E.Mso_002EGraphics_002ECreate2DFactory())
			{
				return 2;
			}
			global::_003CModule_003E.Gfx_002EInit(null);
			started = true;
		}
		return 0;
	}

	public static void StopSB()
	{
		if (started)
		{
			global::_003CModule_003E.Gfx_002EFini();
			global::_003CModule_003E.Mso_002EGraphics_002EDestroyPublicFactory();
			global::_003CModule_003E.Mso_002EGraphics_002EDestroy2DFactory();
			started = false;
		}
	}

	private unsafe static int InitGdiplus()
	{
		//IL_000d: Expected I, but got I8
		//IL_0053: Expected I, but got I8
		global::_003CModule_003E.g_hModuleGdiplus = global::_003CModule_003E.Mso_002ESafeLoadLibrary((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BI_0040BNAEGHBJ_0040_003F_0024AAg_003F_0024AAd_003F_0024AAi_003F_0024AAp_003F_0024AAl_003F_0024AAu_003F_0024AAs_003F_0024AA_003F4_003F_0024AAd_003F_0024AAl_003F_0024AAl_003F_0024AA_003F_0024AA_0040), null, 0u);
		delegate* unmanaged[Cdecl, Cdecl]<ulong*, GdiplusStartupInput*, ulong*, Status> procAddress = (delegate* unmanaged[Cdecl, Cdecl]<ulong*, GdiplusStartupInput*, ulong*, Status>)global::_003CModule_003E.GetProcAddress(global::_003CModule_003E.g_hModuleGdiplus, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0P_0040NIGHOHPH_0040GdiplusStartup_003F_0024AA_0040));
		if (procAddress == (delegate* unmanaged[Cdecl, Cdecl]<ulong*, GdiplusStartupInput*, ulong*, Status>)null)
		{
			return -2147467259;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GdiplusStartupInput gdiplusStartupInput);
		*(int*)(&gdiplusStartupInput) = 1;
		System.Runtime.CompilerServices.Unsafe.As<GdiplusStartupInput, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gdiplusStartupInput, 8)) = 0L;
		System.Runtime.CompilerServices.Unsafe.As<GdiplusStartupInput, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gdiplusStartupInput, 16)) = 0;
		System.Runtime.CompilerServices.Unsafe.As<GdiplusStartupInput, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gdiplusStartupInput, 20)) = 0;
		return (procAddress((ulong*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x41d0ed77_002Eg_gdiplusToken), &gdiplusStartupInput, null) != 0) ? (-2147467259) : 0;
	}

	private unsafe static void ShutdownGdiplus()
	{
		delegate* unmanaged[Cdecl, Cdecl]<ulong, void> procAddress = (delegate* unmanaged[Cdecl, Cdecl]<ulong, void>)global::_003CModule_003E.GetProcAddress(global::_003CModule_003E.g_hModuleGdiplus, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BA_0040OMKIAPCJ_0040GdiplusShutdown_003F_0024AA_0040));
		if (procAddress != (delegate* unmanaged[Cdecl, Cdecl]<ulong, void>)null)
		{
			procAddress(global::_003CModule_003E._003FA0x41d0ed77_002Eg_gdiplusToken);
		}
	}
}
