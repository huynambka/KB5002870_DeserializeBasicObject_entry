using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Administration;
using Microsoft.Office.Server.ApplicationRegistry.SharedService;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class BdcSQMLogger
{
	private static class LobSystemInstanceProperties
	{
		internal const string WsdlFetchUrl = "WsdlFetchUrl";

		internal const string WebServiceAuthenticationMode = "WebServiceAuthenticationMode";

		internal const string AuthenticationMode = "AuthenticationMode";

		internal const string WsdlFetchSsoApplicationId = "WsdlFetchSsoApplicationId";

		internal const string WebServiceSsoApplicationId = "WebServiceSsoApplicationId";

		internal const string SsoApplicationId = "SsoApplicationId";

		internal const string WsdlFetchAuthenticationMode = "WsdlFetchAuthenticationMode";

		internal const string WebProxyServerConfiguration = "WebProxyServerConfiguration";

		internal const string RdbConnection = "RdbConnection";

		internal const string DatabaseAccessProvider = "DatabaseAccessProvider";

		internal const string NumberOfConnections = "NumberOfConnections";

		internal const string Version = "Version";
	}

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal static void RegisterDataPoints()
	{
		if (!IsBDCInSKU())
		{
			return;
		}
		int num = 0;
		foreach (SPServiceProxy item in (SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies)
		{
			ApplicationRegistryServiceProxy applicationRegistryServiceProxy = item as ApplicationRegistryServiceProxy;
			if (!((SPPersistedObject)(object)applicationRegistryServiceProxy != (SPPersistedObject)null))
			{
				continue;
			}
			foreach (SPServiceApplicationProxy item2 in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)applicationRegistryServiceProxy).ApplicationProxies)
			{
				HandleSrp(((SPPersistedObject)item2).Name, checked(num++));
			}
		}
	}

	internal static bool IsBDCInSKU()
	{
		return (SPPersistedObject)(object)((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<ApplicationRegistryService>() != (SPPersistedObject)null;
	}

	private static void HandleSrp(string srpName, int srpIndex)
	{
		SqlSessionProvider.Instance().SetSharedResourceProviderToUse(srpName);
		Microsoft.Office.Server.ApplicationRegistry.Administration.ApplicationRegistry instance = Microsoft.Office.Server.ApplicationRegistry.Administration.ApplicationRegistry.Instance;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = GetACECount(instance);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
		checked
		{
			foreach (LobSystem lobSystem in instance.LobSystems)
			{
				num++;
				num5 += GetACECount(lobSystem);
				if (lobSystem.ConnectionManagerTypeName.Equals(typeof(DbConnectionManager).FullName))
				{
					num4++;
					ProcessDatabaseSystem(lobSystem, dictionary, dictionary3);
				}
				else
				{
					num3++;
					ProcessWebserviceSystem(lobSystem, dictionary2);
				}
				foreach (Entity entity in lobSystem.Entities)
				{
					num5 += GetACECount(entity);
					num2++;
				}
			}
			SQM.AddTo2WideStream(SQMDP.DATAID_NUMBEROFSYSTEMS, (uint)srpIndex, (uint)num);
			SQM.AddTo2WideStream(SQMDP.DATAID_NUMBEROFENTITIES, (uint)srpIndex, (uint)num2);
			SQM.AddTo2WideStream(SQMDP.DATAID_NUMBEROFACCESSCONTROLENTRIES, (uint)srpIndex, (uint)num5);
			SQM.AddTo3WideStream(SQMDP.DATAID_NUMBEROFSYSTEMSBYTYPE, (uint)srpIndex, 0u, (uint)num4);
			SQM.AddTo3WideStream(SQMDP.DATAID_NUMBEROFSYSTEMSBYTYPE, (uint)srpIndex, 1u, (uint)num3);
			foreach (int key in dictionary3.Keys)
			{
				SQM.AddTo3WideStream(SQMDP.DATAID_NUMBEROFSYSTEMSTYPEDATABASEBYDBACCESSPROVIDER, (uint)srpIndex, (uint)key, (uint)dictionary3[key]);
			}
			foreach (int key2 in dictionary.Keys)
			{
				SQM.AddTo3WideStream(SQMDP.DATAID_NUMBEROFSYSTEMSTYPEDATABASEBYAUTHENTICATIONMODE, (uint)srpIndex, (uint)key2, (uint)dictionary[key2]);
			}
			foreach (int key3 in dictionary2.Keys)
			{
				SQM.AddTo3WideStream(SQMDP.DATAID_NUMBEROFSYSTEMSTYPEWEBSERVICEBYAUTHENTICATIONMODE, (uint)srpIndex, (uint)key3, (uint)dictionary2[key3]);
			}
		}
	}

	private static int GetACECount(IndividuallySecurableMetadataObject metadataObject)
	{
		int num = 0;
		IAccessControlList accessControlList = metadataObject.GetAccessControlList();
		if (accessControlList != null)
		{
			foreach (IAccessControlEntry item in accessControlList)
			{
				_ = item;
				num = checked(num + 1);
			}
		}
		return num;
	}

	private static void ProcessDatabaseSystem(LobSystem system, Dictionary<int, int> dbSystemsByAuthMode, Dictionary<int, int> dbSystemsByAcessProvider)
	{
		Dictionary<string, object> properties = GetProperties(system);
		checked
		{
			if (properties.ContainsKey("AuthenticationMode"))
			{
				object obj = properties["AuthenticationMode"];
				if (obj is int || obj is DbAuthenticationMode)
				{
					int key = (int)obj;
					if (dbSystemsByAuthMode.ContainsKey(key))
					{
						dbSystemsByAuthMode[key]++;
					}
					else
					{
						dbSystemsByAuthMode[key] = 1;
					}
				}
			}
			if (!properties.ContainsKey("DatabaseAccessProvider"))
			{
				return;
			}
			object obj2 = properties["DatabaseAccessProvider"];
			if (obj2 is int || obj2 is DbAccessProvider)
			{
				int key2 = (int)obj2;
				if (dbSystemsByAcessProvider.ContainsKey(key2))
				{
					dbSystemsByAcessProvider[key2]++;
				}
				else
				{
					dbSystemsByAcessProvider[key2] = 1;
				}
			}
		}
	}

	private static void ProcessWebserviceSystem(LobSystem system, Dictionary<int, int> wsSystemsByAuthMode)
	{
		Dictionary<string, object> properties = GetProperties(system);
		if (!properties.ContainsKey("WebServiceAuthenticationMode"))
		{
			return;
		}
		object obj = properties["WebServiceAuthenticationMode"];
		checked
		{
			if (obj is int || obj is HttpAuthenticationMode)
			{
				int key = (int)obj;
				if (wsSystemsByAuthMode.ContainsKey(key))
				{
					wsSystemsByAuthMode[key]++;
				}
				else
				{
					wsSystemsByAuthMode[key] = 1;
				}
			}
		}
	}

	private static Dictionary<string, object> GetProperties(LobSystem system)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		LobSystemInstance lobSystemInstance = null;
		using (IEnumerator<LobSystemInstance> enumerator = system.LobSystemInstances.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				LobSystemInstance current = enumerator.Current;
				lobSystemInstance = current;
			}
		}
		if (lobSystemInstance != null)
		{
			foreach (Property property in lobSystemInstance.Properties)
			{
				dictionary.Add(property.Name, property.Value);
			}
		}
		return dictionary;
	}
}
