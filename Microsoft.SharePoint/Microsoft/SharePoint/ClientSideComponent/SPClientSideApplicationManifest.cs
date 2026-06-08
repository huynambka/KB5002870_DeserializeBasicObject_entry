using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001058 RID: 4184
	[DataContract]
	public sealed class SPClientSideApplicationManifest : SPClientSideComponentManifest
	{
		// Token: 0x17003371 RID: 13169
		// (get) Token: 0x0600A98B RID: 43403 RVA: 0x004473BA File Offset: 0x004455BA
		// (set) Token: 0x0600A98C RID: 43404 RVA: 0x004473C2 File Offset: 0x004455C2
		[DataMember(Name = "preloadOptions")]
		public SPClientSideApplicationPreloadOptions PreloadOptions { get; set; }

		// Token: 0x17003372 RID: 13170
		// (get) Token: 0x0600A98D RID: 43405 RVA: 0x004473CB File Offset: 0x004455CB
		// (set) Token: 0x0600A98E RID: 43406 RVA: 0x004473D3 File Offset: 0x004455D3
		[DataMember(Name = "title")]
		public Dictionary<string, string> Title { get; set; }

		// Token: 0x17003373 RID: 13171
		// (get) Token: 0x0600A98F RID: 43407 RVA: 0x004473DC File Offset: 0x004455DC
		// (set) Token: 0x0600A990 RID: 43408 RVA: 0x004473E4 File Offset: 0x004455E4
		[DataMember(Name = "description")]
		public Dictionary<string, string> Description { get; set; }

		// Token: 0x17003374 RID: 13172
		// (get) Token: 0x0600A991 RID: 43409 RVA: 0x004473ED File Offset: 0x004455ED
		// (set) Token: 0x0600A992 RID: 43410 RVA: 0x004473F5 File Offset: 0x004455F5
		[DataMember(Name = "assemblyId")]
		public Guid AssemblyId { get; set; }

		// Token: 0x17003375 RID: 13173
		// (get) Token: 0x0600A993 RID: 43411 RVA: 0x004473FE File Offset: 0x004455FE
		// (set) Token: 0x0600A994 RID: 43412 RVA: 0x00447406 File Offset: 0x00445606
		[DataMember(Name = "cssLinks")]
		public string[] CssLinks { get; set; }

		// Token: 0x17003376 RID: 13174
		// (get) Token: 0x0600A995 RID: 43413 RVA: 0x0044740F File Offset: 0x0044560F
		// (set) Token: 0x0600A996 RID: 43414 RVA: 0x00447417 File Offset: 0x00445617
		[DataMember(Name = "properties")]
		public Dictionary<string, string> Properties { get; set; }

		// Token: 0x0600A997 RID: 43415 RVA: 0x00447420 File Offset: 0x00445620
		internal override SPClientSideComponentManifest DeepCopy()
		{
			SPClientSideComponentManifest spclientSideComponentManifest = new SPClientSideApplicationManifest();
			this.DeepCopyInternal(spclientSideComponentManifest);
			return spclientSideComponentManifest;
		}

		// Token: 0x0600A998 RID: 43416 RVA: 0x0044743C File Offset: 0x0044563C
		protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
		{
			base.DeepCopyInternal(deepCopy);
			SPClientSideApplicationManifest spclientSideApplicationManifest = deepCopy as SPClientSideApplicationManifest;
			if (spclientSideApplicationManifest != null)
			{
				if (this.PreloadOptions != null)
				{
					spclientSideApplicationManifest.PreloadOptions = this.PreloadOptions.DeepCopy();
				}
				if (this.Title != null)
				{
					spclientSideApplicationManifest.Title = new Dictionary<string, string>(this.Title);
				}
				if (this.Description != null)
				{
					spclientSideApplicationManifest.Description = new Dictionary<string, string>(this.Description);
				}
				spclientSideApplicationManifest.AssemblyId = this.AssemblyId;
				if (this.CssLinks != null)
				{
					spclientSideApplicationManifest.CssLinks = new string[this.CssLinks.Length];
					this.CssLinks.CopyTo(spclientSideApplicationManifest.CssLinks, 0);
				}
				if (this.Properties != null)
				{
					spclientSideApplicationManifest.Properties = new Dictionary<string, string>(this.Properties);
				}
			}
		}
	}
}
