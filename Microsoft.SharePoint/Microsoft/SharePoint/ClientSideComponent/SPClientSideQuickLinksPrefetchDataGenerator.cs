using System;
using System.Web;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A7 RID: 4263
	internal class SPClientSideQuickLinksPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
	{
		// Token: 0x17003411 RID: 13329
		// (get) Token: 0x0600AC17 RID: 44055 RVA: 0x00453FB3 File Offset: 0x004521B3
		internal static string ManifestAlias
		{
			get
			{
				return "QuickLinksWebPart";
			}
		}

		// Token: 0x0600AC18 RID: 44056 RVA: 0x00453FBC File Offset: 0x004521BC
		internal override Guid[] GetPreloadedComponentIds()
		{
			if (!SPKillSwitch.IsActivated(SPClientSideQuickLinksPrefetchDataGenerator.PreloadSelectedDefaultLayoutKillSwitch, "04/17/2018", "Preload CompactCard Layout for Quick links web part"))
			{
				return new Guid[]
				{
					SPClientSideQuickLinksPrefetchDataGenerator.webPartId,
					SPClientSideQuickLinksPrefetchDataGenerator.compactCardId
				};
			}
			return new Guid[] { SPClientSideQuickLinksPrefetchDataGenerator.webPartId };
		}

		// Token: 0x0600AC19 RID: 44057 RVA: 0x00454023 File Offset: 0x00452223
		internal override void GetPrefetchedData(HttpResponse response)
		{
		}

		// Token: 0x040062C9 RID: 25289
		internal static readonly Guid webPartId = new Guid("c70391ea-0b10-4ee9-b2b4-006d3fcad0cd");

		// Token: 0x040062CA RID: 25290
		private static readonly Guid compactCardId = new Guid("c70391ea-0b10-4ee9-b2b4-006d3fcad0cd");

		// Token: 0x040062CB RID: 25291
		private static readonly Guid PreloadSelectedDefaultLayoutKillSwitch = new Guid("{63B4B396-3A68-48CE-AF80-121585FCFB97}");
	}
}
