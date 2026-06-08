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

namespace Microsoft.SharePoint
{
	// Token: 0x02001449 RID: 5193
	internal class SPFileAlternateStreamStore
	{
		// Token: 0x0600D170 RID: 53616 RVA: 0x00535154 File Offset: 0x00533354
		private SPFileAlternateStreamStore(ISPFileAlternateStreamSourceInternal sourceFile, ISPFileStreamStoreDataSource fileStreamStoreDataSource)
		{
			if (sourceFile == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120203U, ULSCat.msoulscat_WSS_Files, "sourceFile", typeof(ArgumentNullException));
			}
			if (fileStreamStoreDataSource == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120204U, ULSCat.msoulscat_WSS_Files, "fileStreamStoreDataSource", typeof(ArgumentNullException));
			}
			this.m_sourceFile = sourceFile;
			this.m_fileStreamStoreDataSource = fileStreamStoreDataSource;
		}

		// Token: 0x0600D171 RID: 53617 RVA: 0x005351B8 File Offset: 0x005333B8
		internal static SPFileAlternateStreamStore Create(SPFile file)
		{
			SPFileAlternateStreamSource spfileAlternateStreamSource = new SPFileAlternateStreamSource(file);
			return new SPFileAlternateStreamStore(spfileAlternateStreamSource, spfileAlternateStreamSource.FileStreamStoreDataSource);
		}

		// Token: 0x0600D172 RID: 53618 RVA: 0x005351D8 File Offset: 0x005333D8
		internal static SPFileAlternateStreamStore Create(SPFileHistVerAlternateStreamSource histFile)
		{
			return new SPFileAlternateStreamStore(histFile, histFile.FileStreamStoreDataSource);
		}

		// Token: 0x0600D173 RID: 53619 RVA: 0x005352E4 File Offset: 0x005334E4
		[SuppressPoundPercentUnsafeRef(new string[] { "A701C166-3819-46DF-9CB7-96A131ABD9E9", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		internal Stream OpenAlternateStream(string streamType, uint streamIndex, bool forceGetStream, bool throwOnWriteStreamFails)
		{
			SPWebApplication webApplication = this.m_sourceFile.Web.Site.WebApplication;
			string text = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(this.m_sourceFile.ServerRelativeUrl));
			byte partition = PartitionDefinition.Content.SqlId;
			Guid partitionGuid = Guid.Empty;
			ExtendedGuid extendedGuid = default(ExtendedGuid);
			SPAlternateStreamProvider prov = SPFileAlternateStreamStore.GetAlternateStreamProvider(webApplication, streamType, streamIndex, text, out partition, out partitionGuid, out extendedGuid, true);
			SPAuditLog.SuppressActivityLoggingScope suppressActivityLoggingScope = null;
			if (!SPKillSwitch.IsActivated(new Guid("0e8eec42-2560-4278-9ba6-f8f6781c78b3"), "5/31/2016", "SNAP_FilePreviewAuditEvent_OnOpenAlternateStream") && PartitionDefinition.DocVizPreview.Id.ToString("D") == streamType)
			{
				SPFileAlternateStreamSource spfileAlternateStreamSource = this.m_sourceFile as SPFileAlternateStreamSource;
				if (spfileAlternateStreamSource != null && spfileAlternateStreamSource.File != null)
				{
					SPFile.WriteFileActivityLog(spfileAlternateStreamSource.File, SharePointAuditOperation.FilePreviewed, null, null, null, default(Guid), default(Guid), false, 0L);
					suppressActivityLoggingScope = SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(spfileAlternateStreamSource.File.FullUrl);
				}
			}
			Stream stmFromProvCopy2;
			using (suppressActivityLoggingScope)
			{
				if (!forceGetStream)
				{
					Stream stream = this.ReadAlternateStream(partition, extendedGuid, prov);
					if (stream != null)
					{
						return stream;
					}
				}
				else
				{
					ULS.SendTraceTag(5248846U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::forceGetStream is true. Skipping lookup of alternate stream from spfile");
				}
				ISPFileAlternateStreamProvider ispfileAlternateStreamProvider = prov.CreateInstance();
				if (ispfileAlternateStreamProvider == null)
				{
					ULS.SendTraceTag(4806415U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not instantiate alternate stream provider {0}.{1}", new object[] { prov.AssemblyName, prov.TypeName });
					throw new NotSupportedException();
				}
				Stream stmFromProvCopy = null;
				using (SPMonitoredScopeFactory.Create(913585764U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::GenerateStream, streamIndex: " + streamIndex))
				{
					try
					{
						this.m_sourceFile.GenerateAlternateStream(ispfileAlternateStreamProvider, streamIndex, forceGetStream, (uint index) => this.ReadAlternateStream(partition, new ExtendedGuid(partitionGuid, index), prov), delegate(uint index, Stream data, Dictionary<object, object> propChanges, string tag)
						{
							if (index == streamIndex)
							{
								stmFromProvCopy = this.WriteAlternateStream(partition, new ExtendedGuid(partitionGuid, index), prov, data, propChanges, tag, streamType, true, throwOnWriteStreamFails);
								return;
							}
							this.WriteAlternateStream(partition, new ExtendedGuid(partitionGuid, index), prov, data, propChanges, tag, streamType, false, throwOnWriteStreamFails);
						});
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6038880U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.GetStream for {0}::{1} failed. {2}", new object[] { prov.AssemblyName, prov.TypeName, ex });
						throw;
					}
				}
				stmFromProvCopy2 = stmFromProvCopy;
			}
			return stmFromProvCopy2;
		}

		// Token: 0x0600D174 RID: 53620 RVA: 0x0053560C File Offset: 0x0053380C
		internal static SPAlternateStreamProvider GetAlternateStreamProvider(SPWebApplication webApp, string streamType, uint streamIndex, string extension, out byte partition, out Guid partitionGuid, out ExtendedGuid streamId, bool throwOnNotFound = true)
		{
			if (webApp == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120205U, ULSCat.msoulscat_WSS_Files, "webApp", typeof(ArgumentNullException));
			}
			partition = PartitionDefinition.Get(streamType).SqlId;
			partitionGuid = Guid.Empty;
			streamId = new ExtendedGuid(partitionGuid, streamIndex);
			if (string.IsNullOrEmpty(extension))
			{
				if (throwOnNotFound)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120206U, ULSCat.msoulscat_WSS_Files, "extension", typeof(ArgumentNullException));
				}
				return null;
			}
			SPWebService webService = webApp.WebService;
			SPAlternateStreamProvider spalternateStreamProvider = null;
			extension = SPFileExtensionUtil.NormalizeFileType(extension);
			SPAlternateStreamProviderKey spalternateStreamProviderKey = new SPAlternateStreamProviderKey(extension, streamType);
			if (webService.AlternateStreamProviders.ContainsKey(spalternateStreamProviderKey))
			{
				spalternateStreamProvider = webService.AlternateStreamProviders[spalternateStreamProviderKey];
			}
			else
			{
				spalternateStreamProviderKey = new SPAlternateStreamProviderKey("*", streamType);
				if (webService.AlternateStreamProviders.ContainsKey(spalternateStreamProviderKey))
				{
					spalternateStreamProvider = webService.AlternateStreamProviders[spalternateStreamProviderKey];
				}
			}
			if (spalternateStreamProvider == null)
			{
				ULS.SendTraceTag(4806414U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "No alternate stream provider found for extension {0} and stream type {1}", new object[] { extension, streamType });
				if (throwOnNotFound)
				{
					throw new NotSupportedException();
				}
			}
			return spalternateStreamProvider;
		}

		// Token: 0x0600D175 RID: 53621 RVA: 0x0053572C File Offset: 0x0053392C
		internal Stream ReadAlternateStream(string streamType, uint streamIndex)
		{
			SPContentDatabase contentDatabase = this.m_sourceFile.Web.Site.ContentDatabase;
			if (string.IsNullOrEmpty(this.m_fileStreamStoreDataSource.FileExtension))
			{
				ULS.SendTraceTag(7120208U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Invalid extension for file.");
				throw new InvalidOperationException();
			}
			string text = this.m_fileStreamStoreDataSource.FileExtension.TrimStart(new char[] { '.' });
			byte sqlId = PartitionDefinition.Content.SqlId;
			ExtendedGuid extendedGuid = default(ExtendedGuid);
			Guid empty = Guid.Empty;
			SPAlternateStreamProvider alternateStreamProvider = SPFileAlternateStreamStore.GetAlternateStreamProvider(contentDatabase.WebApplication, streamType, streamIndex, text, out sqlId, out empty, out extendedGuid, true);
			return this.ReadAlternateStream(sqlId, extendedGuid, alternateStreamProvider);
		}

		// Token: 0x0600D176 RID: 53622 RVA: 0x005357DC File Offset: 0x005339DC
		private Stream ReadAlternateStream(byte partition, ExtendedGuid streamId, SPAlternateStreamProvider prov)
		{
			Stream alternateStream = SPAlternateStreamStore.GetAlternateStream(this.m_fileStreamStoreDataSource, partition, streamId);
			Stream stream;
			try
			{
				if (alternateStream != null && alternateStream.Length > 0L)
				{
					alternateStream.Position = alternateStream.Length - 1L;
					int num = alternateStream.ReadByte();
					if (num == (int)prov.Version)
					{
						ULS.SendTraceTag(5838691U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::found valid alternate stream");
						alternateStream.SetLength(alternateStream.Length - 1L);
						alternateStream.Position = 0L;
						return alternateStream;
					}
					ULS.SendTraceTag(5838720U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::version of the existing alternate stream does not match (found:{0} vs expected:{1})", new object[] { num, prov.Version });
				}
				else
				{
					ULS.SendTraceTag(5838721U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.OpenAlternateStream::no existing alternate stream found");
				}
				if (alternateStream != null)
				{
					alternateStream.Dispose();
				}
				stream = null;
			}
			catch (Exception)
			{
				if (alternateStream != null)
				{
					alternateStream.Dispose();
				}
				throw;
			}
			return stream;
		}

		// Token: 0x0600D177 RID: 53623 RVA: 0x005358D4 File Offset: 0x00533AD4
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
					string contentTag = this.m_sourceFile.ContentTag;
					int num;
					if (!SPFile.CompareContentTags(contentTagCheck, contentTag, true, out num) || num != 0)
					{
						flag = false;
						ULS.SendTraceTag(4806416U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Not saving back stream for alternate partition {0}. {1} <> {2}", new object[] { streamType, contentTagCheck, contentTag });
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
							this.CommitParsedProperties(propChanges);
							SPAlternateStreamStore.PutAlternateStream(this.m_fileStreamStoreDataSource, partition, streamId, stream);
						}
					}
					catch (Exception ex)
					{
						if (throwOnWriteStreamFails)
						{
							throw;
						}
						ULS.SendTraceTag(4806417U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Ignoring failure saving back alternate stream. {0}", new object[] { ex });
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6038881U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Unexpected failure in OpenAlternateStream. {0}", new object[] { ex2 });
				if (stream != null)
				{
					stream.Dispose();
				}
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
					stream.SetLength(stream.Length - 1L);
				}
			}
			return stream;
		}

		// Token: 0x0600D178 RID: 53624 RVA: 0x00535AB0 File Offset: 0x00533CB0
		[SuppressPoundPercentUnsafeRef(new string[] { "A701C166-3819-46DF-9CB7-96A131ABD9E9" })]
		private void CommitParsedProperties(Dictionary<object, object> propChanges)
		{
			if (propChanges == null || propChanges.Count == 0)
			{
				return;
			}
			Hashtable hashtable = new Hashtable();
			List<string> list = new List<string>();
			foreach (KeyValuePair<object, object> keyValuePair in propChanges)
			{
				hashtable[keyValuePair.Key] = keyValuePair.Value;
				list.Add((string)keyValuePair.Key);
			}
			bool allowUnsafeUpdates = this.m_sourceFile.Web.AllowUnsafeUpdates;
			this.m_sourceFile.Web.AllowUnsafeUpdates = true;
			try
			{
				object obj = null;
				SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
				object obj2 = list.ToArray();
				using (SPEventExecutionScope.CreateEventExecutionFiringScope(false))
				{
					if (!SPFarm.Local.ServerDebugFlags.Contains(25029))
					{
						this.m_sourceFile.Web.Request.UpdateFileOrFolderPropertiesSlim(this.m_sourceFile.Web.Url, this.m_sourceFile.ServerRelativeUrl, (byte)this.m_sourceFile.Level, obj, ref obj2, this.m_sourceFile.ETag);
					}
					else
					{
						this.m_sourceFile.CommitProperties(propChanges);
					}
				}
			}
			finally
			{
				this.m_sourceFile.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}

		// Token: 0x04008578 RID: 34168
		private ISPFileAlternateStreamSourceInternal m_sourceFile;

		// Token: 0x04008579 RID: 34169
		private ISPFileStreamStoreDataSource m_fileStreamStoreDataSource;
	}
}
