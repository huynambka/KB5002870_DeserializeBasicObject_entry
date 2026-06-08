using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019FB RID: 6651
	[DataContract]
	public sealed class PreviewMetadataInfo
	{
		// Token: 0x06010C1F RID: 68639 RVA: 0x0067C148 File Offset: 0x0067A348
		public PreviewMetadataInfo(PreviewImageMetadataInfo[] previewImages, string metadataToken)
		{
			if (previewImages == null)
			{
				throw new ArgumentNullException("previewImages");
			}
			this.previewImages = previewImages;
			this.metadataToken = metadataToken;
		}

		// Token: 0x170052FE RID: 21246
		// (get) Token: 0x06010C20 RID: 68640 RVA: 0x0067C16C File Offset: 0x0067A36C
		public IReadOnlyList<PreviewImageMetadataInfo> PreviewImages
		{
			get
			{
				return this.previewImages;
			}
		}

		// Token: 0x170052FF RID: 21247
		// (get) Token: 0x06010C21 RID: 68641 RVA: 0x0067C174 File Offset: 0x0067A374
		public string MetadataToken
		{
			get
			{
				return this.metadataToken;
			}
		}

		// Token: 0x0400ABD6 RID: 43990
		[DataMember]
		private readonly PreviewImageMetadataInfo[] previewImages;

		// Token: 0x0400ABD7 RID: 43991
		[DataMember]
		private readonly string metadataToken;
	}
}
