using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal abstract class ConciseFileInfo
{
	public SqlSession SqlSession { get; private set; }

	public Guid ContentDatabaseId { get; private set; }

	public Guid SiteId { get; private set; }

	public Guid DocId { get; private set; }

	internal SPRbsCollectionId RbsCollectionId => SPRbsCollectionId.Invalid;

	public bool SiteHasSiteKeyEnabled { get; private set; }

	public static ConciseFileInfo Get(SPFile spFile)
	{
		return new ConciseFileInfoFromSPFile(spFile);
	}

	public static ConciseFileInfo Get(SqlSession sqlSession, ref SPFileInfo spFileInfo)
	{
		return new ConciseFileInfoFromSPFileInfo(sqlSession, ref spFileInfo);
	}

	protected ConciseFileInfo(SqlSession sqlSession, Guid contentDatabaseId, Guid siteId, Guid docId, bool siteHasSiteKeyEnabled)
	{
		SqlSession = sqlSession;
		ContentDatabaseId = contentDatabaseId;
		SiteId = siteId;
		DocId = docId;
		SiteHasSiteKeyEnabled = siteHasSiteKeyEnabled;
	}

	public abstract ConciseFileStateInfo GetConciseFileStateInfo(PartitionDefinition partition);
}
