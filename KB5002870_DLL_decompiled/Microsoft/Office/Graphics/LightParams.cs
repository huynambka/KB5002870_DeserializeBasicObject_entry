using System.Runtime.InteropServices;
using Gfx;

namespace Microsoft.Office.Graphics;

public class LightParams
{
	public LightRigType LightType;

	public LightRigDirection LightDirection;

	public SphereCoords LightRotation;

	public bool HasRotation;

	public LightParams(LightRigType lightTypePreset, LightRigDirection lightDirectionPreset, [MarshalAs(UnmanagedType.U1)] bool fLightHasRotation, SphereCoords lightRotationAngles)
	{
		LightType = lightTypePreset;
		LightDirection = lightDirectionPreset;
		HasRotation = fLightHasRotation;
		base._002Ector();
		LightRotation = lightRotationAngles;
	}

	public LightParams(LightRigType lightTypePreset, LightRigDirection lightDirectionPreset)
	{
		LightType = lightTypePreset;
		LightDirection = lightDirectionPreset;
		HasRotation = false;
		base._002Ector();
		LightRotation = new SphereCoords();
	}

	public LightParams()
	{
		LightType = LightRigType.LightRigThreePoint;
		LightDirection = LightRigDirection.LightRigDirectionTop;
		HasRotation = false;
		base._002Ector();
		LightRotation = new SphereCoords();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool operator ==(LightParams a, LightParams b)
	{
		int num;
		if (a.LightType == b.LightType && a.LightDirection == b.LightDirection && a.HasRotation == b.HasRotation)
		{
			SphereCoords lightRotation = b.LightRotation;
			if (global::_003CModule_003E.Gfx_002ESphereCoords_002E_003D_003D(a.LightRotation.GetInternal(), lightRotation.GetInternal()))
			{
				num = 1;
				goto IL_004f;
			}
		}
		num = 0;
		goto IL_004f;
		IL_004f:
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(LightParams a, LightParams b)
	{
		return !(a == b);
	}

	internal unsafe Gfx.LightParams* GetInternal(Gfx.LightParams* P_0)
	{
		Gfx.SphereCoords* ptr = LightRotation.GetInternal();
		bool hasRotation = HasRotation;
		Gfx.LightRigDirection lightDirection = (Gfx.LightRigDirection)LightDirection;
		*(LightRigType*)P_0 = LightType;
		*(Gfx.LightRigDirection*)((ulong)(nint)P_0 + 4uL) = lightDirection;
		*(float*)((ulong)(nint)P_0 + 8uL) = *(float*)ptr;
		*(float*)((long)(nint)P_0 + 8L + 4) = *(float*)((ulong)(nint)ptr + 4uL);
		*(float*)((long)(nint)P_0 + 8L + 8) = *(float*)((ulong)(nint)ptr + 8uL);
		*(bool*)((ulong)(nint)P_0 + 20uL) = hasRotation;
		return P_0;
	}

	internal unsafe static LightParams MakeExternal(Gfx.LightParams* gfxLightParams)
	{
		//IL_0016: Expected I, but got I8
		return new LightParams(*(LightRigType*)gfxLightParams, *(LightRigDirection*)((ulong)(nint)gfxLightParams + 4uL), *(bool*)((ulong)(nint)gfxLightParams + 20uL), SphereCoords.MakeExternal((Gfx.SphereCoords*)((ulong)(nint)gfxLightParams + 8uL)));
	}
}
