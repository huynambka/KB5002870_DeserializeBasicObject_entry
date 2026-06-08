using System;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFileAsFileStreamStoreDataSource : ISPFileStreamStoreDataSource
{
	private SPFile m_file;

	private SPFileLevel? m_levelOverride;

	public long ContentAllocBsn => GetCurrentStoreBSN(PartitionDefinition.ContentAlloc.SqlId);

	public long PreviewAllocBsn => GetCurrentStoreBSN(PartitionDefinition.PreviewAlloc.SqlId);

	public long OldStreamLength => m_file.Length;

	public string ServerRelativeUrl => m_file.ServerRelativeUrl;

	public string FileExtension => SPUtility.GetUrlLeafExtension(m_file.ServerRelativeUrl);

	public SPBasePermissions EffectivePermMask => m_file.EffectiveRawPermissions;

	public int? UserId => m_file.Web.CurrentUser.ID;

	public string UserName => m_file.Web.CurrentUser.Name;

	public SPRbsCollectionId RbsCollectionId => m_file.Web.RbsCollectionId;

	public Guid DatabaseId => m_file.Web.Site.ContentDatabase.Id;

	public Guid SiteId => m_file.Web.Site.ID;

	public Guid DocId
	{
		get
		{
			if (!m_file.Exists)
			{
				return m_file.NewDocId;
			}
			return m_file.UniqueId;
		}
	}

	public Guid ParentId => m_file.ParentId;

	public int HistVersion => 0;

	public SPFileLevel Level => m_levelOverride ?? m_file.Level;

	public int? ContentVersion => m_file.ContentVersion;

	public bool FileExists => m_file.Exists;

	public SPFileStreamSchema StreamSchema => m_file.StreamSchema;

	public SqlSession SqlSession => m_file.Web.Site.SqlSession;

	public bool SiteHasSiteKeyEnabled => m_file.Web.Site.IsSiteKeyEnabled;

	internal SPFileAsFileStreamStoreDataSource(SPFile file, SPFileLevel? levelOverride = null)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		m_file = file;
		m_levelOverride = levelOverride;
	}

	public bool DoesSupportPartition(byte partition)
	{
		if (partition == PartitionDefinition.Content.SqlId)
		{
			return SPBITSSession.IsAddFragmentDirectEnabled;
		}
		return true;
	}

	public SPFileStreamStore CreateFileStreamStoreForContentAlloc(bool initedFromNativeCode)
	{
		return new SPFileStreamStore(PartitionDefinition.ContentAlloc.SqlId, new SPFileAsFileStreamStoreDataSource(m_file), initedFromNativeCode);
	}

	public SPFileStreamStore CreateFileStreamStoreForPreviewAlloc(bool initedFromNativeCode)
	{
		return new SPFileStreamStore(PartitionDefinition.PreviewAlloc.SqlId, new SPFileAsFileStreamStoreDataSource(m_file), initedFromNativeCode);
	}

	public ExpectedStoreAccess GetExpectedAccess()
	{
		return CobaltUtils.GetExpectedAccess(m_file);
	}

	public long GetCurrentStoreBSN(byte partition)
	{
		if (partition == PartitionDefinition.Content.SqlId)
		{
			return m_file.NextBSN;
		}
		if (partition == PartitionDefinition.ContentAlloc.SqlId)
		{
			return m_file.NextBSNAllocated;
		}
		if (partition == PartitionDefinition.Preview.SqlId)
		{
			return m_file.PreviewNextBSN;
		}
		if (partition == PartitionDefinition.PreviewAlloc.SqlId)
		{
			return m_file.PreviewNextBSNAlloc;
		}
		if (partition == PartitionDefinition.DocVizPreview.SqlId)
		{
			return m_file.DocVizNextBSN;
		}
		if (partition == PartitionDefinition.DurableStreamMetadata.SqlId)
		{
			return m_file.DurableStreamMetadataNextBSN;
		}
		if (partition == PartitionDefinition.CoauthSignallingData.SqlId)
		{
			return m_file.CoauthMetadataNextBSN;
		}
		return m_file.MetadataNextBSN;
	}

	public void UpdateBSN(long newCurrentStoreBSN, byte partition)
	{
		m_file.UpdateStaticProps(newCurrentStoreBSN, partition);
	}
}
