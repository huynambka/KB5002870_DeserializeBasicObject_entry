using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LocationConfigurationCollection : ICollection<LocationConfiguration>, IEnumerable<LocationConfiguration>, IEnumerable
{
	private IDictionary<string, LocationConfiguration> _ConfigurationDictionary;

	private IDictionary<string, StringCollection> _DisplayNameToInternalNameDictionary;

	private SearchServiceApplication _SearchApp;

	private FederationDatabase _FederationDatabase;

	private SearchServiceApplicationProxy _SearchAdmin;

	private long _LastUpdate;

	private WebProxy _crawlProxy;

	private bool _useCrawlProxy = true;

	public WebProxy CrawlProxy
	{
		get
		{
			if (!UseCrawlProxy)
			{
				return null;
			}
			return _crawlProxy;
		}
	}

	internal bool UseCrawlProxy => _useCrawlProxy;

	public string ProxyUrl
	{
		get
		{
			if (UseCrawlProxy && CrawlProxy != null)
			{
				return CrawlProxy.ToString();
			}
			return null;
		}
	}

	public int Count => _ConfigurationDictionary.Count;

	internal long LastUpdate => _LastUpdate;

	private bool AccessingRemoteFarm => (SPPersistedObject)(object)_SearchAdmin != (SPPersistedObject)null;

	public bool IsReadOnly
	{
		get
		{
			try
			{
				if ((SPPersistedObject)(object)_SearchApp == (SPPersistedObject)null)
				{
					return true;
				}
				UserVerification.ThrowIfNotSearchAdmin(_SearchApp);
			}
			catch (UnauthorizedAccessException)
			{
				return true;
			}
			return false;
		}
	}

	internal LocationConfigurationCollection(SearchServiceApplication searchApp)
	{
		_SearchApp = searchApp;
		_FederationDatabase = new FederationDatabase(searchApp);
		Init();
	}

	internal LocationConfigurationCollection(SearchServiceApplicationProxy searchAdmin)
	{
		_SearchAdmin = searchAdmin;
		Init();
	}

	private void Init()
	{
		AuthenticationManager.Register(new FormsAuth());
		AuthenticationManager.Register(new CookieAuth());
		_ConfigurationDictionary = new Dictionary<string, LocationConfiguration>();
		_DisplayNameToInternalNameDictionary = new Dictionary<string, StringCollection>();
		PopulateCollection();
	}

	public bool Contains(string name)
	{
		if (!_ConfigurationDictionary.ContainsKey(name))
		{
			return _DisplayNameToInternalNameDictionary.ContainsKey(name);
		}
		return true;
	}

	public bool TryGetLocationConfigurationByInternalName(string internalName, out LocationConfiguration configuration)
	{
		return _ConfigurationDictionary.TryGetValue(internalName, out configuration);
	}

	public bool TryGetLocationConfigurationByName(string name, out LocationConfiguration configuration)
	{
		configuration = null;
		if (_DisplayNameToInternalNameDictionary.TryGetValue(name, out var value) && value != null && value.Count > 0)
		{
			return TryGetLocationConfigurationByInternalName(value[0], out configuration);
		}
		return false;
	}

	public bool Remove(string name)
	{
		if (TryGetLocationConfigurationByInternalName(name, out var configuration))
		{
			return Remove(configuration);
		}
		if (TryGetLocationConfigurationByName(name, out configuration))
		{
			return Remove(configuration);
		}
		return false;
	}

	public void Add(LocationConfiguration configuration)
	{
		AddInternal(configuration, addToDatabase: true);
		ULS.SendMappedEventTag(1718052151u, ULSEvent.eventAdminAudit_FederatedLocationAdded, configuration.InternalName, SearchApi.GetCurrentUserForAudit());
	}

	internal void AddInternal(LocationConfiguration configuration)
	{
		configuration.SearchApplication = _SearchApp;
		configuration.SearchAdmin = _SearchAdmin;
		if (_ConfigurationDictionary.Keys.Contains(configuration._InternalName))
		{
			throw new DuplicateLocationException();
		}
		if (configuration._AuthInfo != null)
		{
			configuration._AuthInfo.SearchApplication = _SearchApp;
		}
		configuration.AddLocationConfigurationOOB();
		_ConfigurationDictionary.Add(configuration._InternalName, configuration);
		UpdateDisplayNameToInternalNameMappingTable(configuration._Name, configuration.InternalName, isRemove: false);
		ULS.SendMappedEventTag(1683683u, ULSEvent.eventAdminAudit_FederatedLocationAdded, configuration.InternalName, SearchApi.GetCurrentUserForAudit());
	}

	private void AddInternal(LocationConfiguration configuration, bool addToDatabase)
	{
		configuration.SearchApplication = _SearchApp;
		configuration.SearchAdmin = _SearchAdmin;
		if (_ConfigurationDictionary.Keys.Contains(configuration._InternalName))
		{
			throw new DuplicateLocationException();
		}
		if (configuration._AuthInfo != null)
		{
			configuration._AuthInfo.SearchApplication = _SearchApp;
		}
		if (addToDatabase)
		{
			configuration.WriteToSQL(NewLocation: true);
		}
		_ConfigurationDictionary.Add(configuration._InternalName, configuration);
		UpdateDisplayNameToInternalNameMappingTable(configuration._Name, configuration.InternalName, isRemove: false);
	}

	private void UpdateDisplayNameToInternalNameMappingTable(string name, string internalName, bool isRemove)
	{
		if (!_DisplayNameToInternalNameDictionary.TryGetValue(name, out var value))
		{
			value = new StringCollection();
		}
		if (!isRemove && !value.Contains(internalName))
		{
			value.Add(internalName);
		}
		else if (isRemove && value.Contains(internalName))
		{
			value.Remove(internalName);
		}
		_DisplayNameToInternalNameDictionary[name] = value;
	}

	private void PopulateCollection()
	{
		LocationConfiguration[] locationConfigurations;
		long lastUpdate;
		bool useCrawlProxy;
		if (AccessingRemoteFarm)
		{
			locationConfigurations = _SearchAdmin.GetLocationConfigurations(out lastUpdate, out useCrawlProxy);
			SearchProxyInfo proxyInfo = _SearchAdmin.GetProxyInfo();
			_useCrawlProxy = proxyInfo.UseCrawlProxyForFederation;
			_crawlProxy = proxyInfo.CrawlProxy;
		}
		else
		{
			locationConfigurations = _FederationDatabase.GetLocationConfigurations(out lastUpdate, out useCrawlProxy);
			_useCrawlProxy = _SearchApp.SearchService.UseCrawlProxyForFederation;
			_crawlProxy = _SearchApp.SearchService.WebProxy;
		}
		_LastUpdate = lastUpdate;
		LocationConfiguration[] array = locationConfigurations;
		foreach (LocationConfiguration configuration in array)
		{
			AddInternal(configuration, addToDatabase: false);
		}
	}

	public void Clear()
	{
		foreach (LocationConfiguration value in _ConfigurationDictionary.Values)
		{
			value.RemoveFromSql();
		}
		_ConfigurationDictionary.Clear();
		_DisplayNameToInternalNameDictionary.Clear();
	}

	public bool Contains(LocationConfiguration item)
	{
		return _ConfigurationDictionary.Values.Contains(item);
	}

	public void CopyTo(LocationConfiguration[] array, int arrayIndex)
	{
		_ConfigurationDictionary.Values.CopyTo(array, arrayIndex);
	}

	public bool Remove(LocationConfiguration item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		string name = item.Name;
		string internalName = item.InternalName;
		bool flag = false;
		if (item.RemoveFromSql())
		{
			UpdateDisplayNameToInternalNameMappingTable(name, internalName, isRemove: true);
			bool flag2 = _ConfigurationDictionary.Remove(internalName);
			if (flag2)
			{
				ULS.SendMappedEventTag(1718052152u, ULSEvent.eventAdminAudit_FederatedLocationRemoved, item.InternalName, SearchApi.GetCurrentUserForAudit());
			}
			return flag2;
		}
		return false;
	}

	public IEnumerator<LocationConfiguration> GetEnumerator()
	{
		return _ConfigurationDictionary.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _ConfigurationDictionary.Values.GetEnumerator();
	}
}
