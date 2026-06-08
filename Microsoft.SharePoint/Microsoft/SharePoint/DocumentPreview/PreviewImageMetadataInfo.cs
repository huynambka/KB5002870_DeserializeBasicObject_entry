using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019FC RID: 6652
	[DataContract]
	public sealed class PreviewImageMetadataInfo
	{
		// Token: 0x06010C22 RID: 68642 RVA: 0x0067C17C File Offset: 0x0067A37C
		internal PreviewImageMetadataInfo(int previewImageWidth, int previewImageHeight, PreviewImageSource previewImageSource)
		{
			this.previewImageHeight = previewImageHeight;
			this.previewImageWidth = previewImageWidth;
			this.previewImageSource = previewImageSource;
		}

		// Token: 0x17005300 RID: 21248
		// (get) Token: 0x06010C23 RID: 68643 RVA: 0x0067C199 File Offset: 0x0067A399
		public int PreviewImageHeight
		{
			get
			{
				return this.previewImageHeight;
			}
		}

		// Token: 0x17005301 RID: 21249
		// (get) Token: 0x06010C24 RID: 68644 RVA: 0x0067C1A1 File Offset: 0x0067A3A1
		public int PreviewImageWidth
		{
			get
			{
				return this.previewImageWidth;
			}
		}

		// Token: 0x17005302 RID: 21250
		// (get) Token: 0x06010C25 RID: 68645 RVA: 0x0067C1A9 File Offset: 0x0067A3A9
		public PreviewImageSource PreviewImageSource
		{
			get
			{
				return this.previewImageSource;
			}
		}

		// Token: 0x06010C26 RID: 68646 RVA: 0x0067C1B1 File Offset: 0x0067A3B1
		public string GetHashAsBase64String()
		{
			if (this.hash == null)
			{
				this.hash = PreviewImageMetadataInfo.GetHashAsBase64String(this.PreviewImageWidth, this.PreviewImageHeight, this.PreviewImageSource);
			}
			return this.hash;
		}

		// Token: 0x06010C27 RID: 68647 RVA: 0x0067C1DE File Offset: 0x0067A3DE
		internal static string GetNoPreviewMetadataToken()
		{
			return PreviewImageMetadataInfo.GetHashAsBase64String(PreviewImageMetadataInfo.NoPreviewMetadata.PreviewImageWidth, PreviewImageMetadataInfo.NoPreviewMetadata.PreviewImageHeight, PreviewImageMetadataInfo.NoPreviewMetadata.PreviewImageSource);
		}

		// Token: 0x06010C28 RID: 68648 RVA: 0x0067C204 File Offset: 0x0067A404
		internal static string GetHashAsBase64String(int width, int height, PreviewImageSource source)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}x{1}x{2}", new object[]
			{
				width,
				height,
				(int)source
			});
		}

		// Token: 0x06010C29 RID: 68649 RVA: 0x0067C244 File Offset: 0x0067A444
		internal static PreviewImageMetadataInfo[] FromString(string s)
		{
			string[] array = s.Split(new char[] { 'y' });
			PreviewImageMetadataInfo[] array2 = new PreviewImageMetadataInfo[array.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					array2[i] = PreviewImageMetadataInfo.NoPreviewMetadata;
				}
				else
				{
					string[] array3 = array[i].Split(new char[] { 'x' });
					array2[i] = new PreviewImageMetadataInfo(Convert.ToInt32(array3[0]), Convert.ToInt32(array3[1]), (PreviewImageSource)Enum.Parse(typeof(PreviewImageSource), array3[2]));
				}
			}
			return array2;
		}

		// Token: 0x0400ABD8 RID: 43992
		internal const char PreviewImageMetadataSeparator = 'y';

		// Token: 0x0400ABD9 RID: 43993
		[DataMember]
		private readonly int previewImageHeight;

		// Token: 0x0400ABDA RID: 43994
		[DataMember]
		private readonly int previewImageWidth;

		// Token: 0x0400ABDB RID: 43995
		[DataMember]
		private readonly PreviewImageSource previewImageSource;

		// Token: 0x0400ABDC RID: 43996
		private string hash;

		// Token: 0x0400ABDD RID: 43997
		internal static readonly PreviewImageMetadataInfo NoPreviewMetadata = new PreviewImageMetadataInfo(-1, -1, PreviewImageSource.ImageSourceUnknown);
	}
}
