namespace Microsoft.BusinessData.Runtime;

public interface IStreamableFieldDescriptor
{
	string StreamAccessorName { get; }

	string MimeType { get; }

	bool HasMimeType { get; }
}
