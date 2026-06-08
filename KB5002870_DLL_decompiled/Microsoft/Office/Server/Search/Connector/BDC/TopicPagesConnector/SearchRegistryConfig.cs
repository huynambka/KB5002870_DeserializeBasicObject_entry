using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

internal class SearchRegistryConfig
{
	private static SearchRegistryConfig instance = new SearchRegistryConfig();

	public static SearchRegistryConfig Instance => instance;

	public bool ShouldReportToEventViewer { get; private set; }

	public string DefaultCrawlTarget { get; private set; }

	public bool UseSslWithDct { get; private set; }

	public bool UseDctForIntranet { get; private set; }

	public int PortForHTTP { get; private set; }

	public int PortForSSL { get; private set; }

	public int DataTimeout { get; private set; }

	private SearchRegistryConfig()
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search\\Global\\Gathering Manager");
				object value = registryKey.GetValue("ReportChangeLogErrors");
				ShouldReportToEventViewer = value != null && (int)value == 1;
				value = registryKey.GetValue("DefaultCrawlTarget");
				DefaultCrawlTarget = value as string;
				value = registryKey.GetValue("UseSslWithDct");
				UseSslWithDct = value == null || (int)value == 1;
				value = registryKey.GetValue("UseDctForIntranet");
				UseDctForIntranet = value != null && (int)value == 1;
				value = registryKey.GetValue("PortForHTTP");
				PortForHTTP = ((value != null) ? ((int)value) : 0);
				value = registryKey.GetValue("PortForSSL");
				PortForSSL = ((value != null) ? ((int)value) : 0);
				value = registryKey.GetValue("DataTimeout");
				DataTimeout = ((value == null) ? 120 : ((int)value));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3000330u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.High, "Exception in SearchRegistryConfig.ctor() {0}", ex.ToString());
			throw;
		}
		ULS.SendTraceTag(1684877678u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.High, "SearchRegistryConfig initialized for TopicPagesConnector. DefaultCrawlTarget: {0}, UseSslWithDct: {1}, UseDctForIntranet: {2}, PortForHTTP: {3}, PortForSSL: {4}, Timeout: {5}", DefaultCrawlTarget, UseSslWithDct, UseDctForIntranet, PortForHTTP, PortForSSL, DataTimeout);
	}
}
