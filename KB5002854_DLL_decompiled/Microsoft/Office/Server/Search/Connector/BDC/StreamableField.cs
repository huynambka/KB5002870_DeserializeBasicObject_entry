using System.IO;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class StreamableField : IStreamableField
{
	private string streamAccessorName;

	private string extension;

	private string contentType;

	private IEntityInstance entityInstance;

	public string Extension => extension;

	public string ContentType => contentType;

	internal StreamableField(IEntityInstance entityInstance, IStreamableFieldDescriptor streamableFieldDescriptor, string extension, string contentType)
	{
		Util.EnsureNotNull("entityInstance", entityInstance);
		Util.EnsureNotNull("streamableFieldDescriptor", streamableFieldDescriptor);
		this.entityInstance = entityInstance;
		streamAccessorName = streamableFieldDescriptor.StreamAccessorName;
		this.extension = extension;
		this.contentType = contentType;
		if (string.IsNullOrEmpty(extension) && string.IsNullOrEmpty(contentType))
		{
			if (streamableFieldDescriptor.HasMimeType)
			{
				this.contentType = streamableFieldDescriptor.MimeType;
			}
			else
			{
				this.extension = "txt";
			}
		}
	}

	public Stream Open()
	{
		return ((IInstance)entityInstance).GetStreamableField(streamAccessorName).GetData();
	}
}
