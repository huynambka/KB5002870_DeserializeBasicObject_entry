using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001450 RID: 5200
	internal class SPFileAlternateStreamSource : ISPFileAlternateStreamSourceInternal, ISPFileAlternateStreamSource, ISPFileAsDataSource
	{
		// Token: 0x0600D18E RID: 53646 RVA: 0x00535C1C File Offset: 0x00533E1C
		internal SPFileAlternateStreamSource(SPFile file)
		{
			if (file == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120209U, ULSCat.msoulscat_WSS_Files, "file", typeof(ArgumentNullException));
			}
			this.m_file = file;
		}

		// Token: 0x17003FB8 RID: 16312
		// (get) Token: 0x0600D18F RID: 53647 RVA: 0x00535C4C File Offset: 0x00533E4C
		public SPFileLevel Level
		{
			get
			{
				return this.m_file.Level;
			}
		}

		// Token: 0x17003FB9 RID: 16313
		// (get) Token: 0x0600D190 RID: 53648 RVA: 0x00535C59 File Offset: 0x00533E59
		public int HistoricalVersion
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17003FBA RID: 16314
		// (get) Token: 0x0600D191 RID: 53649 RVA: 0x00535C5C File Offset: 0x00533E5C
		[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "041DFC0B-AC32-4A75-A6B0-5813C4DC5084")]
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_file.ServerRelativeUrl;
			}
		}

		// Token: 0x17003FBB RID: 16315
		// (get) Token: 0x0600D192 RID: 53650 RVA: 0x00535C69 File Offset: 0x00533E69
		public SPResourcePath ServerRelativePath
		{
			get
			{
				return this.m_file.ServerRelativePath;
			}
		}

		// Token: 0x17003FBC RID: 16316
		// (get) Token: 0x0600D193 RID: 53651 RVA: 0x00535C76 File Offset: 0x00533E76
		public SPWeb Web
		{
			get
			{
				return this.m_file.Web;
			}
		}

		// Token: 0x0600D194 RID: 53652 RVA: 0x00535C83 File Offset: 0x00533E83
		public Stream OpenBinaryStream(SPOpenBinaryOptions options, out string etag, out string contentTag)
		{
			return this.m_file.OpenBinaryStream(options, null, out etag, out contentTag);
		}

		// Token: 0x17003FBD RID: 16317
		// (get) Token: 0x0600D195 RID: 53653 RVA: 0x00535C94 File Offset: 0x00533E94
		public string ETag
		{
			get
			{
				return this.m_file.ETag;
			}
		}

		// Token: 0x17003FBE RID: 16318
		// (get) Token: 0x0600D196 RID: 53654 RVA: 0x00535CA1 File Offset: 0x00533EA1
		public string ContentTag
		{
			get
			{
				return this.m_file.ContentTag;
			}
		}

		// Token: 0x17003FBF RID: 16319
		// (get) Token: 0x0600D197 RID: 53655 RVA: 0x00535CAE File Offset: 0x00533EAE
		public Hashtable Properties
		{
			get
			{
				return this.m_file.Properties;
			}
		}

		// Token: 0x17003FC0 RID: 16320
		// (get) Token: 0x0600D198 RID: 53656 RVA: 0x00535CBB File Offset: 0x00533EBB
		public SPFile File
		{
			get
			{
				return this.m_file;
			}
		}

		// Token: 0x17003FC1 RID: 16321
		// (get) Token: 0x0600D199 RID: 53657 RVA: 0x00535CC4 File Offset: 0x00533EC4
		internal ISPFileStreamStoreDataSource FileStreamStoreDataSource
		{
			get
			{
				return new SPFileAsFileStreamStoreDataSource(this.m_file, null);
			}
		}

		// Token: 0x0600D19A RID: 53658 RVA: 0x00535CE5 File Offset: 0x00533EE5
		public void GenerateAlternateStream(ISPFileAlternateStreamProvider provider, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (provider == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120210U, ULSCat.msoulscat_WSS_Files, "provider", typeof(ArgumentNullException));
			}
			provider.GenerateStream(this, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}

		// Token: 0x0600D19B RID: 53659 RVA: 0x00535D18 File Offset: 0x00533F18
		public void CommitProperties(Dictionary<object, object> props)
		{
			foreach (KeyValuePair<object, object> keyValuePair in props)
			{
				this.m_file.Properties[keyValuePair.Key] = keyValuePair.Value;
			}
			this.m_file.SystemUpdate(this.m_file.ETag, false);
		}

		// Token: 0x0400857A RID: 34170
		private SPFile m_file;
	}
}
