using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FA8 RID: 4008
	internal class RemoveTagCompatRecord : TagCompatRecord
	{
		// Token: 0x0600A303 RID: 41731 RVA: 0x0041E35A File Offset: 0x0041C55A
		internal RemoveTagCompatRecord(TagParser tagParser)
			: base(tagParser)
		{
		}

		// Token: 0x170031A9 RID: 12713
		// (get) Token: 0x0600A304 RID: 41732 RVA: 0x0041E363 File Offset: 0x0041C563
		internal override int StartPos
		{
			get
			{
				return base.Tag.StartPos;
			}
		}

		// Token: 0x170031AA RID: 12714
		// (get) Token: 0x0600A305 RID: 41733 RVA: 0x0041E370 File Offset: 0x0041C570
		internal override int Length
		{
			get
			{
				return base.Tag.EndPos - this.StartPos + 1;
			}
		}

		// Token: 0x0600A306 RID: 41734 RVA: 0x0041E386 File Offset: 0x0041C586
		internal override string GetText(CompatibilityParser compatParser)
		{
			return string.Empty;
		}

		// Token: 0x0600A307 RID: 41735 RVA: 0x0041E38D File Offset: 0x0041C58D
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return !compatParser._haveScriptTag && !compatParser._ghostedPage;
		}
	}
}
