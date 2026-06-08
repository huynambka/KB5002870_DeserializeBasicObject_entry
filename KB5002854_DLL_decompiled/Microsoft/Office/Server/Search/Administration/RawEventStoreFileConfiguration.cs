using System;
using System.Collections.Generic;
using System.Web.Hosting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class RawEventStoreFileConfiguration
{
	private sealed class AppDomainUnloadListener : IRegisteredObject
	{
		public AppDomainUnloadListener()
		{
			HostingEnvironment.RegisterObject(this);
		}

		public void Stop(bool immediate)
		{
			try
			{
				lock (s_eventStoreFileConfigs)
				{
					ULS.SendTraceTag(1585693u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Flushing event store for shutdown.");
					foreach (RawEventStoreFileConfiguration value in s_eventStoreFileConfigs.Values)
					{
						value.Reset(shutDown: true, immediate);
					}
					s_eventStoreFileConfigs.Clear();
					ULS.SendTraceTag(1585694u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Flushed event store for shutdown.");
				}
			}
			finally
			{
				HostingEnvironment.UnregisterObject(this);
			}
		}
	}

	internal const string CloseFileTimerName = "CloseFileTimer";

	internal const int CloseFileTimerStart = 900000;

	internal const int CloseFileTimerBetween = 3600000;

	private static readonly Dictionary<string, RawEventStoreFileConfiguration> s_eventStoreFileConfigs = new Dictionary<string, RawEventStoreFileConfiguration>();

	private static AnalyticsTimer s_closeFilesTimer;

	private static AppDomainUnloadListener s_unloadListener;

	private readonly SearchServiceApplication m_serviceApplication;

	private readonly AnalyticsEventStoreConfiguration m_confManager;

	private readonly RawEventStoreLocationCollection m_locationCollection;

	private IDictionary<string, RawEventStoreFile> m_fileCollection;

	internal AnalyticsEventStoreConfiguration ConfigurationManager => m_confManager;

	internal RawEventStoreLocationCollection LocationCollection => m_locationCollection;

	internal SearchServiceApplication SearchServiceApplication => m_serviceApplication;

	internal RawEventStoreFileConfiguration(SearchServiceApplication serviceApplication)
	{
		m_serviceApplication = serviceApplication;
		m_confManager = AnalyticsEventStoreConfiguration.GetLocal(m_serviceApplication);
		m_fileCollection = new Dictionary<string, RawEventStoreFile>();
		m_locationCollection = RawEventStoreLocationCollection.GetLocal(m_serviceApplication);
	}

	internal static RawEventStoreFileConfiguration GetLocal(SearchServiceApplication serviceApplication)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		RawEventStoreFileConfiguration value = null;
		lock (s_eventStoreFileConfigs)
		{
			if (!s_eventStoreFileConfigs.TryGetValue(serviceApplication.ApplicationName, out value))
			{
				value = new RawEventStoreFileConfiguration(serviceApplication);
				s_eventStoreFileConfigs.Add(serviceApplication.ApplicationName, value);
			}
			if (s_closeFilesTimer == null)
			{
				s_closeFilesTimer = new AnalyticsTimer("CloseFileTimer", ResetPeriodically);
				s_closeFilesTimer.SetTimer(900000, 3600000);
			}
			if (s_unloadListener == null)
			{
				s_unloadListener = new AppDomainUnloadListener();
			}
		}
		return value;
	}

	private static void ResetPeriodically(object o)
	{
		List<RawEventStoreFileConfiguration> list;
		lock (s_eventStoreFileConfigs)
		{
			list = new List<RawEventStoreFileConfiguration>(s_eventStoreFileConfigs.Values);
		}
		foreach (RawEventStoreFileConfiguration item in list)
		{
			if (item.Reset(shutDown: false, immediate: false))
			{
				ULS.SendTraceTag(1394592u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "Event store file collection successfully reset.");
			}
			else
			{
				ULS.SendTraceTag(1394593u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Event store file collection reset; however, no valid locations were found.");
			}
		}
	}

	internal static bool FileShouldBeClosed(DateTime fileTime)
	{
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan timeSpan = utcNow - fileTime;
		int num = (int)Math.Floor(timeSpan.TotalHours);
		int minutes = timeSpan.Minutes;
		if (num <= 1)
		{
			if (num == 1)
			{
				return minutes >= AnalyticsEventStoreConfiguration.ToleranceWindow;
			}
			return false;
		}
		return true;
	}

	private bool Reset(bool shutDown, bool immediate)
	{
		lock (m_fileCollection)
		{
			Dictionary<string, RawEventStoreFile> dictionary = new Dictionary<string, RawEventStoreFile>();
			foreach (KeyValuePair<string, RawEventStoreFile> item in m_fileCollection)
			{
				RawEventStoreFile value = item.Value;
				if (shutDown || FileShouldBeClosed(value.TimeOpened))
				{
					if (immediate)
					{
						value.CloseFile(immediate);
					}
					value.Dispose();
				}
				else
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
			m_fileCollection = dictionary;
		}
		if (shutDown)
		{
			return false;
		}
		return LocationCollection.ResetLocations();
	}

	internal RawEventStoreFile GetFile(string fileKey, int eventTypeId, DateTime fileTime, bool isExtensionFile)
	{
		RawEventStoreFile value;
		lock (m_fileCollection)
		{
			if (!m_fileCollection.TryGetValue(fileKey, out value))
			{
				int maxFileSize = m_confManager.MaxFileSize;
				value = new RawEventStoreFile(eventTypeId, isExtensionFile, fileTime, maxFileSize);
				m_fileCollection.Add(fileKey, value);
			}
		}
		return value;
	}
}
