using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server;

internal sealed class TrustedLocation : ListSettingEntry
{
	internal static class ArgumentNames
	{
		internal const string Location = "Location";

		internal const string LocationType = "LocationType";

		internal const string IncludeChildren = "IncludeChildren";

		internal const string SessionTimeout = "SessionTimeout";

		internal const string ShortSessionTimeout = "ShortSessionTimeout";

		internal const string NewWorkbookSessionTimeout = "NewWorkbookSessionTimeout";

		internal const string MaxRequestDuration = "MaxRequestDuration";

		internal const string MaxWorkbookSize = "MaxWorkbookSize";

		internal const string MaxChartSize = "MaxChartSize";

		internal const string VolatileFunctionCacheLifetime = "VolatileFunctionCacheLifetime";

		internal const string WorkbookCalcMode = "DefaultWorkbookCalcMode";

		internal const string AllowExternalData = "AllowExternalData";

		internal const string WarnOnDataRefresh = "WarnOnDataRefresh";

		internal const string DisplayGranularExtDataErrors = "GranularExtDataErrors";

		internal const string StopOpenOnRefreshFailure = "StopOpenOnRefreshFailure";

		internal const string PeriodicCacheLifetime = "PeriodicCacheLifetime";

		internal const string ManualCacheLifetime = "ManualCacheLifetime";

		internal const string MaxConcurrentRequestsPerSession = "MaxConcurrentRequestsPerSession";

		internal const string AllowUdfs = "AllowUdfs";

		internal const string Description = "Description";

		internal const string MaxSessionMemory = "MaxSessionMemory";
	}

	private class TrustedLocationCacheNode
	{
		private static readonly int LocationTypesCount = Enum.GetValues(typeof(LocationType)).Length;

		private static readonly char[] PathSeparator = new char[1] { '/' };

		private static TrustedLocationCacheNode s_rootTrustedLocationCache;

		private TrustedLocation[] m_trustedLocations;

		private Dictionary<string, TrustedLocationCacheNode> m_childrenNodes;

		internal static void BuildCache(TrustedLocationList trustedLocationList)
		{
			TrustedLocationCacheNode trustedLocationCacheNode = new TrustedLocationCacheNode();
			foreach (TrustedLocation trustedLocation in trustedLocationList)
			{
				string[] array;
				if (trustedLocation.Location == ExcelConstants.SpecialHttp)
				{
					array = new string[1] { Uri.UriSchemeHttp };
				}
				else if (trustedLocation.Location == ExcelConstants.SpecialHttps)
				{
					array = new string[1] { Uri.UriSchemeHttps };
				}
				else
				{
					Uri uri;
					try
					{
						uri = new Uri(trustedLocation.Location);
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(5276673u, UlsInformation.Management, ex2, "This should never happen (taken care by UriSetting.ParseAndValidate)");
						throw;
					}
					array = NormalizeAndGetSegments(uri);
				}
				TrustedLocationCacheNode trustedLocationCacheNode2 = trustedLocationCacheNode;
				string[] array2 = array;
				foreach (string key in array2)
				{
					if (trustedLocationCacheNode2.m_childrenNodes == null)
					{
						trustedLocationCacheNode2.m_childrenNodes = new Dictionary<string, TrustedLocationCacheNode>(StringComparer.InvariantCultureIgnoreCase);
					}
					if (!trustedLocationCacheNode2.m_childrenNodes.TryGetValue(key, out var value))
					{
						value = new TrustedLocationCacheNode();
						trustedLocationCacheNode2.m_childrenNodes.Add(key, value);
					}
					trustedLocationCacheNode2 = value;
				}
				if (trustedLocationCacheNode2.m_trustedLocations == null)
				{
					trustedLocationCacheNode2.m_trustedLocations = new TrustedLocation[LocationTypesCount];
				}
				trustedLocationCacheNode2.m_trustedLocations[(int)trustedLocation.TheLocationType] = trustedLocation;
			}
			s_rootTrustedLocationCache = trustedLocationCacheNode;
		}

