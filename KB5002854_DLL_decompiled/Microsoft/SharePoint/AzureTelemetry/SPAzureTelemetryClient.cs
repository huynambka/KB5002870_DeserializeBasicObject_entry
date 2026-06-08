using System;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.AzureTelemetry;

internal class SPAzureTelemetryClient
{
	private static readonly object s_lock = new object();

	private static bool s_isHopeless;

	private static bool s_isInitialized;

	private static SPAzureTelemetryClient s_azureTelemetryClient;

	public static SPAzureTelemetryClient SharedInstance
	{
		get
		{
			EnsureState();
			return s_azureTelemetryClient;
		}
	}

	public static int CurrentTimestamp => Environment.TickCount;

	protected SPAzureTelemetryClient()
	{
	}

	public virtual void LogHealth1Point(string tenant, string workload, string stage, int latency)
	{
	}

	public static int GetLatency(int startTimestamp)
	{
		return Environment.TickCount - startTimestamp;
	}

	private static bool EnsureState()
	{
		if (!s_isHopeless && !s_isInitialized)
		{
			lock (s_lock)
			{
				if (!s_isInitialized)
				{
					ResetState();
				}
			}
		}
		return s_isInitialized;
	}

	private static void ResetState()
	{
		ClearState();
		try
		{
			Assembly assembly = Assembly.Load("Microsoft.SharePoint.AzureTelemetry.Online");
			Type type = assembly.GetType("Microsoft.SharePoint.AzureTelemetry.SPOnlineAzureTelemetryClient");
			s_azureTelemetryClient = Activator.CreateInstance(type) as SPAzureTelemetryClient;
			s_isHopeless = false;
			s_isInitialized = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6902090u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "[Azure Telemetry Factory] Exception caught while loading the Microsoft.SharePoint.AzureTelemetry assembly. Will be using the dummy implementation. \n'{0}'", ex.ToString());
			ClearState();
		}
	}

	private static void ClearState()
	{
		s_isHopeless = true;
		s_isInitialized = false;
		s_azureTelemetryClient = new SPAzureTelemetryClient();
	}
}
