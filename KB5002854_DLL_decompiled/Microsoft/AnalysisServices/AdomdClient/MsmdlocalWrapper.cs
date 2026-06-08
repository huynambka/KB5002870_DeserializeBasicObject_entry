using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MsmdlocalWrapper : LibraryHandle
{
	private class Lock
	{
	}

	[Flags]
	public enum OpenFlags : uint
	{
		OpenExisting = 1u,
		OpenOrCreate = 2u,
		CreateAlways = 4u,
		UseImbi = 0x10u
	}

	public enum MSMDLOCAL_REQUEST_ENCODING
	{
		MSMDLOCAL_REQUEST_DEFAULT,
		MSMDLOCAL_REQUEST_UTF16,
		MSMDLOCAL_REQUEST_UTF8,
		MSMDLOCAL_REQUEST_US_ASCII
	}

	private delegate IntPtr MSMDOpenLocalDelegate([In][MarshalAs(UnmanagedType.LPWStr)] string pszPathToFile, [In][MarshalAs(UnmanagedType.U4)] uint mskSettings, [In][MarshalAs(UnmanagedType.LPWStr)] string pszPassword, [In][MarshalAs(UnmanagedType.LPWStr)] string pszServerName);

	private delegate bool MSMDCloseHandleDelegate([In] IntPtr hLocal);

	private delegate IntPtr MSMDOpenRequestDelegate([In] IntPtr hLocal, [In][MarshalAs(UnmanagedType.I4)] int encoding, [In][MarshalAs(UnmanagedType.U4)] uint cTimeout);

	private delegate bool MSMDSendRequestDelegate([In] IntPtr hLocal, [In] bool binaryXml);

	private delegate bool MSMDWriteDataExDelegate([In] IntPtr hLocal, [In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] byte[] buffer, [In][MarshalAs(UnmanagedType.U4)] int iOffset, [In][MarshalAs(UnmanagedType.U4)] int bytesAvailable, [MarshalAs(UnmanagedType.U4)] out int bytesWritten);

	private delegate bool MSMDReceiveResponseDelegate([In] IntPtr hLocal);

	private delegate bool MSMDReadDataExDelegate([In] IntPtr hLocal, [In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)][Out] byte[] buffer, [In][MarshalAs(UnmanagedType.U4)] int iOffset, [In][MarshalAs(UnmanagedType.U4)] int bytes, [MarshalAs(UnmanagedType.U4)] out int bytesRead);

	private delegate int MSMDCanUnloadNowDelegate();

	private const int S_OK = 0;

	private const int S_FALSE = 1;

	private MSMDOpenLocalDelegate msmdOpenLocalDelegate;

	private MSMDCloseHandleDelegate msmdCloseHandleDelegate;

	private MSMDOpenRequestDelegate msmdOpenRequestDelegate;

	private MSMDSendRequestDelegate msmdSendRequestDelegate;

	private MSMDWriteDataExDelegate msmdWriteDataExDelegate;

	private MSMDReceiveResponseDelegate msmdReceiveResponseDelegate;

	private MSMDReadDataExDelegate msmdReadDataExDelegate;

	private MSMDCanUnloadNowDelegate msmdCanUnloadNowDelegate;

	private static MsmdlocalWrapper msmdlocalWrapper = null;

	private static Lock LockForCreatingWrapper = new Lock();

	public static MsmdlocalWrapper LocalWrapper
	{
		get
		{
			lock (LockForCreatingWrapper)
			{
				if (msmdlocalWrapper == null || msmdlocalWrapper.IsInvalid)
				{
					string text = LocalExcelVar.MSMDLOCAL_PATH;
					if (!File.Exists(text))
					{
						text = LocalExcelVar.MSMDLOCAL_FALLBACK_PATH;
					}
					msmdlocalWrapper = LoadLibrary(text);
					msmdlocalWrapper.SetDelegates();
				}
				return msmdlocalWrapper;
			}
		}
	}

	private MsmdlocalWrapper()
	{
	}

	[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	private static extern MsmdlocalWrapper LoadLibrary([In][MarshalAs(UnmanagedType.LPTStr)] string fileName);

	private void SetDelegates()
	{
		if (msmdlocalWrapper.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetHRForLastWin32Error());
		}
		try
		{
			msmdOpenLocalDelegate = (MSMDOpenLocalDelegate)msmdlocalWrapper.GetDelegate("MSMDOpenLocal", typeof(MSMDOpenLocalDelegate));
			msmdCloseHandleDelegate = (MSMDCloseHandleDelegate)msmdlocalWrapper.GetDelegate("MSMDCloseHandle", typeof(MSMDCloseHandleDelegate));
			msmdOpenRequestDelegate = (MSMDOpenRequestDelegate)msmdlocalWrapper.GetDelegate("MSMDOpenRequest", typeof(MSMDOpenRequestDelegate));
			msmdSendRequestDelegate = (MSMDSendRequestDelegate)msmdlocalWrapper.GetDelegate("MSMDSendRequest", typeof(MSMDSendRequestDelegate));
			msmdWriteDataExDelegate = (MSMDWriteDataExDelegate)msmdlocalWrapper.GetDelegate("MSMDWriteDataEx", typeof(MSMDWriteDataExDelegate));
			msmdReceiveResponseDelegate = (MSMDReceiveResponseDelegate)msmdlocalWrapper.GetDelegate("MSMDReceiveResponse", typeof(MSMDReceiveResponseDelegate));
			msmdReadDataExDelegate = (MSMDReadDataExDelegate)msmdlocalWrapper.GetDelegate("MSMDReadDataEx", typeof(MSMDReadDataExDelegate));
			msmdCanUnloadNowDelegate = (MSMDCanUnloadNowDelegate)msmdlocalWrapper.GetDelegate("MSMDCanUnloadNow", typeof(MSMDCanUnloadNowDelegate));
		}
		catch
		{
			msmdlocalWrapper.Close();
			msmdlocalWrapper.SetHandleAsInvalid();
			throw;
		}
	}

	public IntPtr MSMDOpenLocal(string pszPathToFile, OpenFlags mskSettings, string pszPassword, string serverName)
	{
		return CheckEmptyHandle(msmdOpenLocalDelegate(pszPathToFile, (uint)mskSettings, pszPassword, serverName));
	}

	public void MSMDCloseHandle(IntPtr hLocal)
	{
		CheckFalse(msmdCloseHandleDelegate(hLocal));
	}

	public IntPtr MSMDOpenRequest(IntPtr hLocal, MSMDLOCAL_REQUEST_ENCODING encoding, uint cTimeout)
	{
		return CheckEmptyHandle(msmdOpenRequestDelegate(hLocal, (int)encoding, cTimeout));
	}

	public void MSMDSendRequest(IntPtr hLocal)
	{
		CheckFalse(msmdSendRequestDelegate(hLocal, binaryXml: false));
	}

	public void MSMDWriteDataEx(IntPtr hLocal, byte[] buffer, int offset, int bytesAvailable, out int bytesWritten)
	{
		CheckFalse(msmdWriteDataExDelegate(hLocal, buffer, offset, bytesAvailable, out bytesWritten));
	}

	public void MSMDReceiveResponse(IntPtr hLocal)
	{
		CheckFalse(msmdReceiveResponseDelegate(hLocal));
	}

	public void MSMDReadDataEx(IntPtr hLocal, byte[] buffer, int offset, int bytes, out int bytesRead)
	{
		CheckFalse(msmdReadDataExDelegate(hLocal, buffer, offset, bytes, out bytesRead));
	}

	private void CheckFalse(bool result)
	{
		if (!result)
		{
			ThrowOnError();
		}
	}
}
