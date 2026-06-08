using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Web.Hosting;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConnectedServices.Identity;

public static class IdentityEnvironment
{
	private static Lazy<IUserAdapter> _userAdapter;

	private static Lazy<ICompactTokenAuthAdapter> _compactTokenAuthAdapter;

	private static Lazy<IDelegateTokenAuthAdapter> _delegateTokenAuthAdapter;

	public static IUserAdapter UserAdapter => _userAdapter.Value;

	public static ICompactTokenAuthAdapter CompactTokenAuthAdapter => _compactTokenAuthAdapter.Value;

	public static IDelegateTokenAuthAdapter DelegateTokenAuthAdapter => _delegateTokenAuthAdapter.Value;

	private static void LoadLazyLoaders(bool readAppConfigOnly)
	{
		AdapterLoadInformation<IUserAdapter> adapterLoadInformation = new AdapterLoadInformation<IUserAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "UserAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = IdentityEnvironmentSettings.GetDefaultTypeName("IUserAdapter"),
			AllowNonPublicConstructorToMatch = IdentityEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IUserAdapter")
		};
		_userAdapter = adapterLoadInformation.BuildInstance();
		AdapterLoadInformation<ICompactTokenAuthAdapter> adapterLoadInformation2 = new AdapterLoadInformation<ICompactTokenAuthAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "CompactTokenAuthAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = IdentityEnvironmentSettings.GetDefaultTypeName("ICompactTokenAuthAdapter"),
			AllowNonPublicConstructorToMatch = IdentityEnvironmentSettings.GetAllowNonPublicConstructorToMatch("ICompactTokenAuthAdapter")
		};
		_compactTokenAuthAdapter = adapterLoadInformation2.BuildInstance();
		AdapterLoadInformation<IDelegateTokenAuthAdapter> adapterLoadInformation3 = new AdapterLoadInformation<IDelegateTokenAuthAdapter>
		{
			IsBasic = false,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = "DelegateTokenAuthAdapterAssemblyQualifiedTypeName",
			DefaultTypeName = IdentityEnvironmentSettings.GetDefaultTypeName("IDelegateTokenAuthAdapter"),
			AllowNonPublicConstructorToMatch = IdentityEnvironmentSettings.GetAllowNonPublicConstructorToMatch("IDelegateTokenAuthAdapter")
		};
		_delegateTokenAuthAdapter = adapterLoadInformation3.BuildInstance();
	}

	static IdentityEnvironment()
	{
		LoadLazyLoaders(readAppConfigOnly: false);
		IdentityEnvironmentSettings.IdentityEnvironmentInitialized = true;
	}

	public static void LoadAdapters(Func<bool> isLoaded, IEnumerable<AdapterLoadInformation> adapterLoadInformations, Action loadedCallback)
	{
		if (isLoaded == null)
		{
			throw new ArgumentNullException("isLoaded");
		}
		if (isLoaded())
		{
			throw new InvalidOperationException("You cannot initialize the IdentityEnvironment more than once!");
		}
		try
		{
			LoadAdapters(adapterLoadInformations, readAppConfigOnly: false);
		}
		catch (Exception e)
		{
			ReportAdapterLoadFailure(e);
			throw;
		}
		loadedCallback?.Invoke();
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
		Type type = Type.GetType(text, throwOnError: true, ignoreCase: false);
		return Activator.CreateInstance(type, adapterInfo.AllowNonPublicConstructorToMatch);
	}

	public static void LoadAdaptersForDevTests()
	{
		LoadLazyLoaders(readAppConfigOnly: true);
	}
}
