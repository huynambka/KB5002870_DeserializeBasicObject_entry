using System;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A12 RID: 6674
	public static class PreviewStreamConstants
	{
		// Token: 0x06010C8A RID: 68746 RVA: 0x0067EC7C File Offset: 0x0067CE7C
		internal static uint GetPreviewStreamIndex(uint imageIndex, PreviewImageResolution resolution)
		{
			return PreviewStreamConstants.GetPreviewStreamIndex(imageIndex, PreviewStreamConstants.GetPreviewIndexFromResolution(resolution));
		}

		// Token: 0x06010C8B RID: 68747 RVA: 0x0067EC8C File Offset: 0x0067CE8C
		private static uint GetPreviewStreamIndex(uint imageIndex, int resolutionIndex)
		{
			if (imageIndex >= 10000U)
			{
				throw new ArgumentOutOfRangeException("imageIndex");
			}
			if (resolutionIndex < 0 || resolutionIndex >= 100)
			{
				throw new ArgumentOutOfRangeException("resolutionIndex");
			}
			long num = (long)(10000 * resolutionIndex);
			if (num < 0L)
			{
				throw new ArgumentOutOfRangeException("resolutionIndex");
			}
			return (uint)(num + (long)((ulong)imageIndex));
		}

		// Token: 0x06010C8C RID: 68748 RVA: 0x0067ECE0 File Offset: 0x0067CEE0
		public static PreviewImageResolution GetResolutionFromStreamIndex(uint streamIndex)
		{
			int num = (int)(streamIndex / 10000U);
			if (num < 0 || num >= 100 || !typeof(PreviewImageResolution).IsEnumDefined(num))
			{
				throw new ArgumentOutOfRangeException("streamIndex");
			}
			return (PreviewImageResolution)num;
		}

		// Token: 0x06010C8D RID: 68749 RVA: 0x0067ED21 File Offset: 0x0067CF21
		public static uint GetImageIndexFromStreamIndex(uint streamIndex)
		{
			if (streamIndex >= 1000000U)
			{
				throw new ArgumentOutOfRangeException("streamIndex");
			}
			return streamIndex % 10000U;
		}

		// Token: 0x06010C8E RID: 68750 RVA: 0x0067ED40 File Offset: 0x0067CF40
		internal static PreviewImageResolution GetBestResolution(int width, int height)
		{
			PreviewImageResolution previewImageResolution = PreviewImageResolution.Width300;
			foreach (object obj in Enum.GetValues(typeof(PreviewImageResolution)))
			{
				PreviewImageResolution previewImageResolution2 = (PreviewImageResolution)obj;
				if (previewImageResolution2 != PreviewImageResolution.Original && Math.Abs(PreviewStreamConstants.GetPreviewMaxWidthFromResolution(previewImageResolution2) - width) + Math.Abs(PreviewStreamConstants.GetPreviewMaxWidthFromResolution(previewImageResolution2) - height) < Math.Abs(PreviewStreamConstants.GetPreviewMaxWidthFromResolution(previewImageResolution) - width) + Math.Abs(PreviewStreamConstants.GetPreviewMaxWidthFromResolution(previewImageResolution) - height))
				{
					previewImageResolution = previewImageResolution2;
				}
			}
			return previewImageResolution;
		}

		// Token: 0x06010C8F RID: 68751 RVA: 0x0067EDDC File Offset: 0x0067CFDC
		internal static int GetPreviewMaxWidthFromResolution(PreviewImageResolution resolution)
		{
			switch (resolution)
			{
			case PreviewImageResolution.Width300:
				return 300;
			case PreviewImageResolution.Width480:
				return 480;
			case PreviewImageResolution.Width750:
				return 750;
			case PreviewImageResolution.Width1024:
				return 1024;
			case PreviewImageResolution.Width1600:
				return 1600;
			case PreviewImageResolution.Width2560:
				return 2560;
			default:
				throw new ArgumentOutOfRangeException("resolution");
			}
		}

		// Token: 0x06010C90 RID: 68752 RVA: 0x0067EE3C File Offset: 0x0067D03C
		internal static int GetPreviewIndexFromResolution(PreviewImageResolution resolution)
		{
			switch (resolution)
			{
			case PreviewImageResolution.Width300:
				return 0;
			case PreviewImageResolution.Width480:
				return 1;
			case PreviewImageResolution.Width750:
				return 2;
			case PreviewImageResolution.Width1024:
				return 3;
			case PreviewImageResolution.Width1600:
				return 4;
			case PreviewImageResolution.Width2560:
				return 5;
			case PreviewImageResolution.Original:
				return 6;
			default:
				throw new ArgumentOutOfRangeException("resolution");
			}
		}

		// Token: 0x0400AC1F RID: 44063
		internal const uint StreamIndex_PreviewImage_Start = 0U;

		// Token: 0x0400AC20 RID: 44064
		internal const int MaxPreviewImagesPerDocument = 10000;

		// Token: 0x0400AC21 RID: 44065
		internal const int MaxDifferentResolutions = 100;
	}
}
