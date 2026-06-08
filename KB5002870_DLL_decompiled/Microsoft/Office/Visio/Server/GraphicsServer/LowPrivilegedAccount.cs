using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Administration;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class LowPrivilegedAccount
{
	private static Credentials credential;

	private static bool isWindowsCredential;

	internal static Credentials Credential
	{
		get
		{
			SetCredential();
			return credential;
		}
	}

	internal static bool IsWindowsCredential => isWindowsCredential;

	private static void SetCredential()
	{
		ULS.SendTraceTag(1647601776u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering LowPrivilegedAccount.Load");
		ConfigurationManager configurationManager = VisioServerContext.Default.ConfigurationManager;
		SecureStore secureStore = new SecureStore(configurationManager.ServiceSettings.DefaultSecureStoreTargetApplicationId);
		isWindowsCredential = secureStore.IsWindowsCredential;
		if (!isWindowsCredential)
		{
			ULS.SendTraceTag(1717922608u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "The Unattended Service Account is not of type Windows.");
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)25));
		}
		credential = secureStore.Credential;
	}
}
