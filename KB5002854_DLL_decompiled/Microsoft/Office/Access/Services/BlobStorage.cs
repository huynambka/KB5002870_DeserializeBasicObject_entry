using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal abstract class BlobStorage : IBlobStorage
{
	private const int MaxRetryCount = 3;

	private readonly IBlobStorage m_secondaryStorage;

	private readonly NetworkCredential m_credential;

	protected IBlobStorage Secondary => m_secondaryStorage;

	protected NetworkCredential Credential => m_credential;

	protected string Name => Credential.UserName;

	protected abstract BlobStorageType Type { get; }

	protected BlobStorage(NetworkCredential credential, IBlobStorage secondaryStorage)
	{
		m_credential = credential;
		m_secondaryStorage = secondaryStorage;
	}

	public void Add(Stream dataStream, string blobName, string containerName, NameValueCollection metadata)
	{
		Execute(BlobStorageOperationType.Add, blobName, containerName, delegate
		{
			AddInternal(dataStream, blobName, containerName, metadata);
		});
		Secondary.Add(dataStream, blobName, containerName, metadata);
	}

	public void Get(Stream dataStream, string blobName, string containerName)
	{
		try
		{
			Execute(BlobStorageOperationType.Get, blobName, containerName, delegate
			{
				GetInternal(dataStream, blobName, containerName);
			});
		}
		catch
		{
			Secondary.Get(dataStream, blobName, containerName);
		}
	}

	public void Copy(string sourceBlobName, string targetBlobName, string sourceContainerName, string targetContainerName)
	{
		Execute(BlobStorageOperationType.Copy, targetBlobName, targetContainerName, delegate
		{
			CopyInternal(sourceBlobName, targetBlobName, sourceContainerName, targetContainerName);
		});
		Secondary.Copy(sourceBlobName, targetBlobName, sourceContainerName, targetContainerName);
	}

	public void Delete(string blobName, string containerName)
	{
		Execute(BlobStorageOperationType.Delete, blobName, containerName, delegate
		{
			DeleteInternal(blobName, containerName);
		});
		Secondary.Delete(blobName, containerName);
	}

	public abstract IEnumerable<IBlobProperties> GetAllBlobProperties();

	public abstract IEnumerable<IBlobProperties> GetAllBlobProperties(string containerName);

	public abstract IBlobProperties GetBlobProperties(string containerName, string blobName);

	public abstract bool ContainerExists(string containerName);

	public abstract bool BlobExists(string containerName, string blobName);

	protected abstract void AddInternal(Stream dataStream, string blobName, string containerName, NameValueCollection metadata);

	protected abstract void GetInternal(Stream dataStream, string blobName, string containerName);

	protected abstract void CopyInternal(string sourceBlobName, string targetBlobName, string sourceContainerName, string targetContainerName);

	protected abstract void DeleteInternal(string blobName, string containerName);

	protected virtual void Execute(BlobStorageOperationType operationType, string blobName, string containerName, Action operation)
	{
		ULS.SendTraceTag(6635863u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "BlobStorage.{0}: Blob='{1}'; Container='{2}'; Type='{3}'; AccountName='{4}'. Start.", operationType, blobName, containerName, Type.ToString(), Name);
		int num = 0;
		Exception ex = null;
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.BlobStorage, operationType))
		{
			monitoredScopeToLogResponseData.AppendNote("StorageType", Type.ToString());
			monitoredScopeToLogResponseData.AppendNote("StorageAccount", Name);
			monitoredScopeToLogResponseData.AppendNote("Container", containerName);
			monitoredScopeToLogResponseData.AppendNote("Blob", blobName);
			while (++num <= 3)
			{
				try
				{
					operation();
					ULS.SendTraceTag(6635864u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "BlobStorage.{0}: Blob='{1}'; Container='{2}'; Type='{3}'; AccountName='{4}'. End.", operationType, blobName, containerName, Type.ToString(), Name);
					return;
				}
				catch (Exception ex2)
				{
					ex = ex2;
					ULS.SendTraceTag(6635865u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "BlobStorage.{0}: Failed on attempt {1} with Exception: {{{2}}}", operationType, num, ex2);
				}
			}
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
		ULS.SendTraceTag(6635866u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "BlobStorage.{0}: Blob='{1}'; Container='{2}'; Type='{3}'; AccountName='{4}'. Failed all '{5}' attempts to perform operation. Returning Exception: {{{6}}}", operationType, blobName, containerName, Type.ToString(), Name, 3, ex);
		throw new BlobStorageException(ex);
	}
}
