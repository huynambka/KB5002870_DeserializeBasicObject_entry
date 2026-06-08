namespace Microsoft.Office.Web.Common;

public struct ServerFarmInfo
{
	public string AppAlias;

	public OfficeServiceType ServiceType;

	public string Name;

	public int PortNumber;

	public bool IsPortHttps;

	public ServerFarmInfo(string appAlias, OfficeServiceType serviceType, string name, int port, bool isPortHttps = false)
	{
		AppAlias = appAlias;
		ServiceType = serviceType;
		Name = name;
		PortNumber = port;
		IsPortHttps = isPortHttps;
	}

	public string GetDefaultServerFarmScheme()
	{
		if (!IsPortHttps)
		{
			return "http";
		}
		return "https";
	}

	public static ServerFarmInfo[] CreateServerFarmCollection()
	{
		return new ServerFarmInfo[21]
		{
			new ServerFarmInfo("wv", OfficeServiceType.WebWordViewer, "WebWordViewer", 80),
			new ServerFarmInfo("we", OfficeServiceType.WebWordEditor, "WebWordEditor", 80),
			new ServerFarmInfo("p", OfficeServiceType.WebPPTViewer, "WebPPTViewer", 80),
			new ServerFarmInfo("pods", OfficeServiceType.PowerPointOnlineDocumentService, "PowerPointOnlineDocumentService", 80),
			new ServerFarmInfo("pops", OfficeServiceType.PowerPointOnlineProtocolServiceWeb, "PowerPointOnlineProtocolServiceWeb", 80),
			new ServerFarmInfo("x", OfficeServiceType.ExcelServicesWfe, "ExcelServicesWfe", 80),
			new ServerFarmInfo("o", OfficeServiceType.WebOneNote, "WebOneNote", 80),
			new ServerFarmInfo("rtc2", OfficeServiceType.Rtc2Agent, "Rtc2Agent", 80),
			new ServerFarmInfo("m", OfficeServiceType.BroadcastServices_Host, "BroadcastServices_Host", 80),
			new ServerFarmInfo("ocs", OfficeServiceType.CollabInnerLoopWebFE, "CollabInnerLoopWebFE", 80),
			new ServerFarmInfo("op", OfficeServiceType.OpenFromUrlWeb, "OpenFromUrlWeb", 80),
			new ServerFarmInfo("oh", OfficeServiceType.OpenFromUrlHost, "OpenFromUrlHost", 808),
			new ServerFarmInfo("hosting", OfficeServiceType.HostingService, "HostingService", 80),
			new ServerFarmInfo("start", OfficeServiceType.WebAppsPortal, "WebAppsPortal", 80),
			new ServerFarmInfo("th", OfficeServiceType.ServiceTestHostWeb, "ServiceTestHostWeb", 80),
			new ServerFarmInfo("v", OfficeServiceType.VisioWebService, "VisioWebService", 80),
			new ServerFarmInfo("vr", OfficeServiceType.VisioWebRenderingService, "VisioWebRenderingService", 80),
			new ServerFarmInfo("thk", OfficeServiceType.ServiceTestHostWSHIKeynote, "ServiceTestHostWSHIKeynote", 808),
			new ServerFarmInfo("thw", OfficeServiceType.ServiceTestHostWSHI, "ServiceTestHostWSHI", 808),
			new ServerFarmInfo("obd", OfficeServiceType.OnBoardDiagnosticsService, "OnBoardDiagnosticsService", 572, isPortHttps: true),
			new ServerFarmInfo("clipboard", OfficeServiceType.SharedClipboard, "SharedClipboard", 80)
		};
	}
}
