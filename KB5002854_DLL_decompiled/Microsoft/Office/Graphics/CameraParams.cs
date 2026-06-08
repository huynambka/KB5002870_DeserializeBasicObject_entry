using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Gfx;

namespace Microsoft.Office.Graphics;

public class CameraParams(SphereCoords cameraRotation, float cameraFieldOfView, float cameraObliqueMagnitude, float cameraObliqueAngle)
{
	public SphereCoords Rotation;

	public float FieldOfView;

	public float ObliqueMagnitude;

	public float ObliqueAngle;

	public unsafe CameraParams(CameraType cameraTypePreset)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.CameraParams cameraParams);
		global::_003CModule_003E.Gfx_002ECameraParams_002E_007Bctor_007D(&cameraParams, (Gfx.CameraType)cameraTypePreset);
		Rotation = SphereCoords.MakeExternal((Gfx.SphereCoords*)(&cameraParams));
		FieldOfView = System.Runtime.CompilerServices.Unsafe.As<Gfx.CameraParams, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cameraParams, 12));
		ObliqueMagnitude = System.Runtime.CompilerServices.Unsafe.As<Gfx.CameraParams, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cameraParams, 16));
		ObliqueAngle = System.Runtime.CompilerServices.Unsafe.As<Gfx.CameraParams, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cameraParams, 20));
	}

	public CameraParams(SphereCoords cameraRotation, float cameraFieldOfView, float cameraObliqueMagnitude, float cameraObliqueAngle)
	{
		Rotation = cameraRotation;
		FieldOfView = cameraFieldOfView;
		ObliqueMagnitude = cameraObliqueMagnitude;
		ObliqueAngle = cameraObliqueAngle;
		base._002Ector();
	}

	public CameraParams()
	{
		FieldOfView = 0f;
		ObliqueMagnitude = 0f;
		ObliqueAngle = 0f;
		base._002Ector();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool operator ==(CameraParams a, CameraParams b)
	{
		SphereCoords rotation = b.Rotation;
		int num = ((global::_003CModule_003E.Gfx_002ESphereCoords_002E_003D_003D(a.Rotation.GetInternal(), rotation.GetInternal()) && (double)a.FieldOfView == (double)b.FieldOfView && (double)a.ObliqueMagnitude == (double)b.ObliqueMagnitude && (double)a.ObliqueAngle == (double)b.ObliqueAngle) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(CameraParams a, CameraParams b)
	{
		return !(a == b);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Is2D()
	{
		int num = ((Rotation.FZero() && FieldOfView == 0f && ObliqueMagnitude == 0f && ObliqueAngle == 0f) ? 1 : 0);
		return (byte)num != 0;
	}

	public unsafe CameraType GetEquivalentCameraPreset()
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.CameraParams cameraParams);
		GetInternal(&cameraParams);
		return (CameraType)global::_003CModule_003E.Gfx_002ECameraParams_002EGetEquivalentCameraPreset(&cameraParams);
	}

	internal unsafe Gfx.CameraParams* GetInternal(Gfx.CameraParams* P_0)
	{
		float obliqueAngle = ObliqueAngle;
		float obliqueMagnitude = ObliqueMagnitude;
		float fieldOfView = FieldOfView;
		Gfx.SphereCoords* ptr = Rotation.GetInternal();
		*(float*)P_0 = *(float*)ptr;
		*(float*)((ulong)(nint)P_0 + 4uL) = *(float*)((ulong)(nint)ptr + 4uL);
		*(float*)((ulong)(nint)P_0 + 8uL) = *(float*)((ulong)(nint)ptr + 8uL);
		*(float*)((ulong)(nint)P_0 + 12uL) = fieldOfView;
		*(float*)((ulong)(nint)P_0 + 16uL) = obliqueMagnitude;
		*(float*)((ulong)(nint)P_0 + 20uL) = obliqueAngle;
		*(double*)((ulong)(nint)P_0 + 24uL) = 0.0;
		*(double*)((long)(nint)P_0 + 24L + 8) = 0.0;
		*(sbyte*)((ulong)(nint)P_0 + 40uL) = 0;
		return P_0;
	}

	internal unsafe static CameraParams MakeExternal(Gfx.CameraParams* gfxCameraParams)
	{
		return new CameraParams(SphereCoords.MakeExternal((Gfx.SphereCoords*)gfxCameraParams), *(float*)((ulong)(nint)gfxCameraParams + 12uL), *(float*)((ulong)(nint)gfxCameraParams + 16uL), *(float*)((ulong)(nint)gfxCameraParams + 20uL));
	}
}
