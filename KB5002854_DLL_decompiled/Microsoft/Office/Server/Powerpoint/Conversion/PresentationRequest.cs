using System;
using System.IO;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

public sealed class PresentationRequest : Request
{
	public PresentationRequest(Stream input, string extension, Stream output)
		: this(input, extension, PresentationType.Default, output)
	{
	}

	public PresentationRequest(Stream input, string extension, PresentationType type, Stream output)
		: base(input, extension, GetViewFormat(type), null, output)
	{
	}//IL_0004: Unknown result type (might be due to invalid IL or missing references)


	private static ViewFormat GetViewFormat(PresentationType type)
	{
		return (ViewFormat)(type switch
		{
			PresentationType.Default => 15, 
			PresentationType.Ppsx => 33, 
			PresentationType.Potx => 34, 
			PresentationType.PptxStrict => 35, 
			_ => throw new ArgumentOutOfRangeException("type"), 
		});
	}
}
