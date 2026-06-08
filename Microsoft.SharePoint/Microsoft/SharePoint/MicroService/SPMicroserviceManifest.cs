using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D1E RID: 7454
	internal class SPMicroserviceManifest : SPBaseManifest
	{
		// Token: 0x17005975 RID: 22901
		// (get) Token: 0x060126DF RID: 75487 RVA: 0x00713988 File Offset: 0x00711B88
		// (set) Token: 0x060126E0 RID: 75488 RVA: 0x00713990 File Offset: 0x00711B90
		public int Slot { get; set; }

		// Token: 0x17005976 RID: 22902
		// (get) Token: 0x060126E1 RID: 75489 RVA: 0x00713999 File Offset: 0x00711B99
		// (set) Token: 0x060126E2 RID: 75490 RVA: 0x007139A1 File Offset: 0x00711BA1
		public Environments Env { get; set; }

		// Token: 0x17005977 RID: 22903
		// (get) Token: 0x060126E3 RID: 75491 RVA: 0x007139AA File Offset: 0x00711BAA
		// (set) Token: 0x060126E4 RID: 75492 RVA: 0x007139B2 File Offset: 0x00711BB2
		public string[] FrozenFarms { get; set; }

		// Token: 0x060126E5 RID: 75493 RVA: 0x007139BB File Offset: 0x00711BBB
		public static SPMicroserviceManifest GetManifest(string name, out bool isLocalManifest, bool bypassCache = false)
		{
			return (SPMicroserviceManifest)SPBaseManifest.GetManifest<SPMicroserviceManifest>(name, out isLocalManifest, bypassCache);
		}

		// Token: 0x060126E6 RID: 75494 RVA: 0x007139CA File Offset: 0x00711BCA
		internal static SPMicroserviceManifest DeserializeManifest(string fileContents, string fileLocation)
		{
			return (SPMicroserviceManifest)SPBaseManifest.DeserializeManifest<SPMicroserviceManifest>(fileContents, fileLocation);
		}

		// Token: 0x060126E7 RID: 75495 RVA: 0x007139D8 File Offset: 0x00711BD8
		internal static SPMicroserviceManifest LoadManifest(Uri manifestUri, bool disableCertificateValidation = false)
		{
			return (SPMicroserviceManifest)SPBaseManifest.LoadManifest<SPMicroserviceManifest>(manifestUri, disableCertificateValidation);
		}
	}
}
