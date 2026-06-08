using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using ARC;
using GEL;
using Gfx;
using Math;
using Ofc;

namespace Microsoft.Office.Graphics;

public class Image : IDisposable
{
	private unsafe TCntPtr_003CGEL_003A_003AIImage_003E* m_ppGelImage;

	public unsafe Image(IntPtr pixelArray, uint width, uint height, int stride, GelPixelFormat pixelFormat, Point2D dpi)
	{
		//IL_0056: Expected I, but got I8
		//IL_0070: Expected I8, but got I
		//IL_006c: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_00a4: Expected I, but got I8
		//IL_00a4: Expected I, but got I8
		uint num = 0u;
		base._002Ector();
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppGelImage = (TCntPtr_003CGEL_003A_003AIImage_003E*)ptr;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E obj);
		TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E* internalPixelsPerInch2F = dpi.GetInternalPixelsPerInch2F(&obj);
		void* ptr2 = pixelArray.ToPointer();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIImage_003E tCntPtr_003CGEL_003A_003AIImage_003E);
		try
		{
			TCntPtr_003CGEL_003A_003AIImage_003E* ptr3 = global::_003CModule_003E.GEL_002EIImage_002ECreate(&tCntPtr_003CGEL_003A_003AIImage_003E, ptr2, width, height, stride, global::_003CModule_003E.Gfx_002EGELPixelFormatToSurfaceFormat((PixelFormat)pixelFormat), internalPixelsPerInch2F);
			num = 1u;
			TCntPtr_003CGEL_003A_003AIImage_003E* ppGelImage = m_ppGelImage;
			IImage* ptr4 = (IImage*)(*(ulong*)ptr3);
			*(long*)ptr3 = 0L;
			ulong num2 = *(ulong*)ppGelImage;
			if (num2 != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num2 + 8)))((nint)num2);
			}
			*(long*)ppGelImage = (nint)ptr4;
			num = 0u;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIImage_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIImage_003E_002E_007Bdtor_007D), &tCntPtr_003CGEL_003A_003AIImage_003E);
			}
			throw;
		}
		if (*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIImage_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGEL_003A_003AIImage_003E)));
		}
	}

	public unsafe Image(IntPtr enhancedMetaFileHandle)
	{
		//IL_002a: Expected I, but got I8
		//IL_0036: Expected I, but got I8
		//IL_0050: Expected I8, but got I
		//IL_004c: Expected I, but got I8
		//IL_004c: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppGelImage = (TCntPtr_003CGEL_003A_003AIImage_003E*)ptr;
		long num = (long)enhancedMetaFileHandle;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIImage_003E tCntPtr_003CGEL_003A_003AIImage_003E);
		TCntPtr_003CGEL_003A_003AIImage_003E* ptr2 = global::_003CModule_003E.Gfx_002ECreateImageFromHENHMETAFILE(&tCntPtr_003CGEL_003A_003AIImage_003E, (HENHMETAFILE__*)num);
		try
		{
			TCntPtr_003CGEL_003A_003AIImage_003E* ppGelImage = m_ppGelImage;
			IImage* ptr3 = (IImage*)(*(ulong*)ptr2);
			*(long*)ptr2 = 0L;
			ulong num2 = *(ulong*)ppGelImage;
			if (num2 != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num2 + 8)))((nint)num2);
			}
			*(long*)ppGelImage = (nint)ptr3;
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
	}

	public unsafe Image(Stream inputStream)
	{
		//IL_001f: Expected I, but got I8
		//IL_0029: Expected I, but got I8
		//IL_0091: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00a0: Expected I, but got I8
		//IL_005b: Expected I, but got I8
		//IL_00e2: Expected I, but got I8
		//IL_00e2: Expected I, but got I8
		//IL_00c4: Expected I, but got I8
		//IL_007d: Expected I, but got I8
		//IL_00f1: Expected I, but got I8
		//IL_0109: Expected I, but got I8
		//IL_0123: Expected I8, but got I
		//IL_011f: Expected I, but got I8
		//IL_011f: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		//IL_0148: Expected I, but got I8
		//IL_0148: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppGelImage = (TCntPtr_003CGEL_003A_003AIImage_003E*)ptr;
		IStream* ptr2 = null;
		if (global::_003CModule_003E.CreateStreamOnHGlobal(null, 1, &ptr2) != 0)
		{
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _ULARGE_INTEGER uLARGE_INTEGER);
		// IL initblk instruction
		System.Runtime.CompilerServices.Unsafe.InitBlock(ref uLARGE_INTEGER, 0, 8);
		if (inputStream.CanRead)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num2);
			do
			{
				int num = inputStream.ReadByte();
				if (num == -1)
				{
					break;
				}
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, uint, uint*, int>)(*(ulong*)(*(long*)ptr2 + 32)))((nint)ptr2, &num, 1u, &num2) == 0)
				{
					*(int*)(&uLARGE_INTEGER) += (int)num2;
					continue;
				}
				IStream* intPtr = ptr2;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr + 16)))((nint)intPtr);
				return;
			}
			while (inputStream.CanRead);
		}
		if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, int>)(*(ulong*)(*(long*)ptr2 + 64)))((nint)ptr2, 0u) != 0)
		{
			IStream* intPtr2 = ptr2;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr2 + 16)))((nint)intPtr2);
			return;
		}
		if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _ULARGE_INTEGER, int>)(*(ulong*)(*(long*)ptr2 + 48)))((nint)ptr2, uLARGE_INTEGER) != 0)
		{
			IStream* intPtr3 = ptr2;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr3 + 16)))((nint)intPtr3);
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER);
		// IL initblk instruction
		System.Runtime.CompilerServices.Unsafe.InitBlock(ref lARGE_INTEGER, 0, 8);
		if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _LARGE_INTEGER, uint, _ULARGE_INTEGER*, int>)(*(ulong*)(*(long*)ptr2 + 40)))((nint)ptr2, lARGE_INTEGER, 0u, null) != 0)
		{
			IStream* intPtr4 = ptr2;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr4 + 16)))((nint)intPtr4);
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIImage_003E tCntPtr_003CGEL_003A_003AIImage_003E);
		TCntPtr_003CGEL_003A_003AIImage_003E* ptr3 = global::_003CModule_003E.GEL_002EIImage_002ECreate(&tCntPtr_003CGEL_003A_003AIImage_003E, ptr2, true);
		try
		{
			TCntPtr_003CGEL_003A_003AIImage_003E* ppGelImage = m_ppGelImage;
			IImage* ptr4 = (IImage*)(*(ulong*)ptr3);
			*(long*)ptr3 = 0L;
			ulong num3 = *(ulong*)ppGelImage;
			if (num3 != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num3 + 8)))((nint)num3);
			}
			*(long*)ppGelImage = (nint)ptr4;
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
		IStream* intPtr5 = ptr2;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr5 + 16)))((nint)intPtr5);
	}

	public unsafe Image()
	{
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppGelImage = (TCntPtr_003CGEL_003A_003AIImage_003E*)ptr;
	}

	private void _007EImage()
	{
		_0021Image();
	}

	private unsafe void _0021Image()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGEL_003A_003AIImage_003E* ppGelImage = m_ppGelImage;
		if (ppGelImage != null)
		{
			TCntPtr_003CGEL_003A_003AIImage_003E* ptr = ppGelImage;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppGelImage = null;
		}
	}

	public unsafe static MemoryStream Read(IStream* pStream)
	{
		//IL_0012: Expected I, but got I8
		//IL_002e: Expected I, but got I8
		//IL_002e: Expected I, but got I8
		//IL_0065: Expected I, but got I8
		//IL_0085: Expected I, but got I8
		MemoryStream memoryStream = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out tagSTATSTG tagSTATSTG);
		if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagSTATSTG*, uint, int>)(*(ulong*)(*(long*)pStream + 96)))((nint)pStream, &tagSTATSTG, 1u) == 0)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER);
			*(long*)(&lARGE_INTEGER) = 0L;
			if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _LARGE_INTEGER, uint, _ULARGE_INTEGER*, int>)(*(ulong*)(*(long*)pStream + 40)))((nint)pStream, lARGE_INTEGER, 0u, null) == 0)
			{
				memoryStream = new MemoryStream((int)System.Runtime.CompilerServices.Unsafe.As<tagSTATSTG, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tagSTATSTG, 16)));
				if (memoryStream != null)
				{
					void* ptr = global::_003CModule_003E.Ofc_002EMalloc(4096uL);
					uint num = 0u;
					do
					{
						if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, uint, uint*, int>)(*(ulong*)(*(long*)pStream + 24)))((nint)pStream, ptr, 4096u, &num) == 0)
						{
							if (num == 0)
							{
								break;
							}
							int num2 = 0;
							if (0 < (int)num)
							{
								void* ptr2 = ptr;
								do
								{
									memoryStream.WriteByte(*(byte*)ptr2);
									num2++;
									ptr2 = (void*)((ulong)(nint)ptr2 + 1uL);
								}
								while (num2 < (int)num);
							}
							continue;
						}
						memoryStream = null;
						break;
					}
					while (num != 0);
					global::_003CModule_003E.delete_005B_005D(ptr);
				}
			}
		}
		return memoryStream;
	}

	public unsafe MemoryStream SaveToPng()
	{
		//IL_0003: Expected I, but got I8
		//IL_000d: Expected I, but got I8
		//IL_001b: Expected I4, but got I8
		//IL_004e: Expected I, but got I8
		//IL_004e: Expected I, but got I8
		//IL_004e: Expected I, but got I8
		//IL_0061: Expected I, but got I8
		IStream* ptr = null;
		if (global::_003CModule_003E.CreateStreamOnHGlobal(null, 1, &ptr) != 0)
		{
			return null;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PNGEncodingInfo pNGEncodingInfo);
		// IL initblk instruction
		System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(ref pNGEncodingInfo, 0, 8);
		long ppGelImage = *(long*)m_ppGelImage;
		*(int*)(&pNGEncodingInfo) = 1;
		System.Runtime.CompilerServices.Unsafe.As<PNGEncodingInfo, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pNGEncodingInfo, 4)) = 0;
		System.Runtime.CompilerServices.Unsafe.As<PNGEncodingInfo, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pNGEncodingInfo, 5)) = 0;
		System.Runtime.CompilerServices.Unsafe.As<PNGEncodingInfo, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pNGEncodingInfo, 6)) = 0;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IStream*, PNGEncodingInfo*, IAbortSignal*, void>)(*(ulong*)(*(long*)ppGelImage + 304)))((nint)ppGelImage, ptr, &pNGEncodingInfo, null);
		MemoryStream result = Read(ptr);
		IStream* intPtr = ptr;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr + 16)))((nint)intPtr);
		return result;
	}

	public byte[] SaveToPngByte()
	{
		return SaveToPng()?.GetBuffer();
	}

	public unsafe int GetPixelWidth()
	{
		//IL_0013: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		long ppGelImage = *(long*)m_ppGelImage;
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ppGelImage + 88)))((nint)ppGelImage);
	}

	public unsafe int GetPixelHeight()
	{
		//IL_0013: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		long ppGelImage = *(long*)m_ppGelImage;
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ppGelImage + 96)))((nint)ppGelImage);
	}

	internal unsafe IImage* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IImage*)(*(ulong*)m_ppGelImage);
	}

	internal unsafe static Image MakeExternal(IImage* gelImage)
	{
		Image image = new Image();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIImage_003E_002E_003D(image.m_ppGelImage, gelImage);
		return image;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021Image();
			return;
		}
		try
		{
			_0021Image();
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

	~Image()
	{
		Dispose(A_0: false);
	}
}
