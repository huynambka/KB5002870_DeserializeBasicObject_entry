using System;
using System.Collections.Generic;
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

namespace Microsoft.SharePoint.Administration;

internal sealed class SPFilePostProcessorJob : SPDocumentChangeProcessingWorkItemJob
{
	internal struct FileDetails
	{
		internal Guid SiteId;

		internal Guid DocId;

		internal Guid WebId;

		internal Guid ListId;

		internal Guid ParentId;

		internal Guid SubscriptionId;

		internal string ServerRelativeUrl;

		internal int Size;

		internal SPFileLevel Level;

		internal byte StreamSchema;

		internal int RbsCollectionId;

		internal long MetadataNextBsn;

		internal long PreviewNextBsn;

		internal long DocVizNextBsn;

		internal int EtagVersion;

		internal int ContentVersion;

		internal long NextBsn;

		internal bool Exists;
	}

	internal class SPFileSlimToProcess : SPFileSystemEnumerator.SPFileSlimToProcess
	{
		internal FileDetails? FileDetails { get; set; }

		internal SPFileSlimToProcess(Guid siteId, string serverRelativeUrl, Guid docId, SPFileLevel level, int histVer, FileDetails fileDetails)
			: base(siteId, docId, level, histVer, serverRelativeUrl)
		{
			FileDetails = fileDetails;
		}

		internal SPFileSlimToProcess(Guid siteId, string serverRelativeUrl, Guid docId, SPFileLevel level, int histVer)
			: base(siteId, docId, level, histVer, serverRelativeUrl)
		{
		}
	}

	internal class SPFileSystemEnumeratorHost : ISPFileSystemEnumeratorHost
	{
		private long m_fetchLimit;

		private bool m_shouldIgnoreExistingThumbnails;

		public long FetchLimit => m_fetchLimit;

