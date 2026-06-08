using System;
using System.Globalization;
using System.Reflection;
using System.Web.Services.Protocols;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037C0 RID: 14272
	internal class WebServiceConnectionManager : AbstractConnectionManager
	{
		// Token: 0x060210AD RID: 135341 RVA: 0x00B78CAA File Offset: 0x00B76EAA
		public override void Initialize(ILobSystemInstance forLobSystemInstance)
		{
			if (forLobSystemInstance == null)
			{
				throw new ArgumentNullException("forLobSystemInstance");
			}
			base.Initialize(forLobSystemInstance);
			this.lobSystemInstance = forLobSystemInstance;
			this.dynamicWebServiceProxyType = this.GetDynamicProxyType(forLobSystemInstance);
			this.loadController = LoadController.GetLoadController(forLobSystemInstance) as LoadController;
		}

		// Token: 0x060210AE RID: 135342 RVA: 0x00B78CE8 File Offset: 0x00B76EE8
		public override object GetConnection()
		{
			this.loadController.IncrementConnectionCounter();
			HttpWebClientProtocol httpWebClientProtocol = null;
			try
			{
				httpWebClientProtocol = (HttpWebClientProtocol)Activator.CreateInstance(this.dynamicWebServiceProxyType);
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(1651079225U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while instantiating web service proxy Type: {0}", new object[] { this.dynamicWebServiceProxyType.AssemblyQualifiedName });
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					ULS.SendTraceTag(1651079472U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner Exception {0}: {1}", new object[]
					{
						num,
						ex2.ToString()
					});
					ex2 = ex2.InnerException;
					num++;
				}
				throw ex.InnerException;
			}
			((BdcSoapHttpClientProtocol)httpWebClientProtocol).LobSystemInstance = this.lobSystemInstance;
			BdcSoapHttpClientProtocol.ExtensionType = typeof(BdcSoapClientProtocolExtension);
			base.IncrementPool();
			return httpWebClientProtocol;
		}

		// Token: 0x060210AF RID: 135343 RVA: 0x00B78DCC File Offset: 0x00B76FCC
		public override void CloseConnection(object connection)
		{
			HttpWebClientProtocol httpWebClientProtocol = connection as HttpWebClientProtocol;
			if (httpWebClientProtocol == null)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceConnectionManager_cs0"), "connection");
			}
			this.loadController.DecrementConnectionCounter();
			base.DecrementPool();
			ULS.SendTraceTag(1651079473U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closed a WebService connection: {0}", new object[] { httpWebClientProtocol.Url });
		}

		// Token: 0x060210B0 RID: 135344 RVA: 0x00B78E38 File Offset: 0x00B77038
		protected virtual Type GetDynamicProxyType(ILobSystemInstance forLobSystemInstance)
		{
			if (forLobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			Type type = null;
			Assembly proxyAssembly = ProxyAssemblyCache.Value.GetProxyAssembly(forLobSystemInstance.GetLobSystem());
			INamedPropertyDictionary properties = forLobSystemInstance.GetProperties();
			if (properties.ContainsKey("WebServicePortProxyType"))
			{
				type = WebServiceSystemPropertyParser.GetWebServicePortProxyType(properties, proxyAssembly);
			}
			else
			{
				foreach (Type type2 in proxyAssembly.GetTypes())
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
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WebServiceConnectionManager_NoProxy"), new object[] { forLobSystemInstance.GetLobSystem().Name }));
			}
			return type;
		}

		// Token: 0x0401AC7C RID: 109692
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x0401AC7D RID: 109693
		private Type dynamicWebServiceProxyType;

		// Token: 0x0401AC7E RID: 109694
		private LoadController loadController;
	}
}
