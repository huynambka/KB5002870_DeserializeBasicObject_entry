using System;
using System.Linq;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFileStreamStoreDataSource : ISPFileStreamStoreDataSource
{
	private SPBasePermissions m_perms;

	private int? m_userId = null;

	private SPRbsCollectionId m_rbsId = SPRbsCollectionId.Invalid;

	private Guid m_dbId = Guid.Empty;

	private Guid m_siteId = Guid.Empty;

	private Guid m_docId = Guid.Empty;

	private Guid m_parentId = Guid.Empty;

	private int m_histVer = -1;

	private SPFileLevel m_lvl;

	private int? m_contVer = null;

	private bool m_fileExists;

	private long m_nextBSNContent = 1L;

	private long m_nextBSNContentAlloc = 1L;

	private long m_nextMetadataBSN = 1L;

	private long m_nextPreviewBSN = 1L;

	private long m_nextDocVizBSN = 1L;

	private long m_nextDurableStreamMetadataBSN = 1L;

	private long m_nextCoauthMetadataBSN = 1L;

	private SPFileStreamSchema m_sourceSchm = SPFileStreamSchema.Unknown;

	private SqlSession m_sess;

	private string m_servRelUrl;

	private string m_fileExtension;

	private long m_oldstreamLen;

	private byte[] m_acceptablePartitions;

	private bool m_siteHasSiteKeyEnabled;

	public long ContentAllocBsn => m_nextBSNContentAlloc;

	public long PreviewAllocBsn
	{
		get
		{
			throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
		}
	}

	public long OldStreamLength => m_oldstreamLen;

	public string ServerRelativeUrl => m_servRelUrl;

	public string FileExtension => m_fileExtension;

	public SPBasePermissions EffectivePermMask => m_perms;

	public int? UserId => m_userId;

	public string UserName => null;

	public SPRbsCollectionId RbsCollectionId => m_rbsId;

	public Guid DatabaseId => m_dbId;

	public Guid SiteId => m_siteId;

	public Guid DocId => m_docId;

	public Guid ParentId => m_parentId;

	public int HistVersion => m_histVer;

	public SPFileLevel Level => m_lvl;

	public int? ContentVersion => m_contVer;

	public bool FileExists => m_fileExists;

	public SPFileStreamSchema StreamSchema => m_sourceSchm;

	public SqlSession SqlSession => m_sess;

	public bool SiteHasSiteKeyEnabled => m_siteHasSiteKeyEnabled;

	internal SPFileStreamStoreDataSource(Guid databaseId)
	{
		m_dbId = databaseId;
		m_acceptablePartitions = new byte[0];
	}

	internal SPFileStreamStoreDataSource(Guid databaseId, Guid siteId, Guid parentId, Guid docId, string servRelUrl, string fileExtension, long oldStreamLen, int histVersion, SPFileLevel level, int? contentVersion, bool fileExists, long nextBSNContent, long nextBSNContentAlloc, long nextMetadataBSN, long nextPreviewBSN, long nextDocVizBSN, long nextDurableStreamMetadataBSN, long nextCoauthMetadataBSN, SPFileStreamSchema sourceSchema, SPRbsCollectionId rbsCollId, int? userId, SPBasePermissions perms, SqlSession session, byte[] acceptablePartitions, bool siteHasSiteKeyEnabled)
	{
		if (acceptablePartitions == null)
		{
			throw new ArgumentNullException("acceptablePartitions");
		}
		m_dbId = databaseId;
		m_siteId = siteId;
		m_docId = docId;
		m_parentId = parentId;
		m_histVer = histVersion;
		m_lvl = level;
		m_contVer = contentVersion;
		m_fileExists = fileExists;
		m_nextBSNContent = nextBSNContent;
		m_nextBSNContentAlloc = nextBSNContentAlloc;
		m_nextMetadataBSN = nextMetadataBSN;
		m_nextPreviewBSN = nextPreviewBSN;
		m_nextDocVizBSN = nextDocVizBSN;
		m_nextDurableStreamMetadataBSN = nextDurableStreamMetadataBSN;
		m_nextCoauthMetadataBSN = nextCoauthMetadataBSN;
		m_sourceSchm = sourceSchema;
		m_rbsId = rbsCollId;
		m_userId = userId;
		m_perms = perms;
		m_sess = session;
		m_servRelUrl = servRelUrl;
		m_fileExtension = fileExtension;
		m_oldstreamLen = oldStreamLen;
		m_acceptablePartitions = acceptablePartitions;
		m_siteHasSiteKeyEnabled = siteHasSiteKeyEnabled;
	}

	public bool DoesSupportPartition(byte partition)
	{
		if (m_acceptablePartitions != null)
		{
			return m_acceptablePartitions.Contains(partition);
		}
		return false;
	}

	public SPFileStreamStore CreateFileStreamStoreForContentAlloc(bool initedFromNativeCode)
	{
		return new SPFileStreamStore(PartitionDefinition.ContentAlloc.SqlId, this, initedFromNativeCode);
	}

	public SPFileStreamStore CreateFileStreamStoreForPreviewAlloc(bool initedFromNativeCode)
	{
		throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
	}

	public ExpectedStoreAccess GetExpectedAccess()
	{
		return ExpectedStoreAccess.FullAccess;
	}

	public long GetCurrentStoreBSN(byte partition)
	{
		if (partition == PartitionDefinition.Content.SqlId)
		{
			return m_nextBSNContent;
		}
		if (partition == PartitionDefinition.ContentAlloc.SqlId)
		{
			return m_nextBSNContentAlloc;
		}
		if (partition == PartitionDefinition.Preview.SqlId)
		{
			return m_nextPreviewBSN;
		}
		if (partition == PartitionDefinition.DocVizPreview.SqlId)
		{
			return m_nextDocVizBSN;
		}
		if (partition == PartitionDefinition.DurableStreamMetadata.SqlId)
		{
			return m_nextDurableStreamMetadataBSN;
		}
		if (partition == PartitionDefinition.CoauthSignallingData.SqlId)
		{
			return m_nextCoauthMetadataBSN;
		}
		if (partition == PartitionDefinition.DeprecatedPreview.SqlId)
		{
			return m_nextMetadataBSN;
		}
		throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
	}

	public void UpdateBSN(long newCurrentStoreBSN, byte partition)
	{
		if (!m_acceptablePartitions.Contains(partition))
		{
			throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
		}
		if (partition == PartitionDefinition.Content.SqlId)
		{
			m_nextBSNContent = newCurrentStoreBSN;
			m_nextBSNContentAlloc = newCurrentStoreBSN;
			return;
		}
		if (partition == PartitionDefinition.ContentAlloc.SqlId)
		{
			m_nextBSNContentAlloc = newCurrentStoreBSN;
			return;
		}
		if (partition == PartitionDefinition.Preview.SqlId)
		{
			m_nextPreviewBSN = newCurrentStoreBSN;
			return;
		}
		if (partition == PartitionDefinition.DocVizPreview.SqlId)
		{
			m_nextDocVizBSN = newCurrentStoreBSN;
			return;
		}
		if (partition == PartitionDefinition.DurableStreamMetadata.SqlId)
		{
			m_nextDurableStreamMetadataBSN = newCurrentStoreBSN;
			return;
		}
		if (partition == PartitionDefinition.CoauthSignallingData.SqlId)
		{
			m_nextCoauthMetadataBSN = newCurrentStoreBSN;
			return;
		}
		if (partition == PartitionDefinition.DeprecatedPreview.SqlId)
		{
			m_nextMetadataBSN = newCurrentStoreBSN;
			return;
		}
		throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
	}
}
