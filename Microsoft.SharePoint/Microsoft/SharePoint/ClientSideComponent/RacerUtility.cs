using System;
using System.Globalization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010BE RID: 4286
	internal static class RacerUtility
	{
		// Token: 0x0600AC96 RID: 44182 RVA: 0x004570B0 File Offset: 0x004552B0
		internal static InterfaceType Instantiate<InterfaceType>(string className, string callerMethodName) where InterfaceType : class
		{
			string text = "Microsoft.SharePoint.ClientSideFramework." + className;
			InterfaceType interfaceType = CompMgrRoot.CreateInstance(text) as InterfaceType;
			if (interfaceType == null)
			{
				ULS.SendTraceTag(22905351U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[{0}] Cannot instantiate '{1}'. Racer DLL not configured correctly.", new object[] { callerMethodName, text }));
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot instantiate '{0}' class from racer dll.", new object[] { text }));
			}
			return interfaceType;
		}

		// Token: 0x0400631F RID: 25375
		private const string ClientSideFrameworkNameSpace = "Microsoft.SharePoint.ClientSideFramework";
	}
}
