using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class StructuredRepositoryInstance : ILobSystemInstance, IMetadataObject, IMetadataStruct
{
	internal class StructuredRepositoryInstanceProperties : INamedPropertyDictionary, IReadOnlyNamedDictionary<object>, IReadOnlyDictionary<string, object>, IReadOnlyCollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		internal const string WSCONNECTIONMANAGERTYPENAME = "Microsoft.SharePoint.BusinessData.SystemSpecific.WebService.WebServiceConnectionManager";

		internal const string DBCONNECTIONMANAGERTYPENAME = "Microsoft.SharePoint.BusinessData.SystemSpecific.Db.DbConnectionManager";

		private ILobSystem lobSystem;

		private Dictionary<string, object> connectionProperties;

		public ICollection<string> Keys => connectionProperties.Keys;

		public ICollection<object> Values => connectionProperties.Values;

		public object this[string key] => connectionProperties[key];

		public int Count => connectionProperties.Count;

		public KeyValuePair<string, object> this[int index]
		{
			get
			{
				int num = 0;
				using (IEnumerator<KeyValuePair<string, object>> enumerator = GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, object> current = enumerator.Current;
						if (num == index)
						{
							return current;
						}
						num++;
					}
				}
				throw new ArgumentOutOfRangeException("index");
			}
		}

		internal StructuredRepositoryInstanceProperties(ILobSystem lobSystem, Uri sourceUri)
		{
			Util.EnsureNotNull("lobSystem", lobSystem);
			Util.EnsureNotNull("sourceUri", sourceUri);
			SearchSSOProvider.SetCredentials(null, null);
			this.lobSystem = lobSystem;
			connectionProperties = new Dictionary<string, object>();
			if (((ILobSystemStruct)lobSystem).ConnectionManagerType.FullName.Equals("Microsoft.SharePoint.BusinessData.SystemSpecific.WebService.WebServiceConnectionManager"))
			{
				connectionProperties["WebServiceUrlOverride"] = sourceUri.AbsoluteUri;
				connectionProperties["WebServiceAuthenticationMode"] = (object)(HttpAuthenticationMode)0;
			}
			else
			{
				connectionProperties["ConnectionString"] = sourceUri.AbsoluteUri;
				connectionProperties["AuthenticationType"] = AuthType.NTLM;
			}
		}

		internal void SetCredentials(string userName, string passWord)
		{
			Util.EnsureNotNullOrEmpty("userName", userName);
			Util.EnsureNotNullOrEmpty("passWord", passWord);
			SearchSSOProvider.SetCredentials(userName, passWord);
			if (((ILobSystemStruct)lobSystem).ConnectionManagerType.FullName.Equals("Microsoft.SharePoint.BusinessData.SystemSpecific.WebService.WebServiceConnectionManager"))
			{
				connectionProperties["WebServiceAuthenticationMode"] = (object)(HttpAuthenticationMode)3;
				connectionProperties["SsoProviderImplementation"] = typeof(SearchSSOProvider).AssemblyQualifiedName;
				connectionProperties["SsoApplicationId"] = "CrawlRule";
			}
			else
			{
				connectionProperties["AuthenticationType"] = AuthType.Basic;
				connectionProperties["UserName"] = userName;
				connectionProperties["Password"] = passWord;
			}
		}

		internal void SetCookies(CookieContainer cookies)
		{
			Util.EnsureNotNull("cookies", cookies);
			SearchSSOProvider.SetCredentials(null, null);
			connectionProperties["Cookies"] = cookies;
			if (!((ILobSystemStruct)lobSystem).ConnectionManagerType.FullName.Equals("Microsoft.SharePoint.BusinessData.SystemSpecific.WebService.WebServiceConnectionManager"))
			{
				connectionProperties["AuthenticationType"] = AuthType.Cookies;
			}
		}

		internal void SetCertificates(X509CertificateCollection certificates)
		{
			Util.EnsureNotNull("certificates", certificates);
			SearchSSOProvider.SetCredentials(null, null);
			connectionProperties["Certificates"] = certificates;
			if (!((ILobSystemStruct)lobSystem).ConnectionManagerType.FullName.Equals("Microsoft.SharePoint.BusinessData.SystemSpecific.WebService.WebServiceConnectionManager"))
			{
				connectionProperties["AuthenticationType"] = AuthType.Certificates;
			}
		}

		public bool ContainsKey(string key)
		{
			return connectionProperties.ContainsKey(key);
		}

		public bool TryGetValue(string key, out object value)
		{
			return connectionProperties.TryGetValue(key, out value);
		}

		public bool Contains(KeyValuePair<string, object> item)
		{
			if (connectionProperties.ContainsKey(item.Key))
			{
				return connectionProperties.ContainsValue(item.Value);
			}
			return false;
		}

		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			foreach (KeyValuePair<string, object> connectionProperty in connectionProperties)
			{
				array[arrayIndex++] = connectionProperty;
			}
		}

		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return connectionProperties.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private const string LOBSYTEMINSTANCENAME = "SearchInstance";

	private ILobSystem lobSystem;

	private IConnectionManager connectionManager;

	private StructuredRepositoryInstanceProperties properties;

	private object connection;

	private long id;

	public object CurrentConnection => connection;

	public long Id => id;

	public bool IsCached => false;

	public string Name => "SearchInstance";

	internal StructuredRepositoryInstance(ILobSystem lobSystem, Uri sourceUri)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		Util.EnsureNotNull("lobSystem", lobSystem);
		Util.EnsureNotNull("sourceUri", sourceUri);
		this.lobSystem = lobSystem;
		connectionManager = (IConnectionManager)Activator.CreateInstance(((ILobSystemStruct)this.lobSystem).ConnectionManagerType);
		id = DateTime.Now.Ticks;
		properties = new StructuredRepositoryInstanceProperties(lobSystem, sourceUri);
	}

	internal void SetCredentials(string userName, string passWord)
	{
		properties.SetCredentials(userName, passWord);
	}

	internal void SetCookies(CookieContainer cookies)
	{
		properties.SetCookies(cookies);
	}

	internal void SetCertificates(X509CertificateCollection certificates)
	{
		properties.SetCertificates(certificates);
	}

	public void AssociateConnection(object connection)
	{
		this.connection = connection;
	}

	public void CloseConnection()
	{
		if (connection != null)
		{
			connectionManager.CloseConnection(connection);
		}
		connection = null;
	}

	public void DisassociateConnection()
	{
		CloseConnection();
	}

	public void FlushConnections()
	{
		connectionManager.FlushConnections();
		connection = null;
	}

	public INamespacedDataClassDictionaryDictionary GetDataClasses()
	{
		return lobSystem.GetDataClasses();
	}

	public INamespacedEntityDictionaryDictionary GetEntities()
	{
		return lobSystem.GetEntities();
	}

	public ILobSystem GetLobSystem()
	{
		return lobSystem;
	}

	public void OpenConnection()
	{
		if (connection == null)
		{
			connection = connectionManager.GetConnection();
		}
	}

	public bool ContainsLocalizedDisplayName()
	{
		return false;
	}

	public string GetDefaultDisplayName()
	{
		return Name;
	}

	public string GetLocalizedDisplayName()
	{
		throw new NotSupportedException();
	}

	public ILocalizedNameDictionary GetLocalizedNames()
	{
		throw new NotSupportedException();
	}

	public INamedPropertyDictionary GetProperties()
	{
		return (INamedPropertyDictionary)(object)properties;
	}
}
