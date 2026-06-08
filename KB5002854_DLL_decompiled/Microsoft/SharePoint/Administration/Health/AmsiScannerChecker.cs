using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Health;

public class AmsiScannerChecker
{
	[DllImport("Amsi.dll", CharSet = CharSet.Ansi)]
	public static extern void AmsiInitialize(string appName, out IntPtr amsiContext);

	[DllImport("Amsi.dll", CharSet = CharSet.Ansi)]
	public static extern void AmsiUninitialize(IntPtr amsiContext);

	[DllImport("Amsi.dll")]
	public static extern int AmsiScanString(IntPtr amsiContext, string content, string contentName, IntPtr amsiSession, out int result);

	public static bool IsAmsiScannerWorking()
	{
		AmsiInitialize("SPAmsiScannerHealthCheck", out var amsiContext);
		if (amsiContext == IntPtr.Zero)
		{
			ULS.SendTraceTag(508179743u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "AmsiScannerChecker IsAmsiScannerWorking amsiContext is null");
			return false;
		}
		try
		{
			ULS.SendTraceTag(508436627u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "AmsiScannerChecker enter IsAmsiScannerWorking");
			int result = 0;
			int num = AmsiScanString(amsiContext, "GET / HTTP/1.1\r\n                    Cache-Control: max-age=0\r\n                    Connection: keep-alive\r\n                    Accept-Encoding: gzip, deflate\r\n                    Accept-Language: en-US,en;q=0.9\r\n                    Host: sharepoint.contoso.local\r\n                    User-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64)\r\n                    Upgrade-Insecure-Requests: 1\r\n                    SPIisTimeStamp: sharepoint:1765722777", "SPAmsiScannerHealthCheck", IntPtr.Zero, out result);
			ULS.SendTraceTag(508436626u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "AmsiScannerChecker IsAmsiScannerWorking scanResult(is malicious):{0}, hr(is API working):{1}", new object[2] { result, num });
			return num == 0;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(507896146u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "AmsiScannerChecker IsAmsiScannerWorking exception caught during call AmsiScanString:{0}", new object[1] { ex.ToString() });
			return false;
		}
		finally
		{
			AmsiUninitialize(amsiContext);
		}
	}

	public static bool IsAnyWebAppUsingAmsiFeature()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		ULS.SendTraceTag(508436625u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "AmsiScannerChecker enter IsAnyWebAppUsingAmsiFeature");
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(508436624u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "AmsiScannerChecker IsAnyWebAppUsingAmsiFeature farm is null");
			return false;
		}
		SPWebServiceCollection val = new SPWebServiceCollection(local);
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				if (item2.Features != null && item2.Features[FeatureIds.AntimalwareScan] != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckAmsiFeatureAndScanner()
	{
		ULS.SendTraceTag(508436623u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "AmsiScannerChecker enter CheckAmsiFeatureAndScanner");
		bool flag = IsAnyWebAppUsingAmsiFeature();
		ULS.SendTraceTag(508436622u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "AmsiScannerChecker IsAnyWebAppUsingAmsiFeature featureUsingFlag result: {0}", new object[1] { flag });
		if (flag)
		{
			bool flag2 = IsAmsiScannerWorking();
			ULS.SendTraceTag(508436621u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "AmsiScannerChecker IsAmsiScannerWorking systemScannerWorkingFlag result: {0}", new object[1] { flag2 });
			return flag2;
		}
		return true;
	}
}
