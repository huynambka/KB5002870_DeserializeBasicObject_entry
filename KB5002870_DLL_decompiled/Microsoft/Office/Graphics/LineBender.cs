using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class LineBender : IDisposable
{
	public enum PathExpansion
	{
		PathExpandUp,
		PathExpandDown,
		PathExpandButton
	}

	private unsafe TCntPtr_003CGfx_003A_003AILineBender_003E* m_ppLineBender;

	public unsafe virtual int LineCount
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppLineBender = *(long*)m_ppLineBender;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ppLineBender + 120)))((nint)ppLineBender);
		}
	}

	public unsafe virtual bool IsWarping
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppLineBender = *(long*)m_ppLineBender;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppLineBender + 112)))((nint)ppLineBender) != 0;
		}
	}

	public unsafe virtual bool IsPathing
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppLineBender = *(long*)m_ppLineBender;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppLineBender + 104)))((nint)ppLineBender) != 0;
		}
	}

	public unsafe virtual int CountWarpingEnvelopes
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppLineBender = *(long*)m_ppLineBender;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ppLineBender + 56)))((nint)ppLineBender);
		}
	}

	public unsafe virtual int CountPathingLines
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppLineBender = *(long*)m_ppLineBender;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ppLineBender + 40)))((nint)ppLineBender);
		}
	}

	public unsafe LineBender()
	{
		//IL_002c: Expected I, but got I8
		//IL_0046: Expected I8, but got I
		//IL_0042: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppLineBender = (TCntPtr_003CGfx_003A_003AILineBender_003E*)ptr;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AILineBender_003E tCntPtr_003CGfx_003A_003AILineBender_003E);
		TCntPtr_003CGfx_003A_003AILineBender_003E* ptr2 = global::_003CModule_003E.Gfx_002EILineBender_002ECreate(&tCntPtr_003CGfx_003A_003AILineBender_003E);
		try
		{
			TCntPtr_003CGfx_003A_003AILineBender_003E* ppLineBender = m_ppLineBender;
			ILineBender* ptr3 = (ILineBender*)(*(ulong*)ptr2);
			*(long*)ptr2 = 0L;
			ulong num = *(ulong*)ppLineBender;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppLineBender = (nint)ptr3;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AILineBender_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AILineBender_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AILineBender_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AILineBender_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AILineBender_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AILineBender_003E)));
		}
	}

	private void _007ELineBender()
	{
		_0021LineBender();
	}

	private unsafe void _0021LineBender()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AILineBender_003E* ppLineBender = m_ppLineBender;
		if (ppLineBender != null)
		{
			TCntPtr_003CGfx_003A_003AILineBender_003E* ptr = ppLineBender;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppLineBender = null;
		}
	}

	public unsafe void Reset()
	{
		//IL_0013: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		long ppLineBender = *(long*)m_ppLineBender;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppLineBender + 16)))((nint)ppLineBender);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool InitPathingLines(Rect frameBounds, IList<Rect> linesBounds, IList<double> linesAlignment, IList<Path> curves, PathExpansion pathExpansion, [MarshalAs(UnmanagedType.U1)] bool fVerticalLayout, [MarshalAs(UnmanagedType.U1)] bool fScaleText, [MarshalAs(UnmanagedType.U1)] bool fKeepInside)
	{
		//IL_0119: Expected I, but got I8
		//IL_0119: Expected I, but got I8
		//IL_008f: Expected I8, but got I
		//IL_00af: Expected I, but got I8
		//IL_00a1: Expected I, but got I8
		//IL_00a1: Expected I, but got I8
		//IL_0139: Expected I, but got I8
		//IL_00cf: Expected I8, but got I
		//IL_00ca: Expected I, but got I8
		//IL_00ca: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003ARect_003E tArray_003CGEL_003A_003ARect_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003ARect_003E));
		bool result;
		try
		{
			int num = 0;
			if (0 < linesBounds.Count)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
				do
				{
					global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003ARect_003E_002EAdd_003Cstruct_0020GEL_003A_003ARect_003E(&tArray_003CGEL_003A_003ARect_003E, linesBounds[num].GetInternal(&rect));
					num++;
				}
				while (num < linesBounds.Count);
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003Cdouble_003E tArray_003Cdouble_003E);
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003Cdouble_003E));
			try
			{
				int num2 = 0;
				if (0 < linesAlignment.Count)
				{
					do
					{
						double num3 = linesAlignment[num2];
						global::_003CModule_003E.Ofc_002ETArray_003Cdouble_003E_002EAdd_003Cdouble_003E(&tArray_003Cdouble_003E, &num3);
						num2++;
					}
					while (num2 < linesAlignment.Count);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E obj);
				global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&obj));
				try
				{
					int num4 = 0;
					if (0 < curves.Count)
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E obj2);
						do
						{
							*(long*)(&obj2) = (nint)curves[num4].GetInternal();
							if (*(long*)(&obj2) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)(*(ulong*)(&obj2)))))((nint)(*(long*)(&obj2)));
							}
							try
							{
								TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* ptr = global::_003CModule_003E.Ofc_002ECArrayImpl_002ENewTop_003Cclass_0020Ofc_003A_003ATCntPtr_003Cstruct_0020GEL_003A_003AIPath_0020const_0020_003E_0020_003E((CArrayImpl*)(&obj));
								IPath* ptr2 = (IPath*)(*(ulong*)(&obj2));
								*(long*)(&obj2) = 0L;
								ulong num5 = *(ulong*)ptr;
								if (num5 != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num5 + 8)))((nint)num5);
								}
								*(long*)ptr = (nint)ptr2;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
							num4++;
						}
						while (num4 < curves.Count);
					}
					long ppLineBender = *(long*)m_ppLineBender;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
					result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, TArray_003CGEL_003A_003ARect_003E*, TArray_003Cdouble_003E*, TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E*, ILineBender.PathExpansion, byte, byte, byte, byte>)(*(ulong*)(*(long*)ppLineBender + 24)))((nint)ppLineBender, frameBounds.GetInternal(&rect2), &tArray_003CGEL_003A_003ARect_003E, &tArray_003Cdouble_003E, &obj, (ILineBender.PathExpansion)pathExpansion, fVerticalLayout ? ((byte)1) : ((byte)0), fScaleText ? ((byte)1) : ((byte)0), fKeepInside ? ((byte)1) : ((byte)0)) != 0;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				try
				{
					global::_003CModule_003E.Ofc_002ETDestructRange_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002C0_003E_002EDo((byte*)(*(ulong*)(&obj)), System.Runtime.CompilerServices.Unsafe.As<TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 8)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CArrayImpl*, void>)(&global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&obj));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003Cdouble_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003Cdouble_003E_002E_007Bdtor_007D), &tArray_003Cdouble_003E);
				throw;
			}
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003Cdouble_003E));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003ARect_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003ARect_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003ARect_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003ARect_003E));
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool InitPathingLines(Rect frameBounds, IList<Rect> linesBounds, IList<double> linesAlignment, IList<Path> curves, PathExpansion pathExpansion)
	{
		return InitPathingLines(frameBounds, linesBounds, linesAlignment, curves, pathExpansion, fVerticalLayout: false, fScaleText: false, fKeepInside: false);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool InitWarpingEnvelopes(Rect frameBounds, IList<Rect> linesBounds, IList<double> linesAlignment, IList<Path> topPaths, IList<Path> botPaths, [MarshalAs(UnmanagedType.U1)] bool fVerticalLayout)
	{
		//IL_008f: Expected I8, but got I
		//IL_00af: Expected I, but got I8
		//IL_00a1: Expected I, but got I8
		//IL_00a1: Expected I, but got I8
		//IL_019a: Expected I, but got I8
		//IL_019a: Expected I, but got I8
		//IL_0111: Expected I8, but got I
		//IL_00cf: Expected I8, but got I
		//IL_00ca: Expected I, but got I8
		//IL_00ca: Expected I, but got I8
		//IL_0131: Expected I, but got I8
		//IL_0123: Expected I, but got I8
		//IL_0123: Expected I, but got I8
		//IL_01ba: Expected I, but got I8
		//IL_0151: Expected I8, but got I
		//IL_014c: Expected I, but got I8
		//IL_014c: Expected I, but got I8
		//IL_01ef: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003ARect_003E tArray_003CGEL_003A_003ARect_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003ARect_003E));
		bool result;
		try
		{
			int num = 0;
			if (0 < linesBounds.Count)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
				do
				{
					global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003ARect_003E_002EAdd_003Cstruct_0020GEL_003A_003ARect_003E(&tArray_003CGEL_003A_003ARect_003E, linesBounds[num].GetInternal(&rect));
					num++;
				}
				while (num < linesBounds.Count);
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003Cdouble_003E tArray_003Cdouble_003E);
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003Cdouble_003E));
			try
			{
				int num2 = 0;
				if (0 < linesAlignment.Count)
				{
					do
					{
						double num3 = linesAlignment[num2];
						global::_003CModule_003E.Ofc_002ETArray_003Cdouble_003E_002EAdd_003Cdouble_003E(&tArray_003Cdouble_003E, &num3);
						num2++;
					}
					while (num2 < linesAlignment.Count);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E obj);
				global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&obj));
				try
				{
					int num4 = 0;
					if (0 < topPaths.Count)
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E obj2);
						do
						{
							*(long*)(&obj2) = (nint)topPaths[num4].GetInternal();
							if (*(long*)(&obj2) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)(*(ulong*)(&obj2)))))((nint)(*(long*)(&obj2)));
							}
							try
							{
								TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* ptr = global::_003CModule_003E.Ofc_002ECArrayImpl_002ENewTop_003Cclass_0020Ofc_003A_003ATCntPtr_003Cstruct_0020GEL_003A_003AIPath_0020const_0020_003E_0020_003E((CArrayImpl*)(&obj));
								IPath* ptr2 = (IPath*)(*(ulong*)(&obj2));
								*(long*)(&obj2) = 0L;
								ulong num5 = *(ulong*)ptr;
								if (num5 != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num5 + 8)))((nint)num5);
								}
								*(long*)ptr = (nint)ptr2;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
							num4++;
						}
						while (num4 < topPaths.Count);
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E obj3);
					global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&obj3));
					try
					{
						int num6 = 0;
						if (0 < botPaths.Count)
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E obj4);
							do
							{
								*(long*)(&obj4) = (nint)botPaths[num6].GetInternal();
								if (*(long*)(&obj4) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)(*(ulong*)(&obj4)))))((nint)(*(long*)(&obj4)));
								}
								try
								{
									TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* ptr3 = global::_003CModule_003E.Ofc_002ECArrayImpl_002ENewTop_003Cclass_0020Ofc_003A_003ATCntPtr_003Cstruct_0020GEL_003A_003AIPath_0020const_0020_003E_0020_003E((CArrayImpl*)(&obj3));
									IPath* ptr4 = (IPath*)(*(ulong*)(&obj4));
									*(long*)(&obj4) = 0L;
									ulong num7 = *(ulong*)ptr3;
									if (num7 != 0L)
									{
										((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num7 + 8)))((nint)num7);
									}
									*(long*)ptr3 = (nint)ptr4;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002E_007Bdtor_007D), &obj4);
									throw;
								}
								num6++;
							}
							while (num6 < botPaths.Count);
						}
						long ppLineBender = *(long*)m_ppLineBender;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
						result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, TArray_003CGEL_003A_003ARect_003E*, TArray_003Cdouble_003E*, TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E*, TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E*, byte, byte>)(*(ulong*)(*(long*)ppLineBender + 32)))((nint)ppLineBender, frameBounds.GetInternal(&rect2), &tArray_003CGEL_003A_003ARect_003E, &tArray_003Cdouble_003E, &obj, &obj3, fVerticalLayout ? ((byte)1) : ((byte)0)) != 0;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						throw;
					}
					try
					{
						global::_003CModule_003E.Ofc_002ETDestructRange_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002C0_003E_002EDo((byte*)(*(ulong*)(&obj3)), System.Runtime.CompilerServices.Unsafe.As<TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CArrayImpl*, void>)(&global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D), &obj3);
						throw;
					}
					global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&obj3));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				try
				{
					global::_003CModule_003E.Ofc_002ETDestructRange_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002C0_003E_002EDo((byte*)(*(ulong*)(&obj)), System.Runtime.CompilerServices.Unsafe.As<TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 8)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CArrayImpl*, void>)(&global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&obj));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003Cdouble_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003Cdouble_003E_002E_007Bdtor_007D), &tArray_003Cdouble_003E);
				throw;
			}
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003Cdouble_003E));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003ARect_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003ARect_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003ARect_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003ARect_003E));
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool InitWarpingEnvelopes(Rect frameBounds, IList<Rect> linesBounds, IList<double> linesAlignment, IList<Path> topPaths, IList<Path> botPaths)
	{
		return InitWarpingEnvelopes(frameBounds, linesBounds, linesAlignment, topPaths, botPaths, fVerticalLayout: false);
	}

	public unsafe virtual PathingLine GetPathingLine(int lineNumber)
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppLineBender = *(long*)m_ppLineBender;
		return PathingLine.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, IPathingLine*>)(*(ulong*)(*(long*)ppLineBender + 48)))((nint)ppLineBender, lineNumber));
	}

	public unsafe WarpingEnvelope GetWarpingEnvelope(int envelopeNumber)
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppLineBender = *(long*)m_ppLineBender;
		return WarpingEnvelope.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, IWarpingEnvelope*>)(*(ulong*)(*(long*)ppLineBender + 64)))((nint)ppLineBender, envelopeNumber));
	}

	public unsafe WarpingEnvelope GetWarpingEnvelopeForLine(int lineNumber)
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppLineBender = *(long*)m_ppLineBender;
		return WarpingEnvelope.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, IWarpingEnvelope*>)(*(ulong*)(*(long*)ppLineBender + 72)))((nint)ppLineBender, lineNumber));
	}

	public unsafe int CurveOfLine(int lineNumber)
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppLineBender = *(long*)m_ppLineBender;
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, int>)(*(ulong*)(*(long*)ppLineBender + 80)))((nint)ppLineBender, lineNumber);
	}

	public unsafe int LineCountForCurve(int curveNumber)
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppLineBender = *(long*)m_ppLineBender;
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, int>)(*(ulong*)(*(long*)ppLineBender + 88)))((nint)ppLineBender, curveNumber);
	}

	public unsafe int LineCountBeforeCurve(int curveNumber)
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppLineBender = *(long*)m_ppLineBender;
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, int>)(*(ulong*)(*(long*)ppLineBender + 96)))((nint)ppLineBender, curveNumber);
	}

	internal unsafe ILineBender* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (ILineBender*)(*(ulong*)m_ppLineBender);
	}

	internal unsafe static LineBender MakeExternal(ILineBender* gfxLineBender)
	{
		LineBender lineBender = new LineBender();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AILineBender_003E_002E_003D(lineBender.m_ppLineBender, gfxLineBender);
		return lineBender;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021LineBender();
			return;
		}
		try
		{
			_0021LineBender();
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

	~LineBender()
	{
		Dispose(A_0: false);
	}
}
