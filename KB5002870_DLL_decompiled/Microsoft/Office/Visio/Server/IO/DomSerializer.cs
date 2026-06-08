using System;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal class DomSerializer : IDisposable
{
	[SuppressUnmanagedCodeSecurity]
	internal static class UnsafeNativeMethods
	{
		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMLibraryInit();

		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMLibraryUnInit();

		[DllImport("VisioMotorIO.dll")]
		internal static extern SafeNativeHandle MotorDOMInit();

		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMLoadDocumentProperties(SafeNativeHandle nativeMotorDOMHandle, [In][MarshalAs(UnmanagedType.LPStruct)] DocumentInfoMarshal info);

		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMLoadDocumentSettings(SafeNativeHandle nativeMotorDOMHandle, [In][MarshalAs(UnmanagedType.LPStruct)] DocumentSettingsMarshal settings);

		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMLoadColors(SafeNativeHandle nativeMotorDOMHandle, [In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] int[] colors, int length);

		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMLoadStyle(SafeNativeHandle nativeMotorDOMHandle, [In][MarshalAs(UnmanagedType.LPStruct)] StyleMarshal styleMarshal);

		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMLoadMaster(SafeNativeHandle nativeMotorDOMHandle, [In][MarshalAs(UnmanagedType.LPStruct)] MasterMarshal masterMarshal);

		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMLoadPage(SafeNativeHandle nativeMotorDOMHandle, [In][MarshalAs(UnmanagedType.LPStruct)] PageMarshal pageMarshal);

		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMPersistToFile(SafeNativeHandle nativeMotorDOMHandle, [In][MarshalAs(UnmanagedType.LPWStr)] string filePath);

		[DllImport("VisioMotorIO.dll")]
		internal static extern bool MotorDOMDestroy(IntPtr nativeMotorDOMHandle);
	}

	private SafeNativeHandle nativeMotorDOMHandle;

	private bool disposed;

	public static bool LibraryInit()
	{
		return UnsafeNativeMethods.MotorDOMLibraryInit();
	}

	public static bool LibraryUninit()
	{
		return UnsafeNativeMethods.MotorDOMLibraryUnInit();
	}

	public void Serialize(Document document, out bool isSaveInProgress)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		if (nativeMotorDOMHandle != null)
		{
			isSaveInProgress = true;
			return;
		}
		isSaveInProgress = false;
		nativeMotorDOMHandle = UnsafeNativeMethods.MotorDOMInit();
		if (nativeMotorDOMHandle.IsInvalid)
		{
			throw new VsdxFileSaveException("Motor DOM initialization failed");
		}
		if (document.Settings != null)
		{
			DocumentSettingsMarshal settings = new DocumentSettingsMarshal(document.Settings);
			UnsafeNativeMethods.MotorDOMLoadDocumentSettings(nativeMotorDOMHandle, settings);
		}
		if (document.Info != null)
		{
			DocumentInfoMarshal info = new DocumentInfoMarshal(document.Info);
			UnsafeNativeMethods.MotorDOMLoadDocumentProperties(nativeMotorDOMHandle, info);
		}
		if (document.Colors != null && document.Colors.Count > 0)
		{
			UnsafeNativeMethods.MotorDOMLoadColors(nativeMotorDOMHandle, document.Colors.ToArray(), document.Colors.Count);
		}
		checked
		{
			for (int i = 0; i < document.Styles.Count; i++)
			{
				using StyleMarshal styleMarshal = new StyleMarshal(document.Styles[i]);
				UnsafeNativeMethods.MotorDOMLoadStyle(nativeMotorDOMHandle, styleMarshal);
			}
			for (int j = 0; j < document.Masters.Count; j++)
			{
				using MasterMarshal masterMarshal = new MasterMarshal(document.Masters[j]);
				UnsafeNativeMethods.MotorDOMLoadMaster(nativeMotorDOMHandle, masterMarshal);
			}
			for (int k = 0; k < document.Pages.Count; k++)
			{
				using PageMarshal pageMarshal = new PageMarshal(document.Pages[k]);
				UnsafeNativeMethods.MotorDOMLoadPage(nativeMotorDOMHandle, pageMarshal);
			}
		}
	}

	public void SaveToFile(string filePath)
	{
		if (nativeMotorDOMHandle == null || nativeMotorDOMHandle.IsInvalid)
		{
			throw new ObjectDisposedException("Motor DOM is no longer valid");
		}
		UnsafeNativeMethods.MotorDOMPersistToFile(nativeMotorDOMHandle, filePath);
	}

	public static void SaveDOMToFile(Document document, string filePath)
	{
		if (document == null || filePath == null)
		{
			throw new ArgumentNullException("document or filepath");
		}
		using DomSerializer domSerializer = new DomSerializer();
		bool isSaveInProgress = false;
		domSerializer.Serialize(document, out isSaveInProgress);
		domSerializer.SaveToFile(filePath);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (nativeMotorDOMHandle != null)
			{
				nativeMotorDOMHandle.Dispose();
				nativeMotorDOMHandle = null;
			}
			disposed = true;
		}
	}

	~DomSerializer()
	{
		Dispose(disposing: false);
	}
}
