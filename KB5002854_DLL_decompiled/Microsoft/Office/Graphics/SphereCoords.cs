using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Gfx;

namespace Microsoft.Office.Graphics;

public class SphereCoords : IDisposable
{
	private unsafe Gfx.SphereCoords* m_pSphereCoords;

	public unsafe Point3D Position
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Point3D point3D);
			*(float*)(&point3D) = 0f;
			System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 4)) = 0f;
			System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 8)) = 0f;
			global::_003CModule_003E.Gfx_002ESphereCoords_002EGetPosition(m_pSphereCoords, &point3D);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
			result.X = *(float*)(&point3D);
			result.Y = System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 4));
			result.Z = System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 8));
			return result;
		}
	}

	public unsafe float Revolution
	{
		get
		{
			return *(float*)((ulong)(nint)m_pSphereCoords + 8uL);
		}
		set
		{
			*(float*)((ulong)(nint)m_pSphereCoords + 8uL) = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(value);
		}
	}

	public unsafe float Longitude
	{
		get
		{
			return *(float*)((ulong)(nint)m_pSphereCoords + 4uL);
		}
		set
		{
			*(float*)((ulong)(nint)m_pSphereCoords + 4uL) = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(value);
		}
	}

	public unsafe float Latitude
	{
		get
		{
			return *(float*)m_pSphereCoords;
		}
		set
		{
			*(float*)m_pSphereCoords = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(value);
		}
	}

	public unsafe SphereCoords(Point3D upVector, Point3D lookAtVector)
	{
		void* intPtr = global::_003CModule_003E.Ofc_002EMalloc(12uL);
		float z = lookAtVector.Z;
		float y = lookAtVector.Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D);
		*(float*)(&vector3D) = lookAtVector.X;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 4)) = y;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 8)) = z;
		float z2 = upVector.Z;
		float y2 = upVector.Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D2);
		*(float*)(&vector3D2) = upVector.X;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 4)) = y2;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 8)) = z2;
		Gfx.SphereCoords* pSphereCoords = global::_003CModule_003E.Gfx_002ESphereCoords_002E_007Bctor_007D((Gfx.SphereCoords*)intPtr, &vector3D2, &vector3D);
		m_pSphereCoords = pSphereCoords;
	}

	public unsafe SphereCoords(SphereCoords other)
	{
		//IL_0053: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(12uL);
		Gfx.SphereCoords* p = (Gfx.SphereCoords*)ptr;
		try
		{
			Gfx.SphereCoords* pSphereCoords = other.m_pSphereCoords;
			float angle = *(float*)((ulong)(nint)pSphereCoords + 8uL);
			float angle2 = *(float*)((ulong)(nint)pSphereCoords + 4uL);
			float angle3 = *(float*)pSphereCoords;
			*(float*)ptr = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(angle3);
			*(float*)((ulong)(nint)ptr + 4uL) = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(angle2);
			*(float*)((ulong)(nint)ptr + 8uL) = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(angle);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		m_pSphereCoords = (Gfx.SphereCoords*)ptr;
	}

	public unsafe SphereCoords()
	{
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(12uL);
		*(float*)ptr = 0f;
		*(float*)((ulong)(nint)ptr + 4uL) = 0f;
		*(float*)((ulong)(nint)ptr + 8uL) = 0f;
		m_pSphereCoords = (Gfx.SphereCoords*)ptr;
	}

	public unsafe SphereCoords(float latitude, float longitude, float revolution)
	{
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(12uL);
		*(float*)ptr = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(latitude);
		*(float*)((ulong)(nint)ptr + 4uL) = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(longitude);
		*(float*)((ulong)(nint)ptr + 8uL) = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(revolution);
		m_pSphereCoords = (Gfx.SphereCoords*)ptr;
	}

	private void _007ESphereCoords()
	{
		_0021SphereCoords();
	}

	private unsafe void _0021SphereCoords()
	{
		//IL_0018: Expected I, but got I8
		Gfx.SphereCoords* pSphereCoords = m_pSphereCoords;
		if (pSphereCoords != null)
		{
			global::_003CModule_003E.delete(pSphereCoords);
			m_pSphereCoords = null;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool FZero()
	{
		return global::_003CModule_003E.Gfx_002ESphereCoords_002EFZero(m_pSphereCoords);
	}

	public unsafe void SetLatitudeAndLongitude(Point3D position, Point3D referencePole)
	{
		float z = referencePole.Z;
		float y = referencePole.Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Point3D point3D);
		*(float*)(&point3D) = referencePole.X;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 4)) = y;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 8)) = z;
		float z2 = position.Z;
		float y2 = position.Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Point3D point3D2);
		*(float*)(&point3D2) = position.X;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D2, 4)) = y2;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D2, 8)) = z2;
		global::_003CModule_003E.Gfx_002ESphereCoords_002ESetLatitudeAndLongitude(m_pSphereCoords, &point3D2, &point3D);
	}

	public unsafe void SetEulerRotation(float x, float y)
	{
		Gfx.SphereCoords* pSphereCoords = m_pSphereCoords;
		*(float*)pSphereCoords = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(x);
		*(float*)((ulong)(nint)pSphereCoords + 4uL) = global::_003CModule_003E.Gfx_002ESphereCoords_002ENormalizeAngle(y);
		*(float*)((ulong)(nint)pSphereCoords + 8uL) = 0f;
	}

	public unsafe void RotateHorizontal(float angle)
	{
		global::_003CModule_003E.Gfx_002ESphereCoords_002ERotateHorizontal(m_pSphereCoords, angle);
	}

	public unsafe void RotateVertical(float angle)
	{
		global::_003CModule_003E.Gfx_002ESphereCoords_002ERotateVertical(m_pSphereCoords, angle);
	}

	public unsafe void Revolve(float angle)
	{
		global::_003CModule_003E.Gfx_002ESphereCoords_002ERevolve(m_pSphereCoords, angle);
	}

	public unsafe void RotateSphereCoordsAroundZ(float angle)
	{
		global::_003CModule_003E.Gfx_002ESphereCoords_002ERotateSphereCoordsAroundZ(m_pSphereCoords, angle);
	}

	public unsafe void Offset(SphereCoords other)
	{
		global::_003CModule_003E.Gfx_002ESphereCoords_002EOffset(m_pSphereCoords, other.m_pSphereCoords);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool operator ==(SphereCoords b)
	{
		Gfx.SphereCoords* pSphereCoords = b.m_pSphereCoords;
		return global::_003CModule_003E.Gfx_002ESphereCoords_002E_003D_003D(m_pSphereCoords, pSphereCoords);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool operator !=(SphereCoords b)
	{
		Gfx.SphereCoords* pSphereCoords = b.m_pSphereCoords;
		return !global::_003CModule_003E.Gfx_002ESphereCoords_002E_003D_003D(m_pSphereCoords, pSphereCoords);
	}

	internal unsafe Gfx.SphereCoords* GetInternal()
	{
		return m_pSphereCoords;
	}

	internal unsafe static SphereCoords MakeExternal(Gfx.SphereCoords* gfxSphereCoords)
	{
		float revolution = *(float*)((ulong)(nint)gfxSphereCoords + 8uL);
		float longitude = *(float*)((ulong)(nint)gfxSphereCoords + 4uL);
		float latitude = *(float*)gfxSphereCoords;
		return new SphereCoords(latitude, longitude, revolution);
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021SphereCoords();
			return;
		}
		try
		{
			_0021SphereCoords();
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

	~SphereCoords()
	{
		Dispose(A_0: false);
	}
}
