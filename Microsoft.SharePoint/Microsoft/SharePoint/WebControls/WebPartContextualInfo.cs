using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023D0 RID: 9168
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WebPartContextualInfo
	{
		// Token: 0x06016870 RID: 92272 RVA: 0x0089F029 File Offset: 0x0089D229
		public WebPartContextualInfo()
		{
			this.m_contextualGroups = new List<WebPartRibbonContextualGroup>();
			this.m_tabs = new List<WebPartRibbonTab>();
			this.AllowFirstTabOverride = false;
		}

		// Token: 0x17006BF5 RID: 27637
		// (get) Token: 0x06016871 RID: 92273 RVA: 0x0089F04E File Offset: 0x0089D24E
		public IList<WebPartRibbonContextualGroup> ContextualGroups
		{
			get
			{
				return this.m_contextualGroups;
			}
		}

		// Token: 0x17006BF6 RID: 27638
		// (get) Token: 0x06016872 RID: 92274 RVA: 0x0089F056 File Offset: 0x0089D256
		public IList<WebPartRibbonTab> Tabs
		{
			get
			{
				return this.m_tabs;
			}
		}

		// Token: 0x17006BF7 RID: 27639
		// (get) Token: 0x06016873 RID: 92275 RVA: 0x0089F05E File Offset: 0x0089D25E
		// (set) Token: 0x06016874 RID: 92276 RVA: 0x0089F066 File Offset: 0x0089D266
		public string InitPageComponentScript { get; set; }

		// Token: 0x17006BF8 RID: 27640
		// (get) Token: 0x06016875 RID: 92277 RVA: 0x0089F06F File Offset: 0x0089D26F
		// (set) Token: 0x06016876 RID: 92278 RVA: 0x0089F077 File Offset: 0x0089D277
		public bool ConvertableToNormalTab { get; set; }

		// Token: 0x17006BF9 RID: 27641
		// (get) Token: 0x06016877 RID: 92279 RVA: 0x0089F080 File Offset: 0x0089D280
		// (set) Token: 0x06016878 RID: 92280 RVA: 0x0089F088 File Offset: 0x0089D288
		public string PageComponentId { get; set; }

		// Token: 0x17006BFA RID: 27642
		// (get) Token: 0x06016879 RID: 92281 RVA: 0x0089F091 File Offset: 0x0089D291
		// (set) Token: 0x0601687A RID: 92282 RVA: 0x0089F099 File Offset: 0x0089D299
		public bool AllowFirstTabOverride { get; set; }

		// Token: 0x17006BFB RID: 27643
		// (get) Token: 0x0601687B RID: 92283 RVA: 0x0089F0A2 File Offset: 0x0089D2A2
		// (set) Token: 0x0601687C RID: 92284 RVA: 0x0089F0AA File Offset: 0x0089D2AA
		internal string StorageId { get; set; }

		// Token: 0x0400E686 RID: 59014
		private List<WebPartRibbonContextualGroup> m_contextualGroups;

		// Token: 0x0400E687 RID: 59015
		private List<WebPartRibbonTab> m_tabs;
	}
}
