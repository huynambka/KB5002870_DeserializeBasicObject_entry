using System;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200079B RID: 1947
	[Guid("bff32055-4896-4ad1-b222-73aeba0bbea8")]
	public sealed class SPCertificateThumbprints : SPPersistedObject
	{
		// Token: 0x06004BA5 RID: 19365 RVA: 0x0024CFEF File Offset: 0x0024B1EF
		public SPCertificateThumbprints()
		{
		}

		// Token: 0x06004BA6 RID: 19366 RVA: 0x0024CFF7 File Offset: 0x0024B1F7
		private SPCertificateThumbprints(string name, SPFarm parentFarm)
			: base(name, parentFarm)
		{
		}

		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x06004BA7 RID: 19367 RVA: 0x0024D004 File Offset: 0x0024B204
		public static SPCertificateThumbprints Local
		{
			get
			{
				ULS.SendTraceTag(18650180U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Start retrieving Local certificate thumbprints persisted object.");
				SPCertificateThumbprints spcertificateThumbprints = SPFarm.Local.GetChild<SPCertificateThumbprints>(string.Empty);
				if (spcertificateThumbprints == null)
				{
					ULS.SendTraceTag(18650181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "No existing certificate thumbprints persisted object found. Creating a new one.");
					spcertificateThumbprints = new SPCertificateThumbprints(string.Empty, SPFarm.Local);
					ULS.SendTraceTag(18650182U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Certificate thumbprints persisted object successfully created.");
				}
				ULS.SendTraceTag(18650183U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "End retrieving Local certificate thumbprints persisted object.");
				return spcertificateThumbprints;
			}
		}

		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x06004BA8 RID: 19368 RVA: 0x0024D093 File Offset: 0x0024B293
		// (set) Token: 0x06004BA9 RID: 19369 RVA: 0x0024D0BC File Offset: 0x0024B2BC
		public string ResourceProviderThumbprint
		{
			get
			{
				ULS.SendTraceTag(18650184U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Current ResourceProvider thumbprint: " + this.m_resourceProviderThumbprint);
				return this.m_resourceProviderThumbprint;
			}
			set
			{
				ULS.SendTraceTag(18650185U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Start updating ResourceProvider thumbprint from: " + this.m_resourceProviderThumbprint);
				this.CheckWritePerms();
				ULS.SendTraceTag(18650186U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Passed security check. Updating ResourceProvider thumbprint to: " + value);
				this.m_resourceProviderThumbprint = value;
				ULS.SendTraceTag(18650187U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Done updating ResourceProvider thumbprint");
			}
		}

		// Token: 0x06004BAA RID: 19370 RVA: 0x0024D12C File Offset: 0x0024B32C
		private void CheckWritePerms()
		{
			SPFarm farm = base.Farm;
			if (!farm.CurrentUserIsAdministrator())
			{
				SecurityException ex = new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				ULS.SendExceptionTag(18650188U, ULSCat.msoulscat_WSS_General, ex);
				throw ex;
			}
		}

		// Token: 0x04002EC0 RID: 11968
		[Persisted]
		private string m_resourceProviderThumbprint;
	}
}
