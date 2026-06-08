using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200213E RID: 8510
	internal class MarkupOption
	{
		// Token: 0x17006404 RID: 25604
		// (get) Token: 0x06014D85 RID: 85381 RVA: 0x00809435 File Offset: 0x00807635
		public static MarkupOption None
		{
			get
			{
				return MarkupOption.m_none;
			}
		}

		// Token: 0x17006405 RID: 25605
		// (get) Token: 0x06014D86 RID: 85382 RVA: 0x0080943C File Offset: 0x0080763C
		public static MarkupOption PropertiesOnly
		{
			get
			{
				return MarkupOption.m_propertiesOnly;
			}
		}

		// Token: 0x17006406 RID: 25606
		// (get) Token: 0x06014D87 RID: 85383 RVA: 0x00809443 File Offset: 0x00807643
		public static MarkupOption PreviewAndProperties
		{
			get
			{
				return MarkupOption.m_previewAndProperties;
			}
		}

		// Token: 0x06014D88 RID: 85384 RVA: 0x0080944A File Offset: 0x0080764A
		private MarkupOption()
		{
		}

		// Token: 0x06014D89 RID: 85385 RVA: 0x00809452 File Offset: 0x00807652
		public bool ShouldGetProperties()
		{
			return this == MarkupOption.PreviewAndProperties || this == MarkupOption.PropertiesOnly;
		}

		// Token: 0x06014D8A RID: 85386 RVA: 0x00809466 File Offset: 0x00807666
		public bool ShouldGetPreview()
		{
			return this == MarkupOption.PreviewAndProperties;
		}

		// Token: 0x0400D913 RID: 55571
		private static MarkupOption m_none = new MarkupOption();

		// Token: 0x0400D914 RID: 55572
		private static MarkupOption m_propertiesOnly = new MarkupOption();

		// Token: 0x0400D915 RID: 55573
		private static MarkupOption m_previewAndProperties = new MarkupOption();
	}
}
