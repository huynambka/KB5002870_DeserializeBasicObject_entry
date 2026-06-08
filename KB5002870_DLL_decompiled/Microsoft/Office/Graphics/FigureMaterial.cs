using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;

namespace Microsoft.Office.Graphics;

public struct FigureMaterial
{
	public SurfaceMaterial Front;

	public SurfaceMaterial Side;

	public MaterialType MaterialType;

	public unsafe FigureMaterial(MaterialPreset preset, Color diffuse, Color extrusionDiffuse, [MarshalAs(UnmanagedType.U1)] bool fSolidLineAndFill)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.FigureMaterial figureMaterial);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color2);
		global::_003CModule_003E.Gfx_002EFigureMaterial_002E_007Bctor_007D(&figureMaterial, (Gfx.MaterialPreset)preset, diffuse.GetInternal(&color), extrusionDiffuse.GetInternal(&color2), fSolidLineAndFill);
		MaterialType = (MaterialType)System.Runtime.CompilerServices.Unsafe.As<Gfx.FigureMaterial, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref figureMaterial, 160));
		SurfaceMaterial front = SurfaceMaterial.MakeExternal((Gfx.SurfaceMaterial*)(&figureMaterial));
		Front = front;
		SurfaceMaterial side = SurfaceMaterial.MakeExternal((Gfx.SurfaceMaterial*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref figureMaterial, 80)));
		Side = side;
	}

	public FigureMaterial(MaterialType materialTypeOption, SurfaceMaterial frontMaterial, SurfaceMaterial sideMaterial)
	{
		Front = frontMaterial;
		Side = sideMaterial;
		MaterialType = materialTypeOption;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(FigureMaterial a, FigureMaterial b)
	{
		int num = ((a.Front == b.Front && a.Side == b.Side && a.MaterialType == b.MaterialType) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(FigureMaterial a, FigureMaterial b)
	{
		return !(a == b);
	}

	internal unsafe Gfx.FigureMaterial* GetInternal(Gfx.FigureMaterial* P_0)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.SurfaceMaterial surfaceMaterial);
		Gfx.SurfaceMaterial* ptr = Side.GetInternal(&surfaceMaterial);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.SurfaceMaterial surfaceMaterial2);
		Gfx.SurfaceMaterial* ptr2 = Front.GetInternal(&surfaceMaterial2);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ptr2, 80);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 80L, ptr, 80);
		*(sbyte*)((ulong)(nint)P_0 + 160uL) = (sbyte)MaterialType;
		return P_0;
	}

	internal unsafe static FigureMaterial MakeExternal(Gfx.FigureMaterial* gfxSphereCoords)
	{
		//IL_000a: Expected I, but got I8
		SurfaceMaterial sideMaterial = SurfaceMaterial.MakeExternal((Gfx.SurfaceMaterial*)((ulong)(nint)gfxSphereCoords + 80uL));
		SurfaceMaterial frontMaterial = SurfaceMaterial.MakeExternal((Gfx.SurfaceMaterial*)gfxSphereCoords);
		return new FigureMaterial((MaterialType)(*(byte*)((ulong)(nint)gfxSphereCoords + 160uL)), frontMaterial, sideMaterial);
	}
}
