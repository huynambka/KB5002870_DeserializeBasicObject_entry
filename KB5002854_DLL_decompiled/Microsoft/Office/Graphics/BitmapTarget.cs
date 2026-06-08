using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using ARC;
using GEL;
using Gfx;
using Math;
using Ofc;

namespace Microsoft.Office.Graphics;

public class BitmapTarget : IDisposable
{
	private unsafe TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* m_ppBitmapTarget;

	private unsafe RenderOptions* m_pRenderOptions;

	public unsafe BitmapTarget(Rect frame)
	{
		//IL_00cc: Expected I, but got I8
		//IL_0068: Expected I, but got I8
		//IL_0098: Expected I, but got I8
		//IL_0110: Expected I, but got I8
		//IL_012b: Expected I8, but got I
		//IL_0127: Expected I, but got I8
		//IL_0127: Expected I, but got I8
		//IL_015f: Expected I, but got I8
		//IL_015f: Expected I, but got I8
		uint num = 0u;
		base._002Ector();
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppBitmapTarget = (TCntPtr_003CGfx_003A_003AIBitmapTarget_003E*)ptr;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
		*(double*)(&vector) = 96.0;
		System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector, 8)) = 96.0;
		void* ptr2 = global::_003CModule_003E.Ofc_002EMalloc(72uL);
		RenderOptions* p = (RenderOptions*)ptr2;
		void* ptr4;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CRect cRect);
			TRect_003Cint_003E* ptr3 = global::_003CModule_003E.Ofc_002ECRect_002E_002EAEBU_003F_0024TRect_0040H_0040Math_0040_0040(frame.GetInternalAsCRect(&cRect));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj, ptr3, 16);
			*(int*)ptr2 = 1;
			ptr4 = (void*)((ulong)(nint)ptr2 + 4uL);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ptr4, ref obj, 16);
			*(long*)((ulong)(nint)ptr2 + 24uL) = 0L;
			*(long*)((ulong)(nint)ptr2 + 32uL) = 0L;
			*(int*)((ulong)(nint)ptr2 + 40uL) = 3;
			*(int*)((ulong)(nint)ptr2 + 44uL) = 1;
			TPoint2_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E* ptr5 = (TPoint2_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E*)((ulong)(nint)ptr2 + 48uL);
			*(double*)ptr5 = 0.0;
			*(double*)((ulong)(nint)ptr5 + 8uL) = 0.0;
			*(sbyte*)((ulong)(nint)ptr2 + 64uL) = 0;
			*(sbyte*)((ulong)(nint)ptr2 + 65uL) = 1;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		m_pRenderOptions = (RenderOptions*)ptr2;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj2);
		TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* src = global::_003CModule_003E.Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EGetSize((TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E*)ptr4, &obj2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIBitmapTarget_003E tCntPtr_003CGfx_003A_003AIBitmapTarget_003E);
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleDPI2_003Cfloat_003E tConvertibleDPI2_003Cfloat_003E);
			global::_003CModule_003E.Gfx_002EToConvertibleDPI2F(&tConvertibleDPI2_003Cfloat_003E, &vector);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TSize_003CMath_003A_003ATUnits_003Cunsigned_0020int_002CMath_003A_003ADevicePixels_003E_0020_003E obj3);
			global::_003CModule_003E.Math_002Enumeric_cast_003Cclass_0020Math_003A_003ATUnits_003Cunsigned_0020int_002Cstruct_0020Math_003A_003ADevicePixels_003E_002Cclass_0020Math_003A_003ATUnits_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E_002C0_003E(&obj3, src);
			TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* ptr6 = global::_003CModule_003E.Gfx_002EIBitmapTarget_002ECreate(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E, &obj3, &tConvertibleDPI2_003Cfloat_003E, (ARC.AlphaMode)1u, 2u);
			num = 1u;
			TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* ppBitmapTarget = m_ppBitmapTarget;
			IBitmapTarget* ptr7 = (IBitmapTarget*)(*(ulong*)ptr6);
			*(long*)ptr6 = 0L;
			ulong num2 = *(ulong*)ppBitmapTarget;
			if (num2 != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num2 + 8)))((nint)num2);
			}
			*(long*)ppBitmapTarget = (nint)ptr7;
			num = 0u;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIBitmapTarget_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIBitmapTarget_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIBitmapTarget_003E);
			}
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIBitmapTarget_003E)));
		}
	}

	public unsafe BitmapTarget()
	{
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppBitmapTarget = (TCntPtr_003CGfx_003A_003AIBitmapTarget_003E*)ptr;
	}

	private void _007EBitmapTarget()
	{
		_0021BitmapTarget();
	}

	private unsafe void _0021BitmapTarget()
	{
		//IL_0044: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* ppBitmapTarget = m_ppBitmapTarget;
		if (ppBitmapTarget != null)
		{
			TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* ptr = ppBitmapTarget;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppBitmapTarget = null;
		}
		RenderOptions* pRenderOptions = m_pRenderOptions;
		if (pRenderOptions != null)
		{
			global::_003CModule_003E.delete(pRenderOptions);
			m_pRenderOptions = null;
		}
	}

	public unsafe void Init()
	{
		//IL_0008: Expected I8, but got I
		//IL_0010: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		//IL_0151: Expected I, but got I8
		//IL_0125: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		//IL_0066: Expected I, but got I8
		//IL_00b3: Expected I, but got I8
		//IL_00b3: Expected I, but got I8
		//IL_00b3: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ITarget* ptr = (ITarget*)(*(ulong*)m_ppBitmapTarget);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out ExceptionScope exceptionScope);
		global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bctor_007D(&exceptionScope, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IFactory*>)(*(ulong*)(*(long*)ptr + 88)))((nint)ptr));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out ITarget.Frame frame);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out ITarget.Clip clip);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TBGRA_003Cunsigned_0020char_002C1_003E color);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out ITarget.Clip clip2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out ARC.Exception* ptr4);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num2);
		while (true)
		{
			try
			{
				try
				{
					global::_003CModule_003E.Gfx_002EITarget_002EFrame_002E_007Bctor_007D(&frame, ptr, null, null);
					try
					{
						global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bctor_007D(&clip, &frame);
						try
						{
							global::_003CModule_003E.ARC_002ETBGRA_003Cunsigned_0020char_002C1_003E_002EFromBGRAs(&color, 0, 0, 0, byte.MaxValue);
							global::_003CModule_003E.Gfx_002EITarget_002EFrame_002EFill_003Cstruct_0020ARC_003A_003ATBGRA_003Cunsigned_0020char_002C1_003E_0020_003E(&frame, color);
							TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* ptr2 = global::_003CModule_003E.Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EGetSize((TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E*)((ulong)(nint)m_pRenderOptions + 4uL), &obj);
							*(int*)(&obj2) = 0;
							TUnits_003Cint_002CMath_003A_003ADevicePixels_003E* ptr3 = (TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 4));
							System.Runtime.CompilerServices.Unsafe.As<TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 4)) = 0;
							// IL cpblk instruction
							System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8), ptr2, 4);
							// IL cpblk instruction
							System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 12), (long)(nint)ptr2 + 4L, 4);
							global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bctor_007D(&clip2, &frame, &obj2);
							try
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Region*, void>)(*(ulong*)(*(long*)(*(ulong*)(&frame)) + 304)))((nint)(*(long*)(&frame)), null);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ITarget.Clip*, void>)(&global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bdtor_007D), &clip2);
								throw;
							}
							global::_003CModule_003E.Gfx_002EITarget_002EClip_002E_007Bdtor_007D(&clip2);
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
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVException_0040ARC_0040_0040_00408), 9, &ptr4) != 0)
				{
					num2 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							global::_003CModule_003E.ARC_002EExceptionScope_002ERethrow(&exceptionScope, ptr4);
						}
						catch when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
							return (byte)num2 != 0;
						}).Invoke())
						{
							goto IL_0143;
						}
						goto end_IL_0126;
						IL_0143:
						if (num2 != 0)
						{
							throw;
						}
						goto end_IL_0117;
						end_IL_0126:;
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
					}
					goto IL_016e;
					end_IL_0117:;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ExceptionScope*, void>)(&global::_003CModule_003E.ARC_002EExceptionScope_002E_007Bdtor_007D), &exceptionScope);
				throw;
			}
			break;
			IL_016e:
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

	public unsafe Image GetImage()
	{
		//IL_001a: Expected I, but got I8
		//IL_001a: Expected I, but got I8
		//IL_001b: Expected I8, but got I
		//IL_002d: Expected I, but got I8
		//IL_002d: Expected I, but got I8
		//IL_003a: Expected I, but got I8
		//IL_0064: Expected I, but got I8
		//IL_0064: Expected I, but got I8
		long ppBitmapTarget = *(long*)m_ppBitmapTarget;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIImage_003E tCntPtr_003CGEL_003A_003AIImage_003E);
		*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IImage*>)(*(ulong*)(*(long*)ppBitmapTarget + 456)))((nint)ppBitmapTarget);
		if (*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E)))))((nint)(*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E)));
		}
		Image result;
		try
		{
			result = ((*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) == 0L) ? null : Image.MakeExternal((IImage*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E))));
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
		return result;
	}

	internal unsafe IBitmapTarget* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IBitmapTarget*)(*(ulong*)m_ppBitmapTarget);
	}

	internal unsafe static BitmapTarget MakeExternal(IBitmapTarget* gfxBitmapTarget)
	{
		BitmapTarget bitmapTarget = new BitmapTarget();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIBitmapTarget_003E_002E_003D(bitmapTarget.m_ppBitmapTarget, gfxBitmapTarget);
		return bitmapTarget;
	}

	internal unsafe RenderOptions* GetRenderOptions()
	{
		return m_pRenderOptions;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021BitmapTarget();
			return;
		}
		try
		{
			_0021BitmapTarget();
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

	~BitmapTarget()
	{
		Dispose(A_0: false);
	}
}
