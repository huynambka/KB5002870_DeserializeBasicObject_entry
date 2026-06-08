using System;
using System.Web;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A8 RID: 4264
	internal class SPClientSideSiteActivityPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
	{
		// Token: 0x17003412 RID: 13330
		// (get) Token: 0x0600AC1C RID: 44060 RVA: 0x0045405C File Offset: 0x0045225C
		internal static string ManifestAlias
		{
			get
			{
				return "SiteActivityWebPart";
			}
		}

		// Token: 0x0600AC1D RID: 44061 RVA: 0x00454064 File Offset: 0x00452264
		internal override Guid[] GetPreloadedComponentIds()
		{
			return new Guid[] { SPClientSideSiteActivityPrefetchDataGenerator.webPartId };
		}

		// Token: 0x0600AC1E RID: 44062 RVA: 0x0045408A File Offset: 0x0045228A
		internal override void GetPrefetchedData(HttpResponse response)
		{
		}

		// Token: 0x040062CC RID: 25292
		internal static readonly Guid webPartId = new Guid("eb95c819-ab8f-4689-bd03-0c2d65d47b1f");
	}
}
