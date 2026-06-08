using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFileStoreSettings : SPAutoSerializingObject
{
	[Persisted]
	private int m_uploadBufferLength = 10;

	[Persisted]
	private int m_uploadBufferBlockSize = 12582912;

	[Persisted]
	private int m_memoryBudgetForTemporaryBufferAllocations = 16777216;

	[Persisted]
	private int m_alwaysInMemoryThresholdForTemporaryBufferAllocations = 1048576;

	[Persisted]
	private int m_thresholdForTrackingTemporaryBufferAllocations = 12288;

	[Persisted]
	private int m_streamPrefetchSize = 25165824;

	[Persisted]
	private int m_maxPerRequestParallelSqlBlobReads = 10;

	[Persisted]
	private int m_maxPerRequestParallelRbsBlobReads = 10;

	[Persisted]
	private int m_alternateStreamPrefetchSize = 16777216;

	[Persisted]
	private int m_blobIndexBranchingFactor = 800;

	[Persisted]
	private int m_blobIndexKeySize = 24;

	[Persisted]
	private int m_blobIndexValueSize = 82;

	[Persisted]
	private int m_sqlIndexBlobTargetSize = 65536;

	[Persisted]
	private int m_absIndexBlobTargetSize = 1048576;

	[Persisted]
	private int m_previewFlushGenerationNumber;

	public int UploadBufferLength
	{
		get
		{
			return m_uploadBufferLength;
		}
		set
		{
			m_uploadBufferLength = value;
		}
	}

	public int UploadBufferBlockSize
	{
		get
		{
			return m_uploadBufferBlockSize;
		}
		set
		{
			m_uploadBufferBlockSize = value;
		}
	}

	public int MemoryBudgetForTemporaryBufferAllocations
	{
		get
		{
			return m_memoryBudgetForTemporaryBufferAllocations;
		}
		set
		{
			m_memoryBudgetForTemporaryBufferAllocations = value;
		}
	}

	public int AlwaysInMemoryThresholdForTemporaryBufferAllocations
	{
		get
		{
			return m_alwaysInMemoryThresholdForTemporaryBufferAllocations;
		}
		set
		{
			m_alwaysInMemoryThresholdForTemporaryBufferAllocations = value;
		}
	}

	public int SizeThresholdForTrackingTemporaryBufferAllocations
	{
		get
		{
			return m_thresholdForTrackingTemporaryBufferAllocations;
		}
		set
		{
			m_thresholdForTrackingTemporaryBufferAllocations = value;
		}
	}

	public int StreamPrefetchSize
	{
		get
		{
			return m_streamPrefetchSize;
		}
		set
		{
			m_streamPrefetchSize = value;
		}
	}

	public int AlternateStreamPrefetchSize
	{
		get
		{
			return m_alternateStreamPrefetchSize;
		}
		set
		{
			m_alternateStreamPrefetchSize = value;
		}
	}

	public int MaxPerRequestParallelSqlBlobReads
	{
		get
		{
			return m_maxPerRequestParallelSqlBlobReads;
		}
		set
		{
			m_maxPerRequestParallelSqlBlobReads = value;
		}
	}

	public int MaxPerRequestParallelRbsBlobReads
	{
		get
		{
			return m_maxPerRequestParallelRbsBlobReads;
		}
		set
		{
			m_maxPerRequestParallelRbsBlobReads = value;
		}
	}

	public int BlobIndexBranchingFactor
	{
		get
		{
			return m_blobIndexBranchingFactor;
		}
		set
		{
			m_blobIndexBranchingFactor = value;
		}
	}

	public int BlobIndexKeySize
	{
		get
		{
			return m_blobIndexKeySize;
		}
		set
		{
			m_blobIndexKeySize = value;
		}
	}

	public int BlobIndexValueSize
	{
		get
		{
			return m_blobIndexValueSize;
		}
		set
		{
			m_blobIndexValueSize = value;
		}
	}

	public int SqlIndexBlobTargetSize
	{
		get
		{
			return m_sqlIndexBlobTargetSize;
		}
		set
		{
			m_sqlIndexBlobTargetSize = value;
		}
	}

	public int AbsIndexBlobTargetSize
	{
		get
		{
			return m_absIndexBlobTargetSize;
		}
		set
		{
			m_absIndexBlobTargetSize = value;
		}
	}

	public int PreviewStreamsFlushGenerationNumber
	{
		get
		{
			return m_previewFlushGenerationNumber;
		}
		set
		{
			m_previewFlushGenerationNumber = value;
		}
	}
}
