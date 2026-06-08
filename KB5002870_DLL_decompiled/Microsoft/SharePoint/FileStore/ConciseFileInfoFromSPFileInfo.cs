using System;
using System.IO;
using Cobalt;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal class ConciseFileInfoFromSPFileInfo : ConciseFileInfo
{
	private readonly SPFileStreamSchema _streamSchema;

	private readonly long _contentLength;

	private readonly HostBlobStoreIds _contentHostBlobIds;

	private readonly string _serverRelativeUrl;

	private readonly bool _isNewFile;

	private readonly SPFileLevel _level;

	private readonly int _historicalVersion;

	private readonly Guid _parentId;

	private readonly bool _siteHasSiteKeyEnabled;

	private readonly int _userId;

	private readonly int _contentVersion;

	public ConciseFileInfoFromSPFileInfo(SqlSession sqlSession, ref SPFileInfo fileInfo)
		: base(sqlSession, fileInfo.databaseId, fileInfo.siteId, fileInfo.docId, SPUtility.GetBoolFromVariantBool(fileInfo.siteHasSiteKeyEnabled))
	{
		_streamSchema = (SPFileStreamSchema)fileInfo.streamSchema;
		_contentLength = fileInfo.oldStreamLen;
		_contentHostBlobIds = new HostBlobStoreIds((ulong)fileInfo.nextBSN, (ulong)((fileInfo.nextBSNAllocated > 0) ? fileInfo.nextBSNAllocated : fileInfo.nextBSN));
		_serverRelativeUrl = fileInfo.serverRelUrl;
		_isNewFile = fileInfo.fileExists <= 0;
		_level = (SPFileLevel)fileInfo.level;
		_historicalVersion = fileInfo.histVersion;
		_parentId = fileInfo.parentId;
		_siteHasSiteKeyEnabled = fileInfo.siteHasSiteKeyEnabled > 0;
		_userId = fileInfo.userId;
		_contentVersion = fileInfo.contentVer;
	}

	public override ConciseFileStateInfo GetConciseFileStateInfo(PartitionDefinition partition)
	{
		if (partition != PartitionDefinition.Content)
		{
			throw new NotSupportedException("Partition not supported");
		}
		return new ConciseFileStateInfo(this, _parentId, _level, _historicalVersion, partition, Path.GetFileName(_serverRelativeUrl), null, null, _serverRelativeUrl, _isNewFile, _contentHostBlobIds, _streamSchema, _contentLength, _siteHasSiteKeyEnabled, _userId, null, _contentVersion);
	}
}
