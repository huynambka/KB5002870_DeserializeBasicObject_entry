using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B30 RID: 2864
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class SPDiscoveryUtility
	{
		// Token: 0x06007A85 RID: 31365 RVA: 0x00387400 File Offset: 0x00385600
		internal static List<SPSharedServiceApplicationInfo> RetrieveSharedServiceApplicationInfo(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentNullException("url");
			}
			ULS.SendTraceTag(942957433U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Retrieving shared service application information for url: '{0}'", new object[] { url });
			Uri uri = new Uri(url);
			SPLoadBalancedUri sploadBalancedUri = null;
			if (SPLoadBalancedUri.TryCreate(url, out sploadBalancedUri))
			{
				uri = sploadBalancedUri.TopologyServiceUri;
				ULS.SendTraceTag(942957434U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The topology service url is: '{0}'", new object[] { uri.ToString() });
			}
			else
			{
				ULS.SendTraceTag(942957616U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The specified url is not topology service load balanced. Assuming the uri is hardware load balanced for the topology service '{0}'", new object[] { uri.ToString() });
			}
			List<SPSharedServiceApplicationInfo> list = null;
			ReadOnlyCollection<SPSharedServiceApplicationInfo> readOnlyCollection = null;
			try
			{
				readOnlyCollection = SPTopologyWebServiceApplicationProxy.EnumerateSharedServiceApplications(uri, null);
			}
			catch (ActionNotSupportedException)
			{
				ULS.SendTraceTag(942957617U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The specified url is not a topology service url: '{0}'", new object[] { uri.ToString() });
				throw;
			}
			if (sploadBalancedUri != null && sploadBalancedUri.TopologyId != sploadBalancedUri.ApplicationId)
			{
				ULS.SendTraceTag(942957618U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The specified url is an application url. Filtering retrieved results for the specified application");
				list = SPDiscoveryUtility.FilterSharedServiceApplicationInfoResults(readOnlyCollection, sploadBalancedUri);
			}
			else if ((sploadBalancedUri != null && sploadBalancedUri.TopologyId == sploadBalancedUri.ApplicationId) || sploadBalancedUri == null)
			{
				ULS.SendTraceTag(942957619U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The specified url is a topology service url. Not filtering retrieved results");
				list = new List<SPSharedServiceApplicationInfo>(readOnlyCollection);
			}
			return list;
		}

		// Token: 0x06007A86 RID: 31366 RVA: 0x00387570 File Offset: 0x00385770
		internal static Dictionary<IServiceProxyAdministration, List<Type>> GetSupportingProxyTypes(SPSharedServiceApplicationInfo applicationInfo, Guid proxyId, Guid typeId)
		{
			Dictionary<IServiceProxyAdministration, List<Type>> dictionary = new Dictionary<IServiceProxyAdministration, List<Type>>();
			ULS.SendTraceTag(942957620U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Getting supporting proxy types for application '{0}' using proxyId '{1}' and typeId '{2}'", new object[]
			{
				applicationInfo.DisplayName,
				proxyId.ToString(),
				typeId.ToString()
			});
			if (proxyId.Equals(Guid.Empty) && typeId.Equals(Guid.Empty))
			{
				SPServiceProxyCollection spserviceProxyCollection = new SPServiceProxyCollection(SPFarm.Local);
				using (IEnumerator<SPServiceProxy> enumerator = spserviceProxyCollection.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPServiceProxy spserviceProxy = enumerator.Current;
						IServiceProxyAdministration serviceProxyAdministration = spserviceProxy as IServiceProxyAdministration;
						if (serviceProxyAdministration != null)
						{
							List<Type> supportingProxyTypes = applicationInfo.GetSupportingProxyTypes(serviceProxyAdministration);
							if (supportingProxyTypes.Count > 0)
							{
								ULS.SendTraceTag(942957621U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found supporting proxy '{0}' for application '{1}'", new object[]
								{
									((SPServiceProxy)serviceProxyAdministration).DisplayName,
									applicationInfo.DisplayName
								});
								dictionary.Add(serviceProxyAdministration, supportingProxyTypes);
							}
						}
					}
					return dictionary;
				}
			}
			if (!proxyId.Equals(Guid.Empty) && !typeId.Equals(Guid.Empty))
			{
				IServiceProxyAdministration serviceProxyAdministration2 = SPFarm.Local.GetObject(proxyId) as IServiceProxyAdministration;
				if (serviceProxyAdministration2 != null)
				{
					List<Type> list = new List<Type>();
					List<Type> supportingProxyTypes2 = applicationInfo.GetSupportingProxyTypes(serviceProxyAdministration2);
					foreach (Type type in supportingProxyTypes2)
					{
						if (type.GUID == typeId)
						{
							list.Add(type);
							break;
						}
					}
					if (list.Count > 0)
					{
						ULS.SendTraceTag(942957622U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found supporting proxy '{0}' for application '{1}'", new object[]
						{
							((SPServiceProxy)serviceProxyAdministration2).DisplayName,
							applicationInfo.DisplayName
						});
						dictionary.Add(serviceProxyAdministration2, list);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06007A87 RID: 31367 RVA: 0x00387788 File Offset: 0x00385988
		internal static SPServiceApplicationProxy ConnectToRemoteApplication(Uri applicationUri, string applicationName, string proxyName, Guid proxyId, Guid typeId, bool makeDefaultAssociation)
		{
			SPServiceProxy spserviceProxy = SPFarm.Local.GetObject(proxyId) as SPServiceProxy;
			IServiceProxyAdministration serviceProxyAdministration = spserviceProxy as IServiceProxyAdministration;
			if (serviceProxyAdministration == null)
			{
				throw new SPException(SPResource.GetString("InvalidSupportingProxy", new object[0]));
			}
			ULS.SendTraceTag(942957623U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Connecting to application uri '{0}', name '{1}' using proxy '{2}' and application proxy type '{3}'", new object[]
			{
				applicationUri,
				applicationName,
				spserviceProxy.DisplayName,
				typeId.ToString()
			});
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
				throw new SPException(SPResource.GetString("InvalidSupportingProxy", new object[0]));
			}
			if (string.IsNullOrEmpty(proxyName))
			{
				proxyName = SPDiscoveryUtility.GetUniqueConnectionName(spserviceProxy.Id, type, applicationName);
			}
			SPServiceProvisioningContext spserviceProvisioningContext = SPServiceProvisioningContext.EnsureDefault();
			SPServiceApplicationProxy spserviceApplicationProxy = serviceProxyAdministration.CreateProxy(type, proxyName, applicationUri, spserviceProvisioningContext);
			if (null != spserviceApplicationProxy)
			{
				spserviceApplicationProxy.Update();
				if (makeDefaultAssociation)
				{
					ULS.SendTraceTag(942957624U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Adding application proxy '{0}' to the default proxy group", new object[] { spserviceApplicationProxy.DisplayName });
					SPServiceApplicationProxyGroup @default = SPServiceApplicationProxyGroup.Default;
					@default.Add(spserviceApplicationProxy);
					@default.Update();
				}
			}
			else
			{
				ULS.SendTraceTag(1635084341U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ApplicationProxy is null. Could not connect to application uri '{0}', name '{1}' using proxy '{2}' and application proxy type '{3}'", new object[]
				{
					applicationUri,
					applicationName,
					spserviceProxy.DisplayName,
					typeId.ToString()
				});
			}
			return spserviceApplicationProxy;
		}

		// Token: 0x06007A88 RID: 31368 RVA: 0x0038792C File Offset: 0x00385B2C
		internal static string GetQueryString(Dictionary<string, string> queryStringParameters)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (queryStringParameters != null)
			{
				foreach (string text in queryStringParameters.Keys)
				{
					string text2 = queryStringParameters[text];
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append("&");
					}
					stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, "{0}={1}", new object[] { text, text2 }));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06007A89 RID: 31369 RVA: 0x003879D0 File Offset: 0x00385BD0
		private static List<SPSharedServiceApplicationInfo> FilterSharedServiceApplicationInfoResults(ReadOnlyCollection<SPSharedServiceApplicationInfo> sharedApplicationInfoList, SPLoadBalancedUri uri)
		{
			List<SPSharedServiceApplicationInfo> list = new List<SPSharedServiceApplicationInfo>();
			if (sharedApplicationInfoList != null)
			{
				foreach (SPSharedServiceApplicationInfo spsharedServiceApplicationInfo in sharedApplicationInfoList)
				{
					SPLoadBalancedUri sploadBalancedUri;
					if (SPLoadBalancedUri.TryCreate(spsharedServiceApplicationInfo.Uri, out sploadBalancedUri) && uri.ApplicationId.Equals(sploadBalancedUri.ApplicationId))
					{
						list.Add(spsharedServiceApplicationInfo);
					}
				}
			}
			return list;
		}

		// Token: 0x06007A8A RID: 31370 RVA: 0x00387A48 File Offset: 0x00385C48
		private static string GetUniqueConnectionName(Guid proxyId, Type type, string applicationName)
		{
			int num = 50;
			int num2 = 0;
			string text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ConnectionTo", new object[0]), new object[] { applicationName });
			string text2 = text;
			while (null != SPFarm.Local.GetObject(text2, proxyId, type) && num2 < num)
			{
				num2++;
				text2 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					text,
					num2.ToString(CultureInfo.InvariantCulture)
				});
			}
			return text2;
		}
	}
}