		internal static TrustedLocation Find(Uri uri)
		{
			string[] array = NormalizeAndGetSegments(uri);
			TrustedLocationCacheNode value = s_rootTrustedLocationCache;
			TrustedLocation trustedLocation = null;
			for (int i = 0; i < array.Length; i++)
			{
				string key = array[i];
				if (value.m_childrenNodes == null || !value.m_childrenNodes.TryGetValue(key, out value))
				{
					break;
				}
				if (value.m_trustedLocations == null)
				{
					continue;
				}
				for (int j = 0; j < LocationTypesCount; j++)
				{
					TrustedLocation trustedLocation2 = value.m_trustedLocations[j];
					if (trustedLocation2 != null && (trustedLocation2.IncludeChildren || i == array.Length - 2))
					{
						trustedLocation = trustedLocation2;
						break;
					}
				}
			}
			if (trustedLocation == null)
			{
				ULS.SendTraceTag(5276674u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "TrustedLocationCacheNode.Find: Found a uri that does not belong to any defined trusted location: {0}", uri.OriginalString);
			}
			return trustedLocation;
		}

		private static string[] NormalizeAndGetSegments(Uri uri)
		{
			string components = uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
			string[] array = components.Split(PathSeparator, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = new string[array.Length + 2];
			array2[0] = uri.GetComponents(UriComponents.Scheme, UriFormat.Unescaped);
			array2[1] = uri.GetComponents(UriComponents.StrongAuthority, UriFormat.Unescaped);
			Array.Copy(array, 0, array2, 2, array.Length);
			return array2;
		}
	}

	private const int SecondsIn24Hours = 86400;

	private const int SecondsIn24Days = 2073600;

	private const int InfiniteMaxRequestDuration = -1;

	private const int InfiniteSessionTimeout = -1;

	private const int NoShortSessionTimeout = -1;

	private const int NoMaxSessionsPerUser = -1;

	private const int InfiniteVolatileFunctionCacheLifetime = -1;

	private const int NoMaxUnusedObjectAge = -1;

	private const int NoAccessViolationThrottling = 0;

	private const int BytesInMegabytes = 1048576;

	private static TrustedLocationList s_cachedTrustedLocationList;

	private static EcsReaderWriterLock s_readerWriter = new EcsReaderWriterLock();

	[Setting("m_location", SettingAttribute.Group.ExcelServices, "Location")]
	[SettingDefaultValue]
	[SettingKey]
	[SettingUriValidation(SettingUriValidationAttribute.UriScheme.Http | SettingUriValidationAttribute.UriScheme.Https | SettingUriValidationAttribute.UriScheme.Unc, 1, 1024, true)]
	private UriSetting m_location = new UriSetting();

	[Setting("m_locationType", SettingAttribute.Group.ExcelServices, "LocationType")]
	[SettingDefaultValue(LocationType.SharePoint)]
	[SettingSqm]
	private EnumSetting<LocationType> m_locationType = new EnumSetting<LocationType>();

	[Setting("m_includeChildren", SettingAttribute.Group.ExcelServices, "IncludeChildren")]
	[SettingDefaultValue(false)]
	private BooleanSetting m_includeChildren = new BooleanSetting();

	[Setting("m_sessionTimeout", SettingAttribute.Group.ExcelServices, "SessionTimeout")]
	[SettingDefaultValue(450)]
	[SettingIntValidation(-1, 2073600)]
	private IntSetting m_sessionTimeout = new IntSetting();

	[Setting("m_shortSessionTimeout", SettingAttribute.Group.ExcelServices, "ShortSessionTimeout")]
	[SettingDefaultValue(450)]
	[SettingIntValidation(-1, 2073600)]
	private IntSetting m_shortSessionTimeout = new IntSetting();

	[Setting("m_newWorkbookSessionTimeout", SettingAttribute.Group.ExcelServices, "NewWorkbookSessionTimeout")]
	[SettingDefaultValue(1800)]
	[SettingIntValidation(-1, 2073600)]
	private IntSetting m_newWorkbookSessionTimeout = new IntSetting();

	[Setting("m_maxRequestDuration", SettingAttribute.Group.ExcelServices, "MaxRequestDuration")]
	[SettingDefaultValue(300)]
	[SettingIntValidation(1, 2073600, -1)]
	private IntSetting m_maxRequestDuration = new IntSetting();

	[Setting("m_maxSessionMemory", SettingAttribute.Group.ExcelServices, "MaxSessionMemory")]
	[SettingDefaultValue(0)]
	[SettingIntValidation(0, 4095)]
	private IntSetting m_maxSessionMemory = new IntSetting();

	[Setting("m_maxWorkbookSizeMb", SettingAttribute.Group.ExcelServices, "MaxWorkbookSize")]
	[SettingDefaultValue(10)]
	[SettingIntValidation(1, 2000)]
	private IntSetting m_maxWorkbookSizeMb = new IntSetting();

