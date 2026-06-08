using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F9 RID: 8697
	[ClientCallableType(Name = "SiteScriptMetadata", ServerTypeId = "049f0e6f-485b-485b-bda9-674be78a48f0", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SiteScriptMetadata
	{
		// Token: 0x1700655C RID: 25948
		// (get) Token: 0x06015551 RID: 87377 RVA: 0x00835D90 File Offset: 0x00833F90
		// (set) Token: 0x06015552 RID: 87378 RVA: 0x00835D98 File Offset: 0x00833F98
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x1700655D RID: 25949
		// (get) Token: 0x06015553 RID: 87379 RVA: 0x00835DA1 File Offset: 0x00833FA1
		// (set) Token: 0x06015554 RID: 87380 RVA: 0x00835DA9 File Offset: 0x00833FA9
		[ClientCallable]
		public int Version { get; set; }

		// Token: 0x1700655E RID: 25950
		// (get) Token: 0x06015555 RID: 87381 RVA: 0x00835DB2 File Offset: 0x00833FB2
		// (set) Token: 0x06015556 RID: 87382 RVA: 0x00835DBA File Offset: 0x00833FBA
		[ClientCallable]
		public string Description { get; set; }

		// Token: 0x1700655F RID: 25951
		// (get) Token: 0x06015557 RID: 87383 RVA: 0x00835DC3 File Offset: 0x00833FC3
		// (set) Token: 0x06015558 RID: 87384 RVA: 0x00835DCB File Offset: 0x00833FCB
		[ClientCallable]
		public Guid Id { get; set; }

		// Token: 0x17006560 RID: 25952
		// (get) Token: 0x06015559 RID: 87385 RVA: 0x00835DD4 File Offset: 0x00833FD4
		// (set) Token: 0x0601555A RID: 87386 RVA: 0x00835DDC File Offset: 0x00833FDC
		[ClientCallable]
		public string Content { get; set; }

		// Token: 0x0601555B RID: 87387 RVA: 0x00835DE5 File Offset: 0x00833FE5
		public SiteScriptMetadata()
		{
		}

		// Token: 0x0601555C RID: 87388 RVA: 0x00835DED File Offset: 0x00833FED
		public SiteScriptMetadata(string title, int version, string description, Guid id, string content = null)
		{
			this.Title = title;
			this.Version = version;
			this.Description = description;
			this.Id = id;
			this.Content = content;
		}
	}
}
