using System;
using System.Net;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.DatabaseProvider
{
	// Token: 0x02001D63 RID: 7523
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class ServerContext
	{
		// Token: 0x060129AB RID: 76203 RVA: 0x00722E07 File Offset: 0x00721007
		public ServerContext(Guid serverReferenceId)
			: this(serverReferenceId, null)
		{
		}

		// Token: 0x060129AC RID: 76204 RVA: 0x00722E11 File Offset: 0x00721011
		public ServerContext(Guid serverReferenceId, NetworkCredential masterCredential)
		{
			if (serverReferenceId == Guid.Empty)
			{
				throw new ArgumentException("serverReferenceId can't be empty guid");
			}
			this.ServerReferenceId = serverReferenceId;
			this.MasterCredential = masterCredential;
		}

		// Token: 0x17005A3B RID: 23099
		// (get) Token: 0x060129AD RID: 76205 RVA: 0x00722E3F File Offset: 0x0072103F
		// (set) Token: 0x060129AE RID: 76206 RVA: 0x00722E47 File Offset: 0x00721047
		public Guid ServerReferenceId { get; set; }

		// Token: 0x17005A3C RID: 23100
		// (get) Token: 0x060129AF RID: 76207 RVA: 0x00722E50 File Offset: 0x00721050
		// (set) Token: 0x060129B0 RID: 76208 RVA: 0x00722E58 File Offset: 0x00721058
		public NetworkCredential MasterCredential { get; set; }

		// Token: 0x060129B1 RID: 76209 RVA: 0x00722E61 File Offset: 0x00721061
		private ServerContext()
		{
		}
	}
}
