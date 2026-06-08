using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F9D RID: 3997
	internal class AbortFixupCompatRecord : TagCompatRecord
	{
		// Token: 0x0600A2D9 RID: 41689 RVA: 0x0041DF7D File Offset: 0x0041C17D
		internal AbortFixupCompatRecord(TagParser tagParser, string message)
			: base(tagParser)
		{
		}

		// Token: 0x170031A2 RID: 12706
		// (get) Token: 0x0600A2DA RID: 41690 RVA: 0x0041DF86 File Offset: 0x0041C186
		internal override int StartPos
		{
			get
			{
				return base.Tag.StartPos;
			}
		}

		// Token: 0x170031A3 RID: 12707
		// (get) Token: 0x0600A2DB RID: 41691 RVA: 0x0041DF93 File Offset: 0x0041C193
		internal override int Length
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600A2DC RID: 41692 RVA: 0x0041DF96 File Offset: 0x0041C196
		internal override string GetText(CompatibilityParser compatParser)
		{
			return string.Empty;
		}

		// Token: 0x0600A2DD RID: 41693 RVA: 0x0041DF9D File Offset: 0x0041C19D
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return true;
		}
	}
}
