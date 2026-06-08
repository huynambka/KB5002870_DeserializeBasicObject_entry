using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A0B RID: 6667
	internal struct PreviewImage
	{
		// Token: 0x0400ABFE RID: 44030
		internal ImageFormat PreviewImageFormat;

		// Token: 0x0400ABFF RID: 44031
		internal Stream PreviewImageStream;

		// Token: 0x0400AC00 RID: 44032
		internal Size PreviewImageSize;

		// Token: 0x0400AC01 RID: 44033
		internal ImageProperties SourceImageProperties;
	}
}
