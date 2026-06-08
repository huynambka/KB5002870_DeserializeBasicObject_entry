using System;
using System.Globalization;
using System.Reflection;
using System.Web.Services.Protocols;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

internal class WebServiceConnectionManager : AbstractConnectionManager
{
	private ILobSystemInstance lobSystemInstance;

	private Type dynamicWebServiceProxyType;

	private LoadController loadController;

	public override void Initialize(ILobSystemInstance forLobSystemInstance)
	{
		if (forLobSystemInstance == null)
		{
			throw new ArgumentNullException("forLobSystemInstance");
		}
		base.Initialize(forLobSystemInstance);
		lobSystemInstance = forLobSystemInstance;
		dynamicWebServiceProxyType = GetDynamicProxyType(forLobSystemInstance);
		loadController = LoadController.GetLoadController(forLobSystemInstance) as LoadController;
	}

	public override object GetConnection()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		loadController.IncrementConnectionCounter();
		HttpWebClientProtocol httpWebClientProtocol = null;
		try
		{
			httpWebClientProtocol = (HttpWebClientProtocol)Activator.CreateInstance(dynamicWebServiceProxyType);
		}
		catch (TargetInvocationException ex)
		{
			ULS.SendTraceTag(1651079225u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while instantiating web service proxy Type: {0}", dynamicWebServiceProxyType.AssemblyQualifiedName);
			Exception ex2 = ex;
			int num = 1;
			while (ex2 != null)
			{
				ULS.SendTraceTag(1651079472u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner Exception {0}: {1}", num, ex2.ToString());
				ex2 = ex2.InnerException;
				num++;
			}
			throw ex.InnerException;
		}
		((BdcSoapHttpClientProtocol)httpWebClientProtocol).LobSystemInstance = lobSystemInstance;
		BdcSoapHttpClientProtocol.ExtensionType = typeof(BdcSoapClientProtocolExtension);
		IncrementPool();
		return httpWebClientProtocol;
	}

	public override void CloseConnection(object connection)
	{
		if (!(connection is HttpWebClientProtocol httpWebClientProtocol))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceConnectionManager_cs0"), "connection");
		}
		loadController.DecrementConnectionCounter();
		DecrementPool();
		ULS.SendTraceTag(1651079473u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closed a WebService connection: {0}", httpWebClientProtocol.Url);
	}

	protected virtual Type GetDynamicProxyType(ILobSystemInstance forLobSystemInstance)
	{
		if (forLobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		Type type = null;
		Assembly proxyAssembly = ProxyAssemblyCache.Value.GetProxyAssembly((ILobSystemStruct)(object)forLobSystemInstance.GetLobSystem());
		INamedPropertyDictionary properties = ((IMetadataObject)forLobSystemInstance).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("WebServicePortProxyType"))
		{
			type = WebServiceSystemPropertyParser.GetWebServicePortProxyType(properties, proxyAssembly);
		}
		else
		{
			Type[] types = proxyAssembly.GetTypes();
			foreach (Type type2 in types)
			{
				if (type2.IsSubclassOf(typeof(HttpWebClientProtocol)))
				{
					type = type2;
					break;
				}
			}
		}
		if (type == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WebServiceConnectionManager_NoProxy"), new object[1] { ((IMetadataStruct)forLobSystemInstance.GetLobSystem()).Name }));
		}
		return type;
	}
}