		internal SPFileSystemEnumeratorHost(long fetchLimit, SPFilePostProcessorJobPayload payload)
		{
			if (fetchLimit <= 0)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7374300u, ULSCat.msoulscat_WSS_Files, "fetchLimit", typeof(ArgumentOutOfRangeException));
			}
			if (payload == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7374301u, ULSCat.msoulscat_WSS_Files, "payload", typeof(ArgumentNullException));
			}
			m_fetchLimit = fetchLimit;
			m_shouldIgnoreExistingThumbnails = payload.ShouldIgnoreExistingCachedStream;
		}

		public bool EnumerateFolder(SPContentDatabase database, Guid siteId, Guid parentId, ref Guid lastDocId, out List<SPFileSystemEnumerator.SPDocToProcess> files, out List<SPFileSystemEnumerator.SPFolderToProcess> folders)
		{
			files = new List<SPFileSystemEnumerator.SPDocToProcess>();
			folders = new List<SPFileSystemEnumerator.SPFolderToProcess>();
			bool ignoreFilePostProcessingFlag = IgnoreFilePostProcessingFlag;
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumChildrenForPostProcessing(siteId, parentId, lastDocId, FetchLimit, ignoreFilePostProcessingFlag))
			{
				if (!database.SupportsIgnoreFilePostProcessingFlag)
				{
					sPSqlCommand.Parameters.RemoveAt("@IgnoreFilePostProcessingFlag");
				}
				List<SPSqlRowset> list = database.SqlSession.ExecuteReaderWithValues(sPSqlCommand);
				if (list.Count != 1 || list[0].RowCount == 0)
				{
					return false;
				}
				for (int i = 0; i < list[0].RowCount; i++)
				{
					string value = list[0].GetValue<string>(i, 0);
					Guid value2 = list[0].GetValue<Guid>(i, 1);
					Guid value3 = list[0].GetValue<Guid>(i, 2);
					if (list[0].GetValue<bool>(i, 3))
					{
						folders.Add(new SPFileSystemEnumerator.SPFolderToProcess(siteId, value2, value3, Guid.Empty));
					}
					else
					{
						string extension = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(value));
						if (CanExtensionBePostProcessed(database.WebApplication, extension))
						{
							files.Add(new SPFileSystemEnumerator.SPDocToProcess(siteId, value2, value3, value));
						}
					}
					lastDocId = value3;
				}
			}
			return true;
		}

		public List<SPFileSystemEnumerator.SPFileSlimToProcess> EnumerateCurrentStreams(SPContentDatabase database, Guid siteId, Guid docId)
		{
			if (database == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7374302u, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
			}
			List<SPFileSystemEnumerator.SPFileSlimToProcess> list = new List<SPFileSystemEnumerator.SPFileSlimToProcess>();
			using SPSqlCommand sPSqlCommand = CreateGetPostProcessFileDetailsSqlCommand(database, siteId, docId, null, m_shouldIgnoreExistingThumbnails);
			List<SPSqlRowset> list2 = database.SqlSession.ExecuteReaderWithValues(sPSqlCommand);
			for (int i = 0; i < list2[0].RowCount; i++)
			{
				FileDetails details = new FileDetails
				{
					SiteId = siteId,
					DocId = docId
				};
				ReadFileDetailsRow(database, list2[0], i, ref details);
				if (details.Exists)
				{
					SPFileSlimToProcess item = new SPFileSlimToProcess(siteId, details.ServerRelativeUrl, docId, details.Level, 0, details);
					list.Add(item);
				}
			}
			return list;
		}

		internal static SPSqlCommand CreateGetPostProcessFileDetailsSqlCommand(SPContentDatabase database, Guid siteId, Guid docId, byte? level, bool ignoreExistingPreviews)
		{
			if (database == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7374303u, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
			}
			bool? ignoreExistingPreview = null;
			if (database.StoredProceduresSchemaVersion >= new Version("16.0.71.0"))
			{
				ignoreExistingPreview = ignoreExistingPreviews;
			}
			int? processDaysOffset = null;
			if (database.SupportsGetSubscriptionIdInFilePostProcessing)
			{
				TimeSpan? lifeTime = PartitionDefinition.Preview.LifeTime;
				int value = 60;
				if (lifeTime.HasValue)
				{
					value = lifeTime.Value.Days;
				}
				else
				{
					ULS.SendTraceTag(22288600u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFilePostProcessWorkItem: getting preview partition expiration TimeSpan returns NULL, using the default one");
				}
				processDaysOffset = value;
			}
			return SPStoredProceduresContent.proc_GetPostProcessFileDetails(siteId, docId, level, ignoreExistingPreview, processDaysOffset);
		}
	}

	internal interface ISPFileSlimProcessor
	{
		FileProcessingResult Process(SPFileSystemEnumerator.SPFileSlimToProcess fileSlim, SPContentDatabase database, SPFilePostProcessorJobPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb);
	}

	internal class SPFileSlimProcessor : ISPFileSlimProcessor
	{
		public FileProcessingResult Process(SPFileSystemEnumerator.SPFileSlimToProcess fileSlim, SPContentDatabase database, SPFilePostProcessorJobPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb)
		{
			if (fileSlim == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120157u, ULSCat.msoulscat_WSS_Files, "fileSlim", typeof(ArgumentNullException));
			}
			if (database == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120158u, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
			}
			if (payload == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7374304u, ULSCat.msoulscat_WSS_Files, "payload", typeof(ArgumentNullException));
			}
			SPFileSlimToProcess sPFileSlimToProcess = fileSlim as SPFileSlimToProcess;
			if (sPFileSlimToProcess == null)
			{
				sPFileSlimToProcess = new SPFileSlimToProcess(fileSlim.SiteId, fileSlim.ServerRelativeUrl, fileSlim.DocId, fileSlim.Level, fileSlim.HistVer);
			}
			if (!NeedsProcessing(sPFileSlimToProcess, database, payload, out var reason))
			{
				ULS.SendTraceTag(7120159u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Further processing is not needed [DocId:{0}] [SiteId:{1}]. Reason - {2}.", fileSlim.DocId, fileSlim.SiteId, reason.ToString());
				return reason;
			}
			return DoProcess(sPFileSlimToProcess, payload, ref cachedSite, ref cachedWeb);
		}

		private bool NeedsProcessing(SPFileSlimToProcess fileSlim, SPContentDatabase database, SPFilePostProcessorJobPayload payload, out FileProcessingResult reason)
		{
			reason = FileProcessingResult.Succeeded;
			string text = null;
			SPWebApplication webApplication = database.WebApplication;
			bool flag = false;
			if (!string.IsNullOrEmpty(fileSlim.ServerRelativeUrl))
			{
				text = Path.GetExtension(fileSlim.ServerRelativeUrl).TrimStart('.');
				if (!CanExtensionBePostProcessed(webApplication, text))
				{
					reason = FileProcessingResult.ExtensionNotSupported;
					return false;
				}
				flag = true;
			}
			EnsureFileDetails(fileSlim, database, payload);
			FileDetails value = fileSlim.FileDetails.Value;
			if (!value.Exists)
			{
				reason = FileProcessingResult.FileDoesNotExistOrAlreadyPostProcessed;
				return false;
			}
			if (!flag)
			{
				text = Path.GetExtension(value.ServerRelativeUrl).TrimStart('.');
				if (!CanExtensionBePostProcessed(webApplication, text))
				{
					reason = FileProcessingResult.ExtensionNotSupported;
					return false;
				}
			}
			if (SPKillSwitch.IsActivated(new Guid("3F79CF90-3752-43A8-8CB0-231B5D36E169"), "4/11/2018", "ODWeb_NoBSNCheckInFilePostProcessing") && !payload.IsFolder && payload.NextBsn > 0 && payload.NextBsn != value.NextBsn)
			{
				ULS.SendTraceTag(22288601u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPFileSlimProcessor::NeedsProcessing: File has changed after the work item was added: file.NextBsn={0}, payload.NextBsn={1}", value.NextBsn, payload.NextBsn);
				reason = FileProcessingResult.FileContentHasChanged;
				return false;
			}
			return true;
		}

		private void EnsureFileDetails(SPFileSlimToProcess fileSlim, SPContentDatabase database, SPFilePostProcessorJobPayload payload)
		{
			if (!fileSlim.FileDetails.HasValue)
			{
				fileSlim.FileDetails = GetFileDetails(database, fileSlim.SiteId, fileSlim.DocId, fileSlim.Level, payload.ShouldIgnoreExistingCachedStream);
			}
		}

		private FileProcessingResult DoProcess(SPFileSlimToProcess fileSlim, SPFilePostProcessorJobPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb)
		{
			EnsureProperWeb(fileSlim, ref cachedSite, ref cachedWeb);
			if (cachedWeb != null && !cachedWeb.Provisioned)
			{
				ULS.SendTraceTag(36488014u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPFileSlimProcessor::DoProcess: Postpone file post processing as the web [WebID={0}] is in provisioning", cachedWeb.ID);
				return FileProcessingResult.WebInProvisioning;
			}
			EnsureFileDetails(fileSlim, cachedSite.ContentDatabase, payload);
			FileDetails value = fileSlim.FileDetails.Value;
			if (SPDocumentChangeProcessingWorkItemJob.IsExpFeatureEnabled(ExpFeatureId.MediaTAEnableAnalysisTimerJob, value.SubscriptionId))
			{
				ULS.SendTraceTag(22288602u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPFileSlimProcessor::DoProcess: MediaTAEnabledAnalysis timer job is enabled");
				DoMediaAnalysisProcess(value, cachedWeb, payload.WorkItemId, payload.SourceAction);
			}
			else
			{
				SPFileHistVerAlternateStreamSource histFile = new SPFileHistVerAlternateStreamSource(cachedWeb, value);
				bool flag = !string.IsNullOrEmpty(payload.ForceReprocessExtensions);
				SPFileAlternateStreamStore sPFileAlternateStreamStore = SPFileAlternateStreamStore.Create(histFile);
				using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
				{
					using (sPFileAlternateStreamStore.OpenAlternateStream(PartitionDefinition.DocVizPreview.Id.ToString("D"), 0u, !flag, throwOnWriteStreamFails: true))
					{
					}
				}
			}
			return FileProcessingResult.Succeeded;
		}

		private void DoMediaAnalysisProcess(FileDetails fileDetails, SPWeb cachedWeb, Guid spWorkItemId, SPFilePostProcessorWorkItemSourceAction sourceAction)
		{
			try
			{
				Path.GetExtension(fileDetails.ServerRelativeUrl).TrimStart('.');
				SPWebApplication webApplication = cachedWeb.Site.WebApplication;
				string url = cachedWeb.Url;
				string originalUrl = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
				{
					new Uri(url).GetLeftPart(UriPartial.Authority),
					fileDetails.ServerRelativeUrl.TrimStart('/')
				});
				SPMediaAnalysisDataContract sPMediaAnalysisDataContract = new SPMediaAnalysisDataContract(fileDetails.WebId, fileDetails.SiteId, fileDetails.ListId, fileDetails.DocId, url, originalUrl, sourceAction, fileDetails.Level, cachedWeb.Language);
				sPMediaAnalysisDataContract.SharePointWorkItemId = spWorkItemId;
				ULS.SendTraceTag(22288603u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "SPFileSlimProcessor::DoMediaAnalysisProcess: Calling media analysis service. MediaData=[{0}]", sPMediaAnalysisDataContract.ToString());
				ULS.SendTraceTag(22288604u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "SPFileSlimProcessor::DoMediaAnalysisProcess: Getting S2S OAuth2BearerCredential for realm [{0}]", fileDetails.SubscriptionId);
				ICredentials sPCredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(webApplication, fileDetails.SubscriptionId);
				MediaTAServiceManager.SendAnalysisRequest(sPMediaAnalysisDataContract, sPCredentialForAppOnly);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22288605u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPFileSlimProcessor::DoMediaAnalysisProcess: Unexpected failure when calling mediaTA analysis service: {0}", ex.ToString());
				throw;
			}
		}

		private void EnsureProperWeb(SPFileSlimToProcess fileSlim, ref SPSite cachedSite, ref SPWeb cachedWeb)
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

	internal const string DefaultName = "job-file-post-processor";

	private const string RootNodeName = "Data";

	private const string IsFolderNodeName = "IsFolder";

	private const string LevelNodeName = "Level";

	private const string StateNodeName = "State";

	private const string NextBSNNodeName = "NextBSN";

	private const string ForceReprocessExtensionsNodeName = "ForceReprocessExtns";

	private const string WorkItemSourceNodeName = "Source";

	private const string ForceReprocessExtensionsWildcard = "*";

	internal static Guid WorkItemTypeId = new Guid("26E3E6E1-0C0D-4384-A3D5-447FD61B300B");

	private static Guid ForceFilePostProcessingIgnoreExistingStreamKillSwitch = new Guid("8EF5F2D7-5576-4E16-9627-AAB096357DED");

	private ISPFileSlimProcessor m_fileSlimProcessor = new SPFileSlimProcessor();

	public override string DisplayName => SPResource.GetString("FilePostProcessorJobTitle");

	public override string Description => SPResource.GetString("FilePostProcessorJobDescription");

	internal static bool ForceSPFilePostProcessingIgnoreExistingStream => !SPKillSwitch.IsActivated(ForceFilePostProcessingIgnoreExistingStreamKillSwitch, "4/11/2017", "ODWeb_ForceFilePostProcessingIgnoreAlternateStream");

	internal static bool IgnoreFilePostProcessingFlag => !SPFarm.CheckFlag((ServerDebugFlags)52023);

	public SPFilePostProcessorJob()
	{
	}

	public SPFilePostProcessorJob(SPWebApplication webApp)
		: this("job-file-post-processor", webApp)
	{
	}

	public SPFilePostProcessorJob(string name, SPWebApplication webApp)
		: base(name, webApp, SPJobLockType.ContentDatabase)
	{
	}

	internal SPFilePostProcessorJob(ISPFileSlimProcessor fileSlimProcessor, ISPFileSystemEnumeratorFactory fileSystemEnumeratorFactory)
		: base(fileSystemEnumeratorFactory)
	{
		m_fileSlimProcessor = fileSlimProcessor;
	}

	public override Guid WorkItemType()
	{
		return WorkItemTypeId;
	}

	internal static bool CanExtensionBePostProcessed(SPWebApplication webapp, string extension)
	{
		if (webapp == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120154u, ULSCat.msoulscat_WSS_Files, "webapp", typeof(ArgumentNullException));
		}
		if (string.IsNullOrEmpty(extension))
		{
			return false;
		}
		if (!IsEnabled(webapp))
		{
			return false;
		}
		if (!webapp.InternalFileSavePostProcessExtensions.ContainExtension(extension))
		{
			ULS.SendTraceTag(23131618u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPFilePostProcessorJob::CanExtensionBePostprocessed: Not supported file extension: {0}", extension);
			return false;
		}
		if (!SPDocumentChangeProcessingWorkItemJob.IsExpFeatureEnabled(ExpFeatureId.MediaTAEnableAnalysisTimerJob, Guid.Empty))
		{
			byte partition;
			Guid partitionGuid;
			ExtendedGuid streamId;
			SPAlternateStreamProvider alternateStreamProvider = SPFileAlternateStreamStore.GetAlternateStreamProvider(webapp, PartitionDefinition.DocVizPreview.Id.ToString("D"), 0u, extension, out partition, out partitionGuid, out streamId, throwOnNotFound: false);
			return alternateStreamProvider != null;
		}
		return true;
	}

	internal static bool IsMediaTAAnalysisTimerJobEnabled(Guid siteSubsriptionId)
	{
		try
		{
			return DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.MediaTAEnableAnalysisTimerJob, null, siteSubsriptionId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24641690u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "SPFileSlimProcessor::IsMediaTAAnalysisTimerJobEnabled: Unexpected failure when checking MediaTAEnableAnalysisTimerJob: {0}", ex.ToString());
		}
		return false;
	}

	protected override bool IsEnabled(SPContentDatabase database)
	{
		if (database.StoredProceduresSchemaVersion >= new Version("16.0.67.0"))
		{
			return IsEnabled(database.WebApplication);
		}
		return false;
	}

	protected override ISPFileSystemEnumeratorHost GetFileSystemEnumeratorHost(SPDocumentChangeProcessingWorkItemPayload payload)
	{
		return new SPFileSystemEnumeratorHost(base.FetchLimit, payload as SPFilePostProcessorJobPayload);
	}

	protected override FileProcessingResult Process(SPContentDatabase database, SPFileSystemEnumerator.SPFileSlimToProcess file, SPDocumentChangeProcessingWorkItemPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb)
	{
		if (database == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120155u, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
		}
		if (file == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120156u, ULSCat.msoulscat_WSS_Files, "file", typeof(ArgumentNullException));
		}
		return m_fileSlimProcessor.Process(file, database, payload as SPFilePostProcessorJobPayload, ref cachedSite, ref cachedWeb);
	}

	protected override string SerializeWorkItemState(SPDocumentChangeProcessingWorkItemPayload payload, ISPFileSystemEnumerator enumerator)
	{
		SPFilePostProcessorJobPayload sPFilePostProcessorJobPayload = payload as SPFilePostProcessorJobPayload;
		if (sPFilePostProcessorJobPayload == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7374297u, ULSCat.msoulscat_WSS_Files, "payload", typeof(ArgumentNullException));
		}
		if (enumerator == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7374298u, ULSCat.msoulscat_WSS_Files, "enumerator", typeof(ArgumentNullException));
		}
		XElement xElement = new XElement("Data");
		xElement.Add(new XElement("IsFolder", payload.IsFolder ? 1 : 0));
		if (!string.IsNullOrEmpty(sPFilePostProcessorJobPayload.ForceReprocessExtensions))
		{
			xElement.Add(new XElement("ForceReprocessExtns", sPFilePostProcessorJobPayload.ForceReprocessExtensions));
		}
		XElement xElement2 = new XElement("State");
		enumerator.SerializeStateTo(xElement2);
		xElement.Add(xElement2);
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter writer = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			OmitXmlDeclaration = true
		}))
		{
			XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
			xmlSerializerNamespaces.Add(string.Empty, string.Empty);
			xElement.WriteTo(writer);
		}
		return stringBuilder.ToString();
	}

	protected override SPDocumentChangeProcessingWorkItemPayload ParseTextPayload(string textPayload)
	{
		SPFilePostProcessorJobPayload sPFilePostProcessorJobPayload = new SPFilePostProcessorJobPayload();
		using (XmlReader reader = XmlReader.Create(new StringReader(textPayload)))
		{
			XElement xElement = XElement.Load(reader);
			XElement xElement2 = xElement.Element("IsFolder");
			if (xElement2 != null)
			{
				sPFilePostProcessorJobPayload.IsFolder = int.Parse(xElement2.Value, CultureInfo.InvariantCulture) == 1;
			}
			XElement xElement3 = xElement.Element("Level");
			if (xElement3 != null)
			{
				sPFilePostProcessorJobPayload.FileLevel = byte.Parse(xElement3.Value, CultureInfo.InvariantCulture);
			}
			sPFilePostProcessorJobPayload.EnumerationStateNode = xElement.Element("State");
			XElement xElement4 = xElement.Element("ForceReprocessExtns");
			if (xElement4 != null && !string.IsNullOrEmpty(xElement4.Value))
			{
				sPFilePostProcessorJobPayload.ForceReprocessExtensions = xElement4.Value;
			}
			XElement xElement5 = xElement.Element("NextBSN");
			if (xElement5 != null)
			{
				sPFilePostProcessorJobPayload.NextBsn = long.Parse(xElement5.Value, CultureInfo.InvariantCulture);
			}
			XElement xElement6 = xElement.Element("Source");
			if (xElement6 != null)
			{
				sPFilePostProcessorJobPayload.SourceAction = (SPFilePostProcessorWorkItemSourceAction)short.Parse(xElement6.Value, CultureInfo.InvariantCulture);
			}
		}
		return sPFilePostProcessorJobPayload;
	}

	private static bool IsEnabled(SPWebApplication webApp)
	{
		if (!SPFarm.Local.ServerDebugFlags.Contains(25029))
		{
			return webApp.FileSavePostProcessExtensions.Count > 0;
		}
		return false;
	}

	internal static FileDetails GetFileDetails(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, bool shouldIgnoreExistingPreviews)
	{
		if (database == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7374299u, ULSCat.msoulscat_WSS_Files, "database", typeof(ArgumentNullException));
		}
		FileDetails details = default(FileDetails);
		using (SPSqlCommand sPSqlCommand = SPFileSystemEnumeratorHost.CreateGetPostProcessFileDetailsSqlCommand(database, siteId, docId, (byte)level, shouldIgnoreExistingPreviews))
		{
			List<SPSqlRowset> list = null;
			list = database.SqlSession.ExecuteReaderWithValues(sPSqlCommand);
			if (list[0].RowCount == 1)
			{
				details.SiteId = siteId;
				details.DocId = docId;
				ReadFileDetailsRow(database, list[0], 0, ref details);
			}
		}
		return details;
	}

	private static void ReadFileDetailsRow(SPContentDatabase database, SPSqlRowset rs, int row, ref FileDetails details)
	{
		object[] row2 = rs.GetRow(row);
		if (row2 != null && row2.Length > 11 && row2[11] == DBNull.Value)
		{
			ULS.SendTraceTag(7464853u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: File has Size=NULL. Ignore file.");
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
}
