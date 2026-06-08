using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;

namespace Microsoft.Office.Graphics;

public struct SurfaceMaterial
{
	public static int DefaultSpecularPower = 80;

	public Color DiffuseColor;

	public float DiffuseFresnel;

	public float AlphaFresnel;

	public Color SpecularColor;

	public float SpecularPower;

	public bool HasBlinnHighlight;

	public Color AmbientColor;

	public Color EmissiveColor;

	public SurfaceMaterial(Color diffuseColorValue, Color specularColorValue, Color ambientColorValue, Color emissiveColorValue, float specularPowerValue, [MarshalAs(UnmanagedType.U1)] bool fBlinnHighlightValue, float diffuseFresnelValue, float alphaFresnelValue)
	{
		DiffuseColor = diffuseColorValue;
		DiffuseFresnel = diffuseFresnelValue;
		AlphaFresnel = alphaFresnelValue;
		SpecularColor = specularColorValue;
		SpecularPower = specularPowerValue;
		HasBlinnHighlight = fBlinnHighlightValue;
		AmbientColor = ambientColorValue;
		EmissiveColor = emissiveColorValue;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(SurfaceMaterial a, SurfaceMaterial b)
	{
		int num = ((a.DiffuseColor == b.DiffuseColor && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.DiffuseFresnel, b.DiffuseFresnel) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.AlphaFresnel, b.AlphaFresnel) && a.SpecularColor == b.SpecularColor && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.SpecularPower, b.SpecularPower) && a.HasBlinnHighlight == b.HasBlinnHighlight && a.AmbientColor == b.AmbientColor && a.EmissiveColor == b.EmissiveColor) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(SurfaceMaterial a, SurfaceMaterial b)
	{
		return !(a == b);
	}

	internal unsafe Gfx.SurfaceMaterial* GetInternal(Gfx.SurfaceMaterial* P_0)
	{
		float alphaFresnel = AlphaFresnel;
		float diffuseFresnel = DiffuseFresnel;
		bool hasBlinnHighlight = HasBlinnHighlight;
		float specularPower = SpecularPower;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
		GEL.Color* ptr = EmissiveColor.GetInternal(&color);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color2);
		GEL.Color* ptr2 = AmbientColor.GetInternal(&color2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color3);
		GEL.Color* ptr3 = SpecularColor.GetInternal(&color3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color4);
		GEL.Color* ptr4 = DiffuseColor.GetInternal(&color4);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ptr4, 16);
		*(float*)((ulong)(nint)P_0 + 16uL) = diffuseFresnel;
		*(float*)((ulong)(nint)P_0 + 20uL) = alphaFresnel;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 24L, ptr3, 16);
		*(float*)((ulong)(nint)P_0 + 40uL) = specularPower;
		*(bool*)((ulong)(nint)P_0 + 44uL) = hasBlinnHighlight;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 48L, ptr2, 16);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 64L, ptr, 16);
		return P_0;
	}

	internal unsafe static SurfaceMaterial MakeExternal(Gfx.SurfaceMaterial* gfxSurfaceMaterial)
	{
		GEL.Color color = *(GEL.Color*)((ulong)(nint)gfxSurfaceMaterial + 64uL);
		Color emissiveColorValue = new Color(*(float*)(&color), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 12)));
		GEL.Color color2 = *(GEL.Color*)((ulong)(nint)gfxSurfaceMaterial + 48uL);
		Color ambientColorValue = new Color(*(float*)(&color2), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color2, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color2, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color2, 12)));
		GEL.Color color3 = *(GEL.Color*)((ulong)(nint)gfxSurfaceMaterial + 24uL);
		Color specularColorValue = new Color(*(float*)(&color3), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color3, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color3, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color3, 12)));
		GEL.Color color4 = *(GEL.Color*)gfxSurfaceMaterial;
		Color diffuseColorValue = new Color(*(float*)(&color4), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color4, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color4, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color4, 12)));
		return new SurfaceMaterial(diffuseColorValue, specularColorValue, ambientColorValue, emissiveColorValue, *(float*)((ulong)(nint)gfxSurfaceMaterial + 40uL), *(bool*)((ulong)(nint)gfxSurfaceMaterial + 44uL), *(float*)((ulong)(nint)gfxSurfaceMaterial + 16uL), *(float*)((ulong)(nint)gfxSurfaceMaterial + 20uL));
	}
}
