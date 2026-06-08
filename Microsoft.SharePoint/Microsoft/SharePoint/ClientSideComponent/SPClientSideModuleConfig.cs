using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200105F RID: 4191
	[DataContract]
	public class SPClientSideModuleConfig
	{
		// Token: 0x17003382 RID: 13186
		// (get) Token: 0x0600A9BC RID: 43452 RVA: 0x004477DA File Offset: 0x004459DA
		// (set) Token: 0x0600A9BD RID: 43453 RVA: 0x004477E2 File Offset: 0x004459E2
		[DataMember(Name = "type")]
		public string TypeString { get; set; }

		// Token: 0x17003383 RID: 13187
		// (get) Token: 0x0600A9BE RID: 43454 RVA: 0x004477EC File Offset: 0x004459EC
		public ModuleConfigType Type
		{
			get
			{
				string typeString;
				switch (typeString = this.TypeString)
				{
				case "framework":
				case "component":
					return ModuleConfigType.Component;
				case "internal":
				case "path":
					return ModuleConfigType.Path;
				case "localized":
				case "localizedPath":
					return ModuleConfigType.LocalizedPath;
				}
				return ModuleConfigType.Unknown;
			}
		}

		// Token: 0x17003384 RID: 13188
		// (get) Token: 0x0600A9BF RID: 43455 RVA: 0x0044789C File Offset: 0x00445A9C
		// (set) Token: 0x0600A9C0 RID: 43456 RVA: 0x004478A4 File Offset: 0x00445AA4
		[DataMember(Name = "shouldNotPreload")]
		public bool ShouldNotPreload { get; set; }

		// Token: 0x17003385 RID: 13189
		// (get) Token: 0x0600A9C1 RID: 43457 RVA: 0x004478AD File Offset: 0x00445AAD
		// (set) Token: 0x0600A9C2 RID: 43458 RVA: 0x004478B5 File Offset: 0x00445AB5
		[DataMember(Name = "id")]
		public string Id { get; set; }

		// Token: 0x17003386 RID: 13190
		// (get) Token: 0x0600A9C3 RID: 43459 RVA: 0x004478BE File Offset: 0x00445ABE
		// (set) Token: 0x0600A9C4 RID: 43460 RVA: 0x004478C6 File Offset: 0x00445AC6
		[DataMember(Name = "version")]
		public string Version { get; set; }

		// Token: 0x17003387 RID: 13191
		// (get) Token: 0x0600A9C5 RID: 43461 RVA: 0x004478CF File Offset: 0x00445ACF
		// (set) Token: 0x0600A9C6 RID: 43462 RVA: 0x004478D7 File Offset: 0x00445AD7
		[DataMember(Name = "failoverPath")]
		public object FailoverPath { get; set; }

		// Token: 0x17003388 RID: 13192
		// (get) Token: 0x0600A9C7 RID: 43463 RVA: 0x004478E0 File Offset: 0x00445AE0
		// (set) Token: 0x0600A9C8 RID: 43464 RVA: 0x004478E8 File Offset: 0x00445AE8
		[DataMember(Name = "path")]
		public object Path { get; set; }

		// Token: 0x17003389 RID: 13193
		// (get) Token: 0x0600A9C9 RID: 43465 RVA: 0x004478F1 File Offset: 0x00445AF1
		// (set) Token: 0x0600A9CA RID: 43466 RVA: 0x004478F9 File Offset: 0x00445AF9
		[DataMember(Name = "defaultPath")]
		public object DefaultPath { get; set; }

		// Token: 0x1700338A RID: 13194
		// (get) Token: 0x0600A9CB RID: 43467 RVA: 0x00447902 File Offset: 0x00445B02
		// (set) Token: 0x0600A9CC RID: 43468 RVA: 0x0044790A File Offset: 0x00445B0A
		[DataMember(Name = "paths")]
		[JsonConverter(typeof(LocalizedPathDictionaryConverter))]
		public Dictionary<string, object> Paths { get; set; }

		// Token: 0x1700338B RID: 13195
		// (get) Token: 0x0600A9CD RID: 43469 RVA: 0x00447913 File Offset: 0x00445B13
		// (set) Token: 0x0600A9CE RID: 43470 RVA: 0x0044791B File Offset: 0x00445B1B
		[DataMember(Name = "globalName")]
		public string GlobalName { get; set; }

		// Token: 0x1700338C RID: 13196
		// (get) Token: 0x0600A9CF RID: 43471 RVA: 0x00447924 File Offset: 0x00445B24
		// (set) Token: 0x0600A9D0 RID: 43472 RVA: 0x0044792C File Offset: 0x00445B2C
		[DataMember(Name = "globalDependencies")]
		public string[] GlobalDependencies { get; set; }

		// Token: 0x0600A9D1 RID: 43473 RVA: 0x00447938 File Offset: 0x00445B38
		internal SPClientSideModuleConfig DeepCopy()
		{
			SPClientSideModuleConfig spclientSideModuleConfig = new SPClientSideModuleConfig();
			spclientSideModuleConfig.TypeString = this.TypeString;
			spclientSideModuleConfig.Id = this.Id;
			spclientSideModuleConfig.Version = this.Version;
			spclientSideModuleConfig.GlobalName = this.GlobalName;
			if (this.GlobalDependencies != null)
			{
				spclientSideModuleConfig.GlobalDependencies = new string[this.GlobalDependencies.Length];
				this.GlobalDependencies.CopyTo(spclientSideModuleConfig.GlobalDependencies, 0);
			}
			spclientSideModuleConfig.FailoverPath = this.FailoverPath;
			spclientSideModuleConfig.Path = this.Path;
			spclientSideModuleConfig.DefaultPath = this.DefaultPath;
			if (this.Paths != null)
			{
				spclientSideModuleConfig.Paths = new Dictionary<string, object>(this.Paths);
			}
			return spclientSideModuleConfig;
		}

		// Token: 0x04006149 RID: 24905
		public const string TypeFramework = "framework";

		// Token: 0x0400614A RID: 24906
		public const string TypeLocalized = "localized";

		// Token: 0x0400614B RID: 24907
		public const string TypeInternal = "internal";

		// Token: 0x0400614C RID: 24908
		public const string TypeComponent = "component";

		// Token: 0x0400614D RID: 24909
		public const string TypePath = "path";

		// Token: 0x0400614E RID: 24910
		public const string TypeLocalizedPath = "localizedPath";
	}
}
