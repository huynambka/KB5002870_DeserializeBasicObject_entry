using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class GroupShapeBuilder : ShapeBuilder
{
	public unsafe virtual int ShapeCount
	{
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ppShapeBuilder + 416)))((nint)ppShapeBuilder);
		}
	}

	public unsafe GroupShapeBuilder()
	{
		//IL_0019: Expected I, but got I8
		//IL_0033: Expected I8, but got I
		//IL_002f: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E tCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E);
			TCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E* ptr = global::_003CModule_003E.Gfx_002EIGroupShapeBuilder_002ECreate(&tCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E);
			try
			{
				TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ppShapeBuilder = m_ppShapeBuilder;
				IGroupShapeBuilder* ptr2 = (IGroupShapeBuilder*)(*(ulong*)ptr);
				*(long*)ptr = 0L;
				ulong num = *(ulong*)ppShapeBuilder;
				if (num != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
				}
				*(long*)ppShapeBuilder = (nint)ptr2;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E)));
			}
			long ppShapeBuilder2 = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IViewScale*, void>)(*(ulong*)(*(long*)ppShapeBuilder2 + 216)))((nint)ppShapeBuilder2, ViewScale.GetDefaultInchViewScale());
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe ShapeBuilder GetShape(int index)
	{
		//IL_0019: Expected I, but got I8
		//IL_0019: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		return ShapeBuilder.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, IShapeBuilder*>)(*(ulong*)(*(long*)ppShapeBuilder + 432)))((nint)ppShapeBuilder, index));
	}

	public unsafe void Clear()
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppShapeBuilder + 440)))((nint)ppShapeBuilder);
	}

	public unsafe void Add(ShapeBuilder shape, int index)
	{
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IShapeBuilder*, int, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 448)))((nint)ppShapeBuilder, (IShapeBuilder*)(*(ulong*)shape.m_ppShapeBuilder), index);
	}

	public unsafe void Add(ShapeBuilder shape)
	{
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IShapeBuilder*, int, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 448)))((nint)ppShapeBuilder, (IShapeBuilder*)(*(ulong*)shape.m_ppShapeBuilder), -1);
	}

	public unsafe void Remove(ShapeBuilder shape)
	{
		//IL_001f: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IShapeBuilder*, void>)(*(ulong*)(*(long*)ppShapeBuilder + 456)))((nint)ppShapeBuilder, (IShapeBuilder*)(*(ulong*)shape.m_ppShapeBuilder));
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Contains(ShapeBuilder shape)
	{
		//IL_0010: Expected I, but got I8
		//IL_0021: Expected I, but got I8
		//IL_0021: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		IShapeBuilder* ptr = (IShapeBuilder*)(*(ulong*)shape.m_ppShapeBuilder);
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IShapeBuilder*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 464)))((nint)ppShapeBuilder, ptr) != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool GetHitTestPolygon(float oneDHitTolerance, float outlineTolerance, [MarshalAs(UnmanagedType.U1)] bool fLineOnlySimpleShape, IList<Point2D> points)
	{
		//IL_0028: Expected I, but got I8
		//IL_0028: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out HitTestPolygonAccumulator hitTestPolygonAccumulator);
		global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EHitTestPolygonAccumulator_002E_007Bctor_007D(&hitTestPolygonAccumulator, points, oneDHitTolerance);
		bool result;
		try
		{
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, float, float, byte, IPolygonSink_003CGEL_003A_003APoint_003E*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 472)))((nint)ppShapeBuilder, oneDHitTolerance, outlineTolerance, fLineOnlySimpleShape ? ((byte)1) : ((byte)0), (IPolygonSink_003CGEL_003A_003APoint_003E*)(&hitTestPolygonAccumulator)) != 0 && points.Count > 0;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<HitTestPolygonAccumulator*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EHitTestPolygonAccumulator_002E_007Bdtor_007D), &hitTestPolygonAccumulator);
			throw;
		}
		try
		{
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref hitTestPolygonAccumulator, 8)));
			return result;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<IPolygonSink_003CGEL_003A_003APoint_003E*, void>)(&global::_003CModule_003E.GEL_002EIPolygonSink_003CGEL_003A_003APoint_003E_002E_007Bdtor_007D), &hitTestPolygonAccumulator);
			throw;
		}
	}

	internal unsafe IGroupShapeBuilder* GetInternalAsGroup()
	{
		//IL_0008: Expected I, but got I8
		return (IGroupShapeBuilder*)(*(ulong*)m_ppShapeBuilder);
	}
}
