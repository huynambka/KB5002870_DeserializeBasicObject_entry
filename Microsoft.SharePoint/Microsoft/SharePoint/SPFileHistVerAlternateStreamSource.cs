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

namespace Microsoft.SharePoint
{
	// Token: 0x02001451 RID: 5201
	internal class SPFileHistVerAlternateStreamSource : ISPFileAlternateStreamSourceInternal, ISPFileAlternateStreamSource
	{
		// Token: 0x0600D19C RID: 53660 RVA: 0x00535D94 File Offset: 0x00533F94
		internal SPFileHistVerAlternateStreamSource(SPWeb web, SPFilePostProcessorJob.FileDetails fileDetails)
		{
			this.m_web = web;
			this.m_fileDetails = fileDetails;
		}

		// Token: 0x17003FC2 RID: 16322
		// (get) Token: 0x0600D19D RID: 53661 RVA: 0x00535DAA File Offset: 0x00533FAA
		public SPFileLevel Level
		{
			get
			{
				return this.m_fileDetails.Level;
			}
		}

		// Token: 0x17003FC3 RID: 16323
		// (get) Token: 0x0600D19E RID: 53662 RVA: 0x00535DB7 File Offset: 0x00533FB7
		public int HistoricalVersion
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600D19F RID: 53663 RVA: 0x00535DBA File Offset: 0x00533FBA
		[SuppressPoundPercentUnsafeRef(new string[] { "E3F9D6AE-2F35-4656-803E-47E604B60429" })]
		public Stream OpenBinaryStream(SPOpenBinaryOptions options, out string etag, out string contentTag)
		{
			return SPFile.GetFileStream(this.m_web, this.m_web.GetWebRelativeUrlFromUrl(this.ServerRelativePath, true, false), this.Level, (OpenBinaryFlags)options, null, out etag, out contentTag);
		}

		// Token: 0x17003FC4 RID: 16324
		// (get) Token: 0x0600D1A0 RID: 53664 RVA: 0x00535DE4 File Offset: 0x00533FE4
		public string ETag
		{
			get
			{
				return SPFile.BuildETag(this.m_fileDetails.DocId, this.m_fileDetails.EtagVersion, ETagFlags.fetNone);
			}
		}

		// Token: 0x17003FC5 RID: 16325
		// (get) Token: 0x0600D1A1 RID: 53665 RVA: 0x00535E04 File Offset: 0x00534004
		public string ContentTag
		{
			get
			{
				string text;
				this.m_web.Request.BuildCTag(this.m_fileDetails.EtagVersion, this.m_fileDetails.ContentVersion, this.m_fileDetails.DocId, out text);
				return text;
			}
		}

