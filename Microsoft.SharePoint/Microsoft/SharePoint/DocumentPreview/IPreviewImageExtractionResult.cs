using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019EF RID: 6639
	internal interface IPreviewImageExtractionResult : IDisposable
	{
		// Token: 0x170052E8 RID: 21224
		// (get) Token: 0x06010BB3 RID: 68531
		Stream PreviewImageStream { get; }

		// Token: 0x170052E9 RID: 21225
		// (get) Token: 0x06010BB4 RID: 68532
		Size PreviewImageSize { get; }

		// Token: 0x170052EA RID: 21226
		// (get) Token: 0x06010BB5 RID: 68533
		ImageFormat PreviewImageFormat { get; }

		// Token: 0x170052EB RID: 21227
		// (get) Token: 0x06010BB6 RID: 68534
		string[] SlideIds { get; }
	}
}
