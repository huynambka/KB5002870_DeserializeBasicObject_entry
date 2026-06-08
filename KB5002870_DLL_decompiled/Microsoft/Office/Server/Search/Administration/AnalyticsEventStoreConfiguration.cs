using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("229CB582-B444-46A0-99D8-7C56A254DF61")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AnalyticsEventStoreConfiguration : SPPersistedObject
{
	internal const int DefaultEventStoreRetention = 14;

	internal static readonly int ToleranceWindow = 15;

	internal static readonly int EntryValidDayWindow = 1;

	internal static readonly int HoursToCreateExtensionFile = 4;

	internal static readonly bool UseLocalStorage = false;

	internal static readonly int DefaultMaxFileSize = 104857600;

	[Persisted]
	private int maxFileSize;

	[Persisted]
	private int eventStoreRetention;

	public int MaxFileSize
	{
		get
		{
			return maxFileSize;
		}
		set
		{
			maxFileSize = value;
		}
	}

	public int RetentionDays
	{
		get
		{
			return eventStoreRetention;
		}
		set
		{
			eventStoreRetention = value;
		}
	}

	public AnalyticsEventStoreConfiguration()
	{
		Initialize();
	}

	public AnalyticsEventStoreConfiguration(SearchServiceApplication parent)
		: base(string.Empty, (SPPersistedObject)(object)parent)
	{
		Initialize();
	}

	private void Initialize()
	{
		maxFileSize = DefaultMaxFileSize;
		eventStoreRetention = 14;
	}

	public static AnalyticsEventStoreConfiguration GetLocal(SearchServiceApplication serviceApplication)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			return null;
		}
		AnalyticsEventStoreConfiguration analyticsEventStoreConfiguration = null;
		try
		{
			analyticsEventStoreConfiguration = ((SPPersistedObject)serviceApplication).GetChild<AnalyticsEventStoreConfiguration>();
			if ((SPPersistedObject)(object)analyticsEventStoreConfiguration == (SPPersistedObject)null)
			{
				analyticsEventStoreConfiguration = new AnalyticsEventStoreConfiguration(serviceApplication);
				((SPPersistedObject)analyticsEventStoreConfiguration).Update(true);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394591u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AnalyticsEventStoreConfigurationManager: Couldn't create the local object. Error: {0}", ex.ToString());
		}
		return analyticsEventStoreConfiguration;
	}
}
