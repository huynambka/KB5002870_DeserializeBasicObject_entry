using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E5 RID: 229
	internal class HelpPanelUsage : BaseSlapiEvent
	{
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00088F3C File Offset: 0x0008713C
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x00088F44 File Offset: 0x00087144
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventName { get; private set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00088F4D File Offset: 0x0008714D
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x00088F55 File Offset: 0x00087155
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SearchTerm { get; private set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00088F5E File Offset: 0x0008715E
		// (set) Token: 0x06000853 RID: 2131 RVA: 0x00088F66 File Offset: 0x00087166
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SelectedTitle { get; private set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00088F6F File Offset: 0x0008716F
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00088F77 File Offset: 0x00087177
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SelectedUrl { get; private set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x00088F80 File Offset: 0x00087180
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x00088F88 File Offset: 0x00087188
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ProductVersion { get; private set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x00088F91 File Offset: 0x00087191
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x00088F99 File Offset: 0x00087199
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteTemplate { get; private set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00088FA2 File Offset: 0x000871A2
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x00088FAA File Offset: 0x000871AA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageName { get; private set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x00088FB3 File Offset: 0x000871B3
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x00088FBB File Offset: 0x000871BB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Language { get; private set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x00088FC4 File Offset: 0x000871C4
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x00088FCC File Offset: 0x000871CC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserRole { get; private set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00088FD5 File Offset: 0x000871D5
		// (set) Token: 0x06000861 RID: 2145 RVA: 0x00088FDD File Offset: 0x000871DD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Webparts { get; private set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x00088FE6 File Offset: 0x000871E6
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x00088FEE File Offset: 0x000871EE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ListTemplateName { get; private set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x00088FF7 File Offset: 0x000871F7
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x00088FFF File Offset: 0x000871FF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Subscriptions { get; private set; }

		// Token: 0x06000866 RID: 2150 RVA: 0x00089008 File Offset: 0x00087208
		public HelpPanelUsage(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("EventName", out obj))
			{
				this.EventName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SearchTerm", out obj))
			{
				this.SearchTerm = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SelectedTitle", out obj))
			{
				this.SelectedTitle = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SelectedUrl", out obj))
			{
				this.SelectedUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ProductVersion", out obj))
			{
				this.ProductVersion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteTemplate", out obj))
			{
				this.SiteTemplate = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PageName", out obj))
			{
				this.PageName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Language", out obj))
			{
				this.Language = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserRole", out obj))
			{
				this.UserRole = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Webparts", out obj))
			{
				this.Webparts = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ListTemplateName", out obj))
			{
				this.ListTemplateName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Subscriptions", out obj))
			{
				this.Subscriptions = obj as string;
			}
		}
	}
}
