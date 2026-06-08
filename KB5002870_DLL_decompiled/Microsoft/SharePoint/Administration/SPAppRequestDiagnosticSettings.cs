using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration;

public sealed class SPAppRequestDiagnosticSettings : SPPersistedObject
{
	private const string objectName = "SPAppRequestDiagnosticSettings";

	[Persisted]
	private bool m_ExcludeAnonymousFailuresInTraceCache = true;

	[Persisted]
	private int m_traceCacheSampleNumber = 1000;

	public bool ExcludeAnonymousFailuresInTraceCache
	{
		get
		{
			return m_ExcludeAnonymousFailuresInTraceCache;
		}
		set
		{
			m_ExcludeAnonymousFailuresInTraceCache = value;
		}
	}

	public int TraceCacheSampleNumber
	{
		get
		{
			return m_traceCacheSampleNumber;
		}
		set
		{
			m_traceCacheSampleNumber = value;
		}
	}

	public static SPAppRequestDiagnosticSettings Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject"));
			}
			SPAppRequestDiagnosticSettings sPAppRequestDiagnosticSettings = (SPAppRequestDiagnosticSettings)local.GetObject("SPAppRequestDiagnosticSettings", SPWebService.ContentService.Id, typeof(SPAppRequestDiagnosticSettings));
			if (sPAppRequestDiagnosticSettings == null)
			{
				sPAppRequestDiagnosticSettings = new SPAppRequestDiagnosticSettings(SPWebService.ContentService);
			}
			return sPAppRequestDiagnosticSettings;
		}
	}

	public SPAppRequestDiagnosticSettings()
	{
	}

	private SPAppRequestDiagnosticSettings(SPPersistedObject parent)
		: base("SPAppRequestDiagnosticSettings", parent)
	{
	}
}
