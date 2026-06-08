using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Cobalt;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008CE RID: 2254
	internal sealed class SPFilePostProcessorJob : SPDocumentChangeProcessingWorkItemJob
	{
		// Token: 0x06005D6F RID: 23919 RVA: 0x002CA779 File Offset: 0x002C8979
		public SPFilePostProcessorJob()
		{
		}

		// Token: 0x06005D70 RID: 23920 RVA: 0x002CA78C File Offset: 0x002C898C
		public SPFilePostProcessorJob(SPWebApplication webApp)
			: this("job-file-post-processor", webApp)
		{
		}

		// Token: 0x06005D71 RID: 23921 RVA: 0x002CA79A File Offset: 0x002C899A
		public SPFilePostProcessorJob(string name, SPWebApplication webApp)
			: base(name, webApp, SPJobLockType.ContentDatabase)
		{
		}

		// Token: 0x06005D72 RID: 23922 RVA: 0x002CA7B0 File Offset: 0x002C89B0
		internal SPFilePostProcessorJob(SPFilePostProcessorJob.ISPFileSlimProcessor fileSlimProcessor, ISPFileSystemEnumeratorFactory fileSystemEnumeratorFactory)
			: base(fileSystemEnumeratorFactory)
		{
			this.m_fileSlimProcessor = fileSlimProcessor;
		}

		// Token: 0x17001A26 RID: 6694
		// (get) Token: 0x06005D73 RID: 23923 RVA: 0x002CA7CB File Offset: 0x002C89CB
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("FilePostProcessorJobTitle", new object[0]);
			}
		}

		// Token: 0x17001A27 RID: 6695
		// (get) Token: 0x06005D74 RID: 23924 RVA: 0x002CA7DD File Offset: 0x002C89DD
		public override string Description
		{
			get
			{
				return SPResource.GetString("FilePostProcessorJobDescription", new object[0]);
			}
		}

		// Token: 0x06005D75 RID: 23925 RVA: 0x002CA7EF File Offset: 0x002C89EF
		public override Guid WorkItemType()
		{
			return SPFilePostProcessorJob.WorkItemTypeId;
		}

		// Token: 0x06005D76 RID: 23926 RVA: 0x002CA7F8 File Offset: 0x002C89F8
		internal static bool CanExtensionBePostProcessed(SPWebApplication webapp, string extension)
		{
			if (webapp == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120154U, ULSCat.msoulscat_WSS_Files, "webapp", typeof(ArgumentNullException));
			}
			if (string.IsNullOrEmpty(extension))
			{
				return false;
			}
			if (!SPFilePostProcessorJob.IsEnabled(webapp))
			{
				return false;
			}
			if (!webapp.InternalFileSavePostProcessExtensions.ContainExtension(extension))
			{
				ULS.SendTraceTag(23131618U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPFilePostProcessorJob::CanExtensionBePostprocessed: Not supported file extension: {0}", new object[] { extension });
				return false;
			}
			if (!SPDocumentChangeProcessingWorkItemJob.IsExpFeatureEnabled(ExpFeatureId.MediaTAEnableAnalysisTimerJob, Guid.Empty))
			{
				byte b;
				Guid guid;
				ExtendedGuid extendedGuid;
				SPAlternateStreamProvider alternateStreamProvider = SPFileAlternateStreamStore.GetAlternateStreamProvider(webapp, PartitionDefinition.DocVizPreview.Id.ToString("D"), 0U, extension, out b, out guid, out extendedGuid, false);
				return alternateStreamProvider != null;
			}
			return true;
		}

		// Token: 0x17001A28 RID: 6696
		// (get) Token: 0x06005D77 RID: 23927 RVA: 0x002CA8B7 File Offset: 0x002C8AB7
		internal static bool ForceSPFilePostProcessingIgnoreExistingStream
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPFilePostProcessorJob.ForceFilePostProcessingIgnoreExistingStreamKillSwitch, "4/11/2017", "ODWeb_ForceFilePostProcessingIgnoreAlternateStream");
			}
		}

		// Token: 0x06005D78 RID: 23928 RVA: 0x002CA8D0 File Offset: 0x002C8AD0
		internal static bool IsMediaTAAnalysisTimerJobEnabled(Guid siteSubsriptionId)
		{
			try
			{
				return DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.MediaTAEnableAnalysisTimerJob, null, siteSubsriptionId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24641690U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "SPFileSlimProcessor::IsMediaTAAnalysisTimerJobEnabled: Unexpected failure when checking MediaTAEnableAnalysisTimerJob: {0}", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x06005D79 RID: 23929 RVA: 0x002CA92C File Offset: 0x002C8B2C
		protected override bool IsEnabled(SPContentDatabase database)
		{
			return database.StoredProceduresSchemaVersion >= new Version("16.0.67.0") && SPFilePostProcessorJob.IsEnabled(database.WebApplication);
		}

		// Token: 0x06005D7A RID: 23930 RVA: 0x002CA952 File Offset: 0x002C8B52
		protected override ISPFileSystemEnumeratorHost GetFileSystemEnumeratorHost(SPDocumentChangeProcessingWorkItemPayload payload)
		{
			return new SPFilePostProcessorJob.SPFileSystemEnumeratorHost(base.FetchLimit, payload as SPFilePostProcessorJobPayload);
		}

		// Token: 0x06005D7B RID: 23931 RVA: 0x002CA968 File Offset: 0x002C8B68
		protected override SPDocumentChangeProcessingWorkItemJob.FileProcessingResult Process(SPContentDatabase database, SPFileSystemEnumerator.SPFileSlimToProcess file, SPDocumentChangeProcessingWorkItemPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb)
		{
			if (database == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120155U, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
			}
			if (file == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120156U, ULSCat.msoulscat_WSS_Files, "file", typeof(ArgumentNullException));
			}
			return this.m_fileSlimProcessor.Process(file, database, payload as SPFilePostProcessorJobPayload, ref cachedSite, ref cachedWeb);
		}

		// Token: 0x06005D7C RID: 23932 RVA: 0x002CA9D4 File Offset: 0x002C8BD4
		protected override string SerializeWorkItemState(SPDocumentChangeProcessingWorkItemPayload payload, ISPFileSystemEnumerator enumerator)
		{
			SPFilePostProcessorJobPayload spfilePostProcessorJobPayload = payload as SPFilePostProcessorJobPayload;
			if (spfilePostProcessorJobPayload == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7374297U, ULSCat.msoulscat_WSS_Files, "payload", typeof(ArgumentNullException));
			}
			if (enumerator == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7374298U, ULSCat.msoulscat_WSS_Files, "enumerator", typeof(ArgumentNullException));
			}
			XElement xelement = new XElement("Data");
			xelement.Add(new XElement("IsFolder", payload.IsFolder ? 1 : 0));
			if (!string.IsNullOrEmpty(spfilePostProcessorJobPayload.ForceReprocessExtensions))
			{
				xelement.Add(new XElement("ForceReprocessExtns", spfilePostProcessorJobPayload.ForceReprocessExtensions));
			}
			XElement xelement2 = new XElement("State");
			enumerator.SerializeStateTo(xelement2);
			xelement.Add(xelement2);
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			}))
			{
				XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
				xmlSerializerNamespaces.Add(string.Empty, string.Empty);
				xelement.WriteTo(xmlWriter);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005D7D RID: 23933 RVA: 0x002CAB0C File Offset: 0x002C8D0C
		protected override SPDocumentChangeProcessingWorkItemPayload ParseTextPayload(string textPayload)
		{
			SPFilePostProcessorJobPayload spfilePostProcessorJobPayload = new SPFilePostProcessorJobPayload();
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(textPayload)))
			{
				XElement xelement = XElement.Load(xmlReader);
				XElement xelement2 = xelement.Element("IsFolder");
				if (xelement2 != null)
				{
					spfilePostProcessorJobPayload.IsFolder = int.Parse(xelement2.Value, CultureInfo.InvariantCulture) == 1;
				}
				XElement xelement3 = xelement.Element("Level");
				if (xelement3 != null)
				{
					spfilePostProcessorJobPayload.FileLevel = byte.Parse(xelement3.Value, CultureInfo.InvariantCulture);
				}
				spfilePostProcessorJobPayload.EnumerationStateNode = xelement.Element("State");
				XElement xelement4 = xelement.Element("ForceReprocessExtns");
				if (xelement4 != null && !string.IsNullOrEmpty(xelement4.Value))
				{
					spfilePostProcessorJobPayload.ForceReprocessExtensions = xelement4.Value;
				}
				XElement xelement5 = xelement.Element("NextBSN");
				if (xelement5 != null)
				{
					spfilePostProcessorJobPayload.NextBsn = long.Parse(xelement5.Value, CultureInfo.InvariantCulture);
				}
				XElement xelement6 = xelement.Element("Source");
				if (xelement6 != null)
				{
					spfilePostProcessorJobPayload.SourceAction = (SPFilePostProcessorWorkItemSourceAction)short.Parse(xelement6.Value, CultureInfo.InvariantCulture);
				}
			}
			return spfilePostProcessorJobPayload;
		}

		// Token: 0x06005D7E RID: 23934 RVA: 0x002CAC5C File Offset: 0x002C8E5C
		private static bool IsEnabled(SPWebApplication webApp)
		{
			bool flag = !SPFarm.Local.ServerDebugFlags.Contains(25029);
			return flag && webApp.FileSavePostProcessExtensions.Count > 0;
		}

		// Token: 0x06005D7F RID: 23935 RVA: 0x002CAC94 File Offset: 0x002C8E94
		internal static SPFilePostProcessorJob.FileDetails GetFileDetails(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, bool shouldIgnoreExistingPreviews)
		{
			if (database == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7374299U, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
			}
			SPFilePostProcessorJob.FileDetails fileDetails = default(SPFilePostProcessorJob.FileDetails);
			using (SPSqlCommand spsqlCommand = SPFilePostProcessorJob.SPFileSystemEnumeratorHost.CreateGetPostProcessFileDetailsSqlCommand(database, siteId, docId, new byte?((byte)level), shouldIgnoreExistingPreviews))
			{
				List<SPSqlRowset> list = database.SqlSession.ExecuteReaderWithValues(spsqlCommand, CommandBehavior.SequentialAccess);
				if (list[0].RowCount == 1)
				{
					fileDetails.SiteId = siteId;
					fileDetails.DocId = docId;
					SPFilePostProcessorJob.ReadFileDetailsRow(database, list[0], 0, ref fileDetails);
				}
			}
			return fileDetails;
		}

		// Token: 0x06005D80 RID: 23936 RVA: 0x002CAD44 File Offset: 0x002C8F44
		private static void ReadFileDetailsRow(SPContentDatabase database, SPSqlRowset rs, int row, ref SPFilePostProcessorJob.FileDetails details)
		{
			object[] row2 = rs.GetRow(row);
			if (row2 != null && row2.Length > 11 && row2[11] == DBNull.Value)
			{
				ULS.SendTraceTag(7464853U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: File has Size=NULL. Ignore file.");
				details.Exists = false;
				return;
			}
			details.ServerRelativeUrl = "/" + rs.GetValue<string>(row, 0);
			details.ListId = rs.GetValue<Guid>(row, 1);
			details.ParentId = rs.GetValue<Guid>(row, 2);
			details.WebId = rs.GetValue<Guid>(row, 3);
			details.NextBsn = rs.GetValue<long>(row, 4);
			details.MetadataNextBsn = rs.GetValue<long>(row, 5);
			details.RbsCollectionId = rs.GetValue<int>(row, 6);
			details.ContentVersion = rs.GetValue<int>(row, 7);
			details.EtagVersion = rs.GetValue<int>(row, 9);
			details.Level = (SPFileLevel)rs.GetValue<byte>(row, 10);
			details.Size = rs.GetValue<int>(row, 11);
			details.StreamSchema = rs.GetValue<byte>(row, 12);
			if (database.SupportsGetSubscriptionIdInFilePostProcessing && row2[13] != DBNull.Value)
			{
				details.SubscriptionId = rs.GetValue<Guid>(row, 13);
			}
			if (database.SupportsBSNAllocatorsTable)
			{
				details.PreviewNextBsn = rs.GetValue<long>(row, 14);
				details.DocVizNextBsn = rs.GetValue<long>(row, 15);
			}
			else
			{
				details.PreviewNextBsn = details.MetadataNextBsn;
				details.DocVizNextBsn = details.MetadataNextBsn;
			}
			details.Exists = true;
		}

		// Token: 0x17001A29 RID: 6697
		// (get) Token: 0x06005D81 RID: 23937 RVA: 0x002CAEAB File Offset: 0x002C90AB
		internal static bool IgnoreFilePostProcessingFlag
		{
			get
			{
				return !SPFarm.CheckFlag(ServerDebugFlags.DisableFilePostProcessingForAllSites);
			}
		}

		// Token: 0x04003856 RID: 14422
		internal const string DefaultName = "job-file-post-processor";

		// Token: 0x04003857 RID: 14423
		private const string RootNodeName = "Data";

		// Token: 0x04003858 RID: 14424
		private const string IsFolderNodeName = "IsFolder";

		// Token: 0x04003859 RID: 14425
		private const string LevelNodeName = "Level";

		// Token: 0x0400385A RID: 14426
		private const string StateNodeName = "State";

		// Token: 0x0400385B RID: 14427
		private const string NextBSNNodeName = "NextBSN";

		// Token: 0x0400385C RID: 14428
		private const string ForceReprocessExtensionsNodeName = "ForceReprocessExtns";

		// Token: 0x0400385D RID: 14429
		private const string WorkItemSourceNodeName = "Source";

		// Token: 0x0400385E RID: 14430
		private const string ForceReprocessExtensionsWildcard = "*";

		// Token: 0x0400385F RID: 14431
		internal static Guid WorkItemTypeId = new Guid("26E3E6E1-0C0D-4384-A3D5-447FD61B300B");

		// Token: 0x04003860 RID: 14432
		private static Guid ForceFilePostProcessingIgnoreExistingStreamKillSwitch = new Guid("8EF5F2D7-5576-4E16-9627-AAB096357DED");

		// Token: 0x04003861 RID: 14433
		private SPFilePostProcessorJob.ISPFileSlimProcessor m_fileSlimProcessor = new SPFilePostProcessorJob.SPFileSlimProcessor();

		// Token: 0x020008CF RID: 2255
		internal struct FileDetails
		{
			// Token: 0x04003862 RID: 14434
			internal Guid SiteId;

			// Token: 0x04003863 RID: 14435
			internal Guid DocId;

			// Token: 0x04003864 RID: 14436
			internal Guid WebId;

			// Token: 0x04003865 RID: 14437
			internal Guid ListId;

			// Token: 0x04003866 RID: 14438
			internal Guid ParentId;

			// Token: 0x04003867 RID: 14439
			internal Guid SubscriptionId;

			// Token: 0x04003868 RID: 14440
			internal string ServerRelativeUrl;

			// Token: 0x04003869 RID: 14441
			internal int Size;

			// Token: 0x0400386A RID: 14442
			internal SPFileLevel Level;

			// Token: 0x0400386B RID: 14443
			internal byte StreamSchema;

			// Token: 0x0400386C RID: 14444
			internal int RbsCollectionId;

			// Token: 0x0400386D RID: 14445
			internal long MetadataNextBsn;

			// Token: 0x0400386E RID: 14446
			internal long PreviewNextBsn;

			// Token: 0x0400386F RID: 14447
			internal long DocVizNextBsn;

			// Token: 0x04003870 RID: 14448
			internal int EtagVersion;

			// Token: 0x04003871 RID: 14449
			internal int ContentVersion;

			// Token: 0x04003872 RID: 14450
			internal long NextBsn;

			// Token: 0x04003873 RID: 14451
			internal bool Exists;
		}

		// Token: 0x020008D8 RID: 2264
		internal class SPFileSlimToProcess : SPFileSystemEnumerator.SPFileSlimToProcess
		{
			// Token: 0x06005DB6 RID: 23990 RVA: 0x002CBFA1 File Offset: 0x002CA1A1
			internal SPFileSlimToProcess(Guid siteId, string serverRelativeUrl, Guid docId, SPFileLevel level, int histVer, SPFilePostProcessorJob.FileDetails fileDetails)
				: base(siteId, docId, level, histVer, serverRelativeUrl)
			{
				this.FileDetails = new SPFilePostProcessorJob.FileDetails?(fileDetails);
			}

			// Token: 0x06005DB7 RID: 23991 RVA: 0x002CBFBD File Offset: 0x002CA1BD
			internal SPFileSlimToProcess(Guid siteId, string serverRelativeUrl, Guid docId, SPFileLevel level, int histVer)
				: base(siteId, docId, level, histVer, serverRelativeUrl)
			{
			}

			// Token: 0x17001A3D RID: 6717
			// (get) Token: 0x06005DB8 RID: 23992 RVA: 0x002CBFCC File Offset: 0x002CA1CC
			// (set) Token: 0x06005DB9 RID: 23993 RVA: 0x002CBFD4 File Offset: 0x002CA1D4
			internal SPFilePostProcessorJob.FileDetails? FileDetails { get; set; }
		}

		// Token: 0x020008DA RID: 2266
		internal class SPFileSystemEnumeratorHost : ISPFileSystemEnumeratorHost
		{
			// Token: 0x06005DBD RID: 23997 RVA: 0x002CBFE0 File Offset: 0x002CA1E0
			internal SPFileSystemEnumeratorHost(long fetchLimit, SPFilePostProcessorJobPayload payload)
			{
				if (fetchLimit <= 0L)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7374300U, ULSCat.msoulscat_WSS_Files, "fetchLimit", typeof(ArgumentOutOfRangeException));
				}
				if (payload == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7374301U, ULSCat.msoulscat_WSS_Files, "payload", typeof(ArgumentNullException));
				}
				this.m_fetchLimit = fetchLimit;
				this.m_shouldIgnoreExistingThumbnails = payload.ShouldIgnoreExistingCachedStream;
			}

			// Token: 0x17001A3F RID: 6719
			// (get) Token: 0x06005DBE RID: 23998 RVA: 0x002CC04A File Offset: 0x002CA24A
			public long FetchLimit
			{
				get
				{
					return this.m_fetchLimit;
				}
			}

			// Token: 0x06005DBF RID: 23999 RVA: 0x002CC054 File Offset: 0x002CA254
			public bool EnumerateFolder(SPContentDatabase database, Guid siteId, Guid parentId, ref Guid lastDocId, out List<SPFileSystemEnumerator.SPDocToProcess> files, out List<SPFileSystemEnumerator.SPFolderToProcess> folders)
			{
				files = new List<SPFileSystemEnumerator.SPDocToProcess>();
				folders = new List<SPFileSystemEnumerator.SPFolderToProcess>();
				bool ignoreFilePostProcessingFlag = SPFilePostProcessorJob.IgnoreFilePostProcessingFlag;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumChildrenForPostProcessing(new Guid?(siteId), new Guid?(parentId), new Guid?(lastDocId), new long?(this.FetchLimit), new bool?(ignoreFilePostProcessingFlag)))
				{
					if (!database.SupportsIgnoreFilePostProcessingFlag)
					{
						spsqlCommand.Parameters.RemoveAt("@IgnoreFilePostProcessingFlag");
					}
					List<SPSqlRowset> list = database.SqlSession.ExecuteReaderWithValues(spsqlCommand, CommandBehavior.SequentialAccess);
					if (list.Count != 1 || list[0].RowCount == 0)
					{
						return false;
					}
					for (int i = 0; i < list[0].RowCount; i++)
					{
						string value = list[0].GetValue<string>(i, 0);
						Guid value2 = list[0].GetValue<Guid>(i, 1);
						Guid value3 = list[0].GetValue<Guid>(i, 2);
						bool value4 = list[0].GetValue<bool>(i, 3);
						if (value4)
						{
							folders.Add(new SPFileSystemEnumerator.SPFolderToProcess(siteId, value2, value3, Guid.Empty));
						}
						else
						{
							string text = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(value));
							if (SPFilePostProcessorJob.CanExtensionBePostProcessed(database.WebApplication, text))
							{
								files.Add(new SPFileSystemEnumerator.SPDocToProcess(siteId, value2, value3, value));
							}
						}
						lastDocId = value3;
					}
				}
				return true;
			}

			// Token: 0x06005DC0 RID: 24000 RVA: 0x002CC1D4 File Offset: 0x002CA3D4
			public List<SPFileSystemEnumerator.SPFileSlimToProcess> EnumerateCurrentStreams(SPContentDatabase database, Guid siteId, Guid docId)
			{
				if (database == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7374302U, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
				}
				List<SPFileSystemEnumerator.SPFileSlimToProcess> list = new List<SPFileSystemEnumerator.SPFileSlimToProcess>();
				using (SPSqlCommand spsqlCommand = SPFilePostProcessorJob.SPFileSystemEnumeratorHost.CreateGetPostProcessFileDetailsSqlCommand(database, siteId, docId, null, this.m_shouldIgnoreExistingThumbnails))
				{
					List<SPSqlRowset> list2 = database.SqlSession.ExecuteReaderWithValues(spsqlCommand, CommandBehavior.SequentialAccess);
					for (int i = 0; i < list2[0].RowCount; i++)
					{
						SPFilePostProcessorJob.FileDetails fileDetails = default(SPFilePostProcessorJob.FileDetails);
						fileDetails.SiteId = siteId;
						fileDetails.DocId = docId;
						SPFilePostProcessorJob.ReadFileDetailsRow(database, list2[0], i, ref fileDetails);
						if (fileDetails.Exists)
						{
							SPFilePostProcessorJob.SPFileSlimToProcess spfileSlimToProcess = new SPFilePostProcessorJob.SPFileSlimToProcess(siteId, fileDetails.ServerRelativeUrl, docId, fileDetails.Level, 0, fileDetails);
							list.Add(spfileSlimToProcess);
						}
					}
				}
				return list;
			}

			// Token: 0x06005DC1 RID: 24001 RVA: 0x002CC2C4 File Offset: 0x002CA4C4
			internal static SPSqlCommand CreateGetPostProcessFileDetailsSqlCommand(SPContentDatabase database, Guid siteId, Guid docId, byte? level, bool ignoreExistingPreviews)
			{
				if (database == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7374303U, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
				}
				bool? flag = null;
				if (database.StoredProceduresSchemaVersion >= new Version("16.0.71.0"))
				{
					flag = new bool?(ignoreExistingPreviews);
				}
				int? num = null;
				if (database.SupportsGetSubscriptionIdInFilePostProcessing)
				{
					TimeSpan? lifeTime = PartitionDefinition.Preview.LifeTime;
					int num2 = 60;
					if (lifeTime != null)
					{
						num2 = lifeTime.Value.Days;
					}
					else
					{
						ULS.SendTraceTag(22288600U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFilePostProcessWorkItem: getting preview partition expiration TimeSpan returns NULL, using the default one");
					}
					num = new int?(num2);
				}
				return SPStoredProceduresContent.proc_GetPostProcessFileDetails(new Guid?(siteId), new Guid?(docId), level, flag, num);
			}

			// Token: 0x040038A0 RID: 14496
			private long m_fetchLimit;

			// Token: 0x040038A1 RID: 14497
			private bool m_shouldIgnoreExistingThumbnails;
		}

		// Token: 0x020008DB RID: 2267
		internal interface ISPFileSlimProcessor
		{
			// Token: 0x06005DC2 RID: 24002
			SPDocumentChangeProcessingWorkItemJob.FileProcessingResult Process(SPFileSystemEnumerator.SPFileSlimToProcess fileSlim, SPContentDatabase database, SPFilePostProcessorJobPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb);
		}

		// Token: 0x020008DC RID: 2268
		internal class SPFileSlimProcessor : SPFilePostProcessorJob.ISPFileSlimProcessor
		{
			// Token: 0x06005DC3 RID: 24003 RVA: 0x002CC38C File Offset: 0x002CA58C
			public SPDocumentChangeProcessingWorkItemJob.FileProcessingResult Process(SPFileSystemEnumerator.SPFileSlimToProcess fileSlim, SPContentDatabase database, SPFilePostProcessorJobPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb)
			{
				if (fileSlim == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120157U, ULSCat.msoulscat_WSS_Files, "fileSlim", typeof(ArgumentNullException));
				}
				if (database == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120158U, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
				}
				if (payload == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7374304U, ULSCat.msoulscat_WSS_Files, "payload", typeof(ArgumentNullException));
				}
				SPFilePostProcessorJob.SPFileSlimToProcess spfileSlimToProcess = fileSlim as SPFilePostProcessorJob.SPFileSlimToProcess;
				if (spfileSlimToProcess == null)
				{
					spfileSlimToProcess = new SPFilePostProcessorJob.SPFileSlimToProcess(fileSlim.SiteId, fileSlim.ServerRelativeUrl, fileSlim.DocId, fileSlim.Level, fileSlim.HistVer);
				}
				SPDocumentChangeProcessingWorkItemJob.FileProcessingResult fileProcessingResult;
				if (!this.NeedsProcessing(spfileSlimToProcess, database, payload, out fileProcessingResult))
				{
					ULS.SendTraceTag(7120159U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Further processing is not needed [DocId:{0}] [SiteId:{1}]. Reason - {2}.", new object[]
					{
						fileSlim.DocId,
						fileSlim.SiteId,
						fileProcessingResult.ToString()
					});
					return fileProcessingResult;
				}
				return this.DoProcess(spfileSlimToProcess, payload, ref cachedSite, ref cachedWeb);
			}

			// Token: 0x06005DC4 RID: 24004 RVA: 0x002CC494 File Offset: 0x002CA694
			private bool NeedsProcessing(SPFilePostProcessorJob.SPFileSlimToProcess fileSlim, SPContentDatabase database, SPFilePostProcessorJobPayload payload, out SPDocumentChangeProcessingWorkItemJob.FileProcessingResult reason)
			{
				reason = SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.Succeeded;
				SPWebApplication webApplication = database.WebApplication;
				bool flag = false;
				if (!string.IsNullOrEmpty(fileSlim.ServerRelativeUrl))
				{
					string text = Path.GetExtension(fileSlim.ServerRelativeUrl).TrimStart(new char[] { '.' });
					if (!SPFilePostProcessorJob.CanExtensionBePostProcessed(webApplication, text))
					{
						reason = SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.ExtensionNotSupported;
						return false;
					}
					flag = true;
				}
				this.EnsureFileDetails(fileSlim, database, payload);
				SPFilePostProcessorJob.FileDetails value = fileSlim.FileDetails.Value;
				if (!value.Exists)
				{
					reason = SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.FileDoesNotExistOrAlreadyPostProcessed;
					return false;
				}
				if (!flag)
				{
					string text = Path.GetExtension(value.ServerRelativeUrl).TrimStart(new char[] { '.' });
					if (!SPFilePostProcessorJob.CanExtensionBePostProcessed(webApplication, text))
					{
						reason = SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.ExtensionNotSupported;
						return false;
					}
				}
				if (SPKillSwitch.IsActivated(new Guid("3F79CF90-3752-43A8-8CB0-231B5D36E169"), "4/11/2018", "ODWeb_NoBSNCheckInFilePostProcessing") && !payload.IsFolder && payload.NextBsn > 0L && payload.NextBsn != value.NextBsn)
				{
					ULS.SendTraceTag(22288601U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPFileSlimProcessor::NeedsProcessing: File has changed after the work item was added: file.NextBsn={0}, payload.NextBsn={1}", new object[] { value.NextBsn, payload.NextBsn });
					reason = SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.FileContentHasChanged;
					return false;
				}
				return true;
			}

			// Token: 0x06005DC5 RID: 24005 RVA: 0x002CC5D0 File Offset: 0x002CA7D0
			private void EnsureFileDetails(SPFilePostProcessorJob.SPFileSlimToProcess fileSlim, SPContentDatabase database, SPFilePostProcessorJobPayload payload)
			{
				if (fileSlim.FileDetails == null)
				{
					fileSlim.FileDetails = new SPFilePostProcessorJob.FileDetails?(SPFilePostProcessorJob.GetFileDetails(database, fileSlim.SiteId, fileSlim.DocId, fileSlim.Level, payload.ShouldIgnoreExistingCachedStream));
				}
			}

			// Token: 0x06005DC6 RID: 24006 RVA: 0x002CC618 File Offset: 0x002CA818
			private SPDocumentChangeProcessingWorkItemJob.FileProcessingResult DoProcess(SPFilePostProcessorJob.SPFileSlimToProcess fileSlim, SPFilePostProcessorJobPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb)
			{
				this.EnsureProperWeb(fileSlim, ref cachedSite, ref cachedWeb);
				if (cachedWeb != null && !cachedWeb.Provisioned)
				{
					ULS.SendTraceTag(36488014U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPFileSlimProcessor::DoProcess: Postpone file post processing as the web [WebID={0}] is in provisioning", new object[] { cachedWeb.ID });
					return SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.WebInProvisioning;
				}
				this.EnsureFileDetails(fileSlim, cachedSite.ContentDatabase, payload);
				SPFilePostProcessorJob.FileDetails value = fileSlim.FileDetails.Value;
				if (SPDocumentChangeProcessingWorkItemJob.IsExpFeatureEnabled(ExpFeatureId.MediaTAEnableAnalysisTimerJob, value.SubscriptionId))
				{
					ULS.SendTraceTag(22288602U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPFileSlimProcessor::DoProcess: MediaTAEnabledAnalysis timer job is enabled");
					this.DoMediaAnalysisProcess(value, cachedWeb, payload.WorkItemId, payload.SourceAction);
				}
				else
				{
					SPFileHistVerAlternateStreamSource spfileHistVerAlternateStreamSource = new SPFileHistVerAlternateStreamSource(cachedWeb, value);
					bool flag = !string.IsNullOrEmpty(payload.ForceReprocessExtensions);
					SPFileAlternateStreamStore spfileAlternateStreamStore = SPFileAlternateStreamStore.Create(spfileHistVerAlternateStreamSource);
					using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
					{
						using (spfileAlternateStreamStore.OpenAlternateStream(PartitionDefinition.DocVizPreview.Id.ToString("D"), 0U, !flag, true))
						{
						}
					}
				}
				return SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.Succeeded;
			}

			// Token: 0x06005DC7 RID: 24007 RVA: 0x002CC758 File Offset: 0x002CA958
			private void DoMediaAnalysisProcess(SPFilePostProcessorJob.FileDetails fileDetails, SPWeb cachedWeb, Guid spWorkItemId, SPFilePostProcessorWorkItemSourceAction sourceAction)
			{
				try
				{
					Path.GetExtension(fileDetails.ServerRelativeUrl).TrimStart(new char[] { '.' });
					SPWebApplication webApplication = cachedWeb.Site.WebApplication;
					string url = cachedWeb.Url;
					string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
					{
						new Uri(url).GetLeftPart(UriPartial.Authority),
						fileDetails.ServerRelativeUrl.TrimStart(new char[] { '/' })
					});
					SPMediaAnalysisDataContract spmediaAnalysisDataContract = new SPMediaAnalysisDataContract(fileDetails.WebId, fileDetails.SiteId, fileDetails.ListId, fileDetails.DocId, url, text, sourceAction, fileDetails.Level, cachedWeb.Language);
					spmediaAnalysisDataContract.SharePointWorkItemId = spWorkItemId;
					ULS.SendTraceTag(22288603U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "SPFileSlimProcessor::DoMediaAnalysisProcess: Calling media analysis service. MediaData=[{0}]", new object[] { spmediaAnalysisDataContract.ToString() });
					ULS.SendTraceTag(22288604U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "SPFileSlimProcessor::DoMediaAnalysisProcess: Getting S2S OAuth2BearerCredential for realm [{0}]", new object[] { fileDetails.SubscriptionId });
					ICredentials spcredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(webApplication, fileDetails.SubscriptionId);
					MediaTAServiceManager.SendAnalysisRequest(spmediaAnalysisDataContract, spcredentialForAppOnly, 3);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22288605U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPFileSlimProcessor::DoMediaAnalysisProcess: Unexpected failure when calling mediaTA analysis service: {0}", new object[] { ex.ToString() });
					throw;
				}
			}

			// Token: 0x06005DC8 RID: 24008 RVA: 0x002CC8E0 File Offset: 0x002CAAE0
			private void EnsureProperWeb(SPFilePostProcessorJob.SPFileSlimToProcess fileSlim, ref SPSite cachedSite, ref SPWeb cachedWeb)
			{
				using (new SPMonitoredScope("SPFilePostProcessorJob.EnsureProperWeb"))
				{
					if (cachedSite == null || cachedSite.ID != fileSlim.SiteId)
					{
						cachedSite = new SPSite(fileSlim.SiteId, SPUserToken.SystemAccount);
					}
					if (cachedWeb == null || cachedWeb.ID != fileSlim.FileDetails.Value.WebId)
					{
						cachedWeb = cachedSite.OpenWeb(fileSlim.FileDetails.Value.WebId);
					}
				}
			}
		}
	}
}
