using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;

namespace Microsoft.Office.Access.Services;

public interface IBlobStorage
{
	void Add(Stream dataStream, string blobName, string containerName, NameValueCollection metadata);

	void Get(Stream dataStream, string blobName, string containerName);

	void Copy(string sourceBlobName, string targetBlobName, string sourceContainerName, string targetContainerName);

	void Delete(string blobName, string containerName);

	IEnumerable<IBlobProperties> GetAllBlobProperties();

	IEnumerable<IBlobProperties> GetAllBlobProperties(string containerName);

	IBlobProperties GetBlobProperties(string containerName, string blobName);

	bool ContainerExists(string containerName);

	bool BlobExists(string containerName, string blobName);
}
