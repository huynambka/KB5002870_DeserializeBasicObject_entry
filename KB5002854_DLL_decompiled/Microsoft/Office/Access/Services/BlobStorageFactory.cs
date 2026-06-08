using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services;

internal class BlobStorageFactory
{
	internal class BlankBlobStorage : IBlobStorage
	{
		public void Add(Stream dataStream, string blobName, string containerName, NameValueCollection metadata)
		{
		}

		public void Get(Stream dataStream, string blobName, string containerName)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not retrieve blob '{0}' in container '{1}' from storage", new object[2] { blobName, containerName }));
		}

		public void Copy(string sourceBlobName, string targetBlobName, string sourceContainerName, string targetContainerName)
		{
		}

		public void Delete(string blobName, string containerName)
		{
		}

		public IEnumerable<IBlobProperties> GetAllBlobProperties()
		{
			throw new InvalidOperationException("Could not retrieve blob properties from storage");
		}

		public IEnumerable<IBlobProperties> GetAllBlobProperties(string containerName)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not retrieve blob properties in container '{0}' from storage", new object[1] { containerName }));
		}

		public IBlobProperties GetBlobProperties(string containerName, string blobName)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not retrieve blob properties of '{0}' in container '{1}' from storage", new object[2] { blobName, containerName }));
		}

		public bool ContainerExists(string containerName)
		{
			return false;
		}

		public bool BlobExists(string containerName, string blobName)
		{
			return false;
		}
	}

	public static IBlobStorage Create(BlobStorageType type, params NetworkCredential[] credentials)
	{
		if (credentials == null || credentials.Length == 0)
		{
			throw new ArgumentException("Cannot create blob storage with no account credentials");
		}
		return Create(type, new Queue<NetworkCredential>(credentials));
	}

	internal static IBlobStorage Create(BlobStorageType type, NetworkCredential credential, IBlobStorage secondaryStorage)
	{
		return ApplicationHost.GetBlobStorage(type, credential, secondaryStorage);
	}

	internal static IBlobStorage Create(BlobStorageType type, Queue<NetworkCredential> credentials)
	{
		if (credentials.Count > 0)
		{
			NetworkCredential credential = credentials.Dequeue();
			IBlobStorage secondaryStorage = Create(type, credentials);
			return Create(type, credential, secondaryStorage);
		}
		return new BlankBlobStorage();
	}
}
