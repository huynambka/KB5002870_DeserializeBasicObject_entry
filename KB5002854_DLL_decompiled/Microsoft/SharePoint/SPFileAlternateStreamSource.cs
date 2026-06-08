using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFileAlternateStreamSource : ISPFileAlternateStreamSourceInternal, ISPFileAlternateStreamSource, ISPFileAsDataSource
{
	private SPFile m_file;

	public SPFileLevel Level => m_file.Level;

	public int HistoricalVersion => 0;

	[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "041DFC0B-AC32-4A75-A6B0-5813C4DC5084")]
	public string ServerRelativeUrl => m_file.ServerRelativeUrl;

	public SPResourcePath ServerRelativePath => m_file.ServerRelativePath;

	public SPWeb Web => m_file.Web;

	public string ETag => m_file.ETag;

	public string ContentTag => m_file.ContentTag;

	public Hashtable Properties => m_file.Properties;

	public SPFile File => m_file;

	internal ISPFileStreamStoreDataSource FileStreamStoreDataSource => new SPFileAsFileStreamStoreDataSource(m_file);

	internal SPFileAlternateStreamSource(SPFile file)
	{
		if (file == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120209u, ULSCat.msoulscat_WSS_Files, "file", typeof(ArgumentNullException));
		}
		m_file = file;
	}

	public Stream OpenBinaryStream(SPOpenBinaryOptions options, out string etag, out string contentTag)
	{
		return m_file.OpenBinaryStream(options, null, out etag, out contentTag);
	}

	public void GenerateAlternateStream(ISPFileAlternateStreamProvider provider, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (provider == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120210u, ULSCat.msoulscat_WSS_Files, "provider", typeof(ArgumentNullException));
		}
		provider.GenerateStream(this, streamIndex, force, alternateStreamReader, alternateStreamWriter);
	}

	public void CommitProperties(Dictionary<object, object> props)
	{
		foreach (KeyValuePair<object, object> prop in props)
		{
			m_file.Properties[prop.Key] = prop.Value;
		}
		m_file.SystemUpdate(m_file.ETag, incrementItemVersion: false);
	}
}
