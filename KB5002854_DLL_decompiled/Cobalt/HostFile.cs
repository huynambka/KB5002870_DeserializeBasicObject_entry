using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.BlobStorage;

namespace Cobalt;

public abstract class HostFile
{
	public abstract ArrayGuid Id { get; }

	public virtual string ResourceId => Id.ToString();

	public abstract string Url { get; }

	public virtual string WebUrl => null;

	public abstract FileType FileType { get; }

	public virtual bool DisableCoauthoring => false;

	public abstract BlobStore MrtStore { get; }

	public virtual CobaltFilePartition.Schema BlobSchema => CobaltFilePartition.Schema.ShreddedCobalt;

	public virtual bool? CellSchemaIsGenericFdaHint => null;

	public virtual bool IsMrtPlaceHolder => false;

	public virtual string Etag => null;

	public virtual bool Exists
	{
		get
		{
			QueryFileExists queryFileExists = new QueryFileExists();
			ExecuteQuery(queryFileExists);
			return queryFileExists.Exists;
		}
	}

	public virtual FileCheckOutInfo CheckOutInfo
	{
		get
		{
			QueryFileCheckOutInfo queryFileCheckOutInfo = new QueryFileCheckOutInfo();
			ExecuteQuery(queryFileCheckOutInfo);
			return queryFileCheckOutInfo.FileCheckOutInfo;
		}
	}

	public virtual FileLock Lock
	{
		get
		{
			QueryFileLock queryFileLock = new QueryFileLock();
			ExecuteQuery(queryFileLock);
			return queryFileLock.FileLock;
		}
	}

	public virtual void RefreshCoherentView()
	{
	}

	public void ExecuteQuery(params HostFileQuery[] queries)
	{
		ExecuteQuery((IEnumerable<HostFileQuery>)queries);
	}

	public abstract void ExecuteQuery(IEnumerable<HostFileQuery> queries);

	public void ExecuteQuery(params HostMetadataStore.Query[] queries)
	{
		ExecuteQuery((IEnumerable<HostMetadataStore.Query>)queries);
	}

	public abstract void ExecuteQuery(IEnumerable<HostMetadataStore.Query> queries);

	public abstract HostFileUpdate CreateUpdate(FilePartitionId filePartitionId);

	public virtual CobaltStorage GetCobaltStorage()
	{
		throw new NotImplementedException();
	}

	public virtual RequestProcessor WrapRequestProcessor(RequestProcessor requestProcessor)
	{
		return requestProcessor;
	}

	public virtual string GetSuggestedUniqueFilename()
	{
		return null;
	}

	public abstract void Rename(string newFileName, string destinationFolderResourceId, LockId? lockId, ArrayGuid? originatorId);

	public abstract void Delete(LockId? lockId);
}
