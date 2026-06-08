using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Gfx;

namespace Microsoft.Office.Graphics;

public class FigureBevel(FigureBevelCap bevelTop, FigureBevelCap bevelBottom, float extrusionHeight, TextureMode texMode, TextureFaces texFaces, float texTiles)
{
	public FigureBevelCap Top;

	public FigureBevelCap Bottom;

	public float Height;

	public TextureMode TextureMode;

	public TextureFaces TextureFaces;

	public float Tiles;

	public virtual bool HasBevel
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			int num = ((Height != 0f || bevelTop.HasBevel || Bottom.HasBevel) ? 1 : 0);
			return (byte)num != 0;
		}
	}

	public FigureBevel(FigureBevelCap bevelTop, FigureBevelCap bevelBottom, float extrusionHeight, TextureMode texMode, TextureFaces texFaces, float texTiles)
	{
		Top = bevelTop;
		Bottom = bevelBottom;
		Height = extrusionHeight;
		TextureMode = texMode;
		TextureFaces = texFaces;
		Tiles = texTiles;
		base._002Ector();
	}

	public FigureBevel(FigureBevelCap bevelTop, FigureBevelCap bevelBottom, float extrusionHeight)
	{
		Top = bevelTop;
		Bottom = bevelBottom;
		Height = extrusionHeight;
		TextureMode = TextureMode.TextureModePlanarZ;
		TextureFaces = TextureFaces.TextureFacesAll;
		Tiles = 1f;
		base._002Ector();
	}

	public FigureBevel()
	{
		Height = 0f;
		TextureMode = TextureMode.TextureModePlanarZ;
		TextureFaces = TextureFaces.TextureFacesAll;
		Tiles = 1f;
		base._002Ector();
	}

	internal unsafe Gfx.FigureBevel* GetInternal(Gfx.FigureBevel* P_0)
	{
		float tiles = Tiles;
		Gfx.TextureFaces textureFaces = (Gfx.TextureFaces)TextureFaces;
		Gfx.TextureMode textureMode = (Gfx.TextureMode)TextureMode;
		float height = Height;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.FigureBevelCap figureBevelCap);
		Gfx.FigureBevelCap* ptr = Bottom.GetInternal(&figureBevelCap);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.FigureBevelCap figureBevelCap2);
		Gfx.FigureBevelCap* ptr2 = bevelTop.GetInternal(&figureBevelCap2);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ptr2, 12);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 12L, ptr, 12);
		*(float*)((ulong)(nint)P_0 + 24uL) = height;
		*(Gfx.TextureMode*)((ulong)(nint)P_0 + 28uL) = textureMode;
		*(Gfx.TextureFaces*)((ulong)(nint)P_0 + 29uL) = textureFaces;
		*(float*)((ulong)(nint)P_0 + 32uL) = tiles;
		return P_0;
	}

	internal unsafe static FigureBevel MakeExternal(Gfx.FigureBevel* figureBevel)
	{
		//IL_000a: Expected I, but got I8
		FigureBevelCap bevelBottom = FigureBevelCap.MakeExternal((Gfx.FigureBevelCap*)((ulong)(nint)figureBevel + 12uL));
		return new FigureBevel(FigureBevelCap.MakeExternal((Gfx.FigureBevelCap*)figureBevel), bevelBottom, *(float*)((ulong)(nint)figureBevel + 24uL), (TextureMode)(*(byte*)((ulong)(nint)figureBevel + 28uL)), (TextureFaces)(*(byte*)((ulong)(nint)figureBevel + 29uL)), *(float*)((ulong)(nint)figureBevel + 32uL));
	}
}
