using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFileHistVerAlternateStreamSource : ISPFileAlternateStreamSourceInternal, ISPFileAlternateStreamSource
{
	private class AlternateStreamReadResultCache
	{
		private bool mIsDirty;

		private SPFileAlternateStreamReader mChainedReader;

		private SPFileAlternateStreamWriter mChainedWriter;

		internal AlternateStreamReadResultCache(SPFileAlternateStreamReader reader, SPFileAlternateStreamWriter writer)
		{
			if (reader == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120212u, ULSCat.msoulscat_WSS_Files, "reader", typeof(ArgumentNullException));
			}
			if (writer == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120213u, ULSCat.msoulscat_WSS_Files, "writer", typeof(ArgumentNullException));
			}
			mChainedReader = reader;
			mChainedWriter = writer;
			mIsDirty = false;
		}

		internal Stream Read(uint streamIndex)
		{
			if (!mIsDirty)
			{
				return null;
			}
			return mChainedReader(streamIndex);
		}

		internal void Write(uint streamIndex, Stream data, Dictionary<object, object> propChanges, string contentTag)
		{
			mIsDirty = true;
			mChainedWriter(streamIndex, data, propChanges, contentTag);
		}
	}

	private SPWeb m_web;

	private SPFilePostProcessorJob.FileDetails m_fileDetails;

	public SPFileLevel Level => m_fileDetails.Level;

	public int HistoricalVersion => 0;

	public string ETag => SPFile.BuildETag(m_fileDetails.DocId, m_fileDetails.EtagVersion, (ETagFlags)0);

	public string ContentTag
	{
		get
		{
			m_web.Request.BuildCTag(m_fileDetails.EtagVersion, m_fileDetails.ContentVersion, m_fileDetails.DocId, out var pbstrCTag);
			return pbstrCTag;
		}
	}

	[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "E3F9D6AE-2F35-4656-803E-47E604B60429")]
	public string ServerRelativeUrl => m_fileDetails.ServerRelativeUrl;

	[SuppressPoundPercentUnsafeRef(new string[] { "E3F9D6AE-2F35-4656-803E-47E604B60429" })]
	public SPResourcePath ServerRelativePath => SPResourcePath.FromDecodedUrlUnsafe(ServerRelativeUrl);

	public SPWeb Web => m_web;

	public Hashtable Properties => null;

	internal ISPFileStreamStoreDataSource FileStreamStoreDataSource
	{
		get
		{
			byte[] acceptablePartitions = new byte[2]
			{
				PartitionDefinition.Content.SqlId,
				PartitionDefinition.DocVizPreview.SqlId
			};
			return new SPFileStreamStoreDataSource(m_web.Site.ContentDatabaseId, m_fileDetails.SiteId, m_fileDetails.ParentId, m_fileDetails.DocId, m_fileDetails.ServerRelativeUrl, SPUtility.GetUrlLeafExtension(m_fileDetails.ServerRelativeUrl), m_fileDetails.Size, 0, Level, m_fileDetails.ContentVersion, m_fileDetails.Exists, m_fileDetails.NextBsn, -1L, m_fileDetails.MetadataNextBsn, m_fileDetails.PreviewNextBsn, m_fileDetails.DocVizNextBsn, -1L, -1L, (SPFileStreamSchema)m_fileDetails.StreamSchema, new SPRbsCollectionId(m_fileDetails.RbsCollectionId), null, SPBasePermissions.FullMask, m_web.Site.SqlSession, acceptablePartitions, m_web.Site.IsSiteKeyEnabled);
		}
	}

	internal SPFileHistVerAlternateStreamSource(SPWeb web, SPFilePostProcessorJob.FileDetails fileDetails)
	{
		m_web = web;
		m_fileDetails = fileDetails;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "E3F9D6AE-2F35-4656-803E-47E604B60429" })]
	public Stream OpenBinaryStream(SPOpenBinaryOptions options, out string etag, out string contentTag)
	{
		return SPFile.GetFileStream(m_web, m_web.GetWebRelativeUrlFromUrl(ServerRelativePath, includeQueryString: true, canonicalizeUrl: false), Level, (OpenBinaryFlags)options, null, out etag, out contentTag);
	}

	public void GenerateAlternateStream(ISPFileAlternateStreamProvider provider, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (provider == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120211u, ULSCat.msoulscat_WSS_Files, "provider", typeof(ArgumentNullException));
		}
		AlternateStreamReadResultCache alternateStreamReadResultCache = new AlternateStreamReadResultCache(alternateStreamReader, alternateStreamWriter);
		provider.GenerateStream(this, streamIndex, force, alternateStreamReadResultCache.Read, alternateStreamReadResultCache.Write);
	}

	public void CommitProperties(Dictionary<object, object> props)
	{
		throw new NotSupportedException();
	}
}
