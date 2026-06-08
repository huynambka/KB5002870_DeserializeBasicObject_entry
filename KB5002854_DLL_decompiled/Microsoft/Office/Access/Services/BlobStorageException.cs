using System;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class BlobStorageException : Exception
{
	internal BlobStorageException(Exception innerException)
		: base(innerException.Message, innerException)
	{
	}
}
