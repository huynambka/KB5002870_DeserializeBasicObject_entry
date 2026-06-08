using System;
using System.Globalization;
using System.Reflection;
using System.Security.Authentication;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003776 RID: 14198
	internal class ODataConnectionManager : AbstractConnectionManager
	{
		// Token: 0x06020E39 RID: 134713 RVA: 0x00B64824 File Offset: 0x00B62A24
		public override void Initialize(ILobSystemInstance forLobSystemInstance)
		{
			ULS.SendTraceTag(84131U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionManager : Initializing Connection Manager");
			if (forLobSystemInstance == null)
			{
				throw new ArgumentNullException("forLobSystemInstance");
			}
			this.lobSystemInstance = forLobSystemInstance;
			this.secureStoreDetails = new SecureStoreDetails();
			base.Initialize(forLobSystemInstance);
			this.loadController = LoadController.GetLoadController(forLobSystemInstance) as LoadController;
		}

		// Token: 0x06020E3A RID: 134714 RVA: 0x00B64880 File Offset: 0x00B62A80
		public override object GetConnection()
		{
			object obj;
			using (new SPMonitoredScope(true, "ODataConnectionManager.GetConnection - Getting ODataConnection from ODataConnectionManager", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				ULS.SendTraceTag(84160U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionManager : Opening New OData Connection");
				this.loadController.IncrementConnectionCounter();
				ODataConnection odataConnection = null;
				try
				{
					odataConnection = ODataConnectionFactory.CreateODataServiceConnection(this.lobSystemInstance, this.loadController, this.secureStoreDetails);
				}
				catch (FormatException ex)
				{
					this.loadController.DecrementConnectionCounter();
					ULS.SendTraceTag(264346U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex.ToString() });
					base.RaiseAuthenticationException(ex);
				}
				catch (global::System.Security.Authentication.AuthenticationException ex2)
				{
					this.loadController.DecrementConnectionCounter();
					ULS.SendTraceTag(264347U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex2.ToString() });
					base.RaiseAuthenticationException(ex2);
				}
				catch (SecureStoreCredentialsNotFoundException ex3)
				{
					this.loadController.DecrementConnectionCounter();
					ULS.SendTraceTag(264348U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex3.ToString() });
					base.RaiseAuthenticationException(ex3);
				}
				catch (TargetInvocationException ex4)
				{
					this.loadController.DecrementConnectionCounter();
					ULS.SendTraceTag(84161U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while instantiating ODataConnection instance");
					Exception ex5 = ex4;
					int num = 1;
					while (ex5 != null)
					{
						ULS.SendTraceTag(84162U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner Exception {0}: {1}", new object[]
						{
							num,
							ex5.ToString()
						});
						ex5 = ex5.InnerException;
						num++;
					}
					throw ex4.InnerException;
				}
				catch (SecureStoreTargetApplicationNotFoundException ex6)
				{
					this.loadController.DecrementConnectionCounter();
					ULS.SendTraceTag(2101506U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Missing Secure Store Credentials : {0}", new object[] { ex6.ToString() });
					throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Missing_SecureStoreTargetApplication"), new object[] { ex6.TargetApplicationId }), ex6);
				}
				catch (Exception)
				{
					this.loadController.DecrementConnectionCounter();
					throw;
				}
				base.IncrementPool();
				obj = odataConnection;
			}
			return obj;
		}

		// Token: 0x06020E3B RID: 134715 RVA: 0x00B64B78 File Offset: 0x00B62D78
		public override void CloseConnection(object connection)
		{
			ULS.SendTraceTag(84163U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Closing OData Service connection");
			ODataConnection odataConnection = connection as ODataConnection;
			if (odataConnection == null)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataConnectionManager_cs0"), "connection");
			}
			odataConnection.Dispose();
			this.loadController.DecrementConnectionCounter();
			base.DecrementPool();
		}

		// Token: 0x06020E3C RID: 134716 RVA: 0x00B64BD8 File Offset: 0x00B62DD8
		protected override ISecureStoreProvider RetrieveSecureStoreInformation(out string targetAppId)
		{
			targetAppId = this.secureStoreDetails.TargetApplicationId;
			ISecureStoreProvider secureStoreProvider = this.secureStoreDetails.SecureStoreProvider;
			this.secureStoreDetails.Reset();
			return secureStoreProvider;
		}

		// Token: 0x0401AB51 RID: 109393
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x0401AB52 RID: 109394
		private LoadController loadController;

		// Token: 0x0401AB53 RID: 109395
		private ISecureStoreDetails secureStoreDetails;
	}
}
