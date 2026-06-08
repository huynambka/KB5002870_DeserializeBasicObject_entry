using System.Drawing;

namespace Microsoft.SharePoint.Utilities;

internal static class ImageProcessor
{
	internal static void RecolorImage(Bitmap original, ref Bitmap output, ImageOperations operation, ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
	{
		switch (operation)
		{
		case ImageOperations.Monotone:
			ThmxTheme.RecolorImageMonotone(original, ref output, ria, theme);
			break;
		case ImageOperations.Duotone:
			ThmxTheme.RecolorImageDuotone(original, ref output, ria, theme);
			break;
		}
	}
}