	[Setting("m_maxChartSizeMb", SettingAttribute.Group.ExcelServices, "MaxChartSize")]
	[SettingDefaultValue(1)]
	[SettingIntValidation(1, int.MaxValue)]
	private IntSetting m_maxChartSizeMb = new IntSetting();

	[Setting("m_automaticVolatileFunctionCacheLifetime", SettingAttribute.Group.ExcelServices, "VolatileFunctionCacheLifetime")]
	[SettingDefaultValue(300)]
	[SettingIntValidation(-1, 2073600)]
	private IntSetting m_volatileFunctionCacheLifetime = new IntSetting();

	[Setting("m_defaultWorkbookCalcMode", SettingAttribute.Group.ExcelServices, "WorkbookCalcMode")]
	[SettingDefaultValue(DefaultWorkbookCalcMode.File)]
	private EnumSetting<DefaultWorkbookCalcMode> m_defaultWorkbookCalcMode = new EnumSetting<DefaultWorkbookCalcMode>();

	[Setting("m_allowExternalData", SettingAttribute.Group.ExcelServices, "AllowExternalData")]
	[SettingDefaultValue(AllowExternalData.None)]
	[SettingSqm]
	private EnumSetting<AllowExternalData> m_allowExternalData = new EnumSetting<AllowExternalData>();

