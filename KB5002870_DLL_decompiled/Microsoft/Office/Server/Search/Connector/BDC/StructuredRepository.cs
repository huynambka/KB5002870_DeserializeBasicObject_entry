using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class StructuredRepository : ILobSystem, IMetadataObject, ILobSystemStruct, IMetadataStruct
{
	internal class StructuredRepositoryProperties : INamedPropertyDictionary, IReadOnlyNamedDictionary<object>, IReadOnlyDictionary<string, object>, IReadOnlyCollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		private Dictionary<string, object> properties;

		private bool isTemplateWebserviceLobSystem;

		public ICollection<string> Keys => properties.Keys;

		public ICollection<object> Values => properties.Values;

		public object this[string key] => properties[key];

		public int Count => properties.Count;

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

		internal StructuredRepositoryProperties(ILobSystem lobSystem, Uri sourceUri)
		{
			Util.EnsureNotNull("lobSystem", lobSystem);
			Util.EnsureNotNull("sourceUri", sourceUri);
			isTemplateWebserviceLobSystem = IsTemplateWebServiceLobSystem(lobSystem);
			properties = new Dictionary<string, object>();
			foreach (KeyValuePair<string, object> item in (IEnumerable<KeyValuePair<string, object>>)((IMetadataObject)lobSystem).GetProperties())
			{
				properties[item.Key] = item.Value;
			}
			if (isTemplateWebserviceLobSystem)
			{
				SearchSSOProvider.SetCredentials(null, null);
				properties["WsdlFetchUrl"] = sourceUri.OriginalString;
				properties["WsdlFetchAuthenticationMode"] = (object)(HttpAuthenticationMode)0;
			}
		}

		internal void SetCredentials(string userName, string passWord)
		{
			if (isTemplateWebserviceLobSystem)
			{
				Util.EnsureNotNullOrEmpty("userName", userName);
				Util.EnsureNotNullOrEmpty("passWord", passWord);
				SearchSSOProvider.SetCredentials(userName, passWord);
				properties["WsdlFetchAuthenticationMode"] = (object)(HttpAuthenticationMode)3;
				properties["WsdlFetchSsoProviderImplementation"] = typeof(SearchSSOProvider).AssemblyQualifiedName;
				properties["WsdlFetchSsoApplicationId"] = "CrawlRule";
			}
		}

		private static bool IsTemplateWebServiceLobSystem(ILobSystem lobSystem)
		{
			INamedPropertyDictionary val = ((IMetadataObject)lobSystem).GetProperties();
			if (((ILobSystemStruct)lobSystem).ConnectionManagerType.FullName.Equals("Microsoft.SharePoint.BusinessData.SystemSpecific.WebService.WebServiceConnectionManager") && !((IReadOnlyDictionary<string, object>)(object)val).ContainsKey("WsdlFetchUrl"))
			{
				return !((IReadOnlyDictionary<string, object>)(object)val).ContainsKey("WebServiceProxyType");
			}
			return false;
		}

		public bool ContainsKey(string key)
		{
			return properties.ContainsKey(key);
		}

		public bool TryGetValue(string key, out object value)
		{
			return properties.TryGetValue(key, out value);
		}

		public bool Contains(KeyValuePair<string, object> item)
		{
			if (properties.ContainsKey(item.Key))
			{
				return properties.ContainsValue(item.Value);
			}
			return false;
		}

		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			foreach (KeyValuePair<string, object> property in properties)
			{
				array[arrayIndex++] = property;
			}
		}

		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return properties.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	internal class StructuredRepositoryInstanceCollection : INamedLobSystemInstanceDictionary, IReadOnlyNamedDictionary<ILobSystemInstance>, IReadOnlyDictionary<string, ILobSystemInstance>, IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>, IEnumerable<KeyValuePair<string, ILobSystemInstance>>, IEnumerable
	{
		private Dictionary<string, ILobSystemInstance> lobSystemInstances;

		private StructuredRepository repository;

		private Uri sourceUri;

		public ICollection<string> Keys
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public ICollection<ILobSystemInstance> Values
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public ILobSystemInstance this[string key]
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public int Count
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public KeyValuePair<string, ILobSystemInstance> this[int index]
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		internal StructuredRepositoryInstanceCollection(StructuredRepository repository, Uri sourceUri)
		{
			Util.EnsureNotNull("repository", repository);
			Util.EnsureNotNull("sourceUri", sourceUri);
			lobSystemInstances = new Dictionary<string, ILobSystemInstance>();
			this.repository = repository;
			this.sourceUri = sourceUri;
		}

		internal StructuredRepositoryInstance Create()
		{
			StructuredRepositoryInstance structuredRepositoryInstance = new StructuredRepositoryInstance((ILobSystem)(object)repository, sourceUri);
			lobSystemInstances[structuredRepositoryInstance.Name] = (ILobSystemInstance)(object)structuredRepositoryInstance;
			return structuredRepositoryInstance;
		}

		public bool ContainsKey(string key)
		{
			throw new NotImplementedException();
		}

		public bool TryGetValue(string key, out ILobSystemInstance value)
		{
			throw new NotImplementedException();
		}

		public bool Contains(KeyValuePair<string, ILobSystemInstance> item)
		{
			throw new NotImplementedException();
		}

		public void CopyTo(KeyValuePair<string, ILobSystemInstance>[] array, int arrayIndex)
		{
			throw new NotImplementedException();
		}

		public IEnumerator<KeyValuePair<string, ILobSystemInstance>> GetEnumerator()
		{
			throw new NotImplementedException();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotImplementedException();
		}
	}

	private ILobSystem lobSystem;

	private StructuredRepositoryProperties properties;

	private StructuredRepositoryInstanceCollection instances;

	private StructuredRepositoryInstance instance;

	internal StructuredRepositoryInstance Instance => instance;

	public Type ConnectionManagerType => ((ILobSystemStruct)lobSystem).ConnectionManagerType;

	public Type SystemUtilityType => ((ILobSystemStruct)lobSystem).SystemUtilityType;

	public SystemType SystemType => ((ILobSystemStruct)lobSystem).SystemType;

	public IMetadataCatalog Catalog => lobSystem.Catalog;

	public long Id => ((IMetadataStruct)lobSystem).Id;

	public bool IsCached => false;

	public string Name => ((IMetadataStruct)lobSystem).Name;

	internal StructuredRepository(ILobSystem lobSystem, Uri sourceUri)
	{
		Util.EnsureNotNull("lobSystem", lobSystem);
		Util.EnsureNotNull("sourceUri", sourceUri);
		this.lobSystem = lobSystem;
		properties = new StructuredRepositoryProperties(lobSystem, sourceUri);
		instances = new StructuredRepositoryInstanceCollection(this, sourceUri);
		instance = instances.Create();
	}

	internal void SetCredentials(string userName, string passWord)
	{
		Util.EnsureNotNullOrEmpty("userName", userName);
		Util.EnsureNotNullOrEmpty("passWord", passWord);
		properties.SetCredentials(userName, passWord);
		instance.SetCredentials(userName, passWord);
	}

	internal void SetCookies(CookieContainer cookies)
	{
		instance.SetCookies(cookies);
	}

	internal void SetCertificates(X509CertificateCollection certificates)
	{
		instance.SetCertificates(certificates);
	}

	public INamespacedDataClassDictionaryDictionary GetDataClasses()
	{
		return lobSystem.GetDataClasses();
	}

	public INamespacedEntityDictionaryDictionary GetEntities()
	{
		return lobSystem.GetEntities();
	}

	public INamedLobSystemInstanceDictionary GetLobSystemInstances()
	{
		return (INamedLobSystemInstanceDictionary)(object)instances;
	}

	public bool ContainsLocalizedDisplayName()
	{
		return ((IMetadataObject)lobSystem).ContainsLocalizedDisplayName();
	}

	public string GetDefaultDisplayName()
	{
		return ((IMetadataObject)lobSystem).GetDefaultDisplayName();
	}

	public string GetLocalizedDisplayName()
	{
		return ((IMetadataObject)lobSystem).GetLocalizedDisplayName();
	}

	public ILocalizedNameDictionary GetLocalizedNames()
	{
		return ((IMetadataObject)lobSystem).GetLocalizedNames();
	}

	public INamedPropertyDictionary GetProperties()
	{
		return (INamedPropertyDictionary)(object)properties;
	}

	internal static IMetadataCatalog LoadCatalog(string filePath)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		FileBackedMetadataCatalog val = new FileBackedMetadataCatalog();
		FileStream fileStream = File.Open(SPUtility.GetVersionedGenericSetupPath(filePath, SPUtility.ContextCompatibilityLevel), FileMode.Open, FileAccess.Read, FileShare.Read);
		val.ImportPackage((Stream)fileStream, new ParseContext(), (PackageContents)15);
		Util.OverrideThrottleRuleToMax((IMetadataCatalog)(object)val);
		return (IMetadataCatalog)(object)val;
	}
}
