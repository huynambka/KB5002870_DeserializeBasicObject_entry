using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

internal sealed class CLanguageDetector
{
	[ComImport]
	[Guid("351B9D9F-6EE6-42b5-BBC5-EBF660831ED2")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	internal interface ILanguageDetector
	{
		int Reset();

		int GetDetectedLCID([Out] IntPtr pLcid);

		int AddTextBuffer([In] string wsTextBuffer, [In] uint cchTextBufferLen);
	}

	private delegate int pFuncGetLAD([MarshalAs(UnmanagedType.Interface)] out object ppv);

	public const string CLSID_NLGCallbackLanguageDetector = "1582CB1C-B2D7-47e5-A017-6854491464D5";

	private DllWrapper _dllNLG6;

	private ILanguageDetector _languageDetector;

	public CLanguageDetector()
	{
		try
		{
			string strInstallPath = null;
			InstallInfo.GetInstallRoot(out strInstallPath);
			_dllNLG6 = new DllWrapper(strInstallPath + "naturallanguage6.dll");
			_languageDetector = (ILanguageDetector)_dllNLG6.CreateInstance(new Guid("1582CB1C-B2D7-47e5-A017-6854491464D5"), typeof(ILanguageDetector).GUID);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943925u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't load LAD module. " + ex.GetType());
		}
	}

	public unsafe ushort GetLCIDFromText(string strText)
	{
		ushort result = 1028;
		try
		{
			if (string.IsNullOrEmpty(strText))
			{
				return 0;
			}
			if (_languageDetector != null && _languageDetector.Reset() == 0 && _languageDetector.AddTextBuffer(strText, (uint)strText.Length) == 0)
			{
				_languageDetector.GetDetectedLCID(new IntPtr(&result));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943926u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Fail on LAD.GetDetectedLCID. " + ex.GetType());
		}
		return result;
	}
}
