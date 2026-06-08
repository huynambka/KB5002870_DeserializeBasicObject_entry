using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CloudApps
{
	// Token: 0x02000D2A RID: 3370
	[Guid("77025284-E39F-48D0-9670-FEA5B4F30F73")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPAppProvider : SPPersistedObject
	{
		// Token: 0x06008FA9 RID: 36777 RVA: 0x003E5755 File Offset: 0x003E3955
		public SPAppProvider()
			: base(string.Empty, SPFarm.Local)
		{
		}

		// Token: 0x06008FAA RID: 36778 RVA: 0x003E5767 File Offset: 0x003E3967
		static SPAppProvider()
		{
			if (SPAppProvider.s_local == null)
			{
				ULS.SendTraceTag(6145942U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Setting SPAppProvider.Local to SPAppProvider instance");
				SPAppProvider.s_local = new SPAppProvider();
			}
		}

		// Token: 0x06008FAB RID: 36779 RVA: 0x003E57A0 File Offset: 0x003E39A0
		private static SPAppProvider GetSPAppProviderFromConfigDB()
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				ULS.SendTraceTag(6145943U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to get SPAppProvider from config database since SPFarm.Local is null");
				return null;
			}
			SPPersistedTypeCollection<SPAppProvider> sppersistedTypeCollection = new SPPersistedTypeCollection<SPAppProvider>(local);
			sppersistedTypeCollection.Count<SPAppProvider>();
			bool isSPO = SPGlobal.IsSPO;
			SPAppProvider spappProvider = sppersistedTypeCollection.ElementAtOrDefault<SPAppProvider>(0);
			bool isSPO2 = SPGlobal.IsSPO;
			return spappProvider;
		}

		// Token: 0x06008FAC RID: 36780 RVA: 0x003E57F9 File Offset: 0x003E39F9
		protected internal virtual string GetAddIns(string addInType)
		{
			return null;
		}

		// Token: 0x06008FAD RID: 36781 RVA: 0x003E57FC File Offset: 0x003E39FC
		protected internal virtual string GetAddIns(string addInType, string userPrincipalName)
		{
			return null;
		}

		// Token: 0x06008FAE RID: 36782 RVA: 0x003E57FF File Offset: 0x003E39FF
		protected internal virtual SPFileHandlerWOPIProperties GetFileHandlerWOPIProperties(string fileUrl, string appId)
		{
			return null;
		}

		// Token: 0x06008FAF RID: 36783 RVA: 0x003E5802 File Offset: 0x003E3A02
		protected internal virtual void CreateApplicationObject(string appId)
		{
		}

		// Token: 0x06008FB0 RID: 36784 RVA: 0x003E5804 File Offset: 0x003E3A04
		protected internal virtual void LinkServicePrincipalToDevTenant(SPAppPrincipal appPrincipal)
		{
		}

		// Token: 0x17002B13 RID: 11027
		// (get) Token: 0x06008FB1 RID: 36785 RVA: 0x003E5806 File Offset: 0x003E3A06
		internal static SPAppProvider Local
		{
			get
			{
				return SPAppProvider.s_local;
			}
		}

		// Token: 0x0400504D RID: 20557
		private static SPAppProvider s_local = SPAppProvider.GetSPAppProviderFromConfigDB();
	}
}
