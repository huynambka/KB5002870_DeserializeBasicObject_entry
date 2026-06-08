using System.IO;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

public sealed class XpsRequest : Request
{
	public XpsRequest(Stream input, string extension, Stream output)
		: this(input, extension, new FixedFormatSettings(), output)
	{
	}

	public XpsRequest(Stream input, string extension, FixedFormatSettings settings, Stream output)
		: base(input, extension, (ViewFormat)4, settings, output)
	{
	}
}
