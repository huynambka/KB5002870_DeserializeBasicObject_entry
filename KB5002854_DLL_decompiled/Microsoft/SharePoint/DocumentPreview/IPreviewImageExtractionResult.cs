using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Microsoft.SharePoint.DocumentPreview;

internal interface IPreviewImageExtractionResult : IDisposable
{
	Stream PreviewImageStream { get; }

	Size PreviewImageSize { get; }

	ImageFormat PreviewImageFormat { get; }

	string[] SlideIds { get; }
}
