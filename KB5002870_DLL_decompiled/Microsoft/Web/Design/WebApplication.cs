using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel.Design;
using System.Configuration;
using System.Configuration.Internal;
using System.Web.UI.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

public sealed class WebApplication : IWebApplication, IServiceProvider, IDictionaryService, IDisposable
{
	private IDictionary _applicationDictionary;

	private IFPACWebApplication _fpacWebApplication;

	private UIService _uiService;

	private IWebConfigurationProvider _configurationProvider;

	private Configuration _cachedReadOnlyConfiguration;

	private int _cachedConfigurationChangeStamp;

	private static IDictionary _applicationDictionaryTable;

	private static IInternalConfigConfigurationFactory _configurationFactory;

	internal UIService UIService
	{
		get
		{
			return _uiService;
		}
		set
		{
			_uiService = value;
		}
	}

	private IDictionary ApplicationDictionary
	{
		get
		{
			if (_applicationDictionary == null)
			{
				if (_applicationDictionaryTable == null)
				{
					_applicationDictionaryTable = new HybridDictionary();
				}
				string cacheDirectory = _fpacWebApplication.GetCacheDirectory();
				_applicationDictionary = (IDictionary)_applicationDictionaryTable[cacheDirectory];
				if (_applicationDictionary == null)
				{
					_applicationDictionary = new HybridDictionary();
					_applicationDictionaryTable[cacheDirectory] = _applicationDictionary;
				}
			}
			return _applicationDictionary;
		}
	}

	IProjectItem IWebApplication.RootProjectItem
	{
		get
		{
			try
			{
				IProjectItem result = null;
				IFPACWebProjectItem iFPACWebProjectItem = _fpacWebApplication.RootProjectItem();
				if (iFPACWebProjectItem != null)
				{
					result = new FolderProjectItem(this, iFPACWebProjectItem);
				}
				return result;
			}
			catch
			{
				return null;
			}
		}
	}

	internal static IInternalConfigConfigurationFactory ConfigurationFactory
	{
		get
		{
			if (_configurationFactory == null)
			{
				string typeName = "System.Configuration.Internal.InternalConfigConfigurationFactory, " + typeof(Configuration).Assembly.FullName;
				Type type = Type.GetType(typeName, throwOnError: true);
				_configurationFactory = (IInternalConfigConfigurationFactory)Activator.CreateInstance(type, nonPublic: true);
			}
			return _configurationFactory;
		}
	}

	public WebApplication(IFPACWebApplication fpacWebApplication)
	{
		_fpacWebApplication = fpacWebApplication;
	}

	void IDisposable.Dispose()
	{
		if (_fpacWebApplication != null)
		{
			try
			{
				_fpacWebApplication.Dispose();
			}
			catch (Exception)
			{
			}
		}
		_fpacWebApplication = null;
		if (_applicationDictionary != null)
		{
			_applicationDictionary.Clear();
		}
	}

	internal void CheckTypeForSafeControls(Type controlType)
	{
		if (_fpacWebApplication != null)
		{
			_fpacWebApplication.CheckTypeForSafeControls(controlType);
		}
	}

	internal void SetConfigurationProvider(IWebConfigurationProvider provider)
	{
		_configurationProvider = provider;
	}

	IProjectItem IWebApplication.GetProjectItemFromUrl(string appRelativeUrl)
	{
		try
		{
			IProjectItem result = null;
			if (appRelativeUrl.StartsWith("~/"))
			{
				appRelativeUrl = appRelativeUrl.Substring(2);
			}
			IFPACWebProjectItem projectItemFromUrl = _fpacWebApplication.GetProjectItemFromUrl(appRelativeUrl);
			if (projectItemFromUrl != null)
			{
				result = ((!(projectItemFromUrl is IFPACWebFolderProjectItem)) ? ((ProjectItem)new DocumentProjectItem(this, projectItemFromUrl)) : ((ProjectItem)new FolderProjectItem(this, projectItemFromUrl)));
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	Configuration IWebApplication.OpenWebConfiguration(bool readOnly)
	{
		int webConfigurationChangeStamp = _fpacWebApplication.GetWebConfigurationChangeStamp();
		if (webConfigurationChangeStamp != 0 && webConfigurationChangeStamp != _cachedConfigurationChangeStamp)
		{
			_cachedReadOnlyConfiguration = null;
		}
		if (readOnly && _cachedReadOnlyConfiguration != null)
		{
			return _cachedReadOnlyConfiguration;
		}
		_cachedReadOnlyConfiguration = null;
		_cachedConfigurationChangeStamp = webConfigurationChangeStamp;
		if (_fpacWebApplication.RootProjectItem() == null)
		{
			return null;
		}
		if (_configurationProvider != null)
		{
			Configuration configuration = _configurationProvider.OpenWebConfiguration(readOnly);
			if (readOnly)
			{
				_cachedReadOnlyConfiguration = configuration;
			}
			return configuration;
		}
		try
		{
			Configuration configuration2 = ConfigurationFactory.Create(typeof(WebConfigHost), _fpacWebApplication, readOnly);
			if (readOnly)
			{
				_cachedReadOnlyConfiguration = configuration2;
			}
			return configuration2;
		}
		catch
		{
			return null;
		}
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		if (serviceType == typeof(IDictionaryService))
		{
			return this;
		}
		return null;
	}

	object IDictionaryService.GetKey(object value)
	{
		foreach (DictionaryEntry item in ApplicationDictionary)
		{
			if (item.Value.Equals(value))
			{
				return item.Key;
			}
		}
		return null;
	}

	object IDictionaryService.GetValue(object key)
	{
		return ApplicationDictionary[key];
	}

	void IDictionaryService.SetValue(object key, object value)
	{
		ApplicationDictionary[key] = value;
	}
}
