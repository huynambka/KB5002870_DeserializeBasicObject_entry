using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

internal static class TCSCEng
{
	private delegate bool pFuncTCSCInitialize();

	private delegate bool pFuncTCSCUninitialize();

	private unsafe delegate void pFuncTCSCFreeConvertedText([In] char* pv);

	private unsafe delegate bool pFuncTCSCConvertText([In][MarshalAs(UnmanagedType.LPWStr)] string pwszInput, [In][MarshalAs(UnmanagedType.I4)] int cchInput, [In] char** ppwszOutput, [In] int* pcchOutput, [In][MarshalAs(UnmanagedType.U4)] uint dwDirection, [In][MarshalAs(UnmanagedType.Bool)] bool fCharBase, [In][MarshalAs(UnmanagedType.Bool)] bool fLocalTerm);

	internal static TCSCEngineObject _TCSCEng;

	private static pFuncTCSCInitialize _TCSCInitialize;

	private static pFuncTCSCUninitialize _TCSCUninitialize;

	private static pFuncTCSCFreeConvertedText _TCSCFreeConvertedText;

	private static pFuncTCSCConvertText _TCSCConvertText;

	private static DllWrapper _dllConverter;

	internal static bool TCSCInitialize()
	{
		if (_TCSCInitialize == null)
		{
			return false;
		}
		return _TCSCInitialize();
	}

	internal static bool TCSCUninitialize()
	{
		if (_TCSCUninitialize == null)
		{
			return false;
		}
		return _TCSCUninitialize();
	}

	private unsafe static void TCSCFreeConvertedText(char* pstr)
	{
		if (_TCSCFreeConvertedText != null)
		{
			_TCSCFreeConvertedText(pstr);
		}
	}

	internal unsafe static bool TCSCConvertText(string strInput, out string strOutput, uint dwDirection)
	{
		bool flag = false;
		strOutput = strInput;
		if (_TCSCConvertText != null && _TCSCFreeConvertedText != null)
		{
			int length = default(int);
			int* pcchOutput = &length;
			char* ptr = default(char*);
			char** ppwszOutput = &ptr;
			flag = _TCSCConvertText(strInput, strInput.Length, ppwszOutput, pcchOutput, dwDirection, fCharBase: false, fLocalTerm: true);
			if (flag)
			{
				strOutput = new string(ptr, 0, length);
				_TCSCFreeConvertedText(ptr);
			}
		}
		return flag;
	}

	static TCSCEng()
	{
		_TCSCEng = new TCSCEngineObject();
		_TCSCInitialize = null;
		_TCSCUninitialize = null;
		_TCSCFreeConvertedText = null;
		_TCSCConvertText = null;
		_dllConverter = null;
		try
		{
			string strInstallPath = null;
			InstallInfo.GetInstallRoot(out strInstallPath);
			_dllConverter = new DllWrapper(strInstallPath + "mstr4tsc.dll");
			_TCSCInitialize = (pFuncTCSCInitialize)_dllConverter.GetDelegateFunc("TCSCInitialize", typeof(pFuncTCSCInitialize));
			_TCSCUninitialize = (pFuncTCSCUninitialize)_dllConverter.GetDelegateFunc("TCSCUninitialize", typeof(pFuncTCSCUninitialize));
			_TCSCFreeConvertedText = (pFuncTCSCFreeConvertedText)_dllConverter.GetDelegateFunc("TCSCFreeConvertedText", typeof(pFuncTCSCFreeConvertedText));
			_TCSCConvertText = (pFuncTCSCConvertText)_dllConverter.GetDelegateFunc("TCSCConvertText", typeof(pFuncTCSCConvertText));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943921u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't load Converter module. " + ex.GetType());
		}
	}
}
