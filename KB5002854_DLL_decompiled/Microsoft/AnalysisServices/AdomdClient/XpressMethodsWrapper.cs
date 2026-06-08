using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class XpressMethodsWrapper : LibraryHandle
{
	private class Lock
	{
	}

	private delegate IntPtr CompressInitDelegate([In] int maxInputSize, [In] int compressionLevel);

	private delegate int CompressDelegate([In] IntPtr compressHandle, [In][MarshalAs(UnmanagedType.LPArray)] byte[] input, [In] int inputOffset, [In] int inputSize, [In][MarshalAs(UnmanagedType.LPArray)] byte[] output, [In] int outputOffset, [In] int outputSize);

	private delegate void CompressCloseDelegate([In] IntPtr compressHandle);

	private delegate IntPtr DecompressInitDelegate();

	private delegate int DecompressDelegate([In] IntPtr decompressHandle, [In][MarshalAs(UnmanagedType.LPArray)] byte[] input, [In] int inputSize, [In][MarshalAs(UnmanagedType.LPArray)] byte[] output, [In] int outputSize, [In] int bytesToDecompress);

	private delegate void DecompressCloseDelegate([In] IntPtr decompressHandle);

	internal const int MaxBlock = 65536;

	private CompressInitDelegate compressInitDelegate;

	private CompressDelegate compressDelegate;

	private CompressCloseDelegate compressCloseDelegate;

	private DecompressInitDelegate decompressInitDelegate;

	private DecompressDelegate decompressDelegate;

	private DecompressCloseDelegate decompressCloseDelegate;

	private static XpressMethodsWrapper xpressMethodsWrapper;

	private static Lock LockForCreatingWrapper;

	private static readonly string XpressPath;

	internal static readonly bool XpressAvailable;

	internal static XpressMethodsWrapper XpressWrapper
	{
		get
		{
			lock (LockForCreatingWrapper)
			{
				if (xpressMethodsWrapper == null || xpressMethodsWrapper.IsInvalid)
				{
					xpressMethodsWrapper = LoadLibrary(XpressPath);
					xpressMethodsWrapper.SetDelegates();
				}
				return xpressMethodsWrapper;
			}
		}
	}

	static XpressMethodsWrapper()
	{
		xpressMethodsWrapper = null;
		LockForCreatingWrapper = new Lock();
		XpressPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\Microsoft SQL Server\\130\\shared\\msasxpress.dll";
		XpressAvailable = File.Exists(XpressPath);
	}

	private XpressMethodsWrapper()
	{
	}

	[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	private static extern XpressMethodsWrapper LoadLibrary([In][MarshalAs(UnmanagedType.LPTStr)] string fileName);

	private void SetDelegates()
	{
		if (xpressMethodsWrapper.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetHRForLastWin32Error());
		}
		try
		{
			compressInitDelegate = (CompressInitDelegate)xpressMethodsWrapper.GetDelegate("CompressInit", typeof(CompressInitDelegate));
			compressDelegate = (CompressDelegate)xpressMethodsWrapper.GetDelegate("Compress", typeof(CompressDelegate));
			compressCloseDelegate = (CompressCloseDelegate)xpressMethodsWrapper.GetDelegate("CompressClose", typeof(CompressCloseDelegate));
			decompressInitDelegate = (DecompressInitDelegate)xpressMethodsWrapper.GetDelegate("DecompressInit", typeof(DecompressInitDelegate));
			decompressDelegate = (DecompressDelegate)xpressMethodsWrapper.GetDelegate("Decompress", typeof(DecompressDelegate));
			decompressCloseDelegate = (DecompressCloseDelegate)xpressMethodsWrapper.GetDelegate("DecompressClose", typeof(DecompressCloseDelegate));
		}
		catch
		{
			xpressMethodsWrapper.Close();
			xpressMethodsWrapper.SetHandleAsInvalid();
			throw;
		}
	}

	internal IntPtr CompressInit(int maxInputSize, int compressionLevel)
	{
		return CheckEmptyHandle(compressInitDelegate(maxInputSize, compressionLevel));
	}

	internal int Compress(IntPtr compressHandle, byte[] input, int inputOffset, int inputSize, byte[] output, int outputOffset, int outputSize)
	{
		return compressDelegate(compressHandle, input, inputOffset, inputSize, output, outputOffset, outputSize);
	}

	internal void CompressClose(IntPtr compressHandle)
	{
		compressCloseDelegate(compressHandle);
	}

	internal IntPtr DecompressInit()
	{
		return CheckEmptyHandle(decompressInitDelegate());
	}

	internal int Decompress(IntPtr decompressHandle, byte[] input, int inputSize, byte[] output, int outputSize, int bytesToDecompress)
	{
		return decompressDelegate(decompressHandle, input, inputSize, output, outputSize, bytesToDecompress);
	}

	internal void DecompressClose(IntPtr decompressHandle)
	{
		decompressCloseDelegate(decompressHandle);
	}
}
