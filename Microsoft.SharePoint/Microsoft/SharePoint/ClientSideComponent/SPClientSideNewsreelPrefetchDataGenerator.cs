using System;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A6 RID: 4262
	internal class SPClientSideNewsreelPrefetchDataGenerator : SPClientSideNewsPrefetchDataGenerator
	{
		// Token: 0x17003410 RID: 13328
		// (get) Token: 0x0600AC13 RID: 44051 RVA: 0x00453F6D File Offset: 0x0045216D
		internal static string OldManifestAlias
		{
			get
			{
				return "NewsreelWebPart";
			}
		}

		// Token: 0x0600AC14 RID: 44052 RVA: 0x00453F74 File Offset: 0x00452174
		internal override Guid[] GetPreloadedComponentIds()
		{
			return new Guid[] { SPClientSideNewsreelPrefetchDataGenerator.oldNewsreelWebPartId };
		}

		// Token: 0x040062C8 RID: 25288
		internal static readonly Guid oldNewsreelWebPartId = new Guid("a5df8fdf-b508-4b66-98a6-d83bc2597f63");
	}
}
