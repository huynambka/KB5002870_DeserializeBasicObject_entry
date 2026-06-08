using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public abstract class FigurePrimitive : IDisposable
{
	protected unsafe TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* m_ppPrimitive;

	public unsafe virtual bool PrimitiveCacheEnabled
	{
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			//IL_0019: Expected I, but got I8
			//IL_0019: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppPrimitive + 200)))((nint)ppPrimitive, value ? ((byte)1) : ((byte)0));
		}
	}

	public unsafe virtual bool CanRender
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppPrimitive + 192)))((nint)ppPrimitive) != 0;
		}
	}

	public unsafe virtual bool CanExtrude
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppPrimitive + 184)))((nint)ppPrimitive) != 0;
		}
	}

	public unsafe virtual Point2D AdditionalOffset
	{
		get
		{
			//IL_001a: Expected I, but got I8
			//IL_001a: Expected I, but got I8
			//IL_001b: Expected I8, but got I
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
			long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Vector*, Vector*>)(*(ulong*)(*(long*)ppPrimitive + 160)))((nint)ppPrimitive, &vector);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector2);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref vector2, num, 16);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
			result.X = (float)(*(double*)(&vector2));
			result.Y = (float)System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector2, 8));
			return result;
		}
	}

	public unsafe virtual Path TransformedHitTestPath
	{
		get
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			//IL_0018: Expected I8, but got I
			//IL_001b: Expected I, but got I8
			//IL_004e: Expected I, but got I8
			//IL_004e: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E obj);
			long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*>)(*(ulong*)(*(long*)ppPrimitive + 120)))((nint)ppPrimitive, &obj);
			Path result;
			try
			{
				IPath* ptr = (IPath*)(*(ulong*)num);
				result = ((ptr != null) ? Path.MakeExternal(ptr) : null);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			if (*(long*)(&obj) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&obj)) + 8)))((nint)(*(long*)(&obj)));
			}
			return result;
		}
	}

	public unsafe virtual Path TransformedPath
	{
		get
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			//IL_0018: Expected I8, but got I
			//IL_001b: Expected I, but got I8
			//IL_004e: Expected I, but got I8
			//IL_004e: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E obj);
			long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*>)(*(ulong*)(*(long*)ppPrimitive + 112)))((nint)ppPrimitive, &obj);
			Path result;
			try
			{
				IPath* ptr = (IPath*)(*(ulong*)num);
				result = ((ptr != null) ? Path.MakeExternal(ptr) : null);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			if (*(long*)(&obj) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&obj)) + 8)))((nint)(*(long*)(&obj)));
			}
			return result;
		}
	}

	public unsafe virtual Rect TransformedBounds
	{
		get
		{
			//IL_001f: Expected I, but got I8
			//IL_001f: Expected I, but got I8
			//IL_0020: Expected I8, but got I
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
			long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, byte, GEL.Matrix9A*, GEL.Rect*>)(*(ulong*)(*(long*)ppPrimitive + 104)))((nint)ppPrimitive, &rect, 0, global::_003CModule_003E.GEL_002EMatrix9A_002EIdentity(&matrix9A));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref rect2, num, 32);
			return Rect.MakeExternal(&rect2);
		}
	}

	public unsafe virtual Rect SourceBounds
	{
		get
		{
			//IL_001f: Expected I, but got I8
			//IL_001f: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
			return Rect.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, byte, GEL.Matrix9A*, GEL.Rect*>)(*(ulong*)(*(long*)ppPrimitive + 96)))((nint)ppPrimitive, &rect, 0, global::_003CModule_003E.GEL_002EMatrix9A_002EIdentity(&matrix9A)));
		}
	}

	public unsafe virtual WarpingEnvelope WarpingEnvelope
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			return WarpingEnvelope.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IWarpingEnvelope*>)(*(ulong*)(*(long*)ppPrimitive + 80)))((nint)ppPrimitive));
		}
		set
		{
			//IL_001b: Expected I, but got I8
			//IL_001b: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IWarpingEnvelope*, void>)(*(ulong*)(*(long*)ppPrimitive + 72)))((nint)ppPrimitive, value.GetInternal());
		}
	}

	public unsafe virtual PathingLine PathingLine
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			return PathingLine.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPathingLine*>)(*(ulong*)(*(long*)ppPrimitive + 64)))((nint)ppPrimitive));
		}
		set
		{
			//IL_001b: Expected I, but got I8
			//IL_001b: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPathingLine*, void>)(*(ulong*)(*(long*)ppPrimitive + 56)))((nint)ppPrimitive, value.GetInternal());
		}
	}

	public unsafe virtual Rect LogicalBounds
	{
		set
		{
			//IL_001f: Expected I, but got I8
			//IL_001f: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, byte, byte>)(*(ulong*)(*(long*)ppPrimitive + 48)))((nint)ppPrimitive, value.GetInternal(&rect), 0);
		}
	}

	public unsafe virtual Path SourceHitTestPath
	{
		set
		{
			//IL_0023: Expected I, but got I8
			//IL_0023: Expected I, but got I8
			if (value.GetInternal() != null)
			{
				long ppPrimitive = *(long*)m_ppPrimitive;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte>)(*(ulong*)(*(long*)ppPrimitive + 32)))((nint)ppPrimitive, value.GetInternal());
			}
		}
	}

	public unsafe virtual Matrix9A LayoutTransform
	{
		get
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
			return Matrix9A.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Matrix9A*, GEL.Matrix9A*>)(*(ulong*)(*(long*)ppPrimitive + 24)))((nint)ppPrimitive, &matrix9A));
		}
		set
		{
			//IL_001d: Expected I, but got I8
			//IL_001d: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Matrix9A*, void>)(*(ulong*)(*(long*)ppPrimitive + 16)))((nint)ppPrimitive, value.GetInternal(&matrix9A));
		}
	}

	protected unsafe FigurePrimitive()
	{
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppPrimitive = (TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E*)ptr;
	}

	private void _007EFigurePrimitive()
	{
		_0021FigurePrimitive();
	}

	private unsafe void _0021FigurePrimitive()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
		if (ppPrimitive != null)
		{
			TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ptr = ppPrimitive;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppPrimitive = null;
		}
	}

	public unsafe void SetLogicalBoundsAndOverrideHitTest(Rect logicalBounds)
	{
		//IL_001f: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		long ppPrimitive = *(long*)m_ppPrimitive;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, byte, byte>)(*(ulong*)(*(long*)ppPrimitive + 48)))((nint)ppPrimitive, logicalBounds.GetInternal(&rect), 1);
	}

	public unsafe Rect GetSourceBounds([MarshalAs(UnmanagedType.U1)] bool fTight, Matrix9A transform)
	{
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		long ppPrimitive = *(long*)m_ppPrimitive;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
		return Rect.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, byte, GEL.Matrix9A*, GEL.Rect*>)(*(ulong*)(*(long*)ppPrimitive + 96)))((nint)ppPrimitive, &rect, 1, transform.GetInternal(&matrix9A)));
	}

	public unsafe Rect GetTransformedBounds([MarshalAs(UnmanagedType.U1)] bool fTight, Matrix9A transform)
	{
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		long ppPrimitive = *(long*)m_ppPrimitive;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
		long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, byte, GEL.Matrix9A*, GEL.Rect*>)(*(ulong*)(*(long*)ppPrimitive + 104)))((nint)ppPrimitive, &rect, 1, transform.GetInternal(&matrix9A));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock(ref rect2, num, 32);
		return Rect.MakeExternal(&rect2);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool HitTest2D(Point2D localPos)
	{
		//IL_0026: Expected I, but got I8
		//IL_0026: Expected I, but got I8
		long ppPrimitive = *(long*)m_ppPrimitive;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, float, byte>)(*(ulong*)(*(long*)ppPrimitive + 152)))((nint)ppPrimitive, localPos.GetInternal(&point), 0f) != 0;
	}

	internal unsafe IFigurePrimitive* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IFigurePrimitive*)(*(ulong*)m_ppPrimitive);
	}

	internal unsafe static FigurePrimitive MakeExternal(IFigurePrimitive* pGfxPrimitive)
	{
		//IL_000a: Expected I, but got I8
		if (pGfxPrimitive == null)
		{
			return null;
		}
		IFigurePrimitive* ptr = (IFigurePrimitive*)((ulong)(nint)pGfxPrimitive + 8uL);
		FigurePrimitive figurePrimitive;
		if (global::_003CModule_003E.Ofc_002ECObject_002EFIsKindOf((CObject*)ptr, (TypeInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIPathPrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B)))
		{
			figurePrimitive = new PathPrimitive();
		}
		else if (global::_003CModule_003E.Ofc_002ECObject_002EFIsKindOf((CObject*)ptr, (TypeInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIMultiFigurePrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B)))
		{
			figurePrimitive = new MultiFigurePrimitive();
		}
		else if (global::_003CModule_003E.Ofc_002ECObject_002EFIsKindOf((CObject*)ptr, (TypeInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIImagePrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B)))
		{
			figurePrimitive = new ImagePrimitive();
		}
		else if (global::_003CModule_003E.Ofc_002ECObject_002EFIsKindOf((CObject*)ptr, (TypeInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUITextPrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B)))
		{
			figurePrimitive = new TextPrimitive();
		}
		else
		{
			if (!global::_003CModule_003E.Ofc_002ECObject_002EFIsKindOf((CObject*)ptr, (TypeInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIGlyphsPrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B)))
			{
				return null;
			}
			figurePrimitive = new TextPrimitive();
		}
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigurePrimitive_003E_002E_003D(figurePrimitive.m_ppPrimitive, pGfxPrimitive);
		return figurePrimitive;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021FigurePrimitive();
			return;
		}
		try
		{
			_0021FigurePrimitive();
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

	~FigurePrimitive()
	{
		Dispose(A_0: false);
	}
}
