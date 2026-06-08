using System;
using System.IO;
using System.ServiceModel;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[MessageContract]
internal class StreamConversionRequest
{
	[MessageHeader]
	public Guid Id { get; private set; }

	[MessageHeader]
	public ViewFormat Format { get; private set; }

	[MessageBodyMember(Order = 1)]
	public Stream InputData { get; private set; }

	[MessageHeader]
	public string FileExtension { get; private set; }

	[MessageHeader]
	public ConversionSettings Settings { get; private set; }

	public StreamConversionRequest()
	{
	}

	public StreamConversionRequest(Stream data, string extension, ViewFormat format, ConversionSettings settings)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Id = Guid.NewGuid();
		InputData = data;
		FileExtension = extension;
		Format = format;
		Settings = settings;
	}

	public override string ToString()
	{
		return Id.ToString();
	}
}