	[Setting("m_warnOnDataRefresh", SettingAttribute.Group.ExcelServices, "WarnOnDataRefresh")]
	[SettingDefaultValue(true)]
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_TRUSTEDLOCATION_WARNONDATAREFRESH)]
	private BooleanSetting m_warnOnDataRefresh = new BooleanSetting();

	[Setting("m_granularExtDataErrors", SettingAttribute.Group.ExcelServices, "DisplayGranularExtDataErrors")]
	[SettingDefaultValue(true)]
	private BooleanSetting m_granularExtDataErrors = new BooleanSetting();

	[Setting("m_stopOpenOnRefreshFailure", SettingAttribute.Group.ExcelServices, "StopOpenOnRefreshFailure")]
	[SettingDefaultValue(true)]
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_TRUSTEDLOCATION_ABORTEDOPENONREFRESHFAILURE)]
	private BooleanSetting m_stopOpenOnRefreshFailure = new BooleanSetting();

	[Setting("m_periodicExtDataCacheLifetime", SettingAttribute.Group.ExcelServices, "PeriodicCacheLifetime")]
	[SettingDefaultValue(300)]
	[SettingIntValidation(-1, 2073600)]
	private IntSetting m_periodicExtDataCacheLifetime = new IntSetting();

	[Setting("m_manualExtDataCacheLifetime", SettingAttribute.Group.ExcelServices, "ManualCacheLifetime")]
	[SettingDefaultValue(300)]
	[SettingIntValidation(-1, 2073600)]
	private IntSetting m_manualExtDataCacheLifetime = new IntSetting();

	[Setting("m_maxConcurrentDataRequestsPerSession", SettingAttribute.Group.ExcelServices, "MaxConcurrentRequestsPerSession")]
	[SettingDefaultValue(5)]
	[SettingIntValidation(1, int.MaxValue)]
	private IntSetting m_maxConcurrentDataRequestsPerSession = new IntSetting();

	[Setting("m_allowUdfs", SettingAttribute.Group.ExcelServices, "AllowUdfs")]
	[SettingDefaultValue(false)]
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_TRUSTEDLOCATION_ALLOWUDFS)]
	private BooleanSetting m_allowUdfs = new BooleanSetting();

	[Setting("m_description", SettingAttribute.Group.ExcelServices, "Description")]
	[SettingDefaultValue]
	[SettingStringValidation]
	private StringSetting m_description = new StringSetting();

	internal string Location => m_location.Value;

	internal LocationType TheLocationType => m_locationType.Value;

	internal bool IncludeChildren => m_includeChildren.Value;

	internal int SessionTimeout => m_sessionTimeout.Value;

	internal int ShortSessionTimeout
	{
		get
		{
			if (m_shortSessionTimeout.Value == -1)
			{
				return SessionTimeout;
			}
			return m_shortSessionTimeout.Value;
		}
	}

	internal int NewWorkbookSessionTimeout => m_newWorkbookSessionTimeout.Value;

	internal int MaxRequestDuration => m_maxRequestDuration.Value;

	internal int MaxSessionMemory => m_maxSessionMemory.Value;

	internal int MaxWorkbookSizeMb => m_maxWorkbookSizeMb.Value;

	internal long MaxWorkbookSize => ConvertToBytesFromMBytes(m_maxWorkbookSizeMb);

	internal int MaxChartSizeMb => m_maxChartSizeMb.Value;

	internal long MaxChartSize => ConvertToBytesFromMBytes(m_maxChartSizeMb);

	internal int VolatileFunctionCacheLifetime => m_volatileFunctionCacheLifetime.Value;

	internal DefaultWorkbookCalcMode WorkbookCalcMode => m_defaultWorkbookCalcMode.Value;

	internal AllowExternalData AllowExternalData => m_allowExternalData.Value;

	internal bool WarnOnDataRefresh => m_warnOnDataRefresh.Value;

	internal bool GranularExtDataErrors => m_granularExtDataErrors.Value;

	internal bool StopOpenOnRefreshFailure => m_stopOpenOnRefreshFailure.Value;

	internal int PeriodicExtDataCacheLifetime => m_periodicExtDataCacheLifetime.Value;

	internal int ManualExtDataCacheLifetime => m_manualExtDataCacheLifetime.Value;

	internal int MaxConcurrentDataRequestsPerSession => m_maxConcurrentDataRequestsPerSession.Value;

	internal bool AllowUdfs => m_allowUdfs.Value;

	internal string Description => m_description.Value;

	public TrustedLocation()
		: base(SettingAttribute.Group.ExcelServices)
	{
	}

	internal TrustedLocation(string location, LocationType locationType, bool includeChildren, AllowExternalData allowExternalData, bool allowUdfs, string description)
		: base(SettingAttribute.Group.ExcelServices)
	{
		m_allowUdfs.SetValueDirect(allowUdfs);
		m_locationType.SetValueDirect(locationType);
		m_allowExternalData.SetValueDirect(allowExternalData);
		m_includeChildren.SetValueDirect(includeChildren);
		m_location.SetValueDirect(location);
		m_description.SetValueDirect(description);
	}

	internal static long ConvertToBytesFromMBytes(IntSetting setting)
	{
		try
		{
			return (long)setting.Value * 1048576L;
		}
		catch (OverflowException)
		{
			ULS.SendTraceTag(5276643u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "TrustedLocation.ConvertToBytesFromMBytes: Failed to convert {0} to bytes due to a OverflowException", setting.Id);
			throw;
		}
	}

	internal static TrustedLocation GetTrustedLocation(Uri uri)
	{
		if (!IsSupportedProtocol(uri))
		{
			return null;
		}
		TrustedLocationList trustedLocationList = AccessServicesHost.AdsSettings.EcsSettings.TrustedLocationList;
		using AutoReaderWriterLock autoReaderWriterLock = new AutoReaderWriterLock(s_readerWriter);
		autoReaderWriterLock.AcquireReaderLock(540000);
		if (!object.Equals(s_cachedTrustedLocationList, trustedLocationList))
		{
			autoReaderWriterLock.UpgradeToWriterLock(540000);
			if (!object.Equals(s_cachedTrustedLocationList, trustedLocationList))
			{
				TrustedLocationCacheNode.BuildCache(trustedLocationList);
				s_cachedTrustedLocationList = trustedLocationList;
			}
		}
		return TrustedLocationCacheNode.Find(uri);
	}

	internal override void Validate()
	{
		if (TheLocationType == LocationType.SharePoint || TheLocationType == LocationType.Http)
		{
			if (!(Location == ExcelConstants.SpecialHttp) && !(Location == ExcelConstants.SpecialHttps))
			{
				Uri uri = new Uri(Location);
				if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
				{
					throw new SettingException(AccessServerMessageId.SettingValidationFailed, uri.ToString());
				}
			}
		}
		else if (TheLocationType == LocationType.Unc)
		{
			Uri uri2 = new Uri(Location);
			if (!uri2.IsUnc)
			{
				throw new SettingException(AccessServerMessageId.SettingValidationFailed, uri2.ToString());
			}
		}
	}

	private static bool IsSupportedProtocol(Uri uri)
	{
		if (!uri.IsUnc && !(uri.Scheme == Uri.UriSchemeHttp))
		{
			return uri.Scheme == Uri.UriSchemeHttps;
		}
		return true;
	}
}
