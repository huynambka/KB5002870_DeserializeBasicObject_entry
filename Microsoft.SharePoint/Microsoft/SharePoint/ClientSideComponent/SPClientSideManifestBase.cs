using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001056 RID: 4182
	[DataContract]
	public abstract class SPClientSideManifestBase
	{
		// Token: 0x17003367 RID: 13159
		// (get) Token: 0x0600A972 RID: 43378 RVA: 0x0044712D File Offset: 0x0044532D
		// (set) Token: 0x0600A973 RID: 43379 RVA: 0x00447135 File Offset: 0x00445335
		[DataMember(Name = "manifestVersion")]
		public uint ManifestVersion { get; set; }

		// Token: 0x17003368 RID: 13160
		// (get) Token: 0x0600A974 RID: 43380 RVA: 0x0044713E File Offset: 0x0044533E
		// (set) Token: 0x0600A975 RID: 43381 RVA: 0x00447146 File Offset: 0x00445346
		[DataMember(Name = "id")]
		public string Id { get; set; }

		// Token: 0x17003369 RID: 13161
		// (get) Token: 0x0600A976 RID: 43382 RVA: 0x0044714F File Offset: 0x0044534F
		// (set) Token: 0x0600A977 RID: 43383 RVA: 0x00447157 File Offset: 0x00445357
		public SPClientSideComponentType ComponentType
		{
			get
			{
				return this.componentType;
			}
			set
			{
				this.componentType = value;
				this.componentTypeSet = true;
			}
		}

		// Token: 0x1700336A RID: 13162
		// (get) Token: 0x0600A978 RID: 43384 RVA: 0x00447167 File Offset: 0x00445367
		// (set) Token: 0x0600A979 RID: 43385 RVA: 0x00447184 File Offset: 0x00445384
		[DataMember(Name = "componentType")]
		public string ComponentTypeString
		{
			get
			{
				if (this.componentTypeSet)
				{
					return this.componentType.ToString();
				}
				return null;
			}
			set
			{
				SPClientSideComponentType spclientSideComponentType;
				if (Enum.TryParse<SPClientSideComponentType>(value, out spclientSideComponentType))
				{
					this.componentType = spclientSideComponentType;
					this.componentTypeSet = true;
					return;
				}
				this.componentType = SPClientSideComponentType.Unknown;
				this.componentTypeSet = false;
			}
		}

		// Token: 0x0600A97A RID: 43386 RVA: 0x004471B8 File Offset: 0x004453B8
		protected virtual void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
		{
			deepCopy.ManifestVersion = this.ManifestVersion;
			deepCopy.Id = this.Id;
			deepCopy.componentType = this.componentType;
			deepCopy.componentTypeSet = this.componentTypeSet;
		}

		// Token: 0x0400612A RID: 24874
		private SPClientSideComponentType componentType;

		// Token: 0x0400612B RID: 24875
		private bool componentTypeSet;
	}
}
