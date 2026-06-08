using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Cobalt;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFileAlternateStreamStore
{
	private ISPFileAlternateStreamSourceInternal m_sourceFile;

	private ISPFileStreamStoreDataSource m_fileStreamStoreDataSource;

	private SPFileAlternateStreamStore(ISPFileAlternateStreamSourceInternal sourceFile, ISPFileStreamStoreDataSource fileStreamStoreDataSource)
	{
		if (sourceFile == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120203u, ULSCat.msoulscat_WSS_Files, "sourceFile", typeof(ArgumentNullException));
		}
		if (fileStreamStoreDataSource == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120204u, ULSCat.msoulscat_WSS_Files, "fileStreamStoreDataSource", typeof(ArgumentNullException));
		}
		m_sourceFile = sourceFile;
		m_fileStreamStoreDataSource = fileStreamStoreDataSource;
	}

	internal static SPFileAlternateStreamStore Create(SPFile file)
	{
		SPFileAlternateStreamSource sPFileAlternateStreamSource = new SPFileAlternateStreamSource(file);
		return new SPFileAlternateStreamStore(sPFileAlternateStreamSource, sPFileAlternateStreamSource.FileStreamStoreDataSource);
	}

	internal static SPFileAlternateStreamStore Create(SPFileHistVerAlternateStreamSource histFile)
	{
		return new SPFileAlternateStreamStore(histFile, histFile.FileStreamStoreDataSource);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "A701C166-3819-46DF-9CB7-96A131ABD9E9", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	internal Stream OpenAlternateStream(string streamType, uint streamIndex, bool forceGetStream, bool throwOnWriteStreamFails)
	{
		SPWebApplication webApplication = m_sourceFile.Web.Site.WebApplication;
		string extension = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(m_sourceFile.ServerRelativeUrl));
		byte partition = PartitionDefinition.Content.SqlId;
		Guid partitionGuid = Guid.Empty;
		ExtendedGuid streamId = default(ExtendedGuid);
		SPAlternateStreamProvider prov = GetAlternateStreamProvider(webApplication, streamType, streamIndex, extension, out partition, out partitionGuid, out streamId);
		SPAuditLog.SuppressActivityLoggingScope suppressActivityLoggingScope = null;
		if (!SPKillSwitch.IsActivated(new Guid("0e8eec42-2560-4278-9ba6-f8f6781c78b3"), "5/31/2016", "SNAP_FilePreviewAuditEvent_OnOpenAlternateStream") && PartitionDefinition.DocVizPreview.Id.ToString("D") == streamType && m_sourceFile is SPFileAlternateStreamSource { File: not null } sPFileAlternateStreamSource)
		{
			SPFile.WriteFileActivityLog(sPFileAlternateStreamSource.File, SharePointAuditOperation.FilePreviewed, null, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
			suppressActivityLoggingScope = SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(sPFileAlternateStreamSource.File.FullUrl);
		}
		using (suppressActivityLoggingScope)
		{
			if (!forceGetStream)
			{
				Stream stream = ReadAlternateStream(partition, streamId, prov);
				if (stream != null)
				{
					return stream;
				}
			}
			else
			{
				ULS.SendTraceTag(5248846u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::forceGetStream is true. Skipping lookup of alternate stream from spfile");
			}
			ISPFileAlternateStreamProvider iSPFileAlternateStreamProvider = prov.CreateInstance();
			if (iSPFileAlternateStreamProvider == null)
			{
				ULS.SendTraceTag(4806415u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not instantiate alternate stream provider {0}.{1}", prov.AssemblyName, prov.TypeName);
				throw new NotSupportedException();
			}
			Stream stmFromProvCopy = null;
			using (SPMonitoredScopeFactory.Create(913585764u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::GenerateStream, streamIndex: " + streamIndex))
			{
				try
				{
					m_sourceFile.GenerateAlternateStream(iSPFileAlternateStreamProvider, streamIndex, forceGetStream, (uint index) => ReadAlternateStream(partition, new ExtendedGuid(partitionGuid, index), prov), delegate(uint index, Stream data, Dictionary<object, object> propChanges, string tag)
					{
						if (index == streamIndex)
						{
							stmFromProvCopy = WriteAlternateStream(partition, new ExtendedGuid(partitionGuid, index), prov, data, propChanges, tag, streamType, returnCopy: true, throwOnWriteStreamFails);
						}
						else
						{
							WriteAlternateStream(partition, new ExtendedGuid(partitionGuid, index), prov, data, propChanges, tag, streamType, returnCopy: false, throwOnWriteStreamFails);
						}
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6038880u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.GetStream for {0}::{1} failed. {2}", prov.AssemblyName, prov.TypeName, ex);
					throw;
				}
			}
			return stmFromProvCopy;
		}
	}

	internal static SPAlternateStreamProvider GetAlternateStreamProvider(SPWebApplication webApp, string streamType, uint streamIndex, string extension, out byte partition, out Guid partitionGuid, out ExtendedGuid streamId, bool throwOnNotFound = true)
	{
		if (webApp == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120205u, ULSCat.msoulscat_WSS_Files, "webApp", typeof(ArgumentNullException));
		}
		partition = PartitionDefinition.Get(streamType).SqlId;
		partitionGuid = Guid.Empty;
		streamId = new ExtendedGuid(partitionGuid, streamIndex);
		if (string.IsNullOrEmpty(extension))
		{
			if (throwOnNotFound)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120206u, ULSCat.msoulscat_WSS_Files, "extension", typeof(ArgumentNullException));
			}
			return null;
		}
		SPWebService webService = webApp.WebService;
		SPAlternateStreamProvider sPAlternateStreamProvider = null;
		extension = SPFileExtensionUtil.NormalizeFileType(extension);
		SPAlternateStreamProviderKey key = new SPAlternateStreamProviderKey(extension, streamType);
		if (webService.AlternateStreamProviders.ContainsKey(key))
		{
			sPAlternateStreamProvider = webService.AlternateStreamProviders[key];
		}
		else
		{
			key = new SPAlternateStreamProviderKey("*", streamType);
			if (webService.AlternateStreamProviders.ContainsKey(key))
			{
				sPAlternateStreamProvider = webService.AlternateStreamProviders[key];
			}
		}
		if (sPAlternateStreamProvider == null)
		{
			ULS.SendTraceTag(4806414u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "No alternate stream provider found for extension {0} and stream type {1}", extension, streamType);
			if (throwOnNotFound)
			{
				throw new NotSupportedException();
			}
		}
		return sPAlternateStreamProvider;
	}

	internal Stream ReadAlternateStream(string streamType, uint streamIndex)
	{
		SPContentDatabase contentDatabase = m_sourceFile.Web.Site.ContentDatabase;
		if (string.IsNullOrEmpty(m_fileStreamStoreDataSource.FileExtension))
		{
			ULS.SendTraceTag(7120208u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Invalid extension for file.");
			throw new InvalidOperationException();
		}
		string extension = m_fileStreamStoreDataSource.FileExtension.TrimStart('.');
		byte partition = PartitionDefinition.Content.SqlId;
		ExtendedGuid streamId = default(ExtendedGuid);
		Guid partitionGuid = Guid.Empty;
		SPAlternateStreamProvider alternateStreamProvider = GetAlternateStreamProvider(contentDatabase.WebApplication, streamType, streamIndex, extension, out partition, out partitionGuid, out streamId);
		return ReadAlternateStream(partition, streamId, alternateStreamProvider);
	}

	private Stream ReadAlternateStream(byte partition, ExtendedGuid streamId, SPAlternateStreamProvider prov)
	{
		Stream alternateStream = SPAlternateStreamStore.GetAlternateStream(m_fileStreamStoreDataSource, partition, streamId);
		try
		{
			if (alternateStream != null && alternateStream.Length > 0)
			{
				alternateStream.Position = alternateStream.Length - 1;
				int num = alternateStream.ReadByte();
				if (num == prov.Version)
				{
					ULS.SendTraceTag(5838691u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::found valid alternate stream");
					alternateStream.SetLength(alternateStream.Length - 1);
					alternateStream.Position = 0L;
					return alternateStream;
				}
				ULS.SendTraceTag(5838720u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::version of the existing alternate stream does not match (found:{0} vs expected:{1})", num, prov.Version);
			}
			else
			{
				ULS.SendTraceTag(5838721u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::no existing alternate stream found");
			}
			alternateStream?.Dispose();
			return null;
		}
		catch (Exception)
		{
			alternateStream?.Dispose();
			throw;
		}
	}

	private Stream WriteAlternateStream(byte partition, ExtendedGuid streamId, SPAlternateStreamProvider prov, Stream stmFromProv, Dictionary<object, object> propChanges, string contentTagCheck, string streamType, bool returnCopy, bool throwOnWriteStreamFails)
	{
		if (stmFromProv == null)
		{
			throw new ArgumentNullException("stmFromProv");
		}
		Stream stream = null;
		try
		{
			bool flag = true;
			if (contentTagCheck != null)
			{
				string contentTag = m_sourceFile.ContentTag;
				if (!SPFile.CompareContentTags(contentTagCheck, contentTag, strictMatch: true, out var match) || match != 0)
				{
					flag = false;
					ULS.SendTraceTag(4806416u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Not saving back stream for alternate partition {0}. {1} <> {2}", streamType, contentTagCheck, contentTag);
				}
			}
			stmFromProv.Position = 0L;
			if (flag || returnCopy)
			{
				stream = SPUtility.CreateCoordinatedStreamBuffer(stmFromProv.Length);
				stream.Position = 0L;
				stmFromProv.CopyTo(stream, 64320);
				stream.Position = stream.Length;
				stream.WriteByte(prov.Version);
				stream.Position = 0L;
			}
			if (flag)
			{
				try
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EditListItems))
					{
						CommitParsedProperties(propChanges);
						SPAlternateStreamStore.PutAlternateStream(m_fileStreamStoreDataSource, partition, streamId, stream);
					}
				}
				catch (Exception ex)
				{
					if (throwOnWriteStreamFails)
					{
						throw;
					}
					ULS.SendTraceTag(4806417u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Ignoring failure saving back alternate stream. {0}", ex);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(6038881u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Unexpected failure in OpenAlternateStream. {0}", ex2);
			stream?.Dispose();
			throw;
		}
		stmFromProv.Position = 0L;
		if (stream != null)
		{
			if (!returnCopy)
			{
				stream.Dispose();
				stream = null;
			}
			else
			{
				stream.Position = 0L;
				stream.SetLength(stream.Length - 1);
			}
		}
		return stream;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "A701C166-3819-46DF-9CB7-96A131ABD9E9" })]
	private void CommitParsedProperties(Dictionary<object, object> propChanges)
	{
		if (propChanges == null || propChanges.Count == 0)
		{
			return;
		}
		Hashtable hashtable = new Hashtable();
		List<string> list = new List<string>();
		foreach (KeyValuePair<object, object> propChange in propChanges)
		{
			hashtable[propChange.Key] = propChange.Value;
			list.Add((string)propChange.Key);
		}
		bool allowUnsafeUpdates = m_sourceFile.Web.AllowUnsafeUpdates;
		m_sourceFile.Web.AllowUnsafeUpdates = true;
		try
		{
			object o = null;
			SPUtility.UpdateArrayFromHashtable(ref o, hashtable);
			object varArrayCachedCustomProps = list.ToArray();
			using (SPEventExecutionScope.CreateEventExecutionFiringScope(eventFiringEnabled: false))
			{
				if (!SPFarm.Local.ServerDebugFlags.Contains(25029))
				{
					m_sourceFile.Web.Request.UpdateFileOrFolderPropertiesSlim(m_sourceFile.Web.Url, m_sourceFile.ServerRelativeUrl, (byte)m_sourceFile.Level, o, ref varArrayCachedCustomProps, m_sourceFile.ETag);
				}
				else
				{
					m_sourceFile.CommitProperties(propChanges);
				}
			}
		}
		finally
		{
			m_sourceFile.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}
}
