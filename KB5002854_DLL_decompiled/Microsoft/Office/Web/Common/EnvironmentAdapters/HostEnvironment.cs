using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using Microsoft.Office.Ofc.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.EnvironmentAdapters.FileDownload;
using Microsoft.Office.Web.Common.EnvironmentAdapters.WebClientS2SAuthentication;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class HostEnvironment
{
	private static Lazy<ICacheStorage> _cacheStorage;

	private static Lazy<IMainStorage> _mainStorage;

	private static Lazy<IPublishAdapter> _publishAdapter;

	private static Lazy<IImagingAdapter> _imagingAdapter;

	private static Lazy<ICellStorageAdapter> _cellStorage;

	private static Lazy<ICoauthAdapter> _coauth;

	private static Lazy<IFileUploadAdapter> _fileUploadAdapter;

	private static Lazy<IHostFileDownloadAdapter> _fileDownloadAdpter;

	private static Lazy<IHealthCheckAdapter> _healthCheckAdapter;

	private static Lazy<IUserAuthInfoAdapter> _userAuthInfoAdapter;

	private static Lazy<IStaticContentAdapter> _staticContentAdapter;

	private static Lazy<IWebClientAuthenticationAdapter> _webClientAuthenticationAdapter;

	public static ICacheStorage CacheStorage => _cacheStorage.Value;

	public static IMainStorage MainStorage => _mainStorage.Value;

	public static IPublishAdapter PublishAdapter => _publishAdapter.Value;

	internal static IImagingAdapter ImagingAdapter => _imagingAdapter.Value;

	public static ICellStorageAdapter CellStorageAdapter => _cellStorage.Value;

	public static ICoauthAdapter CoauthAdapter => _coauth.Value;

	public static IFileUploadAdapter FileUploadAdapter => _fileUploadAdapter.Value;

	public static IHostFileDownloadAdapter FileDownloadAdapter => _fileDownloadAdpter.Value;

	public static IHealthCheckAdapter HealthCheckAdapter => _healthCheckAdapter.Value;

	public static IUserAuthInfoAdapter UserAuthInfoAdapter => _userAuthInfoAdapter.Value;

	public static IStaticContentAdapter StaticContentAdapter => _staticContentAdapter.Value;

	public static IWebClientAuthenticationAdapter WebClientAuthenticationAdapter => _webClientAuthenticationAdapter.Value;

	private static void LoadLazyLoaders(bool readAppConfigOnly)
	{
		AdapterLoadInformation<ICacheStorage> adapterLoadInformation = new AdapterLoadInformation<ICacheStorage>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "CacheStorageAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("ICacheStorage"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("ICacheStorage")
		};
		_cacheStorage = adapterLoadInformation.BuildInstance();
		AdapterLoadInformation<IMainStorage> adapterLoadInformation2 = new AdapterLoadInformation<IMainStorage>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "MainStorageAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("IMainStorage"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IMainStorage")
		};
		_mainStorage = adapterLoadInformation2.BuildInstance();
		AdapterLoadInformation<IPublishAdapter> adapterLoadInformation3 = new AdapterLoadInformation<IPublishAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "PublishAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("IPublishAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IPublishAdapter")
		};
		_publishAdapter = adapterLoadInformation3.BuildInstance();
		AdapterLoadInformation<IImagingAdapter> adapterLoadInformation4 = new AdapterLoadInformation<IImagingAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "ImagingAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("IImagingAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IImagingAdapter")
		};
		_imagingAdapter = adapterLoadInformation4.BuildInstance();
		AdapterLoadInformation<ICoauthAdapter> adapterLoadInformation5 = new AdapterLoadInformation<ICoauthAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "CoauthAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("ICoauthAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("ICoauthAdapter")
		};
		_coauth = adapterLoadInformation5.BuildInstance();
		AdapterLoadInformation<ICellStorageAdapter> adapterLoadInformation6 = new AdapterLoadInformation<ICellStorageAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "CellStorageAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("ICellStorageAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("ICellStorageAdapter")
		};
		_cellStorage = adapterLoadInformation6.BuildInstance();
		AdapterLoadInformation<IFileUploadAdapter> adapterLoadInformation7 = new AdapterLoadInformation<IFileUploadAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "FileUploadAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("IFileUploadAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IFileUploadAdapter")
		};
		_fileUploadAdapter = adapterLoadInformation7.BuildInstance();
		AdapterLoadInformation<IHostFileDownloadAdapter> adapterLoadInformation8 = new AdapterLoadInformation<IHostFileDownloadAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "FileDownloadAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("IHostFileDownloadAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IHostFileDownloadAdapter")
		};
		_fileDownloadAdpter = adapterLoadInformation8.BuildInstance();
		AdapterLoadInformation<IHealthCheckAdapter> adapterLoadInformation9 = new AdapterLoadInformation<IHealthCheckAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "HealthCheckAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("IHealthCheckAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IHealthCheckAdapter")
		};
		_healthCheckAdapter = adapterLoadInformation9.BuildInstance();
		AdapterLoadInformation<IUserAuthInfoAdapter> adapterLoadInformation10 = new AdapterLoadInformation<IUserAuthInfoAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "UserAuthInfoAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("IUserAuthInfoAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IUserAuthInfoAdapter")
		};
		_userAuthInfoAdapter = adapterLoadInformation10.BuildInstance();
		AdapterLoadInformation<IStaticContentAdapter> adapterLoadInformation11 = new AdapterLoadInformation<IStaticContentAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "StaticContentAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("IStaticContentAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IStaticContentAdapter")
		};
		_staticContentAdapter = adapterLoadInformation11.BuildInstance();
		AdapterLoadInformation<IWebClientAuthenticationAdapter> adapterLoadInformation12 = new AdapterLoadInformation<IWebClientAuthenticationAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "WebClientAuthenticationAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName("IWebClientAuthenticationAdapter"),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IWebClientAuthenticationAdapter")
		};
		_webClientAuthenticationAdapter = adapterLoadInformation12.BuildInstance();
	}

	static HostEnvironment()
	{
		LoadLazyLoaders(readAppConfigOnly: false);
		OfcLog.TraceHandler = (ITraceHandler)(object)new OfcLogHandler();
		HostEnvironmentSettings.HostEnvironmentInitialized = true;
	}

	public static void LoadAdapters(Func<bool> isLoaded, IEnumerable<AdapterLoadInformation> adapterLoadInformations, Action loadedCallback)
	{
		if (isLoaded())
		{
			throw new InvalidOperationException("You cannot initialize the HostEnvironment more than once!");
		}
		IEnumerable<AdapterLoadInformation> adaptersToLoad = ((!HostEnvironmentSettings.LoadOnlyBasicAdaptersFromSettings) ? adapterLoadInformations : adapterLoadInformations.Where((AdapterLoadInformation adapterInfo) => adapterInfo.IsBasic));
		try
		{
			LoadAdapters(adaptersToLoad, readAppConfigOnly: false);
		}
		catch (Exception e)
		{
			ReportAdapterLoadFailure(e);
			throw;
		}
		loadedCallback();
	}

	private static void ReportAdapterLoadFailure(Exception e)
	{
		_ = e.InnerException;
		if (HostingEnvironment.IsHosted)
		{
			HttpRuntime.UnloadAppDomain();
		}
	}

	private static void LoadAdapters(IEnumerable<AdapterLoadInformation> adaptersToLoad, bool readAppConfigOnly)
	{
		foreach (AdapterLoadInformation item in adaptersToLoad)
		{
			object obj = LoadAdapterInstance(item, readAppConfigOnly);
			item.ClassFieldSetter(obj);
		}
	}

	private static object LoadAdapterInstance(AdapterLoadInformation adapterInfo, bool readAppConfigOnly)
	{
		string text = ConfigurationManager.AppSettings[adapterInfo.AppConfigSettingName];
		if (string.IsNullOrEmpty(text) && !readAppConfigOnly)
		{
			text = adapterInfo.DefaultTypeName;
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return Activator.CreateInstance(Type.GetType(text, throwOnError: true, ignoreCase: false), adapterInfo.AllowNonPublicConstructorToMatch);
	}

	public static void LoadAdaptersForDevTests()
	{
		LoadLazyLoaders(readAppConfigOnly: true);
	}

	internal static void ForceReloadAdaptersFromAppConfigForUnitTests()
	{
		LoadLazyLoaders(readAppConfigOnly: true);
	}
}
