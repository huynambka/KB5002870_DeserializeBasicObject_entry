using System.IO;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

public sealed class PictureRequest : Request
{
	public PictureRequest(Stream input, string extension, PictureFormat format, Stream output)
		: base(input, extension, (ViewFormat)14, new PictureSettings(format), output)
	{
	}
}
