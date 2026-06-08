using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Microsoft.SharePoint.DocumentPreview;

internal struct PreviewImage
{
	internal ImageFormat PreviewImageFormat;

	internal Stream PreviewImageStream;

	internal Size PreviewImageSize;

	internal ImageProperties SourceImageProperties;
}