		// Token: 0x17003FC6 RID: 16326
		// (get) Token: 0x0600D1A2 RID: 53666 RVA: 0x00535E45 File Offset: 0x00534045
		[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "E3F9D6AE-2F35-4656-803E-47E604B60429")]
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_fileDetails.ServerRelativeUrl;
			}
		}

		// Token: 0x17003FC7 RID: 16327
		// (get) Token: 0x0600D1A3 RID: 53667 RVA: 0x00535E52 File Offset: 0x00534052
		[SuppressPoundPercentUnsafeRef(new string[] { "E3F9D6AE-2F35-4656-803E-47E604B60429" })]
		public SPResourcePath ServerRelativePath
		{
			get
			{
				return SPResourcePath.FromDecodedUrlUnsafe(this.ServerRelativeUrl, false);
			}
		}

		// Token: 0x17003FC8 RID: 16328
		// (get) Token: 0x0600D1A4 RID: 53668 RVA: 0x00535E60 File Offset: 0x00534060
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17003FC9 RID: 16329
		// (get) Token: 0x0600D1A5 RID: 53669 RVA: 0x00535E68 File Offset: 0x00534068
		public Hashtable Properties
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003FCA RID: 16330
		// (get) Token: 0x0600D1A6 RID: 53670 RVA: 0x00535E6C File Offset: 0x0053406C
		internal ISPFileStreamStoreDataSource FileStreamStoreDataSource
		{
			get
			{
				byte[] array = new byte[]
				{
					PartitionDefinition.Content.SqlId,
					PartitionDefinition.DocVizPreview.SqlId
				};
				return new SPFileStreamStoreDataSource(this.m_web.Site.ContentDatabaseId, this.m_fileDetails.SiteId, this.m_fileDetails.ParentId, this.m_fileDetails.DocId, this.m_fileDetails.ServerRelativeUrl, SPUtility.GetUrlLeafExtension(this.m_fileDetails.ServerRelativeUrl), (long)this.m_fileDetails.Size, 0, this.Level, new int?(this.m_fileDetails.ContentVersion), this.m_fileDetails.Exists, this.m_fileDetails.NextBsn, -1L, this.m_fileDetails.MetadataNextBsn, this.m_fileDetails.PreviewNextBsn, this.m_fileDetails.DocVizNextBsn, -1L, -1L, (SPFileStreamSchema)this.m_fileDetails.StreamSchema, new SPRbsCollectionId(this.m_fileDetails.RbsCollectionId), null, SPBasePermissions.FullMask, this.m_web.Site.SqlSession, array, this.m_web.Site.IsSiteKeyEnabled);
			}
		}

		// Token: 0x0600D1A7 RID: 53671 RVA: 0x00535F9C File Offset: 0x0053419C
		public void GenerateAlternateStream(ISPFileAlternateStreamProvider provider, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (provider == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120211U, ULSCat.msoulscat_WSS_Files, "provider", typeof(ArgumentNullException));
			}
			SPFileHistVerAlternateStreamSource.AlternateStreamReadResultCache alternateStreamReadResultCache = new SPFileHistVerAlternateStreamSource.AlternateStreamReadResultCache(alternateStreamReader, alternateStreamWriter);
			provider.GenerateStream(this, streamIndex, force, new SPFileAlternateStreamReader(alternateStreamReadResultCache.Read), new SPFileAlternateStreamWriter(alternateStreamReadResultCache.Write));
		}

		// Token: 0x0600D1A8 RID: 53672 RVA: 0x00535FF5 File Offset: 0x005341F5
		public void CommitProperties(Dictionary<object, object> props)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400857B RID: 34171
		private SPWeb m_web;

		// Token: 0x0400857C RID: 34172
		private SPFilePostProcessorJob.FileDetails m_fileDetails;

		// Token: 0x02001452 RID: 5202
		private class AlternateStreamReadResultCache
		{
			// Token: 0x0600D1A9 RID: 53673 RVA: 0x00535FFC File Offset: 0x005341FC
			internal AlternateStreamReadResultCache(SPFileAlternateStreamReader reader, SPFileAlternateStreamWriter writer)
			{
				if (reader == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120212U, ULSCat.msoulscat_WSS_Files, "reader", typeof(ArgumentNullException));
				}
				if (writer == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120213U, ULSCat.msoulscat_WSS_Files, "writer", typeof(ArgumentNullException));
				}
				this.mChainedReader = reader;
				this.mChainedWriter = writer;
				this.mIsDirty = false;
			}

			// Token: 0x0600D1AA RID: 53674 RVA: 0x00536066 File Offset: 0x00534266
			internal Stream Read(uint streamIndex)
			{
				if (!this.mIsDirty)
				{
					return null;
				}
				return this.mChainedReader(streamIndex);
			}

			// Token: 0x0600D1AB RID: 53675 RVA: 0x0053607E File Offset: 0x0053427E
			internal void Write(uint streamIndex, Stream data, Dictionary<object, object> propChanges, string contentTag)
			{
				this.mIsDirty = true;
				this.mChainedWriter(streamIndex, data, propChanges, contentTag);
			}

			// Token: 0x0400857D RID: 34173
			private bool mIsDirty;

			// Token: 0x0400857E RID: 34174
			private SPFileAlternateStreamReader mChainedReader;

			// Token: 0x0400857F RID: 34175
			private SPFileAlternateStreamWriter mChainedWriter;
		}
	}
}
