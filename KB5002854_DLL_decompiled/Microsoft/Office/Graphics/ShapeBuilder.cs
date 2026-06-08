using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using ARC;
using GEL;
using Gfx;
using Math;
using Ofc;

namespace Microsoft.Office.Graphics;

public class ShapeBuilder : IDisposable
{
	protected unsafe TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* m_ppShapeBuilder;

	public unsafe virtual bool CanRender
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 360)))((nint)ppShapeBuilder) != 0;
		}
	}

	public unsafe virtual bool HasSpecialTransform
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 352)))((nint)ppShapeBuilder) != 0;
		}
	}

	public unsafe virtual bool HasKeepFlat
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 344)))((nint)ppShapeBuilder) != 0;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			//IL_0019: Expected I, but got I8
			//IL_0019: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppShapeBuilder + 336)))((nint)ppShapeBuilder, value ? ((byte)1) : ((byte)0));
		}
	}

	public unsafe virtual bool Has3DEnabled
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 328)))((nint)ppShapeBuilder) != 0;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			//IL_0019: Expected I, but got I8
			//IL_0019: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppShapeBuilder + 320)))((nint)ppShapeBuilder, value ? ((byte)1) : ((byte)0));
		}
	}

	public unsafe virtual bool AvoidAntialiasing
	{
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			//IL_0019: Expected I, but got I8
			//IL_0019: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppShapeBuilder + 312)))((nint)ppShapeBuilder, value ? ((byte)1) : ((byte)0));
		}
	}

	public unsafe virtual bool CacheEnabled
	{
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			//IL_0019: Expected I, but got I8
			//IL_0019: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppShapeBuilder + 280)))((nint)ppShapeBuilder, value ? ((byte)1) : ((byte)0));
		}
	}

	public unsafe virtual Rect PixelBounds
	{
		get
		{
			//IL_001c: Expected I, but got I8
			//IL_001c: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleRectPx_003Cint_003E tConvertibleRectPx_003Cint_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			return Rect.MakeExternal(global::_003CModule_003E.Gfx_002ETConvertibleRectPx_003Cint_003E_002E_002E_003FAURect_0040GEL_0040_0040(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleRectPx_003Cint_003E*, byte, byte, TConvertibleRectPx_003Cint_003E*>)(*(ulong*)(*(long*)ppShapeBuilder + 240)))((nint)ppShapeBuilder, &tConvertibleRectPx_003Cint_003E, 0, 0), &rect));
		}
	}

	public unsafe virtual Rect Bounds
	{
		get
		{
			//IL_001c: Expected I, but got I8
			//IL_001c: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleRectPx_003Cdouble_003E tConvertibleRectPx_003Cdouble_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			global::_003CModule_003E.Gfx_002ETConvertibleRectPx_003Cdouble_003E_002E_002E_003FAURect_0040GEL_0040_0040(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleRectPx_003Cdouble_003E*, byte, byte, TConvertibleRectPx_003Cdouble_003E*>)(*(ulong*)(*(long*)ppShapeBuilder + 232)))((nint)ppShapeBuilder, &tConvertibleRectPx_003Cdouble_003E, 0, 0), &rect);
			return Rect.MakeExternal(&rect);
		}
	}

	public unsafe virtual Matrix16 DocumentTransform
	{
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			return Matrix16.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Gfx.Matrix16*>)(*(ulong*)(*(long*)ppShapeBuilder + 192)))((nint)ppShapeBuilder));
		}
		set
		{
			//IL_0020: Expected I, but got I8
			//IL_0020: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Matrix16 matrix);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Gfx.Matrix16*, void>)(*(ulong*)(*(long*)ppShapeBuilder + 184)))((nint)ppShapeBuilder, value.GetInternal(&matrix));
		}
	}

	public unsafe virtual Point2D DocumentOffset
	{
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			//IL_0017: Expected I8, but got I
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Vector*>)(*(ulong*)(*(long*)ppShapeBuilder + 176)))((nint)ppShapeBuilder);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref vector, num, 16);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
			result.X = (float)(*(double*)(&vector));
			result.Y = (float)System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector, 8));
			return result;
		}
		set
		{
			//IL_0032: Expected I, but got I8
			//IL_0032: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
			*(double*)(&vector) = value.X;
			System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector, 8)) = value.Y;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Vector*, void>)(*(ulong*)(*(long*)ppShapeBuilder + 168)))((nint)ppShapeBuilder, &vector);
		}
	}

	public unsafe virtual Path ShapeSpaceClipPath
	{
		set
		{
			//IL_003a: Expected I, but got I8
			//IL_003a: Expected I, but got I8
			//IL_003a: Expected I, but got I8
			//IL_0020: Expected I, but got I8
			//IL_0020: Expected I, but got I8
			IPath* ptr = value.GetInternal();
			if (ptr != null)
			{
				long ppShapeBuilder = *(long*)m_ppShapeBuilder;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 120)))((nint)ppShapeBuilder, ptr);
			}
			else
			{
				long ppShapeBuilder = *(long*)m_ppShapeBuilder;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 120)))((nint)ppShapeBuilder, null);
			}
		}
	}

	public unsafe virtual Rect ShapeSpaceClipRect
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			return Rect.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*>)(*(ulong*)(*(long*)ppShapeBuilder + 112)))((nint)ppShapeBuilder));
		}
		set
		{
			//IL_001e: Expected I, but got I8
			//IL_001e: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 104)))((nint)ppShapeBuilder, value.GetInternal(&rect));
		}
	}

	public unsafe virtual int SpecialEffectsSpaceLevel
	{
		set
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 96)))((nint)ppShapeBuilder, value);
		}
	}

	public unsafe virtual CustomRotation SpecialEffectsRotation
	{
		set
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.CustomRotation, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 88)))((nint)ppShapeBuilder, (GEL.CustomRotation)value);
		}
	}

	public unsafe virtual Rect SpecialEffectsBounds
	{
		set
		{
			//IL_001e: Expected I, but got I8
			//IL_001e: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 72)))((nint)ppShapeBuilder, value.GetInternal(&rect));
		}
	}

	public unsafe virtual EffectFlags EnabledEffects
	{
		set
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IEffectParams.EffectFlags, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 64)))((nint)ppShapeBuilder, (IEffectParams.EffectFlags)value);
		}
	}

	public unsafe virtual EffectParams EffectParams
	{
		set
		{
			//IL_001b: Expected I, but got I8
			//IL_001b: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IEffectParams*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 48)))((nint)ppShapeBuilder, EffectParams.GetInternal(value));
		}
	}

	protected unsafe ShapeBuilder()
	{
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppShapeBuilder = (TCntPtr_003CGfx_003A_003AIShapeBuilder_003E*)ptr;
	}

	private void _007EShapeBuilder()
	{
		_0021ShapeBuilder();
	}

	private unsafe void _0021ShapeBuilder()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ppShapeBuilder = m_ppShapeBuilder;
		if (ppShapeBuilder != null)
		{
			TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ptr = ppShapeBuilder;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppShapeBuilder = null;
		}
	}

	public unsafe void DestroyCache()
	{
		//IL_0013: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 32)))((nint)ppShapeBuilder);
	}

	public unsafe void SetSpecialEffectsFontMetrics(float fontHeightInPts, float actualLineAscent, float actualLineDescent)
	{
		//IL_001b: Expected I, but got I8
		//IL_001b: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, double, double, double, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 80)))((nint)ppShapeBuilder, fontHeightInPts, actualLineAscent, actualLineDescent);
	}

	public unsafe void SetLightParams(LightParams lightParams)
	{
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.LightParams lightParams2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Gfx.LightParams*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 136)))((nint)ppShapeBuilder, lightParams.GetInternal(&lightParams2));
	}

	public unsafe void SetCameraParams(CameraParams cameraParams)
	{
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.CameraParams cameraParams2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Gfx.CameraParams*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 152)))((nint)ppShapeBuilder, cameraParams.GetInternal(&cameraParams2));
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool RemoveFromGroup()
	{
		//IL_0013: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 40)))((nint)ppShapeBuilder) != 0;
	}

	public unsafe void SetViewScale(ViewScale viewScale)
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IViewScale*, void>)(*(ulong*)(*(long*)ppShapeBuilder + 216)))((nint)ppShapeBuilder, ViewScale.GetInternal(viewScale));
	}

	public unsafe Rect GetBounds([MarshalAs(UnmanagedType.U1)] bool f2DOnly, [MarshalAs(UnmanagedType.U1)] bool fTight)
	{
		//IL_001c: Expected I, but got I8
		//IL_001c: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleRectPx_003Cdouble_003E tConvertibleRectPx_003Cdouble_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		global::_003CModule_003E.Gfx_002ETConvertibleRectPx_003Cdouble_003E_002E_002E_003FAURect_0040GEL_0040_0040(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleRectPx_003Cdouble_003E*, byte, byte, TConvertibleRectPx_003Cdouble_003E*>)(*(ulong*)(*(long*)ppShapeBuilder + 232)))((nint)ppShapeBuilder, &tConvertibleRectPx_003Cdouble_003E, f2DOnly ? ((byte)1) : ((byte)0), fTight ? ((byte)1) : ((byte)0)), &rect);
		return Rect.MakeExternal(&rect);
	}

	public unsafe Rect GetPixelBounds([MarshalAs(UnmanagedType.U1)] bool f2DOnly, [MarshalAs(UnmanagedType.U1)] bool fTight)
	{
		//IL_001c: Expected I, but got I8
		//IL_001c: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleRectPx_003Cint_003E tConvertibleRectPx_003Cint_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		return Rect.MakeExternal(global::_003CModule_003E.Gfx_002ETConvertibleRectPx_003Cint_003E_002E_002E_003FAURect_0040GEL_0040_0040(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleRectPx_003Cint_003E*, byte, byte, TConvertibleRectPx_003Cint_003E*>)(*(ulong*)(*(long*)ppShapeBuilder + 240)))((nint)ppShapeBuilder, &tConvertibleRectPx_003Cint_003E, f2DOnly ? ((byte)1) : ((byte)0), fTight ? ((byte)1) : ((byte)0)), &rect));
	}

	public unsafe Matrix16 GetShapeToViewMatrix([MarshalAs(UnmanagedType.U1)] bool fIncludeDocumentOffset, float planeHeight)
	{
		//IL_001d: Expected I, but got I8
		//IL_001d: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Matrix16 matrix);
		return Matrix16.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Gfx.Matrix16*, byte, float, byte, Gfx.Matrix16*>)(*(ulong*)(*(long*)ppShapeBuilder + 248)))((nint)ppShapeBuilder, &matrix, fIncludeDocumentOffset ? ((byte)1) : ((byte)0), planeHeight, 0));
	}

	public unsafe Point2D Project(Point2D uv, float planeHeight)
	{
		//IL_0025: Expected I, but got I8
		//IL_0025: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point2);
		return Point2D.MakeExternal(*((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, Point*, float, byte, Point*>)(*(ulong*)(*(long*)ppShapeBuilder + 256)))((nint)ppShapeBuilder, &point, uv.GetInternal(&point2), planeHeight, 0));
	}

	public unsafe Point2D Unproject(Point2D xy, float planeHeight)
	{
		//IL_0024: Expected I, but got I8
		//IL_0024: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point2);
		return Point2D.MakeExternal(*((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, Point*, float, Point*>)(*(ulong*)(*(long*)ppShapeBuilder + 264)))((nint)ppShapeBuilder, &point, xy.GetInternal(&point2), planeHeight));
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool HitTest(Point2D position, [MarshalAs(UnmanagedType.U1)] bool f2DOnly)
	{
		//IL_0024: Expected I, but got I8
		//IL_0024: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, float, byte, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 272)))((nint)ppShapeBuilder, position.GetInternal(&point), f2DOnly ? 1 : 0, 0) != 0;
	}

	public unsafe void DrawToDc(IntPtr hdc, Rect clipRect, Matrix9A transform)
	{
		//IL_002b: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CRect cRect);
		CRect* internalAsCRect = clipRect.GetInternalAsCRect(&cRect);
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
		GEL.Matrix9A* ptr = transform.GetInternal(&matrix9A);
		HDC__* ptr2 = (HDC__*)hdc.ToPointer();
		global::_003CModule_003E.Gfx_002EDrawShapeBuilderToHDC((IShapeBuilder*)ppShapeBuilder, ptr2, (TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E*)internalAsCRect, ptr, false);
	}

	public unsafe void DrawToDc(IntPtr hdc)
	{
		//IL_001d: Expected I, but got I8
		//IL_001d: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
		global::_003CModule_003E.Gfx_002EDrawShapeBuilderToHDC((IShapeBuilder*)(*(ulong*)m_ppShapeBuilder), (HDC__*)hdc.ToPointer(), null, global::_003CModule_003E.GEL_002EMatrix9A_002EIdentity(&matrix9A), false);
	}

	public unsafe static Image RenderToBitmap(IList<ShapeBuilder> shapes, IList<int> shapesToCaches, IList<ShapeBuilder> cachedShapes, Rect frame)
	{
		//Discarded unreachable code: IL_052e, IL_0531
		//IL_0007: Expected I8, but got I4
		//IL_0010: Expected I8, but got I
		//IL_03e6: Expected I, but got I8
		//IL_03b2: Expected I, but got I8
		//IL_04d1: Expected I, but got I8
		//IL_049c: Expected I, but got I8
		//IL_049c: Expected I, but got I8
		//IL_04ad: Expected I, but got I8
		//IL_0414: Expected I, but got I8
		//IL_0414: Expected I, but got I8
		//IL_04f9: Expected I, but got I8
		//IL_022f: Expected I, but got I8
		//IL_022f: Expected I, but got I8
		//IL_0440: Expected I, but got I8
		//IL_0440: Expected I, but got I8
		//IL_0118: Expected I, but got I8
		//IL_0118: Expected I, but got I8
		//IL_01f8: Expected I, but got I8
		//IL_020b: Expected I, but got I8
		//IL_020b: Expected I, but got I8
		//IL_0146: Expected I, but got I8
		//IL_0146: Expected I, but got I8
		//IL_0355: Expected I, but got I8
		//IL_0355: Expected I, but got I8
		//IL_0355: Expected I, but got I8
		//IL_026b: Expected I, but got I8
		//IL_0336: Expected I, but got I8
		//IL_0320: Expected I, but got I8
		//IL_02b2: Expected I, but got I8
		//IL_0314: Expected I, but got I8
		//IL_02da: Expected I, but got I8
		//IL_02df: Expected I, but got I8
		//IL_02f1: Expected I, but got I8
		//IL_0305: Expected I, but got I8
		ulong num = (ulong)global::_003CModule_003E.__CxxQueryExceptionSize();
		long num2 = (nint)stackalloc byte[(int)(num * 2)];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CRect cRect);
		TRect_003Cint_003E* ptr = global::_003CModule_003E.Ofc_002ECRect_002E_002EAEBU_003F_0024TRect_0040H_0040Math_0040_0040(frame.GetInternalAsCRect(&cRect));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj, ptr, 16);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out RenderOptions renderOptions);
		*(int*)(&renderOptions) = 1;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 4), ref obj, 16);
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 24)) = 0L;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 32)) = 0L;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 40)) = 3;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 44)) = 1;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 48)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 56)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 64)) = 0;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 65)) = 1;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003Cint_003E tArray_003Cint_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003Cint_003E));
		byte b = 0;
		Image result2;
		try
		{
			if (shapesToCaches != null)
			{
				int num3 = 0;
				if (0 < shapesToCaches.Count)
				{
					do
					{
						int num4 = shapesToCaches[num3];
						global::_003CModule_003E.Ofc_002ETArray_003Cint_003E_002EAdd_003Cint_003E(&tArray_003Cint_003E, &num4);
						num3++;
					}
					while (num3 < shapesToCaches.Count);
				}
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E obj2);
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&obj2));
			byte b2 = 0;
			try
			{
				if (cachedShapes != null)
				{
					int num5 = 0;
					if (0 < cachedShapes.Count)
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIShapeBuilder_003E tCntPtr_003CGfx_003A_003AIShapeBuilder_003E);
						do
						{
							if (*(long*)cachedShapes[num5].m_ppShapeBuilder != 0L)
							{
								TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ppShapeBuilder = cachedShapes[num5].m_ppShapeBuilder;
								*(long*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E) = *(long*)ppShapeBuilder;
								if (*(long*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E)))))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E)));
								}
								try
								{
									global::_003CModule_003E.Ofc_002ETArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E_002EAdd_003Cclass_0020Ofc_003A_003ATCntPtr_003Cstruct_0020Gfx_003A_003AIShapeBuilder_003E_0020_003E(&obj2, &tCntPtr_003CGfx_003A_003AIShapeBuilder_003E);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIShapeBuilder_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIShapeBuilder_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIShapeBuilder_003E);
									throw;
								}
								if (*(long*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E)));
								}
							}
							num5++;
						}
						while (num5 < cachedShapes.Count);
					}
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out long num6);
				try
				{
					num6 = num2 + (long)num;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
					*(double*)(&vector) = 96.0;
					System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector, 8)) = 96.0;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIBitmapTarget_003E tCntPtr_003CGfx_003A_003AIBitmapTarget_003E);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj3);
					global::_003CModule_003E.Gfx_002EIBitmapTarget_002ECreate_003Cstruct_0020Math_003A_003ATSize_003Cclass_0020Math_003A_003ATUnits_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E_0020_003E_002Cstruct_0020GEL_003A_003AVector_003E(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E, global::_003CModule_003E.Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EGetSize((TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 4)), &obj3), &vector, (ARC.AlphaMode)1u, 2u);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
					ITarget* target;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out ExceptionScope exceptionScope);
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E);
						// IL cpblk instruction
						System.Runtime.CompilerServices.Unsafe.CopyBlock(ref tUnits_003Cint_002CMath_003A_003ADevicePixels_003E, ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 8), 4);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2);
						*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2) = -(*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3);
						// IL cpblk instruction
						System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3, ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 4), 4);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4);
						*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4) = -(*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3));
						TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E5 = tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2;
						TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E6 = tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4;
						double _32_ = *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2);
						double _31_ = *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4);
						global::_003CModule_003E.Math_002ETAffine3x3_003Cdouble_003E_002E_007Bctor_007D((TAffine3x3_003Cdouble_003E*)(&matrix9A), 1.0, 0.0, 0.0, 1.0, _31_, _32_);
						target = (ITarget*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E));
						global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bctor_007D(&exceptionScope, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IFactory*>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)) + 88)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E))));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIBitmapTarget_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIBitmapTarget_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIBitmapTarget_003E);
						throw;
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out ITarget.Frame frame2);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out ITarget.Clip clip);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out Pixel32 color);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out ARC.Exception* ptr7);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num11);
					Image result;
					while (true)
					{
						try
						{
							try
							{
								try
								{
									global::_003CModule_003E.Gfx_002EITarget_002EFrame_002E_007Bctor_007D(&frame2, target, null, null);
									try
									{
										global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bctor_007D(&clip, &frame2);
										try
										{
											global::_003CModule_003E.ARC_002EPixel32_002E_007Bctor_007D(&color, 0, 0, 0, 0);
											global::_003CModule_003E.Gfx_002EITarget_002EFrame_002EFill_003Cstruct_0020ARC_003A_003APixel32_003E(&frame2, color);
											for (int i = 0; i < shapes.Count; i++)
											{
												IShapeBuilder* ptr2 = (IShapeBuilder*)(*(ulong*)shapes[i].m_ppShapeBuilder);
												IShapeBuilder* ptr3 = ptr2;
												if (ptr2 == null)
												{
													continue;
												}
												uint num7 = System.Runtime.CompilerServices.Unsafe.As<TArray_003Cint_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tArray_003Cint_003E, 8));
												if (System.Runtime.CompilerServices.Unsafe.As<TArray_003Cint_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tArray_003Cint_003E, 8)) != 0)
												{
													uint num8 = System.Runtime.CompilerServices.Unsafe.As<TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
													int num9 = System.Runtime.CompilerServices.Unsafe.As<TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
													if (System.Runtime.CompilerServices.Unsafe.As<TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8)) > 0)
													{
														if ((uint)i >= (uint)System.Runtime.CompilerServices.Unsafe.As<TArray_003Cint_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tArray_003Cint_003E, 8)))
														{
															goto IL_0314;
														}
														int* ptr4 = (int*)((long)(uint)i * 4L + *(long*)(&tArray_003Cint_003E));
														int num10 = *ptr4;
														if (num10 >= 0 && num10 < System.Runtime.CompilerServices.Unsafe.As<TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8)))
														{
															if ((uint)num10 >= (uint)System.Runtime.CompilerServices.Unsafe.As<TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8)))
															{
																global::_003CModule_003E.CrashWithRecovery(22140701u, null);
																goto IL_0314;
															}
															TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ptr5 = (TCntPtr_003CGfx_003A_003AIShapeBuilder_003E*)((long)(uint)num10 * 8L + *(long*)(&obj2));
															IShapeBuilder* ptr6 = (IShapeBuilder*)(*(ulong*)ptr5);
															if (ptr6 != null)
															{
																((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ptr6 + 40)))((nint)ptr6);
																((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IShapeBuilder*, int, byte>)(*(ulong*)(*(long*)ptr2 + 448)))((nint)ptr2, ptr6, 0);
															}
														}
													}
												}
												goto IL_0320;
												IL_0320:
												((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ITarget.Frame*, GEL.Matrix9A*, RenderOptions*, void>)(*(ulong*)(*(long*)ptr2 + 400)))((nint)ptr2, &frame2, &matrix9A, &renderOptions);
												continue;
												IL_0314:
												global::_003CModule_003E.CrashWithRecovery(22140701u, null);
												goto IL_0320;
											}
											((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Region*, void>)(*(ulong*)(*(long*)(*(ulong*)(&frame2)) + 304)))((nint)(*(long*)(&frame2)), null);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ITarget.Clip*, void>)(&global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bdtor_007D), &clip);
											throw;
										}
										global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bdtor_007D(&clip);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ITarget.Frame*, void>)(&global::_003CModule_003E.Gfx_002EITarget_002EFrame_002E_007Bdtor_007D), &frame2);
										throw;
									}
									global::_003CModule_003E.Gfx_002EITarget_002EFrame_002E_007Bdtor_007D(&frame2);
									global::_003CModule_003E.ARC_002EExceptionScope_002ERethrowCachedException(&exceptionScope);
								}
								catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVException_0040ARC_0040_0040_00408), 9, &ptr7) != 0)
								{
									num11 = 0u;
									global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
									try
									{
										try
										{
											global::_003CModule_003E.ARC_002EExceptionScope_002ERethrow(&exceptionScope, ptr7);
										}
										catch when (((Func<bool>)delegate
										{
											// Could not convert BlockContainer to single expression
											num11 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
											return (byte)num11 != 0;
										}).Invoke())
										{
											goto IL_03d5;
										}
										goto end_IL_03b3;
										IL_03d5:
										if (num11 != 0)
										{
											throw;
										}
										goto end_IL_03a2;
										end_IL_03b3:;
									}
									finally
									{
										global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num11);
									}
									goto end_IL_0222;
									end_IL_03a2:;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ExceptionScope*, void>)(&global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bdtor_007D), &exceptionScope);
								throw;
							}
							global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bdtor_007D(&exceptionScope);
							result = Image.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IImage*>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)) + 456)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E))));
							break;
							end_IL_0222:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIBitmapTarget_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIBitmapTarget_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIBitmapTarget_003E);
							throw;
						}
						try
						{
							try
							{
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ExceptionScope*, void>)(&global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bdtor_007D), &exceptionScope);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIBitmapTarget_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIBitmapTarget_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIBitmapTarget_003E);
							throw;
						}
					}
					if (*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)));
						b2 = 1;
					}
					global::_003CModule_003E.Ofc_002ETArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E_002E_007Bdtor_007D(&obj2);
					b = 1;
					global::_003CModule_003E.Ofc_002ETArray_003Cint_003E_002E_007Bdtor_007D(&tArray_003Cint_003E);
					return result;
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					uint exceptionCode = (uint)Marshal.GetExceptionCode();
					return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
				}).Invoke())
				{
					uint num12 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num6);
					try
					{
						try
						{
						}
						catch when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							num12 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
							return (byte)num12 != 0;
						}).Invoke())
						{
							goto IL_04c2;
						}
						goto end_IL_04ae;
						IL_04c2:
						if (num12 != 0)
						{
							throw;
						}
						end_IL_04ae:;
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num6, (int)num12);
					}
				}
				result2 = null;
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E_002E_007Bdtor_007D), &obj2);
				}
				throw;
			}
			try
			{
				global::_003CModule_003E.Ofc_002ETDestructRange_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_002C0_003E_002EDo((byte*)(*(ulong*)(&obj2)), System.Runtime.CompilerServices.Unsafe.As<TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CArrayImpl*, void>)(&global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D), &obj2);
				throw;
			}
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&obj2));
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003Cint_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003Cint_003E_002E_007Bdtor_007D), &tArray_003Cint_003E);
			}
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003Cint_003E));
		return result2;
	}

	public unsafe Image RenderToBitmap(Rect frame)
	{
		//IL_0008: Expected I8, but got I
		//IL_015b: Expected I, but got I8
		//IL_0128: Expected I, but got I8
		//IL_0128: Expected I, but got I8
		//IL_0138: Expected I, but got I8
		//IL_00b9: Expected I, but got I8
		//IL_00b9: Expected I, but got I8
		//IL_00c6: Expected I, but got I8
		//IL_00ce: Expected I, but got I8
		//IL_00f5: Expected I, but got I8
		//IL_00f5: Expected I, but got I8
		//IL_010f: Expected I, but got I8
		//IL_010f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CRect cRect);
		TRect_003Cint_003E* ptr = global::_003CModule_003E.Ofc_002ECRect_002E_002EAEBU_003F_0024TRect_0040H_0040Math_0040_0040(frame.GetInternalAsCRect(&cRect));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj, ptr, 16);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out RenderOptions renderOptions);
		*(int*)(&renderOptions) = 1;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 4), ref obj, 16);
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 24)) = 0L;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 32)) = 0L;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 40)) = 3;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 44)) = 1;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 48)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 56)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 64)) = 0;
		System.Runtime.CompilerServices.Unsafe.As<RenderOptions, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref renderOptions, 65)) = 1;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIImage_003E tCntPtr_003CGEL_003A_003AIImage_003E);
			*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) = 0L;
			Image result;
			try
			{
				long ppShapeBuilder = *(long*)m_ppShapeBuilder;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Pixel32 pixel);
				*(sbyte*)(&pixel) = 0;
				System.Runtime.CompilerServices.Unsafe.As<Pixel32, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pixel, 1)) = 0;
				System.Runtime.CompilerServices.Unsafe.As<Pixel32, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pixel, 2)) = 0;
				System.Runtime.CompilerServices.Unsafe.As<Pixel32, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pixel, 3)) = 0;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TCntPtr_003CGEL_003A_003AIImage_003E*, ARC.AlphaMode, uint, RenderOptions*, Pixel32*, IShapeBuilder.RenderStatus>)(*(ulong*)(*(long*)ppShapeBuilder + 392)))((nint)ppShapeBuilder, &tCntPtr_003CGEL_003A_003AIImage_003E, (ARC.AlphaMode)1u, 2u, &renderOptions, &pixel);
				if (*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) != 0L)
				{
					IImage* ptr2 = (IImage*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E));
					result = Image.MakeExternal((IImage*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E)));
					goto IL_00e0;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIImage_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIImage_003E_002E_007Bdtor_007D), &tCntPtr_003CGEL_003A_003AIImage_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E)));
			}
			goto end_IL_007e;
			IL_00e0:
			if (*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E)));
			}
			return result;
			end_IL_007e:;
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					goto end_IL_0139;
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
				end_IL_0139:;
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
		return null;
	}

	public unsafe Image RenderToBitmap()
	{
		//IL_0008: Expected I8, but got I
		//IL_00e5: Expected I, but got I8
		//IL_00b2: Expected I, but got I8
		//IL_00b2: Expected I, but got I8
		//IL_00c2: Expected I, but got I8
		//IL_0043: Expected I, but got I8
		//IL_0043: Expected I, but got I8
		//IL_0043: Expected I, but got I8
		//IL_0050: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		//IL_0099: Expected I, but got I8
		//IL_0099: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIImage_003E tCntPtr_003CGEL_003A_003AIImage_003E);
			*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) = 0L;
			Image result;
			try
			{
				long ppShapeBuilder = *(long*)m_ppShapeBuilder;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Pixel32 pixel);
				*(sbyte*)(&pixel) = 0;
				System.Runtime.CompilerServices.Unsafe.As<Pixel32, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pixel, 1)) = 0;
				System.Runtime.CompilerServices.Unsafe.As<Pixel32, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pixel, 2)) = 0;
				System.Runtime.CompilerServices.Unsafe.As<Pixel32, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pixel, 3)) = 0;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TCntPtr_003CGEL_003A_003AIImage_003E*, ARC.AlphaMode, uint, RenderOptions*, Pixel32*, IShapeBuilder.RenderStatus>)(*(ulong*)(*(long*)ppShapeBuilder + 392)))((nint)ppShapeBuilder, &tCntPtr_003CGEL_003A_003AIImage_003E, (ARC.AlphaMode)1u, 2u, null, &pixel);
				if (*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) != 0L)
				{
					IImage* ptr = (IImage*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E));
					result = Image.MakeExternal((IImage*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E)));
					goto IL_006a;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIImage_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIImage_003E_002E_007Bdtor_007D), &tCntPtr_003CGEL_003A_003AIImage_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E)));
			}
			goto end_IL_0008;
			IL_006a:
			if (*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E)));
			}
			return result;
			end_IL_0008:;
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					goto end_IL_00c3;
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
				end_IL_00c3:;
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
		return null;
	}

	public unsafe void RenderToTarget(BitmapTarget bitmapTarget)
	{
		//IL_0007: Expected I8, but got I4
		//IL_000f: Expected I8, but got I
		//IL_0018: Expected I8, but got I
		//IL_015b: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		//IL_01de: Expected I, but got I8
		//IL_01a9: Expected I, but got I8
		//IL_01a9: Expected I, but got I8
		//IL_01ba: Expected I, but got I8
		//IL_002a: Expected I, but got I8
		//IL_002a: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		//IL_0206: Expected I, but got I8
		//IL_0206: Expected I, but got I8
		//IL_0093: Expected I, but got I8
		//IL_0093: Expected I, but got I8
		//IL_00be: Expected I, but got I8
		//IL_00be: Expected I, but got I8
		//IL_00d4: Expected I, but got I8
		//IL_00d4: Expected I, but got I8
		//IL_00d4: Expected I, but got I8
		ulong num = (ulong)global::_003CModule_003E.__CxxQueryExceptionSize();
		long num2 = (nint)stackalloc byte[(int)(num * 2)];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIBitmapTarget_003E tCntPtr_003CGfx_003A_003AIBitmapTarget_003E);
		*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E) = (nint)bitmapTarget.GetInternal();
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)))))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)));
		}
		try
		{
			RenderOptions* renderOptions = bitmapTarget.GetRenderOptions();
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)renderOptions + 8uL);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cint_002CMath_003A_003ADevicePixels_003E ty);
			*(int*)(&ty) = -(*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E));
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)renderOptions + 4uL);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tx);
			*(int*)(&tx) = -(*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
			global::_003CModule_003E.GEL_002EMatrix9A_002ETranslation_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E(&matrix9A, tx, ty);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out long num3);
			try
			{
				num3 = num2 + (long)num;
				ITarget* target = (ITarget*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ExceptionScope exceptionScope);
				global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bctor_007D(&exceptionScope, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IFactory*>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)) + 88)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E))));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ITarget.Frame frame);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ITarget.Clip clip);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ARC.Exception* ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num4);
				while (true)
				{
					try
					{
						try
						{
							global::_003CModule_003E.Gfx_002EITarget_002EFrame_002E_007Bctor_007D(&frame, target, null, null);
							try
							{
								global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bctor_007D(&clip, &frame);
								try
								{
									long ppShapeBuilder = *(long*)m_ppShapeBuilder;
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ITarget.Frame*, GEL.Matrix9A*, RenderOptions*, void>)(*(ulong*)(*(long*)ppShapeBuilder + 400)))((nint)ppShapeBuilder, &frame, &matrix9A, renderOptions);
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Region*, void>)(*(ulong*)(*(long*)(*(ulong*)(&frame)) + 304)))((nint)(*(long*)(&frame)), null);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ITarget.Clip*, void>)(&global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bdtor_007D), &clip);
									throw;
								}
								global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bdtor_007D(&clip);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ITarget.Frame*, void>)(&global::_003CModule_003E.Gfx_002EITarget_002EFrame_002E_007Bdtor_007D), &frame);
								throw;
							}
							global::_003CModule_003E.Gfx_002EITarget_002EFrame_002E_007Bdtor_007D(&frame);
							global::_003CModule_003E.ARC_002EExceptionScope_002ERethrowCachedException(&exceptionScope);
						}
						catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVException_0040ARC_0040_0040_00408), 9, &ptr) != 0)
						{
							num4 = 0u;
							global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
							try
							{
								try
								{
									global::_003CModule_003E.ARC_002EExceptionScope_002ERethrow(&exceptionScope, ptr);
								}
								catch when (((Func<bool>)delegate
								{
									// Could not convert BlockContainer to single expression
									num4 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
									return (byte)num4 != 0;
								}).Invoke())
								{
									goto IL_014d;
								}
								goto end_IL_0130;
								IL_014d:
								if (num4 != 0)
								{
									throw;
								}
								goto end_IL_0121;
								end_IL_0130:;
							}
							finally
							{
								global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num4);
							}
							goto IL_017b;
							end_IL_0121:;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ExceptionScope*, void>)(&global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bdtor_007D), &exceptionScope);
						throw;
					}
					break;
					IL_017b:
					try
					{
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ExceptionScope*, void>)(&global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bdtor_007D), &exceptionScope);
						throw;
					}
				}
				global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bdtor_007D(&exceptionScope);
			}
			catch when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				uint exceptionCode = (uint)Marshal.GetExceptionCode();
				return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
			}).Invoke())
			{
				uint num5 = 0u;
				global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num3);
				try
				{
					try
					{
						goto end_IL_01bb;
					}
					catch when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						num5 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
						return (byte)num5 != 0;
					}).Invoke())
					{
					}
					if (num5 != 0)
					{
						throw;
					}
					end_IL_01bb:;
				}
				finally
				{
					global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num3, (int)num5);
				}
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIBitmapTarget_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIBitmapTarget_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIBitmapTarget_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)));
		}
	}

	internal unsafe IShapeBuilder* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IShapeBuilder*)(*(ulong*)m_ppShapeBuilder);
	}

	internal unsafe static ShapeBuilder MakeExternal(IShapeBuilder* gfxShapeBuilder)
	{
		//IL_0005: Expected I, but got I8
		IShapeBuilder* ptr = (IShapeBuilder*)((ulong)(nint)gfxShapeBuilder + 8uL);
		ShapeBuilder shapeBuilder;
		if (global::_003CModule_003E.Ofc_002ECObject_002EFIsKindOf((CObject*)ptr, (TypeInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIFigureShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B)))
		{
			shapeBuilder = FigureShapeBuilder.CreateEmptyPtr();
		}
		else
		{
			if (!global::_003CModule_003E.Ofc_002ECObject_002EFIsKindOf((CObject*)ptr, (TypeInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIGroupShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B)))
			{
				return null;
			}
			shapeBuilder = new GroupShapeBuilder();
		}
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIShapeBuilder_003E_002E_003D(shapeBuilder.m_ppShapeBuilder, gfxShapeBuilder);
		return shapeBuilder;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021ShapeBuilder();
			return;
		}
		try
		{
			_0021ShapeBuilder();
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

	~ShapeBuilder()
	{
		Dispose(A_0: false);
	}
}
