using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPDiscoveryUtility
{
	internal static List<SPSharedServiceApplicationInfo> RetrieveSharedServiceApplicationInfo(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		ULS.SendTraceTag(942957433u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Retrieving shared service application information for url: '{0}'", url);
		Uri uri = new Uri(url);
		SPLoadBalancedUri serviceLoadBalancerUri = null;
		if (SPLoadBalancedUri.TryCreate(url, out serviceLoadBalancerUri))
		{
			uri = serviceLoadBalancerUri.TopologyServiceUri;
			ULS.SendTraceTag(942957434u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The topology service url is: '{0}'", uri.ToString());
		}
		else
		{
			ULS.SendTraceTag(942957616u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The specified url is not topology service load balanced. Assuming the uri is hardware load balanced for the topology service '{0}'", uri.ToString());
		}
		List<SPSharedServiceApplicationInfo> result = null;
		ReadOnlyCollection<SPSharedServiceApplicationInfo> readOnlyCollection = null;
		try
		{
			readOnlyCollection = SPTopologyWebServiceApplicationProxy.EnumerateSharedServiceApplications(uri, null);
		}
		catch (ActionNotSupportedException)
		{
			ULS.SendTraceTag(942957617u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The specified url is not a topology service url: '{0}'", uri.ToString());
			throw;
		}
		if (serviceLoadBalancerUri != null && serviceLoadBalancerUri.TopologyId != serviceLoadBalancerUri.ApplicationId)
		{
			ULS.SendTraceTag(942957618u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The specified url is an application url. Filtering retrieved results for the specified application");
			result = FilterSharedServiceApplicationInfoResults(readOnlyCollection, serviceLoadBalancerUri);
		}
		else if ((serviceLoadBalancerUri != null && serviceLoadBalancerUri.TopologyId == serviceLoadBalancerUri.ApplicationId) || serviceLoadBalancerUri == null)
		{
			ULS.SendTraceTag(942957619u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The specified url is a topology service url. Not filtering retrieved results");
			result = new List<SPSharedServiceApplicationInfo>(readOnlyCollection);
		}
		return result;
	}

	internal static Dictionary<IServiceProxyAdministration, List<Type>> GetSupportingProxyTypes(SPSharedServiceApplicationInfo applicationInfo, Guid proxyId, Guid typeId)
	{
		Dictionary<IServiceProxyAdministration, List<Type>> dictionary = new Dictionary<IServiceProxyAdministration, List<Type>>();
		ULS.SendTraceTag(942957620u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Getting supporting proxy types for application '{0}' using proxyId '{1}' and typeId '{2}'", applicationInfo.DisplayName, proxyId.ToString(), typeId.ToString());
		if (proxyId.Equals(Guid.Empty) && typeId.Equals(Guid.Empty))
		{
			SPServiceProxyCollection sPServiceProxyCollection = new SPServiceProxyCollection(SPFarm.Local);
			foreach (SPServiceProxy item in sPServiceProxyCollection)
			{
				if (item is IServiceProxyAdministration serviceProxyAdministration)
				{
					List<Type> supportingProxyTypes = applicationInfo.GetSupportingProxyTypes(serviceProxyAdministration);
					if (supportingProxyTypes.Count > 0)
					{
						ULS.SendTraceTag(942957621u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found supporting proxy '{0}' for application '{1}'", ((SPServiceProxy)serviceProxyAdministration).DisplayName, applicationInfo.DisplayName);
						dictionary.Add(serviceProxyAdministration, supportingProxyTypes);
					}
				}
			}
		}
		else if (!proxyId.Equals(Guid.Empty) && !typeId.Equals(Guid.Empty) && SPFarm.Local.GetObject(proxyId) is IServiceProxyAdministration serviceProxyAdministration2)
		{
			List<Type> list = new List<Type>();
			List<Type> supportingProxyTypes2 = applicationInfo.GetSupportingProxyTypes(serviceProxyAdministration2);
			foreach (Type item2 in supportingProxyTypes2)
			{
				if (item2.GUID == typeId)
				{
					list.Add(item2);
					break;
				}
			}
			if (list.Count > 0)
			{
				ULS.SendTraceTag(942957622u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found supporting proxy '{0}' for application '{1}'", ((SPServiceProxy)serviceProxyAdministration2).DisplayName, applicationInfo.DisplayName);
				dictionary.Add(serviceProxyAdministration2, list);
			}
		}
		return dictionary;
	}

	internal static SPServiceApplicationProxy ConnectToRemoteApplication(Uri applicationUri, string applicationName, string proxyName, Guid proxyId, Guid typeId, bool makeDefaultAssociation)
	{
		SPServiceProxy sPServiceProxy = SPFarm.Local.GetObject(proxyId) as SPServiceProxy;
		if (!(sPServiceProxy is IServiceProxyAdministration serviceProxyAdministration))
		{
			throw new SPException(SPResource.GetString("InvalidSupportingProxy"));
		}
		ULS.SendTraceTag(942957623u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Connecting to application uri '{0}', name '{1}' using proxy '{2}' and application proxy type '{3}'", applicationUri, applicationName, sPServiceProxy.DisplayName, typeId.ToString());
		Type[] proxyTypes = serviceProxyAdministration.GetProxyTypes();
		Type type = null;
		for (int i = 0; i < proxyTypes.Length; i++)
		{
			if (proxyTypes[i].GUID == typeId)
			{
				type = proxyTypes[i];
				break;
			}
		}
		if (null == type)
		{
			throw new SPException(SPResource.GetString("InvalidSupportingProxy"));
		}
		if (string.IsNullOrEmpty(proxyName))
		{
			proxyName = GetUniqueConnectionName(sPServiceProxy.Id, type, applicationName);
		}
		SPServiceProvisioningContext provisioningContext = SPServiceProvisioningContext.EnsureDefault();
		SPServiceApplicationProxy sPServiceApplicationProxy = serviceProxyAdministration.CreateProxy(type, proxyName, applicationUri, provisioningContext);
		if (null != sPServiceApplicationProxy)
		{
			sPServiceApplicationProxy.Update();
			if (makeDefaultAssociation)
			{
				ULS.SendTraceTag(942957624u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Adding application proxy '{0}' to the default proxy group", sPServiceApplicationProxy.DisplayName);
				SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = SPServiceApplicationProxyGroup.Default;
				sPServiceApplicationProxyGroup.Add(sPServiceApplicationProxy);
				sPServiceApplicationProxyGroup.Update();
			}
		}
		else
		{
			ULS.SendTraceTag(1635084341u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ApplicationProxy is null. Could not connect to application uri '{0}', name '{1}' using proxy '{2}' and application proxy type '{3}'", applicationUri, applicationName, sPServiceProxy.DisplayName, typeId.ToString());
		}
		return sPServiceApplicationProxy;
	}

	internal static string GetQueryString(Dictionary<string, string> queryStringParameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (queryStringParameters != null)
		{
			foreach (string key in queryStringParameters.Keys)
			{
				string text = queryStringParameters[key];
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, "{0}={1}", new object[2] { key, text }));
			}
		}
		return stringBuilder.ToString();
	}

	private static List<SPSharedServiceApplicationInfo> FilterSharedServiceApplicationInfoResults(ReadOnlyCollection<SPSharedServiceApplicationInfo> sharedApplicationInfoList, SPLoadBalancedUri uri)
	{
		List<SPSharedServiceApplicationInfo> list = new List<SPSharedServiceApplicationInfo>();
		if (sharedApplicationInfoList != null)
		{
			foreach (SPSharedServiceApplicationInfo sharedApplicationInfo in sharedApplicationInfoList)
			{
				if (SPLoadBalancedUri.TryCreate(sharedApplicationInfo.Uri, out var serviceLoadBalancerUri) && uri.ApplicationId.Equals(serviceLoadBalancerUri.ApplicationId))
				{
					list.Add(sharedApplicationInfo);
				}
			}
		}
		return list;
	}

	private static string GetUniqueConnectionName(Guid proxyId, Type type, string applicationName)
	{
		int num = 50;
		int num2 = 0;
		string text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ConnectionTo"), new object[1] { applicationName });
		string text2 = text;
		while (null != SPFarm.Local.GetObject(text2, proxyId, type) && num2 < num)
		{
			num2++;
			text2 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
			{
				text,
				num2.ToString(CultureInfo.InvariantCulture)
			});
		}
		return text2;
	}
}
