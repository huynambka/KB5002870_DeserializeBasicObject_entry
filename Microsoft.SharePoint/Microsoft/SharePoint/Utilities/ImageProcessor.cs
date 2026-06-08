using System;
using System.Drawing;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021D4 RID: 8660
	internal static class ImageProcessor
	{
		// Token: 0x0601545D RID: 87133 RVA: 0x00831600 File Offset: 0x0082F800
		internal static void RecolorImage(Bitmap original, ref Bitmap output, ImageOperations operation, ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
		{
			switch (operation)
			{
			case ImageOperations.Monotone:
				ThmxTheme.RecolorImageMonotone(original, ref output, ria, theme);
				return;
			case ImageOperations.Duotone:
				ThmxTheme.RecolorImageDuotone(original, ref output, ria, theme);
				return;
			default:
				return;
			}
		}
	}
}
