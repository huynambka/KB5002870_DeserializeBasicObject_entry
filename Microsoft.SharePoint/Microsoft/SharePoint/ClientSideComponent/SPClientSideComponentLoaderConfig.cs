using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200105C RID: 4188
	[DataContract]
	public class SPClientSideComponentLoaderConfig
	{
		// Token: 0x1700337C RID: 13180
		// (get) Token: 0x0600A9AD RID: 43437 RVA: 0x0044768F File Offset: 0x0044588F
		// (set) Token: 0x0600A9AE RID: 43438 RVA: 0x00447697 File Offset: 0x00445897
		[DataMember(Name = "internalModuleBaseUrls")]
		public string[] InternalModuleBaseUrls { get; set; }

		// Token: 0x1700337D RID: 13181
		// (get) Token: 0x0600A9AF RID: 43439 RVA: 0x004476A0 File Offset: 0x004458A0
		// (set) Token: 0x0600A9B0 RID: 43440 RVA: 0x004476A8 File Offset: 0x004458A8
		[DataMember(Name = "entryModuleId")]
		public string EntryModuleId { get; set; }

		// Token: 0x1700337E RID: 13182
		// (get) Token: 0x0600A9B1 RID: 43441 RVA: 0x004476B1 File Offset: 0x004458B1
		// (set) Token: 0x0600A9B2 RID: 43442 RVA: 0x004476B9 File Offset: 0x004458B9
		[DataMember(Name = "exportName")]
		public string ExportName { get; set; }

		// Token: 0x1700337F RID: 13183
		// (get) Token: 0x0600A9B3 RID: 43443 RVA: 0x004476C2 File Offset: 0x004458C2
		// (set) Token: 0x0600A9B4 RID: 43444 RVA: 0x004476CA File Offset: 0x004458CA
		[DataMember(Name = "scriptResources")]
		public Dictionary<string, SPClientSideModuleConfig> ScriptResources { get; set; }

		// Token: 0x0600A9B5 RID: 43445 RVA: 0x004476D4 File Offset: 0x004458D4
		internal SPClientSideComponentLoaderConfig DeepCopy()
		{
			SPClientSideComponentLoaderConfig spclientSideComponentLoaderConfig = new SPClientSideComponentLoaderConfig();
			if (this.InternalModuleBaseUrls != null)
			{
				spclientSideComponentLoaderConfig.InternalModuleBaseUrls = new string[this.InternalModuleBaseUrls.Length];
				this.InternalModuleBaseUrls.CopyTo(spclientSideComponentLoaderConfig.InternalModuleBaseUrls, 0);
			}
			spclientSideComponentLoaderConfig.EntryModuleId = this.EntryModuleId;
			spclientSideComponentLoaderConfig.ExportName = this.ExportName;
			if (this.ScriptResources != null)
			{
				spclientSideComponentLoaderConfig.ScriptResources = new Dictionary<string, SPClientSideModuleConfig>(this.ScriptResources.Count);
				foreach (KeyValuePair<string, SPClientSideModuleConfig> keyValuePair in this.ScriptResources)
				{
					spclientSideComponentLoaderConfig.ScriptResources[keyValuePair.Key] = keyValuePair.Value.DeepCopy();
				}
			}
			return spclientSideComponentLoaderConfig;
		}
	}
}
