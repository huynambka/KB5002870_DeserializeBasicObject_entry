using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.DirectoryServices;
using System.Globalization;
using System.IdentityModel.Claims;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Workflow.ComponentModel.Compiler;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.XPath;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.PerformanceTracing;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Win32;
using Microsoft.SharePoint.Workflow;
using Microsoft.Web.Design.Server;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020001DD RID: 477
	[ClientCallableType(Name = "Utility", ServerTypeId = "{16f43e7e-bf35-475d-b677-9dc61e549339}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPUtility
	{
		// Token: 0x060017C4 RID: 6084 RVA: 0x0019E1AE File Offset: 0x0019C3AE
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static Stream ExecuteCobaltRequest(Stream inputStream, SPFile spFile = null, QuotaLimits quotaLimits = null)
		{
			return SPUtility.ExecuteCobaltRequest(inputStream, null, spFile, quotaLimits);
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x0019E1B9 File Offset: 0x0019C3B9
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal static Stream ExecuteCobaltRequest(Stream inputStream, SPFileSaveBinaryParameters saveBinaryParameters, SPFile spFile = null, QuotaLimits quotaLimits = null)
		{
			return SPProtocolRequestBatchExecutor.Execute((SPContext.Current != null) ? SPContext.Current.Web : null, inputStream, spFile, saveBinaryParameters, quotaLimits);
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0019E1D8 File Offset: 0x0019C3D8
		internal static CobaltEndpoint GetCobaltEndpointForFile(SPFile spFile)
		{
			return new SPUtility.CobaltEndpointImpl(spFile);
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x0019E1E0 File Offset: 0x0019C3E0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal static void ExecuteCobaltRequestBatch(RequestBatch requestBatch, DisposalEscrow disposalEscrow, SPFile spFile = null, string loggingTag = null, SPFileSaveBinaryParameters saveBinaryParams = null, SPFileLevel? levelOverride = null)
		{
			using (new LogScope(ComponentId.SharePoint, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "ExecuteCobaltRequestBatch"))
			{
				SPRequestBatchExecutor.Execute(disposalEscrow, requestBatch, spFile, saveBinaryParams, levelOverride);
			}
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x0019E228 File Offset: 0x0019C428
		internal static void CheckSpFile(SPFile spFile, RequestBatch requestBatch)
		{
			using (ComponentTracer.Create(ComponentId.SharePoint, Log.Level.Verbose, "CheckSpFile", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\ExecuteCobaltRequest.cs", 855))
			{
				DiagnosticRequestBatchOption diagnosticRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<DiagnosticRequestBatchOption>();
				if (spFile.Web.CurrentUser == null || (diagnosticRequestBatchOption != null && diagnosticRequestBatchOption.Input.ForcedRequestBatchFailures.HasFlag(ForcedRequestBatchFailures.FileUnauthorizedAccess)))
				{
					throw new ErrorException(new Error(ErrorValue.FileUnauthorizedAccess, 0U), 0U);
				}
				if ((!spFile.SkipIrmChecks && spFile.IsIRMed) || (diagnosticRequestBatchOption != null && diagnosticRequestBatchOption.Input.ForcedRequestBatchFailures.HasFlag(ForcedRequestBatchFailures.IrmProtected)))
				{
					throw new ErrorException(new Error(ErrorValue.IrmDocLibarysOnlySupportWebDav, 0U), 0U);
				}
				if (spFile.Exists && spFile.StreamSchema.GetCobaltFileSchema() == CobaltFilePartition.Schema.StreamBlobVirtual)
				{
					Error error = new Error(ErrorValue.IrmDocLibarysOnlySupportWebDav, "File schema doesn't support Cobalt request to the content partition.", 0U)
					{
						ChainedError = new Error(ErrorValue.UriCurrentlyOnlySupportWebDav, 0U)
					};
					throw new ErrorException(error, 0U);
				}
			}
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x0019E3AC File Offset: 0x0019C5AC
		internal static SPFile GetFileForRequestBatch(SPWeb spWeb, RequestBatch requestBatch)
		{
			SPFile spfile2;
			using (ComponentTracer.Create(ComponentId.SharePoint, Log.Level.Verbose, "GetFileForRequestBatch", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\ExecuteCobaltRequest.cs", 900))
			{
				SPFile spfile = null;
				GenericRequestBatchOption genericRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<GenericRequestBatchOption>();
				if (genericRequestBatchOption == null)
				{
					throw new ErrorException(ErrorValue.NoResourceSpecified, 0U);
				}
				if (!string.IsNullOrEmpty(genericRequestBatchOption.Input.CorrelationId))
				{
					Log.WriteTag(17364387U, ComponentId.SharePoint, Log.Level.Info, "Client CorrelationId: {0}", new object[] { genericRequestBatchOption.Input.CorrelationId });
				}
				SPUtility.EnsureAuthentication(spWeb);
				if (!spWeb.DoesUserHavePermissions(SPBasePermissions.UseRemoteAPIs))
				{
					throw new ErrorException(new Error(ErrorValue.FileUnauthorizedAccess, 0U), 0U);
				}
				SPResourcePath spresourcePath = null;
				if (!string.IsNullOrEmpty(genericRequestBatchOption.Input.DocUrl))
				{
					string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(genericRequestBatchOption.Input.DocUrl, false);
					string text2 = SPHttpUtility.UrlPathDecode(text, false);
					spresourcePath = SPResourcePath.FromDecodedUrl(text2);
				}
				string resourceId = genericRequestBatchOption.Input.ResourceId;
				string parentFolderResourceId = genericRequestBatchOption.Input.ParentFolderResourceId;
				bool useResourceId = genericRequestBatchOption.Input.UseResourceId;
				if (!useResourceId || string.IsNullOrEmpty(resourceId))
				{
					if (spresourcePath == null)
					{
						throw new ErrorException(ErrorValue.InvalidUrl, 0U);
					}
					if (useResourceId && !string.IsNullOrEmpty(parentFolderResourceId))
					{
						bool? flag = null;
						flag = (from x in requestBatch.Requests
							select x.RequestOptions.OptionOrNull<WssCellRequestOption>() into x
							where x != null && x.Input.ExpectNoFileExists != null
							select x.Input.ExpectNoFileExists).FirstOrDefault<bool?>();
						if (flag == null)
						{
							if (requestBatch.Requests.OfType<PutChangesRequest>().Any<PutChangesRequest>((PutChangesRequest x) => x.Input.ClientKnowledge == null || x.Input.ClientKnowledge.KnowsNothing))
							{
								flag = new bool?(true);
							}
						}
						if (flag == null)
						{
							flag = new bool?(requestBatch.Requests.All<Request>((Request x) => x.RequestCategory != RequestCategory.DocMetaInfoAndVersions));
						}
						if (flag.Value)
						{
							SPFolder spfolder = null;
							try
							{
								spfolder = SyncUtils.SPFolderFromResourceId(spWeb, parentFolderResourceId);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(17364422U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SyncUtils.SPFileFromResourceId threw exception: {0}", new object[] { ex.ToString() });
								throw new ErrorException(new Error(ErrorValue.ResourceIdDoesNotExist, 0U)
								{
									ChainedError = new Error(ErrorValue.InvalidResourceIdFormat, 0U)
								}, 0U);
							}
							if (spfolder == null || !spfolder.Exists)
							{
								Guid guid;
								if (!Guid.TryParse(parentFolderResourceId, out guid))
								{
									throw new ErrorException(new Error(ErrorValue.ParentFolderResourceIdDoesNotExist, 0U)
									{
										ChainedError = new Error(ErrorValue.InvalidResourceIdFormat, 0U)
									}, 0U);
								}
								spfolder = spWeb.GetFolder(guid);
							}
							if (spfolder == null || !spfolder.Exists)
							{
								throw new ErrorException(new Error(ErrorValue.ParentFolderResourceIdDoesNotExist, 0U), 0U);
							}
							string text3 = spfolder.Url;
							if (!text3.EndsWith("/", StringComparison.CurrentCultureIgnoreCase))
							{
								text3 += "/";
							}
							spresourcePath = SPResourcePath.FromDecodedUrl(text3 + Path.GetFileName(spresourcePath.DecodedUrl));
						}
					}
					spfile = spWeb.GetFile(spresourcePath);
					SPUtility.CheckSpFilePermissions(spfile);
				}
				else
				{
					try
					{
						spfile = SyncUtils.SPFileFromResourceId(spWeb, resourceId);
						SPUtility.CheckSpFilePermissions(spfile);
					}
					catch (FormatException ex2)
					{
						ULS.SendTraceTag(17369110U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SyncUtils.SPFileFromResourceId threw FormatException, falling back to DocId lookup. Exception details: {0}", new object[] { ex2.ToString() });
					}
					if (spfile == null || !spfile.Exists)
					{
						Guid guid2;
						if (!Guid.TryParse(resourceId, out guid2))
						{
							throw new ErrorException(new Error(ErrorValue.ResourceIdDoesNotExist, 0U)
							{
								ChainedError = new Error(ErrorValue.InvalidResourceIdFormat, 0U)
							}, 0U);
						}
						spfile = spWeb.GetFile(guid2);
						SPUtility.CheckSpFilePermissions(spfile);
					}
					if (spfile == null || !spfile.Exists)
					{
						if (spresourcePath != null)
						{
							SPFile file = spWeb.GetFile(spresourcePath);
							if (file != null && file.Exists)
							{
								throw new ErrorException(new Error(ErrorValue.ResourceIdDoesNotMatch, 0U), 0U);
							}
						}
						throw new ErrorException(new Error(ErrorValue.ResourceIdDoesNotExist, 0U), 0U);
					}
				}
				SPUtility.EnsureFileSupportedByClient(spfile, requestBatch);
				spfile2 = spfile;
			}
			return spfile2;
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0019E844 File Offset: 0x0019CA44
		private static void CheckSpFilePermissions(SPFile spFile)
		{
			using (ComponentTracer.Create(ComponentId.SharePoint, Log.Level.Verbose, "CheckSpFilePermissions", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\ExecuteCobaltRequest.cs", 1086))
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						if (spFile != null)
						{
							spFile.PropertiesCore(true);
						}
					}
					catch (UnauthorizedAccessException ex)
					{
						throw new ErrorException(ErrorValue.FileUnauthorizedAccess, ex.Message, 0U);
					}
					catch (FileNotFoundException)
					{
					}
				}
			}
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x0019E8F4 File Offset: 0x0019CAF4
		internal static bool LogAuditEventsForRequestBatch(SPFile spFile, RequestBatch requestBatch)
		{
			bool flag6;
			using (ComponentTracer.Create(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "LogAuditEventsForRequestBatch", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\ExecuteCobaltRequest.cs", 1115))
			{
				bool flag = false;
				bool flag2 = false;
				flag2 = !requestBatch.Requests.OfType<PutChangesRequest>().Any<PutChangesRequest>((PutChangesRequest x) => x.PartitionId == FilePartitionId.Content) && SPUtility.IsBackgroundOneNote(requestBatch, spFile);
				if (flag2)
				{
					ULS.SendTraceTag(17364425U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Suppressing audit event for background OneNote operation");
				}
				if (requestBatch.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.MsoSync)
				{
					Guid guid = default(Guid);
					Guid guid2 = default(Guid);
					GenericPropertiesRequestBatchOption genericPropertiesRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<GenericPropertiesRequestBatchOption>();
					if (genericPropertiesRequestBatchOption != null)
					{
						Property property;
						if (genericPropertiesRequestBatchOption.Input.Properties.TryGetValue("ClientMachineDomainGuid", out property))
						{
							try
							{
								guid2 = property.Value.ConvertTo<GuidPropertyValue>().Value;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(17364424U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "domainGuid was present, but GetAs<GuidPropertyValue> threw for it and thus it will not be reported. Exception details: {0}", new object[] { ex.ToString() });
							}
						}
						Property property2;
						if (genericPropertiesRequestBatchOption.Input.Properties.TryGetValue("ClientMachineId", out property2))
						{
							try
							{
								guid = property2.Value.ConvertTo<GuidPropertyValue>().Value;
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(19752919U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "domainGuid was present, but GetAs<GuidPropertyValue> threw for it and thus it will not be reported. Exception details: {0}", new object[] { ex2.ToString() });
							}
						}
					}
					if (!flag2)
					{
						bool flag3;
						bool flag4;
						bool flag5;
						if (EventLogInfo.IsContentUpload(requestBatch, out flag3, out flag4, out flag5))
						{
							if (flag5)
							{
								if (flag3)
								{
									SPFile.WriteFileActivityLog(spFile, Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.FileSyncUploadedPartial, null, null, null, guid, guid2, false, null, null, 0L);
								}
								else
								{
									SPFile.WriteFileActivityLog(spFile, Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.FileSyncUploadedFull, null, null, null, guid, guid2, false, null, null, 0L);
								}
							}
							flag = flag3 || flag5 || flag4;
						}
						else if (EventLogInfo.IsContentDownload(requestBatch, out flag3, out flag4, out flag5))
						{
							if (flag5)
							{
								if (flag3)
								{
									SPFile.WriteFileActivityLog(spFile, Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.FileSyncDownloadedPartial, null, null, null, guid, guid2, false, null, null, 0L);
								}
								else
								{
									SPFile.WriteFileActivityLog(spFile, Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.FileSyncDownloadedFull, null, null, null, guid, guid2, false, null, null, 0L);
								}
							}
							flag = flag3 || flag5 || flag4;
						}
					}
				}
				flag6 = flag || flag2;
			}
			return flag6;
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x0019EB88 File Offset: 0x0019CD88
		internal static void LogFileUsageEventsForRequestBatch(SPFile spFile, RequestBatch requestBatch)
		{
			using (ComponentTracer.Create(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "LogFileUsageEventsForRequestBatch", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\ExecuteCobaltRequest.cs", 1230))
			{
				bool flag = SPUtility.IsBackgroundOneNote(requestBatch, spFile);
				if (SPUsageManager.Local != null && !flag)
				{
					foreach (Request request in requestBatch.Requests)
					{
						PartitionDefinition partitionDefinition = PartitionDefinition.Get(request.PartitionId.GuidId);
						if (request.Kind == RequestKind.PutChangesRequest || request.Kind == RequestKind.SetStreamDataRequest || request.Kind == RequestKind.CommitStreamUpdateRequest)
						{
							SPFileUsageEntry spfileUsageEntry = new SPFileUsageEntry
							{
								CorrelationId = ULS.CorrelationGetVisibleID(),
								ServerRelativeUrl = spFile.Path.ToString(),
								OperationType = "PUT_From_Cobalt",
								BlobStoreMetrics = request.GetMetrics<HostBlobStoreMetrics>(false)
							};
							if (partitionDefinition != null)
							{
								spfileUsageEntry.Partition = partitionDefinition.SqlId;
							}
							SPUsageManager.Local.LogUsage(spfileUsageEntry);
						}
					}
				}
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x0019ECC4 File Offset: 0x0019CEC4
		internal static bool IsOneNoteRequest(SPFile file, RequestBatch requestBatch, bool treatAsOneNoteIfOneNoteExtension = false)
		{
			bool flag = false;
			if (file != null)
			{
				flag = FileType.GetFromFilename(file.Name).OwningApps.Contains(FileType.FileTypeApp.OneNote);
				if (!flag)
				{
					return false;
				}
			}
			return (flag && treatAsOneNoteIfOneNoteExtension) || requestBatch.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.OneNote || requestBatch.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.UniversalOneNote || requestBatch.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.OneNoteService || requestBatch.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.OneNoteModernSync;
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0019ED80 File Offset: 0x0019CF80
		private static bool IsBackgroundOneNote(RequestBatch requestBatch, SPFile file)
		{
			return SPUtility.IsOneNoteRequest(file, requestBatch, false) && requestBatch.CoreRequestBatchOption.Input.RoundtripClientScenario.RequestSourceProp == RoundtripClientScenario.RequestSource.AutoGenerated;
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0019EDB4 File Offset: 0x0019CFB4
		internal static void EnsureFileSupportedByClient(SPFile spFile, RequestBatch requestBatch)
		{
			long num;
			if (!SPUtility.GetPropertyValueFromWebApplicationPropertyBag<long>(spFile.ParentFolder.ParentWeb.Site.WebApplication, "MaxFileSizeLimitForODCDownload", out num))
			{
				num = (long)((ulong)int.MinValue);
			}
			if (requestBatch.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.MsoSync && requestBatch.Requests.OfType<QueryChangesRequest>().Any<QueryChangesRequest>() && spFile.Exists && spFile.Length > num)
			{
				Log.WriteTag(17364428U, ComponentId.SharePoint, Log.Level.Info, "EnsureFileSupportedByClient: Thnowing Cobalt Error FileTooLarge because the call has user agent {0} and file size {1} > {2}, is not supported by the client.", new object[]
				{
					requestBatch.CoreRequestBatchOption.Input.UserAgent.Client,
					spFile.Length,
					num
				});
				throw new ErrorException(new Error(ErrorValue.FileTooLarge, 0U), 0U);
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0019EE9C File Offset: 0x0019D09C
		internal static bool ShouldAuditAsSyncOrSuppress(RequestBatch requestBatch, SPFile spFile, out bool isUpload, out bool isDownload, out bool suppressAudit, out bool isPartial, out bool isMrt, out bool isFinal)
		{
			bool flag;
			using (ComponentTracer.Create(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "ShouldAuditAsSyncOrSuppress", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\ExecuteCobaltRequest.cs", 1334))
			{
				suppressAudit = false;
				isDownload = false;
				isUpload = false;
				isPartial = false;
				isMrt = false;
				isFinal = false;
				suppressAudit = !requestBatch.Requests.OfType<PutChangesRequest>().Any<PutChangesRequest>((PutChangesRequest x) => x.PartitionId == FilePartitionId.Content) && SPUtility.IsBackgroundOneNote(requestBatch, spFile);
				if (suppressAudit)
				{
					ULS.SendTraceTag(36533923U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Suppressing audit event for background OneNote operation");
				}
				if (!suppressAudit && requestBatch.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.MsoSync)
				{
					if (EventLogInfo.IsContentUpload(requestBatch, out isPartial, out isMrt, out isFinal))
					{
						isUpload = true;
					}
					else if (EventLogInfo.IsContentDownload(requestBatch, out isPartial, out isMrt, out isFinal))
					{
						isDownload = true;
					}
				}
				flag = ((isDownload || isUpload) && (isPartial || isMrt || isFinal)) || suppressAudit;
			}
			return flag;
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0019EFC0 File Offset: 0x0019D1C0
		internal static void LogAuditEventsForRequestBatch(SPFile spFile, RequestBatch requestBatch, bool isUpload, bool isDownload, bool isPartial, bool isFinal)
		{
			using (ComponentTracer.Create(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "LogAuditEventsForRequestBatch", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\ExecuteCobaltRequest.cs", 1390))
			{
				if (requestBatch.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.MsoSync)
				{
					Guid guid = default(Guid);
					Guid guid2 = default(Guid);
					GenericPropertiesRequestBatchOption genericPropertiesRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<GenericPropertiesRequestBatchOption>();
					if (genericPropertiesRequestBatchOption != null)
					{
						Property property;
						if (genericPropertiesRequestBatchOption.Input.Properties.TryGetValue("ClientMachineDomainGuid", out property))
						{
							try
							{
								guid2 = property.Value.ConvertTo<GuidPropertyValue>().Value;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(36533952U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "domainGuid was present, but GetAs<GuidPropertyValue> threw for it and thus it will not be reported. Exception details: {0}", new object[] { ex.ToString() });
							}
						}
						Property property2;
						if (genericPropertiesRequestBatchOption.Input.Properties.TryGetValue("ClientMachineId", out property2))
						{
							try
							{
								guid = property2.Value.ConvertTo<GuidPropertyValue>().Value;
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(36533953U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "domainGuid was present, but GetAs<GuidPropertyValue> threw for it and thus it will not be reported. Exception details: {0}", new object[] { ex2.ToString() });
							}
						}
					}
					if (isUpload)
					{
						if (isFinal)
						{
							if (isPartial)
							{
								SPFile.WriteFileActivityLog(spFile, Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.FileSyncUploadedPartial, null, null, null, guid, guid2, false, null, null, 0L);
							}
							else
							{
								SPFile.WriteFileActivityLog(spFile, Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.FileSyncUploadedFull, null, null, null, guid, guid2, false, null, null, 0L);
							}
						}
					}
					else if (isDownload && isFinal)
					{
						if (isPartial)
						{
							SPFile.WriteFileActivityLog(spFile, Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.FileSyncDownloadedPartial, null, null, null, guid, guid2, false, null, null, 0L);
						}
						else
						{
							SPFile.WriteFileActivityLog(spFile, Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.FileSyncDownloadedFull, null, null, null, guid, guid2, false, null, null, 0L);
						}
					}
				}
			}
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0019F1B0 File Offset: 0x0019D3B0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool IsAllowConvertType(Type curType)
		{
			if (curType == null)
			{
				return false;
			}
			if (SPUtility.TypeConverterAllowList.Contains(curType))
			{
				return true;
			}
			HashSet<Type> getAllowedConvertTypes = SafeModeSettings.GetAllowedConvertTypes;
			return getAllowedConvertTypes != null && getAllowedConvertTypes.Contains(curType);
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x0019F1EC File Offset: 0x0019D3EC
		internal static bool IsAllowedWPProperty(string wpAssemblyQualifiedName, string wppropertyName)
		{
			List<AllowedWPPropertyNode> getAllowedWPProperties = SafeModeSettings.GetAllowedWPProperties;
			if (getAllowedWPProperties == null)
			{
				return false;
			}
			foreach (AllowedWPPropertyNode allowedWPPropertyNode in getAllowedWPProperties)
			{
				if (allowedWPPropertyNode != null && allowedWPPropertyNode.AssemblyQualifiedName == wpAssemblyQualifiedName && allowedWPPropertyNode.PropertyName == wppropertyName)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x0019F264 File Offset: 0x0019D464
		internal static bool IsAllowedIDictionaryType(Type type)
		{
			if (type == null)
			{
				return false;
			}
			if (SPUtility.safeIDictionaryTypes.Contains(type))
			{
				return true;
			}
			if (type.IsGenericType && SPUtility.safeIDictionaryTypes.Contains(type.GetGenericTypeDefinition()))
			{
				return true;
			}
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			return string.Equals(executingAssembly.FullName, type.Assembly.FullName, StringComparison.OrdinalIgnoreCase) || SPUtility.IsAllowedType("AllowedIDictionaryType", type) || (type.IsGenericType && SPUtility.IsAllowedType("AllowedIDictionaryType", type.GetGenericTypeDefinition()));
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0019F2F4 File Offset: 0x0019D4F4
		internal static bool IsAllowedWCFWellKnownAssemblyType(Type type, int depth = 0)
		{
			if (depth > 50)
			{
				return false;
			}
			if (type == null)
			{
				return false;
			}
			if (!type.IsGenericType)
			{
				return SPUtility.safeWCFWellKnownAssemblyTypes.Contains(type) || SPUtility.IsAllowedType("AllowedWCFWellKnownAssemblyType", type);
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			if (SPUtility.safeWCFWellKnownAssemblyTypes.Contains(genericTypeDefinition) || SPUtility.IsAllowedType("AllowedWCFWellKnownAssemblyType", genericTypeDefinition))
			{
				foreach (Type type2 in type.GetGenericArguments())
				{
					if (!SPUtility.IsAllowedWCFWellKnownAssemblyType(type2, depth + 1))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0019F390 File Offset: 0x0019D590
		internal static bool IsAllowedAccessSensitivePropertiesAssembly(Assembly assembly)
		{
			if (assembly == null)
			{
				return false;
			}
			HashSet<Assembly> getAllowedAccessSensitivePropertiesAssemblies = SafeModeSettings.GetAllowedAccessSensitivePropertiesAssemblies;
			return getAllowedAccessSensitivePropertiesAssemblies != null && getAllowedAccessSensitivePropertiesAssemblies.Contains(assembly);
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0019F3BC File Offset: 0x0019D5BC
		internal static bool IsAllowedType(string allowedItemName, Type typeObj)
		{
			if (typeObj == null)
			{
				return false;
			}
			HashSet<object> allowedItems = SafeModeSettings.GetAllowedItems(allowedItemName);
			return allowedItems.Contains(typeObj.Assembly) || allowedItems.Contains(typeObj);
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x0019F3F4 File Offset: 0x0019D5F4
		internal static string GetAllowedAccessSensitivePropertiesAssemblies()
		{
			string text = "";
			HashSet<Assembly> getAllowedAccessSensitivePropertiesAssemblies = SafeModeSettings.GetAllowedAccessSensitivePropertiesAssemblies;
			if (getAllowedAccessSensitivePropertiesAssemblies == null)
			{
				return text;
			}
			foreach (Assembly assembly in getAllowedAccessSensitivePropertiesAssemblies)
			{
				text = text + assembly.FullName + ";";
			}
			return text;
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x0019F460 File Offset: 0x0019D660
		internal static void SetRequestUsageSharePointWorkloadAppTitle(string appTitle)
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["X-SP-Internal-Workload-AppTitle"] = appTitle;
				if (!SPKillSwitch.IsActivated(SPUtility.UseCookieForWorkloadAppTitleAttributionKillSwitchId, "9/08/2017", "UseCookieForWorkloadAppTitleAttributionKillSwitchId") && SPGlobal.IsSPO)
				{
					ULS.SendTraceTag(24686922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetRequestUsageSharePointWorkloadAppTitle: appTitle == {0}", new object[] { appTitle });
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SetRequestUsageSharePointWorkloadAppTitle", TaggingUtilities.ReserveTag(24686923U), TaggingUtilities.ReserveTag(24686924U), TaggingUtilities.ReserveTag(24686925U), SPComponentId.SharePoint, SPFeatureId.SharePoint_Telemetry, SPOperationId.SharePoint_Telemetry_UseCookieForWorkloadAppTitleAttribution, SPLogType.Diagnostic, new Dictionary<string, object> { { "appTitle", appTitle } }))
					{
						try
						{
							HttpCookie httpCookie = new HttpCookie(SPUtility.WorkloadAttributionCookieName);
							if (httpCookie != null)
							{
								Uri uri = new Uri(SPAlternateUrl.ContextUri, HttpContext.Current.Request.RawUrl);
								httpCookie.Values.Add(SPUtility.WorkloadAttributionCookieRequestUrl, uri.GetLeftPart(UriPartial.Path));
								httpCookie.Values.Add(SPUtility.WorkloadAttributionCookieAppTitle, appTitle);
								httpCookie.Expires = DateTime.Now.AddSeconds(30.0);
								HttpContext.Current.Response.Cookies.Set(httpCookie);
								spreliabilityMonitor.Success(null);
							}
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(24686926U, ULSCat.msoulscat_WSS_General, ex, "Failed to set WorkloadAttributionCookie", new object[0]);
							spreliabilityMonitor.UnexpectedFailure(ex, null);
						}
					}
				}
			}
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x0019F604 File Offset: 0x0019D804
		internal static void ResolveThemeOverrideAndShareGenerated(out string themeOverride, out string strShareGenerated)
		{
			themeOverride = null;
			strShareGenerated = null;
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				string text = HttpContext.Current.Request["ThemeOverride"];
				if (string.IsNullOrEmpty(text) && HttpContext.Current.Items.Contains("ThemeOverride"))
				{
					text = HttpContext.Current.Items["ThemeOverride"] as string;
				}
				if (string.IsNullOrEmpty(text) || text.Equals("none", StringComparison.OrdinalIgnoreCase))
				{
					themeOverride = text;
				}
				else if (SPContext.Current != null && SPContext.Current.Web != null)
				{
					string themedStylesFolderRootUrl = ThmxTheme.GetThemedStylesFolderRootUrl(false, SPContext.Current.Web);
					string themedStylesFolderRootUrl2 = ThmxTheme.GetThemedStylesFolderRootUrl(true, SPContext.Current.Web);
					if (SPUtilityInternal.IndexOfIllegalCharInUrlPath(text, false) == -1 && (text.StartsWith(themedStylesFolderRootUrl, StringComparison.OrdinalIgnoreCase) || text.StartsWith(themedStylesFolderRootUrl2, StringComparison.OrdinalIgnoreCase)))
					{
						themeOverride = text;
					}
				}
				strShareGenerated = HttpContext.Current.Request["ShareGenerated"];
				if (string.IsNullOrEmpty(strShareGenerated) && HttpContext.Current.Items.Contains("ShareGenerated"))
				{
					strShareGenerated = HttpContext.Current.Items["ShareGenerated"] as string;
				}
			}
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x0019F73E File Offset: 0x0019D93E
		public static string GetImageUrlWithRevision(string imageName)
		{
			return SPUtility.GetImageUrlWithRevisionInternal(imageName, false);
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x0019F748 File Offset: 0x0019D948
		private static string GetImageUrlWithRevisionInternal(string imageName, bool ignoreExistingRev)
		{
			if (string.IsNullOrEmpty(imageName))
			{
				return null;
			}
			NameValueCollection paramsFromUrlString = SPUtility.GetParamsFromUrlString(imageName);
			if (string.IsNullOrEmpty(paramsFromUrlString["rev"]) || ignoreExistingRev)
			{
				paramsFromUrlString["rev"] = "43";
				return SPUtility.ConstructUrlWithParams(imageName, paramsFromUrlString);
			}
			return imageName;
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x0019F794 File Offset: 0x0019D994
		public static bool VerifySPDControlMarkup(string dscXml)
		{
			return false;
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x0019F798 File Offset: 0x0019D998
		public static bool SafeForDataBinding(Assembly caller, Assembly excutingAssembly, string property)
		{
			if (SPContext.Current != null && SPContext.Current.Site != null && null != SPContext.Current.Site.WebApplication && SPContext.Current.Site.WebApplication.SafeCheckSensitiveProperty)
			{
				if (!(null != excutingAssembly))
				{
					throw new ArgumentNullException("excutingAssembly");
				}
				string text = ((null == caller) ? "" : caller.FullName);
				ULS.SendTraceTag(571999116U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Compare two assemblies. caller: '{0}'. current: '{1}'.", new object[] { text, excutingAssembly.FullName });
				if (!excutingAssembly.Equals(caller) && !SPUtility.IsAllowedAccessSensitivePropertiesAssembly(caller))
				{
					ULS.SendTraceTag(571999115U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to access this sensitive property : {0} from outer untrusted assembly : {1}. Trusted assembly list: {2}", new object[]
					{
						property,
						text,
						SPUtility.GetAllowedAccessSensitivePropertiesAssemblies()
					});
					return false;
				}
			}
			return true;
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0019F88C File Offset: 0x0019DA8C
		internal static string GetImageUrlWithLatestRevIfAppropriate(string imageName)
		{
			if (string.IsNullOrEmpty(imageName))
			{
				return null;
			}
			string text = imageName;
			if (text.StartsWith("/_layouts", StringComparison.OrdinalIgnoreCase))
			{
				text = SPUtility.GetImageUrlWithRevisionInternal(text, true);
			}
			return text;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x0019F8BC File Offset: 0x0019DABC
		internal static string GetQueryParamValueIfExist(string url, string queryParam)
		{
			string text = string.Empty;
			if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(queryParam))
			{
				return null;
			}
			NameValueCollection paramsFromUrlString = SPUtility.GetParamsFromUrlString(url);
			if (paramsFromUrlString != null && paramsFromUrlString.Count != 0)
			{
				text = paramsFromUrlString[queryParam];
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x0019F908 File Offset: 0x0019DB08
		internal static NameValueCollection GetParamsFromUrlString(string imageName)
		{
			if (string.IsNullOrEmpty(imageName))
			{
				return null;
			}
			NameValueCollection nameValueCollection = new NameValueCollection();
			int num = imageName.IndexOf('?');
			if (num > -1 && num + 1 < imageName.Length)
			{
				string text = imageName.Substring(num + 1);
				nameValueCollection = HttpUtility.ParseQueryString(text);
			}
			return nameValueCollection;
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0019F958 File Offset: 0x0019DB58
		public static string RemoveRevisionFromImageUrl(string imageName)
		{
			if (string.IsNullOrEmpty(imageName))
			{
				return null;
			}
			if (imageName.Contains("?"))
			{
				int num = imageName.IndexOf('?');
				if (num > 0)
				{
					NameValueCollection paramsFromUrlString = SPUtility.GetParamsFromUrlString(imageName);
					if (!string.IsNullOrEmpty(paramsFromUrlString["rev"]))
					{
						paramsFromUrlString.Remove("rev");
						return SPUtility.ConstructUrlWithParams(imageName, paramsFromUrlString);
					}
				}
			}
			return imageName;
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0019F9B8 File Offset: 0x0019DBB8
		private static string ConstructUrlWithParams(string imageUrl, NameValueCollection queryParams)
		{
			if (string.IsNullOrEmpty(imageUrl))
			{
				return null;
			}
			string text = imageUrl;
			int num = imageUrl.IndexOf('?');
			if (num > -1)
			{
				text = imageUrl.Substring(0, num);
			}
			bool flag = true;
			foreach (object obj in queryParams.Keys)
			{
				string text2 = (string)obj;
				string text3 = "&";
				if (flag)
				{
					text3 = "?";
					flag = false;
				}
				string text4 = text;
				text = string.Concat(new string[]
				{
					text4,
					text3,
					SPHttpUtility.UrlKeyValueEncode(text2),
					"=",
					SPHttpUtility.UrlKeyValueEncode(queryParams[text2])
				});
			}
			return text;
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0019FA8C File Offset: 0x0019DC8C
		internal static string BuildQueryString(NameValueCollection queryStringItems)
		{
			if (queryStringItems == null)
			{
				return null;
			}
			if (queryStringItems.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in queryStringItems.Keys)
			{
				string text = (string)obj;
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text, queryStringItems[text]));
				stringBuilder.Append("&");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			return stringBuilder.ToString();
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0019FB30 File Offset: 0x0019DD30
		internal static bool NameValueCollectionContainsKey(NameValueCollection collection, string key)
		{
			return collection.Get(key) != null || collection.AllKeys.Contains(key);
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0019FB4C File Offset: 0x0019DD4C
		internal static NameValueCollection Concat(NameValueCollection nv1, NameValueCollection nv2, out string[] duplicatedKeys)
		{
			List<string> list = new List<string>();
			if (nv1 != null && nv2 != null)
			{
				NameValueCollection nameValueCollection = new NameValueCollection(nv1);
				foreach (object obj in nv2.Keys)
				{
					string text = (string)obj;
					if (SPUtility.NameValueCollectionContainsKey(nameValueCollection, text))
					{
						list.Add(text);
					}
					nameValueCollection[text] = nv2[text];
				}
				duplicatedKeys = list.ToArray();
				return nameValueCollection;
			}
			duplicatedKeys = list.ToArray();
			if (nv1 != null)
			{
				return nv1;
			}
			return nv2;
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0019FBEC File Offset: 0x0019DDEC
		internal static NameValueCollection Concat(NameValueCollection nv1, NameValueCollection nv2)
		{
			string[] array;
			return SPUtility.Concat(nv1, nv2, out array);
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x0019FC02 File Offset: 0x0019DE02
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static object ExecuteProxyOperation(string assemblyName, string typeName, SPProxyOperationArgs args)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x0019FC0C File Offset: 0x0019DE0C
		internal static void Swap<T>(ref T a, ref T b)
		{
			T t = a;
			a = b;
			b = t;
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x0019FC33 File Offset: 0x0019DE33
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static object ExecuteRegisteredProxyOperation(string assemblyName, string typeName, SPProxyOperationArgs args)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x0019FC3A File Offset: 0x0019DE3A
		internal static int GetLargeObjChunkSize()
		{
			return 64320;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x0019FC44 File Offset: 0x0019DE44
		internal static bool StreamCanStat(Stream data, out long length, out long position)
		{
			length = 0L;
			position = 0L;
			try
			{
				position = data.Position;
				length = data.Length;
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x0019FC84 File Offset: 0x0019DE84
		public static bool IsEmailFollowLinkEnabled(SPWeb web)
		{
			bool flag = false;
			if (web != null && web.AllProperties.ContainsKey("FollowLinkEnabled"))
			{
				flag = SPUtility.ParseBoolean(web.AllProperties["FollowLinkEnabled"]);
			}
			return flag;
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0019FCBF File Offset: 0x0019DEBF
		internal static bool IsSimplifiedSiteSharingEnabled()
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SimpleSiteSharing) && !SPUtility.IsPWASiteFeatureOn;
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x0019FCDC File Offset: 0x0019DEDC
		internal static byte[] ComputeQuickXorHash(Stream stream)
		{
			return new QuickXorHash(true).ComputeHash(stream);
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0019FCEA File Offset: 0x0019DEEA
		public static void SetEmailFollowLinkEnabled(SPWeb web, bool enabled)
		{
			if (SPUtility.IsEmailFollowLinkEnabled(web) == enabled)
			{
				return;
			}
			web.AllProperties["FollowLinkEnabled"] = enabled;
			web.Update();
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0019FD14 File Offset: 0x0019DF14
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void SetEventReceiverToSynchronous(SPSite site, string eventReceiverAssembly, string eventReceiverClass, SPEventReceiverType eventReceiverType)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetEventReceiverToSynchronous(new Guid?(site.ID), eventReceiverAssembly, eventReceiverClass, new int?((int)eventReceiverType)))
			{
				site.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0019FD78 File Offset: 0x0019DF78
		public static DateTime CreateDateTimeFromSqlString(string sqlTime)
		{
			if (string.IsNullOrEmpty(sqlTime))
			{
				throw new ArgumentNullException("sqlTime");
			}
			return new DateTime(Convert.ToInt32(sqlTime.Substring(0, 4)), Convert.ToInt32(sqlTime.Substring(4, 2)), Convert.ToInt32(sqlTime.Substring(6, 2)), Convert.ToInt32(sqlTime.Substring(9, 2)), Convert.ToInt32(sqlTime.Substring(12, 2)), Convert.ToInt32(sqlTime.Substring(15, 2)), new GregorianCalendar());
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0019FDF4 File Offset: 0x0019DFF4
		internal static void RedirectToIsolatedDomainForAppWeb()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
			SPUtility.RedirectToIsolatedDomainForAppWeb(httpContext, contextWeb);
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0019FE1C File Offset: 0x0019E01C
		internal static void RedirectToIsolatedDomainForAppWeb(HttpContext context, SPWeb web)
		{
			if (web != null)
			{
				bool flag = false;
				try
				{
					flag = web.IsAppWeb;
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(5796314U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to determine whether the web is an app web or not due to unexpected error: {0}", new object[] { ex.ToString() });
				}
				if (flag && !Microsoft.SharePoint.Client.Utility.IsClientQuery(context))
				{
					string text = null;
					string text2 = null;
					string text3 = SPHttpUtility.UrlPathDecode(SPAlternateUrl.ContextUri.PathAndQuery, false);
					if (SPUtility.IsAppWebUrl3(SPAlternateUrl.ContextUri, ref text2))
					{
						if (!SPUtility.StsCompareStrings(web.AppWebDomainId, text2))
						{
							text = web.Site.BuildFullAppWebUrl(web.AppWebDomainId, text3);
						}
					}
					else
					{
						text = web.Site.BuildFullAppWebUrl(web.AppWebDomainId, text3);
					}
					if (text != null)
					{
						SPUtility.Redirect(text, SPRedirectFlags.Trusted, context);
					}
				}
			}
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0019FEEC File Offset: 0x0019E0EC
		internal static string CreateSqlStringFromDateTime(DateTime dt)
		{
			return dt.ToString("yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0019FF00 File Offset: 0x0019E100
		internal static bool UIVersionsAreCompatible(int webVersion, string componentVersionStr)
		{
			if (componentVersionStr == null)
			{
				return true;
			}
			componentVersionStr = componentVersionStr.Trim();
			if (string.IsNullOrEmpty(componentVersionStr))
			{
				return true;
			}
			if (webVersion == -1)
			{
				return true;
			}
			int num;
			if (int.TryParse(componentVersionStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
			{
				if (3 == num)
				{
					return SPUtility.UIVersionsAreCompatible("<", 4, webVersion);
				}
				if (4 == num)
				{
					return SPUtility.UIVersionsAreCompatible(">", 3, webVersion);
				}
				throw new SPException(SPResource.GetString("InvalidUIVersionString", new object[0]));
			}
			else
			{
				if (SPUtility.s_UIVersionRegexOp == null)
				{
					SPUtility.s_UIVersionRegexOp = new Regex("(?<operator>=|<|>|<=|>=)\\s*(?<opversion>\\d+)", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant);
				}
				Match match = SPUtility.s_UIVersionRegexOp.Match(componentVersionStr);
				if (match.Success)
				{
					return SPUtility.UIVersionsAreCompatible(match.Result("${operator}"), Convert.ToInt32(match.Result("${opversion}"), CultureInfo.InvariantCulture), webVersion);
				}
				string[] array = componentVersionStr.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					int num2;
					if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
					{
						throw new SPException(SPResource.GetString("InvalidUIVersionString", new object[0]));
					}
					if (num2 == webVersion)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x001A0030 File Offset: 0x0019E230
		internal static bool UIVersionsAreCompatible(string op, int version, int webVersion)
		{
			if (op != null)
			{
				if (op == "=")
				{
					return webVersion == version;
				}
				if (op == "<")
				{
					return webVersion < version;
				}
				if (op == ">")
				{
					return webVersion > version;
				}
				if (op == "<=")
				{
					return webVersion <= version;
				}
				if (op == ">=")
				{
					return webVersion >= version;
				}
			}
			return false;
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x001A00A8 File Offset: 0x0019E2A8
		internal static string PermissionName(SPBasePermissions perms)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in Enum.GetValues(typeof(SPBasePermissions)))
			{
				SPBasePermissions spbasePermissions = (SPBasePermissions)obj;
				if (spbasePermissions != SPBasePermissions.EmptyMask && spbasePermissions != SPBasePermissions.FullMask && (spbasePermissions & perms) == spbasePermissions)
				{
					stringBuilder.Append(spbasePermissions.ToString());
					stringBuilder.Append(", ");
					num++;
				}
			}
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x001A0168 File Offset: 0x0019E368
		private static SPBasePermissions ParsePermission(string strPerm)
		{
			if (SPUtility.s_permLookupCache.ContainsKey(strPerm))
			{
				return SPUtility.s_permLookupCache[strPerm];
			}
			SPBasePermissions spbasePermissions = (SPBasePermissions)Enum.Parse(typeof(SPBasePermissions), strPerm);
			SPUtility.s_permLookupCache[strPerm] = spbasePermissions;
			return spbasePermissions;
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x001A01B4 File Offset: 0x0019E3B4
		internal static SPBasePermissions ParsePermissions(string strPerms)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			char[] array = new char[] { ',' };
			string[] array2 = strPerms.Split(array);
			foreach (string text in array2)
			{
				spbasePermissions |= SPUtility.ParsePermission(text);
			}
			return spbasePermissions;
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x001A0203 File Offset: 0x0019E403
		public static DateTime CreateSystemDateTimeFromXmlDataDateTimeFormat(string strDT)
		{
			return SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(strDT, false);
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x001A020C File Offset: 0x0019E40C
		internal static SPLanguageCollection CreateLanguageCollectionFromBcp47String(string rfcLangs)
		{
			if (string.IsNullOrEmpty(rfcLangs))
			{
				return null;
			}
			List<SPLanguage> list = new List<SPLanguage>();
			string[] array = rfcLangs.Split(new char[] { ',' });
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					int num = text.IndexOf(';');
					string text2 = text;
					if (num > -1)
					{
						text2 = text.Substring(0, num).Trim();
					}
					SPLanguage splanguage;
					if (SPLanguageSettings.TryParseLanguageTag(text2, out splanguage))
					{
						list.Add(splanguage);
					}
					else
					{
						ULS.SendTraceTag(803542U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Culture Not Found '{0}'.", new object[] { text });
						list.Add(new SPLanguage(-1, text, text));
					}
				}
			}
			return new SPLanguageCollection(list.ToArray());
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x001A02DC File Offset: 0x0019E4DC
		internal static string Bcp47StringFromLanguageCollection(SPLanguageCollection languageCollection)
		{
			if (languageCollection == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			if (languageCollection != null)
			{
				foreach (object obj in languageCollection)
				{
					SPLanguage splanguage = (SPLanguage)obj;
					if (!flag)
					{
						stringBuilder.Append(',');
					}
					else
					{
						flag = false;
					}
					stringBuilder.Append(splanguage.LanguageTag);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x001A0360 File Offset: 0x0019E560
		internal static SPLanguageCollection GetClientLanguagesOverride(HttpContext httpContext)
		{
			if (httpContext == null)
			{
				return null;
			}
			SPLanguageCollection splanguageCollection = null;
			if (httpContext.Request.Cookies["lcid"] != null)
			{
				int num = int.Parse(httpContext.Request.Cookies["lcid"].Value, NumberFormatInfo.InvariantInfo);
				CultureInfo cultureInfo = new CultureInfo(num, true);
				splanguageCollection = new SPLanguageCollection(new SPLanguage[]
				{
					new SPLanguage(num, cultureInfo.Name, cultureInfo.IetfLanguageTag)
				});
			}
			return splanguageCollection;
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x001A03DC File Offset: 0x0019E5DC
		internal static SPLanguageCollection GetClientLanguages(HttpContext httpContext)
		{
			if (httpContext == null)
			{
				return null;
			}
			SPLanguageCollection splanguageCollection = null;
			if (httpContext.Request.UserLanguages != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in httpContext.Request.UserLanguages)
				{
					stringBuilder.Append(text);
					stringBuilder.Append(',');
				}
				splanguageCollection = SPUtility.CreateLanguageCollectionFromBcp47String(stringBuilder.ToString());
			}
			return splanguageCollection;
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x001A0444 File Offset: 0x0019E644
		internal static DateTime CreateSystemDateTimeFromXmlDataDateTimeFormat(string strDT, bool fPreserveMilliseconds)
		{
			return SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(strDT, fPreserveMilliseconds, false);
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x001A0450 File Offset: 0x0019E650
		internal static DateTime CreateSystemDateTimeFromXmlDataDateTimeFormat(string strDT, bool fPreserveMilliseconds, bool fPreserveDateTimeKind)
		{
			if (string.IsNullOrEmpty(strDT))
			{
				throw new ArgumentNullException(strDT);
			}
			int num = Convert.ToInt32(strDT.Substring(0, 4), CultureInfo.InvariantCulture);
			int num2 = Convert.ToInt32(strDT.Substring(5, 2), CultureInfo.InvariantCulture);
			int num3 = Convert.ToInt32(strDT.Substring(8, 2), CultureInfo.InvariantCulture);
			int num4 = Convert.ToInt32(strDT.Substring(11, 2), CultureInfo.InvariantCulture);
			int num5 = Convert.ToInt32(strDT.Substring(14, 2), CultureInfo.InvariantCulture);
			int num6 = Convert.ToInt32(strDT.Substring(17, 2), CultureInfo.InvariantCulture);
			int num7 = 0;
			if (fPreserveMilliseconds && strDT.Length >= 23)
			{
				num7 = Convert.ToInt32(strDT.Substring(20, 3), CultureInfo.InvariantCulture);
			}
			bool flag = false;
			if (fPreserveDateTimeKind)
			{
				flag = strDT.Length > 23 && strDT.Substring(23, 1).ToUpper(CultureInfo.InvariantCulture) == "Z";
			}
			return new DateTime(num, num2, num3, num4, num5, num6, num7, new GregorianCalendar(), flag ? DateTimeKind.Utc : DateTimeKind.Unspecified);
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x001A0558 File Offset: 0x0019E758
		public static string CreateISO8601DateTimeFromSystemDateTime(DateTime dtValue)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(dtValue.Year.ToString("0000"));
			stringBuilder.Append("-");
			stringBuilder.Append(dtValue.Month.ToString("00"));
			stringBuilder.Append("-");
			stringBuilder.Append(dtValue.Day.ToString("00"));
			stringBuilder.Append("T");
			stringBuilder.Append(dtValue.Hour.ToString("00"));
			stringBuilder.Append(":");
			stringBuilder.Append(dtValue.Minute.ToString("00"));
			stringBuilder.Append(":");
			stringBuilder.Append(dtValue.Second.ToString("00"));
			stringBuilder.Append("Z");
			return stringBuilder.ToString();
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x001A0660 File Offset: 0x0019E860
		public static DateTime CreateDateTimeFromISO8601DateTimeString(string ISO8601Time)
		{
			if (string.IsNullOrEmpty(ISO8601Time))
			{
				throw new ArgumentNullException("ISO8601Time");
			}
			return new DateTime(Convert.ToInt32(ISO8601Time.Substring(0, 4)), Convert.ToInt32(ISO8601Time.Substring(5, 2)), Convert.ToInt32(ISO8601Time.Substring(8, 2)), Convert.ToInt32(ISO8601Time.Substring(11, 2)), Convert.ToInt32(ISO8601Time.Substring(14, 2)), Convert.ToInt32(ISO8601Time.Substring(17, 2)), new GregorianCalendar());
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x001A06DC File Offset: 0x0019E8DC
		internal static string GenerateMessageId()
		{
			string text = "SharePoint";
			int num = 35 + text.Length;
			StringBuilder stringBuilder = new StringBuilder(num);
			stringBuilder.Append('<');
			stringBuilder.Append(Guid.NewGuid().ToString("N"));
			stringBuilder.Append('@');
			stringBuilder.Append(text);
			stringBuilder.Append('>');
			return stringBuilder.ToString();
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x001A0744 File Offset: 0x0019E944
		public static string CreateThreadIndex(string parentIndex, DateTime time)
		{
			if (time.Ticks % 10000000L == 0L)
			{
				time = time.AddTicks((long)SPUtility.RandomGenerator.Next(1, 9999999));
			}
			long num = time.Ticks & 72057594037927935L;
			StringBuilder stringBuilder;
			if (string.IsNullOrEmpty(parentIndex))
			{
				stringBuilder = new StringBuilder(46);
				stringBuilder.Append("0x");
				SPUtility.CharsOfByte(1, stringBuilder);
				for (int i = 6; i >= 2; i--)
				{
					SPUtility.CharsOfByte((byte)(num >> i * 8), stringBuilder);
				}
				stringBuilder.Append(Guid.NewGuid().ToString("N"));
				return stringBuilder.ToString();
			}
			int length = parentIndex.Length;
			if (length < 46 || parentIndex.Substring(0, 2).ToLowerInvariant() != "0x" || (length - 46) % 10 != 0)
			{
				throw new ArgumentException();
			}
			string text = parentIndex.Substring(4, 10);
			long num2 = SPUtility.HexStringToLong(text);
			num2 <<= 16;
			for (int j = 46; j < length; j += 10)
			{
				string text2 = parentIndex.Substring(j, 8);
				long num3 = SPUtility.HexStringToLong(text2);
				int num4 = (((num3 & (long)((ulong)int.MinValue)) == (long)((ulong)int.MinValue)) ? 23 : 18);
				num3 &= -2147483649L;
				num2 += num3 << num4;
			}
			long num5 = Math.Abs(num - num2);
			if (num5 < 562949953421312L)
			{
				num5 &= 562949953421311L;
				num5 >>= 18;
				num5 &= -2147483649L;
			}
			else
			{
				num5 &= 18014398509481983L;
				num5 >>= 23;
				num5 |= (long)((ulong)int.MinValue);
			}
			stringBuilder = new StringBuilder(length + 10);
			stringBuilder.Append(parentIndex);
			for (int k = 3; k >= 0; k--)
			{
				SPUtility.CharsOfByte((byte)(num5 >> k * 8), stringBuilder);
			}
			int num6 = Environment.TickCount >> 4;
			SPUtility.CharsOfByte((byte)(num6 & 255), stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x001A0948 File Offset: 0x0019EB48
		public static long HexStringToLong(string s)
		{
			long num = 0L;
			if (s == null)
			{
				throw new NullReferenceException();
			}
			if (s.Length > 16)
			{
				throw new ArgumentException();
			}
			char[] array = s.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				num <<= 4;
				num += (long)((ulong)SPUtility.Hex(array[i]));
			}
			return num;
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x001A0998 File Offset: 0x0019EB98
		public static ulong StringToUInt64(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				throw new ArgumentNullException();
			}
			if (s.Length > 2 && s.Substring(0, 2) == "0x")
			{
				return Convert.ToUInt64(SPUtility.HexStringToLong(s.Substring(2)));
			}
			return Convert.ToUInt64(s, SPCodeReader.FormatProvider);
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x001A09F0 File Offset: 0x0019EBF0
		internal static string Base64ToHex(string value)
		{
			if (value == null)
			{
				return null;
			}
			byte[] array = Convert.FromBase64String(value);
			int num = array.Length;
			StringBuilder stringBuilder = new StringBuilder("0x", num + 2);
			foreach (byte b in array)
			{
				string text = Convert.ToString(b, 16);
				if (text.Length == 1)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString().ToLowerInvariant();
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x001A0A6C File Offset: 0x0019EC6C
		[SubsetCallableIncludeInternalMember]
		internal static string HexStringFromBytes(byte[] rgb)
		{
			StringBuilder stringBuilder = new StringBuilder("0x", 2 + ((rgb != null) ? (rgb.Length * 2) : 0));
			if (rgb != null)
			{
				foreach (byte b in rgb)
				{
					SPUtility.CharsOfByte(b, stringBuilder);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x001A0AB8 File Offset: 0x0019ECB8
		[SubsetCallableIncludeInternalMember]
		public static byte[] HexStringToByteArray(string hexValue)
		{
			if (hexValue == null)
			{
				throw new ArgumentNullException("hexValue");
			}
			char[] array = hexValue.ToCharArray();
			if (array.Length < 2 || array[0] != '0' || array[1] != 'x')
			{
				throw new ArgumentException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidHexRepresentation", new object[0]));
			}
			int num = 2;
			int num2 = (array.Length - num) / 2;
			byte[] array2 = null;
			if (num2 > 0)
			{
				array2 = new byte[num2];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = (byte)(((int)SPUtility.Hex(array[num]) << 4) | (int)SPUtility.Hex(array[num + 1]));
					num += 2;
				}
			}
			return array2;
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x001A0B56 File Offset: 0x0019ED56
		internal static Random RandomGenerator
		{
			get
			{
				if (SPUtility.s_randomGenerator == null)
				{
					SPUtility.s_randomGenerator = new Random();
				}
				return SPUtility.s_randomGenerator;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x001A0B70 File Offset: 0x0019ED70
		internal static bool DisableIntranetCalls
		{
			get
			{
				bool flag = false;
				SPFarm local = SPFarm.Local;
				if (local != null)
				{
					flag = !(local.Properties["DisableIntranetCalls"] as bool? == false);
				}
				return flag;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x0600180D RID: 6157 RVA: 0x001A0BC8 File Offset: 0x0019EDC8
		internal static bool DisableIntranetCallsFromApps
		{
			get
			{
				bool flag = false;
				SPFarm local = SPFarm.Local;
				if (local != null)
				{
					flag = !(local.Properties["DisableIntranetCallsFromApps"] as bool? == false);
				}
				return flag;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x001A0C20 File Offset: 0x0019EE20
		internal static bool AllowCustomAppRedirects
		{
			get
			{
				bool flag = true;
				SPFarm local = SPFarm.Local;
				if (local != null)
				{
					flag = local.Properties["CustomAppRedirect"] as bool? == true;
				}
				return flag;
			}
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x001A0C78 File Offset: 0x0019EE78
		private static string FormatErrorMessage(string originalError)
		{
			return string.Format(CultureInfo.InvariantCulture, "<div class=\"{0}\">{1}</div>", new string[] { "ms-vb", originalError });
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x001A0CAC File Offset: 0x0019EEAC
		internal static string ThrottleErrorMessage(SPWeb ParentWeb, SPList list, SPException e)
		{
			SPWebApplication webApplication = ParentWeb.Site.WebApplication;
			bool flag = e != null && e.ErrorCode == -2147024749;
			string text;
			if (flag)
			{
				text = SPUtility.FormatErrorMessage(SPResource.GetString("DataViewThrottleQueryJoins", new object[] { webApplication.MaxQueryLookupFields.ToString(CultureInfo.InvariantCulture) }));
			}
			else
			{
				text = SPUtility.FormatErrorMessage(SPResource.GetString("DataViewThrottleText", new object[] { webApplication.MaxItemsPerThrottledOperation.ToString(CultureInfo.InvariantCulture) }));
			}
			if (webApplication.UnthrottledPrivilegedOperationWindowEnabled)
			{
				SPTimeZone timeZone = ParentWeb.RegionalSettings.TimeZone;
				DateTime todayStartTime = webApplication.LargeListThrottleSettings.GetTodayStartTime(timeZone);
				DateTime dateTime = todayStartTime.AddHours(webApplication.DailyUnthrottledPrivilegedOperationsDuration);
				text = text + "<br/>" + SPUtility.FormatErrorMessage(SPResource.GetString("DataViewThrottleServiceWindow", new object[]
				{
					todayStartTime.ToLongTimeString(),
					dateTime.ToLongTimeString()
				}));
			}
			if (!flag && list != null && !list.HasExternalDataSource)
			{
				text = text + "<br/>" + SPUtility.FormatErrorMessage(SPResource.GetString("DataViewThrottleListNoIndex", new object[0]));
			}
			return text;
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x001A0DE0 File Offset: 0x0019EFE0
		internal static XmlSchemaSet GetSharePointXmlSchemaSet(int desiredPathVersion)
		{
			if (SPUtility.s_xschsetSharePoint == null)
			{
				XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\wss.xsd", desiredPathVersion);
				xmlSchemaSet.ValidationEventHandler += SPUtility.XsdValidationCallBack;
				xmlSchemaSet.Add(null, versionedGenericSetupPath);
				SPUtility.s_xschsetSharePoint = xmlSchemaSet;
			}
			return SPUtility.s_xschsetSharePoint;
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x001A0E2C File Offset: 0x0019F02C
		internal static XmlReaderSettings BuildXmlReaderSettings(int desiredPathVersion, ValidationEventHandler veh)
		{
			XmlSchemaSet sharePointXmlSchemaSet = SPUtility.GetSharePointXmlSchemaSet(desiredPathVersion);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.Schemas = sharePointXmlSchemaSet;
			xmlReaderSettings.ValidationEventHandler += veh;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			return xmlReaderSettings;
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x001A0E5C File Offset: 0x0019F05C
		internal static void XsdValidateXml(XmlTextReader xmlStreamReader, string friendlyName, string pathXsdFile, string tagExpectedRootNode, ValidationEventHandler xsdValEventHandler)
		{
			SPUtility.XsdValidateXml(xmlStreamReader, friendlyName, pathXsdFile, tagExpectedRootNode, 0, xsdValEventHandler);
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x001A0E6C File Offset: 0x0019F06C
		internal static void XsdValidateXml(XmlTextReader xmlStreamReader, string friendlyName, string pathXsdFile, string tagExpectedRootNode, int desiredPathVersion, ValidationEventHandler xsdValEventHandler)
		{
			bool flag = false;
			XmlReader xmlReader = null;
			bool flag2 = false;
			if (xmlStreamReader == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647392375U, ULSCat.msoulscat_WSS_General, "xmlStreamReader", typeof(ArgumentNullException));
			}
			XmlSchemaSet xmlSchemaSet;
			if (!string.IsNullOrEmpty(pathXsdFile))
			{
				xmlSchemaSet = new XmlSchemaSet();
				xmlSchemaSet.ValidationEventHandler += xsdValEventHandler.Invoke;
				xmlSchemaSet.Add(null, pathXsdFile);
			}
			else
			{
				xmlSchemaSet = SPUtility.GetSharePointXmlSchemaSet(desiredPathVersion);
				flag2 = true;
			}
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.Schemas = xmlSchemaSet;
			xmlReaderSettings.ValidationEventHandler += xsdValEventHandler;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			if (string.IsNullOrEmpty(tagExpectedRootNode))
			{
				flag = true;
			}
			try
			{
				xmlReader = XmlReader.Create(xmlStreamReader, xmlReaderSettings);
				while (xmlReader.Read())
				{
					if (xmlReader.IsStartElement() && !flag)
					{
						string text = "http://schemas.microsoft.com/sharepoint/:" + tagExpectedRootNode;
						string text2 = xmlReader.NamespaceURI;
						if (string.IsNullOrEmpty(text2))
						{
							text2 = xmlReader.Name;
						}
						else
						{
							text2 = text2 + ":" + xmlReader.Name;
						}
						if (text2 != text)
						{
							if (!string.IsNullOrEmpty(friendlyName))
							{
								throw new ArgumentException(SPResource.GetString("RequiredXmlRootTagMismatch", new object[] { text, friendlyName, text2 }));
							}
							SPUtility.ThrowArgumentExceptionWithTraceTag(1647392377U, ULSCat.msoulscat_WSS_General, null, typeof(ArgumentException), "RequiredXmlRootTagMismatchFromXmlData", new object[] { text2, text, text });
						}
						flag = true;
					}
				}
			}
			catch (XmlException ex)
			{
				if (!string.IsNullOrEmpty(friendlyName))
				{
					string text3 = SPResource.GetString("XmlExceptionLoadingXMLFile", new object[] { friendlyName }) + ": " + ex.Message;
					ULS.SendTraceTag(926246755U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text3 });
				}
				else
				{
					SPUtility.TraceMessageFromResourceWithTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "XmlExceptionLoadingXMLData", new object[] { ex.Message });
				}
				throw;
			}
			catch (XmlSchemaException ex2)
			{
				if (!string.IsNullOrEmpty(friendlyName))
				{
					string text4;
					if (flag2)
					{
						text4 = SPResource.GetString("XmlFailedXsdValidation", new object[]
						{
							friendlyName,
							SPUtility.GetVersionedGenericSetupPath("template\\xml\\wss.xsd", desiredPathVersion)
						}) + ": " + ex2.Message;
					}
					else
					{
						text4 = SPResource.GetString("XmlFailedXsdValidation", new object[] { friendlyName, pathXsdFile }) + ": " + ex2.Message;
					}
					ULS.SendTraceTag(926246756U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text4 });
				}
				else if (flag2)
				{
					SPUtility.TraceMessageFromResourceWithTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "XmlDataFailedXsdValidation", new object[] { SPUtility.GetVersionedGenericSetupPath("template\\xml\\wss.xsd", desiredPathVersion) });
				}
				else
				{
					SPUtility.TraceMessageFromResourceWithTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "XmlDataFailedXsdValidation", new object[] { pathXsdFile });
				}
				throw;
			}
			finally
			{
				xmlStreamReader.Close();
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
			}
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x001A11CC File Offset: 0x0019F3CC
		private static void XsdValidationCallBack(object sender, ValidationEventArgs evtargs)
		{
			if (evtargs.Exception != null)
			{
				int lineNumber = evtargs.Exception.LineNumber;
				int linePosition = evtargs.Exception.LinePosition;
				ULS.SendTraceTag(1647392378U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid SharePoint XSD: {0} (line {1} char {2})", new object[] { "template\\xml\\wss.xsd", lineNumber, linePosition });
				throw evtargs.Exception;
			}
			throw new NotImplementedException("Invalid SharePoint XSD: template\\xml\\wss.xsd");
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x001A1244 File Offset: 0x0019F444
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool ValidateFormDigest()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return true;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
			return contextWeb == null || contextWeb.ValidateFormDigest();
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x001A1288 File Offset: 0x0019F488
		public static bool IsContentTypeTemplateValid(Collection<string> webFileExtensions, string templateName)
		{
			if (string.IsNullOrWhiteSpace(templateName))
			{
				return true;
			}
			if (webFileExtensions == null)
			{
				throw new ArgumentNullException("webFileExtensions");
			}
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(templateName, false);
			string text2;
			while ((text2 = SPHttpUtility.UrlPathDecode(text, false)) != text)
			{
				text = text2;
			}
			text = text2;
			string[] array = text.Split(new char[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text3 = array2[i];
				string extension = Path.GetExtension(text3).TrimStart(new char[] { '.' });
				if (!string.IsNullOrWhiteSpace(extension) && webFileExtensions.Any<string>((string ext) => string.Equals(ext, extension, StringComparison.OrdinalIgnoreCase)))
				{
					ULS.SendTraceTag(503589020U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format("file of type {0} is not allowed as template file for a contentType", extension));
					return false;
				}
			}
			return true;
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x001A1380 File Offset: 0x0019F580
		public static bool DeveloperDashboardIsEnabled
		{
			get
			{
				return DeveloperDashboard.IsEnabled;
			}
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x001A1388 File Offset: 0x0019F588
		public static Uri AlternateServerUrlFromHttpRequestUrl(Uri url)
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm", new object[0]));
			}
			return local.AlternateUrlCollections.RebaseUriWithAlternateUri(url);
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x001A13C8 File Offset: 0x0019F5C8
		[Obsolete("Please write your own SPQuery,this call will be throttled for big list.")]
		public static SPQuery AllItemsQuery(string ViewFields)
		{
			return new SPQuery
			{
				ViewFields = ViewFields,
				ViewAttributes = "Scope=\"Recursive\""
			};
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x001A13EE File Offset: 0x0019F5EE
		internal static void StableSort<TKey, TValue>(TKey[] keys, TValue[] items, IComparer<TKey> comparer)
		{
			SPUtility.StableSort<TKey, TValue>(keys, items, 0, keys.Length, comparer);
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x001A13FC File Offset: 0x0019F5FC
		internal static void StableSort<TKey, TValue>(TKey[] keys, TValue[] items, int index, int length, IComparer<TKey> comparer)
		{
			if (length > 1)
			{
				SPUtility.StableSort<TKey, TValue>(keys, null, items, null, index, index + length - 1, comparer);
			}
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x001A1414 File Offset: 0x0019F614
		private static void StableSort<TKey, TValue>(TKey[] keys, TKey[] keysTemp, TValue[] items, TValue[] itemsTemp, int left, int right, IComparer<TKey> comparer)
		{
			if (right - left > 16)
			{
				if (keysTemp == null)
				{
					keysTemp = new TKey[keys.Length];
					itemsTemp = new TValue[items.Length];
				}
				int num = (left + right) / 2;
				SPUtility.StableSort<TKey, TValue>(keys, keysTemp, items, itemsTemp, left, num, comparer);
				SPUtility.StableSort<TKey, TValue>(keys, keysTemp, items, itemsTemp, num + 1, right, comparer);
				SPUtility.StableMerge<TKey, TValue>(keys, keysTemp, items, itemsTemp, left, num, right, comparer);
				return;
			}
			if (right > left)
			{
				SPUtility.InsertionSort<TKey, TValue>(keys, items, left, right, comparer);
			}
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x001A148C File Offset: 0x0019F68C
		private static void InsertionSort<TKey, TValue>(TKey[] keys, TValue[] items, int left, int right, IComparer<TKey> comparer)
		{
			for (int i = left + 1; i <= right; i++)
			{
				TKey tkey = keys[i];
				TValue tvalue = items[i];
				int num = i - 1;
				while (num >= left && comparer.Compare(keys[num], tkey) > 0)
				{
					keys[num + 1] = keys[num];
					items[num + 1] = items[num];
					num--;
				}
				keys[num + 1] = tkey;
				items[num + 1] = tvalue;
			}
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x001A150C File Offset: 0x0019F70C
		private static void StableMerge<TKey, TValue>(TKey[] keys, TKey[] keysTemp, TValue[] items, TValue[] itemsTemp, int indexLeft, int indexMid, int indexRight, IComparer<TKey> comparer)
		{
			int num = indexLeft;
			int num2 = indexMid + 1;
			int num3 = 0;
			int num4 = indexRight - indexLeft + 1;
			while (num <= indexMid && num2 <= indexRight)
			{
				if (comparer.Compare(keys[num], keys[num2]) > 0)
				{
					keysTemp[num3] = keys[num2];
					itemsTemp[num3] = items[num2];
					num2++;
				}
				else
				{
					keysTemp[num3] = keys[num];
					itemsTemp[num3] = items[num];
					num++;
				}
				num3++;
			}
			if (num3 < num4)
			{
				if (num <= indexMid)
				{
					Array.Copy(keys, num, keysTemp, num3, num4 - num3);
					Array.Copy(items, num, itemsTemp, num3, num4 - num3);
				}
				else
				{
					Array.Copy(keys, num2, keysTemp, num3, num4 - num3);
					Array.Copy(items, num2, itemsTemp, num3, num4 - num3);
				}
			}
			Array.Copy(keysTemp, 0, keys, indexLeft, num4);
			Array.Copy(itemsTemp, 0, items, indexLeft, num4);
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x001A15E6 File Offset: 0x0019F7E6
		internal static bool StsCompareStrings(string str1, string str2)
		{
			return SPUtilityInternal.StsCompareStrings(str1, str2);
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x001A15EF File Offset: 0x0019F7EF
		internal static int StsBinaryCompareIndexOf(string str1, string str2)
		{
			return SPUtilityInternal.StsBinaryCompareIndexOf(str1, str2);
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x001A15F8 File Offset: 0x0019F7F8
		internal static bool StsStartsWith(string strMain, string strBegining)
		{
			return SPUtilityInternal.StsStartsWith(strMain, strBegining);
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x001A1601 File Offset: 0x0019F801
		internal static bool StsEndsWith(string strMain, string strEnd)
		{
			return SPUtilityInternal.StsEndsWith(strMain, strEnd);
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x001A160C File Offset: 0x0019F80C
		public static string AutoHyperlinking(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			string text;
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				text = SPUtility.AutoHyperLinking(requestAny.Request, value);
			}
			return text;
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x001A1654 File Offset: 0x0019F854
		internal static string AutoHyperLinking(SPWeb web, string str)
		{
			return SPUtility.AutoHyperLinking(web.Request, str);
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x001A1664 File Offset: 0x0019F864
		internal static string AutoHyperLinking(SPRequest req, string str)
		{
			SPStringCallback spstringCallback = new SPStringCallback();
			req.ApplyAutoHyperLinking(str, spstringCallback);
			return spstringCallback.StringResult;
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x001A1688 File Offset: 0x0019F888
		internal static bool IsAbsoluteUrl(string strUrl)
		{
			if (strUrl == null)
			{
				return false;
			}
			for (int i = 0; i < strUrl.Length; i++)
			{
				char c = strUrl[i];
				if (c == ':')
				{
					return true;
				}
				if (('a' > c || c > 'z') && ('A' > c || c > 'Z') && ('0' > c || c > '9') && c != '-' && c != '+' && c != '.')
				{
					return strUrl.IndexOf("<%", i) != -1;
				}
			}
			return false;
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x001A16FC File Offset: 0x0019F8FC
		internal static Uri CreateAbsoluteUriFromServerRelativeUrl(SPContext context, string url)
		{
			Uri uri = null;
			try
			{
				if (context != null && !string.IsNullOrWhiteSpace(url))
				{
					Uri uri2 = new Uri(context.Site.PrimaryUri.GetLeftPart(UriPartial.Authority));
					if (url.StartsWith("about:///", StringComparison.InvariantCultureIgnoreCase))
					{
						url = new Uri(url).PathAndQuery;
					}
					if (Uri.IsWellFormedUriString(url, UriKind.Absolute))
					{
						uri = new Uri(url);
					}
					else if (Uri.IsWellFormedUriString(url, UriKind.Relative))
					{
						uri = new Uri(uri2, url);
					}
					else
					{
						uri = null;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(TaggingUtilities.ReserveTag(37324489U), ULSCat.msoulscat_WSS_General, ex, "SPUtility.CreateUriFromServerRelativeUrl: url:{0} ", new object[] { url });
			}
			return uri;
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x001A17AC File Offset: 0x0019F9AC
		internal static string StsUrlValidation(string strUrl)
		{
			return SPUtilityInternal.StsUrlValidation(strUrl);
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x001A17B4 File Offset: 0x0019F9B4
		internal static string GetUrlKeyValue(string url, string keyName)
		{
			int num;
			int num2;
			return SPUtility.GetUrlKeyValue(url, keyName, out num, out num2);
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x001A17D0 File Offset: 0x0019F9D0
		internal static string GetUrlKeyValue(string url, string keyName, out int start, out int ndx2)
		{
			string text = null;
			if (SPUtility.LocateUrlKeyValue(url, keyName, out start, out ndx2))
			{
				text = url.Substring(start, ndx2 - start);
				text = HttpUtility.UrlDecode(text);
			}
			return text;
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x001A1800 File Offset: 0x0019FA00
		internal static bool LocateUrlKeyValue(string url, string keyName, out int start, out int ndx2)
		{
			start = 0;
			ndx2 = 0;
			if (url == null)
			{
				return false;
			}
			int num = url.IndexOf("&" + keyName + "=", StringComparison.OrdinalIgnoreCase);
			if (num < 0)
			{
				num = url.IndexOf("?" + keyName + "=", StringComparison.OrdinalIgnoreCase);
			}
			if (num < 0)
			{
				return false;
			}
			ndx2 = url.IndexOf('&', num + 1);
			if (ndx2 < 0)
			{
				ndx2 = url.Length;
			}
			start = num + keyName.Length + 2;
			return true;
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x001A187C File Offset: 0x0019FA7C
		internal static string RemoveUrlKey(string url, string keyName)
		{
			if (url == null)
			{
				return null;
			}
			int num = url.IndexOf("&" + keyName + "=", StringComparison.OrdinalIgnoreCase);
			if (num < 0)
			{
				num = url.IndexOf("?" + keyName + "=", StringComparison.OrdinalIgnoreCase);
			}
			if (num < 0)
			{
				return url;
			}
			int num2 = url.IndexOf('&', num + 1);
			if (num2 < 0)
			{
				return url.Substring(0, num);
			}
			return url.Remove(num + 1, num2 - num);
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x001A18F0 File Offset: 0x0019FAF0
		internal static string RemovePagingArgs(string strUrl)
		{
			Regex regex = new Regex("&p_[^&]*", RegexOptions.IgnoreCase | RegexOptions.Compiled);
			strUrl = regex.Replace(strUrl, "");
			strUrl = SPUtility.RemoveUrlKey(strUrl, "Paged");
			strUrl = SPUtility.RemoveUrlKey(strUrl, "PagedPrev");
			strUrl = SPUtility.RemoveUrlKey(strUrl, "PageFirstRow");
			strUrl = SPUtility.RemoveUrlKey(strUrl, "PageLastRow");
			return strUrl;
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x001A1950 File Offset: 0x0019FB50
		internal static string MakeUrlWithKeyValue(string url, string strKey, string strValue)
		{
			if (url == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(url.Length + strKey.Length + strValue.Length + 2);
			int num = url.IndexOf('?');
			if (num < 0)
			{
				num = url.IndexOf('#');
			}
			if (num < 0)
			{
				stringBuilder.Append(url);
			}
			else
			{
				stringBuilder.Append(url, 0, num);
			}
			stringBuilder.Append('?');
			stringBuilder.Append(strKey);
			stringBuilder.Append('=');
			stringBuilder.Append(strValue);
			return stringBuilder.ToString();
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x001A19D4 File Offset: 0x0019FBD4
		internal static SPResourcePath ConvertToServiceRelUrl(SPResourcePath path, SPResourcePath basePath)
		{
			return SPResourcePath.FromDecodedUrl(SPUtility.ConvertToServiceRelUrl(SPResourcePath.GetDecodedUrlOrDefault(path), SPResourcePath.GetDecodedUrlOrDefault(basePath)));
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x001A19EC File Offset: 0x0019FBEC
		internal static string ConvertToServiceRelUrl(string strUrl, string strBaseUrl)
		{
			if (strBaseUrl == null || !SPUtility.StsStartsWith(strBaseUrl, "/"))
			{
				string @string = SPResource.GetString("BaseUrlNotServerRelativeError", new object[] { strBaseUrl });
				ULS.SendTraceTag(24000474U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, @string);
				throw new ArgumentException(@string, "strBaseUrl");
			}
			if (strUrl == null || !SPUtility.StsStartsWith(strUrl, "/"))
			{
				string string2 = SPResource.GetString("UrlNotServerRelativeError", new object[] { strUrl });
				ULS.SendTraceTag(24000475U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string2);
				throw new ArgumentException(string2, "strUrl");
			}
			if (strUrl.Length > 1 && strUrl[strUrl.Length - 1] == '/')
			{
				strUrl = strUrl.Substring(0, strUrl.Length - 1);
			}
			if (strBaseUrl.Length > 1 && strBaseUrl[strBaseUrl.Length - 1] == '/')
			{
				strBaseUrl = strBaseUrl.Substring(0, strBaseUrl.Length - 1);
			}
			if (!SPUtility.StsStartsWith(strUrl, strBaseUrl))
			{
				string string3 = SPResource.GetString("BaseUrlMismatchError", new object[] { strUrl, strBaseUrl });
				ULS.SendTraceTag(24000476U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string3);
				throw new ArgumentException(string3);
			}
			string text;
			if (strBaseUrl == "/")
			{
				text = strUrl.Substring(1);
			}
			else if (strUrl.Length == strBaseUrl.Length)
			{
				text = "";
			}
			else
			{
				text = strUrl.Substring(strBaseUrl.Length + 1);
			}
			return text;
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x001A1B60 File Offset: 0x0019FD60
		internal static List<string> ExtractQueryStringKeys(Uri sourceUri)
		{
			if (null == sourceUri)
			{
				throw new ArgumentNullException("url");
			}
			List<string> list = new List<string>();
			string text = sourceUri.Query;
			if (!string.IsNullOrEmpty(text) && text.Length > 1)
			{
				text = text.Substring(1);
				StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
				string[] array = text.Split(new char[] { '&' }, stringSplitOptions);
				foreach (string text2 in array)
				{
					list.Add(text2.Split(new char[] { '=' }, stringSplitOptions)[0]);
				}
			}
			return list;
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x001A1BFF File Offset: 0x0019FDFF
		internal static bool GetBoolFromVariantBool(short variantBool)
		{
			return variantBool != 0;
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x001A1C08 File Offset: 0x0019FE08
		internal static short GetVariantBoolFromBool(bool boolValue)
		{
			return boolValue ? -1 : 0;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x001A1C14 File Offset: 0x0019FE14
		internal static bool EndsWithAspNetSuffix(string str)
		{
			for (int i = 0; i < SPUtility.s_aspNetSuffixes.Length; i++)
			{
				if (SPUtility.StsEndsWith(str, SPUtility.s_aspNetSuffixes[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x001A1C48 File Offset: 0x0019FE48
		internal static string GetMobilePageUrl(HttpContext context, SPWeb web, string path)
		{
			if (context == null)
			{
				throw new ArgumentException("no context");
			}
			string text = ((!string.IsNullOrEmpty(path)) ? path : context.Request.Url.AbsolutePath);
			string text2 = string.Empty;
			try
			{
				text2 = SPUtility.GetMobilePageUrl(text, web, context);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(6410655U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to retrieve mobile page URL from input '{0}'. Exception: {1}", new object[] { text, ex });
				using (SPWeb spweb = web.Site.OpenWeb(text, false))
				{
					text2 = SPUtility.GetMobilePageUrl(text, spweb, context);
				}
			}
			return text2;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x001A1D00 File Offset: 0x0019FF00
		internal static string GetMobilePageUrl(string serverRelativePath, SPWeb web, HttpContext context)
		{
			if (string.IsNullOrEmpty(serverRelativePath))
			{
				throw new ArgumentNullException("serverRelativePath");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			string text = string.Empty;
			try
			{
				text = web.GetWebRelativeUrlFromUrl(serverRelativePath, false, false);
			}
			catch (ArgumentException)
			{
			}
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			string text2 = string.Empty;
			string touchAppUrl = SPTouchAppHelper.GetTouchAppUrl(web, context.Request);
			if (!string.IsNullOrEmpty(touchAppUrl))
			{
				return touchAppUrl;
			}
			switch (SPUtility.GetItemUrlType(text))
			{
			case ItemUrlType.Attachment:
				text2 = SPMobileUtility.GetMobileAttachmentUrl(serverRelativePath, web, context);
				break;
			case ItemUrlType.File:
				text2 = SPMobileUtility.GetMobileFileUrl(serverRelativePath, web, context);
				break;
			case ItemUrlType.Library:
			case ItemUrlType.List:
			{
				string fileExtension = SPMobileUtility.GetFileExtension(serverRelativePath);
				text2 = (SPUtility.StsCompareStrings(fileExtension, "aspx") ? SPMobileUtility.GetMobileListUrl(serverRelativePath, web) : SPMobileUtility.GetMobileFileUrl(serverRelativePath, web, context));
				break;
			}
			case ItemUrlType.RootFile:
				text2 = SPMobileUtility.GetMobileRootFileUrl(serverRelativePath, web, context);
				break;
			}
			return SPMobileUtility.AppendRequestQueryStrings(text2);
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x001A1DF8 File Offset: 0x0019FFF8
		internal static string GetShortDateStringFromGregorianDate(DateTime datetime)
		{
			SimpleDate simpleDate = new SimpleDate(datetime.Year, datetime.Month, datetime.Day);
			int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
			DateOptions dateOptions = SPContext.Current.RegionalSettings.DateOptions;
			SPIntlCal.JulianDayToLocal(dateOptions.CalendarType, num, ref simpleDate);
			return dateOptions.GetShortDateString(simpleDate);
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x001A1E54 File Offset: 0x001A0054
		internal static ItemUrlType GetItemUrlType(string webRelativePath)
		{
			if (string.IsNullOrEmpty(webRelativePath) || webRelativePath.IndexOf('?') != -1)
			{
				throw new ArgumentException();
			}
			ItemUrlType itemUrlType = ItemUrlType.Invalid;
			string[] array = webRelativePath.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			bool flag = SPUtility.StsCompareStrings(array[0], "Lists");
			switch (array.Length)
			{
			case 1:
				if (array[0].LastIndexOf('.') != -1)
				{
					itemUrlType = ItemUrlType.RootFile;
				}
				break;
			case 2:
				if (SPUtility.StsCompareStrings(array[0], "_layouts"))
				{
					itemUrlType = ItemUrlType.Layouts;
				}
				break;
			case 3:
			{
				bool flag2 = SPUtility.StsCompareStrings(array[1], "Forms");
				if (flag && !flag2)
				{
					itemUrlType = ItemUrlType.List;
				}
				if (!flag && flag2)
				{
					itemUrlType = ItemUrlType.Library;
				}
				break;
			}
			case 4:
			{
				bool flag2 = SPUtility.StsCompareStrings(array[2], "Forms");
				if (flag && flag2)
				{
					itemUrlType = ItemUrlType.Library;
				}
				break;
			}
			case 5:
			{
				bool flag3 = SPUtility.StsCompareStrings(array[2], "Attachments");
				if (flag && flag3)
				{
					itemUrlType = ItemUrlType.Attachment;
				}
				break;
			}
			}
			if (itemUrlType == ItemUrlType.Invalid && array.Length >= 2)
			{
				itemUrlType = ItemUrlType.File;
			}
			return itemUrlType;
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x001A1F50 File Offset: 0x001A0150
		internal static string AppendDialogToUrl(string url)
		{
			if (url.Contains("?IsDlg=1") || url.Contains("&IsDlg=1"))
			{
				return url;
			}
			int num = url.IndexOf('#');
			if (num < 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}{1}IsDlg=1", new object[]
				{
					url,
					(url.IndexOf('?') < 0) ? "?" : "&"
				});
			}
			string text = url.Substring(num);
			url = url.Substring(0, num);
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}IsDlg=1{2}", new object[]
			{
				url,
				(url.IndexOf('?') < 0) ? "?" : "&",
				text
			});
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x001A2007 File Offset: 0x001A0207
		internal static bool IsDialogUrl(string url)
		{
			return url.Contains("?IsDlg=1") || url.Contains("&IsDlg=1");
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x001A2024 File Offset: 0x001A0224
		internal static Guid[] ConvertByteArrayToGuidArray(object objBytes)
		{
			object[] array = (object[])objBytes;
			int num = 0;
			Guid[] array2 = new Guid[array.Length];
			foreach (byte[] array4 in array)
			{
				array2[num++] = new Guid(array4);
			}
			return array2;
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x001A207C File Offset: 0x001A027C
		internal static void ValidateHostName(string strHost)
		{
			for (int i = 0; i < strHost.Length; i++)
			{
				if (!char.IsLetterOrDigit(strHost[i]) && strHost[i] != '.' && strHost[i] != '-')
				{
					throw new SPException(SPResource.GetString("ContainsIllegalChar", new object[]
					{
						strHost,
						strHost[i]
					}));
				}
			}
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x001A20E9 File Offset: 0x001A02E9
		internal static string DsnToConnectionString(string strServer, string strDatabase, string strUser, string strPassword)
		{
			return new SPSqlConnectionString(strServer, strDatabase, strUser, strPassword).ToString();
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x001A20FC File Offset: 0x001A02FC
		[Obsolete("This method is not longer needed.", false)]
		public static void ValidateDatabaseConnectionString(SPGlobalAdmin globalAdmin, string strDbServer, string strDbName, string strDbUser, string strDbPassword)
		{
			if (strDbName == null)
			{
				strDbName = "master";
			}
			SPSqlConnectionString spsqlConnectionString = new SPSqlConnectionString(strDbServer, strDbName, strDbUser, strDbPassword);
			SqlConnection sqlConnection = new SqlConnection(spsqlConnectionString.ToString());
			sqlConnection.Open();
			sqlConnection.Close();
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x001A2138 File Offset: 0x001A0338
		internal static long GetObjectSize(object value)
		{
			if (value == null)
			{
				return 0L;
			}
			Type type = value.GetType();
			string fullName;
			switch (fullName = type.FullName)
			{
			case "System.Boolean":
				return 1L;
			case "System.Byte":
				return 1L;
			case "System.Char":
				return 2L;
			case "System.Int32":
				return 4L;
			case "System.Int16":
				return 2L;
			case "System.Int64":
				return 8L;
			case "System.Double":
				return 8L;
			case "System.Single":
				return 4L;
			case "System.Decimal":
				return 16L;
			case "System.SByte":
				return 1L;
			case "System.DateTimeOffset":
				return 8L;
			case "System.DateTime":
				return 8L;
			case "System.TimeSpan":
				return 8L;
			case "System.Guid":
				return (long)Marshal.SizeOf(value);
			case "System.String":
				return (long)(((string)value).Length * 2);
			case "System.Byte[]":
				return (long)((byte[])value).Length;
			case "System.Char[]":
				return (long)(((char[])value).Length * 2);
			}
			long num2 = -1L;
			ULS.SendTraceTag(1953930U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unhandled data type passed");
			return num2;
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x001A2350 File Offset: 0x001A0550
		internal static bool IsUserSiteAdmin(SPSite site)
		{
			SPWeb spweb = site.FindAnyOpenWeb();
			if (spweb == null)
			{
				return site.Request.IsCurrentUserSiteAdmin(site.Url);
			}
			return spweb.Request.IsCurrentUserSiteAdmin(spweb.Url);
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x001A238C File Offset: 0x001A058C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public static bool IsLoginValid(SPGlobalAdmin globalAdmin, string strLoginName)
		{
			bool flag = false;
			return SPUtility.IsLoginValid(globalAdmin, strLoginName, out flag);
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x001A23A4 File Offset: 0x001A05A4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public static bool IsLoginValid(SPGlobalAdmin globalAdmin, string strLoginName, out bool bIsUserAccount)
		{
			if (strLoginName == null)
			{
				throw new ArgumentNullException("strLoginName");
			}
			if (string.IsNullOrEmpty(strLoginName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "strLoginName");
			}
			bIsUserAccount = false;
			bool flag;
			string text;
			SPAdvApi32.SID_NAME_USE sid_NAME_USE;
			if (SPClaimEncodingManager.IsEncodedClaim(strLoginName))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(strLoginName);
				SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer);
				if (SPOriginalIssuerType.TrustedProvider == issuerType)
				{
					throw new InvalidOperationException();
				}
				bIsUserAccount = SPClaimProviderManager.IsIdentityClaim(spclaim.ClaimType, spclaim.OriginalIssuer);
				flag = true;
			}
			else if (SPAdvApi32.LookupAccountName(strLoginName, out text, out sid_NAME_USE) != null)
			{
				flag = true;
				bIsUserAccount = sid_NAME_USE == SPAdvApi32.SID_NAME_USE.SidTypeUser;
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x001A2440 File Offset: 0x001A0640
		public static bool IsLoginValid(SPSite site, string strLoginName)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (null == site.WebApplication)
			{
				throw new ArgumentException(null, "site");
			}
			if (strLoginName == null)
			{
				throw new ArgumentNullException("strLoginName");
			}
			if (string.IsNullOrEmpty(strLoginName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "strLoginName");
			}
			bool flag;
			if (site.WebApplication.UseClaimsAuthentication)
			{
				flag = SPClaimEncodingManager.IsEncodedClaim(strLoginName);
			}
			else
			{
				string text;
				SPAdvApi32.SID_NAME_USE sid_NAME_USE;
				flag = SPAdvApi32.LookupAccountName(strLoginName, out text, out sid_NAME_USE) != null;
			}
			return flag;
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x001A24D8 File Offset: 0x001A06D8
		private static string GetFullNameFromLogin(AuthenticationMode authMode, string membershipProviderName, SPRequest req, string loginName)
		{
			string text = null;
			if (AuthenticationMode.Windows != authMode)
			{
				string providerName = SPUtility.GetProviderName(loginName);
				string accountName = SPUtility.GetAccountName(loginName);
				if (!string.Equals(membershipProviderName, providerName, StringComparison.CurrentCultureIgnoreCase))
				{
					throw new SPException(SPResource.GetString("CannotFindUser", new object[0]));
				}
				if (!string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase) && !string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase) && !SPClaimEncodingManager.IsEncodedClaimUser(loginName))
				{
					text = accountName;
				}
				else
				{
					try
					{
						IClaimsIdentity claimsIdentity;
						if ((HttpContext.Current == null || HttpContext.Current.User == null || (claimsIdentity = HttpContext.Current.User.Identity as IClaimsIdentity) == null || !string.Equals(claimsIdentity.Name, accountName, StringComparison.OrdinalIgnoreCase)) && (Thread.CurrentPrincipal == null || (claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity) == null || !string.Equals(claimsIdentity.Name, accountName, StringComparison.OrdinalIgnoreCase)))
						{
							claimsIdentity = null;
						}
						Microsoft.IdentityModel.Claims.Claim singleClaim;
						if (claimsIdentity != null && (singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.IdentityProvider)) != null && singleClaim.Value != null && string.IsNullOrEmpty(singleClaim.Value))
						{
							text = singleClaim.Value;
						}
						else if (SPClaimEncodingManager.IsEncodedClaimUser(loginName))
						{
							SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(loginName);
							SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer);
							if (SPOriginalIssuerType.TrustedProvider == issuerType || SPOriginalIssuerType.Forms == issuerType)
							{
								text = SPUtility.GetDisplayUserName(spclaim);
							}
							else if (SPOriginalIssuerType.Windows == issuerType)
							{
								text = req.GetNTFullNamefromLogin(spclaim.Value);
							}
						}
					}
					catch (Exception)
					{
						text = null;
					}
				}
				if (text == null)
				{
					text = SPUtility.GetDisplayUserName(loginName);
				}
			}
			else
			{
				text = req.GetNTFullNamefromLogin(loginName);
			}
			return text;
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x001A2660 File Offset: 0x001A0860
		private static string GetDisplayUserName(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			if (!SPClaimProviderManager.IsIdentityClaim(claim.ClaimType, claim.OriginalIssuer))
			{
				throw new ArgumentException(null, "claim");
			}
			string text = null;
			try
			{
				SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(claim.OriginalIssuer);
				if (SPOriginalIssuerType.TrustedProvider == issuerType || SPOriginalIssuerType.Forms == issuerType)
				{
					string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(claim.OriginalIssuer);
					text = string.Format(CultureInfo.InvariantCulture, "{0} [{1}]", new object[] { claim.Value, issuerIdentifier });
				}
				else if (SPOriginalIssuerType.Windows == issuerType)
				{
					text = claim.Value;
				}
			}
			catch (Exception)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x001A270C File Offset: 0x001A090C
		public static string GetDisplayUserName(string userName)
		{
			if (string.IsNullOrEmpty(userName))
			{
				throw new ArgumentNullException("userName");
			}
			string text = userName;
			if (!SPClaimEncodingManager.IsEncodedClaimUser(userName))
			{
				text = userName;
			}
			else
			{
				try
				{
					SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(userName);
					text = SPUtility.GetDisplayUserName(spclaim);
					if (text == null)
					{
						text = userName;
					}
				}
				catch (Exception)
				{
					text = userName;
				}
			}
			return text;
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x001A2768 File Offset: 0x001A0968
		public static string GetFullNameFromLogin(SPSite site, string loginName)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (site.IisSettings == null)
			{
				throw new ArgumentNullException("site.IisSettings");
			}
			return SPUtility.GetFullNameFromLogin(site.IisSettings.AuthenticationMode, site.IisSettings.MembershipProviderName, site.Request, loginName);
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x001A27B8 File Offset: 0x001A09B8
		private static string GetFullNameFromLoginEx(AuthenticationMode authMode, string membershipProviderName, SPRequest req, string loginName, out bool bIsDL)
		{
			if (AuthenticationMode.Windows != authMode)
			{
				bIsDL = false;
				return SPUtility.GetFullNameFromLogin(authMode, membershipProviderName, req, loginName);
			}
			return req.GetNTFullNamefromLoginEx(loginName, out bIsDL);
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x001A27D8 File Offset: 0x001A09D8
		public static string GetFullNameFromLoginEx(SPSite site, string loginName, out bool bIsDL)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (site.IisSettings == null)
			{
				throw new ArgumentNullException("site.IisSettings");
			}
			return SPUtility.GetFullNameFromLoginEx(site.IisSettings.AuthenticationMode, site.IisSettings.MembershipProviderName, site.Request, loginName, out bIsDL);
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x001A282C File Offset: 0x001A0A2C
		public static string GetFullNameFromLoginEx(string loginName, out bool bIsDL)
		{
			string fullNameFromLoginEx;
			using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
			{
				fullNameFromLoginEx = SPUtility.GetFullNameFromLoginEx(AuthenticationMode.Windows, string.Empty, requestNoAuth, loginName, out bIsDL);
			}
			return fullNameFromLoginEx;
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x001A286C File Offset: 0x001A0A6C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public static string GetFullNameFromLogin(SPGlobalAdmin globalAdmin, string loginName)
		{
			string fullNameFromLogin;
			using (SPRequest request = SPFarm.Request)
			{
				fullNameFromLogin = SPUtility.GetFullNameFromLogin(AuthenticationMode.Windows, string.Empty, request, loginName);
			}
			return fullNameFromLogin;
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x001A28AC File Offset: 0x001A0AAC
		[Obsolete("Use SPUtility.ResolvePrincipal instead")]
		public static string GuessLoginNameFromEmail(SPSite site, string email)
		{
			return SPUtility.GetLoginName(site, email, false);
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x001A28B6 File Offset: 0x001A0AB6
		[Obsolete("Use SPUtility.ResolvePrincipal instead")]
		public static string GetLoginNameFromEmail(SPSite site, string email)
		{
			return SPUtility.GetLoginName(site, email, true);
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x001A28C0 File Offset: 0x001A0AC0
		private static string GetLoginName(SPSite site, string email, bool inputIsEmailOnly)
		{
			string text = null;
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(site.RootWeb, email, SPPrincipalType.User, SPPrincipalSource.Windows | SPPrincipalSource.MembershipProvider, null, inputIsEmailOnly);
			if (spprincipalInfo != null)
			{
				text = spprincipalInfo.LoginName;
			}
			return text;
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x001A28FC File Offset: 0x001A0AFC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static object GetNonAdminGlobalSettings(SPSite site, string strName)
		{
			object obj = null;
			using (SPGlobalAdmin spglobalAdmin = new SPGlobalAdmin())
			{
				obj = spglobalAdmin.Config.Properties[strName];
			}
			return obj;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x001A2940 File Offset: 0x001A0B40
		[Obsolete("Use the SPWeb.RequestAccessEnabled and SPList.RequestAccessEnabled instead")]
		public static bool GetRequestAccess(SPWeb web, SPObjectType objType, string objID)
		{
			if (web == null)
			{
				return false;
			}
			switch (objType)
			{
			case SPObjectType.Web:
				return web.RequestAccessEnabled;
			case SPObjectType.List:
				try
				{
					if (web.Lists == null)
					{
						return false;
					}
					SPList splist = web.Lists[new Guid(objID)];
					return splist.RequestAccessEnabled;
				}
				catch (Exception)
				{
					return false;
				}
				break;
			}
			return false;
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x001A29AC File Offset: 0x001A0BAC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool SendRequestAccessToOwner(SPWeb web, SPObjectType objType, string objId, string txtMessageBody)
		{
			if (objType != SPObjectType.Web && SPObjectType.List != objType)
			{
				return false;
			}
			if (web == null)
			{
				return false;
			}
			string requestAccessEmail = web.GetRequestAccessEmail();
			return new MailMessage(true, false)
			{
				Web = web,
				To = requestAccessEmail,
				From = string.Empty,
				Subject = SPResource.GetVersionedString15((objType == SPObjectType.Web) ? "RequestAccessEmailSubject" : "RequestAccessEmailSubjectList", new object[0]),
				Body = txtMessageBody,
				AppendEmailFooter = true
			}.FSend();
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x001A2A24 File Offset: 0x001A0C24
		private static void ResolveAddressesForEmail(SPWeb web, IEnumerable<string> addresses, SPUtility.AddressReader func, List<string> invalidEmailUsers, List<string> nonSiteUsers)
		{
			if (addresses == null)
			{
				return;
			}
			if (invalidEmailUsers == null)
			{
				throw new ArgumentNullException("invalidEmailUsers");
			}
			if (nonSiteUsers == null)
			{
				throw new ArgumentNullException("nonSiteUsers");
			}
			foreach (string text in addresses)
			{
				if (!string.IsNullOrEmpty(text))
				{
					SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(web, text, SPPrincipalType.All, SPPrincipalSource.All, false, false, true);
					if (spprincipalInfo == null)
					{
						ULS.SendTraceTag(4231877U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ResolveAddressesForEmail : No user is resolved from the input '{0}'.", new object[] { text });
						nonSiteUsers.Add(text);
					}
					else if (spprincipalInfo.PrincipalId <= 0)
					{
						ULS.SendTraceTag(4231878U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ResolveAddressesForEmail : Resolved user is not registered as the site collection user.");
						nonSiteUsers.Add(text);
					}
					else
					{
						if (!string.IsNullOrEmpty(spprincipalInfo.Email))
						{
							try
							{
								func(new MailAddress(spprincipalInfo.Email, (spprincipalInfo.DisplayName != null) ? spprincipalInfo.DisplayName : "", Encoding.UTF8));
								continue;
							}
							catch (FormatException)
							{
								ULS.SendTraceTag(5017804U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ResolveAddressesForEmail : Resolved user with id '{0}' has invalid email address.", new object[] { spprincipalInfo.PrincipalId });
								invalidEmailUsers.Add(text);
								continue;
							}
						}
						ULS.SendTraceTag(5017805U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ResolveAddressesForEmail : Resolved user with id '{0}' has no email address.", new object[] { spprincipalInfo.PrincipalId });
						if (string.IsNullOrEmpty(spprincipalInfo.Email) && spprincipalInfo.IsSharePointGroup && web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
						{
							SPGroup byNameNoThrow = web.SiteGroups.GetByNameNoThrow(spprincipalInfo.LoginName);
							if (byNameNoThrow != null)
							{
								foreach (object obj in byNameNoThrow.Users)
								{
									SPUser spuser = (SPUser)obj;
									if (!string.IsNullOrEmpty(spuser.Email))
									{
										try
										{
											func(new MailAddress(spuser.Email, (spuser.Name != null) ? spuser.Name : "", Encoding.UTF8));
											continue;
										}
										catch (FormatException)
										{
											ULS.SendTraceTag(5017806U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ResolveAddressesForEmail : Expanding SPGroup with id '{0}'. User with id '{1}' has invalid email address.", new object[] { byNameNoThrow.ID, spuser.ID });
											invalidEmailUsers.Add(text);
											continue;
										}
									}
									ULS.SendTraceTag(5017807U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ResolveAddressesForEmail : Expanding SPGroup with id '{0}'. User with id '{1}' has no email address.", new object[] { byNameNoThrow.ID, spuser.ID });
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x001A2D54 File Offset: 0x001A0F54
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal static string GetLowerCaseString(string sourceValue, int lcid)
		{
			if (string.IsNullOrEmpty(sourceValue))
			{
				return sourceValue;
			}
			return sourceValue.ToLower(CultureInfo.GetCultureInfo(lcid));
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x001A2D6C File Offset: 0x001A0F6C
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal static List<string> GetUserPermissionLevels()
		{
			List<string> list = new List<string>();
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPUser currentUser = contextWeb.CurrentUser;
			if (currentUser == null)
			{
				list.Add(SPRoleType.Reader.ToString());
				return list;
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				try
				{
					bool flag = SPTenantAdmin.IsCurrentUserTenantAdministrator();
					bool userIsSiteAdminInSystem = contextWeb.Site.UserIsSiteAdminInSystem;
					if (flag || userIsSiteAdminInSystem)
					{
						list.Add(SPRoleType.Administrator.ToString());
						return list;
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					ULS.SendTraceTag(4544641U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPUtility.GetUserPermissionLevels: Cannot get user roles for user{0}, web{1}, error message: {2}", new object[] { currentUser.ID, contextWeb.Url, ex.Message });
				}
				SPPermissionInfo userEffectivePermissionInfo = contextWeb.GetUserEffectivePermissionInfo(currentUser.LoginName);
				foreach (SPRoleAssignment sproleAssignment in userEffectivePermissionInfo.RoleAssignments)
				{
					SPRoleDefinitionBindingCollection roleDefinitionBindings = sproleAssignment.RoleDefinitionBindings;
					foreach (object obj in roleDefinitionBindings)
					{
						SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
						string text = sproleDefinition.Type.ToString();
						if (!list.Contains(text))
						{
							list.Add(text);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x001A2F50 File Offset: 0x001A1150
		private static SPException GetInvalidRecipientsException(CultureInfo webCulture)
		{
			ClientServiceException ex = new ClientServiceException(SPResource.GetString(webCulture, "SendEmailInvalidRecipients", new object[0]));
			ex.ErrorInformation = new ErrorInformation();
			ex.ErrorInformation.ErrorCode = -2130242040;
			ex.ErrorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest);
			return new SPException(SPResource.GetString(webCulture, "SendEmailInvalidRecipients", new object[0]), ex);
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x001A3050 File Offset: 0x001A1250
		[ClientCallableMethod(Name = "SendEmail", OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful)]
		internal static void SendEmail_Client(EmailProperties properties)
		{
			ULS.SendTraceTag(5902658U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sending email via REST");
			SPUtility.FromAddressGenerator fromAddressGenerator = delegate(SPWeb web)
			{
				MailAddress mailAddress = null;
				try
				{
					SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(web, properties.From, SPPrincipalType.All, SPPrincipalSource.All, null, false);
					if (spprincipalInfo != null && !string.IsNullOrEmpty(spprincipalInfo.Email))
					{
						mailAddress = new MailAddress(spprincipalInfo.Email, (spprincipalInfo.DisplayName != null) ? spprincipalInfo.DisplayName : "", Encoding.UTF8);
					}
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(7419233U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error building From address (not a recognized format or contains non-ASCII characters).");
				}
				return mailAddress;
			};
			SPUtility.SendEmail_ClientInternal(SPContext.Current.Web, properties, fromAddressGenerator);
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x001A30E4 File Offset: 0x001A12E4
		private static void SendEmail_ClientInternal(SPWeb web, EmailProperties properties, SPUtility.FromAddressGenerator generateFromFunc)
		{
			if (web == null)
			{
				throw new SPException(SPResource.GetString("ContextWebNotFound", new object[0]));
			}
			if (properties.To.Count == 0)
			{
				SPReliabilityMonitorBase.WriteUsageTag(19994654U, "Error sending mail: missing to field", null, default(Guid), null, null);
				ULS.SendTraceTag(5902659U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error sending mail: missing to field");
				throw SPUtility.GetInvalidRecipientsException(web.LanguageCulture);
			}
			web.CheckPermissions(SPBasePermissions.CreateAlerts);
			if (web.Site.WebApplication.OutboundMailServiceInstance == null || string.IsNullOrEmpty(web.Site.WebApplication.OutboundMailServiceInstance.Server.Address))
			{
				ULS.SendTraceTag(5902660U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error sending mail: missing outbound mail service");
				throw new ConfigurationErrorsException();
			}
			Encoding encoding = Encoding.UTF8;
			try
			{
				encoding = Encoding.GetEncoding(web.Site.WebApplication.OutboundMailCodePage);
			}
			catch (ArgumentException)
			{
				encoding = Encoding.UTF8;
			}
			using (MailMessage mm = new MailMessage())
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				SPUtility.ResolveAddressesForEmail(web, properties.To, delegate(MailAddress a)
				{
					mm.To.Add(a);
				}, list, list2);
				SPUtility.ResolveAddressesForEmail(web, properties.CC, delegate(MailAddress a)
				{
					mm.CC.Add(a);
				}, list, list2);
				SPUtility.ResolveAddressesForEmail(web, properties.BCC, delegate(MailAddress a)
				{
					mm.Bcc.Add(a);
				}, list, list2);
				if (mm.To.Count != 0 || mm.CC.Count != 0 || mm.Bcc.Count != 0)
				{
					MailAddress mailAddress = generateFromFunc(web);
					if (mailAddress == null)
					{
						mailAddress = new MailAddress(web.Site.WebApplication.OutboundMailSenderAddress, web.Title, Encoding.UTF8);
					}
					mm.From = mailAddress;
					mm.Subject = properties.Subject;
					mm.IsBodyHtml = true;
					mm.BodyEncoding = encoding;
					mm.SubjectEncoding = encoding;
					mm.Body = properties.Body;
					foreach (KeyValuePair<string, string> keyValuePair in properties.AdditionalHeaders)
					{
						mm.Headers[keyValuePair.Key] = keyValuePair.Value;
					}
					mm.Headers["SharePointSiteId"] = web.Site.ID.ToString("B");
					bool flag = SPMailMessageHelper.IsEwsForSendEmail_ClientEnabled();
					SPMailMessageHelper.SendMailMessage(web.Site, mm, flag);
					SPReliabilityMonitorBase.WriteUsageTag(19994655U, "SendEmailClientInternal Workflow 2013", null, default(Guid), null, null);
				}
				else if (list.Count > 0 || list2.Count > 0)
				{
					ULS.SendTraceTag(5902661U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error sending mail: invalid user count={0}, nonsite user count={1}", new object[] { list.Count, list2.Count });
					throw SPUtility.GetInvalidRecipientsException(web.LanguageCulture);
				}
			}
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x001A34E8 File Offset: 0x001A16E8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void SendEmail(SPWeb web, string fromName, string to, string cc, string bcc, string subject, string body)
		{
			EmailProperties emailProperties = new EmailProperties();
			SPUtility.FromAddressGenerator fromAddressGenerator = delegate(SPWeb currentWeb)
			{
				if (!string.IsNullOrEmpty(fromName))
				{
					return new MailAddress(currentWeb.Site.WebApplication.OutboundMailSenderAddress, fromName, Encoding.UTF8);
				}
				return null;
			};
			if (!string.IsNullOrEmpty(to))
			{
				emailProperties.To = new Collection<string>(to.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
			}
			if (!string.IsNullOrEmpty(cc))
			{
				emailProperties.CC = new Collection<string>(cc.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
			}
			if (!string.IsNullOrEmpty(bcc))
			{
				emailProperties.BCC = new Collection<string>(bcc.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
			}
			emailProperties.Subject = subject;
			emailProperties.Body = body;
			SPUtility.SendEmail_ClientInternal(web, emailProperties, fromAddressGenerator);
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x001A35AA File Offset: 0x001A17AA
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool SendEmail(SPWeb web, bool fAppendHtmlTag, bool fHtmlEncode, string to, string subject, string htmlBody)
		{
			return SPUtility.SendEmail(web, fAppendHtmlTag, fHtmlEncode, to, subject, htmlBody, false);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x001A35BC File Offset: 0x001A17BC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool SendEmail(SPWeb web, bool fAppendHtmlTag, bool fHtmlEncode, string to, string subject, string htmlBody, bool appendFooter)
		{
			MailMessage mailMessage = new MailMessage(fAppendHtmlTag, fHtmlEncode);
			mailMessage.Web = web;
			if (to != null)
			{
				mailMessage.To = to;
			}
			mailMessage.From = string.Empty;
			if (subject != null)
			{
				mailMessage.Subject = subject;
			}
			if (htmlBody != null)
			{
				mailMessage.Body = htmlBody;
			}
			mailMessage.AppendEmailFooter = appendFooter;
			return mailMessage.FSend();
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x001A3614 File Offset: 0x001A1814
		internal static SPSite GetTenantAdminSite(SPSiteSubscription siteSubscription)
		{
			Guid empty = Guid.Empty;
			SPSite spsite = null;
			if (SPTenantAdmin.TryGetTenantAdministrationSiteGuid(siteSubscription, out empty))
			{
				ULS.SendTraceTag(23371996U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TryGetTenantAdministrationSiteGuid: siteSubscription [{0}]'s  is [{1}] .", new object[]
				{
					siteSubscription.Id.Id,
					empty
				});
				spsite = new SPSite(empty);
			}
			ULS.SendTraceTag(23371997U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetTenantAdminSite: siteSubscription [{0}]'s tenantAdministrationSiteId is [{1}] .", new object[]
			{
				siteSubscription.Id.Id,
				empty
			});
			return spsite;
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x001A36B0 File Offset: 0x001A18B0
		internal static SPSite GetTenantAdminSite(SPSiteSubscription siteSubscription, out bool locked)
		{
			Guid empty = Guid.Empty;
			locked = false;
			if (SPTenantAdmin.TryGetTenantAdministrationSiteGuid(siteSubscription, out empty))
			{
				ULS.SendTraceTag(36503966U, ULSCat.msoulscat_WSS_TenantAdmin, ULSTraceLevel.Medium, "TryGetTenantAdministrationSiteGuid: Get tenant admin site's Id [{0}] for tenant [siteSubscriptionId:{1}].", new object[]
				{
					empty,
					siteSubscription.Id.Id
				});
				return SPSite.TryGetSiteById(empty, out locked);
			}
			ULS.SendTraceTag(36503967U, ULSCat.msoulscat_WSS_TenantAdmin, ULSTraceLevel.Unexpected, "GetTenantAdminSite: Fail to get tenant admin siteId for siteSubscription [{0}].", new object[] { siteSubscription.Id.Id });
			return null;
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x001A3748 File Offset: 0x001A1948
		internal static void RecordFolderCreated()
		{
			SPReliabilityMonitorBase.WriteUsageTag(8693641U, "New folder created", null, default(Guid), null, null);
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x001A38F8 File Offset: 0x001A1AF8
		internal static void SetupOverQuotaWorkItem(SPWeb web)
		{
			if (web == null)
			{
				return;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(web.Site.ID))
				{
					using (SPWeb spweb = spsite.OpenWeb(web.ID))
					{
						try
						{
							SPQuota quota = spsite.Quota;
							SPSite.UsageInfo usage = spsite.Usage;
							DateTime utcNow = DateTime.UtcNow;
							SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(spsite, SPOverQuotaSingleMessageJobDefinition.OverQuotaWorkItemType);
							uint num = 0U;
							uint num2 = 0U;
							object obj = null;
							spworkItemCollection.GetAllWorkItems = true;
							spsite.GetWorkItems(spworkItemCollection, out num, out num2, out obj);
							if (num2 == 0U)
							{
								spsite.AddWorkItem(spsite.ID, utcNow, SPOverQuotaSingleMessageJobDefinition.OverQuotaWorkItemType, spweb.ID, spsite.ID, 1, false, Guid.Empty, Guid.Empty, spweb.CurrentUser.ID, null, usage.Storage + SPOverQuotaSingleMessageJobDefinition.TextPayLoadDelimiter.ToString() + quota.StorageMaximumLevel, Guid.Empty);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(3503641U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Cannot add over quota initial email site work item for site:{0}, error message: {1}", new object[] { spsite.Url, ex.Message });
						}
					}
				}
			});
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x001A392C File Offset: 0x001A1B2C
		private static string FoldEmailHeader(string headerValue, string headerName, bool isAddressField)
		{
			if (headerValue.Length + headerName.Length + 2 <= 998)
			{
				return headerValue;
			}
			int num = 998 - headerName.Length - 2;
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			while (i < headerValue.Length)
			{
				if (i + num >= headerValue.Length)
				{
					stringBuilder.Append(headerValue, i, headerValue.Length - i);
					break;
				}
				int num2 = headerValue.IndexOf("\r\n", i, num);
				if (num2 == -1)
				{
					num2 = headerValue.IndexOf("\n\r", i, num);
				}
				if (num2 != -1)
				{
					stringBuilder.Append(headerValue, i, num2 + 2);
					i += num2 + 2;
				}
				else
				{
					string text = "\r\n";
					num2 = -1;
					if (isAddressField)
					{
						num2 = headerValue.LastIndexOfAny(new char[] { ',', ';' }, i + num, num);
						if (num2 != -1)
						{
							num2++;
							if (num2 + 1 < headerValue.Length && headerValue[num2] != ' ')
							{
								text = "\r\n ";
							}
						}
					}
					if (num2 == -1)
					{
						num2 = headerValue.LastIndexOf(' ', i + num, num);
					}
					if (num2 == -1)
					{
						stringBuilder.Append(headerValue, i, num);
						i += num;
					}
					else
					{
						stringBuilder.Append(headerValue, i, num2 - i);
						stringBuilder.Append(text);
						i = num2;
					}
					num = 998;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x001A3A70 File Offset: 0x001A1C70
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool SendEmail(SPWeb web, string replyTo, string[] to, string[] cc, string[] bcc, string subject, StringDictionary additionalHeaders, string htmlBody, IEnumerable<AttachedEmailResourceDefinition> attachments, IEnumerable<EmbeddedEmailResourceDefinition> embeddedResources)
		{
			bool flag = false;
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPSite site = web.Site;
			Encoding encoding = Encoding.GetEncoding(site.WebApplication.OutboundMailCodePage);
			using (MailMessage mailMessage = SPMailMessageHelper.CreateMailMessage(replyTo, to, cc, bcc, additionalHeaders, subject, htmlBody, encoding, attachments, embeddedResources))
			{
				flag = SPMailMessageHelper.TrySendMailMessage(site, mailMessage);
			}
			return flag;
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x001A3AE0 File Offset: 0x001A1CE0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool SendEmail(SPWeb web, StringDictionary messageHeaders, string messageBody)
		{
			return SPUtility.SendEmail(web, messageHeaders, messageBody, false);
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x001A3AEC File Offset: 0x001A1CEC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool SendEmail(SPWeb web, StringDictionary messageHeaders, string messageBody, bool appendFooter)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			bool flag = false;
			string[] array = null;
			string[] array2 = null;
			if (messageHeaders != null)
			{
				int num = messageHeaders.Count;
				if (messageHeaders.ContainsKey("to"))
				{
					num--;
				}
				text = messageHeaders["to"];
				if (text != null)
				{
					text = SPUtility.FoldEmailHeader(text, "to", true);
				}
				bool flag2 = false;
				if (messageHeaders.ContainsKey("from"))
				{
					num--;
				}
				text2 = messageHeaders["from"];
				if (text2 != null)
				{
					flag2 = SPUtility.RemoveFriendlyNameFromEmailAddress(ref text2);
					if (flag2)
					{
						num++;
					}
					text2 = SPUtility.FoldEmailHeader(text2, "from", true);
				}
				else
				{
					if (web == null || web.CurrentUser == null)
					{
						throw new ArgumentNullException("web");
					}
					text2 = web.CurrentUser.Email;
				}
				if (messageHeaders.ContainsKey("subject"))
				{
					num--;
				}
				text3 = messageHeaders["subject"];
				if (text3 != null)
				{
					text3 = SPUtility.FoldEmailHeader(text3, "subject", false);
				}
				if (messageHeaders.ContainsKey("content-type"))
				{
					num--;
				}
				text4 = messageHeaders["content-type"];
				if (text4 != null)
				{
					text4 = SPUtility.FoldEmailHeader(text4, "content-type", false);
				}
				else
				{
					text4 = "text/html";
				}
				if (messageHeaders.ContainsKey("cc"))
				{
					num--;
				}
				text5 = messageHeaders["cc"];
				if (text5 != null)
				{
					text5 = SPUtility.FoldEmailHeader(text5, "cc", true);
				}
				if (messageHeaders.ContainsKey("bcc"))
				{
					num--;
				}
				text6 = messageHeaders["bcc"];
				if (text6 != null)
				{
					text6 = SPUtility.FoldEmailHeader(text6, "bcc", true);
				}
				if (num > 0)
				{
					int num2 = 0;
					array = new string[num];
					array2 = new string[num];
					foreach (object obj in messageHeaders)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						string text7 = (string)dictionaryEntry.Key;
						string text8 = (string)dictionaryEntry.Value;
						if (text7 != "to" && (flag2 || text7 != "from") && text7 != "subject" && text7 != "content-type" && text7 != "cc" && text7 != "bcc")
						{
							array[num2] = text7;
							array2[num2] = SPUtility.FoldEmailHeader(text8, text7, false);
							num2++;
						}
					}
				}
			}
			try
			{
				SPWeb spweb;
				SPSite spsite;
				if (HttpContext.Current != null)
				{
					spweb = SPControl.GetContextWeb(HttpContext.Current);
					spsite = SPControl.GetContextSite(HttpContext.Current);
				}
				else
				{
					spweb = web;
					spsite = web.Site;
				}
				string text9 = spweb.ServerRelativeUrl;
				text9 = SPUtility.GetFullUrl(spweb.Site, text9);
				try
				{
					spsite.Request.SendMail(text9, text2, text, text3, text4, text5, text6, ref array, ref array2, appendFooter, messageBody);
					flag = true;
				}
				catch (Exception)
				{
					ULS.SendTraceTag(2429507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPUtility.SendEmail: Unmanaged SPRequest.SendMail failed");
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(2429508U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUtility.SendEmail: Exception thrown while preparing to call unmanaged SPRequest.SendMail");
			}
			return flag;
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x001A3E34 File Offset: 0x001A2034
		private static bool RemoveFriendlyNameFromEmailAddress(ref string emailAddress)
		{
			int num = emailAddress.LastIndexOf('<');
			if (num >= 0)
			{
				int num2 = emailAddress.LastIndexOf('>');
				if (num2 > num)
				{
					emailAddress = emailAddress.Substring(num + 1, num2 - num - 1);
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x001A3E74 File Offset: 0x001A2074
		private static Hashtable LightBoxExtentions
		{
			get
			{
				if (SPUtility.s_htLightBoxExtentions == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPUtility.s_htLightBoxExtentions == null)
						{
							SPUtility.s_htLightBoxExtentions = new Hashtable(23);
							SPUtility.s_htLightBoxExtentions.Add(".GIF", null);
							SPUtility.s_htLightBoxExtentions.Add(".JPG", null);
							SPUtility.s_htLightBoxExtentions.Add(".JPEG", null);
							SPUtility.s_htLightBoxExtentions.Add(".JPE", null);
							SPUtility.s_htLightBoxExtentions.Add(".JFIF", null);
							SPUtility.s_htLightBoxExtentions.Add(".BMP", null);
							SPUtility.s_htLightBoxExtentions.Add(".DIB", null);
							SPUtility.s_htLightBoxExtentions.Add(".PNG", null);
							SPUtility.s_htLightBoxExtentions.Add(".TIF", null);
							SPUtility.s_htLightBoxExtentions.Add(".TIFF", null);
							SPUtility.s_htLightBoxExtentions.Add(".ICO", null);
							SPUtility.s_htLightBoxExtentions.Add(".WDP", null);
							SPUtility.s_htLightBoxExtentions.Add(".HDP", null);
							SPUtility.s_htLightBoxExtentions.Add(".WMV", null);
							SPUtility.s_htLightBoxExtentions.Add(".WMA", null);
							SPUtility.s_htLightBoxExtentions.Add(".AVI", null);
							SPUtility.s_htLightBoxExtentions.Add(".MPG", null);
							SPUtility.s_htLightBoxExtentions.Add(".MP4", null);
							SPUtility.s_htLightBoxExtentions.Add(".ASF", null);
							SPUtility.s_htLightBoxExtentions.Add(".OGG", null);
							SPUtility.s_htLightBoxExtentions.Add(".OGV", null);
							SPUtility.s_htLightBoxExtentions.Add(".OGA", null);
							SPUtility.s_htLightBoxExtentions.Add(".WEBM", null);
						}
					}
				}
				return SPUtility.s_htLightBoxExtentions;
			}
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x001A4044 File Offset: 0x001A2244
		private static bool IsLightBoxExtension(string extension)
		{
			return !string.IsNullOrEmpty(extension) && SPUtility.LightBoxExtentions.Contains(extension.ToUpperInvariant());
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x001A4060 File Offset: 0x001A2260
		internal static string LightBoxRedirectFromFile(SPFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			string text = null;
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Lightbox) && SPUtility.IsLightBoxExtension(Path.GetExtension(file.Url)))
			{
				text = SPUrlUtility.CombineUrl(file.Web.Url, SPUtility.GetLayoutsFolder(file.Web) + "/Lightbox.aspx?url=" + SPHttpUtility.UrlKeyValueEncode(file.Web.Site.MakeFullUrl(file.ServerRelativeUrl)));
			}
			return text;
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x001A40E8 File Offset: 0x001A22E8
		internal static string GetShareUiUrl(SPListItem item, string clientId = "clientId", bool isMicroservice = false)
		{
			if (isMicroservice)
			{
				return "https://admin.onedrive.com/share";
			}
			if (item == null)
			{
				throw new ArgumentException("item");
			}
			SPList parentList = item.ParentList;
			SPWeb parentWeb = parentList.ParentWeb;
			if (parentWeb == null)
			{
				throw new ArgumentNullException("parentWeb");
			}
			string text = parentWeb.Url;
			if (SPUtility.IsMySiteDocumentLibrary(parentList.BaseTemplate))
			{
				text = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(parentWeb) + "/onedrive.aspx");
			}
			else
			{
				text = parentWeb.Site.MakeFullUrl(parentList.DefaultViewPath).DecodedUrl;
			}
			NameValueCollection nameValueCollection = new NameValueCollection
			{
				{ "p", "12" },
				{
					"id",
					parentWeb.GetServerRelativeUrlFromUrl(item.Path.DecodedUrl, true, false)
				},
				{ "clientId", clientId }
			};
			text = SPHttpUtility.UrlPathEncode(text, false);
			string text2 = "?" + SPUtility.BuildQueryString(nameValueCollection);
			return text + text2;
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x001A41D8 File Offset: 0x001A23D8
		internal static string GetOneNoteDotComOuterFrame(SPWeb web, Guid uniqueId, bool addUrlPrefix)
		{
			string strPath = SPResourcePath.ToStorePath(web.Path).strPath;
			StringBuilder stringBuilder = new StringBuilder();
			if (addUrlPrefix)
			{
				stringBuilder.Append("1");
			}
			stringBuilder.Append(SPUtility.OneNoteDotComHost).Append(SPUtility.SPOPrefix).Append(uniqueId.ToString())
				.Append("?siteUrl=" + HttpUtility.UrlEncode(strPath));
			return stringBuilder.ToString();
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x001A4250 File Offset: 0x001A2450
		public static string GetMimeTypeFromExtension(string extension)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(extension))
			{
				extension = extension.ToLowerInvariant();
				if (!extension.StartsWith(".", StringComparison.OrdinalIgnoreCase))
				{
					extension = "." + extension.ToLowerInvariant();
				}
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey(extension, false))
						{
							if (registryKey != null)
							{
								object value = registryKey.GetValue("Content Type", null);
								if (value != null && value.GetType() == typeof(string))
								{
									text = value.ToString();
								}
							}
						}
					}
				}
				catch
				{
					throw;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = SPUtility.MimeTypesIndex[extension] as string;
				}
			}
			return text;
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x0600186B RID: 6251 RVA: 0x001A433C File Offset: 0x001A253C
		private static Hashtable MimeTypesIndex
		{
			get
			{
				if (SPUtility.mimeTypesIndex == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPUtility.mimeTypesIndex == null)
						{
							SPUtility.mimeTypesIndex = new Hashtable();
							SPUtility.mimeTypesIndex.Add(".323", "text/h323");
							SPUtility.mimeTypesIndex.Add(".*", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".accda", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".accdb", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".accdc", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".accde", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".accdr", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".accdt", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".accdw", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".accft", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".accvt", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".acx", "application/internet-property-stream");
							SPUtility.mimeTypesIndex.Add(".addin", "text/xml");
							SPUtility.mimeTypesIndex.Add(".ade", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".adp", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".ai", "application/postscript");
							SPUtility.mimeTypesIndex.Add(".aif", "audio/x-aiff");
							SPUtility.mimeTypesIndex.Add(".aifc", "audio/x-aiff");
							SPUtility.mimeTypesIndex.Add(".aiff", "audio/x-aiff");
							SPUtility.mimeTypesIndex.Add(".application", "application/x-ms-application");
							SPUtility.mimeTypesIndex.Add(".asa", "application/xml");
							SPUtility.mimeTypesIndex.Add(".asax", "application/xml");
							SPUtility.mimeTypesIndex.Add(".ascx", "application/xml");
							SPUtility.mimeTypesIndex.Add(".asf", "video/x-ms-asf");
							SPUtility.mimeTypesIndex.Add(".ashx", "application/xml");
							SPUtility.mimeTypesIndex.Add(".asm", "text/plain");
							SPUtility.mimeTypesIndex.Add(".asmx", "application/xml");
							SPUtility.mimeTypesIndex.Add(".aspx", "application/xml");
							SPUtility.mimeTypesIndex.Add(".asr", "video/x-ms-asf");
							SPUtility.mimeTypesIndex.Add(".asx", "video/x-ms-asf");
							SPUtility.mimeTypesIndex.Add(".au", "audio/basic");
							SPUtility.mimeTypesIndex.Add(".avi", "video/x-msvideo");
							SPUtility.mimeTypesIndex.Add(".axs", "application/olescript");
							SPUtility.mimeTypesIndex.Add(".bas", "text/plain");
							SPUtility.mimeTypesIndex.Add(".bcpio", "application/x-bcpio");
							SPUtility.mimeTypesIndex.Add(".bin", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".bmp", "image/bmp");
							SPUtility.mimeTypesIndex.Add(".c", "text/plain");
							SPUtility.mimeTypesIndex.Add(".cat", "application/vnd.ms-pkiseccat");
							SPUtility.mimeTypesIndex.Add(".cc", "text/plain");
							SPUtility.mimeTypesIndex.Add(".cd", "text/plain");
							SPUtility.mimeTypesIndex.Add(".cdf", "application/x-cdf");
							SPUtility.mimeTypesIndex.Add(".cer", "application/x-x509-ca-cert");
							SPUtility.mimeTypesIndex.Add(".class", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".clp", "application/x-msclip");
							SPUtility.mimeTypesIndex.Add(".cmx", "image/x-cmx");
							SPUtility.mimeTypesIndex.Add(".cod", "image/cis-cod");
							SPUtility.mimeTypesIndex.Add(".config", "application/xml");
							SPUtility.mimeTypesIndex.Add(".contact", "text/x-ms-contact");
							SPUtility.mimeTypesIndex.Add(".coverage", "application/xml");
							SPUtility.mimeTypesIndex.Add(".cpio", "application/x-cpio");
							SPUtility.mimeTypesIndex.Add(".cpp", "text/plain");
							SPUtility.mimeTypesIndex.Add(".crd", "application/x-mscardfile");
							SPUtility.mimeTypesIndex.Add(".crl", "application/pkix-crl");
							SPUtility.mimeTypesIndex.Add(".crt", "application/x-x509-ca-cert");
							SPUtility.mimeTypesIndex.Add(".cs", "text/plain");
							SPUtility.mimeTypesIndex.Add(".csdproj", "text/plain");
							SPUtility.mimeTypesIndex.Add(".csh", "application/x-csh");
							SPUtility.mimeTypesIndex.Add(".csproj", "text/plain");
							SPUtility.mimeTypesIndex.Add(".css", "text/css");
							SPUtility.mimeTypesIndex.Add(".csv", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".cur", "text/plain");
							SPUtility.mimeTypesIndex.Add(".cxx", "text/plain");
							SPUtility.mimeTypesIndex.Add(".datasource", "application/xml");
							SPUtility.mimeTypesIndex.Add(".dcr", "application/x-director");
							SPUtility.mimeTypesIndex.Add(".def", "text/plain");
							SPUtility.mimeTypesIndex.Add(".der", "application/x-x509-ca-cert");
							SPUtility.mimeTypesIndex.Add(".dib", "image/bmp");
							SPUtility.mimeTypesIndex.Add(".dir", "application/x-director");
							SPUtility.mimeTypesIndex.Add(".dll", "application/x-msdownload");
							SPUtility.mimeTypesIndex.Add(".dms", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".doc", "application/msword");
							SPUtility.mimeTypesIndex.Add(".docm", "application/vnd.ms-word.document.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document");
							SPUtility.mimeTypesIndex.Add(".dot", "application/msword");
							SPUtility.mimeTypesIndex.Add(".dotm", "application/vnd.ms-word.template.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".dotx", "application/vnd.openxmlformats-officedocument.wordprocessingml.template");
							SPUtility.mimeTypesIndex.Add(".dpk", "application/SDPack");
							SPUtility.mimeTypesIndex.Add(".dsp", "text/plain");
							SPUtility.mimeTypesIndex.Add(".dsw", "text/plain");
							SPUtility.mimeTypesIndex.Add(".dtd", "application/xml-dtd");
							SPUtility.mimeTypesIndex.Add(".dtsconfig", "text/xml");
							SPUtility.mimeTypesIndex.Add(".dvi", "application/x-dvi");
							SPUtility.mimeTypesIndex.Add(".dwfx", "model/vnd.dwfx+xps");
							SPUtility.mimeTypesIndex.Add(".dxr", "application/x-director");
							SPUtility.mimeTypesIndex.Add(".edn", "application/vnd.adobe.edn");
							SPUtility.mimeTypesIndex.Add(".eml", "message/rfc822");
							SPUtility.mimeTypesIndex.Add(".eps", "application/postscript");
							SPUtility.mimeTypesIndex.Add(".etd", "application/x-ebx");
							SPUtility.mimeTypesIndex.Add(".etx", "text/x-setext");
							SPUtility.mimeTypesIndex.Add(".evy", "application/envoy");
							SPUtility.mimeTypesIndex.Add(".exe", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".fdf", "application/vnd.fdf");
							SPUtility.mimeTypesIndex.Add(".fif", "application/fractals");
							SPUtility.mimeTypesIndex.Add(".flr", "x-world/x-vrml");
							SPUtility.mimeTypesIndex.Add(".gif", "image/gif");
							SPUtility.mimeTypesIndex.Add(".group", "text/x-ms-group");
							SPUtility.mimeTypesIndex.Add(".grv", "application/vnd.groove-injector");
							SPUtility.mimeTypesIndex.Add(".gtar", "application/x-gtar");
							SPUtility.mimeTypesIndex.Add(".gumproj", "text/gumproj");
							SPUtility.mimeTypesIndex.Add(".gz", "application/x-gzip");
							SPUtility.mimeTypesIndex.Add(".h", "text/plain");
							SPUtility.mimeTypesIndex.Add(".hdf", "application/x-hdf");
							SPUtility.mimeTypesIndex.Add(".hlp", "application/winhlp");
							SPUtility.mimeTypesIndex.Add(".hpp", "text/plain");
							SPUtility.mimeTypesIndex.Add(".hqx", "application/mac-binhex40");
							SPUtility.mimeTypesIndex.Add(".hta", "application/hta");
							SPUtility.mimeTypesIndex.Add(".htc", "text/x-component");
							SPUtility.mimeTypesIndex.Add(".htm", "text/html");
							SPUtility.mimeTypesIndex.Add(".html", "text/html");
							SPUtility.mimeTypesIndex.Add(".htt", "text/webviewhtml");
							SPUtility.mimeTypesIndex.Add(".hxa", "application/xml");
							SPUtility.mimeTypesIndex.Add(".hxc", "application/xml");
							SPUtility.mimeTypesIndex.Add(".hxd", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".hxe", "application/xml");
							SPUtility.mimeTypesIndex.Add(".hxf", "application/xml");
							SPUtility.mimeTypesIndex.Add(".hxh", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".hxi", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".hxk", "application/xml");
							SPUtility.mimeTypesIndex.Add(".hxq", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".hxr", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".hxs", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".hxt", "application/xml");
							SPUtility.mimeTypesIndex.Add(".hxv", "application/xml");
							SPUtility.mimeTypesIndex.Add(".hxw", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".hxx", "text/plain");
							SPUtility.mimeTypesIndex.Add(".i", "text/plain");
							SPUtility.mimeTypesIndex.Add(".ico", "image/x-icon");
							SPUtility.mimeTypesIndex.Add(".ics", "text/calendar");
							SPUtility.mimeTypesIndex.Add(".idl", "text/plain");
							SPUtility.mimeTypesIndex.Add(".ief", "image/ief");
							SPUtility.mimeTypesIndex.Add(".iii", "application/x-iphone");
							SPUtility.mimeTypesIndex.Add(".inc", "text/plain");
							SPUtility.mimeTypesIndex.Add(".infopathxml", "application/ms-infopath.xml");
							SPUtility.mimeTypesIndex.Add(".inl", "text/plain");
							SPUtility.mimeTypesIndex.Add(".ins", "application/x-internet-signup");
							SPUtility.mimeTypesIndex.Add(".ipproj", "text/plain");
							SPUtility.mimeTypesIndex.Add(".iqy", "text/x-ms-iqy");
							SPUtility.mimeTypesIndex.Add(".isp", "application/x-internet-signup");
							SPUtility.mimeTypesIndex.Add(".jfif", "image/pipeg");
							SPUtility.mimeTypesIndex.Add(".jpe", "image/jpeg");
							SPUtility.mimeTypesIndex.Add(".jpeg", "image/jpeg");
							SPUtility.mimeTypesIndex.Add(".jpg", "image/jpeg");
							SPUtility.mimeTypesIndex.Add(".js", "application/x-javascript");
							SPUtility.mimeTypesIndex.Add(".jtx", "application/x-jtx+xps");
							SPUtility.mimeTypesIndex.Add(".latex", "application/x-latex");
							SPUtility.mimeTypesIndex.Add(".lha", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".lsf", "video/x-la-asf");
							SPUtility.mimeTypesIndex.Add(".lst", "text/plain");
							SPUtility.mimeTypesIndex.Add(".lsx", "video/x-la-asf");
							SPUtility.mimeTypesIndex.Add(".lzh", "application/octet-stream");
							SPUtility.mimeTypesIndex.Add(".m13", "application/x-msmediaview");
							SPUtility.mimeTypesIndex.Add(".m14", "application/x-msmediaview");
							SPUtility.mimeTypesIndex.Add(".m1v", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".m2v", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".m3u", "audio/x-mpegurl");
							SPUtility.mimeTypesIndex.Add(".mak", "text/plain");
							SPUtility.mimeTypesIndex.Add(".man", "application/x-troff-man");
							SPUtility.mimeTypesIndex.Add(".map", "text/plain");
							SPUtility.mimeTypesIndex.Add(".master", "application/xml");
							SPUtility.mimeTypesIndex.Add(".mda", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".mdb", "application/x-msaccess");
							SPUtility.mimeTypesIndex.Add(".mde", "application/msaccess");
							SPUtility.mimeTypesIndex.Add(".mdi", "image/vnd.ms-modi");
							SPUtility.mimeTypesIndex.Add(".mdp", "text/plain");
							SPUtility.mimeTypesIndex.Add(".me", "application/x-troff-me");
							SPUtility.mimeTypesIndex.Add(".mfp", "application/x-shockwave-flash");
							SPUtility.mimeTypesIndex.Add(".mht", "message/rfc822");
							SPUtility.mimeTypesIndex.Add(".mhtml", "message/rfc822");
							SPUtility.mimeTypesIndex.Add(".mid", "audio/mid");
							SPUtility.mimeTypesIndex.Add(".midi", "audio/mid");
							SPUtility.mimeTypesIndex.Add(".mk", "text/plain");
							SPUtility.mimeTypesIndex.Add(".mny", "application/x-msmoney");
							SPUtility.mimeTypesIndex.Add(".mod", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".mov", "video/quicktime");
							SPUtility.mimeTypesIndex.Add(".movie", "video/x-sgi-movie");
							SPUtility.mimeTypesIndex.Add(".mp2", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".mp2v", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".mp3", "audio/mpeg");
							SPUtility.mimeTypesIndex.Add(".mpa", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".mpd", "application/vnd.ms-project");
							SPUtility.mimeTypesIndex.Add(".mpe", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".mpeg", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".mpf", "application/vnd.ms-mediapackage");
							SPUtility.mimeTypesIndex.Add(".mpg", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".mpp", "application/vnd.ms-project");
							SPUtility.mimeTypesIndex.Add(".mpt", "application/vnd.ms-project");
							SPUtility.mimeTypesIndex.Add(".mpv2", "video/mpeg");
							SPUtility.mimeTypesIndex.Add(".mpw", "application/vnd.ms-project");
							SPUtility.mimeTypesIndex.Add(".mpx", "application/vnd.ms-project");
							SPUtility.mimeTypesIndex.Add(".ms", "application/x-troff-ms");
							SPUtility.mimeTypesIndex.Add(".mvb", "application/x-msmediaview");
							SPUtility.mimeTypesIndex.Add(".nws", "message/rfc822");
							SPUtility.mimeTypesIndex.Add(".oda", "application/oda");
							SPUtility.mimeTypesIndex.Add(".odc", "text/x-ms-odc");
							SPUtility.mimeTypesIndex.Add(".odh", "text/plain");
							SPUtility.mimeTypesIndex.Add(".odl", "text/plain");
							SPUtility.mimeTypesIndex.Add(".odp", "application/vnd.oasis.opendocument.presentation");
							SPUtility.mimeTypesIndex.Add(".ods", "application/vnd.oasis.opendocument.spreadsheet");
							SPUtility.mimeTypesIndex.Add(".odt", "application/vnd.oasis.opendocument.text");
							SPUtility.mimeTypesIndex.Add(".ols", "application/vnd.ms-publisher");
							SPUtility.mimeTypesIndex.Add(".one", "application/msonenote");
							SPUtility.mimeTypesIndex.Add(".onepkg", "application/msonenote");
							SPUtility.mimeTypesIndex.Add(".orderedtest", "application/xml");
							SPUtility.mimeTypesIndex.Add(".otl", "text/otl");
							SPUtility.mimeTypesIndex.Add(".p10", "application/pkcs10");
							SPUtility.mimeTypesIndex.Add(".p12", "application/x-pkcs12");
							SPUtility.mimeTypesIndex.Add(".p7b", "application/x-pkcs7-certificates");
							SPUtility.mimeTypesIndex.Add(".p7c", "application/x-pkcs7-mime");
							SPUtility.mimeTypesIndex.Add(".p7m", "application/x-pkcs7-mime");
							SPUtility.mimeTypesIndex.Add(".p7r", "application/x-pkcs7-certreqresp");
							SPUtility.mimeTypesIndex.Add(".p7s", "application/x-pkcs7-signature");
							SPUtility.mimeTypesIndex.Add(".pbm", "image/x-portable-bitmap");
							SPUtility.mimeTypesIndex.Add(".pdf", "application/pdf");
							SPUtility.mimeTypesIndex.Add(".pdx", "application/vnd.adobe.pdx");
							SPUtility.mimeTypesIndex.Add(".pfx", "application/x-pkcs12");
							SPUtility.mimeTypesIndex.Add(".pgm", "image/x-portable-graymap");
							SPUtility.mimeTypesIndex.Add(".pko", "application/ynd.ms-pkipko");
							SPUtility.mimeTypesIndex.Add(".pma", "application/x-perfmon");
							SPUtility.mimeTypesIndex.Add(".pmc", "application/x-perfmon");
							SPUtility.mimeTypesIndex.Add(".pml", "application/x-perfmon");
							SPUtility.mimeTypesIndex.Add(".pmr", "application/x-perfmon");
							SPUtility.mimeTypesIndex.Add(".pmw", "application/x-perfmon");
							SPUtility.mimeTypesIndex.Add(".png", "image/png");
							SPUtility.mimeTypesIndex.Add(".pnm", "image/x-portable-anymap");
							SPUtility.mimeTypesIndex.Add(".pot", "application/vnd.ms-powerpoint");
							SPUtility.mimeTypesIndex.Add(".pot,", "application/vnd.ms-powerpoint");
							SPUtility.mimeTypesIndex.Add(".potm", "application/vnd.ms-powerpoint.template.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".potx", "application/vnd.openxmlformats-officedocument.presentationml.template");
							SPUtility.mimeTypesIndex.Add(".ppa", "application/vnd.ms-powerpoint");
							SPUtility.mimeTypesIndex.Add(".ppam", "application/vnd.ms-powerpoint.addin.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".ppm", "image/x-portable-pixmap");
							SPUtility.mimeTypesIndex.Add(".pps", "application/vnd.ms-powerpoint");
							SPUtility.mimeTypesIndex.Add(".ppsm", "application/vnd.ms-powerpoint.slideshow.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".ppsx", "application/vnd.openxmlformats-officedocument.presentationml.slideshow");
							SPUtility.mimeTypesIndex.Add(".ppt", "application/vnd.ms-powerpoint");
							SPUtility.mimeTypesIndex.Add(".pptm", "application/vnd.ms-powerpoint.presentation.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation");
							SPUtility.mimeTypesIndex.Add(".prf", "application/pics-rules");
							SPUtility.mimeTypesIndex.Add(".ps", "application/postscript");
							SPUtility.mimeTypesIndex.Add(".psc1", "application/PowerShell");
							SPUtility.mimeTypesIndex.Add(".pub", "application/x-mspublisher");
							SPUtility.mimeTypesIndex.Add(".pwz", "application/vnd.ms-powerpoint");
							SPUtility.mimeTypesIndex.Add(".qt", "video/quicktime");
							SPUtility.mimeTypesIndex.Add(".ra", "audio/x-pn-realaudio");
							SPUtility.mimeTypesIndex.Add(".ram", "audio/x-pn-realaudio");
							SPUtility.mimeTypesIndex.Add(".ras", "image/x-cmu-raster");
							SPUtility.mimeTypesIndex.Add(".rat", "application/rat-file");
							SPUtility.mimeTypesIndex.Add(".rc", "text/plain");
							SPUtility.mimeTypesIndex.Add(".rc2", "text/plain");
							SPUtility.mimeTypesIndex.Add(".rct", "text/plain");
							SPUtility.mimeTypesIndex.Add(".rdlc", "application/xml");
							SPUtility.mimeTypesIndex.Add(".resx", "application/xml");
							SPUtility.mimeTypesIndex.Add(".rgb", "image/x-rgb");
							SPUtility.mimeTypesIndex.Add(".rgs", "text/plain");
							SPUtility.mimeTypesIndex.Add(".rmf", "application/vnd.adobe.rmf");
							SPUtility.mimeTypesIndex.Add(".rmi", "audio/mid");
							SPUtility.mimeTypesIndex.Add(".roff", "application/x-troff");
							SPUtility.mimeTypesIndex.Add(".rpt", "application/x-rpt");
							SPUtility.mimeTypesIndex.Add(".rqy", "text/x-ms-rqy");
							SPUtility.mimeTypesIndex.Add(".rtf", "application/rtf");
							SPUtility.mimeTypesIndex.Add(".rtx", "text/richtext");
							SPUtility.mimeTypesIndex.Add(".s", "text/plain");
							SPUtility.mimeTypesIndex.Add(".scd", "application/x-msschedule");
							SPUtility.mimeTypesIndex.Add(".sct", "text/scriptlet");
							SPUtility.mimeTypesIndex.Add(".setpay", "application/set-payment-initiation");
							SPUtility.mimeTypesIndex.Add(".setreg", "application/set-registration-initiation");
							SPUtility.mimeTypesIndex.Add(".settings", "application/xml");
							SPUtility.mimeTypesIndex.Add(".sh", "application/x-sh");
							SPUtility.mimeTypesIndex.Add(".shar", "application/x-shar");
							SPUtility.mimeTypesIndex.Add(".sit", "application/x-stuffit");
							SPUtility.mimeTypesIndex.Add(".sitemap", "application/xml");
							SPUtility.mimeTypesIndex.Add(".skin", "application/xml");
							SPUtility.mimeTypesIndex.Add(".sldm", "application/vnd.ms-powerpoint.slide.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".sldx", "application/vnd.openxmlformats-officedocument.presentationml.slide");
							SPUtility.mimeTypesIndex.Add(".slk", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".sln", "text/plain");
							SPUtility.mimeTypesIndex.Add(".slupkg-ms", "application/x-ms-license");
							SPUtility.mimeTypesIndex.Add(".snd", "audio/basic");
							SPUtility.mimeTypesIndex.Add(".snippet", "application/xml");
							SPUtility.mimeTypesIndex.Add(".sol", "text/plain");
							SPUtility.mimeTypesIndex.Add(".sor", "text/plain");
							SPUtility.mimeTypesIndex.Add(".spc", "application/x-pkcs7-certificates");
							SPUtility.mimeTypesIndex.Add(".spl", "application/futuresplash");
							SPUtility.mimeTypesIndex.Add(".src", "application/x-wais-source");
							SPUtility.mimeTypesIndex.Add(".srf", "text/plain");
							SPUtility.mimeTypesIndex.Add(".ssisdeploymentmanifest", "text/xml");
							SPUtility.mimeTypesIndex.Add(".sst", "application/vnd.ms-pkicertstore");
							SPUtility.mimeTypesIndex.Add(".stl", "application/vnd.ms-pkistl");
							SPUtility.mimeTypesIndex.Add(".stm", "text/html");
							SPUtility.mimeTypesIndex.Add(".sv4cpio", "application/x-sv4cpio");
							SPUtility.mimeTypesIndex.Add(".sv4crc", "application/x-sv4crc");
							SPUtility.mimeTypesIndex.Add(".svc", "application/xml");
							SPUtility.mimeTypesIndex.Add(".swf", "application/x-shockwave-flash");
							SPUtility.mimeTypesIndex.Add(".t", "application/x-troff");
							SPUtility.mimeTypesIndex.Add(".tar", "application/x-tar");
							SPUtility.mimeTypesIndex.Add(".tcl", "application/x-tcl");
							SPUtility.mimeTypesIndex.Add(".testrunconfig", "application/xml");
							SPUtility.mimeTypesIndex.Add(".tex", "application/x-tex");
							SPUtility.mimeTypesIndex.Add(".texi", "application/x-texinfo");
							SPUtility.mimeTypesIndex.Add(".texinfo", "application/x-texinfo");
							SPUtility.mimeTypesIndex.Add(".tgz", "application/x-compressed");
							SPUtility.mimeTypesIndex.Add(".thmx", "application/vnd.ms-officetheme");
							SPUtility.mimeTypesIndex.Add(".tif", "image/tiff");
							SPUtility.mimeTypesIndex.Add(".tiff", "image/tiff");
							SPUtility.mimeTypesIndex.Add(".tlh", "text/plain");
							SPUtility.mimeTypesIndex.Add(".tli", "text/plain");
							SPUtility.mimeTypesIndex.Add(".tr", "application/x-troff");
							SPUtility.mimeTypesIndex.Add(".trm", "application/x-msterminal");
							SPUtility.mimeTypesIndex.Add(".trx", "application/xml");
							SPUtility.mimeTypesIndex.Add(".tsv", "text/tab-separated-values");
							SPUtility.mimeTypesIndex.Add(".txt", "text/plain");
							SPUtility.mimeTypesIndex.Add(".uls", "text/iuls");
							SPUtility.mimeTypesIndex.Add(".user", "text/plain");
							SPUtility.mimeTypesIndex.Add(".ustar", "application/x-ustar");
							SPUtility.mimeTypesIndex.Add(".vb", "text/plain");
							SPUtility.mimeTypesIndex.Add(".vbdproj", "text/plain");
							SPUtility.mimeTypesIndex.Add(".vbproj", "text/plain");
							SPUtility.mimeTypesIndex.Add(".vcf", "text/x-vcard");
							SPUtility.mimeTypesIndex.Add(".vcg", "application/vnd.groove-vcard");
							SPUtility.mimeTypesIndex.Add(".vcproj", "Application/xml");
							SPUtility.mimeTypesIndex.Add(".vddproj", "text/plain");
							SPUtility.mimeTypesIndex.Add(".vdp", "text/plain");
							SPUtility.mimeTypesIndex.Add(".vdproj", "text/plain");
							SPUtility.mimeTypesIndex.Add(".vdw", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vdx", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vsdx", "application/vnd.ms-visio.drawing");
							SPUtility.mimeTypesIndex.Add(".vsdm", "application/vnd.ms-visio.drawing.macroEnabled");
							SPUtility.mimeTypesIndex.Add(".vssx", "application/vnd.ms-visio.stencil");
							SPUtility.mimeTypesIndex.Add(".vssm", "application/vnd.ms-visio.stencil.macroEnabled");
							SPUtility.mimeTypesIndex.Add(".vstx", "application/vnd.ms-visio.template");
							SPUtility.mimeTypesIndex.Add(".vstm", "application/vnd.ms-visio.template.macroEnabled");
							SPUtility.mimeTypesIndex.Add(".vrml", "x-world/x-vrml");
							SPUtility.mimeTypesIndex.Add(".vscontent", "application/xml");
							SPUtility.mimeTypesIndex.Add(".vsd", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vsi", "application/ms-vsi");
							SPUtility.mimeTypesIndex.Add(".vsl", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vsmdi", "application/xml");
							SPUtility.mimeTypesIndex.Add(".vsp", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vspscc", "text/plain");
							SPUtility.mimeTypesIndex.Add(".vss", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vsscc", "text/plain");
							SPUtility.mimeTypesIndex.Add(".vssettings", "text/xml");
							SPUtility.mimeTypesIndex.Add(".vssscc", "text/plain");
							SPUtility.mimeTypesIndex.Add(".vst", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vstemplate", "text/xml");
							SPUtility.mimeTypesIndex.Add(".vsto", "application/x-ms-vsto");
							SPUtility.mimeTypesIndex.Add(".vsu", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vsw", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vsx", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vtx", "application/vnd.visio");
							SPUtility.mimeTypesIndex.Add(".vtt", "text/vtt");
							SPUtility.mimeTypesIndex.Add(".wav", "audio/x-wav");
							SPUtility.mimeTypesIndex.Add(".wax", "audio/x-ms-wax");
							SPUtility.mimeTypesIndex.Add(".wbk", "application/msword");
							SPUtility.mimeTypesIndex.Add(".wcm", "application/vnd.ms-works");
							SPUtility.mimeTypesIndex.Add(".wdb", "application/vnd.ms-works");
							SPUtility.mimeTypesIndex.Add(".wdp", "image/vnd.ms-photo");
							SPUtility.mimeTypesIndex.Add(".wiq", "application/xml");
							SPUtility.mimeTypesIndex.Add(".wiz", "application/msword");
							SPUtility.mimeTypesIndex.Add(".wks", "application/vnd.ms-works");
							SPUtility.mimeTypesIndex.Add(".wm", "video/x-ms-wm");
							SPUtility.mimeTypesIndex.Add(".wma", "audio/x-ms-wma");
							SPUtility.mimeTypesIndex.Add(".wmd", "application/x-ms-wmd");
							SPUtility.mimeTypesIndex.Add(".wmf", "application/x-msmetafile");
							SPUtility.mimeTypesIndex.Add(".wmv", "video/x-ms-wmv");
							SPUtility.mimeTypesIndex.Add(".wmx", "video/x-ms-wmx");
							SPUtility.mimeTypesIndex.Add(".wmz", "application/x-ms-wmz");
							SPUtility.mimeTypesIndex.Add(".wpl", "application/vnd.ms-wpl");
							SPUtility.mimeTypesIndex.Add(".wps", "application/vnd.ms-works");
							SPUtility.mimeTypesIndex.Add(".wri", "application/x-mswrite");
							SPUtility.mimeTypesIndex.Add(".wrl", "x-world/x-vrml");
							SPUtility.mimeTypesIndex.Add(".wrz", "x-world/x-vrml");
							SPUtility.mimeTypesIndex.Add(".wsc", "text/scriptlet");
							SPUtility.mimeTypesIndex.Add(".wsdl", "application/xml");
							SPUtility.mimeTypesIndex.Add(".wvx", "video/x-ms-wvx");
							SPUtility.mimeTypesIndex.Add(".xaf", "x-world/x-vrml");
							SPUtility.mimeTypesIndex.Add(".xaml", "application/xaml+xml");
							SPUtility.mimeTypesIndex.Add(".xbap", "application/x-ms-xbap");
							SPUtility.mimeTypesIndex.Add(".xbm", "image/x-xbitmap");
							SPUtility.mimeTypesIndex.Add(".xdp", "application/vnd.adobe.xdp+xml");
							SPUtility.mimeTypesIndex.Add(".xdr", "application/xml");
							SPUtility.mimeTypesIndex.Add(".xfdf", "application/vnd.adobe.xfdf");
							SPUtility.mimeTypesIndex.Add(".xla", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".xlam", "application/vnd.ms-excel.addin.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".xlc", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".xld", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".xlk", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".xll", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".xlm", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".xls", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".xlsb", "application/vnd.ms-excel.sheet.binary.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".xlsm", "application/vnd.ms-excel.sheet.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
							SPUtility.mimeTypesIndex.Add(".xlt", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".xltm", "application/vnd.ms-excel.template.macroEnabled.12");
							SPUtility.mimeTypesIndex.Add(".xltx", "application/vnd.openxmlformats-officedocument.spreadsheetml.template");
							SPUtility.mimeTypesIndex.Add(".xlw", "application/vnd.ms-excel");
							SPUtility.mimeTypesIndex.Add(".xml", "text/xml");
							SPUtility.mimeTypesIndex.Add(".xmta", "application/xml");
							SPUtility.mimeTypesIndex.Add(".xof", "x-world/x-vrml");
							SPUtility.mimeTypesIndex.Add(".xoml", "text/plain");
							SPUtility.mimeTypesIndex.Add(".xpm", "image/x-xpixmap");
							SPUtility.mimeTypesIndex.Add(".xps", "application/vnd.ms-xpsdocument");
							SPUtility.mimeTypesIndex.Add(".xrm-ms", "text/xml");
							SPUtility.mimeTypesIndex.Add(".xsc", "application/xml");
							SPUtility.mimeTypesIndex.Add(".xsd", "application/xml");
							SPUtility.mimeTypesIndex.Add(".xsl", "text/xml");
							SPUtility.mimeTypesIndex.Add(".xslt", "application/xml");
							SPUtility.mimeTypesIndex.Add(".xss", "application/xml");
							SPUtility.mimeTypesIndex.Add(".xwd", "image/x-xwindowdump");
							SPUtility.mimeTypesIndex.Add(".z", "application/x-compress");
							SPUtility.mimeTypesIndex.Add(".zip", "application/zip");
						}
					}
				}
				return SPUtility.mimeTypesIndex;
			}
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x001A63E0 File Offset: 0x001A45E0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void ChangeAccountPassword(SPWeb web, string loginName, string oldPassword, string newPassword)
		{
			if (string.IsNullOrEmpty(loginName))
			{
				throw new ArgumentNullException("loginName");
			}
			if (web == null || web.Request == null || web.Site == null || web.Site.WebApplication == null || web.Site.WebApplication.Farm == null || web.Site.WebApplication.Farm.Services == null || web.SiteUsers == null)
			{
				throw new ArgumentNullException("web");
			}
			SPWebService value = web.Site.WebApplication.Farm.Services.GetValue<SPWebService>();
			if (!web.IsADAccountCreationMode)
			{
				throw new NotSupportedException();
			}
			string[] array = loginName.Split(new char[] { '\\' });
			if (array.Length == 2 && !SPUtility.StsCompareStrings(array[0], value.ActiveDirectoryDomain))
			{
				throw new SPException(string.Format("{0} is not a valid user in the {1} domain.", loginName, value.ActiveDirectoryDomain));
			}
			if (web.SiteUsers[loginName].LoginName != null)
			{
				web.Request.ChangeAccountPassword(value.ActiveDirectoryDomain, value.ActiveDirectoryOrganizationalUnit, web.Url, loginName, oldPassword, newPassword);
			}
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x001A6508 File Offset: 0x001A4708
		public static string MapWebURLToVirtualServerURL(SPWeb web, string url)
		{
			if (web == null || web.Site == null || web.Site.Url == null)
			{
				throw new ArgumentNullException("web");
			}
			string url2 = web.Url;
			if (!url.StartsWith(web.Url))
			{
				return url;
			}
			string text = web.Site.ServerRelativeUrl;
			if (text == "/")
			{
				text = string.Empty;
			}
			int num = web.Site.Url.Length - text.Length;
			string text2 = url2.Substring(num, url2.Length - num);
			if (text2.Length > 0)
			{
				url = url.Remove(num, text2.Length);
			}
			return url;
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x001A65B0 File Offset: 0x001A47B0
		public static string GetFullUrl(SPSite Site, string WebUrl)
		{
			string text = string.Empty;
			if (Site == null)
			{
				throw new ArgumentNullException("Site");
			}
			if ((SPUtility.StsCompareStrings(Site.Protocol, "http:") && Site.Port != 80) || (SPUtility.StsCompareStrings(Site.Protocol, "https:") && Site.Port != 443))
			{
				text = ":" + Site.Port;
			}
			if (WebUrl == "/")
			{
				return Site.Protocol + "//" + Site.HostName + text;
			}
			return string.Concat(new string[] { Site.Protocol, "//", Site.HostName, text, WebUrl });
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x001A6676 File Offset: 0x001A4876
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string GetAllAuthenticatedUsers(SPWeb web)
		{
			if (web == null || web.Request == null)
			{
				return string.Empty;
			}
			return web.Request.GetAllAuthenticatedUsersString();
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x001A6694 File Offset: 0x001A4894
		public static string GregorianISOToIntlISODate(SPWeb web, string strISODate, int iCalType)
		{
			if (web == null || web.Request == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.Request.GregorianISOToIntlISODate(web.Url, strISODate, iCalType);
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x001A66C0 File Offset: 0x001A48C0
		public static bool IsRightToLeft(SPWeb web, uint lcid)
		{
			int num = 0;
			if (web == null || web.Request == null)
			{
				throw new ArgumentNullException("web");
			}
			web.Request.GetLanguageAttributes(lcid, out num);
			return (num & 2) != 0;
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x001A66FC File Offset: 0x001A48FC
		public static bool TryGetLanguageAndRegionSettingsEditorUrl(SPUser user, SPWeb web, string source, out Uri editorUri)
		{
			editorUri = null;
			if (web == null)
			{
				ULS.SendTraceTag(2372803U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UserProfileGlobal.GetUserSettingsProviderEditorUri failed because the supplied web was null.");
				return false;
			}
			SPUserSettingsProvider userSettingsProvider = web.Site.WebApplication.UserSettingsProvider;
			string text = string.Empty;
			Uri uri = null;
			if (Uri.TryCreate(source, UriKind.RelativeOrAbsolute, out uri) && !uri.IsAbsoluteUri)
			{
				string text2 = web.Site.MakeFullUrl(source);
				if (!Uri.TryCreate(text2, UriKind.Absolute, out uri))
				{
					ULS.SendTraceTag(2372804U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "UserProfileGlobal.GetUserSettingsProviderEditorUri: Could not create absolute URI from source {0}.", new object[] { source }));
				}
			}
			if (user != null && SPUtility.ContextCompatibilityLevel >= 15 && userSettingsProvider != null && userSettingsProvider.IsValid())
			{
				object providerContext = userSettingsProvider.GetProviderContext(user);
				text = userSettingsProvider.GetUserSettingsEditorUri(providerContext, user, uri);
				if (userSettingsProvider.ProviderIdentifier.Equals(new Guid("234bf0ed-70db-4158-a332-4dfd683b4148")))
				{
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Section", "LanguageAndRegion");
				}
			}
			else
			{
				text = SPUtility.ConcatUrls(web.ServerRelativeUrl, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "regionalsetng.aspx?type=user"));
				if (uri != null)
				{
					text = text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(uri.ToString());
				}
			}
			if (!Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out editorUri))
			{
				ULS.SendTraceTag(2372805U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "UserProfileGlobal.GetUserSettingsProviderEditorUri: Failed to create result Uri from string {0}.", new object[] { text }));
				return false;
			}
			return true;
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x001A686C File Offset: 0x001A4A6C
		public static bool IsEastAsia(SPWeb web, uint lcid)
		{
			int num = 0;
			if (web == null || web.Request == null)
			{
				throw new ArgumentNullException("web");
			}
			web.Request.GetLanguageAttributes(lcid, out num);
			return (num & 4) != 0;
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x001A68A8 File Offset: 0x001A4AA8
		public static bool SupportNewGB18030Collation(SPWeb web)
		{
			int num = 0;
			try
			{
				if (SPUtility.IsGB18030CollationSupportedBySQL(web))
				{
					SPContentDatabase contentDatabase = web.Site.ContentDatabase;
					string text = "SupportForNewGBCollation";
					string databaseInformation = contentDatabase.GetDatabaseInformation(text);
					if (!string.IsNullOrEmpty(databaseInformation))
					{
						int.TryParse(databaseInformation, out num);
					}
				}
				else
				{
					ULS.SendTraceTag(538059277U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Current database does not have GB18030-2022 Collation Chinese_Simplified_Pinyin_160_CI_AI_SC_UTF8");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(538301787U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to parse SupportForNewGBCollation value:\n{0}", new object[] { ex.StackTrace });
			}
			return num == 1;
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x001A6948 File Offset: 0x001A4B48
		public static bool IsGB18030CollationSupportedBySQL(SPWeb web)
		{
			try
			{
				string text = "SELECT TOP 1 1 FROM sys.fn_helpcollations() WHERE name = N'Chinese_Simplified_Pinyin_160_CI_AI_SC_UTF8'";
				using (SqlDataReader sqlDataReader = web.Site.SqlSession.ExecuteReader(new SqlCommand(text)))
				{
					return sqlDataReader.HasRows;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(507363728U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to check GB18030-2022 support in web {0},\n{1}", new object[] { web.Url, ex.StackTrace });
			}
			return false;
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x001A69DC File Offset: 0x001A4BDC
		internal static string FormatDateTime(SPDateFormat dtfmt, DateTime dt, SPWeb web, string szValue)
		{
			string text = string.Empty;
			try
			{
				SPRegionalSettings spregionalSettings;
				if (web.CurrentUser != null && web.CurrentUser.RegionalSettings != null)
				{
					spregionalSettings = web.CurrentUser.RegionalSettings;
				}
				else
				{
					spregionalSettings = web.RegionalSettings;
				}
				if (dtfmt == SPDateFormat.ISO8601)
				{
					text = SPUtility.CreateISO8601DateTimeFromSystemDateTime(spregionalSettings.TimeZone.LocalTimeToUTC(dt));
				}
				else if (spregionalSettings.CalendarType == 8 && dt == DateTime.MinValue)
				{
					if (!string.IsNullOrEmpty(szValue))
					{
						string[] array = szValue.Split(new char[] { ' ' });
						if (array.Length >= 6)
						{
							switch (dtfmt)
							{
							case SPDateFormat.DateOnly:
								text = string.Concat(new string[]
								{
									array[1],
									" ",
									array[2],
									" ",
									array[3]
								});
								break;
							case SPDateFormat.TimeOnly:
								text = array[4] + " " + array[5];
								break;
							case SPDateFormat.MonthDayOnly:
								text = array[2] + " " + array[1];
								break;
							case SPDateFormat.MonthYearOnly:
								text = array[2] + " " + array[3];
								break;
							}
						}
					}
				}
				else
				{
					text = SPUtility.FormatDate(web, dt, dtfmt, false).Trim();
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1070291U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to render a date value({0}):\n{1}", new object[] { dt, ex.StackTrace });
			}
			return text;
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x001A6B78 File Offset: 0x001A4D78
		[ClientCallable(Name = "FormatDateTime", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		internal static string FormatDateTime_Client(SPWeb web, DateTime datetime, SPDateFormat format)
		{
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			bool flag = datetime.Kind == DateTimeKind.Utc;
			return SPUtility.FormatDate(web, datetime, format, flag);
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x001A6BAC File Offset: 0x001A4DAC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		public static bool IsUserLicensedForEntityInContext(string licensableEntity)
		{
			if (string.IsNullOrEmpty(licensableEntity))
			{
				throw SPUtility.GetStandardArgumentNullException("licensableEntity");
			}
			SPWebApplication context = SPWebApplication.Context;
			if (context == null)
			{
				throw new InvalidOperationException();
			}
			return context.IsUserLicensedForEntity(licensableEntity);
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x001A6BEC File Offset: 0x001A4DEC
		public static bool IsFarmServerHost(string host)
		{
			foreach (SPServer spserver in SPFarm.Local.Servers)
			{
				if (!string.IsNullOrEmpty(spserver.Address))
				{
					if (string.Equals(host, spserver.Address, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					try
					{
						IPHostEntry hostEntry = Dns.GetHostEntry(spserver.Address);
						if (string.Equals(host, hostEntry.HostName, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
					catch
					{
					}
				}
			}
			return false;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x001A6C8C File Offset: 0x001A4E8C
		internal static string FormatDate(SPWeb web, DateTime date, SPDateFormat fmt, bool toWebLocalTime)
		{
			SPContext context = SPContext.GetContext(web);
			return SPUtility.FormatDate(web, date, (SPCalendarType)context.RegionalSettings.CalendarType, fmt, toWebLocalTime);
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x001A6CB4 File Offset: 0x001A4EB4
		public static string FormatDate(SPWeb web, DateTime date, SPDateFormat fmt)
		{
			return SPUtility.FormatDate(web, date, fmt, true);
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x001A6CC0 File Offset: 0x001A4EC0
		internal static string FormatDate(SPWeb web, DateTime date, SPCalendarType calendarType, SPDateFormat fmt, bool toWebLocalTime)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (fmt == SPDateFormat.MonthDayOnly || fmt == SPDateFormat.LongDate || fmt == SPDateFormat.UnknownFormat)
			{
				SPContext context = SPContext.GetContext(web);
				return SPUtility.FormatDate(context, date, calendarType, fmt, toWebLocalTime);
			}
			return web.Request.FormatDateAsStringCore(web.Url, date, (short)calendarType, (int)fmt, toWebLocalTime);
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x001A6D14 File Offset: 0x001A4F14
		private static string FormatDate(SPContext context, DateTime date, SPCalendarType calendarType, SPDateFormat fmt, bool toWebLocalTime)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (toWebLocalTime)
			{
				date = context.RegionalSettings.TimeZone.UTCToLocalTime(date);
			}
			SimpleDate simpleDate = new SimpleDate(date.Year, date.Month, date.Day);
			if (SPCalendarType.Gregorian != calendarType)
			{
				int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
				SPIntlCal.JulianDayToLocal(calendarType, num, ref simpleDate);
			}
			if (fmt == SPDateFormat.MonthDayOnly)
			{
				if (context.Web != null && (context.Web.WebTemplateId == 9 || context.Web.Features.GetFeature(SPUtility.BlogFeatureId) != null))
				{
					context.RegionalSettings.DateOptions.MonthDayPattern = ((context.Web.UIVersion == 4) ? "MMMM dd" : "MMM dd");
				}
				return context.RegionalSettings.DateOptions.GetMonthDayDateString(simpleDate);
			}
			return context.RegionalSettings.DateOptions.GetDowLongDateString(simpleDate);
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x001A6DFC File Offset: 0x001A4FFC
		public static DateTime ParseDate(SPWeb web, string stDateTime, SPDateFormat format, bool bToUTC)
		{
			SPContext context = SPContext.GetContext(web);
			return SPUtility.ParseDate(web, context.RegionalSettings.DateOptions, stDateTime, format, bToUTC);
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x001A6E24 File Offset: 0x001A5024
		internal static DateTime ParseDate(SPWeb web, DateOptions spDateOptions, string stDateTime, SPDateFormat format, bool bToUTC)
		{
			DateTime dateTime = DateTime.MaxValue;
			string text = "";
			SPContext context = SPContext.GetContext(web);
			switch (format)
			{
			case SPDateFormat.DateTime:
			case SPDateFormat.DateOnly:
			{
				string text2;
				string text3;
				if (format == SPDateFormat.DateTime)
				{
					bool time = context.RegionalSettings.Time24;
					string timeSeparator = context.RegionalSettings.TimeSeparator;
					text = (time ? spDateOptions.TimePattern24Hour : spDateOptions.TimePattern12Hour);
					int num;
					if (text[0] == 't')
					{
						if (stDateTime.IndexOf(spDateOptions.AMDesignator, StringComparison.Ordinal) >= 0)
						{
							num = stDateTime.IndexOf(spDateOptions.AMDesignator, StringComparison.Ordinal);
						}
						else
						{
							if (stDateTime.IndexOf(spDateOptions.PMDesignator, StringComparison.Ordinal) < 0)
							{
								return DateTime.MaxValue;
							}
							num = stDateTime.IndexOf(spDateOptions.PMDesignator, StringComparison.Ordinal);
						}
						while (stDateTime[num--] != ' ')
						{
						}
					}
					else if ((num = stDateTime.IndexOf(timeSeparator, StringComparison.Ordinal)) >= 0)
					{
						while (stDateTime[num--] != ' ')
						{
						}
					}
					text2 = stDateTime.Substring(0, num + 1);
					text3 = stDateTime.Substring(num + 2, stDateTime.Length - num - 2);
				}
				else
				{
					text2 = stDateTime;
					text3 = "";
				}
				SimpleDate simpleDate;
				if (spDateOptions.ParseShortDate(text2, out simpleDate) && SPIntlCal.IsLocalDateValid(spDateOptions.CalendarType, ref simpleDate, (int)context.RegionalSettings.AdjustHijriDays))
				{
					if (spDateOptions.CalendarType != SPCalendarType.Gregorian)
					{
						int num2 = SPIntlCal.LocalToJulianDay(spDateOptions.CalendarType, ref simpleDate, (int)context.RegionalSettings.AdjustHijriDays);
						SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num2, ref simpleDate);
					}
					dateTime = new DateTime(simpleDate.Year, simpleDate.Month, simpleDate.Day);
					if (format == SPDateFormat.DateTime)
					{
						spDateOptions.ParseTime(text3, text, ref dateTime);
					}
				}
				break;
			}
			case SPDateFormat.TimeOnly:
				text = (context.RegionalSettings.Time24 ? spDateOptions.TimePattern24Hour : spDateOptions.TimePattern12Hour);
				spDateOptions.ParseTime(stDateTime, text, ref dateTime);
				break;
			case SPDateFormat.ISO8601:
				dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(stDateTime, true);
				break;
			case SPDateFormat.MonthDayOnly:
			{
				SimpleDate simpleDate;
				if (spDateOptions.ParseMonthDayDate(stDateTime, out simpleDate) && SPIntlCal.IsLocalDateValid(spDateOptions.CalendarType, ref simpleDate, (int)context.RegionalSettings.AdjustHijriDays))
				{
					if (spDateOptions.CalendarType != SPCalendarType.Gregorian)
					{
						int num3 = SPIntlCal.LocalToJulianDay(spDateOptions.CalendarType, ref simpleDate, (int)context.RegionalSettings.AdjustHijriDays);
						SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num3, ref simpleDate);
					}
					dateTime = new DateTime(simpleDate.Year, simpleDate.Month, simpleDate.Day);
				}
				break;
			}
			case SPDateFormat.UnknownFormat:
				spDateOptions.ParseDateTimeWithDotNet(stDateTime, out dateTime);
				break;
			}
			if (dateTime == DateTime.MaxValue)
			{
				DateTime minValue = DateTime.MinValue;
				DateTime maxValue = DateTime.MaxValue;
				SPSharedDateUtils.ComputeMinMaxDateTime(ref minValue, ref maxValue, spDateOptions.CalendarType);
				string text4 = SPSharedDateUtils.ComputeDateRangeString(spDateOptions, minValue);
				string text5 = SPSharedDateUtils.ComputeDateRangeString(spDateOptions, maxValue);
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentCulture, "ErrorMessageValidatorRange", new object[0]), new object[] { text4, text5 }));
			}
			if (bToUTC)
			{
				dateTime = context.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
			}
			return dateTime;
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x001A7144 File Offset: 0x001A5344
		internal static DateTime ComputeUniqueFieldDateTime(SPList list, SPField fld, SPItem item, SPControlMode mode, SPRegionalSettings settings)
		{
			if (mode != SPControlMode.Display && list != null && list.BaseTemplate == SPListTemplateType.Posts && fld != null && fld.InternalName.Equals("PublishedDate"))
			{
				bool flag = false;
				if (mode != SPControlMode.New)
				{
					SPListItem splistItem = item as SPListItem;
					if (splistItem != null)
					{
						flag = splistItem.HasPublishedVersion;
					}
				}
				if (!flag)
				{
					return DateTime.UtcNow;
				}
			}
			if (mode == SPControlMode.New)
			{
				if (list != null && list.BaseTemplate == SPListTemplateType.CallTrack && fld != null && fld.InternalName.Equals("CallTime"))
				{
					DateTime utcNow = DateTime.UtcNow;
					return new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute - utcNow.Minute % 5, 0);
				}
				if (list != null && list.BaseTemplate == SPListTemplateType.Circulation && fld != null && fld.InternalName.Equals("DueDate"))
				{
					DateTime now = DateTime.Now;
					DateTime dateTime = new DateTime(now.Year, now.Month, now.Day, (int)(settings.WorkDayEndHour / 60), 0, 0);
					dateTime = dateTime.AddDays(7.0);
					SPTimeZone timeZone = settings.TimeZone;
					return timeZone.LocalTimeToUTC(dateTime);
				}
			}
			return DateTime.MinValue;
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x001A7280 File Offset: 0x001A5480
		public static DateTime ParseDate(SPWeb web, string stDate, string stTime, bool bToUTC)
		{
			DateTime dateTime = DateTime.MaxValue;
			SPContext context = SPContext.GetContext(web);
			if (!string.IsNullOrEmpty(stDate))
			{
				dateTime = SPUtility.ParseDate(web, stDate, SPDateFormat.DateOnly, false);
			}
			if (!string.IsNullOrEmpty(stTime))
			{
				DateOptions dateOptions = new DateOptions(context.RegionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)context.RegionalSettings.CalendarType, null, null, context.RegionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), null, null);
				dateOptions.ParseTime(stTime, dateOptions.TimePattern24Hour, ref dateTime);
			}
			if (bToUTC && dateTime != DateTime.MaxValue)
			{
				dateTime = context.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
			}
			return dateTime;
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x001A7330 File Offset: 0x001A5530
		public static string GetExampleDateFormat(SPWeb web, string stYearLabel, string stMonthLabel, string stDayLabel)
		{
			SPContext context = SPContext.GetContext(web);
			string dateSeparator = context.RegionalSettings.DateSeparator;
			SPCalendarOrderType dateFormat = (SPCalendarOrderType)context.RegionalSettings.DateFormat;
			string text = "";
			switch (dateFormat)
			{
			case SPCalendarOrderType.MDY:
				text = string.Concat(new string[] { stMonthLabel, dateSeparator, stDayLabel, dateSeparator, stYearLabel });
				break;
			case SPCalendarOrderType.DMY:
				text = string.Concat(new string[] { stDayLabel, dateSeparator, stMonthLabel, dateSeparator, stYearLabel });
				break;
			case SPCalendarOrderType.YMD:
				text = string.Concat(new string[] { stYearLabel, dateSeparator, stMonthLabel, dateSeparator, stDayLabel });
				break;
			}
			return text;
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x001A73FC File Offset: 0x001A55FC
		public static int GetCalendarYearMin(int iCalType)
		{
			int num = 1900;
			switch (iCalType)
			{
			case 6:
				num = 1319;
				break;
			case 7:
				num = 2444;
				break;
			case 8:
				num = 5662;
				break;
			default:
				if (iCalType == 16)
				{
					num = 1823;
				}
				break;
			}
			return num;
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x001A744C File Offset: 0x001A564C
		public static int GetCalendarYearMax(int iCalType)
		{
			int num = 9999;
			switch (iCalType)
			{
			case 6:
				num = 3481;
				break;
			case 7:
				num = 5043;
				break;
			case 8:
				num = 5998;
				break;
			default:
				if (iCalType == 16)
				{
					num = 3920;
				}
				break;
			}
			return num;
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x001A749C File Offset: 0x001A569C
		internal static string BitsToString(short bits, int len)
		{
			string text = string.Empty;
			for (int i = 0; i < len; i++)
			{
				text = ((((bits >> i) & 1) > 0) ? "1" : "0") + text;
			}
			return text;
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x001A74DC File Offset: 0x001A56DC
		internal static bool ParseBoolean(object value)
		{
			bool flag;
			try
			{
				if (value == null)
				{
					flag = false;
				}
				else
				{
					string text = value as string;
					if (text != null)
					{
						if (text.Length <= 0)
						{
							return false;
						}
						if (string.Compare(text, "1", StringComparison.Ordinal) == 0)
						{
							return true;
						}
						if (string.Compare(text, "0", StringComparison.Ordinal) == 0)
						{
							return false;
						}
					}
					flag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				}
			}
			catch (FormatException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x001A7550 File Offset: 0x001A5750
		internal static string EnsureValidString(string value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return value;
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x001A755C File Offset: 0x001A575C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void SendAccessDeniedHeader(Exception ex)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				throw ex;
			}
			SPUtilityInternal.Send401(httpContext);
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x001A757C File Offset: 0x001A577C
		internal static void RedirectToAccessDeniedPage(HttpContext context)
		{
			HttpRequest request = context.Request;
			SPWeb contextWeb = SPControl.GetContextWeb(context);
			SPSite site = contextWeb.Site;
			SPObjectType spobjectType = SPObjectType.Web;
			string text = null;
			string text2 = null;
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			if (context.Items["CatchAccessDeniedType"] != null)
			{
				spobjectType = (SPObjectType)context.Items["CatchAccessDeniedType"];
			}
			if (context.Items["CatchAccessDeniedName"] != null)
			{
				text = (string)context.Items["CatchAccessDeniedName"];
			}
			StringBuilder stringBuilder = new StringBuilder("AccessDenied.aspx");
			if (request.HttpMethod == "GET")
			{
				stringBuilder.Append("?");
				stringBuilder.Append("Source");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(site.MakeFullUrl(request.RawUrl)));
				if (spmonitoredScope != null)
				{
					stringBuilder.Append("&");
					stringBuilder.Append("correlation");
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(spmonitoredScope.Id.ToString()));
				}
				if (spobjectType == SPObjectType.List && context.Items["AccessDeniedOnDiffWeb"] != null && (bool)context.Items["AccessDeniedOnDiffWeb"])
				{
					text = (string)context.Items["AccessDeniedAgainstExternalListId"];
				}
				else if (contextWeb.Site.WebApplication.RequestAccessEnabled)
				{
					SPUtility.FindObjectAccessed(contextWeb, site, out spobjectType, out text, out text2);
				}
				SPUtility.FixRedirectUrlForAccessRequests(spobjectType, text, text2, stringBuilder);
			}
			else if (spmonitoredScope != null)
			{
				stringBuilder.Append("?");
				stringBuilder.Append("correlation");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(spmonitoredScope.Id.ToString()));
			}
			ULSCat msoulscat_WSS_Security = ULSCat.msoulscat_WSS_Security;
			if (ULS.ShouldTrace(msoulscat_WSS_Security, ULSTraceLevel.Verbose))
			{
				string text3 = SPUtility.StackTraceString(1);
				ULS.SendTraceTag(946303793U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Access Denied for {0}. StackTrace: {1}", new object[] { request.RawUrl, text3 });
			}
			if (context.Items["AccessDeniedOnDiffWeb"] != null && (bool)context.Items["AccessDeniedOnDiffWeb"])
			{
				string text4 = (string)context.Items["AccessDeniedAgainstExternalWebId"];
				string text5 = (string)context.Items["AccessDeniedAgainstExternalListId"];
				if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5))
				{
					SPWeb rootWeb = site.RootWeb;
					if (rootWeb != null)
					{
						stringBuilder.Insert(0, SPUtility.GetWebLayoutsFolder(rootWeb));
						SPUtility.Redirect(stringBuilder.ToString(), SPRedirectFlags.Static, context);
						return;
					}
				}
			}
			else
			{
				SPUtility.Redirect(stringBuilder.ToString(), SPRedirectFlags.RelativeToLayoutsPage, context);
			}
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x001A7860 File Offset: 0x001A5A60
		private static void FixRedirectUrlForAccessRequests(SPObjectType objType, string strObject, string strListItemId, StringBuilder redirectUrl)
		{
			if (objType == SPObjectType.List && !string.IsNullOrEmpty(strObject))
			{
				string text = "&Type=list&name={0}";
				redirectUrl.AppendFormat(CultureInfo.InvariantCulture, text, new object[] { SPHttpUtility.UrlKeyValueEncode(strObject) });
				return;
			}
			if (objType == SPObjectType.Item && !string.IsNullOrEmpty(strObject) && !string.IsNullOrEmpty(strListItemId))
			{
				string text2 = "&Type=item&name={0}&listItemId={1}";
				redirectUrl.AppendFormat(CultureInfo.InvariantCulture, text2, new object[]
				{
					SPHttpUtility.UrlKeyValueEncode(strObject),
					SPHttpUtility.UrlKeyValueEncode(strListItemId)
				});
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x001A78E0 File Offset: 0x001A5AE0
		private static string ResourceThrottledPageFilePath
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder("Throttle.htm");
				stringBuilder.Insert(0, SPUtility.LAYOUTS_LATESTVERSION);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x001A790B File Offset: 0x001A5B0B
		internal static bool IsResourceThrottledPageRequest(HttpContext context)
		{
			return context != null && context.Request != null && string.Equals(context.Request.FilePath, SPUtility.ResourceThrottledPageFilePath, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x0600188D RID: 6285 RVA: 0x001A7930 File Offset: 0x001A5B30
		private static bool UseResourceThrottledPage
		{
			get
			{
				bool flag = SPGlobal.IsSPO;
				SPFarm local = SPFarm.Local;
				if (local != null && local.Properties.ContainsKey("ResourceThrottledPageEnabled") && local.Properties["ResourceThrottledPageEnabled"].GetType() == typeof(bool))
				{
					flag = (bool)local.Properties["ResourceThrottledPageEnabled"];
				}
				return flag;
			}
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x001A79A4 File Offset: 0x001A5BA4
		internal static bool ShouldRedirectToResourceThrottledPage(HttpContext context)
		{
			if (context != null && context.Request != null && string.Equals(context.Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase) && SPUtility.UseResourceThrottledPage)
			{
				bool flag = Microsoft.SharePoint.Client.Utility.IsClientQuery(context) || SPUtility.IsResponseEndDisallowed(context);
				if (SPKillSwitch.IsActivated(SPUtility.VroomDisallowResponseEndKillSwitch, "20180330", "VroomDisallowResponseEndKillSwitch") && !SPKillSwitch.IsActivated(SPUtility.DoNotRedirectVroomRequestsToThrottleHtmKillSwitch, "20180226", "DoNotRedirectVroomRequestsToThrottleHtmKillSwitch"))
				{
					flag = flag || FileServiceHelper.IsCurrentRequestVroomCall(context);
				}
				bool flag2 = (SPUtility.IsBrowserRequest(context.Request) || SPUtility.IsMobileBrowserRequest(context.Request)) && !SPUtility.IsNonBrowserRequest(context.Request) && !flag;
				bool flag3 = false;
				bool flag4 = false;
				SPUtility.IsSOAPOrWECRequest(out flag3, out flag4);
				if (flag2 && !flag3)
				{
					return SPKillSwitch.IsActivated(SPUtility.IsSearchRequestKillSwitch, "04/25/2017", "SPIN/PERF_Is Search Request") || !SPUtility.IsSearchRequest(context.Request);
				}
			}
			return false;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x001A7A9C File Offset: 0x001A5C9C
		internal static void RedirectToResourceThrottledPage(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder(SPUtility.ResourceThrottledPageFilePath);
			SPLanguageCollection clientLanguages = SPUtility.GetClientLanguages(context);
			if (clientLanguages != null && clientLanguages.Count > 0)
			{
				SPLanguage splanguage = clientLanguages[0];
				ULS.SendTraceTag(6825485U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Resource Throttled page choosing language: '{0}' [{1}]", new object[] { splanguage.LanguageTag, splanguage.LCID });
				stringBuilder.Append('#');
				stringBuilder.Append(splanguage.LCID.ToString(CultureInfo.InvariantCulture));
			}
			ULS.SendTraceTag(6825486U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Redirecting to Resource Throttled response page '{0}'...", new object[] { stringBuilder.ToString() });
			SPUtility.Redirect(stringBuilder.ToString(), SPRedirectFlags.Static | SPRedirectFlags.DoNotEndResponse | SPRedirectFlags.DoNotEncodeUrl, context);
			if (context != null && context.ApplicationInstance != null)
			{
				context.ApplicationInstance.CompleteRequest();
			}
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x001A7B78 File Offset: 0x001A5D78
		internal static SPListItem GetItemFromWopiUrl(Uri sharingObjURI, out bool isWopiUrl, SPWeb elevatedWeb = null)
		{
			SPListItem splistItem = null;
			isWopiUrl = false;
			string absolutePath = sharingObjURI.AbsolutePath;
			if (absolutePath.EndsWith("WOPIFRAME.ASPX", StringComparison.OrdinalIgnoreCase) || absolutePath.EndsWith("WOPIFRAME2.ASPX", StringComparison.OrdinalIgnoreCase) || absolutePath.EndsWith("Doc.aspx", StringComparison.OrdinalIgnoreCase))
			{
				isWopiUrl = true;
				try
				{
					string query = sharingObjURI.Query;
					NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(query);
					SPWeb spweb;
					object obj;
					SPRegionalSettings spregionalSettings;
					SPWOPIHost.GetWopiTarget(HttpContext.Current, out spweb, out obj, out spregionalSettings, nameValueCollection["sourcedoc"], elevatedWeb);
					SPFile spfile = obj as SPFile;
					if (spfile != null)
					{
						splistItem = spfile.Item;
					}
					else
					{
						SPFolder spfolder = obj as SPFolder;
						if (spfolder != null)
						{
							splistItem = spfolder.Item;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(4481438U, ULSCat.msoulscat_WSS_General, ex, "Exception while creating object from WOPI Url.", new object[0]);
					throw;
				}
			}
			return splistItem;
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x001A7E44 File Offset: 0x001A6044
		private static void FindObjectAccessed(SPWeb web, SPSite site, out SPObjectType objType, out string strObject, out string strListItemId)
		{
			SPObjectType retObjType = SPObjectType.Web;
			string retStrObject = null;
			string retStrListItemId = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(site.ID))
				{
					using (SPWeb spweb = spsite.OpenWeb(web.ID))
					{
						try
						{
							Uri url = HttpContext.Current.Request.Url;
							bool flag = false;
							SPListItem itemFromWopiUrl = SPUtility.GetItemFromWopiUrl(url, out flag, spweb);
							if (flag)
							{
								if (itemFromWopiUrl != null)
								{
									retObjType = SPObjectType.Item;
									retStrObject = itemFromWopiUrl.ParentList.ID.ToString();
									retStrListItemId = itemFromWopiUrl.ID.ToString(CultureInfo.InvariantCulture);
								}
								else
								{
									flag = false;
									ULS.SendTraceTag(4481439U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Trying to parse wopiframe.aspx url to a document failed. We cannot display the correct AccessDenied page. {0}", new object[] { url });
								}
							}
							else
							{
								Guid empty = Guid.Empty;
								object objectForUrl = spweb.GetObjectForUrl(url.AbsolutePath, out empty);
								SPListItem splistItem = objectForUrl as SPListItem;
								if (splistItem != null)
								{
									retObjType = SPObjectType.Item;
									retStrObject = empty.ToString();
									retStrListItemId = splistItem.ID.ToString(CultureInfo.InvariantCulture);
								}
								else if (empty != Guid.Empty)
								{
									retObjType = SPObjectType.List;
									retStrObject = empty.ToString();
								}
							}
						}
						catch (ArgumentException)
						{
						}
						catch (DirectoryNotFoundException)
						{
						}
						catch (FileNotFoundException)
						{
						}
					}
				}
			});
			objType = retObjType;
			strObject = retStrObject;
			strListItemId = retStrListItemId;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x001A7EA4 File Offset: 0x001A60A4
		private static bool matchLegacyFrontPageUa(string userAgent)
		{
			bool flag = false;
			if (userAgent.StartsWith("Mozilla/4.0 (compatible; MS FrontPage ", StringComparison.OrdinalIgnoreCase))
			{
				string text = userAgent.Substring("Mozilla/4.0 (compatible; MS FrontPage ".Length).TrimStart(new char[] { ' ' });
				int num = text.IndexOf('.');
				if (num > 0)
				{
					text = text.Substring(0, num);
					try
					{
						int num2 = (int)short.Parse(text, CultureInfo.InvariantCulture);
						if (num2 <= 14)
						{
							flag = true;
						}
					}
					catch (FormatException)
					{
					}
				}
			}
			return flag;
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x001A7F28 File Offset: 0x001A6128
		internal static bool IsNgscClient(HttpRequest request)
		{
			return request != null && SPUtility.IsNgscRequest(request.UserAgent);
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x001A7F3C File Offset: 0x001A613C
		internal static bool IsNgscRequest(string userAgent)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(userAgent))
			{
				flag = userAgent.IndexOf("SkyDriveSync", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return flag;
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x001A7F67 File Offset: 0x001A6167
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool IsSearchRequest(HttpRequest request)
		{
			return request != null && SPUtility.IsSearchRequest(request.UserAgent);
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x001A7F7C File Offset: 0x001A617C
		internal static bool IsSearchRequest(string userAgent)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(userAgent))
			{
				int num = userAgent.IndexOf("MS Search", StringComparison.OrdinalIgnoreCase);
				if (num >= 0 && num < userAgent.IndexOf("Robot", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x001A7FB8 File Offset: 0x001A61B8
		internal static bool IsSearchCrawlerRequest(HttpRequest request)
		{
			bool flag = SPUtility.IsSearchRequest(request);
			if (!flag && request != null)
			{
				HttpCapabilitiesBase browser = request.Browser;
				flag = browser != null && browser.Crawler;
			}
			return flag;
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x001A7FE8 File Offset: 0x001A61E8
		internal static bool IsDownloadForAVScan(HttpRequest request)
		{
			if (request != null)
			{
				string text = request.Headers["X-DownloadForAVScan"];
				return string.Equals(text, bool.TrueString, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x001A8018 File Offset: 0x001A6218
		internal static bool IsScannerRequest(HttpRequest request)
		{
			bool flag = false;
			if (request != null)
			{
				string userAgent = request.UserAgent;
				if (!string.IsNullOrEmpty(userAgent))
				{
					flag = userAgent.IndexOf("MS Scanner ATP", StringComparison.OrdinalIgnoreCase) >= 0;
				}
			}
			return flag;
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x001A8050 File Offset: 0x001A6250
		internal static bool IsMangoRequest(HttpRequest request)
		{
			bool flag = false;
			string userAgent = request.UserAgent;
			if (!string.IsNullOrEmpty(userAgent))
			{
				flag = userAgent.IndexOf("Microsoft Office Mobile /14.0", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return flag;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x001A8084 File Offset: 0x001A6284
		internal static bool IsPODSRequest(HttpRequest request)
		{
			bool flag = false;
			if (request == null)
			{
				return flag;
			}
			string userAgent = request.UserAgent;
			if (string.IsNullOrWhiteSpace(userAgent))
			{
				return flag;
			}
			return userAgent.IndexOf("OfficePods", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x001A80C0 File Offset: 0x001A62C0
		internal static bool IsForceWindowsOnlyRequest(HttpRequest request)
		{
			bool flag = SPUtility.IsSearchRequest(request);
			if (request.Headers["X-FORMS_BASED_AUTH_ACCEPTED"] != null && request.Headers["X-FORMS_BASED_AUTH_ACCEPTED"].Equals("f", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x001A8106 File Offset: 0x001A6306
		internal static bool IsNonBrowserRequest(HttpRequest request)
		{
			return request.Headers["X-FORMS_BASED_AUTH_ACCEPTED"] != null && request.Headers["X-FORMS_BASED_AUTH_ACCEPTED"].Equals("t", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x001A8138 File Offset: 0x001A6338
		internal static bool IsBrowserRequest(HttpRequest request)
		{
			bool flag = false;
			if (request == null)
			{
				return flag;
			}
			string userAgent = request.UserAgent;
			if (!string.IsNullOrEmpty(userAgent))
			{
				if (userAgent.StartsWith("Microsoft Data Access Internet Publishing Provider", StringComparison.OrdinalIgnoreCase) || userAgent.StartsWith("Microsoft-WebDAV-MiniRedir", StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
				}
				else if (userAgent.IndexOf("Mozilla", StringComparison.OrdinalIgnoreCase) >= 0 && userAgent.IndexOf("MSOffice 12", StringComparison.OrdinalIgnoreCase) < 0 && !SPUtility.matchLegacyFrontPageUa(userAgent) && userAgent.IndexOf("non-browser", StringComparison.OrdinalIgnoreCase) < 0 && userAgent.IndexOf("ms-office", StringComparison.OrdinalIgnoreCase) < 0)
				{
					flag = true;
				}
			}
			else
			{
				flag = false;
			}
			ULS.SendTraceTag(17039872U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "IsBrowserRequest: '{0}'. UserAgent: '{1}'.", new object[] { flag, userAgent });
			return flag;
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x001A81F1 File Offset: 0x001A63F1
		internal static bool IsMobileBrowserRequest(HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return !string.IsNullOrEmpty(request.UserAgent) && request.Browser.IsMobileDevice;
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x001A821B File Offset: 0x001A641B
		internal static bool IsReadOnlyIntentRequest(HttpRequest request)
		{
			return false;
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x001A8220 File Offset: 0x001A6420
		internal static bool IsAuthenticatedWopiRequest()
		{
			if (SPGlobal.IsSPO)
			{
				string text = SPThreadContext.Get("IsAuthenticatedWopiRequest") as string;
				return text != null && text == "true";
			}
			return false;
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x001A8258 File Offset: 0x001A6458
		internal static void SetThreadContextValue<T>(string key, T value)
		{
			object obj = SPThreadContext.Get(key);
			if (obj != null)
			{
				return;
			}
			SPThreadContext.Set(key, value);
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x001A827C File Offset: 0x001A647C
		internal static T GetThreadContextValue<T>(string key, T defaultValue)
		{
			object obj = SPThreadContext.Get(key);
			if (obj != null)
			{
				return (T)((object)obj);
			}
			return defaultValue;
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x001A829B File Offset: 0x001A649B
		internal static bool IsResponseEndDisallowed(HttpContext context)
		{
			return context != null && context.Items != null && context.Items["Microsoft.SharePoint.DisallowResponseEnd"] != null;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x001A82C0 File Offset: 0x001A64C0
		internal static void SetDisallowResponseEnd(HttpContext context, bool disallowResponseEnd)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (disallowResponseEnd)
			{
				context.Items["Microsoft.SharePoint.DisallowResponseEnd"] = true;
				return;
			}
			context.Items.Remove("Microsoft.SharePoint.DisallowResponseEnd");
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x001A82FA File Offset: 0x001A64FA
		internal static void SetDisallowResponseEnd(HttpContextBase context, bool disallowResponseEnd)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (disallowResponseEnd)
			{
				context.Items["Microsoft.SharePoint.DisallowResponseEnd"] = true;
				return;
			}
			context.Items.Remove("Microsoft.SharePoint.DisallowResponseEnd");
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x001A8334 File Offset: 0x001A6534
		internal static bool CheckAndAcceptInvitations(string url, out string redirectResourceLink)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(19728147U), ULSCat.msoulscat_WSS_General, "url", url);
			redirectResourceLink = string.Empty;
			return false;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x001A8368 File Offset: 0x001A6568
		private static UnauthorizedAccessException CreateUnauthorizedAccessExceptionWithHttpStatusCode(HttpStatusCode statusCode)
		{
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]);
			return new UnauthorizedAccessException(@string, new ClientServiceException(@string)
			{
				ErrorInformation = new ErrorInformation(),
				ErrorInformation = 
				{
					ErrorCode = -2147024891,
					HttpStatusCode = new HttpStatusCode?(statusCode)
				}
			});
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x001A83C8 File Offset: 0x001A65C8
		internal static ErrorInformation GetErrorInformationForUnauthorizedAccessException(UnauthorizedAccessException unauthEx)
		{
			if (unauthEx == null)
			{
				throw new ArgumentNullException("unauthEx");
			}
			HttpContext httpContext = HttpContext.Current;
			if (HttpContext.Current == null || HttpContext.Current.Request == null)
			{
				return null;
			}
			ClientServiceException ex = unauthEx.InnerException as ClientServiceException;
			if (ex != null)
			{
				return ex.ErrorInformation;
			}
			try
			{
				SPUtility.HandleAccessDenied(httpContext, false);
			}
			catch (UnauthorizedAccessException ex2)
			{
				ex = ex2.InnerException as ClientServiceException;
				if (ex != null)
				{
					return ex.ErrorInformation;
				}
			}
			return null;
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x001A844C File Offset: 0x001A664C
		internal static string EnsureUrlSkipsFormsAuthModuleRedirection(string url, bool urlIsQueryStringOnly)
		{
			if (!url.Contains(SPGlobal.strReturnUrl + "="))
			{
				if (urlIsQueryStringOnly)
				{
					url += (string.IsNullOrEmpty(url) ? "" : "&");
				}
				else
				{
					url += ((url.IndexOf('?') == -1) ? "?" : "&");
				}
				url = url + SPGlobal.strReturnUrl + "=";
			}
			return url;
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x001A84C4 File Offset: 0x001A66C4
		internal static void HandleLoginAsAnotherUser(bool redirectOnSuccess)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				throw new InvalidOperationException();
			}
			string name = httpContext.User.Identity.Name;
			if (httpContext.Session != null)
			{
				httpContext.Session.Clear();
			}
			string @string = Encoding.ASCII.GetString(Encoding.UTF7.GetBytes(name));
			HttpRequest request = httpContext.Request;
			HttpCookie httpCookie = request.Cookies["previousLoggedInAs"];
			if (httpCookie == null || string.IsNullOrEmpty(httpCookie.Value))
			{
				httpCookie = new HttpCookie("previousLoggedInAs", @string);
				if (httpContext.Request.IsSecureConnection)
				{
					httpCookie.Secure = true;
				}
				httpContext.Response.Cookies.Add(httpCookie);
			}
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.GetOriginalUriFromRequest(request));
			bool flag = settingsForContext.UseWindowsClaimsAuthenticationProvider && settingsForContext.ClaimsAuthenticationProviders.Count<SPAuthenticationProvider>() == 1;
			int num = ((flag || SPSecurity.AuthenticationMode == AuthenticationMode.Windows) ? 4 : 2);
			int num2 = 0;
			HttpCookie httpCookie2 = httpContext.Request.Cookies["loginAsDifferentAttemptCount"];
			if (httpCookie2 == null || string.IsNullOrEmpty(httpCookie2.Value))
			{
				httpCookie2 = new HttpCookie("loginAsDifferentAttemptCount");
				if (httpContext.Request.IsSecureConnection)
				{
					httpCookie2.Secure = true;
				}
			}
			else
			{
				num2 = int.Parse(httpCookie2.Value, CultureInfo.InvariantCulture);
			}
			num2 = (num2 + 1) % num;
			if (num2 == 0 || !(httpCookie.Value == @string))
			{
				httpCookie2.Value = string.Empty;
				httpContext.Response.Cookies.Add(httpCookie2);
				httpCookie.Value = string.Empty;
				httpContext.Response.Cookies.Add(httpCookie);
				if (redirectOnSuccess)
				{
					SPUtility.Redirect(SPControl.GetContextWeb(httpContext).Url, SPRedirectFlags.UseSource, httpContext);
				}
				return;
			}
			bool flag2 = SPUtility.IsBrowserRequest(request);
			if (!flag2 && AuthenticationMode.Windows == SPSecurity.AuthenticationMode)
			{
				flag2 = true;
			}
			if (!flag2 && flag)
			{
				ULS.SendTraceTag(1431319U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Claims Windows Sign-In: Sending 401 since user is signing-in as a different user for request '{0}'.", new object[] { SPAlternateUrl.ContextUri });
				flag2 = true;
			}
			if (flag2)
			{
				httpCookie2.Value = num2.ToString(CultureInfo.InvariantCulture);
				httpContext.Response.Cookies.Add(httpCookie2);
				httpContext.Response.AppendHeader("Connection", "close");
				SPUtility.SendAccessDeniedHeader(new UnauthorizedAccessException());
				return;
			}
			SPUtilityInternal.Send403(httpContext, false);
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x001A8728 File Offset: 0x001A6928
		private static bool UseCookieWorkaround
		{
			get
			{
				if (SPUtility.useCookieWorkaround == null)
				{
					Type typeFromHandle = typeof(HttpCookie);
					if (typeFromHandle != null)
					{
						SPUtility.ShareablePropertyInfo = typeFromHandle.GetProperty("Shareable");
					}
					SPUtility.useCookieWorkaround = new bool?(SPUtility.ShareablePropertyInfo != null);
				}
				return SPUtility.useCookieWorkaround.Value;
			}
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x001A8784 File Offset: 0x001A6984
		internal static void MarkCookieAsShareable(HttpCookie cookie, bool isShareable)
		{
			if (SPUtility.UseCookieWorkaround)
			{
				SPUtility.ShareablePropertyInfo.SetValue(cookie, isShareable, null);
			}
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x001A879F File Offset: 0x001A699F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void EnsureSiteAdminAccess(SPWeb web)
		{
			SPUtility.EnsureAuthentication(web);
			if (web.UserIsSiteAdmin)
			{
				return;
			}
			SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x001A87BA File Offset: 0x001A69BA
		internal static bool IsLockedRoleDefinition(SPRoleDefinition sproleT)
		{
			return sproleT.Type == SPRoleType.Administrator || sproleT.Type == SPRoleType.Guest || sproleT.Type == SPRoleType.System || sproleT.Type == SPRoleType.Reviewer || sproleT.Type == SPRoleType.RestrictedReader;
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x001A87F0 File Offset: 0x001A69F0
		internal static bool IsNonDeletableRoleDefinition(SPRoleDefinition sproleT)
		{
			return sproleT.Type == SPRoleType.Administrator || sproleT.Type == SPRoleType.WebDesigner || sproleT.Type == SPRoleType.Editor || sproleT.Type == SPRoleType.Contributor || sproleT.Type == SPRoleType.Reader || sproleT.Type == SPRoleType.Guest || sproleT.Type == SPRoleType.System || sproleT.Type == SPRoleType.Reviewer || sproleT.Type == SPRoleType.RestrictedReader;
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x001A8854 File Offset: 0x001A6A54
		internal static void IsSOAPOrWECRequest(out bool isSOAP, out bool isWEC)
		{
			HttpContext httpContext = HttpContext.Current;
			isSOAP = false;
			isWEC = false;
			if (httpContext == null || httpContext.Request == null || httpContext.Request.Headers == null)
			{
				return;
			}
			NameValueCollection headers = httpContext.Request.Headers;
			foreach (string text in headers.AllKeys)
			{
				string text2;
				if (text != null && (text2 = text.ToLowerInvariant()) != null)
				{
					if (text2 == "soapaction")
					{
						isSOAP = true;
						break;
					}
					if (!(text2 == "content-type"))
					{
						if (text2 == "x-vermeer-content-type")
						{
							isWEC = true;
							break;
						}
					}
					else
					{
						string text3 = headers[text];
						if (text3 != null && text3.Trim().StartsWith("application/soap+xml", StringComparison.InvariantCultureIgnoreCase))
						{
							isSOAP = true;
							break;
						}
					}
				}
			}
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x001A891C File Offset: 0x001A6B1C
		internal static SPListItemCollection GetUniqueItems(SPList list, int numberOfItemsToFetch)
		{
			Collection<SPListItemInfo> itemsWithUniquePermissionsInternal = list.GetItemsWithUniquePermissionsInternal(numberOfItemsToFetch, false);
			if (itemsWithUniquePermissionsInternal.Count == 0)
			{
				return null;
			}
			SPQuery spquery = new SPQuery();
			StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\" ModerationType=\"Moderator\"><Query><Where><In><FieldRef Name=\"ID\" /><Values>");
			foreach (SPListItemInfo splistItemInfo in itemsWithUniquePermissionsInternal)
			{
				stringBuilder = stringBuilder.Append("<Value Type=\"Integer\">" + splistItemInfo.Id + "</Value>");
			}
			stringBuilder = stringBuilder.Append("</Values></In></Where><OrderBy><FieldRef Name=\"Title\" /></OrderBy></Query><ViewFields><FieldRef Name=\"FSObjType\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"ID\" /><FieldRef Name=\"FileLeafRef\" /><FieldRef Name=\"ProgId\" /></ViewFields></View>");
			spquery.ViewXml = stringBuilder.ToString();
			return list.GetItems(spquery);
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x001A89CC File Offset: 0x001A6BCC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool DetermineRedirectUrl(string urlProposed, SPRedirectFlags flags, HttpContext context, string queryString, out string urlRedirect)
		{
			return SPUtility.DetermineRedirectUrl(urlProposed, flags, context, null, queryString, out urlRedirect);
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x001A89DC File Offset: 0x001A6BDC
		internal static bool DetermineRedirectUrl(string urlProposed, SPRedirectFlags flags, HttpContext context, SPWeb overrideWeb, string queryString, out string urlRedirect)
		{
			string text = null;
			bool flag = false;
			bool flag2 = SPRedirectFlags.Trusted == (flags & SPRedirectFlags.Trusted);
			if (SPRedirectFlags.UseSource == (flags & SPRedirectFlags.UseSource))
			{
				string text2 = SPRequestParameterUtility.GetValue<string>(context.Request, "Source");
				if (string.IsNullOrEmpty(text2))
				{
					text2 = SPRequestParameterUtility.GetValue<string>(context.Request, "NextUsing");
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = SPRequestParameterUtility.GetValue<string>(context.Request, "NextPage");
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text = SPHttpUtility.UrlPathDecode(text2, true);
					if (SPRedirectFlags.AllowWebRelativeSource == (flags & SPRedirectFlags.AllowWebRelativeSource) && SPRequestParameterUtility.GetValue<string>(context.Request, "WebRelativeSource") == "1")
					{
						SPWeb spweb = overrideWeb;
						if (spweb == null)
						{
							ULS.SendTraceTag(4834314U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "overrideWeb is null, using context web.");
							spweb = SPControl.GetContextWeb(context);
						}
						if (spweb == null)
						{
							ULS.SendTraceTag(4834315U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "There is no context web");
							throw new InvalidOperationException();
						}
						text = SPUrlUtility.CombineUrl(spweb.ServerRelativeUrl, text);
					}
					flag = SPUtility.RedirectValidateInternal(text, overrideWeb, context, flag2);
				}
			}
			if (!flag)
			{
				string redirectUrlFromCustomRedirectHandler = SPCustomRedirect.GetRedirectUrlFromCustomRedirectHandler(context.Request);
				if (!string.IsNullOrEmpty(redirectUrlFromCustomRedirectHandler))
				{
					text = redirectUrlFromCustomRedirectHandler;
					flag = true;
				}
			}
			if (!flag)
			{
				text = urlProposed;
				if (SPRedirectFlags.Static == (flags & SPRedirectFlags.Static))
				{
					if (!string.IsNullOrEmpty(text))
					{
						flag = true;
					}
					if (flag && SPRedirectFlags.RelativeToLayoutsPage == (flags & SPRedirectFlags.RelativeToLayoutsPage))
					{
						bool flag3 = SPRedirectFlags.RelativeToLocalizedLayoutsPage == (flags & SPRedirectFlags.RelativeToLocalizedLayoutsPage);
						bool flag4 = SPRedirectFlags.DoNotInitWeb == (flags & SPRedirectFlags.DoNotInitWeb);
						string text3 = "layouts/" + urlProposed;
						text3 = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(text3, true);
						if (!text3.StartsWith("layouts/", StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(1714893176U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "refuse to redirect to [{0}] with the RelativeToLayoutsPage", new object[] { urlProposed });
							flag = false;
						}
						else
						{
							text = SPUtility.DetermineLayoutsUrl(overrideWeb, context, flag3, flag4);
							text += urlProposed;
						}
					}
				}
				else
				{
					flag = SPUtility.RedirectValidateInternal(text, overrideWeb, context, flag2);
				}
			}
			if (flag)
			{
				if (!string.IsNullOrEmpty(queryString))
				{
					if (text.IndexOf('?') == -1)
					{
						text += "?";
					}
					else
					{
						text += "&";
					}
					text += queryString;
				}
				else if (SPRedirectFlags.RetainUrlHash != (flags & SPRedirectFlags.RetainUrlHash) && !string.IsNullOrEmpty(text))
				{
					int num = text.IndexOf('?');
					if (num > 0)
					{
						num = text.IndexOf('#');
						if (num > 0)
						{
							text = text.Substring(0, num);
						}
					}
				}
				if (SPRedirectFlags.DoNotEncodeUrl != (flags & SPRedirectFlags.DoNotEncodeUrl))
				{
					text = SPHttpUtility.UrlPathEncode(text, true, true, true);
				}
				if (context != null && SPRequestParameterUtility.HasParameter(context.Request, "IsDlg"))
				{
					text = SPUtility.AppendDialogToUrl(text);
				}
				urlRedirect = text;
			}
			else
			{
				urlRedirect = null;
			}
			string text4 = null;
			if (SPRedirectFlags.ForceNonMDSRedirect != (flags & SPRedirectFlags.ForceNonMDSRedirect))
			{
				text4 = DeltaPage.DetermineRedirectUrl(context, urlRedirect);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				urlRedirect = text4;
			}
			return flag;
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x001A8C94 File Offset: 0x001A6E94
		internal static string DetermineLayoutsUrl(SPWeb overrideWeb, HttpContext context, bool includeLCID, bool doNotInitWeb)
		{
			string text = string.Empty;
			SPWeb spweb = null;
			if (overrideWeb != null)
			{
				if (!overrideWeb.PublicPropertiesInited && doNotInitWeb)
				{
					spweb = null;
				}
				else
				{
					spweb = overrideWeb;
				}
			}
			else if (doNotInitWeb)
			{
				spweb = (SPWeb)context.Items["HttpHandlerSPWeb"];
				if (spweb == null || !spweb.PublicPropertiesInited)
				{
					spweb = null;
				}
			}
			else
			{
				spweb = SPControl.GetContextWeb(context);
			}
			if (spweb == null)
			{
				text = SPUtility.LAYOUTS_LATESTVERSION;
				if (includeLCID)
				{
					text = text + SPGlobal.ServerCulture.LCID + "/";
				}
			}
			else
			{
				try
				{
					text = SPUtility.GetWebLayoutsFolder(spweb);
					if (includeLCID)
					{
						text = text + spweb.Language + "/";
					}
				}
				catch (Exception)
				{
					try
					{
						text = spweb.Site.Url + "/" + SPUtility.GetLayoutsFolder(spweb.Site) + "/";
					}
					catch (Exception)
					{
						text = SPUtility.LAYOUTS_LATESTVERSION;
					}
					if (includeLCID)
					{
						text = text + SPGlobal.ServerCulture.LCID + "/";
					}
				}
			}
			return text;
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x001A8DAC File Offset: 0x001A6FAC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool Redirect(SPResourcePath path, SPRedirectFlags flags, HttpContext context)
		{
			return SPUtility.Redirect(path, flags, context, null);
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x001A8DB8 File Offset: 0x001A6FB8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool Redirect(SPResourcePath path, SPRedirectFlags flags, HttpContext context, string queryString)
		{
			string text = SPResourcePath.GetDecodedUrlOrDefault(path);
			if (SPRedirectFlags.DoNotEncodeUrl == (flags & SPRedirectFlags.DoNotEncodeUrl))
			{
				text = SPHttpUtility.UrlPathEncodeEx(text, false);
			}
			return SPUtility.Redirect(text, flags, context, queryString);
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x001A8DE5 File Offset: 0x001A6FE5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool Redirect(string url, SPRedirectFlags flags, HttpContext context)
		{
			return SPUtility.Redirect(url, flags, context, null);
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x001A8DF0 File Offset: 0x001A6FF0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool Redirect(string url, SPRedirectFlags flags, HttpContext context, string queryString)
		{
			string text = null;
			bool flag = SPUtility.DetermineRedirectUrl(url, flags, context, queryString, out text);
			if (flag)
			{
				bool flag2 = SPRedirectFlags.DoNotEndResponse == (flags & SPRedirectFlags.DoNotEndResponse);
				bool flag3 = DeltaPage.IsDeltaRedirectDisabled(context);
				if (!flag3 && DeltaPage.IsRenderingDelta(context))
				{
					DeltaPage deltaPage = context.Handler as DeltaPage;
					if (deltaPage != null)
					{
						deltaPage.Redirect(context, text, !flag2);
					}
				}
				else
				{
					bool flag4 = !flag3 && SPUtility.IsMDSEnabled(context) && !SPUtility.IsDialogUrl(text) && SPUtility.IsBrowserRequest(context.Request) && SPRedirectFlags.AttemptMDSNavigate == (flags & SPRedirectFlags.AttemptMDSNavigate) && !Microsoft.SharePoint.Client.Utility.IsClientQuery(context);
					bool flag5 = false;
					if (flag4)
					{
						flag5 = DeltaPage.AttemptMDSRedirect(context, text, !flag2);
					}
					if (!flag4 || !flag5)
					{
						SPLongOperation currentLongOperation = SPLongOperation.CurrentLongOperation;
						if (currentLongOperation != null)
						{
							currentLongOperation.End(url, flags, context, queryString);
						}
						else
						{
							if (Microsoft.SharePoint.Client.Utility.IsClientQuery(context))
							{
								RedirectException ex = new RedirectException(text);
								context.Items[typeof(RedirectException)] = ex;
								throw ex;
							}
							try
							{
								context.Response.Redirect(text, !flag2);
							}
							catch (Exception ex2)
							{
								if (ex2 is ThreadAbortException && !flag2)
								{
									throw;
								}
								ULS.SendTraceTag(1650537329U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Redirect to {0} failed. Exception: {1}", new object[]
								{
									url,
									ex2.ToString()
								});
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x001A8F54 File Offset: 0x001A7154
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool RedirectValidate(string url, HttpContext context)
		{
			return SPUtility.RedirectValidateInternal(url, null, context, false);
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x001A8F5F File Offset: 0x001A715F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool RedirectValidate(string url, SPWeb web)
		{
			return SPUtility.RedirectValidateInternal(url, web, null, false);
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x001A8F6C File Offset: 0x001A716C
		private static bool RedirectValidateInternal(string url, SPWeb web, HttpContext context, bool isTrusted)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(url))
			{
				if (SPUrlUtility.IsUrlRelative(url))
				{
					int num = url.IndexOf("?");
					if (num > 0)
					{
						url = url.Substring(0, num);
					}
					string text = SPHttpUtility.UrlPathDecode(url, false);
					int num2 = text.IndexOf("?");
					if (num2 > 0)
					{
						text = text.Substring(0, num2);
					}
					if (SPUtilityInternal.IndexOfIllegalCharInUrlPath(text, SPUtilityInternal.DisallowPoundPercentUnsafe()) < 0)
					{
						flag = true;
					}
				}
				else if (url.StartsWith("http://") || url.StartsWith("https://"))
				{
					if (!isTrusted)
					{
						if (web == null)
						{
							web = SPControl.GetContextWeb(context);
						}
						if (web != null)
						{
							flag = web.Request.IsUrlSafeForRedirect(url);
						}
					}
					else
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x001A9018 File Offset: 0x001A7218
		private static string GetCallStackForRedirect(HttpContext context)
		{
			string text = "";
			if (context != null)
			{
				text = context.Items["SLAPIErrorCallStack"] as string;
			}
			if (string.IsNullOrEmpty(text))
			{
				StackTrace stackTrace = new StackTrace();
				StackFrame frame = stackTrace.GetFrame(1);
				string name = frame.GetMethod().Name;
				text = stackTrace.ToString();
				int num = text.LastIndexOf(name, StringComparison.OrdinalIgnoreCase);
				num = text.IndexOf(" at", num, StringComparison.OrdinalIgnoreCase);
				if (num < 0)
				{
					return "";
				}
				text = text.Substring(num);
				if (context != null)
				{
					context.Items["SLAPIErrorCallStack"] = text;
				}
			}
			return text;
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x001A90B0 File Offset: 0x001A72B0
		internal static ErrorAspxLogging InitializeErrorsLogging(string callStack, string displayDetails, string displayDescription)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			bool flag = false;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				if (string.IsNullOrEmpty(callStack))
				{
					callStack = httpContext.Items["SLAPIErrorCallStack"] as string;
				}
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetFunctionNameFromCallStack))
				{
					if (string.IsNullOrEmpty(callStack))
					{
						return null;
					}
					text3 = SPUtility.GetFunctionNameFromCallStackFlightOn(callStack);
				}
				else
				{
					text3 = SPUtility.GetFunctionNameFromCallStackFlightOff(callStack);
				}
				if (httpContext.Request != null)
				{
					Uri url = httpContext.Request.Url;
					if (url != null)
					{
						text4 = url.ToString();
					}
					text5 = httpContext.Request.UserAgent;
				}
				if (string.IsNullOrEmpty(displayDetails))
				{
					displayDetails = httpContext.Items["ErrorText"] as string;
				}
				if (string.IsNullOrEmpty(displayDescription))
				{
					displayDescription = httpContext.Items["Title"] as string;
				}
			}
			ErrorAspxLogging errorAspxLogging = new ErrorAspxLogging(text, text4, text3, callStack, text2, displayDescription, displayDetails, text5, flag);
			SPSimpleUsageEventLog.WriteLog(errorAspxLogging);
			return errorAspxLogging;
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x001A91C0 File Offset: 0x001A73C0
		internal static void RedirectToErrorPage(string message, string linkText, string linkUrl, HttpContext context)
		{
			string text = "error.aspx";
			string callStackForRedirect = SPUtility.GetCallStackForRedirect(null);
			if (!string.IsNullOrEmpty(message))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ErrorText", message);
			}
			if (!string.IsNullOrEmpty(linkText))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ErrorLinkTextID", linkText);
			}
			if (!string.IsNullOrEmpty(linkUrl))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ErrorLinkNavigateUrl", linkUrl);
			}
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ErrorCorrelationId", ULS.CorrelationGet().ToString());
			SPUtility.InitializeErrorsLogging(callStackForRedirect, message, linkText);
			SPUtility.Redirect(text, SPRedirectFlags.RelativeToLayoutsPage, context);
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x001A924C File Offset: 0x001A744C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void RedirectToErrorPage(string title, string message, string linkText, Uri linkUri, bool isDetailsShown, HttpContext context)
		{
			string text = "error.aspx";
			string callStackForRedirect = SPUtility.GetCallStackForRedirect(null);
			if (!string.IsNullOrEmpty(message))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ErrorText", message);
			}
			if (!string.IsNullOrEmpty(linkText))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ErrorLinkTextID", linkText);
			}
			if (linkUri != null)
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ErrorLinkNavigateUrl", linkUri.AbsoluteUri);
			}
			if (!string.IsNullOrEmpty(title))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Title", title);
			}
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "IsDetailsShown", isDetailsShown.ToString(CultureInfo.InvariantCulture));
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ErrorCorrelationId", ULS.CorrelationGet().ToString());
			SPUtility.InitializeErrorsLogging(callStackForRedirect, message, linkText);
			SPUtility.Redirect(text, SPRedirectFlags.RelativeToLayoutsPage, context);
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x001A930C File Offset: 0x001A750C
		internal static void RedirectToSuccessPage(string message, string messageParam, string nextUrl, string linkText, string linkUrl, bool showIcon, HttpContext context)
		{
			string text = "success.aspx";
			if (!string.IsNullOrEmpty(message))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "SuccessText", message);
			}
			if (!string.IsNullOrEmpty(messageParam))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "SuccessPrm", messageParam);
			}
			if (!string.IsNullOrEmpty(nextUrl))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "NextUrl", nextUrl);
			}
			if (!string.IsNullOrEmpty(linkText))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "LinkText", linkText);
			}
			if (!string.IsNullOrEmpty(linkUrl))
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "LinkUrl", linkUrl);
			}
			if (showIcon)
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "icon", "1");
			}
			SPUtility.Redirect(text, SPRedirectFlags.RelativeToLayoutsPage, context);
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x001A93A9 File Offset: 0x001A75A9
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal static void TransferToErrorPageInternal(string message, string linkText, string linkUrl, int statusCode)
		{
			SPUtility.TransferToErrorPageInternal(null, message, linkText, linkUrl, statusCode);
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x001A93B8 File Offset: 0x001A75B8
		internal static void TransferToErrorPageInternal(string title, string message, string linkText, string linkUrl, int statusCode)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			SPUtility.GetCallStackForRedirect(httpContext);
			object obj = httpContext.Items["ResponseEnded"];
			if (obj != null && (bool)obj)
			{
				return;
			}
			httpContext.Server.ClearError();
			bool flag = false;
			SPLongOperation currentLongOperation = SPLongOperation.CurrentLongOperation;
			if (currentLongOperation != null)
			{
				SPUtility.RedirectToErrorPage(message, linkText, linkUrl, httpContext);
				return;
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShareByLinkErrorMessages) && title != null)
			{
				httpContext.Items["Title"] = title;
			}
			if (message != null)
			{
				httpContext.Items["ErrorText"] = message;
			}
			if (linkText != null)
			{
				httpContext.Items["ErrorLinkTextID"] = linkText;
			}
			if (linkUrl != null)
			{
				httpContext.Items["ErrorLinkNavigateUrl"] = linkUrl;
			}
			httpContext.Items["ErrorCorrelationId"] = ULS.CorrelationGet().ToString();
			httpContext.Items["IgnoreRedirectValidation"] = flag.ToString();
			try
			{
				httpContext.Response.Clear();
				if (statusCode != 200)
				{
					httpContext.Response.StatusCode = statusCode;
				}
				httpContext.Server.Transfer("~/" + SPUtility.ContextLayoutsFolder + "/error.aspx");
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch
			{
				SPUtility.Redirect("error.aspx", SPRedirectFlags.RelativeToLayoutsPage, httpContext);
			}
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x001A9528 File Offset: 0x001A7728
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void TransferToErrorPage(string message, string linkText, string linkUrl)
		{
			SPUtility.TransferToErrorPageInternal(null, message, linkText, linkUrl, 200);
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x001A9538 File Offset: 0x001A7738
		internal static void TransferToErrorPage(string title, string message)
		{
			SPUtility.TransferToErrorPageInternal(title, message, null, null, 200);
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x001A9548 File Offset: 0x001A7748
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void TransferToErrorPage(string message)
		{
			SPUtility.TransferToErrorPageInternal(null, message, null, null, 200);
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x001A9558 File Offset: 0x001A7758
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void TransferToSuccessPage(string message)
		{
			SPUtility.TransferToSuccessPage(message, null, null, null);
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x001A9563 File Offset: 0x001A7763
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void TransferToSuccessPage(string message, string nextUrl, string linkText, string linkUrl)
		{
			SPUtility.TransferToSuccessPage(message, null, nextUrl, linkText, linkUrl, false);
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x001A9570 File Offset: 0x001A7770
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void TransferToSuccessPage(string message, string messageParam, string nextUrl, string linkText, string linkUrl, bool showIcon)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			object obj = httpContext.Items["ResponseEnded"];
			if (obj != null && (bool)obj)
			{
				return;
			}
			SPLongOperation currentLongOperation = SPLongOperation.CurrentLongOperation;
			if (currentLongOperation != null)
			{
				SPUtility.RedirectToSuccessPage(message, messageParam, nextUrl, linkText, linkUrl, showIcon, httpContext);
				return;
			}
			httpContext.Items["SuccessText"] = message;
			if (!string.IsNullOrEmpty(nextUrl))
			{
				httpContext.Items["NextUrl"] = nextUrl;
			}
			if (!string.IsNullOrEmpty(linkUrl))
			{
				httpContext.Items["LinkUrl"] = linkUrl;
			}
			if (!string.IsNullOrEmpty(linkText))
			{
				httpContext.Items["LinkText"] = linkText;
			}
			try
			{
				httpContext.Response.Clear();
				httpContext.Server.Transfer("~/" + SPUtility.ContextLayoutsFolder + "/success.aspx");
			}
			catch (Exception ex)
			{
				if (!(ex is ThreadAbortException))
				{
					SPUtility.Redirect("success.aspx", SPRedirectFlags.RelativeToLayoutsPage, httpContext);
				}
			}
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x001A9670 File Offset: 0x001A7870
		internal static string GetRedirectUrl(HttpRequest request, SPList list)
		{
			string text = SPRequestParameterUtility.GetValue<string>(request, "Source");
			if (!SPUrlUtility.IsProtocolAllowed(text))
			{
				text = string.Empty;
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = SPHttpUtility.UrlPathDecode(text, true);
				if (!SPUtility.RedirectValidate(text, HttpContext.Current))
				{
					text = null;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPCustomRedirect.GetRedirectUrlFromCustomRedirectHandler(request);
			}
			if (string.IsNullOrEmpty(text) && list != null)
			{
				SPWeb web = list.Lists.Web;
				if (list.ID == web.UserInfoListId)
				{
					text = SPUtility.GetLayoutsFolder(web) + "/people.aspx";
				}
				else
				{
					text = list.RootFolderUrl;
				}
				text = web.GetServerRelativeUrlFromUrl(text, true, false);
			}
			return text;
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x001A9714 File Offset: 0x001A7914
		internal static string GetFormParameter(string key)
		{
			return HttpContext.Current.Request.Params[key];
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x001A972C File Offset: 0x001A792C
		internal static string GetSourcePageUrl()
		{
			string text;
			return SPUtility.GetSourcePageUrl(out text);
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x001A9740 File Offset: 0x001A7940
		internal static string GetSourcePageUrl(out string sourceName)
		{
			string text = SPUtility.GetRedirectUrl(HttpContext.Current.Request, null);
			sourceName = SPUtility.GetFormParameter("sname");
			bool flag = string.IsNullOrEmpty(text);
			if (flag)
			{
				text = SPContext.Current.Web.ServerRelativeUrl;
			}
			if (string.IsNullOrEmpty(sourceName) || flag)
			{
				sourceName = SPContext.Current.Web.Title;
			}
			return text;
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x001A97A2 File Offset: 0x001A79A2
		internal static string GetErrorMessageFromException(Exception e, bool renderForEdit, out Exception exceptionUsedForMessage)
		{
			return SPUtility.GetErrorMessageFromException(e, renderForEdit, null, out exceptionUsedForMessage);
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x001A97B0 File Offset: 0x001A79B0
		internal static string GetErrorMessageFromException(Exception e, bool renderForEdit, string genericErrorText, out Exception exceptionUsedForMessage)
		{
			string text = null;
			exceptionUsedForMessage = null;
			if (e != null)
			{
				ULS.SendTraceTag(2405978U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Getting Error Message for Exception {0}", new object[] { e.ToString() });
				WebPartPageUserException ex = null;
				SPException ex2 = null;
				HttpParseException ex3 = null;
				SPUpgradeException ex4 = null;
				ViewStateException ex5 = null;
				Exception ex6 = null;
				TypeLoadException ex7 = null;
				for (Exception ex8 = e; ex8 != null; ex8 = ex8.InnerException)
				{
					if (ex8 is WebPartPageUserException)
					{
						ex = ex8 as WebPartPageUserException;
					}
					else if (ex8 is SPException)
					{
						ex2 = ex8 as SPException;
					}
					else if (ex8 is HttpParseException)
					{
						ex3 = ex8 as HttpParseException;
					}
					else if (ex8 is SPUpgradeException)
					{
						ex4 = ex8 as SPUpgradeException;
					}
					else if (ex8 is ViewStateException)
					{
						ex5 = ex8 as ViewStateException;
					}
					else if (ex8 is TypeLoadException)
					{
						ex7 = ex8 as TypeLoadException;
					}
					ex6 = ex8;
				}
				if (ex != null)
				{
					exceptionUsedForMessage = ex;
					text = ex.Message;
				}
				else if (ex4 != null)
				{
					exceptionUsedForMessage = ex4;
					text = ex4.Message;
				}
				else if (ex2 != null)
				{
					exceptionUsedForMessage = ex2;
					text = ex2.Message;
				}
				else if (ex5 != null)
				{
					exceptionUsedForMessage = ex5;
					text = SPResource.GetString("PageModified", new object[0]);
				}
				else if (ex3 != null)
				{
					exceptionUsedForMessage = ex3;
					if (renderForEdit || ex3.VirtualPath == null)
					{
						text = ex3.Message;
					}
					else
					{
						text = SPResource.GetString("HttpParseExceptionMessage", new object[] { ex3.VirtualPath, ex3.Message });
					}
				}
				else if (ex7 != null)
				{
					exceptionUsedForMessage = ex7;
					text = ex7.Message;
				}
				else if (ex6 is HttpCompileException)
				{
					exceptionUsedForMessage = ex6;
					HttpCompileException ex9 = ex6 as HttpCompileException;
					CompilerResults results = ex9.Results;
					string text2 = string.Empty;
					if (results != null && results.Errors != null)
					{
						foreach (object obj in results.Errors)
						{
							CompilerError compilerError = (CompilerError)obj;
							if (!compilerError.IsWarning)
							{
								text2 = compilerError.ErrorText;
								break;
							}
						}
					}
					if (renderForEdit)
					{
						text = text2;
					}
					else
					{
						text = SPResource.GetString("HttpCompileExceptionMessage", new object[] { text2 });
					}
				}
				else if (ex6 is FileNotFoundException || ex6 is DirectoryNotFoundException)
				{
					exceptionUsedForMessage = ex6;
					text = SPResource.GetString("FileNotFound", new object[0]);
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				if (string.IsNullOrEmpty(genericErrorText))
				{
					text = SPResource.GetString("GenericWebPartError", new object[0]);
				}
				else
				{
					text = genericErrorText;
				}
			}
			return text;
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x001A9A54 File Offset: 0x001A7C54
		internal static string GetStringFromContextOrQueryString(string key)
		{
			HttpContext httpContext = HttpContext.Current;
			string text = httpContext.Items[key] as string;
			if (text != null)
			{
				return text;
			}
			if (httpContext.User != null && httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated)
			{
				return SPRequestParameterUtility.GetValue<string>(httpContext.Request, key);
			}
			return null;
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x001A9AB8 File Offset: 0x001A7CB8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool IsUplevelBrowser(HttpContext context)
		{
			if (context == null)
			{
				context = HttpContext.Current;
			}
			bool flag = context != null;
			if (flag)
			{
				object obj = context.Items["UplevelBrowser"];
				if (obj != null)
				{
					return (bool)obj;
				}
			}
			BrowserType browserType = Microsoft.SharePoint.WebPartPages.Utility.GetBrowserType(context);
			bool flag2 = browserType == BrowserType.Type1 || browserType == BrowserType.Type2;
			if (flag)
			{
				context.Items["UplevelBrowser"] = flag2;
			}
			return flag2;
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x001A9B25 File Offset: 0x001A7D25
		[Obsolete("Use SPUtility.ResolvePrincipal instead")]
		public static string GetIdentifierFromEmail(SPWeb web, string email)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPUtility.GuessLoginNameFromEmail(web.Site, email);
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x001A9B41 File Offset: 0x001A7D41
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void GetNTFullNameandEmailfromLogin(SPWeb web, string login, out string displayName, out string email)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPUtility.GetNTFullNameandEmailfromLogin(web.Request, login, out displayName, out email);
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x001A9B5F File Offset: 0x001A7D5F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void GetNTFullNameandEmailfromLogin(SPGlobalAdmin globalAdmin, string login, out string displayName, out string email)
		{
			if (globalAdmin == null)
			{
				throw new ArgumentNullException("globalAdmin");
			}
			SPUtility.GetNTFullNameandEmailfromLogin(globalAdmin.Request, login, out displayName, out email);
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x001A9B80 File Offset: 0x001A7D80
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		private static void GetNTFullNameandEmailfromLogin(SPRequest request, string login, out string displayName, out string email)
		{
			SPGlobal.FilterBlankSize(login, 251, "login");
			if (!request.GetNTFullNameandEmailfromLogin(login, out displayName, out email))
			{
				throw new SPException(SPResource.GetString("CantGetFullNameOrEmailFromLogin", new object[] { login }));
			}
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x001A9BC4 File Offset: 0x001A7DC4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void GetFullNameandEmailfromLogin(SPWeb web, string login, out string displayName, out string email)
		{
			if (web == null || web.Site == null || web.Site.IisSettings == null)
			{
				throw new ArgumentNullException("web");
			}
			if (!web.Site.WebApplication.UseClaimsAuthentication)
			{
				SPUtility.GetFullNameandEmailfromLogin(web.Site.IisSettings.AuthenticationMode, web.Request, login, out displayName, out email);
				return;
			}
			SPClaim spclaim = null;
			try
			{
				spclaim = SPClaimEncodingManager.DecodeClaim(login);
			}
			catch (ArgumentException ex)
			{
				throw new SPException(SPResource.GetString("CantGetFullNameOrEmailFromLogin", new object[] { login }), ex);
			}
			PickerEntity[] array = SPClaimProviderOperations.Resolve(new Uri(web.Site.Url), SPClaimProviderOperationOptions.None, null, new string[] { SPClaimEntityTypes.User }, spclaim);
			if (array != null && array.Length == 1)
			{
				displayName = array[0].DisplayText;
				email = (string)array[0].EntityData[PeopleEditorEntityDataKeys.Email];
				return;
			}
			throw new SPException(SPResource.GetString("CantGetFullNameOrEmailFromLogin", new object[] { login }));
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x001A9CD8 File Offset: 0x001A7ED8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void GetFullNameandEmailfromLogin(SPGlobalAdmin globalAdmin, string login, out string displayName, out string email)
		{
			if (globalAdmin == null)
			{
				throw new ArgumentNullException("globalAdmin");
			}
			SPUtility.GetFullNameandEmailfromLogin(AuthenticationMode.Windows, globalAdmin.Request, login, out displayName, out email);
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x001A9CF8 File Offset: 0x001A7EF8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		private static void GetFullNameandEmailfromLogin(AuthenticationMode authMode, SPRequest request, string login, out string displayName, out string email)
		{
			if (AuthenticationMode.Windows == authMode)
			{
				SPUtility.GetNTFullNameandEmailfromLogin(request, login, out displayName, out email);
				return;
			}
			string[] array = login.Split(new char[] { ':' });
			if (array.Length != 2 || array[0] != Membership.Provider.Name)
			{
				throw new SPException(SPResource.GetString("CannotFindUser", new object[0]));
			}
			MembershipUser user = Membership.GetUser(array[1]);
			email = user.Email;
			displayName = user.UserName;
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x001A9D74 File Offset: 0x001A7F74
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public static string GetCurrentUserEmailAddresses()
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPUser currentUser = contextWeb.CurrentUser;
			if (currentUser == null)
			{
				return string.Empty;
			}
			return currentUser.Email ?? string.Empty;
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x001A9DAC File Offset: 0x001A7FAC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool TryGetCurrentSiteSubscriptionId(HttpContext context, out Guid siteSubscriptionId)
		{
			try
			{
				SPWeb spweb = SPControl.TryGetContextWeb(context);
				return SPUtility.TryGetCurrentSiteSubscriptionId(context, spweb, out siteSubscriptionId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22351950U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception thrown during TryGetCurrentSiteSubscriptionId: {0}", new object[] { ex });
			}
			siteSubscriptionId = Guid.Empty;
			return false;
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x001A9E10 File Offset: 0x001A8010
		internal static bool TryGetCurrentSiteSubscriptionId(HttpContext context, SPWeb web, out Guid siteSubscriptionId)
		{
			try
			{
				if (web != null)
				{
					if (web.Context != null && web.Context.SiteSubscription != null)
					{
						siteSubscriptionId = web.Context.SiteSubscription.Id;
						return true;
					}
					if (web.Site != null && web.Site.SiteSubscription != null)
					{
						siteSubscriptionId = web.Site.SiteSubscription.Id;
						return true;
					}
				}
				if (context != null && context.Items["HttpHandlerSPSiteSubscriptionId"] != null)
				{
					siteSubscriptionId = (Guid)context.Items["HttpHandlerSPSiteSubscriptionId"];
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22351951U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception thrown during TryGetCurrentSiteSubscriptionId: {0}", new object[] { ex });
			}
			siteSubscriptionId = Guid.Empty;
			return false;
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x001A9F04 File Offset: 0x001A8104
		private static string TryToAppendSlashToURL(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return url;
			}
			string text = url;
			string fileName = Path.GetFileName(text);
			if ((string.IsNullOrEmpty(fileName) || fileName.IndexOf('.') == -1) && !text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text += "/";
			}
			return text;
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x001A9F54 File Offset: 0x001A8154
		[ClientCallable]
		[ClientCallableMethod(Name = "CreateEmailBodyForInvitation", CacheReturnValue = false)]
		public static string CreateEmailBodyForInvitation(string pageAddress)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(pageAddress))
			{
				Uri uri = new Uri(pageAddress);
				string text = SPMobileUtility.GenerateExternalUrl(SPHttpUtility.UrlPathDecode(uri.AbsolutePath, true));
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append(text);
				}
				else
				{
					stringBuilder.Append(pageAddress);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x001A9FA8 File Offset: 0x001A81A8
		internal static void InitializePeopleEditor(PeopleEditor pkr, SPFieldUser fieldUser)
		{
			pkr.AllowEmpty = !fieldUser.Required;
			pkr.MultiSelect = fieldUser.AllowMultipleValues;
			SPGroup selectionGroupObject = fieldUser.SelectionGroupObject;
			string text = null;
			if (selectionGroupObject != null)
			{
				text = selectionGroupObject.Name;
			}
			if (!string.IsNullOrEmpty(text))
			{
				pkr.SharePointGroup = text;
			}
			pkr.SelectionSet = fieldUser.PrincipalAccountType;
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x001AA000 File Offset: 0x001A8200
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		public static string GetPeoplePickerURL([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFieldUser fieldUser)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (fieldUser == null)
			{
				throw new ArgumentNullException("fieldUser");
			}
			PeopleEditor peopleEditor = new PeopleEditor();
			SPUtility.InitializePeopleEditor(peopleEditor, fieldUser);
			string text = web.ServerRelativeUrl;
			if (!text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text += "/";
			}
			text = text + SPUtility.GetLayoutsFolder(web) + "/";
			return text + PickerDialog.GetPickerDialogPage(peopleEditor, typeof(PeoplePickerDialog), "", null, SPUtility.ContextImagesRoot + "ppeople.gif");
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x001AA094 File Offset: 0x001A8294
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		public static SPPrincipalInfo[] GetPrincipalsInGroup(SPWeb web, string input, int maxCount, out bool reachedMaxCount)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
			if (maxCount <= 0)
			{
				throw new ArgumentException();
			}
			reachedMaxCount = false;
			bool flag = false;
			if (web.Site == null || web.Site.WebApplication == null || web.Site.WebApplication.IisSettings == null)
			{
				throw new ArgumentNullException("web");
			}
			foreach (SPIisSettings spiisSettings in web.Site.WebApplication.IisSettings.Values)
			{
				if (spiisSettings.AuthenticationMode == AuthenticationMode.Windows)
				{
					flag = true;
					break;
				}
			}
			if (flag && SPUtility.ShouldUseSidResolver(input, web.Site.WebApplication, false))
			{
				try
				{
					SecurityIdentifier securityIdentifier = (SecurityIdentifier)new NTAccount(input).Translate(typeof(SecurityIdentifier));
					List<SPPrincipalInfo> principalsInSecurityGroup = SPUserUtility.GetPrincipalsInSecurityGroup(web, securityIdentifier, maxCount, out reachedMaxCount);
					return (principalsInSecurityGroup != null) ? principalsInSecurityGroup.ToArray() : null;
				}
				catch (IdentityNotMappedException)
				{
				}
				catch (Exception)
				{
				}
			}
			int num = input.IndexOf(':');
			if (num >= 0)
			{
				string text = input.Substring(0, num);
				string text2 = input.Substring(num + 1);
				if (text2.IndexOf(':') < 0)
				{
					List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
					try
					{
						SPClaimsAuthRoleProvider spclaimsAuthRoleProvider = null;
						if (SPClaimEncodingManager.IsEncodedClaim(input) && string.Equals(text, "c", StringComparison.OrdinalIgnoreCase) && (!Roles.Enabled || (Roles.Enabled && (spclaimsAuthRoleProvider = Roles.Providers[text] as SPClaimsAuthRoleProvider) != null)))
						{
							if (!Roles.Enabled)
							{
								spclaimsAuthRoleProvider = new SPClaimsAuthRoleProvider();
							}
							list.AddRange(spclaimsAuthRoleProvider.GetUsersInRole(web, text2, maxCount, out reachedMaxCount));
						}
						else
						{
							RoleProvider roleProvider = Roles.Providers[text];
							string[] usersInRole = roleProvider.GetUsersInRole(text2);
							int num2 = 0;
							foreach (string text3 in usersInRole)
							{
								SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(web, text3, SPPrincipalType.All, SPPrincipalSource.All, null, false);
								list.Add(spprincipalInfo);
								if (++num2 >= maxCount)
								{
									reachedMaxCount = true;
									break;
								}
							}
						}
						return list.ToArray();
					}
					catch (NotImplementedException)
					{
					}
					catch (NotSupportedException)
					{
					}
				}
			}
			foreach (object obj in web.SiteGroups)
			{
				SPGroup spgroup = (SPGroup)obj;
				if (string.Compare(spgroup.Name, input, true, CultureInfo.InvariantCulture) == 0)
				{
					return SPUserUtility.GetPrincipalsInLocalGroup(web, spgroup, maxCount, out reachedMaxCount).ToArray();
				}
			}
			return null;
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x001AA3A8 File Offset: 0x001A85A8
		[ClientCallableMethod(Name = "ExpandGroupsToPrincipals", OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static SPPrincipalInfo[] ExpandGroupsToPrincipalsUsingCurrentContext(string[] inputs, int maxCount)
		{
			SPWeb web = SPContext.Current.Web;
			if (web == null)
			{
				throw new SPException(SPResource.GetString("ContextWebNotFound", new object[0]));
			}
			if (inputs == null)
			{
				throw SPUtility.GetStandardArgumentNullException("inputs");
			}
			if (maxCount <= 0)
			{
				throw SPUtility.GetStandardArgumentException("maxCount");
			}
			Queue<SPPrincipalInfo> searchInputs = SPUtility.NormalizeUserInputsToPrincipals(web, inputs);
			Dictionary<string, SPPrincipalInfo> dictionary = new Dictionary<string, SPPrincipalInfo>();
			bool flag = false;
			while (searchInputs.Count > 0 && dictionary.Count < maxCount)
			{
				SPPrincipalInfo spprincipalInfo = searchInputs.Dequeue();
				if (spprincipalInfo.PrincipalType == SPPrincipalType.SharePointGroup || spprincipalInfo.PrincipalType == SPPrincipalType.SecurityGroup || spprincipalInfo.PrincipalType == SPPrincipalType.DistributionList)
				{
					SPPrincipalInfo[] array = null;
					int num = maxCount - dictionary.Count + 1;
					if (spprincipalInfo.PrincipalType == SPPrincipalType.SharePointGroup)
					{
						List<SPPrincipalInfo> list = null;
						try
						{
							list = SPUserUtility.GetPrincipalsInLocalGroup(web, web.SiteGroups.GetByIDNoThrow(spprincipalInfo.PrincipalId), num, out flag);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(6403205U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get results from GetPrincipalsInLocalGroup. LoginName: {0}, PrincipalId: {1}, Exception: {2}", new object[]
							{
								spprincipalInfo.LoginName,
								spprincipalInfo.PrincipalId,
								ex.ToString()
							});
						}
						if (list != null && list.Count > 0)
						{
							array = list.ToArray();
						}
					}
					else
					{
						try
						{
							array = SPUtility.GetPrincipalsInGroup(web, spprincipalInfo.LoginName, num, out flag);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(6403206U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get results from GetPrincipalsInGroup. LoginName: {0}, Exception: {1}", new object[]
							{
								spprincipalInfo.LoginName,
								ex2.ToString()
							});
						}
					}
					if (flag)
					{
						break;
					}
					if (array != null && array.Length > 0)
					{
						Array.ForEach<SPPrincipalInfo>(array, delegate(SPPrincipalInfo principal)
						{
							searchInputs.Enqueue(principal);
						});
					}
					else
					{
						dictionary[spprincipalInfo.LoginName] = spprincipalInfo;
					}
				}
				else
				{
					dictionary[spprincipalInfo.LoginName] = spprincipalInfo;
				}
			}
			if (flag || searchInputs.Count > 0)
			{
				ULS.SendTraceTag(6403207U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Number of expanded users by ExpandGroupsToPrincipals exceeded maximum count. inputs: {0}, maxCount: {1}", new object[]
				{
					string.Join(";#", inputs),
					maxCount
				});
				ClientServiceException ex3 = new ClientServiceException(SPResource.GetString("NumberOfExpandedUsersInGroupsLimitExceeded", new object[0]));
				ex3.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest)
				};
				throw new SPException(SPResource.GetString("NumberOfExpandedUsersInGroupsLimitExceeded", new object[0]), ex3);
			}
			return dictionary.Values.ToArray<SPPrincipalInfo>();
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x001AA65C File Offset: 0x001A885C
		private static Queue<SPPrincipalInfo> NormalizeUserInputsToPrincipals(SPWeb web, string[] inputs)
		{
			if (web == null)
			{
				throw new SPException(SPResource.GetString("ContextWebNotFound", new object[0]));
			}
			if (inputs == null)
			{
				throw SPUtility.GetStandardArgumentNullException("inputs");
			}
			Queue<SPPrincipalInfo> queue = new Queue<SPPrincipalInfo>();
			foreach (string text in inputs)
			{
				int num = -1;
				if (int.TryParse(text, out num) && num > 0)
				{
					SPPrincipal spprincipal = web.SiteGroups.GetByIDNoThrow(num) ?? web.SiteUsers.GetByIDNoThrow(num);
					SPPrincipalInfo spprincipalInfo;
					if (spprincipal != null && (spprincipalInfo = SPUtility.ResolvePrincipal(web, spprincipal.LoginName, spprincipal.PrincipalType, SPPrincipalSource.UserInfoList, null, false)) != null)
					{
						queue.Enqueue(spprincipalInfo);
					}
					else
					{
						ULS.SendTraceTag(6403208U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to resolve principal info. Input: {0}", new object[] { text });
					}
				}
				else
				{
					SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(web, text, SPPrincipalType.All, SPPrincipalSource.All, null, false);
					if (spprincipalInfo != null)
					{
						queue.Enqueue(spprincipalInfo);
					}
					else
					{
						ULS.SendTraceTag(6403209U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get result from ResolvePrincipal. Input: {0}", new object[] { text });
					}
				}
			}
			return queue;
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x001AA777 File Offset: 0x001A8977
		internal static string TryGetNT4StyleAccountName(string input)
		{
			return SPUtility.TryGetNT4StyleAccountName(input, null);
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x001AA780 File Offset: 0x001A8980
		internal static string TryGetNT4StyleAccountName(string input, SPWebApplication webApp)
		{
			if (string.IsNullOrEmpty(input) || input.IndexOf(':') >= 0 || input.IndexOf('\\') >= 0)
			{
				return input;
			}
			try
			{
				bool flag = false;
				if (webApp == null)
				{
					flag = true;
				}
				else
				{
					foreach (SPIisSettings spiisSettings in webApp.IisSettings.Values)
					{
						if (spiisSettings.AuthenticationMode == AuthenticationMode.Windows)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					string text = null;
					string text2 = null;
					SPAdvApi32.SID_NAME_USE sid_NAME_USE = SPAdvApi32.SID_NAME_USE.SidTypeInvalid;
					SecurityIdentifier securityIdentifier = (SecurityIdentifier)new NTAccount(input).Translate(typeof(SecurityIdentifier));
					byte[] array = new byte[securityIdentifier.BinaryLength];
					securityIdentifier.GetBinaryForm(array, 0);
					return PeopleEditor.GetAccountFromSid(array, out text, out text2, out sid_NAME_USE);
				}
			}
			catch (Exception)
			{
			}
			return input;
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x001AA878 File Offset: 0x001A8A78
		internal static IDictionary<int, SPPrincipalInfo> GetPrincipalInfoByIds(SPWeb web, IList<int> ids)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
			return SPUserUtility.GetPrincipalInfoByIds(web, ids, false);
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x001AA8B8 File Offset: 0x001A8AB8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string[] GetAcceptHeaderExtensions(SPWeb web)
		{
			if (web == null || web.Request == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.Request.GetAcceptHeaderExtensionsAsStringList(web.Site.CompatibilityLevel).ToUpper().Split(new char[] { ' ' });
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x001AA908 File Offset: 0x001A8B08
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void GetHtmlTranslateUrlFromExt(SPWeb web, string strExtension, out string strHandlerUrl)
		{
			if (web == null || web.Request == null)
			{
				throw new ArgumentNullException("web");
			}
			web.Request.GetHtmlTrUrlFromExt(strExtension, web.Site.CompatibilityLevel, out strHandlerUrl);
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x001AA938 File Offset: 0x001A8B38
		[ClientCallable]
		public static bool IsEmailServerSet(SPWeb web)
		{
			if (web == null || web.Site == null || web.Site.WebApplication == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.Site.WebApplication.IsEmailServerSet;
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x001AA974 File Offset: 0x001A8B74
		internal static void LoadDataTable(Type columns, ref object[,] objRawData, out DataTable dataTable)
		{
			dataTable = new DataTable();
			string[] names = Enum.GetNames(columns);
			int num = 0;
			foreach (string text in names)
			{
				dataTable.Columns.Add(text, objRawData[num, 0].GetType());
				num++;
			}
			for (int j = 0; j <= objRawData.GetUpperBound(1); j++)
			{
				ArrayList arrayList = new ArrayList();
				for (int k = 0; k <= objRawData.GetUpperBound(0); k++)
				{
					arrayList.Add(objRawData[k, j]);
				}
				dataTable.Rows.Add(arrayList.ToArray());
			}
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x001AAA24 File Offset: 0x001A8C24
		internal static void LoadDataTable(ref object[,] objRawData, ref DataTable dataTable, int maxRows)
		{
			if (maxRows < 0 || maxRows > objRawData.GetUpperBound(1) + 1)
			{
				maxRows = objRawData.GetUpperBound(1) + 1;
			}
			for (int i = 0; i < maxRows; i++)
			{
				ArrayList arrayList = new ArrayList();
				for (int j = 0; j <= objRawData.GetUpperBound(0); j++)
				{
					arrayList.Add(objRawData[j, i]);
				}
				dataTable.Rows.Add(arrayList.ToArray());
			}
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x001AAA98 File Offset: 0x001A8C98
		public static string TimeDeltaAsString(DateTime dtEarlierTime, DateTime dtLaterTime)
		{
			int num = Convert.ToInt32(Math.Round((dtLaterTime - dtEarlierTime).TotalMinutes));
			string text;
			if (num >= 0)
			{
				if (num < 90)
				{
					if (num > 1)
					{
						text = SPResource.GetString("MinutesAgo", new object[] { Convert.ToString(num) });
					}
					else
					{
						text = SPResource.GetString("MinuteAgo", new object[0]);
					}
				}
				else if (num < 2160)
				{
					text = SPResource.GetString("HoursAgo", new object[] { Convert.ToString(Convert.ToInt32(Math.Round((double)num / 60.0))) });
				}
				else if (num < 15840)
				{
					text = SPResource.GetString("DaysAgo", new object[] { Convert.ToString(Convert.ToInt32(Math.Round((double)num / 1440.0))) });
				}
				else if (num < 70560)
				{
					text = SPResource.GetString("WeeksAgo", new object[] { Convert.ToString(Convert.ToInt32(Math.Round((double)num / 10080.0))) });
				}
				else if (num < 788940)
				{
					text = SPResource.GetString("MonthsAgo", new object[] { Convert.ToString(Convert.ToInt32(Math.Round((double)num / 43200.0))) });
				}
				else
				{
					text = SPResource.GetString("YearsAgo", new object[] { Convert.ToString(Convert.ToInt32(Math.Round((double)num / 525960.0))) });
				}
			}
			else
			{
				text = SPResource.GetString("NoDate", new object[0]);
			}
			return text;
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x001AAC4F File Offset: 0x001A8E4F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static object GetWebContentIndexingTimestamps(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.GetWebContentIndexingTimestamps();
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x001AAC65 File Offset: 0x001A8E65
		public static string GetIncorrectUIVersionMessage(bool needNewUIVersion)
		{
			if (needNewUIVersion)
			{
				return SPResource.GetString("NeedsNewUIVersion", new object[0]);
			}
			return SPResource.GetString("NeedsOldUIVersion", new object[0]);
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x001AAC8C File Offset: 0x001A8E8C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string OriginalServerRelativeRequestUrl
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return null;
				}
				return httpContext.Request.RawUrl;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060018EF RID: 6383 RVA: 0x001AACB0 File Offset: 0x001A8EB0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string OriginalServerRelativeRequestPath
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return null;
				}
				return httpContext.Request.Path;
			}
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x001AACD4 File Offset: 0x001A8ED4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool IsDesignTimeRender()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				throw new InvalidOperationException();
			}
			if (SPContext.Current != null)
			{
				return SPContext.Current.IsDesignTime;
			}
			object obj = httpContext.Items["designRender"];
			return obj != null && (bool)obj;
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x001AAD20 File Offset: 0x001A8F20
		internal static void GetIconAndControl(SPWeb web, string strFileName, string strProgID, IconSize size, out string strIconUrl, out string strOpenControl)
		{
			string text;
			SPUtility.GetIconAndControl(web, strFileName, strProgID, size, out strIconUrl, out strOpenControl, out text);
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x001AAD3C File Offset: 0x001A8F3C
		internal static void GetIconAndControl(SPWeb web, SPResourcePath filePath, string strProgID, IconSize size, out string strIconUrl, out string strOpenControl)
		{
			string text;
			SPUtility.GetIconAndControl(web, filePath.DecodedUrl, strProgID, size, out strIconUrl, out strOpenControl, out text);
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x001AAD60 File Offset: 0x001A8F60
		internal static void GetIconAndControl(SPWeb web, string strFileName, string strProgID, IconSize size, out string strIconUrl, out string strOpenControl, out string strOpenApp)
		{
			if (string.IsNullOrEmpty(strFileName))
			{
				strIconUrl = string.Empty;
				strOpenControl = string.Empty;
				strOpenApp = string.Empty;
				return;
			}
			string text = strFileName;
			int num = text.LastIndexOf('.');
			if (num != -1)
			{
				text = text.Substring(num + 1);
			}
			web.Request.GetIcon(strProgID, text, web.Site.CompatibilityLevel, out strIconUrl, out strOpenControl);
			switch (size)
			{
			case IconSize.Size32:
				strIconUrl = "lg_" + strIconUrl;
				break;
			case IconSize.Size256:
				strIconUrl = "256_" + strIconUrl;
				break;
			}
			strOpenApp = new DdwRuntime
			{
				Wp = new DataFormWebPart()
			}.MapToApp(strProgID, text);
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x001AAE18 File Offset: 0x001A9018
		internal static string GetFileType(string progId, string url)
		{
			string text = url;
			if (progId == null)
			{
				progId = string.Empty;
			}
			int num = url.LastIndexOf('.');
			if (num != -1)
			{
				text = url.Substring(num + 1);
			}
			DdwRuntime ddwRuntime = new DdwRuntime();
			return ddwRuntime.MapToApp(progId, text);
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x001AAE58 File Offset: 0x001A9058
		internal static NameValueCollection HtmlProgMap
		{
			get
			{
				if (SPUtility._htmlProgMap == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPUtility._htmlProgMap == null)
						{
							SPUtility.InitializeHtmlTransinfo();
						}
					}
				}
				return SPUtility._htmlProgMap;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x001AAEA0 File Offset: 0x001A90A0
		internal static NameValueCollection HandleUrlMap
		{
			get
			{
				if (SPUtility._handleUrlMap == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPUtility._handleUrlMap == null)
						{
							SPUtility.InitializeHtmlTransinfo();
						}
					}
				}
				return SPUtility._handleUrlMap;
			}
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x001AAEE8 File Offset: 0x001A90E8
		internal static string HtmlTransProgIdFromFileName(string attachmentFileName)
		{
			if (!string.IsNullOrEmpty(attachmentFileName))
			{
				int num = attachmentFileName.LastIndexOf(".", StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					string text = attachmentFileName.Substring(num + 1);
					if (!string.IsNullOrEmpty(text))
					{
						return SPUtility.HtmlTransProgID(text);
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x001AAF2C File Offset: 0x001A912C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string HtmlTransProgID(string szExt)
		{
			try
			{
				string text = SPUtility.HtmlProgMap[szExt];
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			catch (Exception)
			{
			}
			return string.Empty;
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x001AAF70 File Offset: 0x001A9170
		internal static string HtmlTransHandleUrl(string szExt)
		{
			try
			{
				string text = SPUtility.HandleUrlMap[szExt];
				if (!string.IsNullOrEmpty(text))
				{
					return "TRUE";
				}
			}
			catch (Exception)
			{
			}
			return "FALSE";
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x001AAFB8 File Offset: 0x001A91B8
		private static void InitializeHtmlTransinfo()
		{
			try
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StreamReader(SPUtility.HtmlTransinfoPath));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				SPUtility._htmlProgMap = new NameValueCollection();
				SPUtility._handleUrlMap = new NameValueCollection();
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.LocalName == "Mapping")
					{
						string text = null;
						string text2 = null;
						string text3 = null;
						if (xmlTextReader.MoveToAttribute("Extension"))
						{
							text = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("HandlerUrl"))
						{
							text2 = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("ProgId"))
						{
							text3 = xmlTextReader.Value;
						}
						if (!string.IsNullOrEmpty(text))
						{
							if (!string.IsNullOrEmpty(text3))
							{
								SPUtility._htmlProgMap[text] = text3;
							}
							if (!string.IsNullOrEmpty(text2))
							{
								SPUtility._handleUrlMap[text] = text2;
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060018FB RID: 6395 RVA: 0x001AB09C File Offset: 0x001A929C
		private static string HtmlTransinfoPath
		{
			get
			{
				return SPUtility.GetVersionedGenericSetupPath("template\\xml", SPUtility.ContextCompatibilityLevel) + "\\htmltransinfo.xml";
			}
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x001AB0B8 File Offset: 0x001A92B8
		public static string MapToIcon(SPWeb web, string strFileName, string strProgID)
		{
			string text;
			string text2;
			SPUtility.GetIconAndControl(web, strFileName, strProgID, IconSize.Size16, out text, out text2);
			return text;
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x001AB0D4 File Offset: 0x001A92D4
		internal static string MapToIcon(SPWeb web, SPResourcePath filePath, string strProgID)
		{
			string text;
			string text2;
			SPUtility.GetIconAndControl(web, filePath, strProgID, IconSize.Size16, out text, out text2);
			return text;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x001AB0F0 File Offset: 0x001A92F0
		public static string MapToIcon(SPWeb web, string strFileName, string strProgID, IconSize size)
		{
			string text;
			string text2;
			SPUtility.GetIconAndControl(web, strFileName, strProgID, size, out text, out text2);
			return text;
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x001AB10C File Offset: 0x001A930C
		public static string MapToControl(SPWeb web, string strFileName, string strProgID)
		{
			string text;
			string text2;
			SPUtility.GetIconAndControl(web, strFileName, strProgID, IconSize.Size16, out text, out text2);
			return text2;
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x001AB128 File Offset: 0x001A9328
		public static string MapToApp(SPWeb web, string strFileName, string strProgID)
		{
			string text;
			string text2;
			string text3;
			SPUtility.GetIconAndControl(web, strFileName, strProgID, IconSize.Size16, out text, out text2, out text3);
			return text3;
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x001AB148 File Offset: 0x001A9348
		public static string MapToServerFileRedirect(SPWeb web, string strFileName, string strProgId)
		{
			return SPUtility.MapToServerFileRedirect(web, strFileName, strProgId, null, false, -1);
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x001AB168 File Offset: 0x001A9368
		public static string GetServerFileRedirectForLinking(SPWeb web, string strFileName, string strProgId)
		{
			string text = SPUtility.MapToServerFileRedirect(web, strFileName, strProgId, null, false, -1);
			return SPUtility.GetServerFileRedirectForLinkingInternal(web, text, strFileName);
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x001AB194 File Offset: 0x001A9394
		public static string GetServerFileRedirectForLinking(SPWeb web, SPResourcePath fileName, string strProgId)
		{
			string text = SPUtility.MapToServerFileRedirect(web, fileName, strProgId, null, false, -1);
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			string text2 = null;
			if (fileName != null)
			{
				text2 = SPHttpUtility.UrlPathEncode(fileName.DecodedUrl, false);
			}
			return SPUtility.GetServerFileRedirectForLinkingInternal(web, text, text2);
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x001AB1E0 File Offset: 0x001A93E0
		private static string GetServerFileRedirectForLinkingInternal(SPWeb web, string strServerFileRedirect, string strFileName)
		{
			if ((!SPUtility.DurableLinksEnabled() || web.Site.CompatibilityLevel < 15) && !string.IsNullOrEmpty(strServerFileRedirect))
			{
				int num = strFileName.IndexOf("?", StringComparison.Ordinal);
				if (num != -1)
				{
					return strServerFileRedirect;
				}
				num = strFileName.IndexOf("://", StringComparison.Ordinal);
				if (num != -1)
				{
					strServerFileRedirect = strFileName + "?Web=1";
				}
				else
				{
					strServerFileRedirect = web.Site.MakeFullUrl(strFileName) + "?Web=1";
				}
			}
			return strServerFileRedirect;
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x001AB258 File Offset: 0x001A9458
		internal static string GetServerFileRedirectForHtmlRender(SPWeb web, string strFileName, string strHTMLFileType, string strProgId, Guid uniqueId, bool bNoExecute)
		{
			string text = SPUtility.GetServerFileRedirectForLinking2(web, strFileName, strHTMLFileType, strProgId, uniqueId, true);
			if (string.IsNullOrEmpty(text))
			{
				int num = strFileName.IndexOf("?", StringComparison.Ordinal);
				if (num != -1)
				{
					return text;
				}
				if (!web.IsSafeForBuildProvider(strFileName, bNoExecute))
				{
					text = "1" + SPUtility.ConstructDownloadAspxUrl(web, uniqueId);
				}
			}
			return text;
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x001AB2AC File Offset: 0x001A94AC
		internal static string ConstructDownloadAspxUrl(SPWeb web, Guid uniqueId)
		{
			string text = SPUtility.DetermineLayoutsUrl(web, null, false, true);
			return SPUtilityInternal.AppendQueryParametersToUrl(SPUrlUtility.CombineUrl(text, "download.aspx"), new List<string> { "UniqueId" }, new NameValueCollection { 
			{
				"UniqueId",
				uniqueId.ToString("B")
			} });
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x001AB304 File Offset: 0x001A9504
		internal static string GetServerFileRedirectForLinking2(SPWeb web, string strFileName, string strHTMLFileType, string strProgId, Guid uniqueId, bool bForHtmlRender)
		{
			string text = SPUtility.MapToServerFileRedirect(web, strFileName, strHTMLFileType, new Guid?(uniqueId), bForHtmlRender, -1);
			return SPUtility.GetServerFileRedirectForLinking2Internal(web, text, strFileName, uniqueId, strHTMLFileType, strProgId, bForHtmlRender, null);
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x001AB33C File Offset: 0x001A953C
		internal static string GetServerFileRedirectForLinking2(SPWeb web, SPResourcePath fileName, string strHTMLFileType, string strProgId, Guid uniqueId, bool bForHtmlRender, DefaultItemOpen? defaultItemOpen = null)
		{
			string text = SPUtility.MapToServerFileRedirect(web, fileName, strHTMLFileType, new Guid?(uniqueId), bForHtmlRender, -1);
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			string text2 = null;
			if (fileName != null)
			{
				text2 = SPHttpUtility.UrlPathEncode(fileName.DecodedUrl, false);
			}
			return SPUtility.GetServerFileRedirectForLinking2Internal(web, text, text2, uniqueId, strHTMLFileType, strProgId, bForHtmlRender, defaultItemOpen);
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x001AB390 File Offset: 0x001A9590
		private static string GetServerFileRedirectForLinking2Internal(SPWeb web, string strServerFileRedirect, string strFileName, Guid uniqueId, string strHTMLFileType, string strProgId, bool bForHtmlRender, DefaultItemOpen? defaultItemOpen = null)
		{
			if (strHTMLFileType == null)
			{
				strHTMLFileType = string.Empty;
			}
			if (strProgId == null)
			{
				strProgId = string.Empty;
			}
			if (!string.IsNullOrEmpty(strServerFileRedirect) && strHTMLFileType == strProgId && strServerFileRedirect.IndexOf("/FormServer.aspx?", StringComparison.OrdinalIgnoreCase) == -1)
			{
				int num = strFileName.IndexOf("?", StringComparison.Ordinal);
				if (num != -1)
				{
					return strServerFileRedirect;
				}
				num = strFileName.IndexOf("://", StringComparison.Ordinal);
				if (num != -1)
				{
					strServerFileRedirect = strFileName;
				}
				else
				{
					strServerFileRedirect = web.Site.MakeFullUrl(strFileName);
				}
				if (defaultItemOpen != DefaultItemOpen.PreferClient)
				{
					strServerFileRedirect = strServerFileRedirect + "?d=w" + uniqueId.ToString("N");
				}
				if (bForHtmlRender)
				{
					strServerFileRedirect = "1" + strServerFileRedirect;
				}
			}
			return strServerFileRedirect;
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x001AB458 File Offset: 0x001A9658
		internal static Guid GetUniqueIdFromLinkingUrl(string strLinkingUrl)
		{
			NameValueCollection paramsFromUrlString = SPUtility.GetParamsFromUrlString(strLinkingUrl);
			if (paramsFromUrlString == null)
			{
				return Guid.Empty;
			}
			string text = paramsFromUrlString["d"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && text.Length == 33 && text.Substring(0, 1).ToLowerInvariant() == "w" && SPUtility.TryParseGuid(text.Substring(1), out guid))
			{
				return guid;
			}
			return Guid.Empty;
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x001AB4C4 File Offset: 0x001A96C4
		public static string MapToServerFileRedirect(SPWeb web, string strFileName, string strProgId, int redirect)
		{
			return SPUtility.MapToServerFileRedirect(web, strFileName, strProgId, null, false, redirect);
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x001AB4E4 File Offset: 0x001A96E4
		internal static string MapToServerFileRedirect(SPWeb web, string strFileName, string strProgId, Guid? uniqueId, bool bForHtmlRender, int redirect)
		{
			if (web == null || web.Request == null)
			{
				throw new ArgumentNullException("web");
			}
			Guid guid = Guid.Empty;
			if (uniqueId != null)
			{
				guid = uniqueId.Value;
			}
			string text;
			web.Request.GetServerFileRedirect(SPUtility.ContextCompatibilityLevel, strProgId, strFileName, web.Url, bForHtmlRender, redirect, web.Site.WebApplication.UseClaimsAuthentication, guid, out text);
			return text;
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x001AB550 File Offset: 0x001A9750
		internal static string MapToServerFileRedirect(SPWeb web, SPResourcePath fileName, string strProgId, Guid? uniqueId, bool bForHtmlRender, int redirect)
		{
			if (web == null || web.Request == null)
			{
				throw new ArgumentNullException("web");
			}
			Guid guid = Guid.Empty;
			if (uniqueId != null)
			{
				guid = uniqueId.Value;
			}
			string text;
			web.Request.GetServerFileRedirectUsingPath(SPUtility.ContextCompatibilityLevel, strProgId, SPResourcePath.ToStorePath(fileName), SPResourcePath.ToStorePath(web.Path), bForHtmlRender, redirect, web.Site.WebApplication.UseClaimsAuthentication, guid, out text);
			return text;
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x001AB5C4 File Offset: 0x001A97C4
		public static string MapToServerFileRedirect(string webUrl, int compatibilityLevel, string strFileName, string strProgId, Guid? uniqueId, bool bForHtmlRender, int redirect)
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				throw new InvalidOperationException(SPResource.GetString("MapToServerFileRedirectMissingContextExceptionMessage", new object[0]));
			}
			SPWeb web = SPContext.Current.Web;
			if (web.Request == null)
			{
				throw new InvalidOperationException(SPResource.GetString("MapToServerFileRedirectMissingSPRequestExceptionMessage", new object[0]));
			}
			Guid guid = Guid.Empty;
			if (uniqueId != null)
			{
				guid = uniqueId.Value;
			}
			string text;
			web.Request.GetServerFileRedirect(compatibilityLevel, strProgId, strFileName, webUrl, bForHtmlRender, redirect, web.Site.WebApplication.UseClaimsAuthentication, guid, out text);
			return text;
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x001AB664 File Offset: 0x001A9864
		internal static bool DurableLinksEnabled()
		{
			bool flag = true;
			if (SPContext.Current != null)
			{
				flag = !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DisableDurableLinks);
			}
			return flag;
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x001AB68C File Offset: 0x001A988C
		internal static bool ImprovedDurableLinksEnabled()
		{
			bool flag = true;
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableImprovedDurableLinks))
			{
				return true;
			}
			if (SPContext.Current != null)
			{
				flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ImprovedDurableLinks);
			}
			return flag;
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x001AB6C0 File Offset: 0x001A98C0
		internal static bool RemoveIETrustZoneEnabled(SPList list)
		{
			bool flag = false;
			if (SPContext.Current != null && list != null)
			{
				flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RemoveIETrustZone) && list.BaseType == SPBaseType.DocumentLibrary && list.BaseTemplate != SPListTemplateType.WebPageLibrary;
			}
			return flag;
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x001AB705 File Offset: 0x001A9905
		internal static bool Block14ModeSite()
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.Block14ModeSite);
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x001AB711 File Offset: 0x001A9911
		public static Pair MapWebToIcon(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPUtility.MapWebToIcon(web.WebTemplateId, web.Configuration, (int)web.MeetingCount);
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x001AB738 File Offset: 0x001A9938
		internal static Pair MapWebToIcon(int templateId, short provisionConfig, int meetingCount)
		{
			bool flag = templateId == 1 && provisionConfig == 2;
			bool flag2 = templateId == 2;
			string text;
			string text2;
			if (flag2)
			{
				if (meetingCount == -1)
				{
					text = "recurmtg.gif";
					text2 = SPResource.GetString("RecurringMeetingTooltip", new object[0]);
				}
				else if (meetingCount > 1)
				{
					text = "mtgicon.gif";
					text2 = SPResource.GetString("MultipleMeetingTooltip", new object[0]);
				}
				else if (meetingCount == 1)
				{
					text = "mtgicon.gif";
					text2 = SPResource.GetString("SingleMeetingTooltip", new object[0]);
				}
				else
				{
					text = "mtgicon.gif";
					text2 = SPResource.GetString("EmptyMeetingTooltip", new object[0]);
				}
			}
			else if (flag)
			{
				text = "istdw.png";
				text2 = SPResource.GetString("DWSTooltip", new object[0]);
			}
			else
			{
				text = "SharePointFoundation16.png";
				text2 = SPResource.GetString("STSTooltip", new object[0]);
			}
			return new Pair(text, text2);
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x001AB808 File Offset: 0x001A9A08
		internal static bool ProcessAttachmentUpload(SPList list, SPListItem listItem, HttpFileCollection uploadedFiles, string attachmentIDs)
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPResource.GetString("AttachmentFileFailedPrologue", new object[0]));
			bool flag2;
			bool flag3;
			if (!SPKillSwitch.IsActivated(SPUtility.DeleteAttachmentsBeforeAddKillSwitch, "3/22/2017", "Delete the attachments before adding."))
			{
				flag2 = SPUtility.ProcessAttachmentDelete(list, listItem, attachmentIDs);
				flag3 = SPUtility.ProcessAttachmentAdd(list, listItem, uploadedFiles, ref flag, ref stringBuilder);
			}
			else
			{
				flag3 = SPUtility.ProcessAttachmentAdd(list, listItem, uploadedFiles, ref flag, ref stringBuilder);
				flag2 = SPUtility.ProcessAttachmentDelete(list, listItem, attachmentIDs);
			}
			if (flag)
			{
				throw new InvalidOperationException(stringBuilder.ToString());
			}
			return flag3 || flag2;
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x001AB894 File Offset: 0x001A9A94
		private static bool ProcessAttachmentAdd(SPList list, SPListItem listItem, HttpFileCollection uploadedFiles, ref bool bAttachmentError, ref StringBuilder sbAttachmentError)
		{
			bool flag = false;
			if (uploadedFiles.Count > 0)
			{
				for (int i = 0; i < uploadedFiles.Count; i++)
				{
					HttpPostedFile httpPostedFile = uploadedFiles[i];
					if (!string.IsNullOrEmpty(httpPostedFile.FileName))
					{
						if (httpPostedFile.ContentLength <= 0)
						{
							bAttachmentError = true;
							sbAttachmentError.Append(SPResource.GetString("AttachmentFileNotFound", new object[] { httpPostedFile.FileName }));
						}
						else
						{
							int num = httpPostedFile.FileName.LastIndexOf('.') + 1;
							if (num > 0 && num < httpPostedFile.FileName.Length)
							{
								string text = httpPostedFile.FileName.Substring(num);
								if (list.ParentWeb.Site.WebApplication.BlockedFileExtensions.Contains(text))
								{
									bAttachmentError = true;
									sbAttachmentError.Append(SPResource.GetString("AttachmentFileBlocked", new object[] { httpPostedFile.FileName }));
									goto IL_01EC;
								}
							}
							byte[] array = new byte[httpPostedFile.ContentLength];
							int num2 = httpPostedFile.InputStream.Read(array, 0, httpPostedFile.ContentLength);
							if (num2 != httpPostedFile.ContentLength)
							{
								bAttachmentError = true;
								sbAttachmentError.Append(SPResource.GetString("CouldNotUploadFile", new object[] { httpPostedFile.FileName }));
							}
							else
							{
								string text2 = httpPostedFile.FileName;
								if (!SPKillSwitch.IsActivated(SPUtility.UseAttachmentLeafnameKillSwitch, "03/22/2017", "Porting fix for Office15:3511984."))
								{
									int num3 = text2.LastIndexOf('\\');
									if (num3 >= 0)
									{
										text2 = text2.Substring(num3 + 1);
									}
									if (!SPUrlUtility.IsLegalFileName(text2))
									{
										bAttachmentError = true;
										sbAttachmentError.Append(SPResource.GetString("InvalidFileOrFolderName", new object[] { httpPostedFile.FileName }));
										goto IL_01EC;
									}
								}
								if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
								{
									listItem.Attachments.Add(SPResourcePath.FromDecodedUrl(text2), array);
								}
								else
								{
									listItem.Attachments.Add(text2, array);
								}
								flag = true;
							}
						}
					}
					IL_01EC:;
				}
			}
			return flag;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x001ABAA0 File Offset: 0x001A9CA0
		private static bool ProcessAttachmentDelete(SPList list, SPListItem listItem, string attachmentIDs)
		{
			bool flag = false;
			if (attachmentIDs != null && attachmentIDs.Length > 0)
			{
				char[] array = new char[] { ';' };
				string[] array2 = attachmentIDs.Split(array);
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i].Length != 0)
					{
						if (list.ParentWeb.Site.WebApplication.RecycleBinEnabled)
						{
							listItem.Attachments.Recycle(new Guid(array2[i]));
						}
						else
						{
							listItem.Attachments.Delete(new Guid(array2[i]));
						}
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x001ABB30 File Offset: 0x001A9D30
		internal static string GetImnPawnHtml(string sip, string email)
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,userinfo_schema_nopresenceinfo;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
			return SPUtility.GetImnPawnHtml(sip, email, localizedString, SPFieldUser.UserPictureSize.None, false);
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x001ABB68 File Offset: 0x001A9D68
		internal static string GetImnPawnHtml(string sip, string email, string alt, SPFieldUser.UserPictureSize picSize, bool fHideImage)
		{
			bool isCompatibilityLevel15Up = SPUtility.IsCompatibilityLevel15Up;
			string imageUrlWithRevision = SPUtility.GetImageUrlWithRevision("/" + SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "images/spimn.png"));
			string imageUrlWithRevision2 = SPUtility.GetImageUrlWithRevision("/" + SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "images/blank.gif"));
			string text = imageUrlWithRevision2;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			string text6 = string.Empty;
			string text7 = "ms-spimn-img";
			string text8 = "ms-spimn-presenceWrapper";
			string text9 = "ms-imnlink";
			int num = Interlocked.Increment(ref SPUtility.s_ImnId);
			if (fHideImage)
			{
				text7 = "ms-hide";
				text3 = "tabIndex='-1'";
			}
			else
			{
				int num2;
				int num3;
				if (picSize != SPFieldUser.UserPictureSize.None)
				{
					num2 = (int)picSize;
					if (picSize == SPFieldUser.UserPictureSize.Size_72px)
					{
						num3 = 8;
					}
					else
					{
						num3 = 5;
					}
				}
				else
				{
					num2 = (isCompatibilityLevel15Up ? 10 : 12);
					num3 = num2;
					text8 += (isCompatibilityLevel15Up ? " ms-imnImg" : "");
				}
				if (isCompatibilityLevel15Up)
				{
					text7 += string.Format(CultureInfo.CurrentUICulture, " ms-spimn-presence-disconnected-{0}x{1}x32", new object[] { num3, num2 });
					text8 += string.Format(CultureInfo.CurrentUICulture, " ms-spimn-imgSize-{0}x{1}", new object[] { num3, num2 });
					text4 = string.Format(CultureInfo.CurrentUICulture, "<span class='{0}'>", new object[] { text8 });
					text5 = "<span class='ms-imnSpan'>";
					text6 = "</span>";
					text9 += " ms-spimn-presenceLink";
					text = imageUrlWithRevision;
				}
				else
				{
					text2 = string.Concat(new object[] { "style='border:none; height:", num2, "px; width: ", num3, "px'" });
				}
			}
			if (!string.IsNullOrEmpty(sip))
			{
				StringBuilder stringBuilder = new StringBuilder(512);
				stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, SPUtility.ImnPawnHtml, new object[] { text5, text9, text3, text4, text7, text, text2 }));
				stringBuilder.Append(alt);
				stringBuilder.Append("' sip='");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(sip));
				stringBuilder.Append("' id='imn_");
				stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(",type=sip'/>");
				stringBuilder.Append(text6);
				stringBuilder.Append("</a>");
				stringBuilder.Append(text6);
				return stringBuilder.ToString();
			}
			if (string.IsNullOrEmpty(email))
			{
				return string.Format(CultureInfo.CurrentUICulture, "<span class='ms-spimn-presenceLink'>{0}<img class='{1}' src='{2}' {3} alt='' />{4}</span>", new object[] { text4, text7, text, text2, text6 });
			}
			StringBuilder stringBuilder2 = new StringBuilder(512);
			stringBuilder2.Append(string.Format(CultureInfo.CurrentUICulture, SPUtility.ImnPawnHtml, new object[] { text5, text9, text3, text4, text7, text, text2 }));
			stringBuilder2.Append(alt);
			stringBuilder2.Append("' sip='");
			stringBuilder2.Append(SPHttpUtility.HtmlEncode(email));
			stringBuilder2.Append("' id='imn_");
			stringBuilder2.Append(num.ToString(CultureInfo.InvariantCulture));
			stringBuilder2.Append(",type=smtp'/>");
			stringBuilder2.Append(text6);
			stringBuilder2.Append("</a>");
			stringBuilder2.Append(text6);
			return stringBuilder2.ToString();
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x001ABF3F File Offset: 0x001AA13F
		internal static string GetEmptyImnPawnHtml()
		{
			return SPUtility.GetImnPawnHtml(null, null, null, SPFieldUser.UserPictureSize.None, false);
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x001ABF4C File Offset: 0x001AA14C
		internal static object[,] ArrayFromHashtable(Hashtable hashtable)
		{
			if (hashtable == null)
			{
				return null;
			}
			int num = 0;
			object[,] array = new object[2, hashtable.Count];
			IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				array[0, num] = enumerator.Key;
				array[1, num] = enumerator.Value;
				num++;
			}
			return array;
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x001ABFA0 File Offset: 0x001AA1A0
		internal static Hashtable HashtableFromArray(object o)
		{
			Hashtable hashtable = new Hashtable();
			if (o != null && o.GetType().IsArray && 2 == ((Array)o).Rank)
			{
				object[,] array = (object[,])o;
				int upperBound = array.GetUpperBound(1);
				for (int i = 0; i <= upperBound; i++)
				{
					object obj = array[0, i];
					if (obj != null && obj.GetType() == typeof(string))
					{
						object obj2 = array[1, i];
						if (obj2 != null && obj2.GetType() == typeof(ulong))
						{
							long num = (long)((ulong)obj2);
							if (num < 599266080000000000L)
							{
								num = 599266080000000000L;
							}
							obj2 = new DateTime(num);
						}
						hashtable[obj] = obj2;
					}
				}
			}
			return hashtable;
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x001AC084 File Offset: 0x001AA284
		internal static StringDictionary StringDictionaryFromArray(object o)
		{
			StringDictionary stringDictionary = new StringDictionary();
			if (o != null && o.GetType().IsArray && 2 == ((Array)o).Rank)
			{
				object[,] array = (object[,])o;
				int upperBound = array.GetUpperBound(1);
				for (int i = 0; i <= upperBound; i++)
				{
					object obj = array[0, i];
					if (obj != null && obj.GetType() == typeof(string))
					{
						object obj2 = array[1, i];
						string text = (string)obj;
						string text2 = (string)obj2;
						stringDictionary[text] = text2;
					}
				}
			}
			return stringDictionary;
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x001AC120 File Offset: 0x001AA320
		internal static void UpdateArrayFromHashtable(ref object o, Hashtable ht)
		{
			if (ht == null)
			{
				return;
			}
			Hashtable hashtable = new Hashtable();
			int num = 0;
			object[,] array;
			int num2;
			if (o == null)
			{
				array = null;
				num2 = -1;
			}
			else
			{
				if (!o.GetType().IsArray || 2 != ((Array)o).Rank)
				{
					return;
				}
				array = (object[,])o;
				num2 = array.GetUpperBound(1);
			}
			for (int i = 0; i <= num2; i++)
			{
				object obj = array[0, i];
				if (obj != null && obj.GetType() == typeof(string))
				{
					hashtable.Add(obj, i);
					if (!ht.ContainsKey(obj))
					{
						num++;
					}
				}
			}
			object[,] array2 = new object[3, ht.Count + num];
			int num3 = 0;
			IDictionaryEnumerator dictionaryEnumerator = ht.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				if (dictionaryEnumerator.Key.GetType() != typeof(string))
				{
					throw new SPInvalidPropertyException(SPResource.GetString("InvalidPropertyNameType", new object[0]), dictionaryEnumerator.Key.ToString());
				}
				string text = (string)dictionaryEnumerator.Key;
				if (string.IsNullOrEmpty(text) || text[0] == ' ' || text[0] == '\t')
				{
					throw new SPInvalidPropertyException(SPResource.GetString("InvalidPropertyName", new object[0]), text);
				}
				int num4;
				if (hashtable.ContainsKey(text))
				{
					num4 = (int)array[2, (int)hashtable[text]];
					if (num4 == 0 && dictionaryEnumerator.Value != null && dictionaryEnumerator.Value is string)
					{
						num4 = 1;
					}
					hashtable.Remove(text);
				}
				else if (dictionaryEnumerator.Value != null && dictionaryEnumerator.Value is string)
				{
					num4 = 1;
				}
				else
				{
					num4 = 0;
				}
				object obj2 = dictionaryEnumerator.Value;
				if (obj2 != null)
				{
					Type type = obj2.GetType();
					if (type == typeof(long))
					{
						type = typeof(int);
					}
					else if (type == typeof(DateTime))
					{
						long ticks = ((DateTime)obj2).Ticks;
						if (ticks < 599266080000000000L)
						{
							throw new SPInvalidPropertyException(SPResource.GetString("InvalidTimePropertyValue", new object[0]), text);
						}
						obj2 = (ulong)ticks;
					}
					else if (type != typeof(string) && type != typeof(int) && type != typeof(bool))
					{
						throw new SPInvalidPropertyException(SPResource.GetString("InvalidPropertyValue", new object[0]), text);
					}
					if (type == typeof(bool) && (num4 == 5 || num4 == 0))
					{
						obj2 = obj2.ToString().ToUpperInvariant();
					}
					if (num4 > 0 && num4 < SPUtility.ObjectType.Length && SPUtility.ObjectType[num4] != type)
					{
						int num5;
						if (type == typeof(string) && SPUtility.ObjectType[num4] == typeof(int) && int.TryParse(obj2.ToString(), out num5))
						{
							obj2 = num5;
							type = SPUtility.ObjectType[num4];
						}
						else if (type == typeof(int) && SPUtility.ObjectType[num4] == typeof(string))
						{
							obj2 = obj2.ToString();
							type = SPUtility.ObjectType[num4];
						}
						else
						{
							if (SPKillSwitch.IsActivated(SPUtility.ContinueForTypeMismatchKillSwitch, "03/15/2017", "Do not throw when type mismatch.") || !(type == typeof(string)) || !(SPUtility.ObjectType[num4] == typeof(int)) || !string.IsNullOrEmpty(obj2.ToString()))
							{
								ULS.SendTraceTag(22087491U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "InvalidPropertyType. Key: {0}, expected type {1}, Actual Type {2} ", new object[]
								{
									text,
									SPUtility.ObjectType[num4].ToString(),
									type.ToString()
								});
								throw new SPInvalidPropertyException(SPResource.GetString("InvalidPropertyType", new object[] { text }), text);
							}
							obj2 = obj2.ToString();
							num4 = 1;
							type = SPUtility.ObjectType[num4];
						}
					}
				}
				array2[0, num3] = text;
				array2[1, num3] = obj2;
				array2[2, num3] = num4;
				num3++;
			}
			dictionaryEnumerator = hashtable.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				array2[0, num3] = dictionaryEnumerator.Key;
				array2[1, num3] = null;
				array2[2, num3] = 0;
				num3++;
			}
			o = array2;
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x001AC5F6 File Offset: 0x001AA7F6
		public static DateTime GetServerNow(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.ServerNow;
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x001AC60C File Offset: 0x001AA80C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetExpandedWeeks(HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			string text = SPRequestParameterUtility.GetValue<string>(request, "ExpandedWeeks", SPRequestParameterSource.Form);
			if (text != null)
			{
				text = ((text.Length > 7) ? text.Substring(0, 7) : text);
				if (!SPUtility.IsValidStringInput("^[01]*$", text))
				{
					return null;
				}
			}
			return text;
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x001AC65C File Offset: 0x001AA85C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetViewType(HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			string text = SPRequestParameterUtility.GetValue<string>(request, "CalendarPeriod", SPRequestParameterSource.Form);
			if (string.IsNullOrEmpty(text))
			{
				text = SPRequestParameterUtility.GetValue<string>(request, "CalendarPeriod");
			}
			if (text != null)
			{
				text = text.ToLower();
			}
			return text;
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x001AC6A3 File Offset: 0x001AA8A3
		internal static bool IsNoScriptEnabled(SPSite site)
		{
			return (site.DenyPermissionsMask & SPBasePermissions.AddAndCustomizePages) == SPBasePermissions.AddAndCustomizePages;
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x001AC6BC File Offset: 0x001AA8BC
		internal static bool CheckSPMountPointSecurity(bool bThrow = false, bool bypassNoScriptCheck = false)
		{
			SPContext spcontext = SPContext.Current;
			bool flag2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CheckSPMountPointSecurity", TaggingUtilities.ReserveTag(6046340U), TaggingUtilities.ReserveTag(6046341U), TaggingUtilities.ReserveTag(6046342U), SPLogType.Engagement, null))
			{
				try
				{
					if (spcontext == null)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "MountPoint security error: spContext is null. QueryString:({0})", new object[] { (HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query) });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046346U), text, null);
						throw new SPException("MountPoint security error: spContext is null");
					}
					if (HttpContext.Current != null && SPApplicationRequestHelper.IsOAuthRequest(HttpContext.Current))
					{
						ULS.SendTraceTag(19486918U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "CheckSPMountPointSecurity: HttpContext.Current is marked as an OAuth request. Bypassing NoScript check.");
						spreliabilityMonitor.Success(null);
						return true;
					}
					bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowUnSafeRemoteWebs);
					if (spcontext.Web == null || spcontext.Web.Site == null)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "MountPoint security error: AllowUnSafeRemoteWebs is off and host web isn't a personal site. QueryString:({0})", new object[] { (HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query) });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046344U), text2, null);
						throw new SPException("MountPoint security error: AllowUnSafeRemoteWebs is off and host web isn't a personal site.", -2130575138);
					}
					ULS.SendTraceTag(16843281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CheckSPMountPointSecurity - Current web template : {0}, ByPassNoScriptCheck : {1}", new object[]
					{
						spcontext.Web.WebTemplate,
						bypassNoScriptCheck
					});
					if (!flag && bypassNoScriptCheck)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16843282U), "CheckSPMountPointSecurity : AllowUnSafeRemoteWebs flight is off", null);
						throw new NotImplementedException("AllowUnSafeRemoteWebs flight is disabled and bypassNoScriptCheck is set to true");
					}
					if (flag && bypassNoScriptCheck && spcontext.Web != null && spcontext.Web.WebTemplate != "SPSMSITEHOST")
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16843280U), "CheckSPMountPointSecurity : BypassNoScriptCheck is set to true but the web template is not personal site host.", null);
						throw new InvalidOperationException("BypassNoScriptCheck is set to true but the web template is not personal site host.");
					}
					if ((flag && bypassNoScriptCheck) || SPUtility.IsNoScriptEnabled(spcontext.Web.Site))
					{
						spreliabilityMonitor.Success(null);
						return true;
					}
					string text3 = string.Format(CultureInfo.InvariantCulture, "MountPoint security error: NoScript isn't enabled on the host site. QueryString:({0})", new object[] { (HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query) });
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046343U), text3, null);
					throw new SPException("MountPoint security error: NoScript isn't enabled on the host site", -2130575139);
				}
				catch (Exception ex)
				{
					string text4 = string.Format(CultureInfo.InvariantCulture, "MountPoint security error: exception thrown. QueryString:({0}). e:({1})", new object[]
					{
						(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
						ex
					});
					spreliabilityMonitor.UnexpectedFailure(text4, null);
					if (bThrow)
					{
						throw;
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x001ACA6C File Offset: 0x001AAC6C
		private static void TryParseMountPointQueryStringParameters(HttpContext httpContext, out Guid remoteSiteId, out Guid remoteWebId, out Guid remoteFolderId)
		{
			remoteSiteId = SPRequestParameterUtility.TryGetValue<Guid?>(httpContext.Request, "RemoteSiteId") ?? Guid.Empty;
			remoteWebId = SPRequestParameterUtility.TryGetValue<Guid?>(httpContext.Request, "RemoteWebId") ?? Guid.Empty;
			remoteFolderId = SPRequestParameterUtility.TryGetValue<Guid?>(httpContext.Request, "RemoteFolderId") ?? Guid.Empty;
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x001ACB04 File Offset: 0x001AAD04
		internal static bool TryParseMountPointQueryStringParametersCheckSecurity(out Guid remoteSiteId, out Guid remoteWebId, out Guid remoteFolderId, bool bThrow = false)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext != null && spcontext.HttpRequestContext != null && spcontext.HttpRequestContext.Request != null)
			{
				HttpContext httpRequestContext = spcontext.HttpRequestContext;
				SPUtility.TryParseMountPointQueryStringParameters(httpRequestContext, out remoteSiteId, out remoteWebId, out remoteFolderId);
				if (remoteSiteId != Guid.Empty)
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TryParseMountPointQueryStringParametersCheckSecurity", TaggingUtilities.ReserveTag(6046347U), TaggingUtilities.ReserveTag(6046348U), TaggingUtilities.ReserveTag(6046349U), SPLogType.Engagement, null))
					{
						try
						{
							if (!(remoteWebId != Guid.Empty))
							{
								string text = string.Format(CultureInfo.InvariantCulture, "TryParseMountPointQueryStringParametersCheckSecurity: Missing remoteWebId. QueryString:({0})", new object[] { (HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query) });
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046351U), text, null);
								throw new SPException("TryParseMountPointQueryStringParametersCheckSecurity: Missing remoteWebId");
							}
							if (SPUtility.CheckSPMountPointSecurity(true, false))
							{
								spreliabilityMonitor.Success(null);
								return true;
							}
							string text2 = string.Format(CultureInfo.InvariantCulture, "TryParseMountPointQueryStringParametersCheckSecurity: Security check failed. QueryString:({0})", new object[] { (HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query) });
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046350U), text2, null);
							throw new SPException("TryParseMountPointQueryStringParametersCheckSecurity: Security check failed");
						}
						catch (Exception ex)
						{
							string text3 = string.Format(CultureInfo.InvariantCulture, "TryParseMountPointQueryStringParametersCheckSecurity: exception thrown. QueryString:({0}). e:({1})", new object[]
							{
								(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
								ex
							});
							spreliabilityMonitor.UnexpectedFailure(text3, null);
							if (bThrow)
							{
								remoteFolderId = Guid.Empty;
								remoteSiteId = Guid.Empty;
								remoteWebId = Guid.Empty;
								throw;
							}
						}
					}
				}
			}
			remoteFolderId = Guid.Empty;
			remoteSiteId = Guid.Empty;
			remoteWebId = Guid.Empty;
			return false;
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x001ACDAC File Offset: 0x001AAFAC
		internal static bool TryParseGroupDocLibQueryStringParametersCheckSecurity(out string groupSiteUrl, out Guid groupId, bool bThrow = false)
		{
			SPContext spcontext = SPContext.Current;
			groupSiteUrl = null;
			groupId = Guid.Empty;
			if (spcontext != null && spcontext.HttpRequestContext != null && spcontext.HttpRequestContext.Request != null)
			{
				HttpContext httpRequestContext = spcontext.HttpRequestContext;
				groupSiteUrl = SPRequestParameterUtility.TryGetValue<string>(httpRequestContext.Request, "GroupSiteUrl");
				if (!string.IsNullOrWhiteSpace(groupSiteUrl))
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TryParseGroupDocLibQueryStringParametersCheckSecurity", TaggingUtilities.ReserveTag(6140295U), TaggingUtilities.ReserveTag(6140296U), TaggingUtilities.ReserveTag(6140297U), SPLogType.Engagement, null))
					{
						Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(httpRequestContext.Request, "GroupId");
						if (guid != null && guid.Value != Guid.Empty)
						{
							try
							{
								if (SPUtility.CheckSPMountPointSecurity(true, false))
								{
									groupId = guid.Value;
									spreliabilityMonitor.Success(null);
									return true;
								}
								string text = string.Format(CultureInfo.InvariantCulture, "TryParseGroupDocLibQueryStringParametersCheckSecurity: Security check failed. QueryString:({0})", new object[] { (HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query) });
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6140298U), text, null);
								throw new SPException("TryParseGroupDocLibQueryStringParametersCheckSecurity: Security check failed");
							}
							catch (Exception ex)
							{
								string text2 = string.Format(CultureInfo.InvariantCulture, "TryParseGroupDocLibQueryStringParametersCheckSecurity: exception thrown. QueryString:({0}). e:({1})", new object[]
								{
									(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
									ex
								});
								spreliabilityMonitor.UnexpectedFailure(text2, null);
								if (bThrow)
								{
									throw;
								}
								goto IL_024E;
							}
							goto IL_01D1;
							IL_024E:
							return false;
						}
						IL_01D1:
						string text3 = string.Format(CultureInfo.InvariantCulture, "TryParseGroupDocLibQueryStringParametersCheckSecurity: Missing GroupId. QueryString:({0})", new object[] { (HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query) });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6291657U), text3, null);
						throw new SPException("TryParseGroupDocLibQueryStringParametersCheckSecurity: Missing GroupId");
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x001AD04C File Offset: 0x001AB24C
		internal static void ForwardToMountedFolderLocationIfNecessary()
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext != null)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && !SPRequestModule.IsCsomRestRequest(httpContext) && SPUtility.IsCompatibilityLevel15Up)
				{
					Guid guid;
					Guid guid2;
					Guid guid3;
					SPUtility.TryParseMountPointQueryStringParameters(httpContext, out guid, out guid2, out guid3);
					if (guid != Guid.Empty && guid2 != Guid.Empty && guid3 != Guid.Empty && !SPUtility.CheckSPMountPointSecurity(false, false))
					{
						try
						{
							using (SPSite spsite = new SPSite(guid))
							{
								using (SPWeb spweb = spsite.OpenWeb(guid2))
								{
									SPFolder folder = spweb.GetFolder(guid3);
									if (folder != null && folder.Exists)
									{
										SPUtility.Redirect(SPUrlUtility.CombineUrl(spsite.Url, folder.Url), SPRedirectFlags.Trusted, httpContext);
									}
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(7099030U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to forward user to location of mounted folder: {0}", new object[] { ex });
						}
					}
				}
			}
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x001AD184 File Offset: 0x001AB384
		internal static string GetRemoteListQueryStringParameters(bool includeRemoteFolderId = false, bool includeMountPointPrefix = false)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid guid;
			Guid guid2;
			Guid guid3;
			string text;
			Guid guid4;
			if (SPUtility.TryParseMountPointQueryStringParametersCheckSecurity(out guid, out guid2, out guid3, false))
			{
				if (includeRemoteFolderId)
				{
					if (guid3 == Guid.Empty)
					{
						return null;
					}
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}&{2}={3}&{4}={5}", new object[] { "RemoteSiteId", guid, "RemoteWebId", guid2, "RemoteFolderId", guid3 });
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}&{2}={3}", new object[] { "RemoteSiteId", guid, "RemoteWebId", guid2 });
				}
			}
			else if (SPUtility.TryParseGroupDocLibQueryStringParametersCheckSecurity(out text, out guid4, false) && !string.IsNullOrWhiteSpace(text))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}&{2}={3}", new object[] { "GroupSiteUrl", text, "GroupId", guid4 });
			}
			if (stringBuilder.Length > 0)
			{
				if (includeMountPointPrefix)
				{
					string text2 = SPRequestParameterUtility.TryGetValue<string>(HttpContext.Current.Request, "MPPrefix");
					if (!string.IsNullOrEmpty(text2))
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[]
						{
							"MPPrefix",
							SPHttpUtility.UrlKeyValueEncode(text2)
						});
					}
				}
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x001AD310 File Offset: 0x001AB510
		private static string getParameterFromSource(HttpRequest request, string parameterName)
		{
			string value = SPRequestParameterUtility.GetValue<string>(request, "Source");
			if (!string.IsNullOrEmpty(value) && value.IndexOf(parameterName) > 0)
			{
				int num = value.IndexOf("?");
				if (num > 0)
				{
					num = value.IndexOf(parameterName, num);
					if (num > 0)
					{
						int num2 = value.IndexOf("=", num);
						if (num2 > 0)
						{
							num2++;
							num = value.IndexOf("&", num2);
							if (num > 0)
							{
								return value.Substring(num2, num - num2);
							}
							return value.Substring(num2, value.Length - num2);
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x001AD39A File Offset: 0x001AB59A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetSelectedDate(HttpRequest request, SPWeb web)
		{
			return SPUtility.GetSelectedDateFromSource(request, web, false);
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x001AD3A4 File Offset: 0x001AB5A4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetSelectedDateFromSource(HttpRequest request, SPWeb web, bool useSourceParameter)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			string text = SPRequestParameterUtility.GetValue<string>(request, "CalendarDate", SPRequestParameterSource.Form);
			if (string.IsNullOrEmpty(text))
			{
				text = SPRequestParameterUtility.GetValue<string>(request, "CalendarDate");
				if (string.IsNullOrEmpty(text) && useSourceParameter)
				{
					text = SPHttpUtility.UrlKeyValueDecode(SPUtility.getParameterFromSource(request, "CalendarDate"));
				}
			}
			return text;
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x001AD3FD File Offset: 0x001AB5FD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetSelectedTime(HttpRequest request)
		{
			return SPUtility.GetSelectedTimeFromSource(request, false);
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x001AD408 File Offset: 0x001AB608
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetSelectedTimeFromSource(HttpRequest request, bool useSourceParameter)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			string text = SPRequestParameterUtility.GetValue<string>(request, "CalendarTime", SPRequestParameterSource.Form);
			if (!SPUtility.IsValidStringInput("^\\d{1,2}:\\d{1,2}$", text))
			{
				if (string.IsNullOrEmpty(text))
				{
					text = SPRequestParameterUtility.GetValue<string>(request, "CalendarTime");
					if (string.IsNullOrEmpty(text) && useSourceParameter)
					{
						string parameterFromSource = SPUtility.getParameterFromSource(request, "CalendarTime");
						if (!string.IsNullOrEmpty(parameterFromSource))
						{
							text = parameterFromSource;
						}
					}
					if (!SPUtility.IsValidStringInput("^\\d{1,2}:\\d{1,2}$", text))
					{
						return null;
					}
				}
				Regex regex = new Regex("(:)");
				string[] array = regex.Split(text);
				int num = int.Parse(array[0], CultureInfo.InvariantCulture);
				int num2 = int.Parse(array[2], CultureInfo.InvariantCulture);
				if (num < 0 || num > 23)
				{
					return null;
				}
				if (num2 < 0 || num2 > 59)
				{
					return null;
				}
			}
			return text;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x001AD4D0 File Offset: 0x001AB6D0
		public static TimeSpan GetTimeSpanFromTimeZone(SPTimeZone timeZone)
		{
			if (timeZone == null)
			{
				throw new ArgumentNullException("timeZone");
			}
			DateTime utcNow = DateTime.UtcNow;
			return timeZone.UTCToLocalTime(utcNow).Subtract(utcNow);
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x001AD504 File Offset: 0x001AB704
		public static string GetUploadedSolutionOp(SPSite site, string solutionId, string solutionHash)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			string text = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSolutionInfo(new Guid?(site.ID), null, new Guid?(new Guid(solutionId)), new int?(1)))
			{
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						if (@string != solutionHash)
						{
							text = "UPG";
						}
					}
					else
					{
						text = "ACT";
					}
				}
			}
			return text;
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x001AD5BC File Offset: 0x001AB7BC
		internal static string GetAllowDenyList(SPSite site)
		{
			string text = null;
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSitesAllowDenyList(new Guid?(site.SiteId)))
				{
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
					{
						if (!sqlDataReader.Read())
						{
							throw new InvalidOperationException("Error in proc_GetSitesAllowDenyList, no rowset returned.");
						}
						text = (sqlDataReader.IsDBNull(0) ? string.Empty : sqlDataReader[0].ToString());
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18743570U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.Get_AllowDenyList: Error retrieving value for site '{0}'. {1}", new object[] { site.SiteId, ex });
				throw;
			}
			return text;
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x001AD69C File Offset: 0x001AB89C
		internal static void SetAllowDenyList(SPSite site, string domainlist)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SaveSitesAllowDenyList(new Guid?(site.SiteId), string.IsNullOrWhiteSpace(domainlist) ? null : domainlist.ToUpperInvariant()))
			{
				site.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					throw new SPException("Cannot set site AllowDenyList", spsqlCommand.ReturnValue);
				}
			}
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x001AD714 File Offset: 0x001AB914
		internal static bool HideTaiwanCalendar(SPWeb spWeb, int localeId)
		{
			bool flag = true;
			if (spWeb == null)
			{
				throw new ArgumentNullException("spWeb");
			}
			if ((spWeb.Language == 1028U && localeId != 2052 && localeId != 3076 && localeId != 5124) || (spWeb.Language != 2052U && localeId == 1028))
			{
				CultureInfo cultureInfo = new CultureInfo(1028, false);
				Calendar calendar = new TaiwanCalendar();
				cultureInfo.DateTimeFormat.Calendar = calendar;
				if (cultureInfo.DateTimeFormat.GetEraName(1).Length > 0)
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x001AD7A0 File Offset: 0x001AB9A0
		public static bool IsValidStringInput(string regexp, string newValue)
		{
			Regex regex = new Regex(regexp);
			return !string.IsNullOrEmpty(newValue) && regex.IsMatch(newValue);
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x001AD7C8 File Offset: 0x001AB9C8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static Control GetParentControl(Control control, Type type)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			Control control2 = control.Parent;
			bool flag = false;
			while (control2 != null && !(control2 is HtmlForm))
			{
				Type[] interfaces = control2.GetType().GetInterfaces();
				for (int i = 0; i < interfaces.Length; i++)
				{
					if (interfaces[i] == type)
					{
						flag = true;
					}
				}
				if (control2.GetType() == type)
				{
					flag = true;
				}
				if (flag)
				{
					return control2;
				}
				control2 = control2.Parent;
			}
			return null;
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x001AD840 File Offset: 0x001ABA40
		internal static Control CreateServerControlFromAssembly(string sControlAssembly, string sControlClass, SPWeb web)
		{
			Control control;
			try
			{
				Assembly assembly = SPAssemblyLoader.Load(sControlAssembly);
				Type type = assembly.GetType(sControlClass, true, false);
				string text = null;
				if (!web.SafeControls.IsSafeControl(web.IsAppWeb, type, out text))
				{
					throw new ArgumentException(SPResource.GetString("ControlIsNotSafeControl", new object[] { sControlAssembly, sControlClass, web.Url, text }));
				}
				object obj = Activator.CreateInstance(type);
				control = (Control)obj;
			}
			catch (SystemException ex)
			{
				ULS.SendTraceTag(926246757U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to create a control from assembly '{0}', class '{1}': {2}", new object[] { sControlAssembly, sControlClass, ex.Message }) });
				throw;
			}
			return control;
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x001AD928 File Offset: 0x001ABB28
		internal static Control CreateUserControlFromVirtualPath(TemplateControl tctlPage, string sControlPath, SPWeb web)
		{
			Control control;
			try
			{
				string text = sControlPath;
				if (text.StartsWith("~"))
				{
					text = text.Substring(1);
				}
				if (!web.SafeControls.IsSafeControl(web.IsAppWeb, text))
				{
					throw new ArgumentException(SPResource.GetString("UserControlNotSafeControl", new object[] { sControlPath, web.Url }));
				}
				control = tctlPage.LoadControl(sControlPath);
			}
			catch (SystemException ex)
			{
				ULS.SendTraceTag(946155886U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to create a user control from virtual path '{0}': {1}", new object[] { sControlPath, ex.Message }) });
				throw;
			}
			return control;
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x001AD9F0 File Offset: 0x001ABBF0
		internal static MemberInfo GetControlPropertyOrField(Type typeControl, string sFullPropertyName)
		{
			Type type = typeControl;
			PropertyInfo propertyInfo = null;
			FieldInfo fieldInfo = null;
			string text = SPUtility.MapNameToPropertyName(sFullPropertyName);
			int i = 0;
			while (i < text.Length)
			{
				string text2 = null;
				int num = text.IndexOf('.', i);
				if (num < 0)
				{
					text2 = text.Substring(i);
					i = text.Length;
				}
				else
				{
					text2 = text.Substring(i, num - i);
					i = num + 1;
				}
				BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;
				try
				{
					propertyInfo = type.GetProperty(text2, bindingFlags);
				}
				catch (AmbiguousMatchException)
				{
					bindingFlags |= BindingFlags.DeclaredOnly;
					propertyInfo = type.GetProperty(text2, bindingFlags);
				}
				if (propertyInfo == null)
				{
					fieldInfo = type.GetField(text2, bindingFlags);
					if (fieldInfo == null)
					{
						break;
					}
				}
				text2 = null;
				if (propertyInfo != null)
				{
					type = propertyInfo.PropertyType;
				}
				else
				{
					type = fieldInfo.FieldType;
				}
			}
			if (propertyInfo != null)
			{
				return propertyInfo;
			}
			return fieldInfo;
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x001ADAD8 File Offset: 0x001ABCD8
		internal static string MapNameToPropertyName(string attrName)
		{
			return attrName.Replace('-', '.');
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x001ADAE4 File Offset: 0x001ABCE4
		internal static void SetPropertyOnControl(Control ctl, string sPropName, string sPropValue)
		{
			if (ctl == null || string.IsNullOrEmpty(sPropName))
			{
				return;
			}
			Type type = ctl.GetType();
			string text = type.AssemblyQualifiedName + ";" + sPropName;
			MemberInfo memberInfo = SPUtility.m_memberInfoCacheTable[text];
			if (memberInfo == null)
			{
				memberInfo = SPUtility.GetControlPropertyOrField(type, sPropName);
				SPUtility.m_memberInfoCacheTable[text] = memberInfo;
			}
			PropertyInfo propertyInfo = memberInfo as PropertyInfo;
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (propertyInfo == null && fieldInfo == null)
			{
				string @string = SPResource.GetString("NoPropertyOrFieldForType", new object[]
				{
					sPropName,
					ctl.GetType().Name
				});
				ULS.SendTraceTag(926246758U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { @string });
				throw new MissingMethodException(@string);
			}
			Type type2;
			if (propertyInfo != null)
			{
				type2 = propertyInfo.PropertyType;
			}
			else
			{
				type2 = fieldInfo.FieldType;
			}
			object obj;
			if (type2.IsEnum)
			{
				obj = Enum.Parse(type2, sPropValue, true);
			}
			else
			{
				obj = Convert.ChangeType(sPropValue, type2, CultureInfo.InvariantCulture);
			}
			if (propertyInfo != null)
			{
				propertyInfo.SetValue(ctl, obj, null);
				return;
			}
			fieldInfo.SetValue(ctl, obj);
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x001ADC1C File Offset: 0x001ABE1C
		internal static void SetPropertiesOnControlFromXml(Control ctl, XmlNode xnPropertiesParent)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xnPropertiesParent.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
			string text = "wss:Property";
			XmlNodeList xmlNodeList = xnPropertiesParent.SelectNodes(text, xmlNamespaceManager);
			try
			{
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string value = xmlNode.Attributes["Name"].Value;
					string innerText = xmlNode.InnerText;
					try
					{
						SPUtility.SetPropertyOnControl(ctl, value, innerText);
					}
					catch (MissingMethodException ex)
					{
						ULS.SendTraceTag(926246759U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to set the '{0}' property on type '{1}': {2}", new object[]
						{
							value,
							ctl.GetType().Name,
							ex.Message
						}) });
					}
				}
			}
			catch (Exception ex2)
			{
				string outerXml = xnPropertiesParent.OuterXml;
				string text2 = string.Format(CultureInfo.InvariantCulture, "Failed to set properties on a control of type '{0}' using XML:\n{1}\nException: {2}", new object[]
				{
					ctl.GetType().Name,
					(outerXml != null) ? outerXml : "<EmptyXml />",
					ex2.Message
				});
				ULS.SendTraceTag(926246760U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text2 });
				throw;
			}
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x001ADDC4 File Offset: 0x001ABFC4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void SetThreadCulture(SPWeb spWeb)
		{
			Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(spWeb, true);
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x001ADDCD File Offset: 0x001ABFCD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void SetThreadCulture(CultureInfo culture, CultureInfo uiCulture)
		{
			Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(culture, uiCulture, true);
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x001ADDD8 File Offset: 0x001ABFD8
		public static string GetLocalizedString(string source, string defaultResourceFile, uint language)
		{
			string text;
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				text = requestAny.Request.LocalizeText(source, language, defaultResourceFile, false);
			}
			return text;
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x001ADE18 File Offset: 0x001AC018
		[ClientCallableMethod(Name = "GetLocalizedString", OperationType = OperationType.Read)]
		internal static string GetLocalizedString_Client(string source, string defaultResourceFile, int language)
		{
			if (language < 0)
			{
				throw SPUtility.GetStandardArgumentException("language");
			}
			return SPUtility.GetLocalizedString(source, defaultResourceFile, (uint)language);
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x001ADE34 File Offset: 0x001AC034
		public static string GetVersionedLocalizedString15(string source, string defaultResourceFile, uint language)
		{
			int contextCompatibilityLevel = SPUtility.ContextCompatibilityLevel;
			if (contextCompatibilityLevel >= 15)
			{
				source += "_15";
			}
			return SPUtility.GetLocalizedString(source, defaultResourceFile, language);
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x001ADE64 File Offset: 0x001AC064
		private static void PerformSandboxOperation(SandboxCommunicator communicator, ExecuteCellStorageBinaryRequestParameters paramVals)
		{
			using (SandboxServerBigBridge sandboxServerBigBridge = new SandboxServerBigBridge(paramVals.spfile))
			{
				paramVals.WriteInputParamsToPipe(communicator, sandboxServerBigBridge);
				if (!sandboxServerBigBridge.EventLoopFor(SandboxMessageType.ExecuteCellStorageRequest, communicator))
				{
					throw new Win32Exception(communicator.UnmarshalInt32());
				}
				paramVals.partitionID = communicator.UnmarshalGuid();
				paramVals.etagReturn = communicator.UnmarshalString();
				paramVals.allRequestSucceeded = communicator.UnmarshalBool();
				paramVals.coalesceHRESULT = communicator.UnmarshalInt32();
				paramVals.coalesceErrorMessage = communicator.UnmarshalString();
				paramVals.fWriteOccured = communicator.UnmarshalBool();
				paramVals.containHotboxData = communicator.UnmarshalBool();
				paramVals.haveOnlyDemotionChanges = communicator.UnmarshalBool();
				paramVals.binaryReqCountQuota = communicator.UnmarshalInt32();
				paramVals.responseStream = communicator.UnmarshalStreamFromSandbox();
			}
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x001ADF34 File Offset: 0x001AC134
		internal static void AddCanaryHeaderToResponse(HttpContext context)
		{
			ULS.SendTraceTag(546636U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Adding Canary Header To The Response");
			if (context != null)
			{
				try
				{
					if (context.Items["X-RequestDigest"] != null)
					{
						SPStringCallback spstringCallback = context.Items["X-RequestDigest"] as SPStringCallback;
						if (spstringCallback != null && !string.IsNullOrEmpty(spstringCallback.StringResult))
						{
							context.Response.AppendHeader("X-RequestDigest", spstringCallback.StringResult);
							ULS.SendTraceTag(546637U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Canary Header added");
							context.Items["X-RequestDigest"] = null;
						}
					}
				}
				catch (HttpException ex)
				{
					ULS.SendTraceTag(546638U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ERROR: An exception was thrown while adding a header: {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x001AE014 File Offset: 0x001AC214
		internal static void AddHstsHeaderToResponse(HttpContext context)
		{
			if (context != null && context.Request.IsSecureConnection)
			{
				try
				{
					SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
					if (contextWebApplication != null)
					{
						SPHttpStrictTransportSecuritySettings httpStrictTransportSecuritySettings = contextWebApplication.HttpStrictTransportSecuritySettings;
						if (httpStrictTransportSecuritySettings.IsEnabled)
						{
							ULS.SendTraceTag(6382977U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Adding HSTS Header To the Response");
							HttpResponse response = context.Response;
							if (response.Headers["Strict-Transport-Security"] == null)
							{
								int maxAge = httpStrictTransportSecuritySettings.MaxAge;
								response.AppendHeader("Strict-Transport-Security", string.Format(CultureInfo.InvariantCulture, "max-age={0}", new object[] { maxAge }));
							}
						}
					}
					else
					{
						ULS.SendTraceTag(6382978U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Not adding HSTS header because WebApplication is null for page [{0}] from Referer [{1}]", new object[]
						{
							context.Request.FilePath,
							context.Request.UrlReferrer
						}));
					}
				}
				catch (HttpException ex)
				{
					ULS.SendTraceTag(6382979U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ERROR: An exception was thrown while adding the HSTS header: {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x001AE14C File Offset: 0x001AC34C
		internal static void GetRequestLatency(out long duration, out long iisLatency)
		{
			SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
			if (local != null)
			{
				duration = Convert.ToInt64(local.m_ExecutionTime.Value);
				iisLatency = local.IisLatency;
				return;
			}
			duration = (iisLatency = -1L);
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x001AE188 File Offset: 0x001AC388
		internal static DateTime GetRequestStartTimeUtc()
		{
			SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
			try
			{
				if (local != null)
				{
					return local.m_ExecutionTime.StartTime.ToUniversalTime();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25207507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetRequestStartTimeUtc Error: {0}", new object[] { ex });
			}
			return DateTime.MinValue;
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x001AE1F8 File Offset: 0x001AC3F8
		internal static void AddServerLatencyToResponseHeaders(HttpContext context, long duration, long iisLatency)
		{
			if (context != null)
			{
				HttpResponse response = context.Response;
				if (response != null && context.Items["no-additional-http-header-at-end-request"] == null)
				{
					try
					{
						if (duration >= 0L)
						{
							if (response.Headers.AllKeys.Contains("SPRequestDuration"))
							{
								response.Headers["SPRequestDuration"] = duration.ToString(CultureInfo.InvariantCulture);
							}
							else
							{
								response.AddHeader("SPRequestDuration", duration.ToString(CultureInfo.InvariantCulture));
							}
						}
						if (iisLatency >= 0L)
						{
							if (response.Headers.AllKeys.Contains("SPIisLatency"))
							{
								response.Headers["SPIisLatency"] = iisLatency.ToString(CultureInfo.InvariantCulture);
							}
							else
							{
								response.AddHeader("SPIisLatency", iisLatency.ToString(CultureInfo.InvariantCulture));
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(8953922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPUtility.AddServerLatencyToResponseHeaders encounters error: {0}", new object[] { ex });
					}
				}
			}
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x001AE30C File Offset: 0x001AC50C
		internal static bool NeedsServerFileRename(string filename, bool encoded)
		{
			if (encoded)
			{
				return filename.Contains("%25") || filename.Contains("%23");
			}
			return filename.Contains("%") || filename.Contains("#");
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x001AE346 File Offset: 0x001AC546
		internal static bool NeedsClientFileRestore(string filename)
		{
			return filename.Contains("\u200b％") || filename.Contains("\u200b＃");
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x001AE364 File Offset: 0x001AC564
		internal static string GetRenamedServerFilename(string filename, bool encoded)
		{
			if (encoded)
			{
				filename = filename.Replace("%25", "\u200b％");
				filename = filename.Replace("%23", "\u200b＃");
			}
			else
			{
				filename = filename.Replace("%", "\u200b％");
				filename = filename.Replace("#", "\u200b＃");
			}
			return filename;
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x001AE3C0 File Offset: 0x001AC5C0
		internal static string GetOriginalClientFilename(string filename, bool encoded)
		{
			if (encoded)
			{
				filename = filename.Replace("\u200b％", "%25");
				filename = filename.Replace("\u200b＃", "%23");
			}
			else
			{
				filename = filename.Replace("\u200b％", "%");
				filename = filename.Replace("\u200b＃", "#");
			}
			return filename;
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x001AE41C File Offset: 0x001AC61C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal static Stream ExecuteCellStorageBinaryRequest(SPFile spfile, bool fileExists, Stream request, ref Guid partitionID, string userName, long nTimeout, bool coldOnly)
		{
			Stream stream = null;
			bool flag = false;
			bool flag2 = false;
			string text = null;
			bool flag3 = false;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			long num = 2L;
			string text5 = null;
			bool flag4 = false;
			bool flag5 = true;
			bool flag6 = true;
			int num2 = 1000;
			Stream stream2;
			using (new SPMonitoredScope("Cobalt: ExecuteCellStorageBinaryRequest", 120000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				if (spfile == null)
				{
					throw new ArgumentNullException("spfile");
				}
				if (request == null)
				{
					throw new ArgumentNullException("request");
				}
				int coauthoringVersionPeriod = spfile.Web.Site.WebApplication.WebService.CoauthoringVersionPeriod;
				string text6 = (fileExists ? ((string)spfile.Properties["vti_modifiedby"]) : null);
				bool flag7 = spfile.Web.CurrentUser != null && 0 != string.Compare(spfile.Web.CurrentUser.LoginName, text6, StringComparison.OrdinalIgnoreCase);
				bool flag8 = false;
				Guid guid = Guid.Empty;
				if (fileExists)
				{
					guid = spfile.UniqueId;
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
				{
					if (spfile.PropertiesInitialized)
					{
						spfile.SendTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose);
					}
					ULS.SendTraceTag(1715040623U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "ExecuteCellStorage: Coalesce={0}, PartitionId={1}, NewUser={2}, CoauthVerPer={3}, FileExists={4}, UserName={5}", new object[] { flag, partitionID, flag7, coauthoringVersionPeriod, fileExists, userName });
					ULS.SendTraceTag(1715040624U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "ExecuteCellStorage: ETagMatching={0}, ContentChangeUnit={1}, ClientFileId={2}, BypassSchemaId={3}, LockType={4}, LockId={5}", new object[] { text, text2, text3, text4, num, text5 });
					ULS.SendTraceTag(1715040625U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "ExecuteCellStorage: LockTimeout={0}, CreateParentFolder={1}, FileId={2}", new object[] { nTimeout, flag4, guid });
				}
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					if (flag5)
					{
						httpContext.Items["CellStorageCaller"] = "Cobalt";
					}
					else
					{
						httpContext.Items["CellStorageCaller"] = "WAC";
					}
				}
				bool flag9 = true;
				if (SPUtility.csiSandboxCreationFails)
				{
					ULS.SendTraceTag(873984U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "csi server sandbox creation failed before. Don't use csi server sandboxing.");
					flag9 = false;
				}
				else
				{
					flag9 = CsiServerSandbox.ReadRegistryIntValue("UseCsiSandbox", 1) != 0;
				}
				string text7 = null;
				bool flag10 = false;
				int num3 = 0;
				string text8 = null;
				bool flag11 = false;
				bool flag12 = false;
				if (flag9)
				{
					ULS.SendTraceTag(873985U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Will use csi server sandbox.");
					CsiServerSandbox csiServerSandbox = null;
					try
					{
						try
						{
							csiServerSandbox = CsiServerSandboxManager.Instance.GetCsiServerSandbox();
						}
						catch (Win32Exception ex)
						{
							SPUtility.csiSandboxCreationFails = true;
							flag9 = false;
							ULS.SendTraceTag(873986U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox creation throw exception: {0}", new object[] { ex });
						}
						if (flag9)
						{
							ExecuteCellStorageBinaryRequestParameters executeCellStorageBinaryRequestParameters = new ExecuteCellStorageBinaryRequestParameters();
							executeCellStorageBinaryRequestParameters.spfile = spfile;
							executeCellStorageBinaryRequestParameters.request = request;
							executeCellStorageBinaryRequestParameters.coalesce = flag;
							executeCellStorageBinaryRequestParameters.partitionID = partitionID;
							executeCellStorageBinaryRequestParameters.userName = userName;
							executeCellStorageBinaryRequestParameters.coauthVersioning = flag2;
							executeCellStorageBinaryRequestParameters.etagMatching = text;
							executeCellStorageBinaryRequestParameters.fExpectNoFileExists = flag3;
							executeCellStorageBinaryRequestParameters.contentChangeUnit = text2;
							executeCellStorageBinaryRequestParameters.clientFileID = text3;
							executeCellStorageBinaryRequestParameters.bypassSchemaID = text4;
							executeCellStorageBinaryRequestParameters.nLockType = num;
							executeCellStorageBinaryRequestParameters.lockID = text5;
							executeCellStorageBinaryRequestParameters.nTimeout = nTimeout;
							executeCellStorageBinaryRequestParameters.createParentFolder = flag4;
							executeCellStorageBinaryRequestParameters.coldOnly = coldOnly;
							executeCellStorageBinaryRequestParameters.fNewUser = flag7;
							executeCellStorageBinaryRequestParameters.coauthVersioningPeriod = coauthoringVersionPeriod;
							executeCellStorageBinaryRequestParameters.fileExists = fileExists;
							executeCellStorageBinaryRequestParameters.fileID = guid;
							executeCellStorageBinaryRequestParameters.correlationID = ULS.CorrelationGet();
							executeCellStorageBinaryRequestParameters.binaryReqCountQuota = num2;
							SPUtility.PerformSandboxOperation(csiServerSandbox.Communicator, executeCellStorageBinaryRequestParameters);
							partitionID = executeCellStorageBinaryRequestParameters.partitionID;
							text7 = executeCellStorageBinaryRequestParameters.etagReturn;
							flag10 = executeCellStorageBinaryRequestParameters.allRequestSucceeded;
							num3 = executeCellStorageBinaryRequestParameters.coalesceHRESULT;
							text8 = executeCellStorageBinaryRequestParameters.coalesceErrorMessage;
							flag8 = executeCellStorageBinaryRequestParameters.fWriteOccured;
							flag11 = executeCellStorageBinaryRequestParameters.containHotboxData;
							flag12 = executeCellStorageBinaryRequestParameters.haveOnlyDemotionChanges;
							num2 = executeCellStorageBinaryRequestParameters.binaryReqCountQuota;
							stream = executeCellStorageBinaryRequestParameters.responseStream;
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(873987U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox work throw exception: {0}", new object[] { ex2 });
						throw;
					}
					finally
					{
						if (csiServerSandbox != null)
						{
							CsiServerSandboxManager.Instance.ReleaseCsiServerSandbox(csiServerSandbox);
						}
					}
					ULS.SendTraceTag(873988U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "csi server sandbox work finished.");
				}
				if (!flag9)
				{
					ULS.SendTraceTag(873989U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Will not use csi server sandbox.");
					IStreamBridge streamBridge = spfile.Web.Request.ExecuteCellStorageBinaryRequest(spfile.Web.Url, spfile.Url, new SPServerStorageBridge(spfile), new SPCsiStreamBridge(request, false), Convert.ToInt32(flag), ref partitionID, Convert.ToInt32(flag7), coauthoringVersionPeriod, Convert.ToInt32(fileExists), Convert.ToInt32(flag2), userName, text, Convert.ToInt32(flag3), text2, text3, text4, (int)num, text5, (int)nTimeout, Convert.ToInt32(flag4), Convert.ToInt32(coldOnly), ref guid, out text7, out flag10, out num3, out text8, out flag8, out flag11, out flag12, out num2);
					stream = SPStreamOnCsiStreamBridge.GetStream(streamBridge, flag6);
				}
				if (!flag && flag8 && (spfile.EffectiveAuditMask & SPAuditMaskType.Update) != SPAuditMaskType.None)
				{
					SPListItem item = spfile.Item;
					if (item != null)
					{
						item.Audit.WriteAuditEvent(SPAuditEventType.FileFragmentWrite, "Client File Access", "");
					}
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
				{
					if (spfile.PropertiesInitialized)
					{
						spfile.SendTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx);
					}
					ULS.SendTraceTag(1715040626U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "ExecuteCellStorage Return: ETag={0}, Success={1}, CoalesceHR={2}, CoalesceError={3}, Write={4}", new object[] { text7, flag10, num3, text8, flag8 });
				}
				stream2 = stream;
			}
			return stream2;
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x001AEA7C File Offset: 0x001ACC7C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool HasSharedAccess(Guid id)
		{
			ULS.SendTraceTag(22640385U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "HasSharedAccess is deprecated and all callers should have been removed.");
			CoauthTransitionTable coauthTransitionTable = CoauthTransitionTable.Current;
			return coauthTransitionTable == null || coauthTransitionTable.IsDocIdInTransitionTable(id);
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x001AEAB4 File Offset: 0x001ACCB4
		public static bool CheckForCustomToolpane(string pagePath)
		{
			bool flag = false;
			if (pagePath != null)
			{
				flag = pagePath.IndexOf("/_layouts/", StringComparison.OrdinalIgnoreCase) != -1 && pagePath.EndsWith("/ToolPane.aspx", StringComparison.OrdinalIgnoreCase);
			}
			return flag;
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x001AEAE6 File Offset: 0x001ACCE6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[Obsolete("Use ExecuteCobaltRequest with the appropriate partition parameter.")]
		public static void AddCellStoragePartition(SPContentDatabase database, string partitionId)
		{
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x001AEAE8 File Offset: 0x001ACCE8
		[Obsolete("Use SPUtility.EnsureAuthentication instead")]
		public static void EnsureSessionCredentials(SPSessionCredentialsFlags credentialFlags)
		{
			if (1 == (byte)(credentialFlags & SPSessionCredentialsFlags.RequireAuthentication))
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPUtility.EnsureAuthentication(contextWeb);
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x001AEB10 File Offset: 0x001ACD10
		internal static bool IsUserAnonymous
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && httpContext.User != null && httpContext.User.Identity is WindowsIdentity)
				{
					WindowsIdentity windowsIdentity = (WindowsIdentity)httpContext.User.Identity;
					return windowsIdentity.IsAnonymous;
				}
				return httpContext == null || httpContext.User == null || !(httpContext.User.Identity is IClaimsIdentity) || !httpContext.User.Identity.IsAuthenticated;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x001AEB8C File Offset: 0x001ACD8C
		internal static bool IsAnonymousAccess
		{
			get
			{
				IPrincipal currentPrincipal = Thread.CurrentPrincipal;
				return currentPrincipal == null || currentPrincipal.Identity == null || !currentPrincipal.Identity.IsAuthenticated;
			}
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x001AEBBC File Offset: 0x001ACDBC
		internal static SPSecurity.IdentityLoggingInfo GetLoggingInfoFromIdentity(IIdentity iIdentity)
		{
			SPSecurity.IdentityLoggingInfo identityLoggingInfo = null;
			string text = null;
			if (iIdentity != null && iIdentity.IsAuthenticated)
			{
				IClaimsIdentity claimsIdentity = iIdentity as IClaimsIdentity;
				if (claimsIdentity != null)
				{
					string text2 = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(claimsIdentity);
					text = SPUtility.GetFullUserKeyFromIdentityNoThrow(claimsIdentity);
					identityLoggingInfo = new SPSecurity.IdentityLoggingInfo(text2, text);
				}
				else
				{
					string text2 = iIdentity.Name;
					WindowsIdentity windowsIdentity = iIdentity as WindowsIdentity;
					if (windowsIdentity != null)
					{
						text = windowsIdentity.User.Value;
					}
					identityLoggingInfo = new SPSecurity.IdentityLoggingInfo(text2, text);
				}
			}
			return identityLoggingInfo;
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x001AEC2C File Offset: 0x001ACE2C
		internal static void ModifyTOAAUserInfoForLogging(ref string userName, ref string userKey)
		{
			if (!SPKillSwitch.IsActivated(SPUtility.TOAAUserPropertyModificationsKillSwitch, "3/27/2018", "TOAAUserPropertyModificationsKillSwitch") && userKey != null && userName != null && (userKey.ToUpper().Contains("URN%3ASPO%3AGUEST#") || userKey.ToUpper().Contains("URN:SPO:GUEST#")))
			{
				byte[] array;
				using (HashAlgorithm hashAlgorithm = new SHA256Managed())
				{
					array = Encoding.UTF8.GetBytes(userKey);
					array = hashAlgorithm.ComputeHash(array);
				}
				userKey = "urn:spo:guest:hash#" + Convert.ToBase64String(array);
				int num = userName.IndexOf("@");
				int num2 = ((num + 1 >= userName.Length) ? userName.IndexOf("@", num + 1) : (-1));
				if (num2 > 0)
				{
					userName = "urn:spo:guest#";
				}
			}
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x001AED08 File Offset: 0x001ACF08
		internal static bool IsValidVirtualPath(string path)
		{
			if (path == null)
			{
				return false;
			}
			int num = path.IndexOf('?');
			if (num >= 0)
			{
				path = path.Substring(0, num);
			}
			return !SPUtility.HasScheme(path);
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x001AED3C File Offset: 0x001ACF3C
		private static bool HasScheme(string virtualPath)
		{
			if (virtualPath == null)
			{
				return false;
			}
			int num = virtualPath.IndexOf(':');
			if (num == -1)
			{
				return false;
			}
			int num2 = virtualPath.IndexOf('/');
			return num2 == -1 || num < num2;
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x001AED70 File Offset: 0x001ACF70
		private static void CacheIdentityLoggingInfo(SPSecurity.IdentityLoggingInfo loggingInfo)
		{
			SPThreadContext.Items["SPThreadContext.UserLogin"] = ((loggingInfo != null) ? loggingInfo.Name : null);
			SPThreadContext.Items["SPThreadContext.UserKey"] = ((loggingInfo != null) ? loggingInfo.UserKey : null);
			ULS.SendTraceTag(17400150U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Cached identity info: UserName: '{0}'. UserKey: '{1}'.", new object[]
			{
				(loggingInfo != null) ? loggingInfo.Name : null,
				(loggingInfo != null) ? loggingInfo.UserKey : null
			});
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x001AEDF0 File Offset: 0x001ACFF0
		internal static void CacheThreadIdentity()
		{
			try
			{
				if (Thread.CurrentPrincipal != null)
				{
					SPSecurity.IdentityLoggingInfo identityLoggingInfo = SPUtility.GetLoggingInfoFromIdentity(Thread.CurrentPrincipal.Identity);
					if (identityLoggingInfo != null && !string.IsNullOrEmpty(identityLoggingInfo.Name))
					{
						SPUtility.CacheIdentityLoggingInfo(identityLoggingInfo);
						ULS.SendTraceTag(17110241U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Cached Thread CurrentPrincipal.");
						return;
					}
				}
				if (HttpContext.Current != null && HttpContext.Current.User != null)
				{
					SPSecurity.IdentityLoggingInfo identityLoggingInfo = SPUtility.GetLoggingInfoFromIdentity(HttpContext.Current.User.Identity);
					if (identityLoggingInfo != null && !string.IsNullOrEmpty(identityLoggingInfo.Name))
					{
						SPUtility.CacheIdentityLoggingInfo(identityLoggingInfo);
						ULS.SendTraceTag(17110242U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Cached HttpContext User Identity.");
						return;
					}
				}
				SPUtility.CacheIdentityLoggingInfo(null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731604584U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Exception in CacheThreadIdentity: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x001AEEE0 File Offset: 0x001AD0E0
		internal static string GetCurrentThreadUserLogin()
		{
			string text = SPThreadContext.Items["SPThreadContext.UserLogin"] as string;
			if (string.IsNullOrEmpty(text))
			{
				SPUtility.CacheThreadIdentity();
				text = SPThreadContext.Items["SPThreadContext.UserLogin"] as string;
			}
			return text;
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x001AEF28 File Offset: 0x001AD128
		internal static SPSecurity.IdentityLoggingInfo GetCurrentThreadUserLoggingInfo()
		{
			SPSecurity.IdentityLoggingInfo identityLoggingInfo = null;
			try
			{
				string currentThreadUserLogin = SPUtility.GetCurrentThreadUserLogin();
				if (!string.IsNullOrEmpty(currentThreadUserLogin))
				{
					identityLoggingInfo = new SPSecurity.IdentityLoggingInfo(currentThreadUserLogin, (string)SPThreadContext.Items["SPThreadContext.UserKey"]);
				}
				else
				{
					identityLoggingInfo = SPUtility.GetLoggingInfoFromWebNoThrow(HttpContext.Current);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17110243U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "GetCurrentThreadUserLoggingInfo Exception: '{0}'.", new object[] { ex });
				identityLoggingInfo = null;
			}
			return identityLoggingInfo;
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x001AEFA8 File Offset: 0x001AD1A8
		[SubsetCallableIncludeInternalMember]
		internal static byte Hex(char ch)
		{
			switch (ch)
			{
			case '0':
				return 0;
			case '1':
				return 1;
			case '2':
				return 2;
			case '3':
				return 3;
			case '4':
				return 4;
			case '5':
				return 5;
			case '6':
				return 6;
			case '7':
				return 7;
			case '8':
				return 8;
			case '9':
				return 9;
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
				goto IL_00B1;
			case 'A':
				break;
			case 'B':
				return 11;
			case 'C':
				return 12;
			case 'D':
				return 13;
			case 'E':
				return 14;
			case 'F':
				return 15;
			default:
				switch (ch)
				{
				case 'a':
					break;
				case 'b':
					return 11;
				case 'c':
					return 12;
				case 'd':
					return 13;
				case 'e':
					return 14;
				case 'f':
					return 15;
				default:
					goto IL_00B1;
				}
				break;
			}
			return 10;
			IL_00B1:
			throw new ArgumentException();
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x001AF06C File Offset: 0x001AD26C
		public static string FormatSize(long cbSize)
		{
			string text;
			if (cbSize > 1024L)
			{
				if (cbSize > 1073741824L)
				{
					text = SPResource.GetString("FileSizeGB", new object[] { Math.Round(Convert.ToDouble(cbSize) / 1073741824.0, 1).ToString() });
				}
				else if (cbSize > 1048576L)
				{
					text = SPResource.GetString("FileSizeMB", new object[] { Math.Round(Convert.ToDouble(cbSize) / 1048576.0, 1).ToString() });
				}
				else
				{
					text = SPResource.GetString("FileSizeKB", new object[] { Math.Round(Convert.ToDouble(cbSize) / 1024.0, 1).ToString() });
				}
			}
			else if (cbSize > 0L)
			{
				text = SPResource.GetString("FileSizeSmall", new object[0]);
			}
			else
			{
				text = SPResource.GetString("FileSizeKB", new object[] { "0" });
			}
			return text;
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x001AF176 File Offset: 0x001AD376
		internal static bool InvalidLengthForDocumentLibrary(SPList parentList, string text)
		{
			return parentList != null && parentList.BaseType == SPBaseType.DocumentLibrary && text != null && (long)text.Length > 255L;
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x001AF198 File Offset: 0x001AD398
		internal static bool IsEmptyRichText(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return true;
			}
			bool flag = false;
			for (int i = 0; i < text.Length; i++)
			{
				if (flag)
				{
					if (text[i] == '>')
					{
						flag = false;
					}
				}
				else if (text[i] == '<')
				{
					if (string.CompareOrdinal(text, i, "<IMG ", 0, "<IMG ".Length) == 0 || string.CompareOrdinal(text, i, "<img ", 0, "<img ".Length) == 0)
					{
						return false;
					}
					flag = true;
				}
				else if (!char.IsWhiteSpace(text[i]))
				{
					if (string.CompareOrdinal(text, i, "&nbsp;", 0, "&nbsp;".Length) == 0)
					{
						i += "&nbsp;".Length - 1;
					}
					else
					{
						UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(text, i);
						if (unicodeCategory != UnicodeCategory.Format && unicodeCategory != UnicodeCategory.Control)
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x001AF270 File Offset: 0x001AD470
		internal static void CharsOfByte(byte b, StringBuilder sb)
		{
			sb.Append(SPUtility.s_mphex2ch[b >> 4]);
			sb.Append(SPUtility.s_mphex2ch[(int)(b & 15)]);
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x001AF293 File Offset: 0x001AD493
		internal static bool IsValidLeafName(string str)
		{
			return str.Length <= SPGlobal.MAX_LEAFNAME_LENGTH && str == Path.GetFileName(str);
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x001AF2B0 File Offset: 0x001AD4B0
		internal static string SanitizeFilenameAndTruncate(string name, string truncationIndicator, int maxLength, bool allowPoundPercent)
		{
			StringBuilder stringBuilder = new StringBuilder(maxLength);
			bool flag = false;
			bool flag2 = false;
			int num = 0;
			name = name.Trim();
			for (int i = 0; i < name.Length; i++)
			{
				if (stringBuilder.Length >= maxLength)
				{
					flag = true;
					break;
				}
				bool flag3 = name[i] == '.';
				bool flag4 = flag3 || name[i] == ' ';
				if ((stringBuilder.Length != 0 || !flag4) && SPUtilityInternal.IsLegalCharInUrl(name[i], false, allowPoundPercent) && (!flag2 || !flag3))
				{
					stringBuilder.Append(name[i]);
					flag2 = flag3;
					if (!flag4)
					{
						num = stringBuilder.Length;
					}
				}
			}
			stringBuilder.Length = num;
			if (flag && truncationIndicator.Length < maxLength)
			{
				if (stringBuilder.Length > maxLength - truncationIndicator.Length)
				{
					stringBuilder.Length = maxLength - truncationIndicator.Length;
				}
				stringBuilder.Append(truncationIndicator);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x001AF398 File Offset: 0x001AD598
		private static string SanitizeFileExtension(string extension, string truncationIndicator, int maxLength)
		{
			if (string.IsNullOrEmpty(extension))
			{
				return string.Empty;
			}
			return "." + SPUtility.SanitizeFilenameAndTruncate(extension, truncationIndicator, maxLength - 1, SPUtilityInternal.DisallowPoundPercentUnsafe());
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x001AF3C4 File Offset: 0x001AD5C4
		private static void SanitizeFilenameAndTruncateCore(string basename, string extension, int maxLeafLength, string truncationIndicator, bool allowPoundPercent, out string newBasename, out string newExtension)
		{
			newExtension = SPUtility.SanitizeFileExtension(extension, truncationIndicator, maxLeafLength - 1 - truncationIndicator.Length);
			newBasename = SPUtility.SanitizeFilenameAndTruncate(basename, truncationIndicator, maxLeafLength - extension.Length, allowPoundPercent);
			if (string.IsNullOrEmpty(newBasename))
			{
				newBasename = Guid.NewGuid().ToString();
			}
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x001AF41C File Offset: 0x001AD61C
		internal static void SanitizeFilenameWithExtension(string basename, string extension, int maximumLength, bool allowPoundPercent, out string newBasename, out string newExtension)
		{
			string @string = SPResource.GetString("FileNameTruncationIndicator", new object[0]);
			SPUtility.SanitizeFilenameAndTruncateCore(basename, extension, maximumLength, @string, allowPoundPercent, out newBasename, out newExtension);
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x001AF448 File Offset: 0x001AD648
		internal static void PrepareRandomizedFilename(string basename, string extension, int maxLeafLength, string truncationIndicator, out string newBasename, out string newExtension, out string randomChars)
		{
			int length = truncationIndicator.Length;
			string text = " " + (new Random().Next(9000) + 1000).ToString(CultureInfo.InvariantCulture);
			extension = SPUtility.SanitizeFileExtension(extension, truncationIndicator, maxLeafLength - text.Length - 1 - length);
			int num = maxLeafLength - text.Length - extension.Length;
			if (basename.Length > num)
			{
				basename = SPUtility.SanitizeFilenameAndTruncate(basename, truncationIndicator, num, SPUtilityInternal.DisallowPoundPercentUnsafe());
			}
			newBasename = basename;
			newExtension = extension;
			randomChars = text;
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x001AF4D4 File Offset: 0x001AD6D4
		internal static T AddUniqueFile<T>(string basename, string extension, int maximumFilenameLength, bool allowPoundPercent, AddFileDelegate<T> AddFile)
		{
			string @string = SPResource.GetString("FileNameTruncationIndicator", new object[0]);
			SPUtility.SanitizeFilenameAndTruncateCore(basename, extension, maximumFilenameLength, @string, allowPoundPercent, out basename, out extension);
			T t;
			try
			{
				t = AddFile(basename + extension);
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode != -2130245363 && ex.ErrorCode != -2130245374 && ex.ErrorCode != -2130575305)
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1714975073U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "AddUniqueFile failed to create a file or folder.\nFilename: {0}\nErrorcode: {1}", new object[]
						{
							basename + extension,
							ex.ErrorCode
						});
					}
					throw;
				}
				string text;
				SPUtility.PrepareRandomizedFilename(basename, extension, maximumFilenameLength, @string, out basename, out extension, out text);
				try
				{
					t = AddFile(basename + text + extension);
				}
				catch (SPException ex2)
				{
					if (ex2.ErrorCode != -2130245363 && ex2.ErrorCode != -2130245374 && ex2.ErrorCode != -2130575305)
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
						{
							ULS.SendTraceTag(1714975074U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "AddUniqueFile failed to create a file or folder on a second attempt.\nFilename: {0}\nErrorcode: {1}", new object[]
							{
								basename + extension,
								ex2.ErrorCode
							});
						}
						throw;
					}
					int length = @string.Length;
					string text2 = " " + Guid.NewGuid().ToString();
					extension = SPUtility.SanitizeFileExtension(extension, @string, maximumFilenameLength - text2.Length - 1 - length);
					int num = maximumFilenameLength - text2.Length - extension.Length;
					if (basename.Length > num)
					{
						basename = SPUtility.SanitizeFilenameAndTruncate(basename, @string, num, allowPoundPercent);
					}
					t = AddFile(basename + text2 + extension);
				}
			}
			return t;
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x001AF6D8 File Offset: 0x001AD8D8
		public static SPListItem CreateNewDiscussion(SPListItemCollection items, string title)
		{
			ULS.SendTraceTag(3465315U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPUtility.CreateNewDiscussion: begin");
			if (items == null)
			{
				ULS.SendTraceTag(3465344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPUtility.CreateNewDiscussion: items is null");
				throw new ArgumentNullException("items");
			}
			SPList list = items.List;
			SPListItem splistItem = items.Add(list.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder);
			SPUtility.PrepareNewDiscussionItem(splistItem, title);
			ULS.SendTraceTag(3465345U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPUtility.CreateNewDiscussion: success");
			return splistItem;
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x001AF758 File Offset: 0x001AD958
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		public static SPListItem CreateNewDiscussion(SPList list, string title)
		{
			ULS.SendTraceTag(3465346U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPUtility.CreateNewDiscussion: begin");
			if (list == null)
			{
				ULS.SendTraceTag(3465347U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPUtility.CreateNewDiscussion: list is null");
				throw new ArgumentNullException("list");
			}
			SPListItem splistItem = list.AddItem(list.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder);
			SPUtility.PrepareNewDiscussionItem(splistItem, title);
			ULS.SendTraceTag(3465348U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPUtility.CreateNewDiscussion: success");
			return splistItem;
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x001AF7D0 File Offset: 0x001AD9D0
		[ClientCallableMethod(Name = "CreateNewDiscussionItem", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPListItem CreateNewDiscussion_Client(Guid listId, string title)
		{
			SPWeb web = SPContext.Current.Web;
			SPList listById = web.Lists.GetListById(listId, false);
			return SPUtility.CreateNewDiscussion(listById, title);
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x001AF800 File Offset: 0x001ADA00
		internal static void PrepareNewDiscussionItem(SPListItem item, string title)
		{
			SPList parentList = item.ParentList;
			item["Title"] = title;
			SPContentTypeId directChildContentType = parentList.GetDirectChildContentType(SPBuiltInContentTypeId.Discussion);
			item["ContentType"] = parentList.ContentTypes[directChildContentType].Name;
			item["ThreadIndex"] = SPUtility.CreateThreadIndex(null, parentList.ParentWeb.ServerNow);
			item["MessageId"] = SPUtility.GenerateMessageId();
			item.SetAsDiscussionRoot();
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x001AF87C File Offset: 0x001ADA7C
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		public static SPListItem CreateNewDiscussionReply(SPListItem parent)
		{
			ULS.SendTraceTag(3465349U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPUtility.CreateNewDiscussionReply: begin");
			if (parent == null || parent.ListItems == null)
			{
				ULS.SendTraceTag(3465350U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPUtility.CreateNewDiscussionReply: parent is null, or parent's ListItems is null");
				throw new ArgumentNullException();
			}
			SPList parentList = parent.ParentList;
			string text = (string)parent["ThreadIndex"];
			if (string.IsNullOrEmpty(text))
			{
				text = SPUtility.CreateThreadIndex(null, parentList.ParentWeb.ServerNow);
				parent["ThreadIndex"] = text;
				parent.Update();
			}
			bool flag = parent.FileSystemObjectType == SPFileSystemObjectType.Folder;
			string text2 = parent["FileRef"].ToString();
			SPListItem splistItem;
			if (flag)
			{
				if (!SPKillSwitch.IsActivated(SPUtility.AttachmentsDecodedUrlKillSwitch, "12/10/2017", "Use DecodedUrl for Discussion."))
				{
					splistItem = parent.ListItems.Add(SPResourcePath.FromDecodedUrl(text2), SPFileSystemObjectType.File, null);
				}
				else
				{
					splistItem = parent.ListItems.Add(text2, SPFileSystemObjectType.File);
				}
				splistItem["ParentFolderId"] = parent.ID;
			}
			else
			{
				if (!SPKillSwitch.IsActivated(SPUtility.AttachmentsDecodedUrlKillSwitch, "12/10/2017", "Use DecodedUrl for Discussion."))
				{
					splistItem = parent.ListItems.Add(SPResourcePath.FromDecodedUrl("/" + SPUtility.GetUrlDirectory(text2)), SPFileSystemObjectType.File, null);
				}
				else
				{
					splistItem = parent.ListItems.Add("/" + SPUtility.GetUrlDirectory(text2), SPFileSystemObjectType.File);
				}
				splistItem["ParentFolderId"] = parent["ParentFolderId"];
			}
			SPContentTypeId directChildContentType = parentList.GetDirectChildContentType(SPBuiltInContentTypeId.Message);
			SPContentType spcontentType = parentList.ContentTypes[directChildContentType];
			SPField fieldByInternalName = splistItem.Fields.GetFieldByInternalName("ParentItemEditor", false);
			SPField fieldByInternalName2 = splistItem.Fields.GetFieldByInternalName("ParentItemID", false);
			if (fieldByInternalName != null && parent["Editor"] != null)
			{
				SPFieldUserValue spfieldUserValue = new SPFieldUserValue(parent.Web, (string)parent["Editor"]);
				if (spfieldUserValue.LookupId != -1)
				{
					splistItem[fieldByInternalName.Id] = parent["Editor"];
				}
			}
			if (fieldByInternalName2 != null)
			{
				splistItem[fieldByInternalName2.Id] = parent.ID;
			}
			splistItem["ContentType"] = spcontentType.Name;
			splistItem["MessageId"] = SPUtility.GenerateMessageId();
			splistItem["ThreadIndex"] = SPUtility.CreateThreadIndex(text, parentList.ParentWeb.ServerNow);
			splistItem.SetAsDiscussionReply();
			ULS.SendTraceTag(3465351U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPUtility.CreateNewDiscussionReply: success");
			return splistItem;
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x001AFB00 File Offset: 0x001ADD00
		[ClientCallable]
		public static void MarkDiscussionAsFeatured(string listID, string topicIDs)
		{
			SPUtility.ChangeDiscussionFeatured(listID, topicIDs, true);
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x001AFB0A File Offset: 0x001ADD0A
		[ClientCallable]
		public static void UnmarkDiscussionAsFeatured(string listID, string topicIDs)
		{
			SPUtility.ChangeDiscussionFeatured(listID, topicIDs, false);
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x001AFC8C File Offset: 0x001ADE8C
		private static void ChangeDiscussionFeatured(string listID, string topicIDs, bool featured)
		{
			if (topicIDs == null)
			{
				throw new ArgumentNullException("topicIDs");
			}
			SPContext spcontext = SPContext.Current;
			if (spcontext != null && spcontext.Web != null)
			{
				SPWeb web = spcontext.Web;
				if (!web.DoesUserHavePermissions(SPBasePermissions.CancelCheckout))
				{
					return;
				}
				if (!SPUtility.ValidateFormDigest())
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
				}
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(web.Site.ID))
					{
						using (SPWeb spweb = spsite.OpenWeb(web.ID))
						{
							SPList splist = spweb.Lists[new Guid(listID)];
							if (splist != null)
							{
								string[] array = topicIDs.Split(new char[] { ',' });
								foreach (string text in array)
								{
									int num;
									if (!int.TryParse(text, out num))
									{
										throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeaturedDiscussionsInvalidItemId", new object[0]));
									}
									SPListItem itemById = splist.GetItemById(num);
									if (itemById["IsFeatured"] == null || (bool)itemById["IsFeatured"] != featured)
									{
										itemById["IsFeatured"] = featured;
										itemById.SystemUpdate();
									}
								}
							}
						}
					}
				});
			}
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x001AFD38 File Offset: 0x001ADF38
		public static string AddDefaultWikiContent(SPList wikiList)
		{
			return SPUtility.AddDefaultWikiContent(wikiList, true);
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x001AFD44 File Offset: 0x001ADF44
		internal static string AddDefaultWikiContent(SPList wikiList, bool setWelcomePage)
		{
			if (wikiList == null || wikiList.BaseTemplate != SPListTemplateType.WebPageLibrary)
			{
				throw new ArgumentException(SPResource.GetString("OnlyInWikiLibraries", new object[0]));
			}
			SPFolder rootFolder = wikiList.RootFolder;
			SPFileCollection files = rootFolder.Files;
			SPWeb parentWeb = wikiList.ParentWeb;
			string text = rootFolder.ServerRelativeUrl + "/" + SPUtility.GetLocalizedString("$Resources:core,WikiLibraryHowToUse;.aspx", "core", parentWeb.Language);
			SPFile spfile = parentWeb.GetFile(text);
			if (!spfile.Exists)
			{
				spfile = files.Add(text, SPTemplateFileType.WikiPage);
				SPListItem listItem = spfile.GetListItem(new string[] { "WikiField" });
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<table id=\"layoutsTable\" style=\"width: 100%;\">");
				stringBuilder.Append("<tbody><tr><td>");
				stringBuilder.Append("<div class=\"ms-rte-layoutszone-outer\" style=\"width:99.9%\">");
				stringBuilder.Append("<div class=\"ms-rte-layoutszone-inner\" style=\"min-height:60px;word-wrap:break-word\">");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part1a;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part1b;");
				stringBuilder.Append("<br /><br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part2a;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part2b;");
				stringBuilder.Append("<br /><br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part3a;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part3b;");
				stringBuilder.Append("<br /><br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part3c;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part3d;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part3e;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part3f;");
				stringBuilder.Append("<br /><br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part3h;");
				stringBuilder.Append("<br /><br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part3i;");
				stringBuilder.Append("<br /><br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part4a;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part4b;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("<ol><li>");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part4c;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part4d;");
				stringBuilder.Append("<br /></li><br /><li>");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part4e;");
				stringBuilder.Append("<br />");
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part4f_15;");
				}
				else
				{
					stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part4f;");
				}
				stringBuilder.Append("</li></ol><br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part5a;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part5b;");
				stringBuilder.Append("<br /><br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part6a;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part6b;");
				stringBuilder.Append("<br /><br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part7a;");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part7b;");
				stringBuilder.Append("<br /><br />");
				stringBuilder.Append("<br />");
				stringBuilder.Append("$Resources:core,WikiLibraryHowToUseContent_Part8;");
				stringBuilder.Append("<div></div>");
				stringBuilder.Append("</div></div>");
				stringBuilder.Append("</td></tr></tbody>");
				stringBuilder.Append("</table>");
				stringBuilder.Append("<span id=\"layoutsData\" style=\"display:none\">false,false,1</span>");
				listItem["WikiField"] = SPUtility.GetLocalizedString(stringBuilder.ToString(), "core", parentWeb.Language);
				listItem.UpdateOverwriteVersion();
			}
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageName;.aspx", "core", parentWeb.Language);
			string text2 = rootFolder.ServerRelativeUrl + "/" + localizedString;
			SPFile spfile2 = parentWeb.GetFile(text2);
			if (!spfile2.Exists)
			{
				spfile2 = files.Add(text2, SPTemplateFileType.WikiPage);
				SPListItem listItem2 = spfile2.GetListItem(new string[] { "WikiField" });
				StringBuilder stringBuilder2 = new StringBuilder("<table id=\"layoutsTable\" style=\"width: 100%;\">");
				stringBuilder2.Append("<tbody><tr><td>");
				stringBuilder2.Append("<div class=\"ms-rte-layoutszone-outer\" style=\"width:99.9%\">");
				stringBuilder2.Append("<div class=\"ms-rte-layoutszone-inner\" style=\"min-height:60px;word-wrap:break-word\">");
				stringBuilder2.Append(string.Format(CultureInfo.CurrentCulture, SPUtility.GetLocalizedString("$Resources:core,WikiLibraryHomeContent;", "core", parentWeb.Language), new object[] { SPUtility.GetLocalizedString("$Resources:core,WikiLibraryHowToUse;", "core", parentWeb.Language) }));
				stringBuilder2.Append("</div></div>");
				stringBuilder2.Append("</td></tr></tbody>");
				stringBuilder2.Append("</table>");
				stringBuilder2.Append("<span id=\"layoutsData\" style=\"display:none\">false,false,1</span>");
				listItem2["WikiField"] = stringBuilder2.ToString();
				listItem2.UpdateOverwriteVersion();
			}
			if (setWelcomePage)
			{
				rootFolder.WelcomePage = localizedString;
				rootFolder.Update();
			}
			return parentWeb.GetServerRelativeUrlFromUrl(text2, true, false);
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x001B028C File Offset: 0x001AE48C
		internal static bool ValidateWikiPageName(string serverRelativeUrl, string pageName, SPWeb web, out string errorMessage)
		{
			if (serverRelativeUrl == null)
			{
				throw new ArgumentNullException("serverRelativeUrl");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (serverRelativeUrl.Length == 0 || serverRelativeUrl[0] != '/')
			{
				throw new ArgumentOutOfRangeException("serverRelativeUrl");
			}
			int num = serverRelativeUrl.LastIndexOf('.');
			string text = "";
			if (num != -1)
			{
				text = serverRelativeUrl.Substring(num);
			}
			string text2 = pageName + text;
			if (string.IsNullOrEmpty(pageName))
			{
				errorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
				return false;
			}
			if (!SPUrlUtility.IsLegalFileName(text2))
			{
				errorMessage = SPResource.GetString("CreateWebPageInvalidName", new object[] { text2 });
				return false;
			}
			if (web.GetFile(serverRelativeUrl).Exists)
			{
				errorMessage = SPResource.GetString("CreateWebPageDuplicateTitle", new object[0]);
				return false;
			}
			errorMessage = null;
			return true;
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x001B035C File Offset: 0x001AE55C
		public static SPFile CreateNewWikiPage(SPList wikiList, string url)
		{
			if (wikiList == null)
			{
				throw new ArgumentException();
			}
			SPWeb parentWeb = wikiList.ParentWeb;
			string serverRelativeUrlFromUrl = parentWeb.GetServerRelativeUrlFromUrl(url);
			SPUtility.CreateParentFoldersForFile(wikiList, url, false);
			SPFileCollection files = wikiList.RootFolder.Files;
			return files.Add(serverRelativeUrlFromUrl, SPTemplateFileType.WikiPage);
		}

		// Token: 0x06001971 RID: 6513 RVA: 0x001B03A0 File Offset: 0x001AE5A0
		public static void CreateParentFoldersForFile(SPList list, string url, bool createAsListItem)
		{
			if (list == null)
			{
				throw new ArgumentException();
			}
			SPWeb parentWeb = list.ParentWeb;
			string text = parentWeb.GetServerRelativeUrlFromUrl(url);
			string serverRelativeUrl = list.RootFolder.ServerRelativeUrl;
			if (!text.StartsWith(serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException();
			}
			int num = text.IndexOf('?');
			if (num >= 0)
			{
				text = text.Substring(0, num);
			}
			string text2;
			string text3;
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(text, out text2, out text3);
			text2 = '/' + text2;
			if (text2.Length > serverRelativeUrl.Length)
			{
				ArrayList arrayList = new ArrayList();
				string text4 = text2;
				SPFolder spfolder;
				for (;;)
				{
					spfolder = parentWeb.GetFolder(text4);
					if (spfolder.Exists)
					{
						break;
					}
					string text5;
					string text6;
					Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(text4, out text5, out text6);
					text4 = '/' + text5;
					arrayList.Add(text6);
				}
				for (int i = arrayList.Count - 1; i >= 0; i--)
				{
					string text7 = arrayList[i].ToString();
					if (createAsListItem)
					{
						SPListItemCollection splistItemCollection;
						if (string.Compare(text4, serverRelativeUrl, StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							splistItemCollection = list.GetItems(SPQuery.TrivialQuery);
						}
						else
						{
							splistItemCollection = spfolder.Item.ListItems;
						}
						SPListItem splistItem = splistItemCollection.Add(text4, SPFileSystemObjectType.Folder, text7);
						splistItem["Title"] = text7;
						splistItem.Update();
						spfolder = splistItem.Folder;
						text4 = text4 + '/' + text7;
					}
					else
					{
						text4 = text4 + '/' + text7;
						spfolder = spfolder.SubFolders.Add(text4);
					}
				}
			}
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x001B0528 File Offset: 0x001AE728
		internal static SPList GetSharedDocumentsList(SPWeb web)
		{
			SPList splist = null;
			try
			{
				if (web.Site.CompatibilityLevel >= 15)
				{
					splist = web.Lists[SPUtility.GetLocalizedString("$Resources:core,shareddocuments_Title_15;", "core", web.Language)];
				}
				else
				{
					splist = web.Lists[SPUtility.GetLocalizedString("$Resources:core,shareddocuments_Title;", "core", web.Language)];
				}
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(2447566U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetSharedDocumentsList: Shared Documents list was not found.");
			}
			return splist;
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x001B05B8 File Offset: 0x001AE7B8
		private static SPWeb GetWebFromWikiPage(SPFile wikiPage, out SPListItem homeItem)
		{
			if (wikiPage == null)
			{
				throw new ArgumentNullException("wikiPage");
			}
			homeItem = wikiPage.GetListItem(new string[] { "WikiField" });
			if (homeItem == null)
			{
				throw new ArgumentException(SPResource.GetString("OnlyInWikiLibraries", new object[0]));
			}
			SPList parentList = homeItem.ParentList;
			if (parentList == null || parentList.BaseTemplate != SPListTemplateType.WebPageLibrary)
			{
				throw new ArgumentException(SPResource.GetString("OnlyInWikiLibraries", new object[0]));
			}
			return parentList.ParentWeb;
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x001B0638 File Offset: 0x001AE838
		internal static string EnsureWikiPageHomePage(SPWeb web, SPUtility.ProvisionWikiPage provisionWikiPage)
		{
			if (web == null)
			{
				throw new SPException(SPResource.GetString("NoWebException", new object[0]));
			}
			SPList splist = web.SitePagesLibrary;
			SPList splist2 = web.SiteAssetsLibrary;
			if (splist == null)
			{
				splist = web.Lists.EnsureSitePagesLibrary();
			}
			if (splist2 == null)
			{
				splist2 = web.Lists.EnsureSiteAssetsLibrary();
			}
			if (splist == null || splist2 == null)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			if (splist.BaseTemplate != SPListTemplateType.WebPageLibrary)
			{
				throw new SPException(SPResource.GetString("OnlyInWikiLibraries", new object[0]));
			}
			if (splist.ParentWeb != web)
			{
				throw new SPException(SPResource.GetString("WikiNotInWebException", new object[0]));
			}
			bool flag = 0 == splist.ItemCount;
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageName;", "core", web.Language);
			string text = string.Concat(new object[]
			{
				splist.RootFolder.ServerRelativeUrl,
				'/',
				localizedString,
				".aspx"
			});
			SPFile spfile = web.GetFile(text);
			if (!spfile.Exists)
			{
				spfile = SPUtility.CreateNewWikiPage(splist, text);
				provisionWikiPage(spfile);
			}
			else
			{
				ULS.SendTraceTag(2470595U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[EnsureWikiPageHomePage] " + text + " already exists. Will not create a new one.");
			}
			if (flag)
			{
				SPUtility.AddDefaultWikiContent(splist, false);
			}
			return text;
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x001B0794 File Offset: 0x001AE994
		internal static string RenderListViewWebPartForWikiPage(SPList list, SPLimitedWebPartManager lwpm, bool bHasFeed)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (lwpm == null)
			{
				throw new ArgumentNullException("lwpm");
			}
			SPWebPartManager webPartManager = lwpm.WebPartManager;
			SPWeb web = webPartManager.Web;
			Microsoft.SharePoint.WebPartPages.WebPart webPart = SearchSTS.CreateWebPartFromList(list, web);
			XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
			Guid guid;
			string text = SPUtility.RenderWebPartForWikiPage(lwpm, webPart, out guid);
			if (web.Site.CompatibilityLevel < 15 || !bHasFeed)
			{
				list.Views.SetViewsStateAsDirty();
				SPView view = list.GetView(guid);
				view.RowLimit = 15U;
				if (web.Site.CompatibilityLevel < 15)
				{
					view.SetToolbarType("Freeform");
				}
				view.Update();
			}
			else
			{
				((IListWebPart)xsltListViewWebPart).ViewId = 50;
				xsltListViewWebPart.ViewGuid = string.Empty;
				webPartManager.SaveChanges(xsltListViewWebPart.StorageKey);
			}
			return text;
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x001B085C File Offset: 0x001AEA5C
		private static string RenderGettingStartedWebpartForWikiPage(SPLimitedWebPartManager lwpm)
		{
			string empty = string.Empty;
			Guid guid;
			return SPUtility.RenderWebPartForWikiPage(lwpm, new GettingStartedWebPart
			{
				BaseViewID = "2",
				ChromeType = PartChromeType.None,
				Title = "$Resources:core,GettingStartedWebPartTitle;"
			}, out guid);
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x001B08A0 File Offset: 0x001AEAA0
		internal static string RenderWebPartForWikiPage(SPLimitedWebPartManager lwpm, Microsoft.SharePoint.WebPartPages.WebPart webpart, out Guid viewId)
		{
			Guid guid = Guid.NewGuid();
			webpart.ID = Microsoft.SharePoint.WebPartPages.Utility.StorageKeyToID(guid);
			viewId = lwpm.AddWebPartInternal(webpart, "wpz", 0, false);
			string text = guid.ToString();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(WikiPageWebPartSaver.s_wikiWebPartPlaceHolder);
			stringBuilder.Append(text);
			stringBuilder.Append("\" id=\"div_");
			stringBuilder.Append(text);
			stringBuilder.Append("\"></div>\n");
			stringBuilder.Append("  <div class=\"ms-rtestate-read\" id=\"vid_");
			stringBuilder.Append(text);
			stringBuilder.Append("\" style=\"display:none\"></div>\n");
			stringBuilder.Append("</div>\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x001B0950 File Offset: 0x001AEB50
		private static string RenderWikiPageHomePageGettingStartedNavItem(string targetUrl, string displayText)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("      <li><a href=\"");
			stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(targetUrl, false)));
			stringBuilder.Append("\">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(displayText));
			stringBuilder.Append("</a></li>\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x001B09B0 File Offset: 0x001AEBB0
		public static bool ShouldUpdateHomePageWithSiteFeed(SPWeb web)
		{
			int webTemplateId = web.WebTemplateId;
			return (webTemplateId == 1 || webTemplateId == 6115) && (!web.Provisioned || (string)web.AllProperties["EnableSiteFeedOnHomePage"] == "1");
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x001B09FC File Offset: 0x001AEBFC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void ProvisionWikiPageHomePageWithSiteFeed(SPFile wikiPage, Microsoft.SharePoint.WebPartPages.WebPart siteFeedWebPart)
		{
			SPListItem splistItem;
			SPWeb webFromWikiPage = SPUtility.GetWebFromWikiPage(wikiPage, out splistItem);
			if (webFromWikiPage.Site.CompatibilityLevel < 15)
			{
				ULS.SendTraceTag(2447567U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ProvisionWikiPageHomePageWithSiteFeed: skipping home page update since this is a v14 web.");
				return;
			}
			SPList sharedDocumentsList = SPUtility.GetSharedDocumentsList(webFromWikiPage);
			if (sharedDocumentsList == null)
			{
				ULS.SendTraceTag(2447568U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ProvisionWikiPageHomePageWithSiteFeed: skipping home page update since Shared Documents list was not found.");
				return;
			}
			int num = 0;
			int num2 = 3;
			string[] array = new string[num2];
			using (SPLimitedWebPartManager limitedWebPartManager = wikiPage.GetLimitedWebPartManager(PersonalizationScope.Shared))
			{
				List<global::System.Web.UI.WebControls.WebParts.WebPart> list = new List<global::System.Web.UI.WebControls.WebParts.WebPart>(limitedWebPartManager.WebParts.Count);
				foreach (object obj in limitedWebPartManager.WebParts)
				{
					global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
					list.Add(webPart);
				}
				foreach (global::System.Web.UI.WebControls.WebParts.WebPart webPart2 in list)
				{
					limitedWebPartManager.DeleteWebPart(webPart2);
				}
				array[num] = SPUtility.RenderGettingStartedWebpartForWikiPage(limitedWebPartManager);
				int num3 = num + 1;
				int num4 = num + 2;
				Guid guid;
				array[num3] = SPUtility.RenderWebPartForWikiPage(limitedWebPartManager, siteFeedWebPart, out guid);
				array[num4] = SPUtility.RenderListViewWebPartForWikiPage(sharedDocumentsList, limitedWebPartManager, true);
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			string text = "<div class=\"ms-rte-layoutszone-outer\" style=\"width:100%\"><div class=\"ms-rte-layoutszone-inner\" style=\"word-wrap:break-word;margin:0px;border:0px;\"";
			string text2 = "</div></div>";
			string text3 = "49.95%";
			string text4 = "2";
			stringBuilder2.Append(string.Concat(new string[]
			{
				"\r\n            <td colspan=\"",
				text4,
				"\">",
				text,
				array[0],
				text2,
				"</td>"
			}));
			stringBuilder3.Append(string.Concat(new string[]
			{
				"\r\n            <td style=\"width:",
				text3,
				"\">",
				text,
				array[1],
				text2,
				"</td>"
			}));
			stringBuilder3.Append(string.Concat(new string[]
			{
				"\r\n            <td class=\"ms-wiki-columnSpacing\" style=\"width:",
				text3,
				"\">",
				text,
				array[2],
				text2,
				"</td>"
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				"\r\n            <table id=\"layoutsTable\" style=\"width: 100%\">\r\n                <tbody>\r\n                    <tr style=\"vertical-align:top\">",
				stringBuilder2.ToString(),
				"\r\n                    </tr>\r\n                    <tr style=\"vertical-align:top\">",
				stringBuilder3.ToString(),
				"\r\n                    </tr>\r\n                </tbody>\r\n            </table>\r\n            <span id=\"layoutsData\" style=\"display: none\">true,false,",
				text4,
				"</span>"
			}));
			splistItem["WikiField"] = stringBuilder.ToString();
			splistItem.UpdateOverwriteVersion();
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x001B0CEC File Offset: 0x001AEEEC
		public static string FormatStringWithListType(string format, SPList list, bool bInLowerCase)
		{
			string text;
			switch (list.BaseType)
			{
			case SPBaseType.GenericList:
				if (list.BaseTemplate != SPListTemplateType.DiscussionBoard)
				{
					goto IL_0131;
				}
				break;
			case SPBaseType.DocumentLibrary:
			{
				SPListTemplateType baseTemplate = list.BaseTemplate;
				if (SPListTemplateType.PictureLibrary == baseTemplate)
				{
					text = SPResource.GetString(bInLowerCase ? "ReqAccPictureLibrary" : "ReqAccPictureLibraryUp", new object[0]);
					goto IL_014C;
				}
				if (SPListTemplateType.XMLForm == baseTemplate)
				{
					text = SPResource.GetString(bInLowerCase ? "ReqAccFormLibrary" : "ReqAccFormLibraryUp", new object[0]);
					goto IL_014C;
				}
				if (SPListTemplateType.DataConnectionLibrary == baseTemplate)
				{
					text = SPResource.GetString(bInLowerCase ? "ReqAccDataConnectionLibrary" : "ReqAccDataConnectionLibraryUp", new object[0]);
					goto IL_014C;
				}
				if (SPListTemplateType.ListTemplateCatalog == baseTemplate || SPListTemplateType.SolutionCatalog == baseTemplate || SPListTemplateType.WebTemplateCatalog == baseTemplate || SPListTemplateType.WebPartCatalog == baseTemplate)
				{
					text = SPResource.GetString(bInLowerCase ? "ReqAccGallery" : "ReqAccGalleryUp", new object[0]);
					goto IL_014C;
				}
				text = SPResource.GetString(bInLowerCase ? "ReqAccDocumentLibrary" : "ReqAccDocumentLibraryUp", new object[0]);
				goto IL_014C;
			}
			case SPBaseType.Unused:
				goto IL_0131;
			case SPBaseType.DiscussionBoard:
				break;
			case SPBaseType.Survey:
				text = SPResource.GetString(bInLowerCase ? "ReqAccSurvey" : "ReqAccSurveyUp", new object[0]);
				goto IL_014C;
			default:
				goto IL_0131;
			}
			text = SPResource.GetString(bInLowerCase ? "ReqAccDiscussionBoard" : "ReqAccDiscussionBoardUp", new object[0]);
			goto IL_014C;
			IL_0131:
			text = SPResource.GetString(bInLowerCase ? "ReqAccList" : "ReqAccListUp", new object[0]);
			IL_014C:
			return string.Format(CultureInfo.InvariantCulture, format, new object[] { text });
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x001B0E5C File Offset: 0x001AF05C
		public static string FormatStringWithListType(string format, SPList list)
		{
			return SPUtility.FormatStringWithListType(format, list, true);
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x001B0E68 File Offset: 0x001AF068
		internal static string FormatStringForTextField(string format, string input)
		{
			string text = string.Format(CultureInfo.InvariantCulture, format, new object[] { input });
			int num = 255;
			if (text.Length > num)
			{
				input = input.Substring(0, input.Length - (text.Length - num));
				text = string.Format(CultureInfo.InvariantCulture, format, new object[] { input });
			}
			return text;
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x001B0ED0 File Offset: 0x001AF0D0
		internal static string FormatStringForTextField(string format, string input1, string input2)
		{
			string text = string.Format(CultureInfo.InvariantCulture, format, new object[] { input1, input2 });
			int num = 255;
			if (text.Length > num)
			{
				text = text.Substring(0, num - 3) + "...";
			}
			return text;
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x001B0F20 File Offset: 0x001AF120
		internal static string FormatStringForTextField(string format, string input1, string input2, string input3)
		{
			string text = string.Format(CultureInfo.InvariantCulture, format, new object[] { input1, input2, input3 });
			int num = 255;
			if (text.Length > num)
			{
				text = text.Substring(0, num - 3) + "...";
			}
			return text;
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x001B0F74 File Offset: 0x001AF174
		internal static bool ViewSelectorMenuCanShowViewOption(SPList list, SPView view, ViewSelectorMenuOptions option)
		{
			if (list == null)
			{
				return false;
			}
			bool flag = list.BaseType == SPBaseType.DocumentLibrary;
			switch (option)
			{
			case ViewSelectorMenuOptions.Merge:
				if (flag && list.DoesUserHavePermissionsForUI(SPBasePermissions.OpenItems))
				{
					Guid guid = new Guid("{086F2B30-460C-4251-B75A-DA88A5B205C1}");
					return list.Fields.GetFieldById(guid, false) != null;
				}
				break;
			case ViewSelectorMenuOptions.Repair:
				if (flag && list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems))
				{
					Guid guid2 = new Guid("{11851948-B05E-41be-9D9F-BC3BF55D1DE3}");
					return list.Fields.GetFieldById(guid2, false) != null;
				}
				break;
			case ViewSelectorMenuOptions.Create:
			case ViewSelectorMenuOptions.Edit:
			{
				bool flag2 = list.BaseType != SPBaseType.Survey;
				bool flag3 = view != null && view.BaseViewID == "9";
				if (flag2 && (!flag || !flag3) && (list.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists) || list.DoesUserHavePermissionsForUI(SPBasePermissions.ManagePersonalViews)))
				{
					if (option == ViewSelectorMenuOptions.Create)
					{
						return list.BaseTemplate != SPListTemplateType.TextBox;
					}
					bool flag4 = view != null && view.PersonalView;
					return list.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists) || (flag4 && list.DoesUserHavePermissionsForUI(SPBasePermissions.ManagePersonalViews));
				}
				break;
			}
			case ViewSelectorMenuOptions.Approve:
				return list.EnableModeration && list.DoesUserHavePermissionsForUI(SPBasePermissions.ApproveItems);
			}
			return false;
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x001B10C0 File Offset: 0x001AF2C0
		internal static SPResourcePath ServerRelativeUrlForStore(SPResourcePath serverRelativeUrl)
		{
			return SPResourcePath.FromDecodedUrl(SPUtility.ServerRelativeUrlForStore(SPResourcePath.GetDecodedUrlOrDefault(serverRelativeUrl)));
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x001B10D2 File Offset: 0x001AF2D2
		internal static string ServerRelativeUrlForStore(string serverRelativeUrl)
		{
			return serverRelativeUrl.TrimStart(SPUtility.s_rgSlash);
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x001B10E0 File Offset: 0x001AF2E0
		[Obsolete]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void DumpTypes(Assembly assm)
		{
			if (assm == null)
			{
				throw new ArgumentNullException("assm");
			}
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					Type[] types = assm.GetTypes();
					for (int i = 0; i < types.Length; i++)
					{
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x001B114C File Offset: 0x001AF34C
		internal static string XmlGetAttrVal(XmlNode xn, string attr)
		{
			XmlAttribute xmlAttribute = xn.Attributes[attr];
			if (xmlAttribute != null)
			{
				return xmlAttribute.Value;
			}
			return null;
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x001B1174 File Offset: 0x001AF374
		internal static bool XmlIsAttrTrue(XmlNode xn, string attr)
		{
			XmlAttribute xmlAttribute = xn.Attributes[attr];
			bool flag = false;
			if (xmlAttribute != null)
			{
				try
				{
					flag = bool.Parse(xmlAttribute.Value);
				}
				catch (ArgumentNullException)
				{
				}
				catch (FormatException)
				{
				}
			}
			return flag;
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x001B11C4 File Offset: 0x001AF3C4
		internal static bool? XmlIsAttrTrueOrNull(XmlNode xn, string attr)
		{
			XmlAttribute xmlAttribute = xn.Attributes[attr];
			bool flag = false;
			if (xmlAttribute == null)
			{
				return null;
			}
			try
			{
				flag = bool.Parse(xmlAttribute.Value);
			}
			catch (ArgumentNullException)
			{
			}
			catch (FormatException)
			{
			}
			return new bool?(flag);
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x001B1224 File Offset: 0x001AF424
		internal static bool XmlIsAttrFalse(XmlNode xn, string attr)
		{
			XmlAttribute xmlAttribute = xn.Attributes[attr];
			bool flag = false;
			if (xmlAttribute != null)
			{
				try
				{
					flag = !bool.Parse(xmlAttribute.Value);
				}
				catch (ArgumentNullException)
				{
				}
				catch (FormatException)
				{
				}
			}
			return flag;
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x001B1278 File Offset: 0x001AF478
		internal static T XmlAttrAsT<T>(XmlNode xn, string attr, T nDefault)
		{
			XmlAttribute xmlAttribute = xn.Attributes[attr];
			T t = nDefault;
			if (xmlAttribute != null)
			{
				try
				{
					t = (T)((object)Convert.ChangeType(xmlAttribute.Value, typeof(T), NumberFormatInfo.InvariantInfo));
				}
				catch (ArgumentNullException)
				{
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
			}
			return t;
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x001B12EC File Offset: 0x001AF4EC
		internal static int XmlAttrAsInt32(XmlNode xn, string attr, int nDefault)
		{
			XmlAttribute xmlAttribute = xn.Attributes[attr];
			int num = nDefault;
			if (xmlAttribute != null)
			{
				try
				{
					num = int.Parse(xmlAttribute.Value, NumberFormatInfo.InvariantInfo);
				}
				catch (ArgumentNullException)
				{
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
			}
			return num;
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x001B1350 File Offset: 0x001AF550
		internal static bool XmlAttrAsBool(XmlNode xmlNode, string attributeName)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes[attributeName];
			return xmlAttribute != null && string.Compare(xmlAttribute.Value, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x001B1388 File Offset: 0x001AF588
		internal static SPBasePermissions XmlAttrAsPermissions(XmlNode xn, string attr)
		{
			XmlAttribute xmlAttribute = xn.Attributes[attr];
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			if (xmlAttribute != null)
			{
				try
				{
					spbasePermissions = (SPBasePermissions)Enum.Parse(typeof(SPBasePermissions), xmlAttribute.Value, true);
				}
				catch (ArgumentNullException)
				{
				}
				catch (ArgumentException)
				{
				}
			}
			return spbasePermissions;
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x001B13EC File Offset: 0x001AF5EC
		internal static bool IsNumber(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return false;
			}
			bool flag = true;
			for (int i = 0; i < s.Length; i++)
			{
				if (!char.IsNumber(s[i]))
				{
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x001B1429 File Offset: 0x001AF629
		internal static bool IsInstanceID(string rawID)
		{
			return !SPUtility.IsNumber(rawID) && SPUtility.IsValidStringInput("^\\d+.0.\\d\\d\\d\\d-\\d\\d-\\d\\dT\\d\\d:\\d\\d:\\d\\dZ$", rawID);
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x001B1440 File Offset: 0x001AF640
		internal static bool IsExceptionID(string rawID)
		{
			return !SPUtility.IsNumber(rawID) && SPUtility.IsValidStringInput("^\\d+.1.\\d+$", rawID);
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x001B1457 File Offset: 0x001AF657
		internal static bool IsDeletedExceptionID(string rawID)
		{
			return !SPUtility.IsNumber(rawID) && SPUtility.IsValidStringInput("^\\d+.2.\\d+$", rawID);
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x001B146E File Offset: 0x001AF66E
		internal static string GetID(string rawID)
		{
			return SPUtility.GetID(rawID, SPUtility.SPItemIdType.ItemId);
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x001B1478 File Offset: 0x001AF678
		internal static string GetID(string rawID, SPUtility.SPItemIdType typeId)
		{
			if ((typeId == SPUtility.SPItemIdType.ItemId || typeId == SPUtility.SPItemIdType.MasterSeriesId) && SPUtility.IsNumber(rawID))
			{
				return rawID;
			}
			bool flag = false;
			bool flag2 = false;
			if (SPUtility.IsInstanceID(rawID))
			{
				SPUtility.CreateDateTimeFromISO8601DateTimeString(rawID.Substring(rawID.LastIndexOf('.') + 1));
				flag = true;
			}
			else
			{
				flag2 = SPUtility.IsExceptionID(rawID);
			}
			switch (typeId)
			{
			case SPUtility.SPItemIdType.ItemId:
				if (flag || flag2)
				{
					return rawID.Substring(0, rawID.IndexOf('.'));
				}
				break;
			case SPUtility.SPItemIdType.RecurrenceInstanceId:
				if (flag)
				{
					return rawID;
				}
				if (flag2)
				{
					return rawID.Substring(0, rawID.IndexOf('.'));
				}
				break;
			case SPUtility.SPItemIdType.MasterSeriesId:
				if (flag)
				{
					return rawID.Substring(0, rawID.IndexOf('.'));
				}
				if (flag2)
				{
					return rawID.Substring(rawID.LastIndexOf('.') + 1);
				}
				break;
			}
			throw new ArgumentException();
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x001B1534 File Offset: 0x001AF734
		internal static byte[] ByteArrayFromString(string str)
		{
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			return utf8Encoding.GetBytes(str);
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x001B1550 File Offset: 0x001AF750
		internal static string StringFromByteArray(byte[] rgb)
		{
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			return utf8Encoding.GetString(rgb);
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x001B156A File Offset: 0x001AF76A
		public static string GetServerRelativeUrlFromPrefixedUrl(string prefixedUrl)
		{
			if (string.IsNullOrEmpty(prefixedUrl) || SPContext.Current == null)
			{
				return prefixedUrl;
			}
			return SPUtility.UrlFromPrefixedUrlCore(prefixedUrl, null, null);
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x001B1585 File Offset: 0x001AF785
		public static string ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls(string value)
		{
			return SPUtility.ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls(value, false);
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x001B1590 File Offset: 0x001AF790
		public static string ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls(string value, bool ecmaScriptStringLiteralEncode)
		{
			if (value == null)
			{
				return null;
			}
			if (value.Length <= 0)
			{
				return string.Empty;
			}
			string text = SPUtility.GetServerRelativeUrlFromPrefixedUrl(SPUtility.WebRelativeUrlPrefix);
			string text2 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(SPUtility.SiteRelativeUrlPrefix);
			string text3 = SPUtility.GetServerRelativeUrlFromPrefixedUrl("~layouts/");
			string text4 = SPUrlUtility.CombineUrl(text, text3);
			string text5 = SPUrlUtility.CombineUrl(text2, text3);
			if (ecmaScriptStringLiteralEncode)
			{
				text = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
				text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text2);
				text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(text3);
				text4 = SPHttpUtility.EcmaScriptStringLiteralEncode(text4);
				text5 = SPHttpUtility.EcmaScriptStringLiteralEncode(text5);
			}
			if (!string.IsNullOrEmpty(text))
			{
				value = value.Replace(SPUtility.WebRelativeUrlPrefix, text);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				value = value.Replace(SPUtility.SiteRelativeUrlPrefix, text2);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				value = value.Replace("~layouts/", text3);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				value = value.Replace("~siteLayouts/", text4);
			}
			if (!string.IsNullOrEmpty(text5))
			{
				value = value.Replace("~siteCollectionLayouts/", text5);
			}
			return value;
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x001B167C File Offset: 0x001AF87C
		internal static string UrlFromPrefixedUrlCore(string prefixedUrl, string webUrl, string siteUrl)
		{
			if (prefixedUrl == null || prefixedUrl.Length <= 1 || prefixedUrl[0] != '~')
			{
				return prefixedUrl;
			}
			StringBuilder stringBuilder = new StringBuilder(prefixedUrl.Length);
			int num;
			if (prefixedUrl.StartsWith(SPUtility.WebRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
			{
				if (webUrl == null)
				{
					stringBuilder.Append(SPContext.Current.Web.ServerRelativeUrl);
				}
				else
				{
					stringBuilder.Append(webUrl);
				}
				num = SPUtility.WebRelativeUrlPrefix.Length;
			}
			else if (prefixedUrl.StartsWith(SPUtility.SiteRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
			{
				if (siteUrl == null)
				{
					stringBuilder.Append(SPContext.Current.Site.ServerRelativeUrl);
				}
				else
				{
					stringBuilder.Append(siteUrl);
				}
				num = SPUtility.SiteRelativeUrlPrefix.Length;
			}
			else if (prefixedUrl.StartsWith("~layouts/", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append(SPUtility.ContextLayoutsFolder);
				num = "~layouts/".Length;
			}
			else if (prefixedUrl.StartsWith("~siteLayouts/", StringComparison.OrdinalIgnoreCase))
			{
				if (webUrl == null)
				{
					stringBuilder.Append(SPContext.Current.Web.ServerRelativeUrl);
				}
				else
				{
					stringBuilder.Append(webUrl);
				}
				if (stringBuilder.Length <= 0 || stringBuilder[stringBuilder.Length - 1] != '/')
				{
					stringBuilder.Append('/');
				}
				stringBuilder.Append(SPUtility.ContextLayoutsFolder);
				num = "~siteLayouts/".Length;
			}
			else
			{
				if (!prefixedUrl.StartsWith("~siteCollectionLayouts/", StringComparison.OrdinalIgnoreCase))
				{
					return prefixedUrl;
				}
				if (siteUrl == null)
				{
					stringBuilder.Append(SPContext.Current.Site.ServerRelativeUrl);
				}
				else
				{
					stringBuilder.Append(siteUrl);
				}
				if (stringBuilder.Length <= 0 || stringBuilder[stringBuilder.Length - 1] != '/')
				{
					stringBuilder.Append('/');
				}
				stringBuilder.Append(SPUtility.ContextLayoutsFolder);
				num = "~siteCollectionLayouts/".Length;
			}
			if (stringBuilder.Length <= 0 || stringBuilder[stringBuilder.Length - 1] != '/')
			{
				stringBuilder.Append('/');
			}
			stringBuilder.Append(prefixedUrl.Substring(num));
			return stringBuilder.ToString();
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x001B1874 File Offset: 0x001AFA74
		internal static string GetUrlFromLCIDTokenUrl(string orig)
		{
			return orig.Replace("~lcid", Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x001B18A8 File Offset: 0x001AFAA8
		public static string FormatAccountName(string provider, string user)
		{
			if (string.IsNullOrEmpty(provider) || string.IsNullOrEmpty(user))
			{
				throw new ArgumentNullException();
			}
			if (provider.Contains(":"))
			{
				throw new ArgumentException();
			}
			return provider + ":" + user;
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x001B18DF File Offset: 0x001AFADF
		public static string FormatAccountName(string user)
		{
			return SPUtility.FormatAccountName(Membership.Provider.Name, user);
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x001B18F4 File Offset: 0x001AFAF4
		public static string GetProviderName(string fullName)
		{
			if (string.IsNullOrEmpty(fullName))
			{
				throw new ArgumentNullException();
			}
			int num = fullName.IndexOf(':');
			if (num != -1)
			{
				return fullName.Substring(0, num);
			}
			return string.Empty;
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x001B192A File Offset: 0x001AFB2A
		public static string GetAccountName(string fullName)
		{
			if (string.IsNullOrEmpty(fullName))
			{
				throw new ArgumentNullException();
			}
			return fullName.Substring(fullName.IndexOf(':') + 1);
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x001B194A File Offset: 0x001AFB4A
		internal static bool IsWindowsAuthenticationModeLoginName(string loginName)
		{
			return loginName.IndexOf(':') <= 0;
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x001B195C File Offset: 0x001AFB5C
		internal static bool IsWindowsNT4StyleAccountName(string userName)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(userName))
			{
				flag = false;
			}
			else if (userName.IndexOf(':') > 0)
			{
				flag = false;
			}
			else
			{
				bool flag2 = false;
				try
				{
					SPClaimEncodingManager.DecodeClaimFromFormsSuffix(userName);
					flag2 = true;
				}
				catch (ArgumentException)
				{
					flag2 = false;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6366609U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception calling DecodeClaimFromFormsSuffix. UserName: '{0}', Exception: '{1}'.", new object[] { userName, ex });
					flag2 = false;
				}
				if (!flag2)
				{
					string[] array = userName.Split(new char[] { '\\' });
					if (2 == array.Length && !string.IsNullOrEmpty(array[0]) && !string.IsNullOrEmpty(array[1]))
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x001B1A20 File Offset: 0x001AFC20
		internal static void FilterValidLoginName(string loginName, SPSite site)
		{
			SPGlobal.FilterBlankSize(loginName, 251, "loginName");
			string providerName = SPUtility.GetProviderName(loginName);
			string accountName = SPUtility.GetAccountName(loginName);
			if (string.IsNullOrEmpty(accountName) || accountName.Length > 249)
			{
				throw new SPException(SPResource.GetString("InvalidLoginAccount", new object[] { loginName }));
			}
			bool flag = SPUtility.IsWindowsAuthenticationModeLoginName(loginName);
			bool flag2 = !flag && SPClaimEncodingManager.IsEncodedClaim(loginName);
			if (flag2)
			{
				if (!site.WebApplication.IsAdministrationWebApplication && !site.WebApplication.UseClaimsAuthentication)
				{
					throw new SPException(SPResource.GetString("InvalidLoginAccount", new object[] { loginName }));
				}
			}
			else if (!flag)
			{
				bool flag3 = false;
				foreach (SPUrlZone spurlZone in site.WebApplication.IisSettings.Keys)
				{
					SPIisSettings spiisSettings = site.WebApplication.IisSettings[spurlZone];
					if (spiisSettings.AuthenticationMode != AuthenticationMode.Windows && (SPUtility.StsCompareStrings(providerName, spiisSettings.MembershipProviderName) || SPUtility.StsCompareStrings(providerName, spiisSettings.RoleManagerName)))
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					throw new SPException(SPResource.GetString("InvalidLoginAccount", new object[] { loginName }));
				}
			}
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x001B1B90 File Offset: 0x001AFD90
		internal static string GetLoginNameFromCurrentUserIdentity(SPContext context)
		{
			if (context == null || !SPUtilityInternal.IsUserAuthenticated)
			{
				return null;
			}
			SPWebApplication spwebApplication = SPWebApplication.Lookup(new Uri(context.Site.Url));
			if (!(spwebApplication != null) || !spwebApplication.UseClaimsAuthentication || !(SPUtilityInternal.CurrentUserIdentity is IClaimsIdentity))
			{
				return SPUtilityInternal.CurrentUserIdentity.Name;
			}
			return SPUtility.FormatAccountName(SPUtilityInternal.CurrentUserIdentity.Name);
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x001B1BF8 File Offset: 0x001AFDF8
		internal static void FixXmlForDependentLookup(XmlDocument xd, XmlElement xe)
		{
			if (xd == null)
			{
				throw new ArgumentNullException("xd");
			}
			if (xe == null)
			{
				throw new ArgumentNullException("xe");
			}
			string namedStringItem = SPGlobal.GetNamedStringItem(xe, "Type");
			if (SPField.GetFieldType(namedStringItem) == SPFieldType.Lookup && SPGlobal.GetNamedStringItem(xe, "FieldRef") != null)
			{
				SPGlobal.SetNamedBoolItem(xd, xe, "ReadOnly", true);
			}
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x001B1C54 File Offset: 0x001AFE54
		internal static void ValidateXmlForDepLookup(XmlElement xeOld, XmlElement xeNew)
		{
			if (xeOld == null)
			{
				throw new ArgumentNullException("xeOld");
			}
			if (xeNew == null)
			{
				throw new ArgumentNullException("xeNew");
			}
			string namedStringItem = SPGlobal.GetNamedStringItem(xeOld, "Type");
			string namedStringItem2 = SPGlobal.GetNamedStringItem(xeOld, "FieldRef");
			if (SPField.GetFieldType(namedStringItem) == SPFieldType.Lookup)
			{
				if (!string.IsNullOrEmpty(namedStringItem2))
				{
					if (SPUtility.IsGuid(namedStringItem2))
					{
						string namedStringItem3 = SPGlobal.GetNamedStringItem(xeNew, "FieldRef");
						if (string.IsNullOrEmpty(namedStringItem3))
						{
							xeNew.SetAttribute("FieldRef", namedStringItem2);
						}
						string text = SPGlobal.GetNamedStringItem(xeNew, "List");
						if (string.IsNullOrEmpty(text))
						{
							text = SPGlobal.GetNamedStringItem(xeOld, "List");
							xeNew.SetAttribute("List", text);
						}
						text = SPGlobal.GetNamedStringItem(xeNew, "ShowField");
						if (string.IsNullOrEmpty(text))
						{
							text = SPGlobal.GetNamedStringItem(xeOld, "ShowField");
							xeNew.SetAttribute("ShowField", text);
							return;
						}
					}
				}
				else
				{
					xeNew.RemoveAttribute("FieldRef");
				}
			}
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x001B1D3C File Offset: 0x001AFF3C
		internal static bool IsAccountARole(string fullName, SPSite site)
		{
			bool flag = SPUtility.IsWindowsAuthenticationModeLoginName(fullName);
			if (flag)
			{
				return false;
			}
			string providerName = SPUtility.GetProviderName(fullName);
			if (string.IsNullOrEmpty(providerName))
			{
				return false;
			}
			bool flag2 = false;
			foreach (SPUrlZone spurlZone in site.WebApplication.IisSettings.Keys)
			{
				SPIisSettings spiisSettings = site.WebApplication.IisSettings[spurlZone];
				if (spiisSettings.AuthenticationMode != AuthenticationMode.Windows && SPUtility.StsCompareStrings(providerName, spiisSettings.RoleManagerName))
				{
					flag2 = true;
					break;
				}
			}
			return flag2;
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x001B1DE4 File Offset: 0x001AFFE4
		[SubsetCallableIncludeInternalMember]
		internal static List<string> ParseMultiColumnValue(string value)
		{
			return SPFieldMultiColumnValue.ParseMultiColumnValue(value);
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x001B1DEC File Offset: 0x001AFFEC
		internal static List<string> ParseMultiColumnValue(string value, SPGlobal.DelimiterType delimiterType)
		{
			return SPFieldMultiColumnValue.ParseMultiColumnValue(value, delimiterType);
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x001B1DF5 File Offset: 0x001AFFF5
		[SubsetCallableIncludeInternalMember]
		internal static string ConvertMultiColumnValueToString(List<string> columns, bool bAddLeadingTailingDelimiter)
		{
			return SPFieldMultiColumnValue.ConvertMultiColumnValueToString(columns, bAddLeadingTailingDelimiter, false);
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x001B1DFF File Offset: 0x001AFFFF
		internal static string ConvertMultiColumnValueToString(List<string> columns, bool bAddLeadingTailingDelimiter, bool bPreserveEmpty)
		{
			return SPFieldMultiColumnValue.ConvertMultiColumnValueToString(columns, bAddLeadingTailingDelimiter, bPreserveEmpty);
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x001B1E0C File Offset: 0x001B000C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetPageUrlPath(HttpContext context)
		{
			if (context == null || context.Items == null)
			{
				throw new ArgumentNullException("context");
			}
			string text = context.Items["WSS_PageUrlPath"] as string;
			if (text == null || text.Length == 0)
			{
				text = SPGlobal.GetVTIRequestUrl(context.Request, null).ToString();
				int num = text.IndexOf("?");
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
				context.Items["WSS_PageUrlPath"] = text;
			}
			return text;
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x001B1E90 File Offset: 0x001B0090
		public static string GetUrlFileName(string url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			int num = url.IndexOf('?');
			if (num >= 0)
			{
				url = url.Substring(0, num);
			}
			string text;
			string text2;
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(url, out text, out text2);
			return text2;
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x001B1ED0 File Offset: 0x001B00D0
		internal static string GetUrlLeafExtension(string url)
		{
			string urlFileName = SPUtility.GetUrlFileName(url);
			int num = urlFileName.LastIndexOf('.');
			if (num >= 0)
			{
				return urlFileName.Substring(num + 1);
			}
			return string.Empty;
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x001B1F00 File Offset: 0x001B0100
		public static string GetUrlDirectory(string url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			int num = url.IndexOf('?');
			if (num >= 0)
			{
				url = url.Substring(0, num);
			}
			string text;
			string text2;
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(url, out text, out text2);
			return text;
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x001B1F3D File Offset: 0x001B013D
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPResourcePath GetDirectory(SPResourcePath path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			return SPResourcePath.FromDecodedUrl(SPUtility.GetUrlDirectory(path.DecodedUrl));
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x001B1F64 File Offset: 0x001B0164
		internal static string GetServerRelativePageUrlPath(HttpContext context)
		{
			Uri uri = new Uri(SPUtility.GetPageUrlPath(context));
			return uri.AbsolutePath;
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x001B1F84 File Offset: 0x001B0184
		internal static bool GetServerRelativeUrlFromUrlNoQueryDecode(SPWeb web, ref string storeUrl)
		{
			if (web == null)
			{
				return false;
			}
			string text = storeUrl;
			try
			{
				string text2 = null;
				int num = text.IndexOf("?", StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					text2 = text.Substring(num);
				}
				storeUrl = web.GetServerRelativeUrlFromUrl(text, false, true);
				if (!string.IsNullOrEmpty(text2))
				{
					storeUrl += text2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4585154U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to get a server-relative URL from input: \"{0}\", {1}", new object[] { text, ex.Message });
				storeUrl = text;
				return false;
			}
			return true;
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x001B2020 File Offset: 0x001B0220
		internal static string StoreUrlComponentsToServerUrl(string dirName, string leafName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(dirName))
			{
				stringBuilder.Append('/');
				stringBuilder.Append(dirName);
			}
			if (!string.IsNullOrEmpty(leafName))
			{
				stringBuilder.Append('/');
				stringBuilder.Append(leafName);
			}
			if (stringBuilder.Length == 0)
			{
				stringBuilder.Append('/');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x001B207C File Offset: 0x001B027C
		internal static SPResourcePath StoreUrlComponentsToServerUrl(SPResourcePath dirName, SPResourcePath leafName)
		{
			string text = SPUtility.StoreUrlComponentsToServerUrl(SPResourcePath.GetDecodedUrlOrDefault(dirName), SPResourcePath.GetDecodedUrlOrDefault(leafName));
			return SPResourcePath.FromDecodedUrl(text);
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x001B20A4 File Offset: 0x001B02A4
		internal static void ServerUrlToStoreUrlComponents(string strSvrUrl, out string strDirName, out string strLeafName)
		{
			strDirName = string.Empty;
			strLeafName = string.Empty;
			if (strSvrUrl != "/")
			{
				int num = strSvrUrl.LastIndexOf('/');
				if (num > -1)
				{
					if (num > 0)
					{
						if (strSvrUrl.Substring(0, 1) == "/")
						{
							strDirName = strSvrUrl.Substring(1, num - 1);
						}
						else
						{
							strDirName = strSvrUrl.Substring(0, num);
						}
					}
					if (strSvrUrl.Length > num + 1)
					{
						strLeafName = strSvrUrl.Substring(num + 1, strSvrUrl.Length - num - 1);
					}
				}
			}
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x001B212C File Offset: 0x001B032C
		internal static void ServerUrlToStoreUrlComponents(SPResourcePath svrUrl, out SPResourcePath dirName, out SPResourcePath leafName)
		{
			dirName = SPResourcePath.EmptyPath;
			leafName = SPResourcePath.EmptyPath;
			string text = null;
			string text2 = null;
			try
			{
				SPUtility.ServerUrlToStoreUrlComponents(SPResourcePath.GetDecodedUrlOrDefault(svrUrl), out text, out text2);
			}
			finally
			{
				dirName = SPResourcePath.FromDecodedUrl(text);
				leafName = SPResourcePath.FromDecodedUrl(text2);
			}
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x001B2180 File Offset: 0x001B0380
		internal static string ServerUrlToStoreUrl(string storeUrl)
		{
			return storeUrl.Substring(1);
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x001B218C File Offset: 0x001B038C
		internal static string ServerUrlToStoreUrl(string serverUrl, bool withFolderUrlSupport)
		{
			string text = SPUtility.ServerUrlToStoreUrl(serverUrl);
			if (withFolderUrlSupport && !string.IsNullOrEmpty(text))
			{
				int num = text.Length - 1;
				if (text[num] == '/')
				{
					text = text.Substring(0, num);
				}
			}
			return text;
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x001B21CC File Offset: 0x001B03CC
		internal static string GetStringNullOrEmptyMessage(string paramName)
		{
			return SPResource.GetString("StringNullOrEmptyMessage", new object[] { paramName });
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x001B21EF File Offset: 0x001B03EF
		internal static bool IsCheckedOut(SPItem item)
		{
			return !string.IsNullOrEmpty(SPUtility.GetCheckedOutUserId(item));
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x001B2200 File Offset: 0x001B0400
		internal static string GetCheckedOutUserId(SPItem item)
		{
			if (item is SPListItem)
			{
				SPListItem splistItem = (SPListItem)item;
				if (splistItem.ParentList.BaseType == SPBaseType.DocumentLibrary)
				{
					return (string)item["CheckoutUser"];
				}
			}
			return null;
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x001B223C File Offset: 0x001B043C
		public static bool CryptSafeEquals(string str1, string str2)
		{
			if (str1 == null || str2 == null || str1.Length != str2.Length)
			{
				return false;
			}
			int num = 0;
			for (int i = 0; i < str1.Length; i++)
			{
				num |= (int)(str1[i] ^ str2[i]);
			}
			return num == 0;
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x001B2288 File Offset: 0x001B0488
		public static bool CryptSafeEquals(byte[] a, byte[] b)
		{
			if (a == null || b == null || a.LongLength != b.LongLength)
			{
				return false;
			}
			int num = 0;
			for (long num2 = 0L; num2 < a.LongLength; num2 += 1L)
			{
				num |= (int)(checked(a[(int)((IntPtr)num2)] ^ b[(int)((IntPtr)num2)]));
			}
			return num == 0;
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x001B22D0 File Offset: 0x001B04D0
		internal static byte[] GenerateHashByteArray(byte[] rgbHashKey, byte[] data, Guid type, DateTime? expiryDateTimeUtc, Guid? siteId = null)
		{
			int num = data.Length + type.ToByteArray().Length;
			if (expiryDateTimeUtc != null)
			{
				num += 8;
			}
			if (siteId != null)
			{
				num += Guid.Empty.ToByteArray().Length;
			}
			byte[] array = new byte[num];
			int num2 = 0;
			Array.Copy(data, 0, array, num2, data.Length);
			num2 += data.Length;
			Array.Copy(type.ToByteArray(), 0, array, num2, type.ToByteArray().Length);
			num2 += type.ToByteArray().Length;
			long num3 = (expiryDateTimeUtc ?? DateTime.UtcNow).ToBinary();
			if (expiryDateTimeUtc != null)
			{
				Array.Copy(BitConverter.GetBytes(num3), 0, array, num2, 8);
				num2 += 8;
			}
			if (siteId != null)
			{
				byte[] array2 = siteId.Value.ToByteArray();
				Array.Copy(array2, 0, array, num2, array2.Length);
				num2 += array2.Length;
			}
			byte[] array3;
			using (HMACSHA256 hmacsha = new HMACSHA256(rgbHashKey))
			{
				array3 = hmacsha.ComputeHash(array);
			}
			return array3;
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x001B23F8 File Offset: 0x001B05F8
		internal static bool IsCheckedOutToSystem(SPItem item)
		{
			bool flag = false;
			using (new SPMonitoredScope("IsCheckedOutToSystem", 250U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0)
			}))
			{
				string checkedOutUserId = SPUtility.GetCheckedOutUserId(item);
				if (!string.IsNullOrEmpty(checkedOutUserId))
				{
					SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(checkedOutUserId);
					if (spfieldLookupValue != null && spfieldLookupValue.LookupId == 1073741823)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x001B2470 File Offset: 0x001B0670
		private static bool IsRunningAsSystem(SPUser user)
		{
			return user != null && user.ID == 1073741823;
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x001B2484 File Offset: 0x001B0684
		internal static bool IsLockedAsReadOnly(SPItem item, SPWeb web)
		{
			return SPUtility.IsCheckedOutToSystem(item) && !SPUtility.IsRunningAsSystem(web.CurrentUser);
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x001B249E File Offset: 0x001B069E
		internal static ulong ConvertInt32PairToULong(int iHigh, int iLow)
		{
			return ((ulong)iHigh << 32) | (ulong)iLow;
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x001B24A8 File Offset: 0x001B06A8
		internal static ulong ConvertInt32PairToULong(string high, string low)
		{
			int num = Convert.ToInt32(high, CultureInfo.InvariantCulture);
			int num2 = Convert.ToInt32(low, CultureInfo.InvariantCulture);
			return SPUtility.ConvertInt32PairToULong(num, num2);
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x001B24D4 File Offset: 0x001B06D4
		internal static void ConvertULongToInt32HexPair(ulong value, out string high, out string low)
		{
			high = "0x" + (value >> 32).ToString("X", CultureInfo.InvariantCulture);
			low = "0x" + (value & (ulong)(-1)).ToString("X", CultureInfo.InvariantCulture);
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x001B2528 File Offset: 0x001B0728
		internal static string RemoveLineBreaks(string str)
		{
			StringBuilder stringBuilder = new StringBuilder(str.Length);
			for (int i = 0; i < str.Length; i++)
			{
				char c = str[i];
				if (c != '\n')
				{
					if (string.CompareOrdinal(str, i, Environment.NewLine, 0, Environment.NewLine.Length) == 0)
					{
						i += Environment.NewLine.Length - 1;
					}
					else if (c != '\r')
					{
						stringBuilder.Append(c);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x001B259C File Offset: 0x001B079C
		internal static string MakeAlphaDigit(string str, int maxLength)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder(str.Length);
			int num2 = 0;
			while (num2 < str.Length && (maxLength == -1 || num < maxLength))
			{
				char c = str[num2];
				if (char.IsLetterOrDigit(c))
				{
					num++;
					stringBuilder.Append(c);
				}
				num2++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x001B25F4 File Offset: 0x001B07F4
		public static SPRoleDefinition GetRoleDefinitionFromLegacyWebGroupId(SPRoleDefinitionCollection roles, int webGroupId)
		{
			if (roles == null)
			{
				throw new ArgumentNullException("roles");
			}
			for (int i = 0; i < roles.Count; i++)
			{
				if (roles[i] != null && webGroupId == roles[i].LegacyWebGroupId)
				{
					return roles[i];
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x001B2648 File Offset: 0x001B0848
		internal static SPSecurableObject GetSecurableObjectFromUrl(SPWeb web, string objectUrl)
		{
			Guid guid;
			object objectForUrl = web.GetObjectForUrl(objectUrl, out guid);
			if (objectForUrl is SPList || objectForUrl is SPListItem)
			{
				return (SPSecurableObject)objectForUrl;
			}
			if (guid != Guid.Empty)
			{
				return web.Lists[guid];
			}
			return web;
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x001B2694 File Offset: 0x001B0894
		internal static string GetListFormType(PAGETYPE pageType)
		{
			switch (pageType)
			{
			case PAGETYPE.PAGE_INVALID:
				return "Invalid";
			case PAGETYPE.PAGE_DEFAULTVIEW:
				return "DefaultView";
			case PAGETYPE.PAGE_NORMALVIEW:
				return "NormalView";
			case PAGETYPE.PAGE_DIALOGVIEW:
				return "DialogView";
			case PAGETYPE.PAGE_VIEW:
				return "View";
			case PAGETYPE.PAGE_DISPLAYFORM:
				return "DisplayForm";
			case PAGETYPE.PAGE_DISPLAYFORMDIALOG:
				return "DisplayFormDialog";
			case PAGETYPE.PAGE_EDITFORM:
				return "EditForm";
			case PAGETYPE.PAGE_EDITFORMDIALOG:
				return "EditFormDialog";
			case PAGETYPE.PAGE_NEWFORM:
				return "NewForm";
			case PAGETYPE.PAGE_NEWFORMDIALOG:
				return "NewFormDialog";
			case PAGETYPE.PAGE_SOLUTIONFORM:
				return "SolutionForm";
			default:
				return null;
			}
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x001B2728 File Offset: 0x001B0928
		internal static byte[] GetTokenFromLogin(string siteUrl, string login)
		{
			if (string.IsNullOrEmpty(login))
			{
				throw new ArgumentNullException();
			}
			SPSite spsite = null;
			byte[] array = null;
			try
			{
				spsite = new SPSite(siteUrl);
				array = spsite.Request.GetUserToken(siteUrl, login, false);
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
			return array;
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x001B277C File Offset: 0x001B097C
		public static bool DoesFieldSupportIsRelationship(SPFieldLookup fldLookup)
		{
			if (fldLookup == null)
			{
				return false;
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					if (fldLookup is SPFieldUser || fldLookup.IsDependentLookup || fldLookup.CountRelated || fldLookup.ParentList == null || string.IsNullOrEmpty(fldLookup.LookupList) || fldLookup.LookupList == "UserInfo" || fldLookup.LookupList == "Lists" || fldLookup.LookupList == "Docs" || fldLookup.LookupList == "WebParts" || fldLookup.LookupList == "ComMd" || fldLookup.LookupList == "Webs" || fldLookup.LookupList == "Workflow" || fldLookup.LookupList == "WFTemp" || fldLookup.LookupList == "Solutions")
					{
						return false;
					}
					Guid guid = Guid.Empty;
					if (fldLookup.LookupList == "Self")
					{
						guid = fldLookup.ParentList.ID;
					}
					else
					{
						SPUtility.TryParseGuid(fldLookup.LookupList, out guid);
					}
					if (guid == Guid.Empty || (fldLookup.ParentList.ParentWeb != null && fldLookup.ParentList.ParentWeb.SiteUserInfoList != null && guid == fldLookup.ParentList.ParentWeb.SiteUserInfoList.ID))
					{
						return false;
					}
				}
				catch (UnauthorizedAccessException)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x001B2948 File Offset: 0x001B0B48
		internal static SPListItemCollection GetLookupListItems(SPList lookupList, string strLookupField)
		{
			if (lookupList == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(strLookupField))
			{
				strLookupField = "Title";
			}
			SPQuery spquery = new SPQuery();
			spquery.DatesInUtc = true;
			StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\"><Query>");
			stringBuilder.Append("<OrderBy><FieldRef Name=\"");
			stringBuilder.Append(strLookupField);
			stringBuilder.Append("\"/></OrderBy></Query><ViewFields><FieldRef Name=\"");
			stringBuilder.Append(strLookupField);
			stringBuilder.Append("\"/></ViewFields>");
			stringBuilder.Append("</View>");
			spquery.ViewXml = stringBuilder.ToString();
			return lookupList.GetItems(spquery);
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x001B29D4 File Offset: 0x001B0BD4
		internal static bool CurrentListThrottled(SPWeb parentWeb, SPList lookupList)
		{
			return lookupList != null && parentWeb != null && parentWeb.Site != null && parentWeb.Site.WebApplication != null && lookupList.IsThrottled && !parentWeb.Site.WebApplication.CurrentUserIgnoreThrottle();
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x001B2A14 File Offset: 0x001B0C14
		internal static SPList GetLookupList(SPWeb currentWeb, SPFieldLookup lookupField, ref SPWeb externalWeb)
		{
			if (currentWeb == null || lookupField == null)
			{
				return null;
			}
			if (lookupField.LookupList == "UserInfo")
			{
				return currentWeb.SiteUserInfoList;
			}
			if (lookupField.LookupList == "Docs")
			{
				return null;
			}
			if (lookupField.LookupList == "Self")
			{
				return currentWeb.Lists[lookupField.Fields.List.ID];
			}
			SPWeb spweb = currentWeb;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				if (lookupField.LookupWebId != currentWeb.ID)
				{
					try
					{
						externalWeb = currentWeb.Site.OpenWeb(lookupField.LookupWebId);
						spweb = externalWeb;
					}
					catch (ArgumentException)
					{
						spweb = currentWeb;
					}
					catch (FileNotFoundException)
					{
						spweb = currentWeb;
					}
					catch (DirectoryNotFoundException)
					{
						spweb = currentWeb;
					}
					catch (UnauthorizedAccessException)
					{
						return null;
					}
				}
				try
				{
					if (lookupField.LookupList != null)
					{
						return spweb.Lists[new Guid(lookupField.LookupList)];
					}
				}
				catch (UnauthorizedAccessException)
				{
					return null;
				}
				catch (SPException)
				{
					return null;
				}
			}
			return null;
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x001B2B60 File Offset: 0x001B0D60
		internal static bool DoesUserHavePermissions(SPUser user, SPBasePermissions permissionMask, SPSecurableObject securableObject)
		{
			SPBasePermissions permissions = SPUtility.GetPermissions(user.UserToken, securableObject);
			return (permissions & permissionMask) == permissionMask;
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x001B2B80 File Offset: 0x001B0D80
		internal static SPBasePermissions GetPermissions(string login, SPWeb web, SPSecurableObject securableObject, bool useCache)
		{
			SPUserToken spuserToken = new SPUserToken(web.Request.GetUserToken(web.Url, login, false));
			SPPermissionInfo permissionsCore = SPUtility.GetPermissionsCore(spuserToken, securableObject, false, useCache);
			return permissionsCore.Permissions;
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x001B2BB8 File Offset: 0x001B0DB8
		internal static SPPermissionInfo GetPermissionInfo(string userName, SPWeb web, SPSecurableObject securableObject)
		{
			SPUserToken spuserToken = new SPUserToken(web.Request.GetUserToken(web.Url, userName, false));
			return SPUtility.GetPermissionsCore(spuserToken, securableObject, true, false);
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x001B2BE8 File Offset: 0x001B0DE8
		internal static SPBasePermissions GetPermissions(SPUserToken token, SPSecurableObject securableObject)
		{
			SPPermissionInfo permissionsCore = SPUtility.GetPermissionsCore(token, securableObject, false, false);
			return permissionsCore.Permissions;
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x001B2C08 File Offset: 0x001B0E08
		internal static SPPermissionInfo GetPermissionsCore(SPUserToken token, SPSecurableObject securableObject, bool getAssignments, bool useCache)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			int num = 0;
			int[] array = null;
			Collection<SPRoleAssignment> collection = null;
			SPWeb spweb;
			if (securableObject is SPList)
			{
				SPList splist = (SPList)securableObject;
				spweb = splist.ParentWeb;
			}
			else if (securableObject is SPListItem)
			{
				SPListItem splistItem = (SPListItem)securableObject;
				SPList parentList = splistItem.ParentList;
				spweb = parentList.ParentWeb;
			}
			else
			{
				if (!(securableObject is SPWeb))
				{
					throw new ArgumentException("securableObject");
				}
				spweb = (SPWeb)securableObject;
			}
			if (!spweb.CurrentUser.UserToken.CompareUser(token) && !securableObject.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
			{
				throw new UnauthorizedAccessException();
			}
			SPReusableAcl reusableAcl = securableObject.GetReusableAcl(false, useCache);
			string url = spweb.Site.Url;
			string serverRelativeUrl = spweb.ServerRelativeUrl;
			try
			{
				using (SPSite spsite = new SPSite(url, token))
				{
					SPWeb spweb2 = spsite.OpenWeb(serverRelativeUrl);
					spbasePermissions = spsite.GetEffectiveRightsForAcl(reusableAcl);
					if (getAssignments)
					{
						if (spweb2.CurrentUser != null)
						{
							num = spweb2.CurrentUser.ID;
						}
						array = spweb2.GetAllGroupIdsForCurrentUser();
					}
				}
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(8447839U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Caught InvalidOperationException attempting to create site with user token. Exception: {0}", new object[] { ex.ToString() });
			}
			if (getAssignments)
			{
				collection = new Collection<SPRoleAssignment>();
				SPRoleAssignmentCollection roleAssignments = securableObject.RoleAssignments;
				SPRoleAssignment sproleAssignment = roleAssignments.TryGetByPrincipalId(num);
				if (sproleAssignment != null)
				{
					collection.Add(new SPRoleAssignment(null, sproleAssignment.Member, sproleAssignment.RoleDefinitionBindings));
				}
				if (array != null && array.Length > 0)
				{
					Array.Sort<int>(array);
					int num2 = 0;
					foreach (int num3 in array)
					{
						if (num3 != num2)
						{
							num2 = num3;
							sproleAssignment = roleAssignments.TryGetByPrincipalId(num3);
							if (sproleAssignment != null)
							{
								collection.Add(new SPRoleAssignment(null, sproleAssignment.Member, sproleAssignment.RoleDefinitionBindings));
							}
						}
					}
				}
			}
			return new SPPermissionInfo(spbasePermissions, collection);
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x001B2E0C File Offset: 0x001B100C
		internal static SPBasePermissions GetPermissionsOptimized(SPUser user, SPWeb web, SPSecurableObject securableObject)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (securableObject == null)
			{
				throw new ArgumentNullException("securableObject");
			}
			if (user.ExtToken == null)
			{
				ULS.SendTraceTag(2187616U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPUtility.GetPermissions: Falling back to unoptimized code path because external token is missing");
				return SPUtility.GetPermissions(user.LoginName, web, securableObject, true);
			}
			if (!securableObject.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
			{
				throw new UnauthorizedAccessException();
			}
			SPReusableAcl reusableAcl = securableObject.GetReusableAcl(false, true);
			string serverRelativeUrl = web.ServerRelativeUrl;
			byte[] buffer = reusableAcl.Buffer;
			byte[] ststoken = user.STSToken;
			byte[] extToken = user.ExtToken;
			byte[] dynamicClaims = user.DynamicClaims;
			bool flag = false;
			return (SPBasePermissions)web.Request.GetEffectiveRightsForUser(serverRelativeUrl, ref buffer, reusableAcl.AnonymousMask, user.ID, user.IsSiteAdmin, user.LoginName, user.Email, user.Name, ref ststoken, user.ExtTokenLastUpdated, ref extToken, user.Flags, ref dynamicClaims, user.DynamicClaimsLastUpdate, user.ClaimMapVersionAtLastUpdate, flag);
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x001B2EFC File Offset: 0x001B10FC
		internal static bool IsCurrentUserPolicySiteAuditor(SPSite site)
		{
			return SPUtility.IsCurrentUserPolicySiteAuditor(site.WebApplication, site.Zone, site.Request);
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x001B2F18 File Offset: 0x001B1118
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool IsCurrentUserSiteAuditor(SPWebApplication webApp, SPUrlZone urlZone)
		{
			bool flag;
			using (SPRequestAny requestAuthAny = SPFarm.RequestAuthAny)
			{
				flag = SPUtility.IsCurrentUserPolicySiteAuditor(webApp, urlZone, requestAuthAny.Request);
			}
			return flag;
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x001B2F58 File Offset: 0x001B1158
		internal static bool IsCurrentUserPolicySiteAuditor(SPWebApplication webApp, SPUrlZone urlZone)
		{
			bool flag;
			using (SPRequestAny requestAuthAny = SPFarm.RequestAuthAny)
			{
				flag = SPUtility.IsCurrentUserPolicySiteAuditor(webApp, urlZone, requestAuthAny.Request);
			}
			return flag;
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x001B2F98 File Offset: 0x001B1198
		private static bool IsCurrentUserPolicySiteAuditor(SPWebApplication webApp, SPUrlZone urlZone, SPRequest req)
		{
			ulong num = 0UL;
			ulong num2 = 0UL;
			SPPolicyCollection sppolicyCollection = webApp.ZonePolicies(urlZone);
			object policyCache = sppolicyCollection.PolicyCache;
			bool flag;
			bool flag2;
			req.CalculatePermissionsForCurrentThread(ref policyCache, false, out num, out num2, out flag, out flag2);
			return flag || flag2;
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x001B2FD4 File Offset: 0x001B11D4
		internal static object ObjectOrDbNull(object val)
		{
			if (val == null)
			{
				return DBNull.Value;
			}
			return val;
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x001B2FE0 File Offset: 0x001B11E0
		internal static object GuidOrDbNull(Guid guid, bool fGuidAsByteArray)
		{
			if (guid == Guid.Empty)
			{
				return DBNull.Value;
			}
			if (fGuidAsByteArray)
			{
				return guid.ToByteArray();
			}
			return guid;
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x001B3008 File Offset: 0x001B1208
		internal static string TextAreaToRichTextClientScript(HtmlTextWriter output, string textAreaClientId, bool restrictedMode, bool allowAutoHyperlink, string direction, uint lcid, SPRichTextMode richTextMode, bool setFocus, string webRootUrl, bool enabled)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(textAreaClientId);
			stringBuilder.Append("if (browseris.ie5up && (browseris.win32 || browseris.win64bit) && !IsAccessibilityFeatureEnabled()){RTE_ConvertTextAreaToRichEdit(\"");
			stringBuilder.Append(text);
			if (restrictedMode)
			{
				stringBuilder.Append("\", true");
			}
			else
			{
				stringBuilder.Append("\", false");
			}
			if (allowAutoHyperlink)
			{
				stringBuilder.Append(", true, \"");
			}
			else
			{
				stringBuilder.Append(", false, \"");
			}
			if (!string.IsNullOrEmpty(direction) && direction != "none")
			{
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(direction));
			}
			stringBuilder.Append("\", \"");
			stringBuilder.Append(SPHttpUtility.NoEncode(Convert.ToString(lcid, CultureInfo.InvariantCulture)));
			stringBuilder.Append("\", null, ");
			if (enabled)
			{
				stringBuilder.Append("true");
			}
			else
			{
				stringBuilder.Append("false");
			}
			stringBuilder.Append(", null, null, null,\"");
			if (richTextMode == SPRichTextMode.FullHtml)
			{
				stringBuilder.Append("FullHtml");
			}
			else
			{
				stringBuilder.Append("Compatible");
			}
			stringBuilder.Append("\", \"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webRootUrl));
			stringBuilder.Append("\"");
			stringBuilder.Append(",null,null,null,null");
			stringBuilder.Append(");}else{");
			string text2 = textAreaClientId + "description";
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				stringBuilder.Append("replacePlaceholderElement");
			}
			else
			{
				stringBuilder.Append("(function (elementId, markupText)\r\n{\r\n    var el = document.getElementById(elementId);\r\n    var el2 = document.createElement('span');\r\n    var p = el.parentNode;\r\n    el2.innerHTML = markupText;\r\n    var len = el2.childNodes.length;\r\n    switch (len) {\r\n        case 0:\r\n            break;\r\n        case 1:\r\n            p.replaceChild(el2.childNodes[0], el);\r\n            break;\r\n        default:\r\n            for (var i = 0; i < len; i++) {\r\n                p.insertBefore(el2.childNodes[0], el);\r\n            }\r\n            p.removeChild(el);\r\n            break;\r\n    }\r\n})");
			}
			stringBuilder.Append("(\"" + text2 + "\",\"&#160;<br /><span class=\\\"ms-formdescription\\\">");
			if (richTextMode == SPRichTextMode.FullHtml)
			{
				stringBuilder.Append(SPHttpUtility.NoEncode(SPResource.GetString("FullRichTextHelpLink", new object[0])));
			}
			else
			{
				stringBuilder.Append(SPHttpUtility.NoEncode(SPResource.GetString("RichTextHelpLink", new object[0])));
			}
			stringBuilder.Append("</span>&#160;<br />\");};");
			output.Write("<span id=\"");
			output.Write(text2);
			output.Write("\" style=\"display:none\">");
			output.Write("</span>");
			if (setFocus)
			{
				stringBuilder.Append("if (!IsAccessibilityFeatureEnabled()) { RTE_GiveEditorFirstFocus(\"");
				stringBuilder.Append(text);
				stringBuilder.Append("\"); }");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x001B3238 File Offset: 0x001B1438
		internal static void RegisterRichTextOnSubmitClientScript(Page p, string textAreaClientId)
		{
			string text = "if (browseris.ie5up && (browseris.win32 || browseris.win64bit)) RTE_TransferIFrameContentsToTextArea('";
			text += SPHttpUtility.EcmaScriptStringLiteralEncode(textAreaClientId);
			text += "');";
			SPPageContentManager.RegisterOnSubmitStatement(p, typeof(SPUtility), "RTE_" + textAreaClientId, text);
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x001B3280 File Offset: 0x001B1480
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static bool GetUserInfoFromAD(SPWebApplication webApplicaiton, string loginName, string userAccountDirectoryPath, out string email, out string title, out string jobTitle, out string department, out string sip, out string mobilePhone)
		{
			bool flag = false;
			email = null;
			title = null;
			jobTitle = null;
			department = null;
			sip = null;
			mobilePhone = null;
			SPActiveDirectoryDomain spactiveDirectoryDomain;
			ResultPropertyCollection resultPropertyCollection;
			SPUtility.GetDomainAndPropColl(webApplicaiton, loginName, ref SPUtility.ResolveUserAdProperties, out spactiveDirectoryDomain, out resultPropertyCollection);
			if (spactiveDirectoryDomain == null)
			{
				flag = true;
				email = string.Empty;
				title = loginName;
				jobTitle = string.Empty;
				sip = string.Empty;
				mobilePhone = string.Empty;
			}
			else if (resultPropertyCollection != null && SPUserUtility.DoesUserMeetDirectoryPathRestriction(resultPropertyCollection, userAccountDirectoryPath, true, webApplicaiton))
			{
				flag = true;
				email = SPLDAP.GetStringProp(resultPropertyCollection, "mail");
				title = SPLDAP.GetStringProp(resultPropertyCollection, "displayName");
				jobTitle = SPLDAP.GetStringProp(resultPropertyCollection, "title");
				department = SPLDAP.GetStringProp(resultPropertyCollection, "department");
				sip = SPLDAP.GetStringPropInProxyAddress(resultPropertyCollection, "sip:");
				mobilePhone = SPLDAP.GetStringProp(resultPropertyCollection, "mobile");
				if (string.IsNullOrEmpty(title))
				{
					title = loginName;
				}
			}
			return flag;
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x001B3354 File Offset: 0x001B1554
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static Dictionary<string, object> GetUserPropertiesFromAD(SPWebApplication webApplicaiton, string loginName, ref string[] origUserAdProperties)
		{
			Dictionary<string, object> dictionary = null;
			string[] array = origUserAdProperties;
			bool flag = false;
			foreach (string text in origUserAdProperties)
			{
				if (text == "objectSID")
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				array = new string[origUserAdProperties.Length + 1];
				for (int j = 0; j < origUserAdProperties.Length; j++)
				{
					array[j] = origUserAdProperties[j];
				}
				array[origUserAdProperties.Length] = "objectSID";
			}
			SPActiveDirectoryDomain spactiveDirectoryDomain;
			ResultPropertyCollection resultPropertyCollection;
			SPUtility.GetDomainAndPropColl(webApplicaiton, loginName, ref array, out spactiveDirectoryDomain, out resultPropertyCollection);
			if (spactiveDirectoryDomain != null && resultPropertyCollection != null)
			{
				dictionary = new Dictionary<string, object>(new SPCaseInsensitiveEqualityComparer());
				foreach (object obj in resultPropertyCollection.PropertyNames)
				{
					string text2 = (string)obj;
					dictionary[text2] = SPLDAP.GetObjectProp(resultPropertyCollection, text2);
				}
			}
			return dictionary;
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x001B344C File Offset: 0x001B164C
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static object GetUserPropertyFromAD(SPWebApplication webApplicaiton, string loginName, string propertyName)
		{
			string[] array = new string[] { propertyName };
			Dictionary<string, object> userPropertiesFromAD = SPUtility.GetUserPropertiesFromAD(webApplicaiton, loginName, ref array);
			if (userPropertiesFromAD == null)
			{
				return null;
			}
			return userPropertiesFromAD[propertyName];
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x001B347C File Offset: 0x001B167C
		private static void GetDomainAndPropColl(SPWebApplication webApplicaiton, string loginName, ref string[] resolveUserAdProperties, out SPActiveDirectoryDomain gcPath, out ResultPropertyCollection propcol)
		{
			byte[] sidFromAccountName = SPSecurity.GetSidFromAccountName(loginName);
			gcPath = null;
			propcol = null;
			int num = loginName.IndexOf('\\');
			if (num > 0)
			{
				string text = loginName.Substring(0, num);
				gcPath = SPUserUtility.GetDomainControllerToSearch(webApplicaiton, text);
			}
			if (gcPath != null)
			{
				propcol = PeopleEditor.GetUserPropCollectionBySID(gcPath, sidFromAccountName, resolveUserAdProperties, null);
			}
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x001B34C8 File Offset: 0x001B16C8
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static object GetDomainPropertyFromAD(SPWebApplication webApplicaiton, string domainName, string propertyName)
		{
			object obj;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					SPActiveDirectoryDomain domainControllerToSearch = SPUserUtility.GetDomainControllerToSearch(webApplicaiton, domainName);
					if (domainControllerToSearch == null)
					{
						obj = null;
					}
					else
					{
						using (DirectorySearcher directorySearcher = domainControllerToSearch.GetDirectorySearcher())
						{
							directorySearcher.SearchScope = SearchScope.Base;
							ResultPropertyCollection properties = directorySearcher.FindOne().Properties;
							obj = SPLDAP.GetObjectProp(properties, propertyName);
						}
					}
				}
			}
			catch
			{
				throw;
			}
			return obj;
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x001B3554 File Offset: 0x001B1754
		internal static string SummarizeText(string text, int maxLength)
		{
			if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
			{
				return text;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			while (num < maxLength || (num < text.Length && !char.IsWhiteSpace(text[num])))
			{
				stringBuilder.Append(text[num++]);
			}
			stringBuilder.Append("...");
			return stringBuilder.ToString();
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x001B35C0 File Offset: 0x001B17C0
		internal static string ComputeStreamHash(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException();
			}
			byte[] array = null;
			using (MD5HashProvider md5HashProvider = new MD5HashProvider())
			{
				array = md5HashProvider.GetHash(stream);
			}
			return Convert.ToBase64String(array);
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x001B3608 File Offset: 0x001B1808
		internal static string ComputeStreamHash(byte[] content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			byte[] array = null;
			using (MD5HashProvider md5HashProvider = new MD5HashProvider())
			{
				array = md5HashProvider.GetHash(content);
			}
			return Convert.ToBase64String(array);
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x001B3658 File Offset: 0x001B1858
		internal static string ComputeStreamSHA1(byte[] content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			byte[] array = null;
			using (SHA1CryptoServiceProvider sha1CryptoServiceProvider = new SHA1CryptoServiceProvider())
			{
				array = sha1CryptoServiceProvider.ComputeHash(content);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in array)
			{
				stringBuilder.AppendFormat("{0:x2}", b);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x001B36DC File Offset: 0x001B18DC
		internal static string ComputeFileHash(string filePath)
		{
			FileStream fileStream = null;
			string text = null;
			try
			{
				FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.Read, filePath);
				fileIOPermission.Assert();
				using (SecurityContext.RevertToSelf())
				{
					try
					{
						fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
						text = SPUtility.ComputeStreamHash(fileStream);
					}
					finally
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
				}
			}
			catch
			{
				throw;
			}
			return text;
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x001B3758 File Offset: 0x001B1958
		internal static string SubstituteArgumentValues(string format, params object[] values)
		{
			for (int i = 0; i < values.Length; i++)
			{
				string text = "%" + (i + 1).ToString(CultureInfo.InvariantCulture);
				format = format.Replace(text, values[i].ToString());
			}
			return format;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x001B37A0 File Offset: 0x001B19A0
		internal static bool CopySideBySideFiles(string logFile, bool force)
		{
			SPServerProductInfo spserverProductInfo = SPServerProductInfo.DetectLocalProductVersions();
			List<string> products = spserverProductInfo.Products;
			Version version = new Version();
			if (SPWebService.ContentService == null)
			{
				ULS.SendTraceTag(35135706U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWebService.ContentService is null.");
				return false;
			}
			string sideBySideToken = SPWebService.ContentService.SideBySideToken;
			foreach (string text in products)
			{
				SPProduct singleProductInfo = spserverProductInfo.GetSingleProductInfo(text);
				List<string> patchableUnitDisplayNames = singleProductInfo.PatchableUnitDisplayNames;
				if (patchableUnitDisplayNames != null && patchableUnitDisplayNames.Count != 0)
				{
					foreach (string text2 in patchableUnitDisplayNames)
					{
						List<SPPatchableUnitInfo> patchableUnitInfoByDisplayName = singleProductInfo.GetPatchableUnitInfoByDisplayName(text2);
						if (patchableUnitInfoByDisplayName != null && patchableUnitInfoByDisplayName.Count != 0)
						{
							foreach (SPPatchableUnitInfo sppatchableUnitInfo in patchableUnitInfoByDisplayName)
							{
								if (sppatchableUnitInfo != null && sppatchableUnitInfo.LatestPatch != null)
								{
									version = ((sppatchableUnitInfo.LatestPatch.Version > version) ? sppatchableUnitInfo.LatestPatch.Version : version);
								}
							}
						}
					}
				}
			}
			string text3 = string.Empty;
			if (version.Build > 0)
			{
				text3 = version.ToString();
				try
				{
					ULS.SendTraceTag(7612105U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Attempting to copy SideBySide files.");
					string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("TEMPLATE\\LAYOUTS");
					string currentGenericSetupPath2 = SPUtility.GetCurrentGenericSetupPath("TEMPLATE\\Manifests");
					string text4 = string.Empty;
					string text5 = string.Empty;
					string text6 = string.Empty;
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					if (!string.IsNullOrEmpty(sideBySideToken))
					{
						text4 = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[] { currentGenericSetupPath, sideBySideToken });
					}
					text5 = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[] { currentGenericSetupPath, text3 });
					SPUtility.RemoveOldSideBySideFolders(currentGenericSetupPath, text3);
					int num = SPUtility.CopySideBySideFolderParallel(currentGenericSetupPath, text5, text4, force);
					text6 = text6 + string.Format(CultureInfo.InvariantCulture, "{0} files copied to {1}.", new object[] { num, currentGenericSetupPath }) + Environment.NewLine;
					if (!string.IsNullOrEmpty(sideBySideToken))
					{
						text4 = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[] { currentGenericSetupPath2, sideBySideToken });
					}
					text5 = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[] { currentGenericSetupPath2, text3 });
					SPUtility.RemoveOldSideBySideFolders(currentGenericSetupPath2, text3);
					num = SPUtility.CopySideBySideFolderParallel(currentGenericSetupPath2, text5, text4, force);
					text6 = text6 + string.Format(CultureInfo.InvariantCulture, "{0} files copied to {1}.", new object[] { num, currentGenericSetupPath2 }) + Environment.NewLine;
					stopwatch.Stop();
					text6 += string.Format(CultureInfo.InvariantCulture, "Time elapsed: {0}.", new object[] { stopwatch.Elapsed });
					ULS.SendTraceTag(34412433U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text6);
					try
					{
						global::System.IO.File.WriteAllText(logFile, text6);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(35135707U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, ex.ToString());
					}
					return true;
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(7612108U, ULSCat.msoulscat_WSS_General, ex2, "The following exception was thrown while trying to copy SideBySide files: {0}", new object[] { ex2.ToString() });
				}
				return false;
			}
			ULS.SendTraceTag(7612104U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to get latest patch version, returned version is {0}", new object[] { version.ToString() });
			return false;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x001B3BF8 File Offset: 0x001B1DF8
		internal static void RemoveAllSideBySideFolders(string layoutsfolderPath)
		{
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(layoutsfolderPath);
				foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
				{
					if (SPWebService.IsSideBySideTokenPattern(directoryInfo2.Name))
					{
						directoryInfo2.Delete(true);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(25274119U, ULSCat.msoulscat_WSS_General, ex, "The following exception was thrown while trying to remove all SideBySide folders: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x001B3CE8 File Offset: 0x001B1EE8
		private static int CopySideBySideFolderParallel(string sourcePath, string targetPath, string excludePath, bool force)
		{
			if (string.IsNullOrEmpty(sourcePath))
			{
				throw new ArgumentNullException("sourcePath");
			}
			if (string.IsNullOrEmpty(targetPath))
			{
				throw new ArgumentNullException("targetPath");
			}
			if (!force && Directory.Exists(targetPath))
			{
				ULS.SendTraceTag(36763281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The SideBySide folder {0} is already ready, skipping the copy...", new object[] { targetPath });
				return 0;
			}
			List<string> list = (from path in Directory.GetFiles(sourcePath, "*", SearchOption.AllDirectories).ToList<string>()
				where !string.IsNullOrEmpty(path) && !SPWebService.ContainsSideBySideTokenPattern(path)
				select path).ToList<string>();
			Parallel.ForEach<string>(list, delegate(string source)
			{
				string text = source.Replace(sourcePath, targetPath);
				if (!Directory.Exists(Path.GetDirectoryName(text)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(text));
				}
				if (!global::System.IO.File.Exists(text))
				{
					global::System.IO.File.Copy(source, text, true);
				}
			});
			return list.Count;
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x001B3DCC File Offset: 0x001B1FCC
		private static void RemoveOldSideBySideFolders(string path, string excludePath)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(path))
				{
					throw new ArgumentNullException("path");
				}
				if (string.IsNullOrWhiteSpace(excludePath))
				{
					throw new ArgumentNullException("excludePath");
				}
				string sideBySideToken = SPWebService.ContentService.SideBySideToken;
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
				{
					if (SPWebService.IsSideBySideTokenPattern(directoryInfo2.Name) && !string.Equals(directoryInfo2.Name, sideBySideToken, StringComparison.OrdinalIgnoreCase) && !string.Equals(directoryInfo2.Name, excludePath, StringComparison.OrdinalIgnoreCase))
					{
						try
						{
							directoryInfo2.Delete(true);
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(542693408U, ULSCat.msoulscat_WSS_General, ex, "The following exception was thrown while trying to remove old SideBySide folders: {0}", new object[] { ex.ToString() });
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(7685076U, ULSCat.msoulscat_WSS_General, ex2, "The following exception was thrown while trying to remove old SideBySide folders: {0}", new object[] { ex2.ToString() });
			}
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x001B3EE0 File Offset: 0x001B20E0
		internal static string MakeLayoutsUrl(string layoutsRelativeUrl, string sideBySideToken, bool localizable)
		{
			return SPUtility.MakeLayoutsUrlCore(SPControl.GetContextWeb(HttpContext.Current), layoutsRelativeUrl, sideBySideToken, false, localizable, Thread.CurrentThread.CurrentUICulture.LCID, 0);
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x001B3F14 File Offset: 0x001B2114
		internal static string MakeLayoutsUrlCore(SPWeb web, string layoutsRelativeUrl, string sideBySideToken, bool webRelative, bool localizable, int lcid = 0, int desiredVersion = 0)
		{
			if (string.IsNullOrEmpty(layoutsRelativeUrl))
			{
				throw new ArgumentNullException("layoutsRelativeUrl");
			}
			if (layoutsRelativeUrl.IndexOf('?') >= 0)
			{
				throw new SPException(SPResource.GetString("UrlContainsIllegalChar", new object[] { layoutsRelativeUrl, '?' }));
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (web != null && webRelative)
			{
				string serverRelativeUrl = web.ServerRelativeUrl;
				stringBuilder.Append(serverRelativeUrl);
				if (!serverRelativeUrl.EndsWith("/", StringComparison.Ordinal))
				{
					stringBuilder.Append("/");
				}
				if (desiredVersion == 0)
				{
					stringBuilder.Append(SPUtility.GetLayoutsFolder(web.Site) + "/");
				}
				else
				{
					stringBuilder.Append(SPUtility.GetLayoutsFolder(desiredVersion) + "/");
				}
			}
			else if (desiredVersion != 0)
			{
				stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(desiredVersion) + "/");
			}
			else if (web != null)
			{
				stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(web.Site) + "/");
			}
			else
			{
				stringBuilder.Append(SPUtility.LAYOUTS_LATESTVERSION);
			}
			if (!string.IsNullOrEmpty(sideBySideToken))
			{
				stringBuilder.Append(sideBySideToken);
				stringBuilder.Append("/");
			}
			if (localizable)
			{
				stringBuilder.Append((lcid == 0) ? Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) : lcid.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("/");
			}
			stringBuilder.Append(layoutsRelativeUrl);
			return stringBuilder.ToString();
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x001B409A File Offset: 0x001B229A
		internal static bool IsScriptResourceReference(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			return name.EndsWith(".resx", StringComparison.OrdinalIgnoreCase) || name.ToLowerInvariant().Contains(".resx?");
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x001B40CF File Offset: 0x001B22CF
		internal static bool IsAxdReference(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			return name.StartsWith("/ScriptResource.axd", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x001B40F0 File Offset: 0x001B22F0
		internal static bool IsLayoutsUrl(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			int num = name.IndexOf("/_layouts/", StringComparison.OrdinalIgnoreCase);
			int num2 = name.IndexOf("?", StringComparison.Ordinal);
			return num > -1 && (num < num2 || num2 == -1);
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x001B413C File Offset: 0x001B233C
		internal static bool IsLayoutsImagesUrl(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			int num = name.IndexOf(SPUtility.ContextLayoutsFolder + "/images", StringComparison.OrdinalIgnoreCase);
			int num2 = name.IndexOf("?", StringComparison.Ordinal);
			return num > -1 && (num < num2 || num2 == -1);
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x001B4190 File Offset: 0x001B2390
		internal static string GetScriptResourceReferenceFilename(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			int num = name.IndexOf(".resx", 0, StringComparison.OrdinalIgnoreCase);
			if (num < 0)
			{
				throw new ArgumentException();
			}
			return name.Substring(0, num + 5);
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x001B41D4 File Offset: 0x001B23D4
		internal static IEnumerable<string> GetScriptResourceReferenceSections(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (name.EndsWith(".resx", StringComparison.OrdinalIgnoreCase))
			{
				return new string[0];
			}
			Match match = Regex.Match(name, "^.*\\.resx\\?(\\w+(?:,\\w+)*)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			if (!match.Success)
			{
				throw new ArgumentException();
			}
			return match.Groups[1].Value.Split(new char[] { ',' }).Distinct<string>();
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x001B4250 File Offset: 0x001B2450
		private static string BuildResxNameForCulture(string resxName, CultureInfo cultureInfo)
		{
			string text = resxName.Substring(0, resxName.IndexOf(".resx", 0, StringComparison.OrdinalIgnoreCase));
			return Path.Combine(SPUtility.GetCurrentGenericSetupPath("Resources"), text + "." + cultureInfo.Name + ".resx");
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x001B4298 File Offset: 0x001B2498
		private static string GetResxFileHash(string resxName, CultureInfo cultureInfo)
		{
			string text = ("resx/" + cultureInfo.Name + "/" + resxName).ToUpperInvariant();
			string text2 = SPUtility.s_layoutsFileHashCache[text];
			if (text2 == null)
			{
				try
				{
					text2 = SPUtility.ComputeFileHash(SPUtility.BuildResxNameForCulture(resxName, cultureInfo));
				}
				catch (IOException)
				{
				}
				SPUtility.s_layoutsFileHashCache[text] = text2;
			}
			return text2;
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x001B4318 File Offset: 0x001B2518
		private static void FindResxFile(string resxName, IEnumerable<CultureInfo> cultures, out CultureInfo chosenCulture, out string fileHash)
		{
			chosenCulture = null;
			fileHash = null;
			foreach (CultureInfo cultureInfo in cultures)
			{
				fileHash = SPUtility.GetResxFileHash(resxName, cultureInfo);
				if (!string.IsNullOrEmpty(fileHash))
				{
					chosenCulture = cultureInfo;
					break;
				}
			}
			if (string.IsNullOrEmpty(fileHash))
			{
				string text = "CannotMakeBrowserCacheSafeResourceUrl";
				object[] array = new object[2];
				array[0] = resxName;
				array[1] = SPUtility.EnumerableToString<string>(from culture in cultures.Distinct<CultureInfo>()
					select SPUtility.BuildResxNameForCulture(resxName, culture), ",");
				throw new SPException(SPResource.GetString(text, array));
			}
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x001B43E4 File Offset: 0x001B25E4
		public static string MakeBrowserCacheSafeScriptResourceUrl(string resxName)
		{
			return SPUtility.MakeBrowserCacheSafeScriptResourceUrl(resxName, null);
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x001B43F0 File Offset: 0x001B25F0
		internal static string MakeBrowserCacheSafeScriptResourceUrl(string resxName, string sideBySideToken)
		{
			if (string.IsNullOrEmpty(resxName))
			{
				throw new ArgumentNullException("resxName");
			}
			if (!SPUtility.IsScriptResourceReference(resxName))
			{
				throw new ArgumentException();
			}
			IEnumerable<string> scriptResourceReferenceSections = SPUtility.GetScriptResourceReferenceSections(resxName);
			string text = resxName.Substring(0, resxName.IndexOf(".resx", 0, StringComparison.OrdinalIgnoreCase));
			SPUtility.ResxScriptxInfo resxScriptxInfo = SPUtility.GetResxScriptxInfo(text);
			SPUtility.ValidateScriptxSectionParameters(text, resxScriptxInfo, scriptResourceReferenceSections);
			CultureInfo cultureInfo = new CultureInfo(SPRegionalSettings.GlobalServerLanguage.LCID);
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			CultureInfo[] array = ((contextWeb == null) ? new CultureInfo[]
			{
				Thread.CurrentThread.CurrentUICulture,
				cultureInfo
			} : new CultureInfo[]
			{
				Thread.CurrentThread.CurrentUICulture,
				contextWeb.LanguageCulture,
				cultureInfo
			});
			CultureInfo cultureInfo2;
			string text2;
			SPUtility.FindResxFile(resxName, array, out cultureInfo2, out text2);
			string text3 = ((contextWeb == null) ? SPUtility.LAYOUTS_LATESTVERSION : ("/" + SPUtility.GetLayoutsFolder(contextWeb.Site) + "/"));
			bool flag = false;
			if (SPUtility.ContextCompatibilityLevel >= 15 && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ResxJs))
			{
				string text4 = SPUtility.GetCurrentGenericSetupPath("TEMPLATE\\LAYOUTS");
				if (!string.IsNullOrEmpty(sideBySideToken))
				{
					text4 = Path.Combine(text4, sideBySideToken);
				}
				text4 = Path.Combine(text4, cultureInfo2.LCID.ToString(CultureInfo.InvariantCulture));
				string text5 = Path.Combine(text4, text + ".js");
				flag = SPUtility.IsPathSubsumed(text5, text4) && global::System.IO.File.Exists(text5);
			}
			if (flag)
			{
				return SPUtility.MakeBrowserCacheSafeLayoutsUrl(text.ToLowerInvariant() + ".js", sideBySideToken, true);
			}
			return string.Concat(new string[]
			{
				text3,
				"ScriptResx.ashx?culture=",
				SPHttpUtility.UrlKeyValueEncode(cultureInfo2.Name.ToLowerInvariant()),
				"&name=",
				SPHttpUtility.UrlKeyValueEncode(text),
				"&rev=",
				SPHttpUtility.UrlKeyValueEncode(text2),
				(!scriptResourceReferenceSections.Any<string>()) ? string.Empty : ("&sections=" + SPHttpUtility.UrlKeyValueEncode(SPUtility.EnumerableToString<string>(scriptResourceReferenceSections, ",")))
			});
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x001B460B File Offset: 0x001B280B
		private static XmlSchemaSet ScriptxSchemaSet
		{
			get
			{
				if (SPUtility._scriptxSchemaSet == null)
				{
					SPUtility._scriptxSchemaSet = new XmlSchemaSet();
					SPUtility._scriptxSchemaSet.Add("http://schemas.microsoft.com/sharepoint/resxscriptx", Path.Combine(SPUtility.GetVersionedGenericSetupPath("Template\\XML", 15), "ResxScriptx.xsd"));
				}
				return SPUtility._scriptxSchemaSet;
			}
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x001B4708 File Offset: 0x001B2908
		internal static SPUtility.ResxScriptxInfo GetResxScriptxInfo(string resxBaseName)
		{
			string text = "SCRIPTXINFO:" + resxBaseName.ToUpperInvariant();
			SPUtility.ResxScriptxInfo resxScriptxInfo = (SPUtility.ResxScriptxInfo)HttpContext.Current.Cache[text];
			if (resxScriptxInfo == null)
			{
				resxScriptxInfo = new SPUtility.ResxScriptxInfo();
				string text2 = Path.Combine(SPUtility.GetCurrentGenericSetupPath("Resources"), resxBaseName + ".resx.scriptx");
				Uri uri = new Uri(SPUtility.GetCurrentGenericSetupPath("Resources"));
				Uri uri2 = new Uri(SPUtility.GetCurrentGenericSetupPath("CONFIG\\Resources"));
				Uri uri3 = new Uri(SPUtility.GetCurrentGenericSetupPath("CONFIG\\AdminResources"));
				Uri uri4 = new Uri(SPUtility.GetCurrentGenericSetupPath("Template"));
				Uri uri5 = new Uri(text2);
				if (!uri.IsBaseOf(uri5) && !uri2.IsBaseOf(uri5) && !uri3.IsBaseOf(uri5) && !uri4.IsBaseOf(uri5))
				{
					throw new InvalidOperationException();
				}
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						resxScriptxInfo.FilePresent = global::System.IO.File.Exists(text2);
						if (resxScriptxInfo.FilePresent)
						{
							XDocument xdocument = XDocument.Load(text2);
							xdocument.Validate(SPUtility.ScriptxSchemaSet, null);
							string ns = "{http://schemas.microsoft.com/sharepoint/resxscriptx}";
							resxScriptxInfo.FilePresent = true;
							resxScriptxInfo.JustCached = true;
							resxScriptxInfo.LastModified = SPUtility.GetLastModifiedTime(text2);
							resxScriptxInfo.CamelCaseIdentifiers = (bool?)xdocument.Root.Attribute("shouldCamelCaseIdentifiers") == true;
							resxScriptxInfo.JavascriptClassName = (string)xdocument.Root.Attribute("javascriptClassName");
							resxScriptxInfo.SectionInfo = (from elem in xdocument.Root.Elements()
								where elem.Name.LocalName == "section"
								select elem).ToDictionary<XElement, string, SPUtility.ScriptxSectionInfo>((XElement elem) => elem.Attribute("id").Value, delegate(XElement elem)
							{
								SPUtility.ScriptxSectionInfo scriptxSectionInfo = new SPUtility.ScriptxSectionInfo();
								scriptxSectionInfo.AllTokens = elem.Element(ns + "allTokens") != null;
								scriptxSectionInfo.Tokens = from el in elem.Elements(ns + "token")
									select el.Value;
								return scriptxSectionInfo;
							});
						}
					}
				}
				catch (XmlSchemaValidationException ex)
				{
					throw new SPException(SPResource.GetString("XmlFailedXsdValidation", new object[] { text2, "ResxScriptx.xsd" }), ex);
				}
				catch (Exception)
				{
					throw;
				}
				HttpContext.Current.Cache.Insert(text, resxScriptxInfo, new CacheDependency(text2));
			}
			else
			{
				resxScriptxInfo.JustCached = false;
			}
			return resxScriptxInfo;
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x001B4A14 File Offset: 0x001B2C14
		internal static SPUtility.ResxInfo GetResxInfo(string resxBaseName, string cultureName)
		{
			string text = "RESXINFO:" + cultureName.ToUpperInvariant() + "/" + resxBaseName.ToUpperInvariant();
			SPUtility.ResxInfo resxInfo = (SPUtility.ResxInfo)HttpContext.Current.Cache[text];
			if (resxInfo == null)
			{
				resxInfo = new SPUtility.ResxInfo();
				string text2 = Path.Combine(SPUtility.GetCurrentGenericSetupPath("Resources"), resxBaseName + "." + cultureName + ".resx");
				SPUtility.ResxScriptxInfo resxScriptxInfo = SPUtility.GetResxScriptxInfo(resxBaseName);
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						resxInfo.FilePresent = global::System.IO.File.Exists(text2);
						if (resxInfo.FilePresent)
						{
							XDocument xdocument = XDocument.Load(text2);
							IEnumerable<XElement> enumerable = xdocument.Root.Elements("data");
							if (!resxScriptxInfo.IncludeAllTokens(null))
							{
								HashSet<string> referencedTokens = new HashSet<string>(resxScriptxInfo.SectionInfo.SelectMany<KeyValuePair<string, SPUtility.ScriptxSectionInfo>, string>((KeyValuePair<string, SPUtility.ScriptxSectionInfo> kvpair) => kvpair.Value.Tokens));
								enumerable = enumerable.Where<XElement>((XElement elem) => referencedTokens.Contains(elem.Attribute("name").Value)).ToArray<XElement>();
							}
							resxInfo.FilePresent = true;
							resxInfo.JavascriptClassName = SPUtility.GetResHeaderElementFromResxDocument(xdocument, "classFullName");
							resxInfo.LastModified = SPUtility.GetLastModifiedTime(text2);
							resxInfo.TokenValues = enumerable.ToDictionary<XElement, string, string>((XElement elem) => elem.Attribute("name").Value, (XElement elem) => elem.Element("value").Value);
						}
					}
				}
				catch (Exception)
				{
					throw;
				}
				HttpContext.Current.Cache.Insert(text, resxInfo, new CacheDependency(text2));
			}
			return resxInfo;
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x001B4C10 File Offset: 0x001B2E10
		internal static void ValidateScriptxSectionParameters(string resxBaseName, SPUtility.ResxScriptxInfo scriptxInfo, IEnumerable<string> sections)
		{
			string text = resxBaseName + ".resx.scriptx";
			string text2 = resxBaseName + ".resx.scriptx";
			if (!sections.Any<string>() && scriptxInfo.FilePresent)
			{
				throw new SPException(SPResource.GetString("SectionsSupportedNotSpecified", new object[] { text, text2 }));
			}
			if (sections.Any<string>() && !scriptxInfo.FilePresent)
			{
				throw new SPException(SPResource.GetString("SectionsSpecifiedNotSupported", new object[] { text, text2 }));
			}
			string[] array = sections.Where<string>((string section) => !scriptxInfo.SectionInfo.ContainsKey(section)).ToArray<string>();
			if (array.Any<string>())
			{
				throw new SPException(SPResource.GetString("ResxSectionNotFound", new object[]
				{
					SPHttpUtility.HtmlEncode(SPUtility.EnumerableToString<string>(array, ",")),
					text2
				}));
			}
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x001B4D34 File Offset: 0x001B2F34
		internal static void ValidateScriptxTokenReferences(string resxBaseName, SPUtility.ResxScriptxInfo scriptxInfo, SPUtility.ResxInfo resxInfo)
		{
			if (scriptxInfo.FilePresent)
			{
				string[] array = (from token in scriptxInfo.SectionInfo.SelectMany<KeyValuePair<string, SPUtility.ScriptxSectionInfo>, string>((KeyValuePair<string, SPUtility.ScriptxSectionInfo> kvpair) => kvpair.Value.Tokens)
					where !resxInfo.TokenValues.ContainsKey(token)
					select token).ToArray<string>();
				if (array.Any<string>())
				{
					throw new SPException(SPResource.GetString("ResourceTokenNotFound", new object[]
					{
						SPUtility.EnumerableToString<string>(array, ","),
						resxBaseName + ".resx.scriptx",
						resxBaseName + ".resx"
					}));
				}
			}
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x001B4DEC File Offset: 0x001B2FEC
		private static DateTime GetLastModifiedTime(string fileFullPath)
		{
			DateTime lastWriteTimeUtc = global::System.IO.File.GetLastWriteTimeUtc(fileFullPath);
			return new DateTime(lastWriteTimeUtc.Year, lastWriteTimeUtc.Month, lastWriteTimeUtc.Day, lastWriteTimeUtc.Hour, lastWriteTimeUtc.Minute, 0, DateTimeKind.Utc);
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x001B4E2C File Offset: 0x001B302C
		private static string GetResHeaderElementFromResxDocument(XDocument xd, string name)
		{
			XElement xelement = xd.XPathSelectElement("root/resheader[@name='" + name + "']");
			string text = ((xelement != null) ? xelement.Value : null);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return null;
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x001B4E68 File Offset: 0x001B3068
		internal static bool EnableAjaxBundling
		{
			get
			{
				return null != SPWebService.ContentService && SPWebService.ContentService.EnableAjaxBundling;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x001B4E83 File Offset: 0x001B3083
		internal static uint ResourceTag
		{
			get
			{
				if (!(null != SPWebService.ContentService))
				{
					return 0U;
				}
				return SPWebService.ContentService.ResourceTag;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x060019FE RID: 6654 RVA: 0x001B4E9E File Offset: 0x001B309E
		internal static bool EnableCdn
		{
			get
			{
				return null != SPWebService.ContentService && SPWebService.ContentService.EnableCdn;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x060019FF RID: 6655 RVA: 0x001B4EB9 File Offset: 0x001B30B9
		internal static string CdnPrefix
		{
			get
			{
				if (!(null != SPWebService.ContentService))
				{
					return string.Empty;
				}
				return SPWebService.ContentService.CdnPrefix;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001A00 RID: 6656 RVA: 0x001B4ED8 File Offset: 0x001B30D8
		internal static bool EnableSideBySide
		{
			get
			{
				return null != SPWebService.ContentService && SPWebService.ContentService.EnableSideBySide;
			}
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x001B4EF4 File Offset: 0x001B30F4
		internal static string GetSideBySideTokenFromContext()
		{
			string text = string.Empty;
			if (!SPContext.IsCurrentContextInitialized)
			{
				ULS.SendTraceTag(6825178U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContext is not intialized.");
				text = string.Empty;
			}
			else if (SPContext.Current == null)
			{
				ULS.SendTraceTag(6825179U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContext is null.");
				text = string.Empty;
			}
			else if (SPContext.Current.Site == null)
			{
				ULS.SendTraceTag(6825180U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContext has no SPSite.");
				text = string.Empty;
			}
			else if (null == SPContext.Current.Site.WebApplication)
			{
				ULS.SendTraceTag(6825181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContext's SPSite has null SPWebApplication.");
				text = string.Empty;
			}
			else if (null == SPContext.Current.Site.WebApplication.WebService)
			{
				ULS.SendTraceTag(6825182U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContext's SPWebApplication has null SPWebService.");
				text = string.Empty;
			}
			else if (string.IsNullOrEmpty(SPContext.Current.Site.WebApplication.WebService.SideBySideToken))
			{
				ULS.SendTraceTag(6825183U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SideBySideToken is null or empty for the SPWebService.");
				text = string.Empty;
			}
			else
			{
				ULS.SendTraceTag(6825184U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Using SideBySideToken from SPWebService.");
				text = SPContext.Current.Site.WebApplication.WebService.SideBySideToken;
			}
			return text;
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001A02 RID: 6658 RVA: 0x001B5068 File Offset: 0x001B3268
		internal static string SideBySideToken
		{
			get
			{
				string text2;
				try
				{
					if (HttpContext.Current != null && SPUtility.ContextCompatibilityLevel >= 15 && SPUtility.EnableSideBySide)
					{
						string text = HttpContext.Current.Items["SideBySideToken"] as string;
						if (text != null)
						{
							text2 = text;
						}
						else
						{
							if ("POST" == HttpContext.Current.Request.HttpMethod)
							{
								string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "SideBySideToken", SPRequestParameterSource.Form);
								if (!string.IsNullOrEmpty(value) && SPWebService.IsSideBySideTokenPattern(value))
								{
									text = value;
								}
								if (string.IsNullOrEmpty(value) && SPUtility.EnableSideBySide)
								{
									HttpContext httpContext = HttpContext.Current;
									if (httpContext != null)
									{
										Page page = httpContext.Handler as Page;
										if (page != null)
										{
											ScriptManager current = ScriptManager.GetCurrent(page);
											if (current != null && !current.IsInAsyncPostBack)
											{
												text = SPUtility.GetSideBySideTokenFromContext();
											}
										}
									}
								}
							}
							else
							{
								text = SPUtility.GetSideBySideTokenFromContext();
							}
							HttpContext.Current.Items["SideBySideToken"] = text;
							text2 = text;
						}
					}
					else
					{
						text2 = string.Empty;
					}
				}
				catch (Exception ex)
				{
					string text3 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected);
					ULS.SendTraceTag(6825185U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Can't load SideBySideToken. Exception: '{0}', Stack: '{1}'.", new object[] { ex, text3 });
					throw;
				}
				return text2;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x001B51BC File Offset: 0x001B33BC
		internal static string AppCacheToken
		{
			get
			{
				string text2;
				try
				{
					string text = SPThreadContext.Get("AppCacheToken") as string;
					if (string.IsNullOrEmpty(text) && null != SPWebService.ContentService)
					{
						text = SPWebService.ContentService.AppCacheToken;
						SPThreadContext.Set("AppCacheToken", text);
					}
					text2 = text;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(7963032U, ULSCat.msoulscat_WSS_General, ex, "Exception when loading AppCacheToken", new object[0]);
					throw;
				}
				return text2;
			}
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x001B5238 File Offset: 0x001B3438
		private static bool CurrentPageHasScriptManager()
		{
			bool flag = false;
			if (HttpContext.Current != null)
			{
				Page page = HttpContext.Current.CurrentHandler as Page;
				if (page != null)
				{
					flag = ScriptManager.GetCurrent(page) != null;
				}
			}
			return flag;
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x001B5270 File Offset: 0x001B3470
		internal static bool IsCdnEnabled()
		{
			return SPUtility.ContextCompatibilityLevel >= 15 && SPUtility.EnableCdn && !string.IsNullOrEmpty(SPUtility.CdnPrefix) && (-1 == SPUtility.CdnPrefix.IndexOf("static", StringComparison.OrdinalIgnoreCase) || !string.IsNullOrEmpty(SPUtility.SideBySideToken));
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x001B52BD File Offset: 0x001B34BD
		private static bool UsingStaticCdnPrefix()
		{
			return !string.IsNullOrEmpty(SPUtility.CdnPrefix) && SPUtility.CdnPrefix.IndexOf("static", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x001B52E4 File Offset: 0x001B34E4
		internal static bool IsCDNResourceServerRelativeUrl(string serverRelativelayoutsUrl)
		{
			if (string.IsNullOrEmpty(serverRelativelayoutsUrl))
			{
				return false;
			}
			serverRelativelayoutsUrl = SPHttpUtility.UrlPathDecode(serverRelativelayoutsUrl, false);
			if (!serverRelativelayoutsUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (SPUtility.UsingStaticCdnPrefix() && (!SPUtility.EnableSideBySide || string.IsNullOrEmpty(SPUtility.SideBySideToken) || serverRelativelayoutsUrl.IndexOf(SPUtility.SideBySideToken, StringComparison.OrdinalIgnoreCase) <= -1))
			{
				ULS.SendTraceTag(8413974U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Static CDN is on, but server relative URL [{0}] doesn't contain SideBySideToken [{1}], so this URL is not eligible as CDN resource server relative URL", new object[]
				{
					serverRelativelayoutsUrl,
					SPUtility.SideBySideToken
				});
				return false;
			}
			string text = string.Empty;
			try
			{
				text = Path.GetFileName(serverRelativelayoutsUrl);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(7685077U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get file name for URL [{0}], Exception: {1}", new object[]
				{
					serverRelativelayoutsUrl,
					ex.ToString()
				});
				return false;
			}
			return !string.IsNullOrEmpty(text) && -1 == text.IndexOf("/blank.js?", StringComparison.OrdinalIgnoreCase) && (text.IndexOf(".js", StringComparison.OrdinalIgnoreCase) > 0 || text.IndexOf(".css", StringComparison.OrdinalIgnoreCase) > 0 || text.IndexOf(".htm", StringComparison.OrdinalIgnoreCase) > 0 || text.IndexOf(".html", StringComparison.OrdinalIgnoreCase) > 0);
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x001B5418 File Offset: 0x001B3618
		internal static string TransformLayoutsUrlToCdnUrlIfAppropriate(string layoutsUrl)
		{
			if (SPUtility.IsCdnEnabled() && !string.IsNullOrEmpty(layoutsUrl) && SPUtility.IsLayoutsUrl(layoutsUrl) && SPUtility.IsCDNResourceServerRelativeUrl(layoutsUrl))
			{
				return SPAlternateUrl.ContextUri.Scheme + "://" + SPUtility.CdnPrefix + layoutsUrl;
			}
			return layoutsUrl;
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x001B5458 File Offset: 0x001B3658
		private static string GetFilePathForLocalizedLayoutsUrl(ref int lcidUI, string name, string sideBySideToken, int desiredVersion)
		{
			string text = SPUtility.GetVersionedGenericSetupPath("Template\\layouts", desiredVersion) + "/";
			if (!string.IsNullOrEmpty(sideBySideToken))
			{
				text = text + sideBySideToken + "/";
			}
			string text2 = string.Empty;
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			int[] array2;
			if (contextWeb != null && contextWeb.Exists)
			{
				int[] array = new int[4];
				array[0] = lcidUI;
				array[1] = (int)contextWeb.Language;
				array[2] = SPRegionalSettings.GlobalServerLanguage.LCID;
				array2 = array;
			}
			else
			{
				int[] array3 = new int[3];
				array3[0] = lcidUI;
				array3[1] = SPRegionalSettings.GlobalServerLanguage.LCID;
				array2 = array3;
			}
			int[] array4 = array2;
			for (int i = 0; i < array4.Count<int>(); i++)
			{
				string text3 = text + ((array4[i] == 0) ? "" : (array4[i].ToString(CultureInfo.InvariantCulture) + "/")) + name;
				if (global::System.IO.File.Exists(text3))
				{
					lcidUI = array4[i];
					text2 = text3;
					break;
				}
				ULS.SendTraceTag(1869522U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot find requested file: '{0}'", new object[] { text3 });
				if (i == array4.Count<int>() - 1)
				{
					throw new ArgumentException();
				}
			}
			return text2;
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x001B5590 File Offset: 0x001B3790
		internal static int GetHashCodeForActiveFeatures(SPWeb spweb)
		{
			return spweb.Features.Hash ^ spweb.Site.Features.Hash ^ spweb.Site.WebApplication.Features.Hash ^ spweb.Site.WebApplication.WebService.Features.Hash;
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x001B55EC File Offset: 0x001B37EC
		internal static bool IsGuid(string strId)
		{
			if (string.IsNullOrEmpty(strId))
			{
				return false;
			}
			strId = strId.Trim();
			bool flag;
			if (strId.Length < 32)
			{
				flag = false;
			}
			else if (strId.Contains("x") || strId.Contains("X"))
			{
				strId = strId.Replace(" ", "");
				flag = Regex.IsMatch(strId, "^\\{0[x|X][a-fA-F\\d]{8},(0[x|X][a-fA-F\\d]{4},){2}\\{(0[x|X][a-fA-F\\d]{2},){7}0[x|X][a-fA-F\\d]{2}\\}\\}$", RegexOptions.Compiled);
			}
			else
			{
				flag = Regex.IsMatch(strId, "^([a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}|\\([a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}\\)|\\{[a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}\\}|[a-fA-F\\d]{32})$", RegexOptions.Compiled);
			}
			return flag;
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x001B5664 File Offset: 0x001B3864
		internal static bool TryParseGuid(string convertToGuid, out Guid guid)
		{
			guid = Guid.Empty;
			if (string.IsNullOrEmpty(convertToGuid) || !SPUtility.IsGuid(convertToGuid))
			{
				return false;
			}
			try
			{
				guid = new Guid(convertToGuid);
			}
			catch (ArgumentNullException)
			{
				return false;
			}
			catch (FormatException)
			{
				return false;
			}
			catch (OverflowException)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x001B56D8 File Offset: 0x001B38D8
		internal static string FormatGuid(Guid guid)
		{
			string text = null;
			try
			{
				text = guid.ToString("B", CultureInfo.InvariantCulture);
				text = text.ToUpper(CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x001B5724 File Offset: 0x001B3924
		[Obsolete]
		public static bool TestVss()
		{
			return true;
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x001B5727 File Offset: 0x001B3927
		internal static string StackTraceString(int numLevelsToSkip)
		{
			return new StackTrace(numLevelsToSkip).ToString();
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x001B5734 File Offset: 0x001B3934
		internal static string StackTraceString(ULSCat traceCategory)
		{
			if (ULS.ShouldTrace(traceCategory, ULSTraceLevel.Verbose))
			{
				return new StackTrace(1).ToString();
			}
			return "";
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x001B5751 File Offset: 0x001B3951
		internal static string StackTraceString(ULSCat traceCategory, ULSTraceLevel level)
		{
			if (ULS.ShouldTrace(traceCategory, level))
			{
				return new StackTrace(1).ToString();
			}
			return "";
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x001B576D File Offset: 0x001B396D
		internal static string StackTraceString(ULSCat traceCategory, ULSTraceLevel level, int numLevelsToSkip)
		{
			if (ULS.ShouldTrace(traceCategory, level))
			{
				return new StackTrace(numLevelsToSkip + 1).ToString();
			}
			return "";
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x001B578B File Offset: 0x001B398B
		internal static string ExceptionTraceString(Exception e, ULSCat traceCategory)
		{
			if (e == null)
			{
				return string.Empty;
			}
			if (ULS.ShouldTrace(traceCategory, ULSTraceLevel.Verbose))
			{
				return e.StackTrace;
			}
			return string.Empty;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x001B57AC File Offset: 0x001B39AC
		internal static string ExceptionTraceString(Exception e, ULSCat traceCategory, ULSTraceLevel traceLevel)
		{
			if (e == null)
			{
				return string.Empty;
			}
			if (ULS.ShouldTrace(traceCategory, traceLevel))
			{
				return e.StackTrace;
			}
			return string.Empty;
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x001B57CC File Offset: 0x001B39CC
		internal static string ToString(PageView pv)
		{
			if (pv == PageView.Shared)
			{
				return "Shared";
			}
			if (pv == PageView.Personal)
			{
				return "Personal";
			}
			if (pv == PageView.Default)
			{
				return "Default";
			}
			return pv.ToString();
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x001B57F6 File Offset: 0x001B39F6
		internal static string ToString(SPFileLevel level)
		{
			if (level == SPFileLevel.Published)
			{
				return "Published";
			}
			if (level == SPFileLevel.Draft)
			{
				return "Draft";
			}
			if (level == SPFileLevel.Checkout)
			{
				return "Checkout";
			}
			return level.ToString();
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x001B5825 File Offset: 0x001B3A25
		internal static string ToString(SPControlMode mode)
		{
			if (mode == SPControlMode.Display)
			{
				return "Display";
			}
			if (mode == SPControlMode.Edit)
			{
				return "Edit";
			}
			if (mode == SPControlMode.New)
			{
				return "New";
			}
			if (mode == SPControlMode.Invalid)
			{
				return "Invalid";
			}
			return mode.ToString();
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x001B585C File Offset: 0x001B3A5C
		internal static string ToString(byte[] bytes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < bytes.Length; i++)
			{
				stringBuilder.AppendFormat("{0:X2}", bytes[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x001B5898 File Offset: 0x001B3A98
		internal static string EmailSender(SPListItem listItem)
		{
			string text = null;
			if (listItem != null)
			{
				SPField fieldById = listItem.Fields.GetFieldById(SPBuiltInFieldId.EmailSender, false);
				if (fieldById != null)
				{
					text = listItem[SPBuiltInFieldId.EmailSender] as string;
				}
			}
			return text;
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001A1A RID: 6682 RVA: 0x001B58D4 File Offset: 0x001B3AD4
		internal static bool UseWYukon
		{
			get
			{
				int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "UseWYukon", 0);
				return localMachineRegistryValue == 1;
			}
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x001B5900 File Offset: 0x001B3B00
		internal static bool IEVersion(HttpRequest req, out int majorVersion, out double minorVersion)
		{
			bool flag = false;
			majorVersion = 0;
			minorVersion = 0.0;
			if (req != null)
			{
				HttpBrowserCapabilities browser = req.Browser;
				if (browser != null && (browser.Type.IndexOf("IE") >= 0 || browser.Type.IndexOf("InternetExplorer") >= 0) && browser.Win32)
				{
					majorVersion = browser.MajorVersion;
					minorVersion = browser.MinorVersion;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x001B596C File Offset: 0x001B3B6C
		internal static bool IsIE55Up(HttpRequest req)
		{
			bool flag = false;
			int num;
			double num2;
			if (SPUtility.IEVersion(req, out num, out num2))
			{
				flag = num >= 6 || (num >= 5 && num2 >= 0.5);
			}
			return flag;
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x001B59A8 File Offset: 0x001B3BA8
		internal static bool IsAccessibilityMode(HttpRequest req)
		{
			HttpCookie httpCookie = req.Cookies["WSS_AccessibilityFeature"];
			return httpCookie != null && httpCookie.Value == "true";
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x001B59DC File Offset: 0x001B3BDC
		internal static DateTime ObjectToDateTime(object o)
		{
			if (o != null)
			{
				Type type = o.GetType();
				if (type == typeof(string))
				{
					return SPUtility.CreateDateTimeFromSqlString((string)o);
				}
				if (type == typeof(DateTime))
				{
					return (DateTime)o;
				}
			}
			return DateTime.MinValue;
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x001B5A30 File Offset: 0x001B3C30
		public static Guid ObjectToGuid(object o)
		{
			if (o != null)
			{
				Type type = o.GetType();
				if (type == typeof(Guid))
				{
					return (Guid)o;
				}
				if (type == typeof(byte[]))
				{
					return new Guid((byte[])o);
				}
				if (type == typeof(string))
				{
					return new Guid((string)o);
				}
			}
			return Guid.Empty;
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x001B5AA4 File Offset: 0x001B3CA4
		internal static void AppendXmlElementToXmlDocument(string xpath, XmlDocument xd, XmlNode xeNew)
		{
			string[] array = xpath.Split(new char[] { '/' });
			XmlNode xmlNode = xd;
			for (int i = 0; i < array.Length; i++)
			{
				XmlNode xmlNode2 = xmlNode.SelectSingleNode(array[i]);
				if (xmlNode2 == null || xmlNode2.NodeType != XmlNodeType.Element)
				{
					XmlElement xmlElement = xd.CreateElement(array[i]);
					xmlNode.AppendChild(xmlElement);
					xmlNode = xmlElement;
				}
				else
				{
					xmlNode = xmlNode2;
				}
			}
			xmlNode.AppendChild(xeNew);
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x001B5B14 File Offset: 0x001B3D14
		internal static void AppendXmlElementToXmlDocument(string xpath, XmlDocument xd, string xml)
		{
			XmlDocumentFragment xmlDocumentFragment = xd.CreateDocumentFragment();
			xmlDocumentFragment.InnerXml = xml;
			SPUtility.AppendXmlElementToXmlDocument(xpath, xd, xmlDocumentFragment);
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x001B5B38 File Offset: 0x001B3D38
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool IsClientValid(Page page)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			try
			{
				if (page != null && page.Response != null)
				{
					return page.Response.IsClientConnected;
				}
			}
			catch (HttpException)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x001B5B88 File Offset: 0x001B3D88
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void StopRequestIfClientIsNotValid(Page page)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			try
			{
				if (!SPUtility.IsClientValid(page) && page.Response != null)
				{
					page.Response.End();
				}
			}
			catch (HttpException)
			{
			}
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x001B5BD4 File Offset: 0x001B3DD4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ObsoleteType)]
		public static SPBasePermissions ConvertSPRightsToSPBasePermissions(SPRights perm)
		{
			return SecurityUpgrade.ConvertSPRightsToSPBasePermissions(perm, false);
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x001B5BE0 File Offset: 0x001B3DE0
		internal static bool IsPathSubsumed(string pathSubsumed, string pathSubsumer)
		{
			new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery, pathSubsumer).Assert();
			string text;
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(pathSubsumer);
				text = directoryInfo.FullName.ToLowerInvariant();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery, pathSubsumed).Assert();
			string text2;
			try
			{
				DirectoryInfo directoryInfo2 = new DirectoryInfo(pathSubsumed);
				text2 = directoryInfo2.FullName.ToLowerInvariant();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return text2.StartsWith(text);
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x001B5C60 File Offset: 0x001B3E60
		public static int UrlSubsumes(Uri uriSubsumed, Uri uriSubsumer, bool caseSensitive)
		{
			string pathAndQuery = uriSubsumed.PathAndQuery;
			string pathAndQuery2 = uriSubsumer.PathAndQuery;
			int num = uriSubsumed.OriginalString.IndexOf(pathAndQuery, StringComparison.OrdinalIgnoreCase);
			if (!uriSubsumed.Scheme.Equals(uriSubsumer.Scheme, StringComparison.OrdinalIgnoreCase) || uriSubsumed.Port != uriSubsumer.Port || !uriSubsumed.Host.Equals(uriSubsumer.Host, StringComparison.OrdinalIgnoreCase))
			{
				return -1;
			}
			if (string.IsNullOrEmpty(pathAndQuery2))
			{
				if (!string.IsNullOrEmpty(pathAndQuery))
				{
					return num;
				}
				return uriSubsumed.OriginalString.Length;
			}
			else
			{
				if (string.IsNullOrEmpty(pathAndQuery) || pathAndQuery2.Length > pathAndQuery.Length || (caseSensitive && !pathAndQuery2.Equals(pathAndQuery.Substring(0, pathAndQuery2.Length))) || (!caseSensitive && !pathAndQuery2.Equals(pathAndQuery.Substring(0, pathAndQuery2.Length), StringComparison.OrdinalIgnoreCase)))
				{
					return -1;
				}
				if (pathAndQuery2.Length < pathAndQuery.Length && !pathAndQuery2.EndsWith("/", StringComparison.OrdinalIgnoreCase) && pathAndQuery[pathAndQuery2.Length] != '/')
				{
					return -1;
				}
				return num + pathAndQuery2.Length;
			}
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x001B5D5E File Offset: 0x001B3F5E
		public static bool FastUrlSubsumes(Uri uriSubsumed, Uri uriSubsumer)
		{
			return SPUtility.FastUrlSubsumes(uriSubsumed, uriSubsumer, true);
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x001B5D68 File Offset: 0x001B3F68
		public static bool FastUrlSubsumes(Uri uriSubsumed, Uri uriSubsumer, bool caseSensitive)
		{
			if (uriSubsumed.IsAbsoluteUri || uriSubsumer.IsAbsoluteUri)
			{
				return false;
			}
			string originalString = uriSubsumer.OriginalString;
			string originalString2 = uriSubsumed.OriginalString;
			if (originalString2.Length < originalString.Length)
			{
				return false;
			}
			bool flag = (caseSensitive ? originalString.Equals(originalString2.Substring(0, originalString.Length)) : originalString.Equals(originalString2.Substring(0, originalString.Length), StringComparison.OrdinalIgnoreCase));
			return flag && (originalString2.Length == originalString.Length || originalString2[originalString.Length] == '/' || (originalString2[originalString.Length - 1] == '/' && originalString[originalString.Length - 1] == '/'));
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x001B5E20 File Offset: 0x001B4020
		public static Uri RebaseUri(Uri oldBaseUri, Uri newBaseUri, Uri originalUri)
		{
			if (!oldBaseUri.IsAbsoluteUri || !newBaseUri.IsAbsoluteUri || !originalUri.IsAbsoluteUri)
			{
				return null;
			}
			Uri uri = oldBaseUri.MakeRelativeUri(originalUri);
			return new Uri(SPUtility.ConcatUrls(newBaseUri.OriginalString, SPHttpUtility.UrlPathDecode(uri.OriginalString, true)));
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x001B5E70 File Offset: 0x001B4070
		internal static Uri RebaseWebUrl(Uri linkUri, SPWeb web, string baseUrl)
		{
			Uri uri = linkUri;
			Uri uri2 = new Uri(web.Url + (web.Url.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? "" : "/"));
			string serverRelativeUrl = web.ServerRelativeUrl;
			Uri uri3 = new Uri(baseUrl + (baseUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? "" : "/"));
			string pathAndQuery = uri3.PathAndQuery;
			if (linkUri.IsAbsoluteUri)
			{
				if (SPUtility.UrlSubsumes(linkUri, uri3, false) != -1 && SPUtility.UrlSubsumes(linkUri, uri2, false) == -1)
				{
					uri = SPUtility.RebaseUri(uri3, uri2, linkUri);
				}
			}
			else if (SPUtility.FastUrlSubsumes(linkUri, new Uri(pathAndQuery, UriKind.Relative), false) && !SPUtility.FastUrlSubsumes(linkUri, new Uri(serverRelativeUrl, UriKind.Relative), false))
			{
				string text = serverRelativeUrl;
				if (pathAndQuery.EndsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text += "/";
				}
				text += linkUri.OriginalString.Substring(pathAndQuery.Length);
				uri = new Uri(text, UriKind.Relative);
			}
			return uri;
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x001B5F73 File Offset: 0x001B4173
		public static string ConvertHtmlLinkToWikiLink(string input, string folderUrl)
		{
			return SPWikiUtility.ConvertHtmlLinkToWikiLink(input, null, folderUrl, true);
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x001B5F7E File Offset: 0x001B417E
		public static string ConvertHtmlLinkToWikiLink(string input, SPList list)
		{
			return SPWikiUtility.ConvertHtmlLinkToWikiLink(input, list, null, false);
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x001B5F89 File Offset: 0x001B4189
		public static string ConvertWikiLinkToHtmlLink(string input, string folderUrl)
		{
			return SPWikiUtility.ConvertWikiLinkToHtmlLink(input, null, folderUrl, true);
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x001B5F94 File Offset: 0x001B4194
		public static string ConvertWikiLinkToHtmlLink(string input, SPList list)
		{
			return SPWikiUtility.ConvertWikiLinkToHtmlLink(input, list, null, false);
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x001B5FA0 File Offset: 0x001B41A0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetNewIdPrefix(HttpContext context)
		{
			if (context == null || context.Items == null)
			{
				throw new ArgumentNullException();
			}
			object obj = context.Items["SPShortClientId"];
			int num;
			if (obj == null)
			{
				num = 1;
			}
			else
			{
				num = (int)obj + 1;
			}
			context.Items["SPShortClientId"] = num;
			return "zz" + num.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x001B600C File Offset: 0x001B420C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetShortId(string prefix, Control c)
		{
			string text = null;
			while (c != null)
			{
				if (!string.IsNullOrEmpty(c.ID))
				{
					text = c.ID;
					break;
				}
				c = c.Parent;
			}
			if (text != null)
			{
				return prefix + "_" + text;
			}
			return prefix;
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x001B604F File Offset: 0x001B424F
		internal static void CheckForNull(object param, string paramName)
		{
			if (param == null)
			{
				throw SPUtility.GetStandardArgumentNullException(paramName);
			}
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x001B605C File Offset: 0x001B425C
		internal static Exception GetStandardArgumentNullException(string parameter)
		{
			return new ArgumentNullException(parameter, SPResource.GetString(CultureInfo.CurrentUICulture, "ArgumentNullText", new object[] { parameter }));
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x001B608C File Offset: 0x001B428C
		internal static Exception GetStandardArgumentException(string parameter)
		{
			return new ArgumentException(parameter, SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidArgumentText", new object[] { parameter }));
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x001B60BC File Offset: 0x001B42BC
		internal static Exception GetDatabaseNeedsUpgradeException(SPDatabase db)
		{
			ULS.SendTraceTag(3552151U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database '{0}' with Id '{1}' needs to be upgraded to support this operation.", new object[]
			{
				db.Name,
				db.Id.ToString()
			});
			return new NotSupportedException(SPResource.GetString("DatabaseNeedsUpgrade", new object[]
			{
				db.Name,
				db.Id.ToString()
			}));
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x001B613E File Offset: 0x001B433E
		internal static ArgumentException CreateArgumentExceptionWithInnerSPException(string message)
		{
			return new ArgumentException(message, new SPException(message));
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x001B614C File Offset: 0x001B434C
		internal static string EscapeForStringFormat(string str)
		{
			Regex regex = new Regex("({(?![0-9]+})|(?<!{[0-9]+)})");
			return regex.Replace(str, "$1$1");
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x001B6170 File Offset: 0x001B4370
		internal static string TrimControls(string strIn)
		{
			if (string.IsNullOrEmpty(strIn))
			{
				return strIn;
			}
			StringBuilder stringBuilder = new StringBuilder(strIn.Length);
			for (int i = 0; i < strIn.Length; i++)
			{
				if (!char.IsControl(strIn[i]))
				{
					stringBuilder.Append(strIn[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x001B61C8 File Offset: 0x001B43C8
		internal static string GetUniqueControlId(string baseName)
		{
			int num = 0;
			object obj = HttpContext.Current.Items["GetUniqueControlId"];
			if (obj != null)
			{
				num = (int)obj + 1;
			}
			HttpContext.Current.Items["GetUniqueControlId"] = num;
			string text = baseName;
			if (string.IsNullOrEmpty(text))
			{
				text = "GetUniqueControlId";
			}
			return text + num.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x001B6234 File Offset: 0x001B4434
		internal static HtmlTextWriter CreateHtmlTextWriter(HttpContext context, TextWriter textWriter)
		{
			HtmlTextWriter htmlTextWriter = null;
			if (context.Request != null && context.Request.Browser != null)
			{
				htmlTextWriter = context.Request.Browser.CreateHtmlTextWriter(textWriter);
			}
			if (htmlTextWriter == null)
			{
				htmlTextWriter = new Html32TextWriter(textWriter);
			}
			return htmlTextWriter;
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x001B6278 File Offset: 0x001B4478
		internal static string StripUrlFileExtension(string url)
		{
			int num = url.LastIndexOf('.');
			if (num >= 0)
			{
				return url.Substring(0, num);
			}
			return url;
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x001B629C File Offset: 0x001B449C
		internal static string BasePermissionsToJson(SPBasePermissions perm)
		{
			return string.Concat(new string[]
			{
				"{High:",
				((ulong)(perm >> 32)).ToString(CultureInfo.InvariantCulture),
				",Low:",
				((ulong)(perm & (SPBasePermissions)(-1))).ToString(CultureInfo.InvariantCulture),
				"}"
			});
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x001B62F8 File Offset: 0x001B44F8
		internal static string BasePermissionsToJson(SPBasePermissions perm, params Tuple<string, SPBasePermissions>[] permsToEnumerate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			for (int i = 0; i < permsToEnumerate.Length; i++)
			{
				Tuple<string, SPBasePermissions> tuple = permsToEnumerate[i];
				stringBuilder.Append("\"");
				stringBuilder.Append(tuple.Item1);
				stringBuilder.Append("\"");
				stringBuilder.Append(": ");
				stringBuilder.Append(perm.HasFlag(tuple.Item2) ? "true" : "false");
				if (i != permsToEnumerate.Length - 1)
				{
					stringBuilder.Append(", ");
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x001B63C8 File Offset: 0x001B45C8
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		internal static Assembly LoadAssembly(string assemblyName)
		{
			Assembly assembly = null;
			SecurityContext.RunAsProcess(delegate
			{
				assembly = Assembly.Load(assemblyName);
			});
			return assembly;
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x001B6400 File Offset: 0x001B4600
		internal static void ThrowArgumentExceptionWithTraceTag(uint tagId, ULSCat traceCategory, string argumentName, Type argumentExceptionType)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(tagId, traceCategory, argumentName, null, null, argumentExceptionType);
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x001B6410 File Offset: 0x001B4610
		internal static void ThrowArgumentExceptionWithTraceTag(uint tagId, ULSCat traceCategory, string argumentName, Type argumentExceptionType, string resourceId, params object[] resourceArgs)
		{
			string text = null;
			if (!string.IsNullOrEmpty(resourceId) && resourceArgs != null)
			{
				text = SPResource.GetString(resourceId, resourceArgs);
				if (string.IsNullOrEmpty(text))
				{
					throw new ArgumentException("resourceId");
				}
			}
			else if (!string.IsNullOrEmpty(resourceId))
			{
				text = SPResource.GetString(resourceId, new object[0]);
				if (string.IsNullOrEmpty(text))
				{
					throw new ArgumentException("resourceId");
				}
			}
			SPUtility.ThrowArgumentExceptionWithTraceTag(tagId, traceCategory, argumentName, text, text, argumentExceptionType);
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x001B6480 File Offset: 0x001B4680
		internal static void ThrowArgumentExceptionWithTraceTag(uint tagId, ULSCat traceCategory, string argumentName, string argumentLocalizedMessage, string traceMessage, Type argumentExceptionType)
		{
			if (null == argumentExceptionType)
			{
				throw new ArgumentNullException("argumentExceptionType");
			}
			string text;
			if (string.IsNullOrEmpty(traceMessage))
			{
				if (!string.IsNullOrEmpty(argumentName))
				{
					text = string.Format(CultureInfo.InvariantCulture, "Invalid argument: {0}. Stack: {1}", new object[]
					{
						argumentName,
						new StackTrace().ToString()
					});
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, "Invalid argument. Stack: {0}", new object[] { new StackTrace().ToString() });
				}
			}
			else if (!string.IsNullOrEmpty(argumentName))
			{
				text = string.Format(CultureInfo.InvariantCulture, "Invalid argument: {0}. {1}. Stack: {2}", new object[]
				{
					argumentName,
					traceMessage,
					new StackTrace().ToString()
				});
			}
			else
			{
				text = string.Format(CultureInfo.InvariantCulture, "Invalid argument. {0}. Stack: {1}", new object[]
				{
					traceMessage,
					new StackTrace().ToString()
				});
			}
			ULS.SendTraceTag(tagId, traceCategory, ULSTraceLevel.Monitorable, text);
			if (argumentExceptionType.Equals(typeof(ArgumentException)))
			{
				if (!string.IsNullOrEmpty(argumentLocalizedMessage))
				{
					if (!string.IsNullOrEmpty(argumentName))
					{
						throw new ArgumentException(argumentLocalizedMessage, argumentName);
					}
					throw new ArgumentException(argumentLocalizedMessage);
				}
				else
				{
					if (!string.IsNullOrEmpty(argumentName))
					{
						throw new ArgumentException(argumentName);
					}
					throw new ArgumentException();
				}
			}
			else if (argumentExceptionType.Equals(typeof(ArgumentNullException)))
			{
				if (!string.IsNullOrEmpty(argumentLocalizedMessage))
				{
					if (!string.IsNullOrEmpty(argumentName))
					{
						throw new ArgumentNullException(argumentName, argumentLocalizedMessage);
					}
					Exception ex = null;
					throw new ArgumentNullException(argumentLocalizedMessage, ex);
				}
				else
				{
					if (!string.IsNullOrEmpty(argumentName))
					{
						throw new ArgumentNullException(argumentName);
					}
					throw new ArgumentNullException();
				}
			}
			else
			{
				if (!argumentExceptionType.Equals(typeof(ArgumentOutOfRangeException)))
				{
					throw new ArgumentException("argumentExceptionType");
				}
				if (!string.IsNullOrEmpty(argumentLocalizedMessage))
				{
					if (!string.IsNullOrEmpty(argumentName))
					{
						throw new ArgumentOutOfRangeException(argumentName, argumentLocalizedMessage);
					}
					Exception ex2 = null;
					throw new ArgumentOutOfRangeException(argumentLocalizedMessage, ex2);
				}
				else
				{
					if (!string.IsNullOrEmpty(argumentName))
					{
						throw new ArgumentOutOfRangeException(argumentName);
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x001B6668 File Offset: 0x001B4868
		internal static void ThrowSPExceptionWithTraceTag(uint tagId, ULSCat traceCategory, string resourceId, params object[] resourceArgs)
		{
			if (string.IsNullOrEmpty(resourceId))
			{
				throw new ArgumentNullException("resourceId");
			}
			string text;
			if (resourceArgs != null)
			{
				text = SPResource.GetString(resourceId, resourceArgs);
			}
			else
			{
				text = SPResource.GetString(resourceId, new object[0]);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "SPException thrown: Message: {0}. Stack: {1}", new object[]
			{
				text,
				new StackTrace().ToString()
			});
			ULS.SendTraceTag(tagId, traceCategory, ULSTraceLevel.Monitorable, text2);
			throw new SPException(text);
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x001B66E0 File Offset: 0x001B48E0
		internal static void TraceMessageFromResourceWithTraceTag(uint tagId, ULSCat traceCategory, ULSTraceLevel level, string resourceId, params object[] resourceArgs)
		{
			if (string.IsNullOrEmpty(resourceId))
			{
				throw new ArgumentNullException("resourceId");
			}
			string text;
			if (resourceArgs != null)
			{
				text = SPResource.GetString(resourceId, resourceArgs);
			}
			else
			{
				text = SPResource.GetString(resourceId, new object[0]);
			}
			ULS.SendTraceTag(tagId, traceCategory, level, text);
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x001B6728 File Offset: 0x001B4928
		internal static Guid GetCurrentThreadLockerId()
		{
			SPTranLockerData withoutCreating = SPThreadContext.GetWithoutCreating<SPTranLockerData>();
			if (withoutCreating == null)
			{
				return Guid.Empty;
			}
			return withoutCreating.LockerId;
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x001B674C File Offset: 0x001B494C
		[SubsetCallableIncludeInternalMember]
		internal static void SetCurrentThreadLockerId(Guid currentLockerId)
		{
			SPThreadContext.Set<SPTranLockerData>(new SPTranLockerData
			{
				LockerId = currentLockerId
			});
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x001B676C File Offset: 0x001B496C
		public static bool IsBuiltInFieldDisallowingUniqueness(Guid fieldId)
		{
			return fieldId == SPBuiltInFieldId.Author || fieldId == SPBuiltInFieldId.Editor || fieldId == SPBuiltInFieldId.Modified || fieldId == SPBuiltInFieldId._UIVersion || fieldId == SPBuiltInFieldId.Created || fieldId == SPBuiltInFieldId._HasCopyDestinations || fieldId == SPBuiltInFieldId.CheckoutUser || fieldId == SPBuiltInFieldId.ContentType;
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x001B67E4 File Offset: 0x001B49E4
		internal static bool IsBlogSitePage(Page curPage)
		{
			if (curPage == null)
			{
				return false;
			}
			SPContext spcontext = SPContext.Current;
			if (spcontext.Web != null && spcontext.Web.WebTemplateId == 9)
			{
				string filePath = curPage.Request.FilePath;
				if (!string.IsNullOrEmpty(filePath))
				{
					foreach (string text in SPUtility.blogPages)
					{
						if (filePath.EndsWith(text, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x001B6858 File Offset: 0x001B4A58
		internal static bool IsBlogFreeFormListViews(SPList list, SPView view)
		{
			if (list == null || view == null)
			{
				return false;
			}
			if (SPViewCollection.StringToSPViewType(view.Type) != SPViewCollection.SPViewType.Html)
			{
				return false;
			}
			SPWeb parentWeb = list.ParentWeb;
			return parentWeb != null && (parentWeb.WebTemplateId == 9 || parentWeb.Features.GetFeature(SPUtility.BlogFeatureId) == null) && ((list.BaseTemplate == SPListTemplateType.Posts && (view.BaseViewID == "0" || view.BaseViewID == "7" || view.BaseViewID == "8" || view.BaseViewID == "9")) || (list.BaseTemplate == SPListTemplateType.Categories && view.BaseViewID == "0") || (list.BaseTemplate == SPListTemplateType.Comments && view.BaseViewID == "0") || (list.BaseTemplate == SPListTemplateType.Links && view.BaseViewID == "4"));
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x001B6960 File Offset: 0x001B4B60
		internal static Version CanonicalizeVersion(string versionString)
		{
			if (string.IsNullOrEmpty(versionString))
			{
				return new Version("0.0.0.0");
			}
			Version version = new Version(versionString);
			return SPUtility.CanonicalizeVersion(version);
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x001B6990 File Offset: 0x001B4B90
		internal static Version CanonicalizeVersion(Version version)
		{
			if (null == version)
			{
				return new Version("0.0.0.0");
			}
			if (version.Build < 0 || version.Revision < 0)
			{
				version = new Version(version.Major, version.Minor, (version.Build < 0) ? 0 : version.Build, (version.Revision < 0) ? 0 : version.Revision);
			}
			return version;
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x001B69FB File Offset: 0x001B4BFB
		public static SPList GetSPListFromName(SPWeb web, Guid webId, string listGuid, string listUrl, string listDisplayName)
		{
			return SPUtility.GetSPListFromName(null, web, webId, listGuid, listUrl, listDisplayName);
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x001B6A0C File Offset: 0x001B4C0C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public static SPList GetSPListFromName(SPContext context, SPWeb web, Guid webId, string listGuid, string listUrl, string listDisplayName)
		{
			SPList splist = null;
			if (context != null && context.List != null && (context.List.ID.ToString("B").Equals(listGuid) || context.List.RootFolderUrl.Equals(listUrl) || context.List.Title.Equals(listDisplayName)))
			{
				splist = context.List;
			}
			if (splist == null)
			{
				if (!string.IsNullOrEmpty(listGuid))
				{
					splist = web.Lists.ItemByInternalName(webId, listGuid);
				}
				else if (!string.IsNullOrEmpty(listUrl))
				{
					splist = web.GetList(web.GetServerRelativeUrlFromUrl(listUrl));
				}
				else if (!string.IsNullOrEmpty(listDisplayName))
				{
					splist = web.Lists[listDisplayName];
				}
				else if (context != null)
				{
					splist = context.List;
				}
			}
			return splist;
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x001B6AD0 File Offset: 0x001B4CD0
		[Obsolete("Please use GetSPListFromName instead", false)]
		public static Guid GetListGuid(SPWeb web, string listNameOrId)
		{
			SPList splist = null;
			try
			{
				Guid guid = new Guid(listNameOrId);
				splist = SPUtility.GetSPListFromName(web, web.ID, guid.ToString("B").ToUpper(CultureInfo.InvariantCulture), null, null);
			}
			catch (ArgumentNullException)
			{
			}
			catch (FormatException)
			{
			}
			if (splist == null)
			{
				try
				{
					splist = SPUtility.GetSPListFromName(web, web.ID, null, null, listNameOrId);
				}
				catch (FormatException)
				{
				}
			}
			if (splist != null)
			{
				return splist.ID;
			}
			return Guid.Empty;
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x001B6B64 File Offset: 0x001B4D64
		internal static Guid GetListIdFromUrl(SPSite site, SPWeb web, string strWebRelativeListUrl)
		{
			Guid guid = Guid.Empty;
			if (site != null && web != null)
			{
				string text = web.StoreRelativeUrl;
				if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(1);
				}
				if (!string.IsNullOrEmpty(text))
				{
					text += "/";
				}
				text += strWebRelativeListUrl;
				SqlSession sqlSession = site.SqlSession;
				SqlParameter sqlParameter;
				SqlParameter sqlParameter2;
				SqlParameter sqlParameter3;
				SqlParameter sqlParameter4;
				SqlParameter sqlParameter5;
				SqlParameter sqlParameter6;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetContainingListCore(new Guid?(site.ID), new Guid?(web.ID), text, new bool?(false), out sqlParameter, out sqlParameter2, out sqlParameter3, out sqlParameter4, out sqlParameter5, out sqlParameter6))
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
					if (!((SqlGuid)sqlParameter.SqlValue).IsNull)
					{
						guid = (Guid)sqlParameter.Value;
					}
				}
			}
			return guid;
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x001B6C44 File Offset: 0x001B4E44
		internal static bool PerformListIdFixup(SPSite site, SPWeb web, Dictionary<string, Guid> listIdDict, ref string xmlContents)
		{
			bool flag = false;
			if (site == null || web == null)
			{
				return flag;
			}
			if (listIdDict == null)
			{
				listIdDict = new Dictionary<string, Guid>();
			}
			string text = "$ListId:";
			string text2 = ";";
			int i = xmlContents.IndexOf(text, 0, StringComparison.OrdinalIgnoreCase);
			while (i >= 0)
			{
				int num = xmlContents.IndexOf(text2, i, StringComparison.OrdinalIgnoreCase);
				if (num == -1)
				{
					return flag;
				}
				int num2 = i + text.Length;
				int num3 = num - num2;
				string text3 = SPHttpUtility.HtmlDecode(xmlContents.Substring(num2, num3));
				Guid guid;
				listIdDict.TryGetValue(text3, out guid);
				if (guid.Equals(Guid.Empty))
				{
					guid = SPUtility.GetListIdFromUrl(site, web, text3);
				}
				if (guid.Equals(Guid.Empty))
				{
					string text4;
					web.Request.AddToGuidMap(text3, out text4);
					Guid guid2;
					if (Guid.TryParse(text4, out guid2))
					{
						guid = guid2;
					}
				}
				if (!guid.Equals(Guid.Empty) && !listIdDict.ContainsKey(text3))
				{
					listIdDict.Add(text3, guid);
				}
				string text5 = xmlContents.Substring(0, i) + guid.ToString("D") + xmlContents.Substring(num + 1, xmlContents.Length - num - 1);
				xmlContents = text5;
				i = xmlContents.IndexOf(text, i, StringComparison.OrdinalIgnoreCase);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x001B6D75 File Offset: 0x001B4F75
		internal static bool PerformListIdFixup(SPSite site, SPWeb web, ref string xmlContents)
		{
			return SPUtility.PerformListIdFixup(site, web, null, ref xmlContents);
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x001B6D80 File Offset: 0x001B4F80
		internal static bool IsFormPageType(PAGETYPE pagetype)
		{
			switch (pagetype)
			{
			case PAGETYPE.PAGE_DISPLAYFORM:
			case PAGETYPE.PAGE_EDITFORM:
			case PAGETYPE.PAGE_NEWFORM:
				return true;
			}
			return false;
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x001B6DB0 File Offset: 0x001B4FB0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool FlushIISToken()
		{
			if (Environment.OSVersion.Version.Major < 6)
			{
				return false;
			}
			Type typeFromProgID = Type.GetTypeFromProgID("Microsoft.ApplicationHost.AdminManager");
			if (typeFromProgID == null)
			{
				ULS.SendTraceTag(1647392564U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fail to flush the IIS token. Cannot load type Microsoft.ApplicationHost.AdminManager");
				return false;
			}
			try
			{
				object obj = Activator.CreateInstance(typeFromProgID);
				object obj2 = obj.GetType().InvokeMember("GetAdminSection", BindingFlags.InvokeMethod, null, obj, new object[] { "system.applicationHost/applicationPools", "MACHINE/WEBROOT/APPHOST" }, CultureInfo.InvariantCulture);
				object obj3 = obj2.GetType().InvokeMember("ChildElements", BindingFlags.GetProperty, null, obj2, new object[0], CultureInfo.InvariantCulture);
				object obj4 = obj3.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, obj3, new object[] { "applicationPoolsControl" }, CultureInfo.InvariantCulture);
				object obj5 = obj4.GetType().InvokeMember("Methods", BindingFlags.GetProperty, null, obj4, new object[0], CultureInfo.InvariantCulture);
				object obj6 = obj5.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, obj5, new object[] { "FlushTokenCache" }, CultureInfo.InvariantCulture);
				object obj7 = obj6.GetType().InvokeMember("CreateInstance", BindingFlags.InvokeMethod, null, obj6, new object[0], CultureInfo.InvariantCulture);
				obj7.GetType().InvokeMember("Execute", BindingFlags.InvokeMethod, null, obj7, new object[0], CultureInfo.InvariantCulture);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647392565U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fail to flush the IIS token {0}", new object[] { ex.Message });
				return false;
			}
			return true;
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x001B6F8C File Offset: 0x001B518C
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("Reserved for internal use only.")]
		public static SqlDbType ParseSqlType(string type)
		{
			string text;
			SqlDbType sqlDbType;
			int num;
			SPSqlSchema.SchemaLatest.StringToSqlDbType(type, out text, out sqlDbType, out num);
			return sqlDbType;
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x001B6FAC File Offset: 0x001B51AC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal static Stream CreateCoordinatedStreamBuffer(long size)
		{
			SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw(size);
			spcoordinatedStreamBuffer.SetFullFileFilled();
			return spcoordinatedStreamBuffer.GetStream();
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x001B6FF0 File Offset: 0x001B51F0
		internal static int LowerBound<TBase, TKey>(TKey key, IList<TBase> sortedList, Func<TBase, TKey> keySelector, IComparer<TKey> keyComparer)
		{
			return SPUtility.LowerBound<TBase, TKey>(key, sortedList, (TKey ky, TBase listItem) => keyComparer.Compare(ky, keySelector(listItem)));
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x001B7024 File Offset: 0x001B5224
		internal static int LowerBound<TBase, TKey>(TKey key, IList<TBase> sortedList, Func<TBase, TKey> keySelector)
		{
			return SPUtility.LowerBound<TBase, TKey>(key, sortedList, keySelector, Comparer<TKey>.Default);
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x001B7034 File Offset: 0x001B5234
		internal static int LowerBound<TBase, TKey>(TKey key, IList<TBase> sortedList, Func<TKey, TBase, int> compare)
		{
			if (sortedList != null && compare != null)
			{
				int num = -1;
				int num2 = sortedList.Count;
				while (num2 - num > 1)
				{
					int num3 = num + num2 >> 1;
					if (compare(key, sortedList[num3]) > 0)
					{
						num = num3;
					}
					else
					{
						num2 = num3;
					}
				}
				return num2;
			}
			return 0;
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x001B7078 File Offset: 0x001B5278
		internal static IDictionary<KeyType, ValType> MergeDictionaries<KeyType, ValType>(IDictionary<KeyType, ValType> toGrow, IDictionary<KeyType, ValType> toAppend)
		{
			if (toAppend == null)
			{
				throw new ArgumentNullException("toAppend");
			}
			if (toGrow == null)
			{
				throw new ArgumentNullException("toGrow");
			}
			foreach (KeyType keyType in toAppend.Keys)
			{
				toGrow[keyType] = toAppend[keyType];
			}
			return toGrow;
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x001B70EC File Offset: 0x001B52EC
		internal static string EnumerableToString<T>(IEnumerable<T> enumerable, string separator)
		{
			if (enumerable == null)
			{
				return string.Empty;
			}
			if (separator == null)
			{
				throw new ArgumentNullException("separator");
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (T t in enumerable)
			{
				if (t != null)
				{
					string text = t.ToString();
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder.Append(text);
						stringBuilder.Append(separator);
					}
				}
			}
			if (stringBuilder.Length != 0)
			{
				return stringBuilder.Remove(stringBuilder.Length - separator.Length, separator.Length).ToString();
			}
			return string.Empty;
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x001B71A4 File Offset: 0x001B53A4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
		public static int BinarySearchWithFallback<T>(IList<T> lst, T t, IComparer comparer, out bool found)
		{
			if (lst == null)
			{
				throw new ArgumentNullException("lst");
			}
			if (comparer == null)
			{
				throw new ArgumentNullException("comparer");
			}
			int num = 0;
			int i = lst.Count;
			while (i > num)
			{
				int num2 = (i - num) / 2 + num;
				int num3 = comparer.Compare(t, lst[num2]);
				if (num3 == 0)
				{
					found = true;
					return num2;
				}
				if (num3 < 0)
				{
					i = num2;
				}
				else
				{
					num = num2 + 1;
				}
			}
			found = num < lst.Count && comparer.Compare(t, lst[num]) == 0;
			return num;
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x001B7398 File Offset: 0x001B5598
		internal static string GetApplicationPoolName()
		{
			string retVal = SPUtility._ApplicationPoolName;
			if (string.IsNullOrEmpty(retVal) && SPSecurity.CurrentProcessIsWebServer())
			{
				SecurityContext.RunAsProcess(delegate
				{
					using (Process currentProcess = Process.GetCurrentProcess())
					{
						retVal = currentProcess.StartInfo.EnvironmentVariables["app_pool_id"];
						if (string.IsNullOrEmpty(retVal))
						{
							ULS.SendTraceTag(1647392566U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "cannot get app_pool_id");
							if (!SPKillSwitch.IsActivated(SPUtility._AppPoolNameFromCmdlineKillSwitch, "08/10/2017", "SPEED_SPUtil_AppPoolNameFromCmdlineKillSwitch"))
							{
								retVal = SPSecurity.ProcessApplicationPool;
								if (string.IsNullOrEmpty(retVal))
								{
									ULS.SendTraceTag(24381533U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppPool name extracted from the command line is empty.");
								}
								else
								{
									ULS.SendTraceTag(24381534U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Returning AppPool name [{0}] extracted from the command line.", new object[] { retVal });
								}
							}
						}
						else
						{
							SPUtility._ApplicationPoolName = retVal;
							if (!SPKillSwitch.IsActivated(SPUtility._AppPoolNameFromCmdlineKillSwitch, "08/10/2017", "SPEED_SPUtil_AppPoolNameFromCmdlineKillSwitch") && !string.Equals(retVal, SPSecurity.ProcessApplicationPool, StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(24381535U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppPool name from APP_POOL_ID environment variable [{0}] does not match the name extracted from the command line [{1}].", new object[]
								{
									retVal,
									SPSecurity.ProcessApplicationPool
								});
							}
						}
					}
				});
			}
			return retVal;
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x001B73E8 File Offset: 0x001B55E8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public static SecureString GetV3SecurePassword(SPProcessIdentity pi)
		{
			return pi.V3SecurePassword();
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x001B73F0 File Offset: 0x001B55F0
		internal static void BuildExtendedRelatedFieldsData(SPWeb web, List<SPRelatedFieldExtendedData> extendedDataList, SPRelatedFieldCollection relatedFields, bool bNeverAppendFieldTitle)
		{
			Dictionary<Guid, List<SPRelatedField>> dictionary = new Dictionary<Guid, List<SPRelatedField>>();
			foreach (object obj in relatedFields)
			{
				SPRelatedField sprelatedField = (SPRelatedField)obj;
				List<SPRelatedField> list;
				if (dictionary.ContainsKey(sprelatedField.ListId))
				{
					list = dictionary[sprelatedField.ListId];
				}
				else
				{
					list = new List<SPRelatedField>();
					dictionary.Add(sprelatedField.ListId, list);
				}
				list.Add(sprelatedField);
			}
			foreach (List<SPRelatedField> list2 in dictionary.Values)
			{
				if (list2.Count == 1)
				{
					SPRelatedField sprelatedField2 = list2[0];
					SPRelatedFieldExtendedData relatedFieldData = SPRelatedFieldExtendedData.GetRelatedFieldData(web.Site, web, sprelatedField2, false);
					if (relatedFieldData != null)
					{
						extendedDataList.Add(relatedFieldData);
					}
				}
				else
				{
					foreach (SPRelatedField sprelatedField3 in list2)
					{
						SPRelatedFieldExtendedData relatedFieldData2 = SPRelatedFieldExtendedData.GetRelatedFieldData(web.Site, web, sprelatedField3, !bNeverAppendFieldTitle);
						if (relatedFieldData2 != null)
						{
							extendedDataList.Add(relatedFieldData2);
						}
					}
				}
			}
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x001B7554 File Offset: 0x001B5754
		internal static string GetCascadeDeleteWarningMessage(SPRelatedFieldCollection cascadeDeleteRelatedFields, SPWeb web)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<SPRelatedFieldExtendedData> list = new List<SPRelatedFieldExtendedData>();
			SPUtility.BuildExtendedRelatedFieldsData(web, list, cascadeDeleteRelatedFields, true);
			if (list.Count > 0)
			{
				Guid guid = list[0].ListId;
				stringBuilder.Append(list[0].ResolvedListTitle);
				for (int i = 1; i < list.Count; i++)
				{
					if (list[i].ListId != guid)
					{
						guid = list[i].ListId;
						stringBuilder.Append(", ");
						stringBuilder.Append(list[i].ResolvedListTitle);
					}
				}
				if (web.Site.WebApplication.RecycleBinEnabled)
				{
					return SPResource.GetString("CascadeRecycleWarningMessage", new object[] { stringBuilder.ToString() });
				}
				return SPResource.GetString("CascadeDeleteWarningMessage", new object[] { stringBuilder.ToString() });
			}
			else
			{
				if (web.Site.WebApplication.RecycleBinEnabled)
				{
					return SPResource.GetString("CascadeRecycleWarningMessageGeneric", new object[0]);
				}
				return SPResource.GetString("CascadeDeleteWarningMessageGeneric", new object[0]);
			}
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x001B7676 File Offset: 0x001B5876
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPResourcePath ConcatUrls(SPResourcePath firstPath, SPResourcePath secondPath)
		{
			return SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(firstPath), SPResourcePath.GetDecodedUrlOrDefault(secondPath)));
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x001B768E File Offset: 0x001B588E
		public static string ConcatUrls(string firstPart, string secondPart)
		{
			return SPUrlUtility.CombineUrl(firstPart, secondPart);
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x001B7698 File Offset: 0x001B5898
		internal static string CustomXslsForFolder(string folder, string matchingFiles, string excludeFile, string customXsls)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(folder);
			FileInfo[] files = directoryInfo.GetFiles(matchingFiles);
			foreach (FileInfo fileInfo in files)
			{
				if (!string.Equals(fileInfo.Name, excludeFile, StringComparison.OrdinalIgnoreCase))
				{
					if (string.IsNullOrEmpty(customXsls))
					{
						customXsls = fileInfo.Name;
					}
					else
					{
						customXsls = customXsls + ";" + fileInfo.Name;
					}
				}
			}
			return customXsls;
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x001B7704 File Offset: 0x001B5904
		internal static string CustomXsls()
		{
			string text = string.Concat(new object[]
			{
				SPUtility.GetLayoutsSetupPath(),
				Path.DirectorySeparatorChar,
				"xsl",
				Path.DirectorySeparatorChar
			});
			string text2 = string.Empty;
			text2 = SPUtility.CustomXslsForFolder(text, "fldtypes*.xsl", "fldtypes.xsl", text2);
			return SPUtility.CustomXslsForFolder(text, "vwstyles*.xsl", "vwstyles.xsl", text2);
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x001B7774 File Offset: 0x001B5974
		internal static bool IsValidCompatibilityLevel(int compatibilityLevel)
		{
			return 15 == compatibilityLevel || 14 == compatibilityLevel;
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x001B7782 File Offset: 0x001B5982
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static int GetDefaultCompatibilityLevel(SPWebApplication webApp, SPSiteSubscription siteSubscription)
		{
			if (siteSubscription != null)
			{
				return SPTenantAdmin.GetEffectiveCompatibilityRange(webApp, siteSubscription).DefaultCompatibilityLevel;
			}
			if (null == webApp)
			{
				return 15;
			}
			return webApp.CompatibilityRange.DefaultCompatibilityLevel;
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x001B77AC File Offset: 0x001B59AC
		internal static X509Certificate2 FindCertificateByThumbprint(StoreName storeName, string certificateThumbprint)
		{
			if (string.IsNullOrEmpty(certificateThumbprint))
			{
				throw new ArgumentNullException("certificateThumbprint");
			}
			X509Store x509Store = null;
			X509Certificate2 x509Certificate = null;
			try
			{
				x509Store = new X509Store(storeName, StoreLocation.LocalMachine);
				x509Store.Open(OpenFlags.ReadOnly);
				X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByThumbprint, certificateThumbprint, false);
				if (x509Certificate2Collection != null && x509Certificate2Collection.Count == 1)
				{
					x509Certificate = new X509Certificate2(x509Certificate2Collection[0]);
				}
			}
			catch (CryptographicException)
			{
			}
			finally
			{
				if (x509Store != null)
				{
					x509Store.Close();
				}
			}
			return x509Certificate;
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x001B7838 File Offset: 0x001B5A38
		internal static bool IsSaveConflictHresult(int hr)
		{
			return hr == -2130575339 || hr == -2130575305 || hr == -2147023746;
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x001B7864 File Offset: 0x001B5A64
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool IsSaveConflictException(Exception ex)
		{
			int num;
			return SPUtility.IsSaveConflictException(ex, out num);
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x001B787C File Offset: 0x001B5A7C
		internal static bool IsSaveConflictException(Exception ex, out int hrErr)
		{
			if (ex == null)
			{
				throw new ArgumentNullException("ex");
			}
			int num = 0;
			hrErr = 0;
			if (ex is SPException)
			{
				num = (ex as SPException).ErrorCode;
			}
			else if (ex is COMException)
			{
				num = (ex as ExternalException).ErrorCode;
			}
			bool flag = SPUtility.IsSaveConflictHresult(num);
			if (!flag && ex.InnerException != null)
			{
				flag = SPUtility.IsSaveConflictException(ex.InnerException, out num);
			}
			if (flag)
			{
				hrErr = num;
			}
			return flag;
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x001B78F0 File Offset: 0x001B5AF0
		internal static bool ExcludedFromPartialRendering(Page page, Control control)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			ScriptManager current = ScriptManager.GetCurrent(page);
			if (current != null && current.IsInAsyncPostBack)
			{
				UpdatePanel containerUpdatePanel = SPUtility.GetContainerUpdatePanel(page, control);
				return containerUpdatePanel != null && !containerUpdatePanel.IsInPartialRendering;
			}
			return false;
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x001B7944 File Offset: 0x001B5B44
		private static UpdatePanel GetContainerUpdatePanel(Page page, Control control)
		{
			if (control == null || page == null)
			{
				return null;
			}
			Control control2 = control;
			while (control2 != null && control2 != page.Form)
			{
				UpdatePanel updatePanel = control2 as UpdatePanel;
				if (updatePanel != null)
				{
					return updatePanel;
				}
				control2 = control2.Parent;
			}
			return null;
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x001B7980 File Offset: 0x001B5B80
		internal static string RemoveXmlAttributeWithNameAndValueFromFirstNode(string sourceXml, string nodeName, string attributeNameAndValue)
		{
			int num = -1;
			int num2 = -1;
			SPUtility.GetIndexBoundsOfFirstXmlNode(sourceXml, nodeName, out num, out num2);
			if (-1 == num || -1 == num2)
			{
				return sourceXml;
			}
			string text = string.Format(CultureInfo.InvariantCulture, " {0}", new object[] { attributeNameAndValue });
			int num3 = sourceXml.IndexOf(text, 0, num2 + 1, StringComparison.Ordinal);
			if (-1 != num3)
			{
				return sourceXml.Substring(0, num3) + sourceXml.Substring(num3 + text.Length);
			}
			return sourceXml;
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x001B79F8 File Offset: 0x001B5BF8
		internal static string RemoveXmlAttributeWithNameFromFirstNode(string sourceXml, string nodeName, string attributeName)
		{
			int num = -1;
			int num2 = -1;
			SPUtility.GetIndexBoundsOfFirstXmlNode(sourceXml, nodeName, out num, out num2);
			if (-1 == num || -1 == num2)
			{
				return sourceXml;
			}
			string text = string.Format(CultureInfo.InvariantCulture, " {0}=", new object[] { attributeName });
			int num3 = sourceXml.IndexOf(text, 0, num2 + 1, StringComparison.Ordinal);
			if (-1 != num3)
			{
				int num4 = sourceXml.IndexOf("\"", num3, num2 + 1 - num3, StringComparison.Ordinal);
				if (-1 != num4)
				{
					int num5 = sourceXml.IndexOf("\"", num4 + 1, num2 + 1 - (num4 + 1), StringComparison.Ordinal);
					if (-1 != num5)
					{
						return sourceXml.Substring(0, num3) + sourceXml.Substring(num5 + 1);
					}
				}
			}
			return sourceXml;
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x001B7AA4 File Offset: 0x001B5CA4
		internal static string AddXmlAttributeToFirstNode(string sourceXml, string nodeName, string attributeNameValue)
		{
			int num = -1;
			int num2 = -1;
			SPUtility.GetIndexBoundsOfFirstXmlNode(sourceXml, nodeName, out num, out num2);
			if (-1 == num || -1 == num2)
			{
				return sourceXml;
			}
			string text = string.Format(CultureInfo.InvariantCulture, " {0}", new object[] { attributeNameValue });
			return sourceXml.Substring(0, num2) + text + sourceXml.Substring(num2);
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x001B7AFC File Offset: 0x001B5CFC
		private static void GetIndexBoundsOfFirstXmlNode(string sourceXml, string nodeName, out int indexStartOfNode, out int indexEndOfNode)
		{
			indexStartOfNode = -1;
			indexEndOfNode = -1;
			string text = string.Format(CultureInfo.InvariantCulture, "<{0} ", new object[] { nodeName });
			int num = sourceXml.IndexOf(text, 0, sourceXml.Length, StringComparison.Ordinal);
			if (-1 == num)
			{
				return;
			}
			int num2 = sourceXml.IndexOf(">", num, sourceXml.Length - num, StringComparison.Ordinal);
			int num3 = sourceXml.IndexOf("/>", num, sourceXml.Length - num, StringComparison.Ordinal);
			if (-1 == num2 && -1 == num3)
			{
				return;
			}
			int num4;
			if (-1 == num3)
			{
				num4 = num2;
			}
			else if (-1 == num2)
			{
				num4 = num3;
			}
			else if (num3 < num2)
			{
				num4 = num3;
			}
			else
			{
				num4 = num2;
			}
			indexStartOfNode = num;
			indexEndOfNode = num4;
		}

		// Token: 0x06001A6E RID: 6766 RVA: 0x001B7BA4 File Offset: 0x001B5DA4
		internal static bool IsReservedListName(string listName)
		{
			if (string.IsNullOrEmpty(listName))
			{
				return false;
			}
			foreach (string text in SPUtility.GlobalListNames)
			{
				if (string.Compare(text, listName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x001B7BE4 File Offset: 0x001B5DE4
		internal static bool IsGlobalList(string listName)
		{
			return SPUtility.s_globalList.Contains(listName);
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x001B7BF1 File Offset: 0x001B5DF1
		internal static bool IsGroupWeb(SPWeb web)
		{
			return web != null && null != web.Features[Guid.Parse("25C934E9-FAF5-49FD-9BB5-4EEB1571EF64")];
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x001B7C14 File Offset: 0x001B5E14
		internal static void ConfigServiceHostIfClaimsAuth(ServiceHost serviceHost)
		{
			if (serviceHost == null)
			{
				throw new ArgumentNullException("serviceHost");
			}
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				Uri contextUri = SPAlternateUrl.ContextUri;
				string text = ((contextUri == null) ? string.Empty : contextUri.OriginalString);
				ULS.SendTraceTag(2151951U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The context uri in ConfigServiceHostIfClaimsAuth is {0}", new object[] { text });
				SPWebApplication spwebApplication;
				SPUrlZone spurlZone;
				SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(contextUri, false, out spwebApplication, out spurlZone);
				if (!(spwebApplication != null) || settingsForContext == null)
				{
					ULS.SendTraceTag(2126230U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Either the web application or the SPIisSettings Object for url '{0}' could not be found when configuring the service host.", new object[] { text });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "WebApplicationLookupFailed", new object[] { text }));
				}
				if (settingsForContext.ClaimsAuthenticationEnabled)
				{
					Microsoft.IdentityModel.Configuration.ServiceConfiguration serviceConfiguration = new Microsoft.IdentityModel.Configuration.ServiceConfiguration();
					serviceConfiguration.SaveBootstrapTokens = true;
					SPSaml11BaseTokenHandler spsaml11BaseTokenHandler = new SPSaml11BaseTokenHandler();
					serviceConfiguration.SecurityTokenHandlers.AddOrReplace(spsaml11BaseTokenHandler);
					serviceConfiguration.CertificateValidator = SPCertificateValidator.Default;
					serviceConfiguration.CertificateValidationMode = X509CertificateValidationMode.Custom;
					FederatedServiceCredentials.ConfigureServiceHost(serviceHost, serviceConfiguration);
					serviceHost.Authorization.ServiceAuthorizationManager = new CustomServiceAuthorizationManager();
					return;
				}
			}
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x001B7D48 File Offset: 0x001B5F48
		internal static bool IsClaimsWindowsUser()
		{
			IClaimsIdentity claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity;
			if (claimsIdentity != null && claimsIdentity.IsAuthenticated)
			{
				Microsoft.IdentityModel.Claims.Claim singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.IdentityProvider);
				return SPClaim.EqualClaimValues(singleClaim.Value, SPIdentityProviderTypes.Windows);
			}
			return false;
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x001B7D94 File Offset: 0x001B5F94
		public static string GetShortGuid(Guid value)
		{
			StringBuilder stringBuilder = new StringBuilder(Convert.ToBase64String(value.ToByteArray()));
			stringBuilder.Replace('+', '-');
			stringBuilder.Replace('/', '_');
			return stringBuilder.ToString(0, 22);
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x001B7DD4 File Offset: 0x001B5FD4
		public static Guid GetGuidFromShortGuid(string shortGuid)
		{
			if (string.IsNullOrEmpty(shortGuid))
			{
				return Guid.Empty;
			}
			if (shortGuid.Length != 22)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1578714U, ULSCat.msoulscat_WSS_General, "shortGuid", typeof(ArgumentException));
			}
			StringBuilder stringBuilder = new StringBuilder(shortGuid);
			stringBuilder.Replace('-', '+');
			stringBuilder.Replace('_', '/');
			stringBuilder.Append("==");
			return new Guid(Convert.FromBase64String(stringBuilder.ToString()));
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x001B7E50 File Offset: 0x001B6050
		public static bool TryGetGuidFromShortGuid(string shortGuid, out Guid guid)
		{
			guid = Guid.Empty;
			try
			{
				guid = SPUtility.GetGuidFromShortGuid(shortGuid);
			}
			catch (Exception)
			{
				guid = Guid.Empty;
				return false;
			}
			return true;
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x001B7E9C File Offset: 0x001B609C
		internal static bool TryGetGuidFromShortOrFull(string guidString, out Guid guid)
		{
			guid = Guid.Empty;
			if (string.IsNullOrEmpty(guidString))
			{
				return false;
			}
			if (guidString.Length == 22)
			{
				return SPUtility.TryGetGuidFromShortGuid(guidString, out guid);
			}
			return Guid.TryParse(guidString, out guid);
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x001B7ED8 File Offset: 0x001B60D8
		internal static string ValidateDomainName(string domainName, int padding)
		{
			char[] array = new char[] { '.', ' ', '-' };
			if (string.IsNullOrEmpty(domainName))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(885859U, ULSCat.msoulscat_WSS_General, "ValidateDomainNameVerbiage", new object[0]);
			}
			string text = domainName.Trim(array);
			if (string.IsNullOrEmpty(text))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(885888U, ULSCat.msoulscat_WSS_General, "ValidateDomainNameVerbiage", new object[0]);
			}
			int length = text.Length;
			int num = 255 - padding;
			if (num < length)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(885889U, ULSCat.msoulscat_WSS_General, "ValidateDomainNameVerbiage", new object[] { num.ToString(CultureInfo.CurrentCulture) });
			}
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if ('.' != c && '-' != c && !char.IsLetterOrDigit(text[i]))
				{
					SPUtility.ThrowSPExceptionWithTraceTag(885890U, ULSCat.msoulscat_WSS_General, "ContainsIllegalChar", new object[]
					{
						text,
						text[i]
					});
				}
			}
			return text;
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x001B7FF0 File Offset: 0x001B61F0
		internal static bool CanInstallApps()
		{
			AppManagementService local = AppManagementService.Local;
			if (null == local)
			{
				SPUtility.TraceMessageFromResourceWithTraceTag(0U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AppManagementServiceNotAvailable", null);
				return false;
			}
			if (string.IsNullOrEmpty(local.AppDomain))
			{
				SPUtility.TraceMessageFromResourceWithTraceTag(0U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AppDomainNotConfigured", null);
				return false;
			}
			if (SPSiteSubscriptionSettingsManager.Local == null)
			{
				SPUtility.TraceMessageFromResourceWithTraceTag(885893U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SubscriptionSettingsNotConfigured", null);
				return false;
			}
			return true;
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x001B8066 File Offset: 0x001B6266
		internal static bool CanInstallAppsInSite(SPSite site)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(885894U, ULSCat.msoulscat_WSS_AppDeployment, "site", typeof(ArgumentNullException));
			}
			return SPUtility.CanInstallApps() && SPUtility.IsValidAppInstallationConfiguration(site);
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x001B80A0 File Offset: 0x001B62A0
		internal static bool IsValidAppInstallationConfiguration(SPSite site)
		{
			AppManagementServiceApplicationProxy appManagementServiceApplicationProxy = null;
			SPServiceContext context = SPServiceContext.GetContext(site);
			if (context != null)
			{
				appManagementServiceApplicationProxy = AppManagementServiceApplicationProxy.GetProxy(context);
			}
			if (appManagementServiceApplicationProxy == null || appManagementServiceApplicationProxy.Status != SPObjectStatus.Online)
			{
				SPUtility.TraceMessageFromResourceWithTraceTag(0U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AppManagementServiceApplicationProxyNotAvailable", new object[] { site.Url });
				return false;
			}
			SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier;
			if (site.SiteSubscription == null)
			{
				spsiteSubscriptionIdentifier = SPSiteSubscriptionIdentifier.Default;
			}
			else
			{
				spsiteSubscriptionIdentifier = site.SiteSubscription.Id;
			}
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(spsiteSubscriptionIdentifier);
			if (!settings.MetadataExists)
			{
				SPUtility.TraceMessageFromResourceWithTraceTag(885895U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPSiteSubscriptionMetadataForSiteNotFound", new object[] { site.Url });
				return false;
			}
			return true;
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x001B815C File Offset: 0x001B635C
		[ClientCallable]
		public static List<SPListItem> LocalizeWebPartGallery(SPListItemCollection items)
		{
			if (items == null || !items.List.IsCatalog_Client || items.List.BaseTemplate != SPListTemplateType.WebPartCatalog)
			{
				throw new ArgumentException();
			}
			List<SPListItem> list = new List<SPListItem>(items.Count);
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				splistItem["Title"] = SPUtility.GetLocalizedString((string)splistItem["Title"], null, (uint)Thread.CurrentThread.CurrentUICulture.LCID);
				splistItem["Group"] = SPUtility.GetLocalizedString((string)splistItem["Group"], null, (uint)Thread.CurrentThread.CurrentUICulture.LCID);
				list.Add(splistItem);
			}
			return list;
		}

		// Token: 0x06001A7C RID: 6780 RVA: 0x001B8320 File Offset: 0x001B6520
		internal static void ModifyHtmlTagAttribute(string tagName, string attributeName, string cssStr, Page p)
		{
			if (p != null)
			{
				p.PreRenderComplete += delegate(object sender, EventArgs e)
				{
					Func<HtmlGenericControl, bool> func = (HtmlGenericControl hgc) => hgc.TagName == tagName;
					HtmlGenericControl htmlGenericControl = null;
					MasterPage masterPage = null;
					masterPage = p.Master;
					while (htmlGenericControl == null && masterPage != null)
					{
						try
						{
							htmlGenericControl = masterPage.Controls.OfType<HtmlGenericControl>().Single<HtmlGenericControl>(func);
						}
						catch (Exception)
						{
						}
						masterPage = masterPage.Controls.OfType<MasterPage>().ElementAtOrDefault<MasterPage>(0);
					}
					if (htmlGenericControl != null)
					{
						htmlGenericControl.Attributes.Add(attributeName, string.IsNullOrEmpty(htmlGenericControl.Attributes[attributeName]) ? cssStr : (htmlGenericControl.Attributes[attributeName] + " " + cssStr));
					}
				};
			}
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x001B8378 File Offset: 0x001B6578
		internal static SPHtmlTag GetSPHtmlTag(Page p)
		{
			SPHtmlTag sphtmlTag = null;
			if (p != null)
			{
				MasterPage masterPage = p.Master;
				while (sphtmlTag == null && masterPage != null)
				{
					sphtmlTag = masterPage.FindControl("SPHtmlTag") as SPHtmlTag;
					masterPage = masterPage.Controls.OfType<MasterPage>().ElementAtOrDefault<MasterPage>(0);
				}
			}
			return sphtmlTag;
		}

		// Token: 0x06001A7E RID: 6782 RVA: 0x001B83BD File Offset: 0x001B65BD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPAppLicense GetTopEntitlement(SPAppLicenseCollection entitlements)
		{
			return SPUtility.GetTopEntitlement(entitlements, false);
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x001B83C8 File Offset: 0x001B65C8
		internal static SPAppLicense GetTopEntitlement(SPAppLicenseCollection entitlements, bool ignoreTestLicense)
		{
			if (entitlements == null)
			{
				throw new ArgumentNullException("entitlements");
			}
			SPAppLicense spappLicense = null;
			foreach (SPAppLicense spappLicense2 in entitlements)
			{
				if (!spappLicense2.IsTestLicense || !ignoreTestLicense)
				{
					if (spappLicense == null)
					{
						spappLicense = spappLicense2;
					}
					else
					{
						byte b2;
						byte b = (b2 = 0);
						b2 |= (spappLicense.IsLicenseExpired ? 0 : 8);
						b |= (spappLicense2.IsLicenseExpired ? 0 : 8);
						b2 |= (spappLicense.IsTokenExpired ? 0 : 4);
						b |= (spappLicense2.IsTokenExpired ? 0 : 4);
						b2 |= ((spappLicense.LicenseTypeRank <= spappLicense2.LicenseTypeRank) ? 2 : 0);
						b |= ((spappLicense2.LicenseTypeRank <= spappLicense.LicenseTypeRank) ? 2 : 0);
						int num = spappLicense2.LicenseAcquisitionDate.CompareTo(spappLicense.LicenseAcquisitionDate);
						b |= ((num > 0) ? 1 : 0);
						b2 |= ((num < 0) ? 1 : 0);
						spappLicense = ((b > b2) ? spappLicense2 : spappLicense);
					}
				}
			}
			return spappLicense;
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x001B84F0 File Offset: 0x001B66F0
		[ClientCallableMethod(Name = "GetAppLicenseInformation", OperationType = OperationType.Read)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPAppLicenseCollection GetAppLicenseInformation(Guid productId)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SPWebUnavailable", new object[0]));
			}
			contextWeb.CheckPermissions(SPBasePermissions.ViewPages);
			SPAppLicenseManager spappLicenseManager = new SPAppLicenseManager(contextWeb);
			if (SPAppRequestContext.Current == null || SPAppRequestContext.Current.AppIdentifier == null)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentCulture, "SPAppContextUnavailable", new object[0])), false);
			}
			return spappLicenseManager.CheckLicense(productId, SPAppRequestContext.Current.AppIdentifier);
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x001B8580 File Offset: 0x001B6780
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(Name = "ImportAppLicense")]
		public static void ImportAppLicense(string licenseTokenToImport, string contentMarket, string billingMarket, string appName, Uri iconUrl, string providerName, int appSubtype)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(2132195U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "ImportAppLicense API call is made to an unavailable web.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SPWebUnavailable", new object[0]));
			}
			if (!contextWeb.UserIsSiteAdmin)
			{
				ULS.SendTraceTag(2134016U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "ImportAppLicense API can only be called by site collection administrators.");
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
			SPAppLicenseManager spappLicenseManager = new SPAppLicenseManager(contextWeb);
			XElement xelement = null;
			SPAppLicense spappLicense = null;
			RequestStatus requestStatus = RequestStatus.Malformed;
			if (!SPAppLicense.IsTestToken(licenseTokenToImport, out xelement))
			{
				OfficeProxy.VerifyEntitlement(contentMarket, licenseTokenToImport, out spappLicense, out requestStatus);
				if (requestStatus != RequestStatus.OK)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "LicenseTokenCannotBeValidatedError", new object[0]), "licenseTokenToImport");
				}
			}
			else
			{
				Guid deploymentId = spappLicenseManager.GetDeploymentId();
				licenseTokenToImport = SPAppLicense.InjectDeploymentId(xelement, deploymentId);
			}
			if (spappLicense == null)
			{
				spappLicense = SPAppLicense.CreateAppLicenseFromEntitlementToken(licenseTokenToImport, contentMarket, billingMarket, SPAppLicense.ExtractTokenElementFromXML(xelement));
			}
			spappLicenseManager.ImportLicense(spappLicense, contentMarket, billingMarket, appName, iconUrl, providerName, appSubtype);
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x001B8674 File Offset: 0x001B6874
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(Name = "GetAppLicenseDeploymentId", OperationType = OperationType.Read)]
		public static Guid GetAppLicenseDeploymentId()
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SPWebUnavailable", new object[0]));
			}
			if (!contextWeb.UserIsSiteAdmin)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
			SPAppLicenseManager spappLicenseManager = new SPAppLicenseManager(contextWeb);
			return spappLicenseManager.GetDeploymentId();
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x001B86CA File Offset: 0x001B68CA
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string GetMarketplaceServiceUrl()
		{
			return OfficeServiceUrls.BaseUrl;
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x001B86D1 File Offset: 0x001B68D1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string GetMarketplaceAppInfoQueryUrl()
		{
			return OfficeServiceUrls.AppInfoQueryUrl;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x001B86D8 File Offset: 0x001B68D8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool GetOfficeStoreAppsDefaultActivation(SPWeb web)
		{
			return OfficeExtensionSettingsBase.GetOfficeStoreSetting(web).AllowOfficeExtensionsFromMarketplace;
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x001B86E5 File Offset: 0x001B68E5
		[ClientCallableExceptionConstraint(FixedId = "argumentException", ErrorType = typeof(ArgumentException), Condition = "Thrown when the 'error' parameter is null or empty.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableExceptionConstraint(FixedId = "unauthorizedAccess", ErrorType = typeof(UnauthorizedAccessException), Condition = "Thrown if the web in context is not an appweb or app identity is not set.")]
		[ClientCallable]
		public static LogAppErrorResult LogCustomAppError([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string error)
		{
			return SPAppUsageUtility.LogCustomAppError(error);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x001B86ED File Offset: 0x001B68ED
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableExceptionConstraint(FixedId = "unauthorizedAccess", ErrorType = typeof(UnauthorizedAccessException), Condition = "Thrown if app context is not found.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentException", ErrorType = typeof(ArgumentException), Condition = "Thrown when the 'error' parameter is null or empty or productId parameter is empty.")]
		public static LogAppErrorResult LogCustomRemoteAppError([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] Guid productId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string error)
		{
			return SPAppUsageUtility.LogCustomRemoteAppError(productId, error);
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x001B86F6 File Offset: 0x001B68F6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string GetMasterPageOverride(HttpContext context)
		{
			if (context != null)
			{
				return HttpContext.Current.Request["MasterPageOverride"];
			}
			return null;
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x001B8711 File Offset: 0x001B6911
		public static string CurrentThemeFolderName
		{
			get
			{
				return "15";
			}
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x001B8718 File Offset: 0x001B6918
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal static void WriteStreamToResponse(Stream strm, HttpContext context, long offset, long cbLength)
		{
			SPHttpIOUtility.WriteStreamToResponse(strm, context, offset, cbLength);
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x001B8724 File Offset: 0x001B6924
		internal static void CheckFrameworkAndProcess()
		{
			Version version = Environment.Version;
			if (version.Major != 4)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "UnsupportedRuntimeVersion", new object[] { version.ToString() });
				ULS.SendTraceTag(1385886U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, @string);
				throw new PlatformNotSupportedException(@string);
			}
			if (!Environment.Is64BitProcess)
			{
				string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "UnsupportedProcess", new object[0]);
				ULS.SendTraceTag(1385887U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, string2);
				throw new PlatformNotSupportedException(string2);
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001A8C RID: 6796 RVA: 0x001B87B0 File Offset: 0x001B69B0
		internal static string LocalizedContextImagesRoot
		{
			get
			{
				return string.Concat(new string[]
				{
					"/",
					SPUtility.GetLayoutsFolder(SPUtility.ContextCompatibilityLevel),
					"/",
					Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
					"/images/"
				});
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x001B880E File Offset: 0x001B6A0E
		public static string DefaultSiteIconFileName
		{
			get
			{
				return "siteicon.png";
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001A8E RID: 6798 RVA: 0x001B8815 File Offset: 0x001B6A15
		public static string SquareSiteIconFileNameSmall
		{
			get
			{
				return "SharePointLogoSquare32.png";
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001A8F RID: 6799 RVA: 0x001B881C File Offset: 0x001B6A1C
		public static string SquareSiteIconFileNameMedium
		{
			get
			{
				return "SharePointLogoSquare48.png";
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001A90 RID: 6800 RVA: 0x001B8823 File Offset: 0x001B6A23
		public static string SquareSiteIconFileNameLarge
		{
			get
			{
				return "SharePointLogoSquare96.png";
			}
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x001B882A File Offset: 0x001B6A2A
		public static string GetThemedImageUrl(string originalUrl, string themeKey)
		{
			return SPUtility.GetThemedImageUrlCore(originalUrl, themeKey, true);
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x001B8834 File Offset: 0x001B6A34
		internal static string GetThemedImageUrlForGenericClient(string originalUrl, string themeKey)
		{
			return SPUtility.GetThemedImageUrlCore(originalUrl, themeKey, ThemingUtils.UseClientSideThemingWithoutProcessingFiles(null));
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x001B8844 File Offset: 0x001B6A44
		private static string GetThemedImageUrlCore(string originalUrl, string themeKey, bool clientSupportsTheming)
		{
			if (!string.IsNullOrEmpty(originalUrl) && !string.IsNullOrEmpty(themeKey))
			{
				if (clientSupportsTheming && ThemingUtils.UseClientSideTheming(null))
				{
					return SPUtility.GetImageUrlWithRevision(originalUrl) + "#ThemeKey=" + themeKey;
				}
				string themedCssFolderUrl = SPUtility.GetThemedCssFolderUrl();
				if (themedCssFolderUrl != null)
				{
					string themedImageFileName = SPUtility.GetThemedImageFileName(originalUrl, themeKey);
					if (SPContext.Current.Web.ThemedCssFolderUrl == null)
					{
						return SPUtility.GetImageUrlWithRevision(SPUrlUtility.CombineUrl(themedCssFolderUrl, themedImageFileName));
					}
					return SPUrlUtility.CombineUrl(themedCssFolderUrl, themedImageFileName);
				}
			}
			if (SPContext.Current.Web.ThemedCssFolderUrl == null)
			{
				return SPUtility.GetImageUrlWithRevision(originalUrl);
			}
			return originalUrl;
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x001B88D0 File Offset: 0x001B6AD0
		internal static string GetThemedCssFolderUrl()
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				SPWeb web = SPContext.Current.Web;
				SPUtility.ResolveThemeOverrideAndShareGenerated(out text2, out text3);
				if (!string.IsNullOrEmpty(text2))
				{
					bool flag = string.IsNullOrEmpty(text3) || text3.Equals("TRUE", StringComparison.OrdinalIgnoreCase);
					if (!text2.Equals("none", StringComparison.OrdinalIgnoreCase))
					{
						if (web.Site.CompatibilityLevel >= 15)
						{
							text = text2;
						}
						else
						{
							text = ThmxTheme.GetThemedStylesFolderUrl(flag, web, text2);
						}
					}
					else
					{
						text = null;
					}
				}
				else
				{
					text = web.ThemedCssFolderUrl;
				}
			}
			return text;
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x001B8964 File Offset: 0x001B6B64
		internal static string GetThemedImageFileName(string originalUrl, string themeKey)
		{
			if (string.IsNullOrEmpty(originalUrl) || themeKey == null)
			{
				throw new ArgumentException();
			}
			originalUrl = SPUtility.RemoveRevisionFromImageUrl(originalUrl);
			string text = SPUtility.GetUrlFileName(originalUrl);
			if (text.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
			{
				int num = originalUrl.LastIndexOf(text, StringComparison.OrdinalIgnoreCase);
				originalUrl = originalUrl.Insert(num + text.Length, ".png");
				text += ".png";
			}
			text = ThemingUtils.MaybeUpdateFileNameForThemedExtension(text);
			string text2 = originalUrl.ToUpperInvariant().Replace("THEMABLE/", string.Empty) + themeKey;
			uint hashCode = (uint)text2.GetHashCode();
			int num2 = text.LastIndexOf('.');
			if (-1 == num2)
			{
				return originalUrl;
			}
			SPWeb spweb = ((SPContext.Current == null) ? null : SPContext.Current.Web);
			string text3 = string.Empty;
			if (spweb != null)
			{
				text3 = "?ctag=" + spweb.ClientTag.ToString(CultureInfo.InvariantCulture);
			}
			return text.Insert(num2, "-" + hashCode.ToString("X", CultureInfo.InvariantCulture)) + text3;
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x001B8A7C File Offset: 0x001B6C7C
		internal static bool RenderDelta(HttpContext ctx)
		{
			return ctx != null && !DeltaPage.IsStartPage && !SPMobileUtility.IsMobilePageRequest(ctx, ctx.Request.Browser) && SPUtility.RenderDeltaInternal(ctx) && SPContext.Current.Web != null && SPContext.Current.Web.EnableMinimalDownload;
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x001B8ACC File Offset: 0x001B6CCC
		internal static bool IsMDSEnabled(HttpContext ctx)
		{
			return ctx != null && !DeltaPage.IsStartPage && !SPMobileUtility.IsMobilePageRequest(ctx, ctx.Request.Browser) && SPUtility.ContextCompatibilityLevel >= 15 && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.EnableMinimalDownload;
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x001B8B24 File Offset: 0x001B6D24
		internal static bool IsAppWebUrl1(Uri appWebUrl, bool verifyAppDomain)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			return SPUtility.IsAppWebUrl(appWebUrl, SPUtility.AppWebUrlParsing.None, ref text, ref text2, ref text3, ref text4, verifyAppDomain);
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x001B8B4C File Offset: 0x001B6D4C
		internal static bool IsAppWebUrl2(Uri appWebUrl, ref string appSiteDomainPrefix)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			return SPUtility.IsAppWebUrl(appWebUrl, SPUtility.AppWebUrlParsing.AppSiteDomainPrefix, ref appSiteDomainPrefix, ref text, ref text2, ref text3, true);
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x001B8B70 File Offset: 0x001B6D70
		internal static bool IsAppWebUrl3(Uri appWebUrl, ref string appWebDomainId)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			return SPUtility.IsAppWebUrl(appWebUrl, SPUtility.AppWebUrlParsing.AppWebDomainId, ref text, ref text2, ref text3, ref appWebDomainId, true);
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x001B8B94 File Offset: 0x001B6D94
		internal static bool IsAppWebUrl4(Uri appWebUrl, ref string appSiteDomainPrefix, ref string appWebDomainId)
		{
			string text = null;
			string text2 = null;
			return SPUtility.IsAppWebUrl(appWebUrl, SPUtility.AppWebUrlParsing.AppSiteDomainPrefix | SPUtility.AppWebUrlParsing.AppWebDomainId, ref appSiteDomainPrefix, ref text, ref text2, ref appWebDomainId, true);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x001B8BB4 File Offset: 0x001B6DB4
		internal static bool IsAppWebUrl(Uri appWebUrl, SPUtility.AppWebUrlParsing parseFlags, ref string appSiteDomainPrefix, ref string subscriptionName, ref string appSiteDomainId, ref string appWebDomainId, bool verifyAppDomain)
		{
			string host = appWebUrl.Host;
			int num = host.IndexOf('.');
			if (-1 == num || num + 1 >= host.Length)
			{
				return false;
			}
			if (verifyAppDomain && !SPUtility.IsConfiguredAppDomain(host.Substring(num + 1), appWebUrl.Port))
			{
				return false;
			}
			string text = host.Substring(0, num);
			return SPUtility.SplitAppWebDomainPrefix(text, parseFlags, ref appSiteDomainPrefix, ref subscriptionName, ref appSiteDomainId, ref appWebDomainId);
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x001B8C18 File Offset: 0x001B6E18
		internal static bool SplitAppWebDomainPrefix(string appWebDomainPrefix, SPUtility.AppWebUrlParsing parseFlags, ref string appSiteDomainPrefix, ref string subscriptionName, ref string appSiteDomainId, ref string appWebDomainId)
		{
			int num = appWebDomainPrefix.LastIndexOf('-');
			if (-1 == num)
			{
				return false;
			}
			bool flag = false;
			string text = appWebDomainPrefix;
			if (text.StartsWith("xn--", StringComparison.OrdinalIgnoreCase) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OdpIDN))
			{
				flag = true;
				text = UrlConverter.ConvertHostToUnicode(text, false);
				if (text == null)
				{
					ULS.SendTraceTag(5620485U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The app web domain prefix {0} failed to convert to unicode", new object[] { appWebDomainPrefix });
					throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
				}
				num = text.LastIndexOf('-');
				if (-1 == num)
				{
					return false;
				}
			}
			string text2 = text.Substring(num + 1);
			int length = text2.Length;
			if (14 == length)
			{
				if (!SPUtility.VerifyStringIsHex(14, text2))
				{
					return false;
				}
				if ((parseFlags & SPUtility.AppWebUrlParsing.AppSiteDomainPrefix) != SPUtility.AppWebUrlParsing.None)
				{
					appSiteDomainPrefix = text.Substring(0, text.Length - 8);
					if (flag)
					{
						appSiteDomainPrefix = UrlConverter.ConvertHostToAscii(appSiteDomainPrefix, false);
						if (appSiteDomainPrefix == null)
						{
							ULS.SendTraceTag(5620486U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The app site domain prefix {0} failed to convert to ascii", new object[] { appSiteDomainPrefix });
							throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
						}
					}
					if (SPUtility.AppWebUrlParsing.AppSiteDomainPrefix == parseFlags)
					{
						return true;
					}
				}
				if ((parseFlags & SPUtility.AppWebUrlParsing.AppSiteDomainId) != SPUtility.AppWebUrlParsing.None)
				{
					appSiteDomainId = text2.Substring(0, 6);
				}
				if ((parseFlags & SPUtility.AppWebUrlParsing.AppWebDomainId) != SPUtility.AppWebUrlParsing.None)
				{
					appWebDomainId = text2.Substring(6, 8);
				}
			}
			else
			{
				if (6 != length)
				{
					return false;
				}
				if (!SPUtility.VerifyStringIsHex(6, text2))
				{
					return false;
				}
				if ((parseFlags & SPUtility.AppWebUrlParsing.AppSiteDomainPrefix) != SPUtility.AppWebUrlParsing.None)
				{
					appSiteDomainPrefix = appWebDomainPrefix;
				}
				if ((parseFlags & SPUtility.AppWebUrlParsing.AppSiteDomainId) != SPUtility.AppWebUrlParsing.None)
				{
					appSiteDomainId = text2;
				}
			}
			if ((parseFlags & SPUtility.AppWebUrlParsing.SubscriptionName) != SPUtility.AppWebUrlParsing.None)
			{
				subscriptionName = text.Substring(0, num);
				if (flag)
				{
					string text3 = UrlConverter.ConvertHostToAscii(subscriptionName, false);
					if (text3 == null)
					{
						ULS.SendTraceTag(5620487U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The app site domain prefix {0} failed to convert to ascii", new object[] { text3 });
						throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
					}
					subscriptionName = text3;
				}
			}
			return true;
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x001B8DE4 File Offset: 0x001B6FE4
		internal static bool SplitAppSiteDomainPrefix(string appSiteDomainPrefix, ref string subscriptionName, ref string appSiteDomainId)
		{
			string text = null;
			string text2 = null;
			return SPUtility.SplitAppWebDomainPrefix(appSiteDomainPrefix, SPUtility.AppWebUrlParsing.SubscriptionName | SPUtility.AppWebUrlParsing.AppSiteDomainId, ref text, ref subscriptionName, ref appSiteDomainId, ref text2);
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x001B8E04 File Offset: 0x001B7004
		internal static bool IsConfiguredAppDomain(string strAppDomain, int port)
		{
			bool flag;
			SPAppDomain spappDomain;
			return SPUtility.IsConfiguredAppDomain(strAppDomain, port, out flag, out spappDomain);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x001B8E1C File Offset: 0x001B701C
		internal static bool IsConfiguredAppDomain(string strAppDomain, int port, out bool isFarmAppDomain, out SPAppDomain appDomain)
		{
			isFarmAppDomain = true;
			appDomain = null;
			AppManagementService local = AppManagementService.Local;
			if (null == local)
			{
				return false;
			}
			if (string.Compare(strAppDomain, local.AppDomain, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
			if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && SPFarm.Local != null)
			{
				SPAppDomain spappDomain = SPFarm.Local.AppDomainCollections.LookupAppDomain(strAppDomain);
				if (spappDomain != null)
				{
					if (spappDomain.Port != port)
					{
						Uri responseUri = spappDomain.Collection.WebApplication.GetResponseUri(spappDomain.UrlZone);
						if (responseUri.Port != port)
						{
							return false;
						}
					}
					isFarmAppDomain = false;
					appDomain = spappDomain;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x001B8EC0 File Offset: 0x001B70C0
		internal static bool HaveMatchingAuthSchemes(SPIisSettings iisSettings1, SPIisSettings iisSettings2)
		{
			if (iisSettings1.AuthenticationMode == iisSettings2.AuthenticationMode && iisSettings1.AuthorizationFlags == iisSettings2.AuthorizationFlags && iisSettings1.UseBasicAuthentication == iisSettings2.UseBasicAuthentication && iisSettings1.UseClaimsAuthentication == iisSettings2.UseClaimsAuthentication)
			{
				if (!iisSettings1.UseClaimsAuthentication)
				{
					return true;
				}
				if (iisSettings1.ClaimsAuthenticationProviders.Count<SPAuthenticationProvider>() == iisSettings2.ClaimsAuthenticationProviders.Count<SPAuthenticationProvider>())
				{
					SPWindowsAuthenticationProvider spwindowsAuthenticationProvider = null;
					SPFormsAuthenticationProvider spformsAuthenticationProvider = null;
					SPWindowsAuthenticationProvider spwindowsAuthenticationProvider2 = null;
					SPFormsAuthenticationProvider spformsAuthenticationProvider2 = null;
					List<string> list = new List<string>();
					bool flag = true;
					foreach (SPAuthenticationProvider spauthenticationProvider in iisSettings1.ClaimsAuthenticationProviders)
					{
						if (spauthenticationProvider.GetType() == typeof(SPWindowsAuthenticationProvider))
						{
							spwindowsAuthenticationProvider = (SPWindowsAuthenticationProvider)spauthenticationProvider;
						}
						else if (spauthenticationProvider.GetType() == typeof(SPFormsAuthenticationProvider))
						{
							spformsAuthenticationProvider = (SPFormsAuthenticationProvider)spauthenticationProvider;
						}
						else if (spauthenticationProvider.GetType() == typeof(SPTrustedAuthenticationProvider))
						{
							list.Add(((SPTrustedAuthenticationProvider)spauthenticationProvider).Name);
						}
					}
					foreach (SPAuthenticationProvider spauthenticationProvider2 in iisSettings2.ClaimsAuthenticationProviders)
					{
						if (spauthenticationProvider2.GetType() == typeof(SPWindowsAuthenticationProvider))
						{
							spwindowsAuthenticationProvider2 = (SPWindowsAuthenticationProvider)spauthenticationProvider2;
						}
						else if (spauthenticationProvider2.GetType() == typeof(SPFormsAuthenticationProvider))
						{
							spformsAuthenticationProvider2 = (SPFormsAuthenticationProvider)spauthenticationProvider2;
						}
						else if (spauthenticationProvider2.GetType() == typeof(SPTrustedAuthenticationProvider))
						{
							string name = ((SPTrustedAuthenticationProvider)spauthenticationProvider2).Name;
							if (!list.Contains(name))
							{
								flag = false;
							}
							list.Remove(name);
						}
					}
					bool flag2 = (spwindowsAuthenticationProvider == null && spwindowsAuthenticationProvider2 == null) || (spwindowsAuthenticationProvider != null && spwindowsAuthenticationProvider2 != null && spwindowsAuthenticationProvider.AllowAnonymous == spwindowsAuthenticationProvider2.AllowAnonymous && spwindowsAuthenticationProvider.AuthorizationFlags == spwindowsAuthenticationProvider2.AuthorizationFlags && spwindowsAuthenticationProvider.DisableKerberos == spwindowsAuthenticationProvider2.DisableKerberos && spwindowsAuthenticationProvider.UseBasicAuthentication == spwindowsAuthenticationProvider2.UseBasicAuthentication && spwindowsAuthenticationProvider.UseWindowsIntegratedAuthentication == spwindowsAuthenticationProvider2.UseWindowsIntegratedAuthentication);
					bool flag3 = (spformsAuthenticationProvider == null && spformsAuthenticationProvider2 == null) || (spformsAuthenticationProvider != null && spformsAuthenticationProvider2 != null && string.Equals(spformsAuthenticationProvider.RoleProvider, spformsAuthenticationProvider2.RoleProvider, StringComparison.Ordinal) && string.Equals(spformsAuthenticationProvider.MembershipProvider, spformsAuthenticationProvider2.MembershipProvider, StringComparison.Ordinal));
					flag = flag && list.Count == 0;
					if (flag2 && flag3 && flag)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x001B917C File Offset: 0x001B737C
		internal static bool VerifyStringIsHex(int count, string toVerify)
		{
			for (int i = 0; i < count; i++)
			{
				char c = toVerify[i];
				if (c < '0' || (c > '9' && c < 'A') || (c > 'F' && c < 'a') || c > 'f')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x001B91C0 File Offset: 0x001B73C0
		internal static string BuildAppSiteDomainPrefix(string subscriptionName, string appSiteDomainId)
		{
			if (string.IsNullOrEmpty(subscriptionName) || string.IsNullOrEmpty(appSiteDomainId))
			{
				return null;
			}
			if (!subscriptionName.StartsWith("xn--", StringComparison.OrdinalIgnoreCase) || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OdpIDN))
			{
				return subscriptionName + "-" + appSiteDomainId;
			}
			string text = UrlConverter.ConvertHostToUnicode(subscriptionName, false);
			if (text == null)
			{
				ULS.SendTraceTag(5620488U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "Subscription name {0} failed to convert to unicode", new object[] { subscriptionName });
				throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
			}
			string text2 = text + "-" + appSiteDomainId;
			string text3 = UrlConverter.ConvertHostToAscii(text2, false);
			if (text3 == null)
			{
				ULS.SendTraceTag(5620489U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The app site domain prefix {0} failed to convert to ascii", new object[] { text2 });
				throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
			}
			return text3;
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x001B92AC File Offset: 0x001B74AC
		internal static List<CssRegistrationRecord> OrderCss(List<CssRegistrationRecord> cssList)
		{
			List<CssRegistrationRecord> list = new List<CssRegistrationRecord>();
			List<CssRegistrationRecord> list2 = new List<CssRegistrationRecord>();
			foreach (CssRegistrationRecord cssRegistrationRecord in cssList)
			{
				int num = list.Count;
				foreach (CssRegistrationRecord cssRegistrationRecord2 in list)
				{
					if (cssRegistrationRecord2.After != null && Array.IndexOf<string>(cssRegistrationRecord2.After, cssRegistrationRecord.CssReference) != -1)
					{
						int num2 = list.IndexOf(cssRegistrationRecord2);
						if (num2 >= 0)
						{
							num = num2;
							break;
						}
					}
				}
				list.Insert(num, cssRegistrationRecord);
				List<CssRegistrationRecord> list3 = SPUtility.FixOrderedCssAfters(list, cssRegistrationRecord, null);
				if (list3 != null)
				{
					list = list3;
				}
				else
				{
					list.Remove(cssRegistrationRecord);
					list2.Add(cssRegistrationRecord);
				}
			}
			list.AddRange(list2);
			return list;
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x001B93AC File Offset: 0x001B75AC
		internal static List<CssRegistrationRecord> FixOrderedCssAfters(List<CssRegistrationRecord> orderedCssList, CssRegistrationRecord recordMoved, CssRegistrationRecord rootOriginal)
		{
			if (orderedCssList == null || recordMoved == null)
			{
				return null;
			}
			if (recordMoved == rootOriginal)
			{
				return null;
			}
			if (rootOriginal == null)
			{
				rootOriginal = recordMoved;
			}
			int num = orderedCssList.IndexOf(recordMoved);
			int num2 = recordMoved.After.Length;
			List<CssRegistrationRecord> list = new List<CssRegistrationRecord>();
			for (int i = num + 1; i < orderedCssList.Count; i++)
			{
				CssRegistrationRecord cssRegistrationRecord = orderedCssList[i];
				if (Array.IndexOf<string>(recordMoved.After, cssRegistrationRecord.CssReference) != -1)
				{
					num2--;
					list.Add(cssRegistrationRecord);
				}
				if (num2 == 0)
				{
					break;
				}
			}
			foreach (CssRegistrationRecord cssRegistrationRecord2 in list)
			{
				orderedCssList.Remove(cssRegistrationRecord2);
			}
			orderedCssList.InsertRange(num, list);
			foreach (CssRegistrationRecord cssRegistrationRecord3 in list)
			{
				orderedCssList = SPUtility.FixOrderedCssAfters(orderedCssList, cssRegistrationRecord3, rootOriginal);
				if (orderedCssList == null)
				{
					return null;
				}
			}
			return orderedCssList;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x001B94C0 File Offset: 0x001B76C0
		internal static bool IsSafeSetupPath(string input, bool allowExtChar)
		{
			if (!string.IsNullOrEmpty(input))
			{
				bool flag = false;
				foreach (char c in input)
				{
					if (!char.IsLetterOrDigit(c) && c != '\\' && c != '-' && c != '_' && c != ' ' && (c != '.' || flag) && (!allowExtChar || c < '\u007f'))
					{
						return false;
					}
					flag = '.' == c;
				}
			}
			return true;
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x001B9528 File Offset: 0x001B7728
		internal static string ConvertToLowercasePrintableASCII(CultureInfo culture, string value)
		{
			if (value == null)
			{
				return null;
			}
			value = value.ToLower(culture);
			Encoding encoding = Encoding.GetEncoding(20127, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
			byte[] bytes = encoding.GetBytes(value);
			if (bytes == null)
			{
				return string.Empty;
			}
			for (int i = 0; i < bytes.Length; i++)
			{
				if (bytes[i] < 32 || bytes[i] > 126)
				{
					throw new EncoderFallbackException(string.Format(CultureInfo.InvariantCulture, "Character 0x{0:x2} is not an ASCII printable character.", new object[] { bytes[i] }));
				}
			}
			return encoding.GetString(bytes);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x001B95B4 File Offset: 0x001B77B4
		private static bool TryModifyCurrentResponseForUnauthorizedMDSRequest(HttpContext context, Uri currentUri)
		{
			ULS.SendTraceTag(2429513U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPUtility.TrySendResponseForUnauthorizedMDSRequest: Start");
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (null == currentUri)
			{
				throw new ArgumentNullException("currentUri");
			}
			bool flag = false;
			try
			{
				ULS.SendTraceTag(2429514U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPUtility.TrySendResponseForUnauthorizedMDSRequest: calling SendResponseForUnauthorizedMDSRequest for input [Context.Url:'{0}'], [SPAlternateUrl:'{1}']", new object[]
				{
					context.Request.Url,
					SPAlternateUrl.ContextUri
				});
				DeltaPage.ModifyCurrentResponseForUnauthorizedMDSRequest(context, currentUri.AbsoluteUri);
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2429515U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPUtility.TrySendResponseForUnauthorizedMDSRequest: [currentLocation:{0}] throw an exception {1}", new object[] { currentUri, ex });
			}
			finally
			{
				ULS.SendTraceTag(2429516U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPUtility.TrySendResponseForUnauthorizedMDSRequest: End");
			}
			return flag;
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x001B96A4 File Offset: 0x001B78A4
		private static bool IsCurrentRequestInitialMDSStartPage()
		{
			ULS.SendTraceTag(2429517U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPUtility.IsInitialMDSStartPageRequest: Start");
			bool flag = false;
			try
			{
				flag = DeltaPage.IsCurrentRequestInitialMDSStartPage();
				ULS.SendTraceTag(2429518U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPUtility.IsInitialMDSStartPageRequest: Returning {0} for input [SPAlternateUrl:'{1}']", new object[]
				{
					flag,
					SPAlternateUrl.ContextUri
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2429519U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPUtility.IsInitialMDSStartPageRequest: throw an exception {0}", new object[] { ex });
			}
			finally
			{
				ULS.SendTraceTag(2429520U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPUtility.IsInitialMDSStartPageRequest: End");
			}
			return flag;
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x001B9764 File Offset: 0x001B7964
		internal static int GetNormalizedProductVersion(int productVersion)
		{
			switch (productVersion)
			{
			case 2:
			case 3:
			case 4:
				break;
			default:
				switch (productVersion)
				{
				case 12:
				case 14:
					return 14;
				case 13:
					break;
				default:
					if (productVersion == 60)
					{
						return 14;
					}
					break;
				}
				return productVersion;
			}
			return 14;
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x001B97A8 File Offset: 0x001B79A8
		internal static string GetUserFriendlyProductVersion(int normalizedProductVersion)
		{
			switch (normalizedProductVersion)
			{
			case 14:
				return "2010";
			case 15:
				return "2013";
			default:
				if (normalizedProductVersion >= 16 && normalizedProductVersion <= 20)
				{
					ULS.SendTraceWithCallStackTag(2446337U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Future version '{0}' has become reality! Give it a public name.", new object[] { normalizedProductVersion });
				}
				else
				{
					ULS.SendTraceWithCallStackTag(2446338U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unknown normalized product version '{0}'!", new object[] { normalizedProductVersion });
				}
				return SPResource.GetString("UnknownProductVersion", new object[0]);
			}
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x001B9840 File Offset: 0x001B7A40
		internal static string GetSymLinkTarget(string srcPath)
		{
			try
			{
				using (FileStream fileStream = global::System.IO.File.OpenRead(srcPath))
				{
					StringBuilder stringBuilder = new StringBuilder(256);
					SPKernel32.GetFinalPathNameByHandle(fileStream.SafeFileHandle.DangerousGetHandle(), stringBuilder, stringBuilder.Capacity, 0);
					return stringBuilder.ToString();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3508434U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPUtility.GetSymLinkTarget {0}: throw an exception {1}", new object[] { srcPath, ex.Message });
			}
			return string.Empty;
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x001B98F8 File Offset: 0x001B7AF8
		internal static IEnumerable<SPContentDatabase> GetAllContentDatabases(SPFarm farm)
		{
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(farm);
			return spwebServiceCollection.SelectMany<SPWebService, SPWebApplication>((SPWebService ws) => ws.WebApplications).SelectMany<SPWebApplication, SPContentDatabase>((SPWebApplication webApp) => webApp.ContentDatabases.OfType<SPContentDatabase>()).Distinct<SPContentDatabase>(SPUtility.contentDbEqualityComparer);
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x001B9977 File Offset: 0x001B7B77
		internal static IEnumerable<SPContentDatabase> GetAllProcessableContentDatabases(SPFarm farm)
		{
			return from db in SPUtility.GetAllContentDatabases(farm)
				where SPContentDatabaseLockManager.CanProcessContentDatabase(db)
				select db;
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x001B99B4 File Offset: 0x001B7BB4
		internal static IEnumerable<T> GetAllServiceApplicationProxies<T>(SPFarm farm) where T : SPServiceApplicationProxy
		{
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			return farm.ServiceProxies.Where<SPServiceProxy>((SPServiceProxy serviceProxy) => serviceProxy != null).SelectMany<SPServiceProxy, SPServiceApplicationProxy>((SPServiceProxy serviceProxy) => serviceProxy.ApplicationProxies).OfType<T>();
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x001B9A04 File Offset: 0x001B7C04
		internal static string GetCurrentUserLoginName(SPWeb web)
		{
			string text = string.Empty;
			if (web != null && web.CurrentUser != null)
			{
				text = web.CurrentUser.LoginName;
				if (web.Site.WebApplication.UseClaimsAuthentication && SPClaimProviderManager.IsEncodedClaim(text))
				{
					SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(text);
					if (spclaim != null)
					{
						text = spclaim.Value;
					}
				}
			}
			return text;
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x001B9A60 File Offset: 0x001B7C60
		internal static string EnsureDecodedUserLoginName(string loginName)
		{
			if (!string.IsNullOrEmpty(loginName) && SPClaimProviderManager.IsEncodedClaim(loginName))
			{
				SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(loginName);
				if (spclaim != null)
				{
					loginName = spclaim.Value;
				}
			}
			return loginName;
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x001B9A98 File Offset: 0x001B7C98
		internal static string GetUserIdentityForAppPermissions(SPWeb spWeb)
		{
			string text;
			if (spWeb != null)
			{
				if (spWeb.CurrentUser.UserToken.IsSystemAccount)
				{
					ULS.SendTraceTag(3526941U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The System Account cannot perform this action.");
					throw new InvalidOperationException(SPResource.GetString("AppLifecycleOM_FarmAccountCannotPerformThisAction", new object[0]));
				}
				text = spWeb.CurrentUser.LoginName;
			}
			else
			{
				IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
				if (claimsIdentityFromContext == null)
				{
					ULS.SendTraceTag(3526942U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "There is no claims identity. Please make sure the web application is configured to use Claims Authentication.");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoClaimsIdentity", new object[0]));
				}
				text = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(claimsIdentityFromContext.Name);
			}
			return text;
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x001B9B42 File Offset: 0x001B7D42
		internal static void GetGrooveBlockState(HttpRequest request, SPWeb web, out bool bBlockGroove, out bool bSoftBlockGroove)
		{
			bBlockGroove = false;
			bSoftBlockGroove = false;
			if (request == null || web == null || !SPUtility.IsGrooveClientRequest(request.UserAgent))
			{
				return;
			}
			if (web.Site.WebApplication.BlockGrooveSyncClient)
			{
				bBlockGroove = true;
			}
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x001B9B74 File Offset: 0x001B7D74
		internal static bool BlockGrooveFeatureEnabled()
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.BlockODBGroove);
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableBlockODBGroove))
			{
				flag = false;
			}
			else if (SPFarm.CheckFlag(ServerDebugFlags.EnableBlockODBGroove))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x001B9BBC File Offset: 0x001B7DBC
		internal static bool SoftBlockGrooveFeatureEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SoftBlockODBGroove);
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x001B9BD8 File Offset: 0x001B7DD8
		internal static void SetRteRenderingFlag()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Items["SPRteRendering"] = true;
			}
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x001B9C04 File Offset: 0x001B7E04
		internal static bool DenyPermMaskGroupIdEnabled()
		{
			SPFarm local = SPFarm.Local;
			bool flag = true;
			if (local != null)
			{
				ISet<int> serverDebugFlags = local.ServerDebugFlags;
				if (serverDebugFlags.Contains(26))
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x001B9C36 File Offset: 0x001B7E36
		internal static bool CheckTraceCacheFilter()
		{
			return SPUtilityInternal.IsUserAuthenticated || !SPAppRequestDiagnosticSettings.Local.ExcludeAnonymousFailuresInTraceCache;
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x001B9C50 File Offset: 0x001B7E50
		internal static string GetUsageEntryClientTag(HttpContext context)
		{
			if (context == null || context.Request == null)
			{
				ULS.SendTraceTag(5580865U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Invalid parameter: HttpContext context or context.Request is null.");
				return null;
			}
			string text = context.Request.Headers["X-ClientService-ClientTag"];
			if (string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(context.Request.Headers["X-MS-WF-RequestorId"]))
			{
				Guid guid;
				if (Guid.TryParse(context.Request.Headers["X-MS-WF-RequestorId"], out guid))
				{
					text = "MS-WF-REQ-" + SPUtility.GetShortGuid(guid);
				}
				else
				{
					text = "MS-WF-REQ-" + SPUtility.GetShortGuid(Guid.Empty);
				}
			}
			if (string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(context.Request.Headers["x-ms-gateway-serviceRoot"]))
			{
				text = context.Request.Headers["x-ms-gateway-serviceRoot"];
			}
			return text;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x001B9D3C File Offset: 0x001B7F3C
		internal static bool TryGetGridInformation(SPFarm farm, out string environmentType, out string environmentSubtype, out int networkId, out int farmId, out bool dogfoodFarmConnectedToProdAAD)
		{
			environmentType = null;
			environmentSubtype = null;
			networkId = 0;
			farmId = 0;
			dogfoodFarmConnectedToProdAAD = false;
			if (farm != null && farm.InitializationSettings != null)
			{
				environmentType = farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
				environmentSubtype = farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
				networkId = farm.InitializationSettings.GetValue<int>("GridNetworkId");
				farmId = farm.InitializationSettings.GetValue<int>("GridFarmId");
				dogfoodFarmConnectedToProdAAD = SPUtility.IsDogfoodFarmConnectedToProdAAD(farm);
				return true;
			}
			return false;
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x001B9DC0 File Offset: 0x001B7FC0
		internal static bool IsDogfoodFarmConnectedToProdAAD(SPFarm farm)
		{
			return false;
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x001B9DD0 File Offset: 0x001B7FD0
		internal static bool GetPropertyValueFromWebApplicationPropertyBag<T>(SPWebApplication webApplication, string key, out T propertyValue)
		{
			bool flag = false;
			propertyValue = default(T);
			if (webApplication.Properties != null && webApplication.Properties.ContainsKey(key) && webApplication.Properties[key] is T)
			{
				propertyValue = (T)((object)webApplication.Properties[key]);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x001B9E2C File Offset: 0x001B802C
		internal static bool GetPropertyValueFromPersistedObjectPropertyBag<T>(SPPersistedObject persistedObject, string key, out T propertyValue)
		{
			bool flag = false;
			propertyValue = default(T);
			if (persistedObject.Properties != null && persistedObject.Properties.ContainsKey(key) && persistedObject.Properties[key] is T)
			{
				propertyValue = (T)((object)persistedObject.Properties[key]);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x001B9E88 File Offset: 0x001B8088
		internal static string GetFunctionNameFromCallStackFlightOff(string callStack)
		{
			string text = null;
			if (!string.IsNullOrEmpty(callStack))
			{
				int[] array = new int[]
				{
					callStack.LastIndexOf("Microsoft.SharePoint", StringComparison.Ordinal),
					callStack.LastIndexOf("Microsoft.Office", StringComparison.Ordinal)
				};
				int num = -1;
				for (int i = 0; i < array.Length; i++)
				{
					if (num < array[i])
					{
						num = array[i];
					}
				}
				if (num != -1)
				{
					string text2 = callStack.Substring(num);
					int num2 = text2.IndexOf("\n", StringComparison.OrdinalIgnoreCase);
					if (num2 != -1)
					{
						text = text2.Substring(0, num2);
					}
					else
					{
						text = text2;
					}
				}
			}
			return text;
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x001B9F18 File Offset: 0x001B8118
		internal static string GetFunctionNameFromCallStackFlightOn(string callStack)
		{
			if (string.IsNullOrEmpty(callStack))
			{
				return null;
			}
			string text = null;
			Match match = Regex.Match(callStack, "([A-Z][A-z]*\\.)+(TransferToErrorPage|RedirectToErrorPage)\\(", RegexOptions.RightToLeft);
			if (match.Success)
			{
				callStack = callStack.Substring(match.Index);
			}
			match = Regex.Match(callStack, "\\sat\\s([A-Z][A-z]*\\.)+\\w+\\(", RegexOptions.Compiled);
			if (match.Success)
			{
				callStack = callStack.Substring(match.Index);
			}
			int[] array = new int[]
			{
				callStack.IndexOf("Microsoft.SharePoint", StringComparison.Ordinal),
				callStack.IndexOf("Microsoft.Office", StringComparison.Ordinal),
				callStack.IndexOf("Microsoft.Online", StringComparison.Ordinal)
			};
			int num = callStack.Length;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != -1 && num > array[i])
				{
					num = array[i];
				}
			}
			if (num != callStack.Length)
			{
				int num2 = callStack.IndexOf("\n", num, StringComparison.OrdinalIgnoreCase);
				if (num2 != -1)
				{
					text = callStack.Substring(num, num2 - num);
				}
				else
				{
					text = callStack.Substring(num);
				}
			}
			else if (match.Success)
			{
				num = 4;
				int num3 = callStack.IndexOf("\n", num, StringComparison.OrdinalIgnoreCase);
				if (num3 != -1)
				{
					text = callStack.Substring(num, num3 - num);
				}
				else
				{
					text = callStack.Substring(num);
				}
			}
			return text;
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x001BA04C File Offset: 0x001B824C
		internal static bool IsRequestToAuthPage(HttpContext context)
		{
			if (context == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(6128288U, ULSCat.msoulscat_WSS_Auth, "context", typeof(ArgumentNullException));
			}
			if (context.Request == null)
			{
				return false;
			}
			string filePath = context.Request.FilePath;
			if (SPUtility.StsStartsWith(filePath, "/_login/") || SPUtility.StsStartsWith(filePath, "/_forms/") || SPUtility.StsStartsWith(filePath, "/_trust/") || SPUtility.StsStartsWith(filePath, "/_windows/"))
			{
				ULS.SendTraceTag(6128289U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The request file path '{0}' is to an auth page.", new object[] { filePath });
				return true;
			}
			return false;
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x001BA0EC File Offset: 0x001B82EC
		internal static string GetIPAddress(HttpContext context)
		{
			if (context == null || context.Request == null)
			{
				return string.Empty;
			}
			string text = context.Request.Headers["X-FD-ClientIp"];
			if (string.IsNullOrEmpty(text))
			{
				text = context.Request.Headers["X-Forwarded-For"];
			}
			if (string.IsNullOrEmpty(text))
			{
				text = context.Request.ServerVariables["REMOTE_ADDR"];
			}
			if (text == null)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x001BA168 File Offset: 0x001B8368
		internal static bool ShouldRestrictUnmanagedSyncClient(HttpRequest request, SPWeb web, bool? isMac)
		{
			bool flag = false;
			if (request == null || web == null)
			{
				return flag;
			}
			if (web.SiteSubscriptionSettingsCache.CheckDomainJoined)
			{
				ULS.SendTraceTag(7153692U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Tenant enabled block sync client with SubscriptionID : {0} ", new object[] { web.Site.SafeSubScriptionId });
				string text = request.Headers["X-MachineId"];
				string text2 = request.Headers["X-MachineDomainInfo"];
				if (isMac != null && isMac.Value)
				{
					if (SPUtility.IsMacSyncBlocked(web))
					{
						ULS.SendTraceTag(9274826U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Blocked Mac Sync Client  SubscriptionID: {0}, DomainGuid: {1}, MachineID: {2}", new object[]
						{
							web.Site.SafeSubScriptionId,
							text2,
							text
						});
						SPUtility.WriteSyncClientRealiabilityLogs(SPUtility.SyncClientAuditLogs.Block_Sync_Client, TaggingUtilities.ReserveTag(9274827U), web, request);
						return true;
					}
					ULS.SendTraceTag(9274828U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Allowed Mac Sync Client  SubscriptionID: {0}, DomainGuid: {1}, MachineID: {2}", new object[]
					{
						web.Site.SafeSubScriptionId,
						text2,
						text
					});
					SPUtility.WriteSyncClientRealiabilityLogs(SPUtility.SyncClientAuditLogs.Allow_Sync_Client, TaggingUtilities.ReserveTag(9274829U), web, request);
					return false;
				}
				else
				{
					if (!SPUtility.CheckIsTrustedDomain(request, web))
					{
						ULS.SendTraceTag(7215250U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Blocked Sync Client  SubscriptionID: {0}, DomainGuid: {1}, MachineID: {2}", new object[]
						{
							web.Site.SafeSubScriptionId,
							text2,
							text
						});
						SPUtility.WriteSyncClientRealiabilityLogs(SPUtility.SyncClientAuditLogs.Block_Sync_Client, TaggingUtilities.ReserveTag(7206468U), web, request);
						return true;
					}
					ULS.SendTraceTag(7215251U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Allowed Sync Client  SubscriptionID: {0}, DomainGuid: {1}, MachineID: {2}", new object[]
					{
						web.Site.SafeSubScriptionId,
						text2,
						text
					});
					SPUtility.WriteSyncClientRealiabilityLogs(SPUtility.SyncClientAuditLogs.Allow_Sync_Client, TaggingUtilities.ReserveTag(7206469U), web, request);
					flag = false;
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x001BA358 File Offset: 0x001B8558
		internal static bool IsGrooveClientRequest(string userAgent)
		{
			bool flag = false;
			if (userAgent != null && userAgent.Contains("Microsoft Office SkyDrive Pro"))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x001BA37C File Offset: 0x001B857C
		internal static bool IsMacSyncBlocked(SPWeb web)
		{
			bool flag = true;
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(web.Site.SiteSubscription);
				if (!settings.TryGetProperty("BlockMacSync", out flag))
				{
					ULS.SendTraceTag(9274830U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Tenant has not yet set a value for BlockMacSync, defaulting to false per spec.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9274831U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Calling the subscription settings service failed. Site: {0} Subscription: {1} - {2}", new object[]
				{
					web.Site.ID,
					web.Site.SafeSubScriptionId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x001BA424 File Offset: 0x001B8624
		internal static bool CheckIsTrustedDomain(HttpRequest request, SPWeb web)
		{
			bool flag = false;
			bool flag2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Block_Sync", TaggingUtilities.ReserveTag(7153693U), TaggingUtilities.ReserveTag(7153694U), TaggingUtilities.ReserveTag(0U), SPLogType.Engagement, null))
			{
				if (request == null || web == null)
				{
					string text = "CheckIsTrustedDomain: Block Sync client: HttpRequest or web is null";
					ULS.SendTraceTag(7153695U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
					ULSEvent.eventBlockSyncClient_NullObject.Send(text);
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7153696U), text, null);
					flag2 = flag;
				}
				else
				{
					string text2 = request.Headers["X-MachineDomainInfo"];
					Guid guid;
					bool flag3 = Guid.TryParse(text2, out guid);
					if (string.IsNullOrEmpty(text2) && !flag3)
					{
						ULS.SendTraceTag(7215252U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Block Sync client: Domain information not in Header SubscriptionID: {0}", new object[] { web.Site.SafeSubScriptionId });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7153697U), "Blocking sync client as header missing domain info.", null);
						flag2 = flag;
					}
					else
					{
						List<Guid> trustedDomainList = SPUtility.GetTrustedDomainList(web);
						if (trustedDomainList.Count <= 0)
						{
							string text3 = string.Format(CultureInfo.InvariantCulture, "Block Sync client: Domain guid not configured in Subsettings SubscriptionID: {0}, HeaderGuid: {1}", new object[]
							{
								web.Site.SafeSubScriptionId,
								guid.ToString()
							});
							ULS.SendTraceTag(7215253U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text3);
							ULSEvent.eventBlockSyncClient_NoDomainGuid.Send(text3);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7153698U), "No Domain GUID", new Dictionary<string, object>
							{
								{
									"SiteSubscription",
									web.Site.SafeSubScriptionId
								},
								{ "HeaderGuid", guid }
							});
							flag2 = flag;
						}
						else
						{
							foreach (Guid guid2 in trustedDomainList)
							{
								if (guid.Equals(guid2))
								{
									ULS.SendTraceTag(7153699U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Allow Sync Client: Domain Match SubscriptionID : {0}, HeaderDomainGuid: {1}, Configured DomainGuid: {2} ", new object[]
									{
										web.Site.SafeSubScriptionId,
										guid.ToString(),
										guid2.ToString()
									});
									flag = true;
									break;
								}
							}
							spreliabilityMonitor.Success(new Dictionary<string, object>
							{
								{ "HeaderGuid", text2 },
								{
									"SubscriptionID",
									web.Site.SafeSubScriptionId
								}
							});
							flag2 = flag;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x001BA6F4 File Offset: 0x001B88F4
		internal static List<Guid> GetTrustedDomainList(SPWeb web)
		{
			string empty = string.Empty;
			List<Guid> list = new List<Guid>();
			if (web.Site.SiteSubscription == null)
			{
				ULS.SendTraceTag(7153728U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site subscription is null.");
				ULSEvent.eventBlockSyncClient_NullObject.Send("Site subscription is null.");
				return list;
			}
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(web.Site.SiteSubscription);
				if (settings == null)
				{
					return list;
				}
				if (settings.TryGetProperty("AllowedDomainListForSyncClient", out empty) && !string.IsNullOrEmpty(empty))
				{
					ULS.SendTraceTag(7215254U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fetected domain list {0} for subscription id {1}", new object[]
					{
						empty,
						web.Site.SafeSubScriptionId
					});
					return SPUtility.GetParsedGuidList(empty.Split(new char[] { ';' }), web.Site.SafeSubScriptionId);
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Calling the subscription settings service failed. Site: {0} Subscription: {1} - {2}", new object[]
				{
					web.Site.ID,
					web.Site.SafeSubScriptionId,
					ex.ToString()
				});
				ULS.SendTraceTag(7153729U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
				ULSEvent.eventBlockSyncClient_NullObject.Send(text);
			}
			return list;
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x001BA85C File Offset: 0x001B8A5C
		internal static List<Guid> GetParsedGuidList(string[] domainGuids, Guid id)
		{
			List<Guid> list = new List<Guid>();
			if (domainGuids.Length <= 0)
			{
				ULS.SendTraceTag(7215255U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Domain guid not set for subscription id {0}", new object[] { id });
				return list;
			}
			foreach (string text in domainGuids)
			{
				Guid guid;
				if (!Guid.TryParse(text, out guid))
				{
					ULS.SendTraceTag(7215256U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0} not valid guid, parsing failed for subscription id {1}", new object[] { text, id });
				}
				else
				{
					list.Add(guid);
				}
			}
			return list;
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x001BA900 File Offset: 0x001B8B00
		private static void WriteSyncClientRealiabilityLogs(SPUtility.SyncClientAuditLogs auditLogs, uint tag, SPWeb web, HttpRequest request)
		{
			try
			{
				if (web == null || request == null)
				{
					ULS.SendTraceTag(7215257U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WriteSyncClientRealiabilityLogs: Null object HttpRequest or Web");
				}
				else
				{
					string text = request.Headers["X-MachineId"];
					string text2 = request.Headers["X-MachineDomainInfo"];
					Guid guid = default(Guid);
					Guid guid2 = default(Guid);
					if (!string.IsNullOrEmpty(text) && !Guid.TryParse(text, out guid))
					{
						ULS.SendTraceTag(7996959U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "A MachineId value was present in the header, but was discarded since it could not be parsed as a guid");
					}
					if (!string.IsNullOrEmpty(text2) && !Guid.TryParse(text2, out guid2))
					{
						ULS.SendTraceTag(7996960U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "A domainGuid value was present in the header, but was discarded since it could not be parsed as a guid");
					}
					string text3 = "";
					switch (auditLogs)
					{
					case SPUtility.SyncClientAuditLogs.Block_Sync_Client:
						text3 = Microsoft.Office.Audit.Schema.SharePoint.SharePointAuditOperation.UnmanagedSyncClientBlocked.ToString();
						break;
					case SPUtility.SyncClientAuditLogs.Allow_Sync_Client:
						text3 = Microsoft.Office.Audit.Schema.SharePoint.SharePointAuditOperation.ManagedSyncClientAllowed.ToString();
						break;
					}
					if (string.IsNullOrEmpty(text3))
					{
						ULS.SendTraceTag(7215258U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WriteSyncClientRealiabilityLogs: null or empty engagementName SubscriptionID : {0}", new object[] { web.Site.SafeSubScriptionId.ToString() });
					}
					else
					{
						SPReliabilityMonitorBase.WriteUsageTag(tag, text3, null, web.Site.SafeSubScriptionId, new Dictionary<string, object>
						{
							{ "DomainGuid: ", guid2 },
							{ "MachineID:", guid }
						}, null);
						Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord sharePointAuditRecord = new Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord();
						Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
						sharePointAuditRecord.MachineDomainInfo = guid2.ToString();
						sharePointAuditRecord.MachineId = guid.ToString();
						sharePointAuditRecord.ItemType = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.ItemType.DocumentLibrary.ToString();
						sharePointAuditRecord.Site = new Guid?(web.Site.ID);
						sharePointAuditRecord.WebId = new Guid?(web.ID);
						sharePointAuditRecord.Operation = text3;
						if (!SPKillSwitch.IsActivated(SPUtility.AuditAddingWebTemplateIdKillSwitch, "2017/09/12", "AuditAddingWebTemplateIdKillSwitch"))
						{
							dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(false, web.WebTemplateId.ToString()));
						}
						dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(false, web.Site.ContentDatabaseId.ToString()));
						SPAuditLog.WriteAudit(sharePointAuditRecord, dictionary);
						ULS.SendTraceTag(7215259U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteSyncClientRealiabilityLogs: Realiability Logs for engagementName {0}, SubscriptionID : {1} ", new object[]
						{
							text3,
							web.Site.SafeSubScriptionId.ToString()
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7215260U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to log reliability logs with exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x001BABF4 File Offset: 0x001B8DF4
		internal static bool IsSandboxedCodeActivationCapabilityFlighted()
		{
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.DisableSandboxedCodeActivation, null))
			{
				ULS.SendTraceTag(19690627U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DisableSandboxedCodeActivation flight is enabled");
				return true;
			}
			if (!DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxedCodeActivationCapability, null))
			{
				ULS.SendTraceTag(7455810U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SandboxedCodeActivationCapability flight is disabled");
				return false;
			}
			ULS.SendTraceTag(7455811U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SandboxedCodeActivationCapability flight is enabled");
			return true;
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x001BAC62 File Offset: 0x001B8E62
		internal static bool IsMySiteDocumentLibrary(SPListTemplateType template)
		{
			return template == SPListTemplateType.MySiteDocumentLibrary;
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x001BAC6C File Offset: 0x001B8E6C
		internal static string CreateSandboxCodeActivationCapabilityMessage(bool asHtml)
		{
			string text;
			if (SPGlobal.IsSPO)
			{
				text = "https://technet.microsoft.com/en-us/library/fp161394.aspx";
			}
			else
			{
				text = "https://msdn.microsoft.com/en-us/library/office/microsoft.sharepoint.spsite.aspx";
			}
			if (asHtml)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">", new object[] { text });
				return string.Format(CultureInfo.CurrentUICulture, WebPartPageResource.GetString("SandboxedCodeActivationUpgradeNotAllowedHtmlLinkMessage"), new object[] { text2, "</a>" });
			}
			return string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("SandboxedCodeActivationUpgradeNotAllowedCmdlineMessage", new object[0]), new object[] { text });
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x001BAD04 File Offset: 0x001B8F04
		internal static bool IsAppWithFullControl()
		{
			bool flag = false;
			SPAppRequestContext spappRequestContext = SPAppRequestContext.Current;
			SPAppPrincipalTenantPermissionInfo tenantPermissionInfo = spappRequestContext.GetTenantPermissionInfo(SPServiceContext.Current, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
			if (tenantPermissionInfo != null)
			{
				byte[] permBinary = tenantPermissionInfo.GetPermBinary();
				if (permBinary != null)
				{
					int num = BitConverter.ToInt32(permBinary, 0);
					flag = num == 5;
				}
			}
			return flag;
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x001BAD4C File Offset: 0x001B8F4C
		internal static void ProvisionWikiPageHomePage(SPFile wikiPage)
		{
			SPListItem splistItem;
			SPWeb webFromWikiPage = SPUtility.GetWebFromWikiPage(wikiPage, out splistItem);
			string text = webFromWikiPage.ServerRelativeUrl;
			if (text.EndsWith("/"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			int num = 0;
			if (webFromWikiPage.Site.CompatibilityLevel >= 15)
			{
				num = 1;
			}
			string[] array = new string[num + 1];
			using (SPLimitedWebPartManager limitedWebPartManager = wikiPage.GetLimitedWebPartManager(PersonalizationScope.Shared))
			{
				SPList sharedDocumentsList = SPUtility.GetSharedDocumentsList(webFromWikiPage);
				if (sharedDocumentsList != null)
				{
					if (webFromWikiPage.Site.CompatibilityLevel >= 15)
					{
						foreach (object obj in limitedWebPartManager.WebParts)
						{
							Microsoft.SharePoint.WebPartPages.WebPart webPart = (Microsoft.SharePoint.WebPartPages.WebPart)obj;
							XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
							if (xsltListViewWebPart != null && xsltListViewWebPart.ListId == sharedDocumentsList.ID)
							{
								return;
							}
						}
					}
					array[num] = SPUtility.RenderListViewWebPartForWikiPage(sharedDocumentsList, limitedWebPartManager, false);
					if (webFromWikiPage.Site.CompatibilityLevel >= 15)
					{
						num--;
						array[num] = SPUtility.RenderGettingStartedWebpartForWikiPage(limitedWebPartManager);
					}
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			string text2 = "100%";
			string text3 = "1";
			if (webFromWikiPage.Site.CompatibilityLevel < 15)
			{
				text2 = "66.6%";
				text3 = "2";
			}
			stringBuilder.Append("\r\n                <table id=\"layoutsTable\" style=\"width: 100%\">\r\n                    <tbody>\r\n                        <tr style=\"vertical-align:top\">");
			stringBuilder2.Append("\r\n                            <td style=\"width: ");
			stringBuilder2.Append(text2);
			stringBuilder2.Append("; padding:0px;\">\r\n        <div class=\"ms-rte-layoutszone-outer\" style=\"width:100%\">\r\n          <div class=\"ms-rte-layoutszone-inner\" style=\"min-height:60px;word-wrap:break-word;margin:0px;border:0px;\">");
			if (webFromWikiPage.Site.CompatibilityLevel < 15)
			{
				stringBuilder2.Append("<h1 class=\"ms-rteElement-H1B\" style=\"margin-bottom:0px;\"><span><span>");
				stringBuilder2.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageContent_Part1;", "core", webFromWikiPage.Language)));
				stringBuilder2.Append("\r\n                                        </span></span></h1>\r\n                                        <p>&#160;</p>\r\n                                        <p>");
				stringBuilder2.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageContent_Part2;", "core", webFromWikiPage.Language)));
				stringBuilder2.Append("\r\n                                        </p>\r\n                                        <p>&#160;</p>");
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					if (webFromWikiPage.Site.CompatibilityLevel < 15)
					{
						stringBuilder2.Append("<span><span>");
					}
					stringBuilder2.Append(array[i]);
					if (webFromWikiPage.Site.CompatibilityLevel < 15)
					{
						stringBuilder2.Append("</span></span>");
						stringBuilder2.Append("<p>&#160;</p>");
					}
				}
			}
			if (webFromWikiPage.Site.CompatibilityLevel < 15)
			{
				stringBuilder2.Append("\r\n            <p>&#160;</p>\r\n            <p>&#160;</p>");
			}
			stringBuilder2.Append("\r\n          </div>\r\n        </div>\r\n      </td>");
			if (webFromWikiPage.Site.CompatibilityLevel < 15)
			{
				stringBuilder3.Append("\r\n                            <td style=\"width: 33.3%\">\r\n                    <div class=\"ms-rte-layoutszone-outer\" style=\"width: 100%\">\r\n                        <div class=\"ms-rte-layoutszone-inner\" style=\"min-height: 60px; word-wrap: break-word\">\r\n                            <p class=\"ms-rteThemeForeColor-5-5\" style=\"text-align: left; font-size: 10pt\">");
				stringBuilder3.Append("<img style=\"margin: 5px\" alt=\"");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageContent_ImgAlt;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("\" src=\"/_layouts/images/homepageSamplePhoto.jpg\" />");
				stringBuilder3.Append("</p>\r\n                            <p>&#160;</p>\r\n                            <p>&#160;</p>\r\n                            <span><span>");
				string text4 = SPUtility.GetWebLayoutsFolder(webFromWikiPage);
				text4 = SPHttpUtility.UrlPathEncode(text4, false);
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePage_CustomizeSiteTitle;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("\r\n                            </span></span>\r\n                            <span>\r\n                                <table width=\"100%\" class=\"ms-rteTable-0\" style=\"font-size: ");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiHomeLinkListFontSize;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("pt\" cellspacing=\"0\">\r\n                                    <tbody>\r\n                                        <tr class=\"ms-rteTableEvenRow-0\" style=\"font-size: 1pt\">\r\n                                            <td class=\"ms-rteTableEvenCol-0\" style=\"width: 20px; height: 4px;\r\n                                                font-size: 1pt\">\r\n                                            </td>\r\n                                            <td class=\"ms-rteTableOddCol-0\" style=\"height: 4px; font-size: 1pt\">\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr class=\"ms-rteTableOddRow-0\" style=\"font-size: ");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiHomeLinkListFontSize;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("pt\">\r\n                                            <td class=\"ms-rteTableEvenCol-0\" style=\"width: 20px; height: 20px\">\r\n                                                <span class=\"s4-clust ms-rteKeepStyles\" style=\"position: relative; width: ");
				stringBuilder3.Append(16);
				stringBuilder3.Append("px; display: inline-block; height: ");
				stringBuilder3.Append(16);
				stringBuilder3.Append("px;\r\n                                                    overflow: hidden\">\r\n                                                    <img class=\"ms-rteKeepStyles\" style=\"position: absolute; border-right-width: 0px; border-top-width: 0px; border-bottom-width: 0px;\r\n                                                        border-left-width: 0px; top: -");
				stringBuilder3.Append(481);
				stringBuilder3.Append("px !important; left: ");
				stringBuilder3.Append(0);
				stringBuilder3.Append("px !important\" alt=\"");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePage_ShareSite;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("\"\r\n                                                        src=\"");
				stringBuilder3.Append("/_layouts/15/images/fgimg.png?rev=43");
				stringBuilder3.Append("\" />\r\n                                                </span>\r\n                                            </td>\r\n                                            <td class=\"ms-rteTableOddCol-0\" style=\"height: 20px\">\r\n                                                <a href=\"");
				stringBuilder3.Append(text4);
				stringBuilder3.Append("user.aspx\"><font color=\"#0072bc\">");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePage_ShareSite;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("</font></a>\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr class=\"ms-rteTableEvenRow-0\" style=\"font-size: ");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiHomeLinkListFontSize;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("pt\">\r\n                                            <td class=\"ms-rteTableEvenCol-0\" style=\"width: 20px; height: 20px\">\r\n                                                <span class=\"s4-clust ms-rteKeepStyles\" style=\"position: relative; width: ");
				stringBuilder3.Append(16);
				stringBuilder3.Append("px; display: inline-block; height: ");
				stringBuilder3.Append(16);
				stringBuilder3.Append("px;\r\n                                                    overflow: hidden\">\r\n                                                    <img class=\"ms-rteKeepStyles\" style=\"position: absolute; border-right-width: 0px; border-top-width: 0px; border-bottom-width: 0px;\r\n                                                        border-left-width: 0px; top: -");
				stringBuilder3.Append(58);
				stringBuilder3.Append("px !important; left: ");
				stringBuilder3.Append(0);
				stringBuilder3.Append("px !important\" alt=\"");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePage_PickTheme;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("\"\r\n                                                        src=\"");
				stringBuilder3.Append("/_layouts/15/images/fgimg.png?rev=43");
				stringBuilder3.Append("\" />\r\n                                                </span>\r\n                                            </td>\r\n                                            <td class=\"ms-rteTableOddCol-0\" style=\"height: 20px\">\r\n                                                <a href=\"");
				stringBuilder3.Append(text4);
				stringBuilder3.Append("themeweb.aspx\"><font color=\"#0072bc\">");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePage_PickTheme;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("</font></a>\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr class=\"ms-rteTableOddRow-0\" style=\"font-size: ");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiHomeLinkListFontSize;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("pt\">\r\n                                            <td class=\"ms-rteTableEvenCol-0\" style=\"width: 20px; height: 20px\">\r\n                                                <span class=\"s4-clust ms-rteKeepStyles\" style=\"position: relative; width: ");
				stringBuilder3.Append(16);
				stringBuilder3.Append("px; display: inline-block; height: ");
				stringBuilder3.Append(16);
				stringBuilder3.Append("px;\r\n                                                    overflow: hidden\">\r\n                                                    <img class=\"ms-rteKeepStyles\" style=\"position: absolute; border-right-width: 0px; border-top-width: 0px; border-bottom-width: 0px;\r\n                                                        border-left-width: 0px; top: -");
				stringBuilder3.Append(465);
				stringBuilder3.Append("px !important; left: ");
				stringBuilder3.Append(0);
				stringBuilder3.Append("px !important\" alt=\"");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePage_SetSiteDescIcon;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("\"\r\n                                                        src=\"");
				stringBuilder3.Append("/_layouts/15/images/fgimg.png?rev=43");
				stringBuilder3.Append("\" />\r\n                                                </span>\r\n                                            </td>\r\n                                            <td class=\"ms-rteTableOddCol-0\" style=\"height: 20px\">\r\n                                                <a href=\"");
				stringBuilder3.Append(text4);
				stringBuilder3.Append("prjsetng.aspx\"><font color=\"#0072bc\">");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePage_SetSiteDescIcon;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("</font></a>\r\n                                            </td>\r\n                                        </tr>\r\n                                        <tr class=\"ms-rteTableEvenRow-0\" style=\"font-size: ");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiHomeLinkListFontSize;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("pt\">\r\n                                            <td class=\"ms-rteTableEvenCol-0\" style=\"width: 20px; height: 20px\">\r\n                                                <span class=\"s4-clust ms-rteKeepStyles\" style=\"position: relative; width: ");
				stringBuilder3.Append(16);
				stringBuilder3.Append("px; display: inline-block; height: ");
				stringBuilder3.Append(16);
				stringBuilder3.Append("px;\r\n                                                    overflow: hidden\">\r\n                                                    <img class=\"ms-rteKeepStyles\" style=\"position: absolute; border-right-width: 0px; border-top-width: 0px; border-bottom-width: 0px;\r\n                                                        border-left-width: 0px; top: -");
				stringBuilder3.Append(74);
				stringBuilder3.Append("px !important; left: ");
				stringBuilder3.Append(0);
				stringBuilder3.Append("px !important\" alt=\"");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePage_CustomizeQuickLaunch;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("\"\r\n                                                        src=\"");
				stringBuilder3.Append("/_layouts/15/images/fgimg.png?rev=43");
				stringBuilder3.Append("\" />\r\n                                                </span>\r\n                                            </td>\r\n                                            <td class=\"ms-rteTableOddCol-0\" style=\"height: 20px; font-size: ");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiHomeLinkListFontSize;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("pt\">\r\n                                                <a href=\"");
				stringBuilder3.Append(text4);
				stringBuilder3.Append("quiklnch.aspx\"><font color=\"#0072bc\">");
				stringBuilder3.Append(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePage_CustomizeQuickLaunch;", "core", webFromWikiPage.Language)));
				stringBuilder3.Append("</font></a>\r\n                                            </td>\r\n                                        </tr>\r\n                                    </tbody>\r\n                                </table>\r\n                            </span>\r\n                        </div>\r\n                    </div>\r\n                </td>");
			}
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append(stringBuilder3.ToString());
			stringBuilder.Append("\r\n            </tr>\r\n        </tbody>\r\n    </table>\r\n    <span id=\"layoutsData\" style=\"display: none\">false,false,");
			stringBuilder.Append(text3);
			stringBuilder.Append("</span>");
			splistItem["WikiField"] = stringBuilder.ToString();
			splistItem.UpdateOverwriteVersion();
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x001BB5D8 File Offset: 0x001B97D8
		internal static Guid TryGetSiteSubscriptionIdFromSiteId(Guid siteId)
		{
			try
			{
				SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.LocalOrThrow);
				if (spsiteLookupInfo == null)
				{
					return Guid.Empty;
				}
				return spsiteLookupInfo.SiteSubscriptionId;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8761627U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to find site subscription id for site id {0}. The site may not exist. Exception will be ignored. Exception is: {0}", new object[] { ex.ToString() });
			}
			return Guid.Empty;
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x001BB648 File Offset: 0x001B9848
		internal static string GetCnameName(string appSiteDomainPrefix, string appWebDomainId)
		{
			string text = null;
			try
			{
				text = appSiteDomainPrefix + appWebDomainId + "." + AppManagementService.Local.AppDomain;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18449799U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "GetCnameName, appSiteSomainPrefix = [{0}], appWebDomainId = [{1}], Exception = {2}", new object[]
				{
					(appSiteDomainPrefix == null) ? "(null)" : appSiteDomainPrefix,
					(appWebDomainId == null) ? "(null)" : appWebDomainId,
					ex.ToString()
				});
			}
			return text;
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x001BB6C8 File Offset: 0x001B98C8
		internal static string GetCnameName(string subscriptionName, string appSiteDomainId, string appWebDomainId)
		{
			string text = null;
			try
			{
				text = SPUtility.GetCnameName(subscriptionName + "-" + appSiteDomainId, appWebDomainId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18449800U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "GetCnameName, subscriptionName = [{0}], appSiteDomainId = [{1}], appWebDomainId = [{2}] Exception = {3}", new object[]
				{
					(subscriptionName == null) ? "(null)" : subscriptionName,
					(appSiteDomainId == null) ? "(null)" : appSiteDomainId,
					(appWebDomainId == null) ? "(null)" : appWebDomainId,
					ex.ToString()
				});
			}
			return text;
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x001BB754 File Offset: 0x001B9954
		internal static string GetCnameValue(string subscriptionName)
		{
			string text = null;
			try
			{
				text = subscriptionName + "." + AppManagementService.Local.AppDomain;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18449801U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "GetCnameValue, subscriptionName = [{0}] Exception = {1}", new object[]
				{
					(subscriptionName == null) ? "(null)" : subscriptionName,
					ex.ToString()
				});
			}
			return text;
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x001BB7C4 File Offset: 0x001B99C4
		internal static bool ShouldSecurityTrimRecycleBin(SPWeb web)
		{
			return web != null && !SPKillSwitch.IsActivated(SPUtility.SecurityTrimRecycleBinKillSwitchV3, "5/5/2017", "SecurityTrimRecycleBinKillSwitchV3") && web.Site.ContentDatabase.SupportsManagingRecyclebinItemsSecurityTrimV4;
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x001BB7F4 File Offset: 0x001B99F4
		internal static bool IsValidEmailAddress(string emailAddress)
		{
			if (string.IsNullOrWhiteSpace(emailAddress))
			{
				return false;
			}
			MailAddress mailAddress = null;
			try
			{
				mailAddress = new MailAddress(emailAddress);
			}
			catch (FormatException)
			{
			}
			return mailAddress != null;
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x001BB830 File Offset: 0x001B9A30
		internal static bool IsValidAllowDenyList(string listofDomains)
		{
			bool flag = false;
			string[] array = listofDomains.Split(new char[] { ',' });
			int num = 60;
			if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPContext.Current.SiteSubscription);
				if (settings != null)
				{
					int num2 = 0;
					if (settings.TryGetProperty("MaxDomainCountsForAllowDenyList", out num2))
					{
						if (num2 > 30)
						{
							num = num2;
							ULS.SendTraceTag(22889625U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidAllowDenyList: Max number of restricted domain was updated by the tenant store setting and is now '{0}'.", new object[] { num.ToString() });
						}
					}
					else
					{
						ULS.SendTraceTag(22889626U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "IsValidAllowDenyList: Fail to access data from site subscription settings for getting the max account of allow deny list. Property name: {0}.", new object[] { "MaxDomainCountsForAllowDenyList" });
					}
				}
				else
				{
					ULS.SendTraceTag(22889627U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "IsValidAllowDenyList: Fail to get site subscription settings.");
				}
			}
			else
			{
				ULS.SendTraceTag(22889628U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "IsValidAllowDenyList: SPContext.Current or SPContext.Current.SiteSubscription is null.");
			}
			if (array.Count<string>() > num)
			{
				ULS.SendTraceTag(18743571U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Input '{0}' domains which exceeds the current limit: '{1}'.", new object[]
				{
					array.Count<string>(),
					num
				});
			}
			else
			{
				try
				{
					foreach (string text in array)
					{
						SPUtility.ValidateDomainName(text, 0);
					}
					flag = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18743572U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ValidateDomainName throws an exception: '{0}'.", new object[] { ex.Message });
				}
			}
			return flag;
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x001BB9E4 File Offset: 0x001B9BE4
		internal static bool IsSandboxProcess()
		{
			return SPUtility.IsCurrentProcess(SPUtility.SpucWorkerProxyProcessName) || SPUtility.IsCurrentProcess(SPUtility.SpucWorkerProcessName) || SPUtility.IsCurrentProcess(SPUtility.SpucHostProcessName);
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x001BBA11 File Offset: 0x001B9C11
		internal static bool IsCurrentProcessUserCodeProxy()
		{
			return SPUtility.IsCurrentProcess(SPUtility.SpucWorkerProxyProcessName);
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x001BBA1D File Offset: 0x001B9C1D
		internal static bool IsCurrentProcess(string processNameWithoutExtension)
		{
			if (string.IsNullOrEmpty(processNameWithoutExtension))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(19207823U, ULSCat.msoulscat_WSS_General, "processNameWithoutExtension", typeof(ArgumentNullException));
			}
			return string.Compare(processNameWithoutExtension, SPUtility.GetCurrentProcessName(), StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x001BBA58 File Offset: 0x001B9C58
		internal static string GetCurrentProcessName()
		{
			if (SPUtility.CurrentProcessName == null)
			{
				Process currentProcess = Process.GetCurrentProcess();
				if (currentProcess == null)
				{
					return null;
				}
				string processName = currentProcess.ProcessName;
				Interlocked.CompareExchange<string>(ref SPUtility.CurrentProcessName, processName, null);
			}
			return SPUtility.CurrentProcessName;
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x001BBA90 File Offset: 0x001B9C90
		internal static bool IsShareByLinkGuestUser()
		{
			return SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsShareByLinkGuestUser;
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x001BBACF File Offset: 0x001B9CCF
		internal static bool IsEmailAuthenticationGuestUser()
		{
			return SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsEmailAuthenticationGuestUser;
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x001BBB10 File Offset: 0x001B9D10
		internal static Uri AddQueryParameter(Uri url, string parameter, string parameterValue)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			if (string.IsNullOrEmpty(parameter))
			{
				throw new ArgumentNullException("parameter");
			}
			if (string.IsNullOrEmpty("parameterValue"))
			{
				throw new ArgumentNullException("parameterValue");
			}
			UriBuilder uriBuilder = new UriBuilder(url);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
			nameValueCollection[parameter] = parameterValue;
			uriBuilder.Query = nameValueCollection.ToString();
			return uriBuilder.Uri;
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x001BBB88 File Offset: 0x001B9D88
		internal static string GetQueryParameterValue(Uri url, string parameter)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			if (string.IsNullOrEmpty(parameter))
			{
				throw new ArgumentNullException("parameter");
			}
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
			if (nameValueCollection.Count == 0)
			{
				return string.Empty;
			}
			return nameValueCollection.Get(parameter);
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x001BBBE0 File Offset: 0x001B9DE0
		internal static Uri UpdateQueryParameterValue(Uri url, string parameter, string parameterValue)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			if (string.IsNullOrEmpty(parameter))
			{
				throw new ArgumentNullException("parameter");
			}
			if (string.IsNullOrEmpty(parameterValue))
			{
				throw new ArgumentNullException("parameterValue");
			}
			UriBuilder uriBuilder = new UriBuilder(url);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
			if (nameValueCollection.Count == 0 || string.IsNullOrEmpty(nameValueCollection.Get(parameter)))
			{
				return url;
			}
			nameValueCollection[parameter] = parameterValue;
			uriBuilder.Query = nameValueCollection.ToString();
			return uriBuilder.Uri;
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x001BBC6C File Offset: 0x001B9E6C
		internal static Uri RemoveQueryParameter(Uri url, string parameter)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			if (string.IsNullOrEmpty(parameter))
			{
				throw new ArgumentNullException("parameter");
			}
			UriBuilder uriBuilder = new UriBuilder(url);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
			if (nameValueCollection[parameter] != null)
			{
				nameValueCollection.Remove(parameter);
			}
			uriBuilder.Query = nameValueCollection.ToString();
			return uriBuilder.Uri;
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x001BBCD8 File Offset: 0x001B9ED8
		internal static void ProvisionSPDistributedItemContainersForIPU()
		{
			ULS.SendTraceTag(20063505U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Calling ProvisionSPDistributedItemContainersForIPU");
			try
			{
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				local.EnsureDataCacheFactorySetting();
				spdistributedCacheClusterInfo.EnsureSPDistributedItemsContainersInfo();
				local.Update();
				ULS.SendTraceTag(20063506U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Successfully executed ProvisionSPDistributedItemContainersForIPU");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20063507U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in ProvisionSPDistributedItemContainersForIPU - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x001BBD74 File Offset: 0x001B9F74
		internal static bool IsFlightActive(ExpFeatureId featureId)
		{
			SPContext spcontext = SPContext.Current;
			return spcontext != null && VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, featureId);
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x001BBD98 File Offset: 0x001B9F98
		internal static string FormatForPIIScrub(string piiValue)
		{
			return string.Format(CultureInfo.InvariantCulture, "<name>{0}</name>", new object[] { piiValue ?? string.Empty });
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x001BBDC9 File Offset: 0x001B9FC9
		public static void GetAuditingSpecificInfo(out string requestorUserKey, out string requestorUserLogin, out string clientIP, out string userAgent)
		{
			SPUtility.GetAuditingSpecificInfo(true, out requestorUserKey, out requestorUserLogin, out clientIP, out userAgent);
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x001BBDD8 File Offset: 0x001B9FD8
		public static void GetAuditingSpecificInfo(bool fallbackToRUMonitoredScope, out string requestorUserKey, out string requestorUserLogin, out string clientIP, out string userAgent)
		{
			requestorUserKey = string.Empty;
			requestorUserLogin = string.Empty;
			clientIP = string.Empty;
			userAgent = string.Empty;
			SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(false);
			if (currentIdentityLoggingInfo != null)
			{
				requestorUserKey = currentIdentityLoggingInfo.UserKey;
				requestorUserLogin = currentIdentityLoggingInfo.Name;
			}
			SPUtility.GetAuditingSpecificHttpHeaderData(fallbackToRUMonitoredScope, out userAgent, out clientIP);
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x001BBE28 File Offset: 0x001BA028
		internal static void GetAuditingSpecificHttpHeaderData(bool fallbackToRUMonitoredScope, out string userAgent, out string clientIP)
		{
			userAgent = string.Empty;
			clientIP = string.Empty;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && httpContext.Request != null)
			{
				HttpRequest request = httpContext.Request;
				NameValueCollection serverVariables = request.ServerVariables;
				if (serverVariables != null)
				{
					string text = httpContext.Request.Headers["X-FD-ClientIP"];
					if (string.IsNullOrEmpty(text))
					{
						text = httpContext.Request.Headers["X-Forwarded-For"];
						if (string.IsNullOrEmpty(text))
						{
							text = serverVariables["REMOTE_ADDR"];
						}
					}
					clientIP = text;
				}
				userAgent = request.UserAgent;
				return;
			}
			if (fallbackToRUMonitoredScope)
			{
				SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
				if (local != null)
				{
					userAgent = local.m_RequestUserAgent;
					clientIP = local.m_RequestClientIP;
					return;
				}
				ULS.SendTraceTag(24417302U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPUtility.GetAuditingSpecificHttpHeaderData - Both HttpContext & SPRUMonitoredScope are null");
			}
		}

		// Token: 0x06001AE5 RID: 6885 RVA: 0x001BBEF0 File Offset: 0x001BA0F0
		internal static bool IsOffPeakTime()
		{
			return true;
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x001BBEF4 File Offset: 0x001BA0F4
		internal static string GetSyncTelemetryId(string email, Guid farmId)
		{
			string text = null;
			using (SHA256Cng sha256Cng = new SHA256Cng())
			{
				string text2 = email + farmId.ToString("N");
				byte[] array = sha256Cng.ComputeHash(Encoding.Unicode.GetBytes(text2));
				text = Convert.ToBase64String(array);
			}
			return text;
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x001BBF54 File Offset: 0x001BA154
		internal static string GetSyncTelemetryId()
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			if (!local.FarmTelemetryEnabled)
			{
				return null;
			}
			return SPUtility.GetSyncTelemetryId(local.FarmTelemetryEmailAddress, SPFarm.Local.Id);
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x001BBF86 File Offset: 0x001BA186
		internal static bool DisableRequestUsageFileSyncLog
		{
			get
			{
				return SPKillSwitch.IsActivated(SPUtility.RequestUsageFileSyncKillSwitch, "12/12/2017", "FileSyncRequestResponse");
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x001BBF9C File Offset: 0x001BA19C
		internal static bool DisableRequestUsageWopiRequestLog
		{
			get
			{
				return SPKillSwitch.IsActivated(SPUtility.RequestUsageWopiRequestKillSwitch, "1/13/2018", "WopiRequestUsage");
			}
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x001BBFB4 File Offset: 0x001BA1B4
		public static bool CheckMarkupForSafeControls(SPWeb web, string webPartMarkup)
		{
			IServerWebApplication serverWebApplication = new ServerWebApplication(web);
			return serverWebApplication.CheckMarkupForSafeControls(webPartMarkup, null);
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x001BBFE8 File Offset: 0x001BA1E8
		public static bool IsValidContentDeploymentTempFolderPath(string path)
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				throw new ArgumentException();
			}
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			string fullPath = Path.GetFullPath(path).TrimEnd(new char[] { '\\' });
			if (!localOrThrow.AllowedContentDeploymentTempFolderDirectories.Any<string>((string s) => fullPath.StartsWith(s, StringComparison.OrdinalIgnoreCase)))
			{
				return false;
			}
			string text = SPUtility.GetRootSetupPath(string.Empty).TrimEnd(new char[] { '\\' });
			if (fullPath.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(localOrThrow);
			foreach (SPWebService spwebService in spwebServiceCollection)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					foreach (SPIisSettings spiisSettings in spwebApplication.IisSettings.Values)
					{
						string text2 = spiisSettings.Path.FullName.TrimEnd(new char[] { '\\' });
						if (fullPath.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x001BC188 File Offset: 0x001BA388
		public static bool IsGoodWorkflow(string xomlSource, SPWeb web)
		{
			bool flag;
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(xomlSource)))
			{
				flag = SPNoCodeXomlCompiler.IsGoodWorkflow(xmlReader, web);
			}
			return flag;
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x001BC1C8 File Offset: 0x001BA3C8
		internal static void RegisterAuthorizedTypes(string configPath, AuthorizedType[] authorizedTypes)
		{
			if (string.IsNullOrEmpty(configPath))
			{
				throw new ArgumentNullException("configPath");
			}
			if (authorizedTypes == null)
			{
				throw new ArgumentNullException("authorizedTypes");
			}
			FileInfo fileInfo = new FileInfo(configPath);
			if (!fileInfo.Exists)
			{
				ULS.SendTraceTag(506033297U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Config {0} is no found.", new object[] { configPath });
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(configPath);
			ULS.SendTraceTag(506033296U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Registering safe workflows types to config. {0}", new object[] { configPath });
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
			if (xmlNode != null)
			{
				foreach (AuthorizedType authorizedType in authorizedTypes)
				{
					string text = string.Format("authorizedType[@Assembly='{0}' and @Namespace='{1}' and @TypeName='{2}' and @Authorized='{3}']", new object[] { authorizedType.Assembly, authorizedType.Namespace, authorizedType.TypeName, authorizedType.Authorized });
					if (xmlNode.SelectSingleNode(text) == null)
					{
						XmlElement xmlElement = xmlDocument.CreateElement("authorizedType");
						xmlElement.SetAttribute("Assembly", authorizedType.Assembly);
						xmlElement.SetAttribute("Namespace", authorizedType.Namespace);
						xmlElement.SetAttribute("TypeName", authorizedType.TypeName);
						xmlElement.SetAttribute("Authorized", authorizedType.Authorized);
						xmlNode.AppendChild(xmlElement);
						ULS.SendTraceTag(506033295U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0} is registered successfully to web.config. {1}", new object[] { authorizedType.Assembly, configPath });
					}
				}
				xmlDocument.Save(configPath);
				ULS.SendTraceTag(506033294U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "All types are registered successfully to config. {0}", new object[] { configPath });
				return;
			}
			ULS.SendTraceTag(506033293U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "No workflow compiler authorized types section in {0}", new object[] { configPath });
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x001BC3C0 File Offset: 0x001BA5C0
		internal static void UnregisterAuthorizedTypes(string configPath, AuthorizedType[] authorizedTypes)
		{
			if (string.IsNullOrEmpty(configPath))
			{
				throw new ArgumentNullException("configPath");
			}
			if (authorizedTypes == null)
			{
				throw new ArgumentNullException("authorizedTypes");
			}
			FileInfo fileInfo = new FileInfo(configPath);
			if (!fileInfo.Exists)
			{
				ULS.SendTraceTag(505988703U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Config {0} is no found.", new object[] { configPath });
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(configPath);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
			if (xmlNode != null)
			{
				foreach (AuthorizedType authorizedType in authorizedTypes)
				{
					string text = string.Format("authorizedType[@Assembly='{0}' and @Namespace='{1}' and @TypeName='{2}' and @Authorized='{3}']", new object[] { authorizedType.Assembly, authorizedType.Namespace, authorizedType.TypeName, authorizedType.Authorized });
					XmlNode xmlNode2 = xmlNode.SelectSingleNode(text);
					if (xmlNode2 != null)
					{
						xmlNode.RemoveChild(xmlNode2);
						xmlDocument.Save(configPath);
						ULS.SendTraceTag(505988702U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0} is removed from web.config. {1}", new object[] { authorizedType.Assembly, configPath });
					}
				}
				xmlDocument.Save(configPath);
				ULS.SendTraceTag(505988701U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "All types are removed from to config. {0}", new object[] { configPath });
				return;
			}
			ULS.SendTraceTag(505988700U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "No workflow compiler authorized types section in {0}", new object[] { configPath });
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x001BC540 File Offset: 0x001BA740
		public static void InitializeWorkflowTypeAuthorizer()
		{
			Type type = Type.GetType("System.Workflow.ComponentModel.Serialization.WorkflowMarkupSerializationHelpers, System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
			if (type == null)
			{
				throw new InvalidOperationException("WorkflowMarkupSerializationHelpers type not found.");
			}
			FieldInfo field = type.GetField("TypeAuthorizer", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				throw new InvalidOperationException("WorkflowMarkupSerializationHelpers.TypeAuthorizer field not found.");
			}
			object transparentProxy = new TypeAuthorizerProxy().GetTransparentProxy();
			field.SetValue(null, transparentProxy);
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x001BC5A1 File Offset: 0x001BA7A1
		public static string RELATIVE_LAYOUTS_LATESTVERSION
		{
			get
			{
				return "_layouts/15/";
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x001BC5A8 File Offset: 0x001BA7A8
		public static string LAYOUTS_LATESTVERSION
		{
			get
			{
				return "/_layouts/15/";
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x001BC5B0 File Offset: 0x001BA7B0
		public static int ContextCompatibilityLevel
		{
			get
			{
				if (HttpContext.Current == null)
				{
					return 15;
				}
				SPSite spsite = HttpContext.Current.Items["HttpHandlerSPSite"] as SPSite;
				if (spsite != null)
				{
					return spsite.CompatibilityLevel;
				}
				return SPRequestModule.ContextCompatibilityLevel;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x001BC5F0 File Offset: 0x001BA7F0
		public static bool IsCompatibilityLevel15Up
		{
			get
			{
				return SPUtility.ContextCompatibilityLevel >= 15;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x001BC600 File Offset: 0x001BA800
		internal static bool IsPWASiteFeatureOn
		{
			get
			{
				SPFeature spfeature = SPContext.Current.Web.Site.Features[SPUtility.s_guidPWASiteFeatureGuid];
				return spfeature != null;
			}
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x001BC634 File Offset: 0x001BA834
		internal static string GetLayoutsFolder(int compatibilityLevel)
		{
			string text = "_layouts";
			if (compatibilityLevel >= 15)
			{
				text = text + "/" + compatibilityLevel;
			}
			return text;
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x001BC65F File Offset: 0x001BA85F
		public static string GetLayoutsFolder(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			return SPUtility.GetLayoutsFolder(site.CompatibilityLevel);
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x001BC67A File Offset: 0x001BA87A
		public static string GetLayoutsFolder(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPUtility.GetLayoutsFolder(web.Site.CompatibilityLevel);
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x001BC69C File Offset: 0x001BA89C
		internal static bool IsValidLayoutsUriCompatibilityLevel(int compatibilityLevel)
		{
			bool flag = false;
			if (14 == compatibilityLevel || 15 == compatibilityLevel)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x001BC6B8 File Offset: 0x001BA8B8
		internal static bool IsLayoutsUriPathValid(int compatibilityLevel, string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				ULS.SendTraceTag(8741666U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "IsLayoutUriPathValid: Argument 'path' is null or empty.");
				throw new ArgumentNullException("path");
			}
			bool flag = false;
			if (!SPUtility.IsValidLayoutsUriCompatibilityLevel(compatibilityLevel))
			{
				flag = false;
			}
			else if (14 == compatibilityLevel)
			{
				if (path.StartsWith("/" + SPUtility.GetLayoutsFolder(14) + "/", StringComparison.OrdinalIgnoreCase) && !path.StartsWith("/" + SPUtility.GetLayoutsFolder(15) + "/", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
			}
			else if (path.StartsWith("/" + SPUtility.GetLayoutsFolder(compatibilityLevel) + "/", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x001BC764 File Offset: 0x001BA964
		public static string ContextLayoutsFolder
		{
			get
			{
				return SPUtility.GetLayoutsFolder(SPUtility.ContextCompatibilityLevel);
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x001BC770 File Offset: 0x001BA970
		public static string ContextImagesRoot
		{
			get
			{
				return "/" + SPUtility.GetLayoutsFolder(SPUtility.ContextCompatibilityLevel) + "/images/";
			}
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x001BC78B File Offset: 0x001BA98B
		internal static string GetImagesRoot(SPSite site)
		{
			return "/" + SPUtility.GetLayoutsFolder(site) + "/images/";
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x001BC7A2 File Offset: 0x001BA9A2
		public static string GetWebLayoutsFolder(SPWeb web)
		{
			return SPUrlUtility.CombineUrl(web.Url, SPUtility.GetLayoutsFolder(web.Site) + "/");
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x001BC7C4 File Offset: 0x001BA9C4
		internal static string GetNonAppDomainWebLayoutsFolder(SPWeb web)
		{
			Uri uri = new Uri(web.NonHostHeaderUrl);
			Uri uri2 = new Uri(web.Url);
			UriBuilder uriBuilder = new UriBuilder(uri.Scheme, uri.Host, uri.Port, uri2.AbsolutePath);
			return SPUrlUtility.CombineUrl(uriBuilder.Uri.ToString(), SPUtility.GetLayoutsFolder(web.Site) + "/");
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x001BC82C File Offset: 0x001BAA2C
		internal static string GetControlTemplatesFolder(int compatibilityLevel)
		{
			string text = "_controltemplates";
			if (compatibilityLevel >= 15)
			{
				text = text + "/" + compatibilityLevel;
			}
			return text;
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x001BC857 File Offset: 0x001BAA57
		public static string GetControlTemplatesFolder(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			return SPUtility.GetControlTemplatesFolder(site.CompatibilityLevel);
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x001BC872 File Offset: 0x001BAA72
		public static string ContextControlTemplatesFolder
		{
			get
			{
				return SPUtility.GetControlTemplatesFolder(SPUtility.ContextCompatibilityLevel);
			}
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x001BC87E File Offset: 0x001BAA7E
		internal static string GetListItemDisplayFormPrefix(SPWeb web)
		{
			return SPUtility.GetWebLayoutsFolder(web) + "listform.aspx?PageType=";
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x001BC890 File Offset: 0x001BAA90
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool IsSetupPathVersioned(string strSubdir)
		{
			if (string.IsNullOrEmpty(strSubdir))
			{
				throw new ArgumentNullException("strSubdir");
			}
			return strSubdir.StartsWith("template\\", StringComparison.OrdinalIgnoreCase) && !strSubdir.StartsWith("template\\admin\\", StringComparison.OrdinalIgnoreCase) && !strSubdir.StartsWith("template\\sql\\", StringComparison.OrdinalIgnoreCase) && !strSubdir.StartsWith("template\\SiteTemplates\\CENTRALADMIN\\", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x001BC8EB File Offset: 0x001BAAEB
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[Obsolete("use GetVersionedGenericSetupPath to explicitly specify version")]
		public static string GetGenericSetupPath(string strSubdir)
		{
			if (!string.IsNullOrEmpty(strSubdir) && SPUtility.IsSetupPathVersioned(strSubdir))
			{
				return SPUtility.GetVersionedGenericSetupPath(strSubdir, 14);
			}
			return SPUtility.GetVersionedGenericSetupPath(strSubdir, 0);
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x001BC910 File Offset: 0x001BAB10
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string GetCurrentGenericSetupPath(string strSubdir)
		{
			if (string.IsNullOrEmpty(strSubdir) || SPUtility.IsSetupPathVersioned(strSubdir))
			{
				ULS.SendTraceTag(1667737U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "calling GetCurrentGenericSetupPath for a versioned path: {0}", new object[] { strSubdir }) });
			}
			return SPUtility.GetVersionedGenericSetupPath(strSubdir, 0);
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x001BC970 File Offset: 0x001BAB70
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string GetVersionedGenericSetupPath(string strSubdir, int desiredPathVersion)
		{
			if (desiredPathVersion == 0)
			{
				return SPUtility.GetGenericSetupPathNoFallback(strSubdir);
			}
			string genericSetupPathBase = SPUtility.GetGenericSetupPathBase();
			return string.Concat(new object[]
			{
				genericSetupPathBase,
				SPUtility.GetSetupPathNumberFromCompatibilityLevel((VcompatibilityLevel)desiredPathVersion).ToString(CultureInfo.InvariantCulture),
				Path.DirectorySeparatorChar,
				strSubdir
			});
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x001BC9C8 File Offset: 0x001BABC8
		private static void InitGenericSetupPath()
		{
			if (!SPUtility.s_genericSetupPathInitialized)
			{
				string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "Location");
				if (!string.IsNullOrEmpty(localMachineRegistryValue))
				{
					SPUtility.s_strRegLoc = ((localMachineRegistryValue[localMachineRegistryValue.Length - 1] == Path.DirectorySeparatorChar) ? localMachineRegistryValue : (localMachineRegistryValue + Path.DirectorySeparatorChar));
					int length = SPUtility.s_strRegLoc.Length;
					if (length >= 4 && char.IsDigit(SPUtility.s_strRegLoc[length - 2]) && char.IsDigit(SPUtility.s_strRegLoc[length - 3]) && Path.DirectorySeparatorChar == SPUtility.s_strRegLoc[length - 4])
					{
						SPUtility.s_genericSetupPathBase = SPUtility.s_strRegLoc.Substring(0, length - 3);
						SPUtility.s_genericSetupPathVersion = Convert.ToInt32(SPUtility.s_strRegLoc.Substring(length - 3, 2), CultureInfo.InvariantCulture);
						if (SPUtility.s_genericSetupPathVersion == 16)
						{
							SPUtility.s_genericSetupPathVersion = 15;
						}
					}
				}
			}
			SPUtility.s_genericSetupPathInitialized = true;
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x001BCAB8 File Offset: 0x001BACB8
		internal static string GetGenericSetupPathNoFallback(string relativePath)
		{
			SPUtility.InitGenericSetupPath();
			if (SPUtility.s_strRegLoc != null)
			{
				return SPUtility.s_strRegLoc + relativePath;
			}
			return null;
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x001BCAD3 File Offset: 0x001BACD3
		internal static string GetGenericSetupPathWithFallback(string absoluteOrRelativePath)
		{
			return SPUtility.GetGenericSetupPathWithFallback(absoluteOrRelativePath, 0);
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x001BCADC File Offset: 0x001BACDC
		internal static string GetGenericSetupPathWithFallback(string absoluteOrRelativePath, int desiredPathVersion)
		{
			int num;
			string text;
			string text2;
			bool flag;
			return SPUtility.GetGenericSetupPathWithFallback(absoluteOrRelativePath, desiredPathVersion, out num, out text, out text2, out flag);
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x001BCAF8 File Offset: 0x001BACF8
		internal static string GetGenericSetupPathRootWithFallback(string setupRelativePath)
		{
			return SPUtility.GetGenericSetupPathRootWithFallback(setupRelativePath, 0);
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x001BCB04 File Offset: 0x001BAD04
		internal static string GetGenericSetupPathRootWithFallback(string setupRelativePath, int desiredPathVersion)
		{
			bool flag = Path.HasExtension(setupRelativePath);
			string genericSetupPathBase = SPUtility.GetGenericSetupPathBase();
			desiredPathVersion = SPUtility.GetSetupPathNumberFromCompatibilityLevel((VcompatibilityLevel)desiredPathVersion);
			int num = desiredPathVersion;
			int i = num;
			if (!string.IsNullOrEmpty(setupRelativePath))
			{
				while (i >= 12)
				{
					string text = string.Concat(new object[]
					{
						genericSetupPathBase,
						i.ToString(CultureInfo.InvariantCulture),
						Path.DirectorySeparatorChar,
						setupRelativePath
					});
					new FileIOPermission(FileIOPermissionAccess.Read, text).Assert();
					try
					{
						if ((flag && global::System.IO.File.Exists(text)) || (!flag && Directory.Exists(text)))
						{
							num = i;
							break;
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					i--;
				}
			}
			return genericSetupPathBase + num.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x001BCBCC File Offset: 0x001BADCC
		internal static string GetGenericSetupPathWithFallback(string absoluteOrRelativePath, out int version, out string preVersion, out string postVersion)
		{
			return SPUtility.GetGenericSetupPathWithFallback(absoluteOrRelativePath, 0, out version, out preVersion, out postVersion);
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x001BCBD8 File Offset: 0x001BADD8
		internal static string GetGenericSetupPathWithFallback(string absoluteOrRelativePath, int desiredPathVersion, out int version, out string preVersion, out string postVersion)
		{
			bool flag;
			return SPUtility.GetGenericSetupPathWithFallback(absoluteOrRelativePath, desiredPathVersion, out version, out preVersion, out postVersion, out flag);
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x001BCBF2 File Offset: 0x001BADF2
		internal static string GetGenericSetupPathWithFallback(string absoluteOrRelativePath, out int version, out string preVersion, out string postVersion, out bool absolutePathExists)
		{
			return SPUtility.GetGenericSetupPathWithFallback(absoluteOrRelativePath, 0, out version, out preVersion, out postVersion, out absolutePathExists);
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x001BCC00 File Offset: 0x001BAE00
		internal static string GetGenericSetupPathWithFallback(string absoluteOrRelativePath, int desiredPathVersion, out int version, out string preVersion, out string postVersion, out bool absolutePathExists)
		{
			version = desiredPathVersion;
			preVersion = null;
			postVersion = null;
			absolutePathExists = false;
			if (string.IsNullOrEmpty(absoluteOrRelativePath))
			{
				return SPUtility.GetVersionedGenericSetupPath(absoluteOrRelativePath, desiredPathVersion);
			}
			if (absoluteOrRelativePath.Length >= 2 && absoluteOrRelativePath[0] == '\\' && absoluteOrRelativePath[1] != '\\')
			{
				absoluteOrRelativePath = absoluteOrRelativePath.Substring(1);
			}
			string text = null;
			string text2 = null;
			bool flag = Path.IsPathRooted(absoluteOrRelativePath);
			bool flag2 = Path.HasExtension(absoluteOrRelativePath);
			if (flag)
			{
				text = absoluteOrRelativePath;
			}
			else
			{
				text2 = absoluteOrRelativePath;
				text = SPUtility.GetVersionedGenericSetupPath(text2, desiredPathVersion);
			}
			if (string.IsNullOrEmpty(text))
			{
				absolutePathExists = true;
			}
			else
			{
				new FileIOPermission(FileIOPermissionAccess.Read, text).Assert();
				try
				{
					if ((flag2 && global::System.IO.File.Exists(text)) || (!flag2 && Directory.Exists(text)))
					{
						absolutePathExists = true;
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			if (absolutePathExists)
			{
				return text;
			}
			if (flag)
			{
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(string.Empty, 0);
				string versionedGenericSetupPath2 = SPUtility.GetVersionedGenericSetupPath(string.Empty, desiredPathVersion);
				if (text.StartsWith(versionedGenericSetupPath, StringComparison.OrdinalIgnoreCase))
				{
					text2 = text.Substring(versionedGenericSetupPath.Length);
				}
				else
				{
					if (!text.StartsWith(versionedGenericSetupPath2, StringComparison.OrdinalIgnoreCase))
					{
						return SPUtility.GetGenericSetupPathNoFallback(text);
					}
					text2 = text.Substring(versionedGenericSetupPath2.Length);
				}
			}
			if (text2 != null && text2.Length >= 1)
			{
				int num = desiredPathVersion ?? SPUtility.GetGenericSetupPathVersion();
				if (num > 15)
				{
					num = 15;
				}
				string genericSetupPathBase = SPUtility.GetGenericSetupPathBase();
				string text3 = Path.DirectorySeparatorChar + text2;
				while (--num >= 12)
				{
					string text4 = genericSetupPathBase + SPUtility.GetSetupPathNumberFromCompatibilityLevel((VcompatibilityLevel)num).ToString(CultureInfo.InvariantCulture) + text3;
					if ((flag2 && global::System.IO.File.Exists(text4)) || (!flag2 && Directory.Exists(text4)))
					{
						version = num;
						preVersion = genericSetupPathBase;
						postVersion = text3;
						absolutePathExists = true;
						return text4;
					}
				}
			}
			return text;
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x001BCDC4 File Offset: 0x001BAFC4
		internal static string GetGenericSetupPathBase()
		{
			SPUtility.InitGenericSetupPath();
			return SPUtility.s_genericSetupPathBase;
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x001BCDD0 File Offset: 0x001BAFD0
		internal static int GetGenericSetupPathVersion()
		{
			SPUtility.InitGenericSetupPath();
			return SPUtility.s_genericSetupPathVersion;
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x001BCDDC File Offset: 0x001BAFDC
		internal static string GetGenericSetupPath4(string strSubdir)
		{
			string genericSetupPathBase = SPUtility.GetGenericSetupPathBase();
			if (genericSetupPathBase != null)
			{
				return string.Concat(new object[]
				{
					genericSetupPathBase,
					"14",
					Path.DirectorySeparatorChar,
					strSubdir
				});
			}
			return null;
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x001BCE20 File Offset: 0x001BB020
		internal static string GetGenericSetupPath3(string strSubdir)
		{
			string genericSetupPathBase = SPUtility.GetGenericSetupPathBase();
			if (genericSetupPathBase != null)
			{
				return string.Concat(new object[]
				{
					genericSetupPathBase,
					"12",
					Path.DirectorySeparatorChar,
					strSubdir
				});
			}
			return null;
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x001BCE64 File Offset: 0x001BB064
		internal static string GetGenericSetupPath2(string strSubdir)
		{
			string genericSetupPathBase = SPUtility.GetGenericSetupPathBase();
			if (genericSetupPathBase != null)
			{
				return string.Concat(new object[]
				{
					genericSetupPathBase,
					"60",
					Path.DirectorySeparatorChar,
					strSubdir
				});
			}
			return null;
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x001BCEA6 File Offset: 0x001BB0A6
		internal static string GetRootSetupPath(string strSubdir)
		{
			return SPAdministrationServiceUtilities.GetRootSetupPath(strSubdir);
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x001BCEB0 File Offset: 0x001BB0B0
		internal static string GetRootSetupPath(string strSubdir, int desiredPathVersion)
		{
			string genericSetupPathBase = SPUtility.GetGenericSetupPathBase();
			if (genericSetupPathBase != null)
			{
				return string.Concat(new object[]
				{
					genericSetupPathBase,
					desiredPathVersion.ToString(CultureInfo.InvariantCulture),
					Path.DirectorySeparatorChar,
					strSubdir
				});
			}
			return null;
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x001BCEF9 File Offset: 0x001BB0F9
		internal static string GetLayoutsSetupPath()
		{
			return SPUtility.GetVersionedGenericSetupPath("Template\\layouts", 0);
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x001BCF06 File Offset: 0x001BB106
		internal static string GetLayoutsSetupPath(int desiredPathVersion)
		{
			return SPUtility.GetVersionedGenericSetupPath("Template\\layouts", desiredPathVersion);
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x001BCF13 File Offset: 0x001BB113
		internal static string GetTemplatesSetupPath()
		{
			return SPUtility.GetVersionedGenericSetupPath("Template", 0);
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x001BCF20 File Offset: 0x001BB120
		internal static string GetTemplatesSetupPath(int desiredPathVersion)
		{
			return SPUtility.GetVersionedGenericSetupPath("Template", desiredPathVersion);
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x001BCF2D File Offset: 0x001BB12D
		internal static string GetFeaturesSetupPath()
		{
			return SPUtility.GetVersionedGenericSetupPath("Template\\Features", 0);
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x001BCF3A File Offset: 0x001BB13A
		internal static string GetFeaturesSetupPath(int desiredPathVersion)
		{
			return SPUtility.GetVersionedGenericSetupPath("Template\\Features", desiredPathVersion);
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x001BCF47 File Offset: 0x001BB147
		internal static string GetImagesSetupPath()
		{
			return SPUtility.GetVersionedGenericSetupPath("Template\\images", 0);
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x001BCF54 File Offset: 0x001BB154
		internal static string GetImagesSetupPath(int desiredPathVersion)
		{
			return SPUtility.GetVersionedGenericSetupPath("Template\\images", desiredPathVersion);
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x001BCF61 File Offset: 0x001BB161
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string MakeBrowserCacheSafeLayoutsUrl(string name, bool localizable)
		{
			return SPUtility.MakeBrowserCacheSafeLayoutsUrl(name, null, localizable, 0);
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x001BCF6C File Offset: 0x001BB16C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal static string MakeBrowserCacheSafeLayoutsUrl(string name, string sideBySideToken, bool localizable)
		{
			return SPUtility.MakeBrowserCacheSafeLayoutsUrl(name, sideBySideToken, localizable, 0);
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x001BCF77 File Offset: 0x001BB177
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static string MakeBrowserCacheSafeLayoutsUrl(string name, bool localizable, int desiredVersion)
		{
			return SPUtility.MakeBrowserCacheSafeLayoutsUrl(name, null, localizable, desiredVersion);
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x001BCF84 File Offset: 0x001BB184
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal static string MakeBrowserCacheSafeLayoutsUrl(string name, string sideBySideToken, bool localizable, int desiredVersion)
		{
			Guid guid = new Guid("1A2FEF51-C68D-4D95-9FB2-01D3151086C0");
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (SPUtility.IsLayoutsUrl(name) || SPUtility.IsAxdReference(name))
			{
				ULS.SendTraceTag(17127376U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "MakeBrowserCacheSafeLayoutsUrl: either an layouts or AxdReference name: {0}, StackTrace: {1}", new object[]
				{
					name,
					Environment.StackTrace
				});
				return name;
			}
			if (!SPKillSwitch.IsActivated(new Guid("1C7E15FB-236C-40FD-AE4F-67FADFA24994"), "10/30/2015", "Defensive detection of cases not to MakeBrowserCacheSafeLayoutsUrl"))
			{
				if (name.IndexOf("http", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ULS.SendTraceTag(17127377U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "MakeBrowserCacheSafeLayoutsUrl: name appears to be a full URL: {0}, StackTrace: {1}", new object[]
					{
						name,
						Environment.StackTrace
					});
					return name;
				}
				if (SPWebService.ContainsSideBySideTokenPattern(name))
				{
					ULS.SendTraceTag(17127378U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "MakeBrowserCacheSafeLayoutsUrl: name should not contain SideBySideToken already: {0}, StackTrace: {1}", new object[]
					{
						name,
						Environment.StackTrace
					});
					return name;
				}
			}
			int num = 0;
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (desiredVersion == 0)
			{
				desiredVersion = ((contextWeb == null) ? 15 : contextWeb.Site.CompatibilityLevel);
				ULS.SendTraceTag(2097671U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "desiredVersion: {0}", new object[] { desiredVersion });
			}
			if (desiredVersion < 15)
			{
				sideBySideToken = null;
			}
			if (localizable)
			{
				num = Thread.CurrentThread.CurrentUICulture.LCID;
			}
			string text = desiredVersion + "/";
			string text2 = string.Empty;
			SPWebService contentService = SPWebService.ContentService;
			if (null != contentService)
			{
				text2 = contentService.ResourceTag.ToString(CultureInfo.InvariantCulture);
			}
			if (!string.IsNullOrEmpty(sideBySideToken))
			{
				text = text + sideBySideToken + "/";
			}
			else
			{
				text = text + text2 + "/";
			}
			text = text + num.ToString(CultureInfo.InvariantCulture) + "/" + name;
			string text3 = SPUtility.s_layoutsFileHashCache[text];
			if (text3 == null)
			{
				string text4;
				try
				{
					if (localizable)
					{
						if (!SPKillSwitch.IsActivated(guid, "09/20/2016", "Sev-1 investigation of empty url"))
						{
							ULS.SendTraceTag(20205984U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "MakeBrowserCacheSafeLayoutsUrl: start computing localizable url for key=[{0}], name=[{1}]", new object[] { text, name });
						}
						string filePathForLocalizedLayoutsUrl = SPUtility.GetFilePathForLocalizedLayoutsUrl(ref num, name, sideBySideToken, desiredVersion);
						if (num == 0)
						{
							localizable = false;
						}
						if (!SPUtility.IsPathSubsumed(filePathForLocalizedLayoutsUrl, SPUtility.GetTemplatesSetupPath(desiredVersion)))
						{
							throw new ArgumentException("name");
						}
						if (string.IsNullOrEmpty(sideBySideToken))
						{
							text4 = SPUtility.ComputeFileHash(filePathForLocalizedLayoutsUrl);
						}
						else
						{
							if (!SPKillSwitch.IsActivated(SPUtility.CanonicalizeLayoutsPaths, "9/19/2017", "Canonicalize paths before feeding them to File.Exists.") && !string.Equals(Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(filePathForLocalizedLayoutsUrl, false), filePathForLocalizedLayoutsUrl, StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(24913159U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "MakeBrowserCacheSafeLayoutsUrl: Resource is unsafe. Resource: {0}, StackTrace: {1}", new object[]
								{
									text,
									Environment.StackTrace
								});
							}
							else if (!global::System.IO.File.Exists(filePathForLocalizedLayoutsUrl))
							{
								ULS.SendTraceTag(5017936U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl unknown resource: {0}, StackTrace: {1}", new object[]
								{
									text,
									Environment.StackTrace
								});
							}
							text4 = sideBySideToken;
						}
					}
					else if (name.IndexOf("/", 0, StringComparison.OrdinalIgnoreCase) == -1)
					{
						if (!SPKillSwitch.IsActivated(guid, "09/20/2016", "Sev-1 investigation of empty url"))
						{
							ULS.SendTraceTag(20205985U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "MakeBrowserCacheSafeLayoutsUrl: start computing relative url for key=[{0}], name=[{1}]", new object[] { text, name });
						}
						if (string.IsNullOrEmpty(sideBySideToken))
						{
							text4 = SPUtility.ComputeFileHash(SPUtility.GetVersionedGenericSetupPath("Template\\layouts", desiredVersion) + "/" + name);
						}
						else
						{
							string text5 = string.Concat(new string[]
							{
								SPUtility.GetVersionedGenericSetupPath("Template\\layouts", desiredVersion),
								"/",
								sideBySideToken,
								"/",
								name
							});
							if (!SPKillSwitch.IsActivated(SPUtility.CanonicalizeLayoutsPaths, "9/19/2017", "Canonicalize paths before feeding them to File.Exists.") && !string.Equals(Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(text5, false), text5, StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(24913160U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "MakeBrowserCacheSafeLayoutsUrl: Resource is unsafe. Resource: {0}, StackTrace: {1}", new object[]
								{
									text,
									Environment.StackTrace
								});
							}
							else if (!global::System.IO.File.Exists(text5))
							{
								ULS.SendTraceTag(5017937U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "MakeBrowserCacheSafeLayoutsUrl: Unknown resource: {0}, StackTrace: {1}", new object[]
								{
									text,
									Environment.StackTrace
								});
							}
							text4 = sideBySideToken;
						}
					}
					else
					{
						if (!SPKillSwitch.IsActivated(guid, "09/20/2016", "Sev-1 investigation of empty url"))
						{
							ULS.SendTraceTag(20205986U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "MakeBrowserCacheSafeLayoutsUrl: start computing other types of url for key=[{0}], name=[{1}]", new object[] { text, name });
						}
						string text6 = "/" + SPUtility.GetLayoutsFolder(desiredVersion);
						if (string.IsNullOrEmpty(sideBySideToken))
						{
							text6 = text6 + "/" + sideBySideToken;
						}
						text6 = text6 + "/" + name;
						string text7 = HttpContext.Current.Server.MapPath(text6);
						if (!SPUtility.IsPathSubsumed(text7, SPUtility.GetTemplatesSetupPath(desiredVersion)))
						{
							throw new ArgumentException("name");
						}
						if (string.IsNullOrEmpty(sideBySideToken))
						{
							text4 = SPUtility.ComputeFileHash(text7);
						}
						else
						{
							if (!SPKillSwitch.IsActivated(SPUtility.CanonicalizeLayoutsPaths, "9/19/2017", "Canonicalize paths before feeding them to File.Exists.") && !string.Equals(Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(text7, false), text7, StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(24913161U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "MakeBrowserCacheSafeLayoutsUrl: Resource is unsafe. Resource: {0}, StackTrace: {1}", new object[]
								{
									text,
									Environment.StackTrace
								});
							}
							else if (!global::System.IO.File.Exists(text7))
							{
								ULS.SendTraceTag(5017938U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl unknown resource: {0}, StackTrace: {1}", new object[]
								{
									text,
									Environment.StackTrace
								});
							}
							text4 = sideBySideToken;
						}
					}
				}
				catch (NotSupportedException ex)
				{
					if (!SPKillSwitch.IsActivated(guid, "09/20/2016", "Sev-1 investigation of empty url"))
					{
						ULS.SendTraceTag(2097672U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl NotSupportedException: {0}, exception: {1}, StackTrace: {2}", new object[]
						{
							text,
							ex.ToString(),
							Environment.StackTrace
						});
					}
					else
					{
						ULS.SendTraceTag(20205987U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl NotSupportedException: {0}, StackTrace: {1}", new object[]
						{
							text,
							Environment.StackTrace
						});
					}
					SPUtility.s_layoutsFileHashCache[text] = string.Empty;
					throw new SPException(SPResource.GetString("CannotMakeBrowserCacheSafeLayoutsUrl", new object[] { localizable ? text : name }));
				}
				catch (IOException ex2)
				{
					if (!SPKillSwitch.IsActivated(guid, "09/20/2016", "Sev-1 investigation of empty url"))
					{
						ULS.SendTraceTag(2097673U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl IOException: {0}, exception: {1}, StackTrace: {2}", new object[]
						{
							text,
							ex2.ToString(),
							Environment.StackTrace
						});
					}
					else
					{
						ULS.SendTraceTag(20206016U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl IOException: {0}, StackTrace: {1}", new object[]
						{
							text,
							Environment.StackTrace
						});
					}
					SPUtility.s_layoutsFileHashCache[text] = string.Empty;
					throw new SPException(SPResource.GetString("CannotMakeBrowserCacheSafeLayoutsUrl", new object[] { localizable ? text : name }));
				}
				catch (ArgumentException ex3)
				{
					if (!SPKillSwitch.IsActivated(guid, "09/20/2016", "Sev-1 investigation of empty url"))
					{
						ULS.SendTraceTag(4331615U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl ArgumentException: {0}, exception: {1}, StackTrace: {2}", new object[]
						{
							text,
							ex3.ToString(),
							Environment.StackTrace
						});
					}
					else
					{
						ULS.SendTraceTag(20206017U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl ArgumentException: {0}, StackTrace: {1}", new object[]
						{
							text,
							Environment.StackTrace
						});
					}
					SPUtility.s_layoutsFileHashCache[text] = string.Empty;
					throw new SPException(SPResource.GetString("CannotMakeBrowserCacheSafeLayoutsUrl", new object[] { localizable ? text : name }));
				}
				string text8 = SPUtility.MakeLayoutsUrlCore(contextWeb, name, sideBySideToken, false, localizable, num, desiredVersion);
				text3 = text8;
				if (string.IsNullOrEmpty(sideBySideToken))
				{
					text4 = SPHttpUtility.UrlKeyValueEncode(text4);
					text3 = text3 + "?rev=" + text4;
					if (!string.IsNullOrEmpty(text2))
					{
						text3 = text3 + "TAG" + text2;
					}
				}
				if (!SPKillSwitch.IsActivated(guid, "09/20/2016", "Sev-1 investigation of empty url"))
				{
					ULS.SendTraceTag(20206018U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "MakeBrowserCacheSafeLayoutsUrl: finished computing url, key=[{0}], name=[{1}], url=[{2}], hash=[{3}]", new object[] { text, name, text3, text4 });
				}
				SPUtility.s_layoutsFileHashCache[text] = text3;
			}
			else if (text3.Length == 0)
			{
				if (!SPUtility.EnableCdn || string.IsNullOrEmpty(SPUtility.CdnPrefix) || !SPUtility.EnableSideBySide || string.IsNullOrEmpty(SPUtility.SideBySideToken))
				{
					ULS.SendTraceTag(8233937U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl: resource not available on the FE and CDN is not working either! key=[{0}], EnableCdn=[{1}], CdnPrefix=[{2}], EnableSideBySide=[{3}], SideBySideToken=[{4}]. StackTrace: {5}", new object[]
					{
						text,
						SPUtility.EnableCdn,
						SPUtility.CdnPrefix,
						SPUtility.EnableSideBySide,
						SPUtility.SideBySideToken,
						Environment.StackTrace
					});
					SPQosFailureTagMonitor.AddQosFailureTag(8233937U);
					SPReliabilityMonitorBase.WriteFailureTag(18374862U, "This results in a page rendering improperly", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				}
				else
				{
					ULS.SendTraceTag(2200540U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "CannotMakeBrowserCacheSafeLayoutsUrl: {0}, StackTrace: {1}", new object[]
					{
						text,
						Environment.StackTrace
					});
					SPQosFailureTagMonitor.AddQosFailureTag(2200540U);
				}
				throw new SPException(SPResource.GetString("CannotMakeBrowserCacheSafeLayoutsUrl", new object[] { localizable ? text : name }));
			}
			return text3;
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x001BD958 File Offset: 0x001BBB58
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool SendUpgradeAvailableNotification(SPSite site)
		{
			bool flag;
			using (SPSmtpClient spsmtpClient = new SPSmtpClient(site))
			{
				MailMessage siteUpgradeAvailableMailMessage = MailMessages.GetSiteUpgradeAvailableMailMessage(site);
				flag = spsmtpClient.TrySend(siteUpgradeAvailableMailMessage);
			}
			return flag;
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x001BD998 File Offset: 0x001BBB98
		internal static VcompatibilityLevel GetCompatibilityLevelFromSetupPathVersion(VsetupPathVersion verSetupPath)
		{
			switch (verSetupPath)
			{
			case VsetupPathVersion.vspv2003:
				return VcompatibilityLevel.vcl2003;
			case VsetupPathVersion.vspv2007:
				return VcompatibilityLevel.vcl2007;
			case VsetupPathVersion.vspv2010:
				return VcompatibilityLevel.vcl2010;
			default:
				switch (verSetupPath)
				{
				case VsetupPathVersion.vspv2013:
				case VsetupPathVersion.vspv2014:
					return VcompatibilityLevel.vcl2013;
				default:
					throw new ArgumentException(SPResource.GetString("ArgumentEnumUnsupportedValue", new object[] { verSetupPath }), "verSetupPath");
				}
				break;
			}
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x001BDA00 File Offset: 0x001BBC00
		internal static VsetupPathVersion GetSetupPathVersionFromCompatibilityLevel(VcompatibilityLevel verCompatLevel)
		{
			if (verCompatLevel != (VcompatibilityLevel)0)
			{
				switch (verCompatLevel)
				{
				case VcompatibilityLevel.vcl2003:
					return VsetupPathVersion.vspv2003;
				case VcompatibilityLevel.vcl2007:
					return VsetupPathVersion.vspv2007;
				case VcompatibilityLevel.vcl2010_0:
				case VcompatibilityLevel.vcl2010:
					return VsetupPathVersion.vspv2010;
				case VcompatibilityLevel.vcl2013:
					break;
				default:
					throw new ArgumentException(SPResource.GetString("ArgumentEnumUnsupportedValue", new object[] { verCompatLevel }), "verCompatLevel");
				}
			}
			return VsetupPathVersion.vspv2014;
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x001BDA60 File Offset: 0x001BBC60
		internal static int GetSetupPathNumberFromCompatibilityLevel(VcompatibilityLevel verCompatLevel)
		{
			if (verCompatLevel != (VcompatibilityLevel)0)
			{
				switch (verCompatLevel)
				{
				case VcompatibilityLevel.vcl2003:
					return 60;
				case VcompatibilityLevel.vcl2007:
					return 12;
				case VcompatibilityLevel.vcl2010_0:
				case VcompatibilityLevel.vcl2010:
					return 14;
				case VcompatibilityLevel.vcl2013:
					break;
				default:
					throw new ArgumentException(SPResource.GetString("ArgumentEnumUnsupportedValue", new object[] { verCompatLevel }), "verCompatLevel");
				}
			}
			return 16;
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x001BDAC4 File Offset: 0x001BBCC4
		public static bool IsLayoutsUri(Uri uriToCheck)
		{
			if (null == uriToCheck)
			{
				throw new ArgumentNullException("uriToCheck");
			}
			if (!uriToCheck.IsAbsoluteUri)
			{
				uriToCheck = new Uri(new Uri("http://localhost/"), uriToCheck);
			}
			bool flag = false;
			string text = HttpUtility.UrlDecode(uriToCheck.AbsolutePath);
			if (0 < text.IndexOf(SPUtility.ConcatUrls("/", SPUtility.GetLayoutsFolder(15)), StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			else if (0 < text.IndexOf(SPUtility.ConcatUrls("/", SPUtility.GetLayoutsFolder(14)), StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x001BDB4C File Offset: 0x001BBD4C
		public static bool IsLayoutsItemUri(Uri uriToCheck, string itemLayoutsPath)
		{
			if (null == uriToCheck)
			{
				throw new ArgumentNullException("uriToCheck");
			}
			if (string.IsNullOrEmpty(itemLayoutsPath))
			{
				throw new ArgumentNullException("itemLayoutsPath");
			}
			if (!uriToCheck.IsAbsoluteUri)
			{
				uriToCheck = new Uri(new Uri("http://localhost/"), uriToCheck);
			}
			bool flag = false;
			string text = HttpUtility.UrlDecode(uriToCheck.AbsolutePath);
			if (text.EndsWith(SPUtility.ConcatUrls("/", SPUtility.ConcatUrls(SPUtility.GetLayoutsFolder(15), itemLayoutsPath)), StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			else if (text.EndsWith(SPUtility.ConcatUrls("/", SPUtility.ConcatUrls(SPUtility.GetLayoutsFolder(14), itemLayoutsPath)), StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x001BDBF0 File Offset: 0x001BBDF0
		internal static bool IsOfficeClientIDCRLRequest(HttpContext httpContext)
		{
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(19178778U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "request", httpContext);
			HttpRequest request = httpContext.Request;
			bool flag;
			string text;
			if (request.Headers == null || request.Headers.Count == 0)
			{
				ULS.SendTraceTag(19178779U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No headers found.");
				flag = false;
			}
			else if ((text = request.Headers["X-IDCRL_ACCEPTED"]) == null)
			{
				if (SPOAuthNativeClientAuthenticationService.IsOutlookClient(httpContext))
				{
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(19178780U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "No header with name found. HeaderName: '{0}'.", new object[] { "X-IDCRL_ACCEPTED" });
					flag = false;
				}
			}
			else if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(19178781U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Header value is empty. HeaderName: '{0}'.", new object[] { "X-IDCRL_ACCEPTED" });
				flag = false;
			}
			else if (string.Equals(text, "t", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(19178782U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Header value is true. HeaderName: '{0}'.", new object[] { "X-IDCRL_ACCEPTED" });
				flag = true;
			}
			else if (string.Equals(text, "f", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(19178783U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Header value is false. HeaderName: '{0}'.", new object[] { "X-IDCRL_ACCEPTED" });
				flag = false;
			}
			else
			{
				ULS.SendTraceTag(19178784U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Header value is unknown. HeaderName: '{0}', Value: '{1}'.", new object[] { "X-IDCRL_ACCEPTED", text });
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x001BDD88 File Offset: 0x001BBF88
		private static bool IsRequestingWindowsAuthentication(HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			bool flag = false;
			string text = request.Headers[HttpRequestHeader.Authorization.ToString()];
			if (!string.IsNullOrWhiteSpace(text) && (text.StartsWith("NTLM", StringComparison.OrdinalIgnoreCase) || text.StartsWith("Negotiate", StringComparison.OrdinalIgnoreCase) || text.StartsWith("Basic", StringComparison.OrdinalIgnoreCase)))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x001BDDF4 File Offset: 0x001BBFF4
		internal static bool IsClaimsWindowsAuthenticationOnly(Uri context)
		{
			SPArgumentHelper.LogAndThrowOnRelative(TaggingUtilities.ReserveTag(19178785U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "context", context);
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(context);
			if (settingsForContext == null)
			{
				ULS.SendTraceTag(19178786U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get SPIisSettings for request url. Uri: '{0}'.", new object[] { SPAlternateUrl.ContextUri });
				return false;
			}
			return settingsForContext.UseWindowsClaimsAuthenticationProvider && settingsForContext.ClaimsAuthenticationProviders.Count<SPAuthenticationProvider>() == 1;
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x001BDE68 File Offset: 0x001BC068
		internal static bool IsClaimsTrustedAuthenticationOnly(Uri context)
		{
			SPArgumentHelper.LogAndThrowOnRelative(TaggingUtilities.ReserveTag(19178787U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "context", context);
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(context);
			if (settingsForContext == null)
			{
				ULS.SendTraceTag(19178816U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get SPIisSettings for request url. Uri: '{0}'.", new object[] { SPAlternateUrl.ContextUri });
				return false;
			}
			return settingsForContext.OnlyUseTrustedClaimsAuthenticationProvider && settingsForContext.UseSingleTrustedClaimsAuthenticationProvider;
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x001BDED4 File Offset: 0x001BC0D4
		internal static bool UseCookieForClaimsAuth(HttpContext context)
		{
			bool flag;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOnPremOAuthCookieExchange) && !SPGlobal.IsSPO)
			{
				SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(19178817U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "context", context);
				if (!SPUtility.IsClaimsWindowsAuthenticationOnly(SPAlternateUrl.ContextUri))
				{
					ULS.SendTraceTag(19178818U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Not in windows claims auth only mode so using cookies.");
					return true;
				}
				if (!SPUtility.IsOfficeClientIDCRLRequest(context))
				{
					ULS.SendTraceTag(19178820U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using windows integrated auth.");
					return false;
				}
				if (!SPUtility.IsRequestingWindowsAuthentication(context.Request))
				{
					ULS.SendTraceTag(19178819U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Using IDCRL auth so using cookies.");
					return true;
				}
				flag = false;
			}
			else
			{
				flag = !SPUtility.IsClaimsWindowsAuthenticationOnly(SPAlternateUrl.ContextUri);
			}
			return flag;
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x001BDF94 File Offset: 0x001BC194
		internal static bool HasSPTrustedSecurityTokenIssuer()
		{
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			bool flag = false;
			if (null == localOrThrow)
			{
				ULS.SendTraceTag(19178821U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Couldn't get SPSecurityTokenServiceManager");
				return false;
			}
			if (localOrThrow.TrustedSecurityTokenServices.Count<SPTrustedSecurityTokenService>() >= 1)
			{
				ULS.SendTraceTag(19178822U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "At least one SPTrustedSecurityTokenIssuer is created.");
				return true;
			}
			return flag;
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x001BDFF4 File Offset: 0x001BC1F4
		internal static bool IsBearerSuppressedForOfficeClients()
		{
			bool flag = false;
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			if (null == localOrThrow)
			{
				ULS.SendTraceTag(38073366U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Can't load SPSecurityTokenServiceManager.");
			}
			else
			{
				flag = localOrThrow.SuppressModernAuthForOfficeClients;
			}
			ULS.SendTraceTag(38073367U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "STS setting for SuppressModernAuthForOfficeClients:'{0}'.", new object[] { flag });
			return flag;
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x001BE05C File Offset: 0x001BC25C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void EnsureAuthentication()
		{
			SPWeb spweb = null;
			if (HttpContext.Current != null)
			{
				spweb = (SPWeb)HttpContext.Current.Items["HttpHandlerSPWeb"];
			}
			SPUtility.EnsureAuthentication(spweb);
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x001BE092 File Offset: 0x001BC292
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void EnsureAuthentication(SPWeb web)
		{
			if (web == null || !SPUtilityInternal.IsUserAuthenticated)
			{
				SPUtility.SendAccessDeniedHeader(new UnauthorizedAccessException());
			}
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x001BE0A8 File Offset: 0x001BC2A8
		private static bool IfNecessarySend401(HttpContext context, SPIisSettings iisSettings, bool isSOAP, bool isBrowserRequest)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (iisSettings == null)
			{
				throw new ArgumentNullException("iisSettings");
			}
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			ULSCat ulscat = ULSCat.msoulscat_WSS_ClaimsAuthentication;
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
			bool flag2;
			if (!iisSettings.UseClaimsAuthentication)
			{
				flag2 = true;
				stringBuilder.Append("Legacy Windows Authentication: Sending 401 ");
				ulscat = ULSCat.msoulscat_WSS_General;
			}
			else if (iisSettings.OnlyUseWindowsClaimsAuthenticationProvider)
			{
				flag2 = true;
				stringBuilder.Append("Claims Windows Sign-In: Sending 401 ");
			}
			else if (SPUtility.IsForceWindowsOnlyRequest(context.Request))
			{
				flag2 = true;
				stringBuilder.Append("Claims Windows Sign-In: Request forced to send 401 ");
			}
			else if (context.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] != null)
			{
				flag2 = true;
				stringBuilder.Append("Claims Windows Sign-In: Pipeline forced to send 401 ");
			}
			else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUserNotPrivileged500BugForSOAP) && SPUtility.IsRequestForOAuthNeedingAuthentication(context))
			{
				flag2 = true;
				stringBuilder.Append("OAuth: Sending 401");
			}
			else
			{
				flag2 = false;
			}
			if (!flag2)
			{
				flag2 = false;
			}
			else if (context.Items["ForcedSignout"] != null)
			{
				flag2 = true;
				stringBuilder.Append("for request '{0}' because the user being forced to reauthenticate.");
			}
			else if (!SPUtilityInternal.IsUserAuthenticated)
			{
				flag2 = true;
				stringBuilder.Append("for request '{0}' because the user is not authenticated and resource requires authentication.");
			}
			else if (!isBrowserRequest)
			{
				flag2 = true;
				stringBuilder.Append("for request '{0}' because the request is not from a browser.");
			}
			else if (isSOAP)
			{
				flag2 = true;
				stringBuilder.Append("for request '{0}' because the request is a SOAP request.");
			}
			else
			{
				flag2 = false;
			}
			if (!flag2)
			{
				ULS.SendTraceTag(19543187U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Not sending 401 for request '{0}' because the request or user doesn't need it.", new object[] { SPAlternateUrl.ContextUri });
			}
			else
			{
				ULS.SendTraceTag(19543188U, ulscat, ulstraceLevel, stringBuilder.ToString(), new object[] { SPAlternateUrl.ContextUri });
				if (DeltaPage.IsStartPage && HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null && !HttpContext.Current.User.Identity.IsAuthenticated)
				{
					ULS.SendTraceTag(19543189U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "401 UNAUTHORIZED on " + context.Request.Url + ": start.aspx is anonymously accessible but could not be shown to the user.  The most likely reason for this is that the master page contains a control which requires secure properties from an SPWeb (or other SharePoint object).  A control which requires this type of data must be inside an AjaxDelta.");
				}
				if (Microsoft.SharePoint.Client.Utility.IsClientQuery(context) || SPUtility.IsResponseEndDisallowed(context))
				{
					ULS.SendTraceTag(19543190U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Throw UnauthorizedAccessException instead of SPUtilityInternal.Send401 for client.svc request.");
					throw SPUtility.CreateUnauthorizedAccessExceptionWithHttpStatusCode(HttpStatusCode.Unauthorized);
				}
				context.Response.Clear();
				context.Response.RedirectLocation = null;
				SPUtilityInternal.Send401(context);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x001BE308 File Offset: 0x001BC508
		private static bool IsRequestForOAuthNeedingAuthentication(HttpContext context)
		{
			bool flag = false;
			if (SPUtilityInternal.IsUserAuthenticated)
			{
				flag = false;
			}
			else if (SPApplicationRequestHelper.IsOAuthRequest(context) || SPApplicationRequestHelper.IsOAuthHeader(SPApplicationRequestHelper.GetAuthorizationHeader(context.Request)))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x001BE340 File Offset: 0x001BC540
		private static string BuildMsoFbaHeaderReturnUrl()
		{
			string text = null;
			try
			{
				Uri uri = new Uri(SPAlternateUrl.ContextUri, "/");
				using (SPSite spsite = new SPSite(uri.AbsoluteUri, SPUserToken.SystemAccount))
				{
					Uri uri2;
					if (!Uri.TryCreate("/" + SPUtility.GetLayoutsFolder(spsite) + "/error.aspx", UriKind.Relative, out uri2))
					{
						ULS.SendTraceTag(19543191U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Couldn't build error url.");
					}
					else
					{
						text = new Uri(uri, uri2).AbsoluteUri;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19543192U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Exception building MSO-FBA return url header. Exception: '{0}'.", new object[] { ex });
			}
			return text;
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x001BE40C File Offset: 0x001BC60C
		internal static bool HandleAccessDenied(HttpContext context, bool allowCompleteRequest = false)
		{
			return SPUtility.HandleAccessDenied(context, null, allowCompleteRequest);
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x001BE418 File Offset: 0x001BC618
		private static bool HandleAccessDenied(HttpContext context, Exception exception, bool allowCompleteRequest = false)
		{
			bool flag = false;
			bool flag2 = false;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					if (context == null)
					{
						throw new ArgumentNullException("context");
					}
					if (context.Request == null)
					{
						throw new UnauthorizedAccessException();
					}
					SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
					if (settingsForContext == null)
					{
						ULS.SendTraceTag(19543193U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not load SPIisSettings for {0}.", new object[] { SPAlternateUrl.ContextUri });
						return false;
					}
					flag2 = Microsoft.SharePoint.Client.Utility.IsClientQuery(context) || SPUtility.IsResponseEndDisallowed(context);
					bool flag3 = (SPUtility.IsBrowserRequest(context.Request) || SPUtility.IsMobileBrowserRequest(context.Request)) && !SPUtility.IsNonBrowserRequest(context.Request) && !flag2;
					bool flag4 = SPApplicationRequestHelper.IsOAuthRequest(context);
					bool flag5 = false;
					bool flag6 = false;
					SPUtility.IsSOAPOrWECRequest(out flag5, out flag6);
					context.Items["ResponseEnded"] = false;
					flag = SPUtility.IfNecessarySend401(context, settingsForContext, flag5, flag3);
					if (!flag && flag3 && !flag5)
					{
						if (SPUtilityInternal.IsUserAuthenticated)
						{
							string text = context.Request.RawUrl.ToUpperInvariant();
							if (SPUtilityInternal.StsContains(text, "AccessDenied.aspx"))
							{
								throw new UnauthorizedAccessException();
							}
							Uri uri = new Uri(context.Request.Url, context.Request.RawUrl);
							string empty = string.Empty;
							bool flag7 = true;
							if (SPUtility.CheckAndAcceptInvitations(uri.ToString(), out empty) && !string.IsNullOrWhiteSpace(empty))
							{
								try
								{
									flag7 = false;
									SPUtility.Redirect(empty, SPRedirectFlags.Default, context);
								}
								catch (Exception ex)
								{
									if (!(ex is ThreadAbortException) || context.Response.StatusCode != 302)
									{
										ULS.SendExceptionTag(19993879U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex, "SPUtility.HandleAccessDenied: An exception occurred when redirecting to resource file.", new object[0]);
										flag7 = true;
									}
								}
							}
							if (flag7)
							{
								SPUtility.RedirectToAccessDeniedPage(context);
							}
							flag = true;
						}
						else if (!settingsForContext.IsAnonymousOnly)
						{
							string text2 = context.Request.RawUrl.ToUpperInvariant();
							if (!SPUtilityInternal.StsContains(text2, "Authenticate.aspx"))
							{
								if (SPUtility.IsCurrentRequestInitialMDSStartPage())
								{
									if (SPUtility.TryModifyCurrentResponseForUnauthorizedMDSRequest(context, SPAlternateUrl.ContextUri))
									{
										flag = true;
									}
									else
									{
										ULS.SendTraceTag(19543195U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPUtility.HandleAccessDenied: This is an MDS start page but MDS Handler failed to change response. [AlternateUrl:{0}] [RequestPath:{1}]", new object[]
										{
											SPAlternateUrl.ContextUri.AbsoluteUri,
											text2
										});
									}
								}
								else if (!SPKillSwitch.IsActivated(new Guid("aa17a0e2-3c6b-4cdd-b0db-3e7bcc08a3ae"), "03/05/2018", "SPIN_AuthZen_ResponseCodeReEnforced.") && !string.IsNullOrWhiteSpace(context.Request.ContentType) && context.Request.ContentType.Contains("application/json"))
								{
									ULS.SendTraceTag(36487565U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPUtility.HandleAccessDenied: This is json request. [AlternateUrl:{0}] [RequestPath:{1}]", new object[]
									{
										SPAlternateUrl.ContextUri.AbsoluteUri,
										text2
									});
									SPUtilityInternal.Send403(context, false);
								}
								else
								{
									ULS.SendTraceTag(19543196U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPUtility.HandleAccessDenied: This is not an MDS start page, continue with redirect to authenticate.aspx. [AlternateUrl:{0}] [RequestPath:{1}]", new object[]
									{
										SPAlternateUrl.ContextUri.AbsoluteUri,
										text2
									});
									string text3 = "Authenticate.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(context.Request.RawUrl);
									SPUtility.Redirect(text3, SPRedirectFlags.RelativeToLayoutsPage, context);
									flag = true;
								}
							}
						}
						else
						{
							SPUtilityInternal.Send403(context, false);
						}
					}
					if (!flag)
					{
						flag = SPUtility.HandleAccessDeniedForNonBrowsers(context, flag3, flag4, flag2, allowCompleteRequest);
					}
				}
				catch (UnauthorizedAccessException)
				{
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x001BE7C4 File Offset: 0x001BC9C4
		private static bool HandleAccessDeniedForNonBrowsers(HttpContext context, bool isBrowserRequest, bool isOAuthRequest, bool shouldAlwaysThrow, bool allowCompleteRequest = false)
		{
			bool flag = false;
			if (!isBrowserRequest)
			{
				ULS.SendTraceTag(20826119U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Handling access denied for non browser request. IsOAuth: '{0}'.", new object[] { isOAuthRequest });
				bool flag2 = false;
				if (!isOAuthRequest)
				{
					string components = context.Request.Url.GetComponents(UriComponents.PathAndQuery, UriFormat.UriEscaped);
					UriBuilder uriBuilder = new UriBuilder(SPAlternateUrl.ContextUri);
					Uri uri;
					Uri.TryCreate(FormsAuthentication.LoginUrl, UriKind.RelativeOrAbsolute, out uri);
					if (uri.IsAbsoluteUri)
					{
						uriBuilder.Path = uri.GetComponents(UriComponents.Path, UriFormat.UriEscaped);
					}
					else
					{
						uriBuilder.Path = Uri.UnescapeDataString(uri.OriginalString);
					}
					if (!components.EndsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						uriBuilder.Query = string.Concat(new string[]
						{
							SPGlobal.strReturnUrl,
							"=/",
							SPUtility.ContextLayoutsFolder,
							"/error.aspx&Source=",
							HttpUtility.UrlEncode(components)
						});
					}
					else
					{
						uriBuilder.Query = SPGlobal.strReturnUrl + "=/" + SPUtility.ContextLayoutsFolder + "/error.aspx";
					}
					if (context.Response.Headers["X-Forms_Based_Auth_Required"] == null && !flag2)
					{
						string absoluteUri = uriBuilder.Uri.AbsoluteUri;
						context.Response.Headers.Add("X-Forms_Based_Auth_Required", absoluteUri);
					}
					if (context.Response.Headers["X-Forms_Based_Auth_Return_Url"] == null && !flag2)
					{
						bool flag3 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseFixedMsoFbaChallenge);
						if (flag3)
						{
							ULS.SendTraceTag(20826120U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "UseFixedMsoFbaChallenge is enabled.");
							string text = SPUtility.BuildMsoFbaHeaderReturnUrl();
							if (text != null)
							{
								context.Response.Headers.Add("X-Forms_Based_Auth_Return_Url", text);
							}
							else
							{
								ULS.SendTraceTag(20826121U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "UseFixedMsoFbaChallenge is enabled but couldn't generate new header.");
								flag3 = false;
							}
						}
						if (!flag3)
						{
							ULS.SendTraceTag(20826122U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "Using legacy MSO-FBA header.");
							Uri uri2;
							Uri.TryCreate("/" + SPUtility.ContextLayoutsFolder + "/error.aspx", UriKind.Relative, out uri2);
							string absoluteUri2 = new Uri(SPAlternateUrl.ContextUri, uri2).AbsoluteUri;
							context.Response.Headers.Add("X-Forms_Based_Auth_Return_Url", absoluteUri2);
						}
					}
				}
				if (!shouldAlwaysThrow)
				{
					ULS.SendTraceTag(20826123U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Setting content length to zero since we are about to send 403.");
					context.Response.Headers.Remove("Content-Length");
					context.Response.Headers.Add("Content-Length", "0");
				}
				if (context.Response.Headers["X-MSDAVEXT_Error"] == null && !flag2)
				{
					string text2 = "917656; ";
					string @string = SPResource.GetString("FormsAuthenticationNotBrowser", new object[0]);
					text2 += HttpUtility.UrlEncode(@string);
					context.Response.Headers.Add("X-MSDAVEXT_Error", text2);
				}
				context.Response.RedirectLocation = string.Empty;
				if (shouldAlwaysThrow)
				{
					ULS.SendTraceTag(20826124U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Throw UnauthorizedAccessException instead of SPUtilityInternal.Send403 for client.svc request.");
					throw SPUtility.CreateUnauthorizedAccessExceptionWithHttpStatusCode(HttpStatusCode.Forbidden);
				}
				ULS.SendTraceTag(20826125U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Sending 403 for access denied.");
				SPUtilityInternal.Send403(context, allowCompleteRequest);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x001BEAF0 File Offset: 0x001BCCF0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static void HandleAccessDenied(Exception ex)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null || Microsoft.SharePoint.Client.Utility.IsClientQuery(httpContext) || SPUtility.IsResponseEndDisallowed(httpContext))
			{
				ULS.SendTraceTag(19543202U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Access Denied. There is no HTTP context or it's CSOM calls. Rethrow exception: {0}", new object[] { ex.ToString() });
				throw ex;
			}
			Page page = httpContext.Handler as Page;
			if (page != null)
			{
				ScriptManager current = ScriptManager.GetCurrent(page);
				if (current != null && current.IsInAsyncPostBack)
				{
					throw ex;
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
			{
				string text = ex.StackTrace;
				if (string.IsNullOrEmpty(text))
				{
					text = SPUtility.StackTraceString(1);
				}
				ULS.SendTraceTag(19543203U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Access Denied. Exception: {0}, StackTrace:{1}.", new object[] { ex.Message, text });
			}
			SPUtility.HandleAccessDenied(httpContext, ex, false);
			throw ex;
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x001BEBC4 File Offset: 0x001BCDC4
		[ClientCallable]
		internal static SPFile CreateWikiPageInContextWeb([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWikiPageCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (string.IsNullOrEmpty(parameters.ServerRelativeUrl) || !parameters.ServerRelativeUrl.StartsWith("/", StringComparison.Ordinal))
			{
				throw SPUtility.GetStandardArgumentException("parameters.ServerRelativeUrl");
			}
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				throw new InvalidOperationException();
			}
			SPWeb web = SPContext.Current.Web;
			string webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(parameters.ServerRelativeUrl);
			string containingList = web.Request.GetContainingList(web.Url, SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(webRelativeUrlFromUrl, false)), true, false);
			if (string.IsNullOrEmpty(containingList))
			{
				throw new SPException(SPResource.GetString("CannotFindListContainer", new object[] { parameters.ServerRelativeUrl }));
			}
			Guid guid = new Guid(containingList);
			SPList splist = web.Lists[guid];
			splist.CheckPermissions(SPBasePermissions.AddListItems);
			if (SPListTemplateType.WebPageLibrary != splist.BaseTemplate)
			{
				throw new SPException(SPResource.GetString("OnlyInWikiLibraries", new object[0]));
			}
			SPFile spfile = SPUtility.CreateNewWikiPage(splist, parameters.ServerRelativeUrl);
			SPListItem item = spfile.Item;
			string text = parameters.WikiHtmlContent;
			if (text == null)
			{
				text = "";
			}
			item["WikiField"] = text;
			item.UpdateOverwriteVersion();
			if ((splist.ForceCheckout || item.MissingRequiredFields) && !SPUtility.IsCheckedOut(item))
			{
				spfile.CheckOut();
			}
			return spfile;
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x001BED2C File Offset: 0x001BCF2C
		internal static bool IsDutyOfCarePeoplePicker()
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DisableSearchPeoplePicker))
			{
				return false;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseFindPeopleInPeoplePicker) && SPUtility.ShouldUseFindPeopleInPeoplePicker())
			{
				return true;
			}
			bool flag = false;
			flag = SPUtility.IsDutyOfCarePeoplePickerTenant();
			if (flag)
			{
				try
				{
					if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
					{
						ULS.SendTraceTag(17838215U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "Allowing tenant administrator to override DutyOfCare setting of true");
						flag = false;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17838216U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Exception calling IsCurrentUserTenantAdministrator. DutyOfCare=true. Message:'{0}'.", new object[] { ex.Message });
				}
			}
			return flag;
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x001BEDC4 File Offset: 0x001BCFC4
		private static bool IsDutyOfCarePeoplePickerTenant()
		{
			bool flag = false;
			SPSiteSubscription subscriptionFromSPContextOrDefault;
			if ((subscriptionFromSPContextOrDefault = SPUtility.GetSubscriptionFromSPContextOrDefault()) == null)
			{
				ULS.SendTraceTag(17838217U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "IsDutyOfCarePeoplePickerTenant:Could not get site subscription.");
			}
			else
			{
				flag = SPUtility.IsDutyOfCarePeoplePickerTenant(subscriptionFromSPContextOrDefault);
			}
			return flag;
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x001BEE00 File Offset: 0x001BD000
		private static bool IsDutyOfCarePeoplePickerTenant(SPSiteSubscription subscription)
		{
			bool flag = false;
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(subscription);
				if (settings == null)
				{
					ULS.SendTraceTag(17838218U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "IsDutyOfCarePeoplePickerTenant:Could not get site subscription settings object. Subscription: '{0}',  Key: '{1}'.", new object[] { subscription.Id, "DutyOfCarePeoplePicker" });
				}
				else if (!settings.TryGetProperty("DutyOfCarePeoplePicker", out flag))
				{
					ULS.SendTraceTag(17838219U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "IsDutyOfCarePeoplePickerTenant:Could not get site subscription settings key value. Subscription: '{0}',  Key: '{1}'.", new object[] { subscription.Id, "DutyOfCarePeoplePicker" });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17838220U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "IsDutyOfCarePeoplePickerTenant: Exception getting SubscriptionSettings or key value. Message: '{0}'.", new object[] { ex.Message });
			}
			return flag;
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x001BEED0 File Offset: 0x001BD0D0
		internal static bool IsDutyOfCarePeoplePicker(SPWeb web)
		{
			if (SPKillSwitch.IsActivated(SPUtility.s_StopUsingSpcontext, "10/16/2017", "Stop using SPContext."))
			{
				return SPUtility.IsDutyOfCarePeoplePicker();
			}
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(25167817U), ULSCat.msoulscat_WSS_Flighting, "web", web);
			bool flag;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DisableSearchPeoplePicker))
			{
				ULS.SendTraceTag(25167818U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "IsDutyOfCarePeoplePicker: The DisableSearchPeoplePicker flight is not enabled.");
				flag = false;
			}
			else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseFindPeopleInPeoplePicker) && SPUtility.ShouldUseFindPeopleInPeoplePicker(web))
			{
				ULS.SendTraceTag(25167819U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "IsDutyOfCarePeoplePicker: ShouldUseFindPeopleInPeoplePicker returned true so returning true.");
				flag = true;
			}
			else if (web.Site == null)
			{
				ULS.SendTraceTag(25167820U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "IsDutyOfCarePeoplePicker: Could not get site from web. Defaulting to false.");
				flag = false;
			}
			else if (web.Site.SiteSubscription == null)
			{
				ULS.SendTraceTag(25167821U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "IsDutyOfCarePeoplePicker: Could not get site subscription from web. Defaulting to false.");
				flag = false;
			}
			else
			{
				flag = SPUtility.IsDutyOfCarePeoplePickerTenant(web.Site.SiteSubscription);
			}
			return flag;
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x001BEFC8 File Offset: 0x001BD1C8
		internal static bool ShouldUseFindPeopleInPeoplePicker()
		{
			bool flag = SPUtility.ShouldUseFindPeopleInPeoplePickerInTenant();
			return SPUtility.CheckOverrideForShouldUseFindPeopleInPeoplePicker(flag);
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x001BEFE8 File Offset: 0x001BD1E8
		private static bool CheckOverrideForShouldUseFindPeopleInPeoplePicker(bool shouldUseFindPeopleInTenant)
		{
			bool flag = shouldUseFindPeopleInTenant;
			try
			{
				if (flag)
				{
					ULS.SendTraceTag(18429345U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ShouldUseFindPeopleInPeoplePicker:Tenant site subscription setting 'UseFindPeopleInPeoplePicker' return 'True'.");
					if (!SPTenantAdmin.IsCurrentUserTenantAdministrator())
					{
						ULS.SendTraceTag(18429344U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ShouldUseFindPeopleInPeoplePicker:Current user is not tenant administrator.");
					}
					else
					{
						flag = false;
						ULS.SendTraceTag(18429347U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ShouldUseFindPeopleInPeoplePicker:Current user is tenant administrator.");
					}
				}
				else
				{
					ULS.SendTraceTag(18429346U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ShouldUseFindPeopleInPeoplePicker:Tenant site subscription setting 'UseFindPeopleInPeoplePicker' return 'False'.");
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(20039255U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ShouldUseFindPeopleInPeoplePicker:Get UnauthorizedAccessException, user may not have permission. ErrorMessage: '{0}'.", new object[] { ex.ToString() });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20039256U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ShouldUseFindPeopleInPeoplePicker:Exception calling ShouldUseFindPeopleInPeoplePicker. ErrorMessage: '{0}'.", new object[] { ex2.ToString() });
			}
			return flag;
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x001BF0D8 File Offset: 0x001BD2D8
		private static bool ShouldUseFindPeopleInPeoplePickerInTenant()
		{
			bool flag = false;
			SPSiteSubscription subscriptionFromSPContextOrDefault = SPUtility.GetSubscriptionFromSPContextOrDefault();
			if (subscriptionFromSPContextOrDefault == null)
			{
				ULS.SendTraceTag(18429376U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "ShouldUseFindPeopleInPeoplePickerInTenant: Could not get site subscription.");
			}
			else
			{
				flag = SPUtility.ShouldUseFindPeopleInPeoplePickerInTenant(subscriptionFromSPContextOrDefault);
			}
			return flag;
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x001BF110 File Offset: 0x001BD310
		private static bool ShouldUseFindPeopleInPeoplePickerInTenant(SPSiteSubscription subscription)
		{
			bool flag = false;
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(subscription);
				if (settings == null)
				{
					ULS.SendTraceTag(18429377U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Verbose, "ShouldUseFindPeopleInPeoplePickerInTenant:Could not get site subscription settings object. Subscription: '{0}', Key: '{1}'.", new object[] { subscription.Id, "UseFindPeopleInPeoplePicker" });
				}
				else if (!settings.TryGetProperty("UseFindPeopleInPeoplePicker", out flag))
				{
					ULS.SendTraceTag(18429378U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Verbose, "ShouldUseFindPeopleInPeoplePickerInTenant:Could not get site subscription settings key value. Subscription: '{0}', Key: '{1}', Value: '{2}'.", new object[] { subscription.Id, "UseFindPeopleInPeoplePicker", flag });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18429379U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "ShouldUseFindPeopleInPeoplePickerInTenant: Exception getting SubscriptionSettings or key value. Message: '{0}'.", new object[] { ex.Message });
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x001BF1E8 File Offset: 0x001BD3E8
		internal static bool ShouldUseFindPeopleInPeoplePicker(SPWeb web)
		{
			if (SPKillSwitch.IsActivated(SPUtility.s_StopUsingSpcontext, "10/16/2017", "Stop using SPContext."))
			{
				return SPUtility.ShouldUseFindPeopleInPeoplePicker();
			}
			if (web == null)
			{
				return SPUtility.ShouldUseFindPeopleInPeoplePicker();
			}
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(25167822U), ULSCat.msoulscat_WSS_SiteSubscription, "web", web);
			bool flag = false;
			if (web.Site == null)
			{
				ULS.SendTraceTag(25167823U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "ShouldUseFindPeopleInPeoplePicker: Could not get site from web.");
			}
			else if (web.Site.SiteSubscription == null)
			{
				ULS.SendTraceTag(25167824U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Verbose, "ShouldUseFindPeopleInPeoplePicker: Could not get site subscription from web.");
			}
			else
			{
				flag = SPUtility.ShouldUseFindPeopleInPeoplePickerInTenant(web.Site.SiteSubscription);
				flag = SPUtility.CheckOverrideForShouldUseFindPeopleInPeoplePicker(flag);
			}
			return flag;
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x001BF294 File Offset: 0x001BD494
		internal static string GetFarmInitializationSetting(string propertyName, bool throwIfValueIsEmpty = false)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(18429380U), ULSCat.msoulscat_WSS_WebControls, "propertyName", propertyName);
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				ULS.SendTraceTag(18429381U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPFarm object is NULL");
				throw new InvalidOperationException("SPFarm object is NULL");
			}
			string value = local.InitializationSettings.GetValue<string>(propertyName);
			if (throwIfValueIsEmpty && string.IsNullOrEmpty(value))
			{
				string text = string.Format("[GetFarmInitializationSetting] Could not find a property: '{0}'.", propertyName);
				ULS.SendTraceTag(18429382U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
				throw new InvalidOperationException(text);
			}
			return value;
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x001BF32C File Offset: 0x001BD52C
		internal static SPSiteSubscription GetSubscriptionFromSPContextOrDefault()
		{
			SPSiteSubscription spsiteSubscription = null;
			if (!SPContext.IsCurrentContextInitialized)
			{
				ULS.SendTraceTag(17838221U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "GetSubscription:Could not get site subscription because context not initialized.");
			}
			else if (SPContext.Current == null)
			{
				ULS.SendTraceTag(17838222U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "GetSubscription:Could not get site subscription because SPContext.Current is null.");
			}
			else if (SPContext.Current.Site == null)
			{
				ULS.SendTraceTag(17838223U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "GetSubscription:Could not get site subscription because Site is null.");
			}
			else
			{
				try
				{
					spsiteSubscription = SPContext.Current.SiteSubscription;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17838224U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "GetSubscription:Could not get site subscription because SPContext.Current.SiteSubscription threw '{0}'.", new object[] { ex.Message });
				}
			}
			return spsiteSubscription;
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x001BF3E8 File Offset: 0x001BD5E8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public static IList<SPPrincipalInfo> SearchPrincipals(SPWebApplication webApp, SPUrlZone? urlZone, string input, SPPrincipalType scopes, SPPrincipalSource sources, int maxCount, out bool reachMaxCount)
		{
			reachMaxCount = false;
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			input = input.Trim();
			if (maxCount <= 0 || scopes == SPPrincipalType.None || sources == SPPrincipalSource.None || string.IsNullOrEmpty(input))
			{
				return new List<SPPrincipalInfo>();
			}
			ICollection<SPUrlZone> collection = null;
			if (urlZone != null)
			{
				collection = new List<SPUrlZone>();
				collection.Add(urlZone.Value);
			}
			else if (webApp != null && webApp.IisSettings != null)
			{
				collection = webApp.IisSettings.Keys;
			}
			List<SPPrincipalResolver> list = SPUserUtility.CreatePrincipalResolvers(webApp, collection, urlZone, null, null, false, false);
			return SPUtility.SearchPrincipalFromResolvers(list, input, scopes, sources, null, maxCount, out reachMaxCount, null);
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x001BF484 File Offset: 0x001BD684
		[ClientCallableMethod(Name = "SearchPrincipalsUsingContextWeb", ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
		internal static IList<SPPrincipalInfo> SearchPrincipalsUsingContextWeb([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string input, SPPrincipalType scopes, SPPrincipalSource sources, string groupName, int maxCount)
		{
			SPWeb web = SPContext.Current.Web;
			if (web == null)
			{
				throw new SPException(SPResource.GetString("ContextWebNotFound", new object[0]));
			}
			SPGroupCollection siteGroups = web.SiteGroups;
			SPUserCollection spuserCollection = null;
			if (!string.IsNullOrEmpty(groupName))
			{
				SPGroup spgroup = siteGroups[groupName];
				if (spgroup != null)
				{
					spuserCollection = spgroup.Users;
				}
			}
			return SPUtility.SearchPrincipals_Client(web, input, scopes, sources, spuserCollection, maxCount);
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x001BF4E4 File Offset: 0x001BD6E4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public static IList<SPPrincipalInfo> SearchWindowsPrincipals(SPWebApplication webApp, string input, SPPrincipalType scopes, int maxCount, out bool reachMaxCount)
		{
			return SPUtility.SearchWindowsPrincipals(webApp, input, false, scopes, maxCount, out reachMaxCount);
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x001BF4F4 File Offset: 0x001BD6F4
		internal static IList<SPPrincipalInfo> SearchWindowsPrincipals(SPWebApplication webApp, string input, bool includeUpnInOperations, SPPrincipalType scopes, int maxCount, out bool reachMaxCount)
		{
			reachMaxCount = false;
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			input = input.Trim();
			if (maxCount <= 0 || scopes == SPPrincipalType.None || string.IsNullOrEmpty(input))
			{
				return new List<SPPrincipalInfo>();
			}
			ICollection<SPUrlZone> collection = new List<SPUrlZone>();
			List<SPPrincipalResolver> list = SPUserUtility.CreatePrincipalResolvers(webApp, collection, null, null, null, true, includeUpnInOperations);
			return SPUtility.SearchPrincipalFromResolvers(list, input, scopes, SPPrincipalSource.Windows, null, maxCount, out reachMaxCount, null);
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x001BF55C File Offset: 0x001BD75C
		[ClientCallable(Name = "SearchPrincipals", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		internal static IList<SPPrincipalInfo> SearchPrincipals_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web, [ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters();
			clientPeoplePickerQueryParameters.AllowEmailAddresses = false;
			clientPeoplePickerQueryParameters.AllowMultipleEntities = true;
			clientPeoplePickerQueryParameters.MaximumEntitySuggestions = maxCount;
			clientPeoplePickerQueryParameters.PrincipalType = scopes;
			clientPeoplePickerQueryParameters.PrincipalSource = sources;
			clientPeoplePickerQueryParameters.QueryString = input;
			clientPeoplePickerQueryParameters.Web = web;
			if (usersContainer != null && usersContainer.UserCollectionType == SPUserCollectionType.UCT_GroupUsers && usersContainer.WithinGroup != null)
			{
				clientPeoplePickerQueryParameters.SharePointGroup = usersContainer.WithinGroup;
				clientPeoplePickerQueryParameters.SharePointGroupID = usersContainer.WithinGroup.ID;
			}
			List<PickerEntity> list2 = ClientPeoplePicker.ClientPeoplePickerSearchUser_Client(clientPeoplePickerQueryParameters);
			if (list2 != null)
			{
				foreach (PickerEntity pickerEntity in list2)
				{
					SPPrincipalInfo principalInfoFromPickerEntity = SPUtility.GetPrincipalInfoFromPickerEntity(null, false, pickerEntity);
					if (!principalInfoFromPickerEntity.IsShareByEmailGuestUser && (usersContainer == null || usersContainer.GetByLoginNoThrow(principalInfoFromPickerEntity.LoginName) != null))
					{
						list.Add(principalInfoFromPickerEntity);
					}
				}
			}
			return list;
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x001BF660 File Offset: 0x001BD860
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public static IList<SPPrincipalInfo> SearchPrincipals(SPWeb web, string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount)
		{
			return SPUtility.SearchPrincipals(web, input, false, scopes, sources, usersContainer, maxCount, out reachMaxCount);
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x001BF674 File Offset: 0x001BD874
		internal static IList<SPPrincipalInfo> SearchPrincipalsUsingFindPeople(SPWeb web, string input, bool includeUpnInOperations, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			reachMaxCount = false;
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters();
			clientPeoplePickerQueryParameters.AllowEmailAddresses = false;
			clientPeoplePickerQueryParameters.AllowMultipleEntities = true;
			clientPeoplePickerQueryParameters.MaximumEntitySuggestions = maxCount;
			clientPeoplePickerQueryParameters.PrincipalType = scopes;
			clientPeoplePickerQueryParameters.PrincipalSource = sources;
			clientPeoplePickerQueryParameters.QueryString = input;
			clientPeoplePickerQueryParameters.Web = web;
			if (usersContainer != null && usersContainer.UserCollectionType == SPUserCollectionType.UCT_GroupUsers && usersContainer.WithinGroup != null)
			{
				clientPeoplePickerQueryParameters.SharePointGroup = usersContainer.WithinGroup;
				clientPeoplePickerQueryParameters.SharePointGroupID = usersContainer.WithinGroup.ID;
			}
			List<PickerEntity> list2 = ClientPeoplePicker.SearchEntityUsingFindPeople(clientPeoplePickerQueryParameters);
			if (list2 != null)
			{
				foreach (PickerEntity pickerEntity in list2)
				{
					SPPrincipalInfo principalInfoFromPickerEntity = SPUtility.GetPrincipalInfoFromPickerEntity(null, false, pickerEntity);
					if (usersContainer == null || usersContainer.GetByLoginNoThrow(principalInfoFromPickerEntity.LoginName) != null)
					{
						list.Add(principalInfoFromPickerEntity);
					}
				}
			}
			return list;
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x001BF774 File Offset: 0x001BD974
		internal static IList<SPPrincipalInfo> SearchPrincipals(SPWeb web, string input, bool includeUpnInOperations, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				ULS.SendTraceTag(22147277U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Unexpected, "User does not have permissions necessary for search. Web: '{0}'.", new object[] { web.ID });
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
			if (web.Site == null || web.Site.WebApplication == null || web.Site.WebApplication.PeoplePickerSettings == null)
			{
				throw new ArgumentNullException("web");
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseFindPeopleInPeoplePicker) && SPUtility.ShouldUseFindPeopleInPeoplePicker(web))
			{
				ULS.SendTraceTag(19693889U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "Trying SearchPrincipals using FindPeople");
				return SPUtility.SearchPrincipalsUsingFindPeople(web, input, false, scopes, sources, usersContainer, maxCount, out reachMaxCount);
			}
			if (web.IsADAccountCreationMode || web.Site.WebApplication.PeoplePickerSettings.OnlySearchWithinSiteCollection)
			{
				sources = SPPrincipalSource.UserInfoList;
			}
			else if ((sources & SPPrincipalSource.Windows) != SPPrincipalSource.None && web.Site.IisSettings != null && web.Site.IisSettings.AuthenticationMode != AuthenticationMode.Windows && !web.Site.IisSettings.UseClaimsAuthentication && web.Site.WebApplication.PeoplePickerSettings.NoWindowsAccountsForNonWindowsAuthenticationMode)
			{
				sources ^= SPPrincipalSource.Windows;
			}
			reachMaxCount = false;
			input = input.Trim();
			if (maxCount <= 0 || scopes == SPPrincipalType.None || sources == SPPrincipalSource.None || string.IsNullOrEmpty(input))
			{
				return new List<SPPrincipalInfo>();
			}
			Dictionary<SPPrincipalInfo, bool> dictionary = new Dictionary<SPPrincipalInfo, bool>(SPPrincipalInfoEqualityComparer.EqualityComparer);
			if ((sources & SPPrincipalSource.UserInfoList) != SPPrincipalSource.None && (scopes & (SPPrincipalType.User | SPPrincipalType.SecurityGroup | SPPrincipalType.SharePointGroup)) != SPPrincipalType.None)
			{
				try
				{
					if (SPUtility.IsDutyOfCarePeoplePicker(web))
					{
						ULS.SendTraceTag(17838225U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "SearchPrincipals: DutyOfCarePeoplePicker is true, therefore not searching for entities in UserInfo");
					}
					else
					{
						List<SPPrincipalInfo> list = SPUserUtility.SearchUserInfoList(web, input, scopes, usersContainer, maxCount, out reachMaxCount);
						if (reachMaxCount || list.Count >= maxCount)
						{
							return SPUtility.SortPrincipalInfo(list);
						}
						foreach (SPPrincipalInfo spprincipalInfo in list)
						{
							if (!dictionary.ContainsKey(spprincipalInfo))
							{
								dictionary.Add(spprincipalInfo, true);
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(17838226U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "Error in searching user '{0}' in user info list: {1}.", new object[] { input, ex2 });
				}
			}
			List<SPPrincipalResolver> list2 = SPUserUtility.CreatePrincipalResolvers(web.Site.WebApplication, web.Site.WebApplication.IisSettings.Keys, new SPUrlZone?(web.Site.Zone), null, web.GetSiteUserAccountDirectoryPath(), false, includeUpnInOperations);
			return SPUtility.SearchPrincipalFromResolvers(list2, input, scopes, sources, usersContainer, maxCount, out reachMaxCount, dictionary);
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x001BFA44 File Offset: 0x001BDC44
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		private static IList<SPPrincipalInfo> SearchPrincipalFromResolvers(List<SPPrincipalResolver> resolvers, string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount, Dictionary<SPPrincipalInfo, bool> usersDict)
		{
			reachMaxCount = false;
			if (usersDict == null)
			{
				usersDict = new Dictionary<SPPrincipalInfo, bool>(SPPrincipalInfoEqualityComparer.EqualityComparer);
			}
			int i = 0;
			while (i < resolvers.Count)
			{
				SPPrincipalResolver spprincipalResolver = resolvers[i];
				try
				{
					if (spprincipalResolver.SupportsPrincipal(scopes, sources))
					{
						bool flag = false;
						List<SPPrincipalInfo> list = spprincipalResolver.SearchPrincipals(input, scopes, sources, usersContainer, maxCount, out flag);
						for (int j = 0; j < list.Count; j++)
						{
							if (!usersDict.ContainsKey(list[j]))
							{
								usersDict.Add(list[j], true);
								if (usersDict.Count >= maxCount)
								{
									if (flag || j != list.Count - 1)
									{
										reachMaxCount = true;
										break;
									}
									break;
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
					ULS.SendTraceTag(17838227U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "Error in resolving user. User: '{0}', ResolverInformation: '{1}', Exception: '{2}', ExceptionStackTrace: '{3}', CurrentStack: '{4}'.", new object[]
					{
						input,
						(spprincipalResolver == null) ? string.Empty : spprincipalResolver.Information,
						ex,
						ex.StackTrace,
						text ?? string.Empty
					});
				}
				if (usersDict.Count >= maxCount)
				{
					if (i != resolvers.Count - 1)
					{
						reachMaxCount = true;
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			return SPUtility.SortPrincipalInfo(usersDict.Keys);
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x001BFB9C File Offset: 0x001BDD9C
		private static IList<SPPrincipalInfo> SortPrincipalInfo(IEnumerable<SPPrincipalInfo> principals)
		{
			SortedList<string, SPPrincipalInfo> sortedList = new SortedList<string, SPPrincipalInfo>();
			foreach (SPPrincipalInfo spprincipalInfo in principals)
			{
				string text = spprincipalInfo.LoginName.ToLowerInvariant();
				string text2 = string.Concat(new object[] { spprincipalInfo.DisplayName, " ", text, spprincipalInfo.IsSharePointGroup });
				if (!sortedList.ContainsKey(text2))
				{
					sortedList.Add(text2, spprincipalInfo);
				}
			}
			return sortedList.Values;
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x001BFC44 File Offset: 0x001BDE44
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPPrincipalInfo ResolvePrincipal(SPWebApplication webApp, SPUrlZone? urlZone, string input, SPPrincipalType scopes, SPPrincipalSource sources, bool inputIsEmailOnly)
		{
			bool flag = webApp != null && webApp.IisSettings.Count == 0;
			if (!flag && webApp != null && webApp.UseClaimsAuthentication && SPGlobal.IsSPO)
			{
				Uri responseUri = webApp.GetResponseUri(SPUrlZone.Default);
				ULS.SendTraceTag(17838228U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Checking if this is a claims web app with no root site collection.  Url of web app is '{0}'.", new object[] { responseUri.ToString() });
				flag = !SPSite.Exists(responseUri);
				ULS.SendTraceTag(17838229U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Root site {0}.", new object[] { flag ? "does not exist" : "exists" });
			}
			return SPUtility.ResolvePrincipalInternal(null, webApp, urlZone, input, scopes, sources, null, inputIsEmailOnly, flag);
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x001BFD04 File Offset: 0x001BDF04
		[ClientCallableMethod(Name = "ResolvePrincipalInCurrentContext", ClientLibraryTargets = ClientLibraryTargets.RESTful, CacheReturnValue = false)]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permission to Browse UserInfo list.")]
		internal static SPPrincipalInfo ResolvePrincipalInCurrentContext([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)] string input, SPPrincipalType scopes, SPPrincipalSource sources, bool inputIsEmailOnly, bool addToUserInfoList, bool matchUserInfoList = false)
		{
			SPWeb web = SPContext.Current.Web;
			if (web == null)
			{
				ULS.SendTraceTag(17838230U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Unexpected, "Current context SPWeb is null.");
				throw new SPException(SPResource.GetString("ContextWebNotFound", new object[0]));
			}
			return SPUtility.ResolvePrincipal(web, input, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList);
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x001BFD5C File Offset: 0x001BDF5C
		internal static SPPrincipalInfo ResolvePrincipal(SPWeb web, string input, SPPrincipalType scopes, SPPrincipalSource sources, bool inputIsEmailOnly, bool addToUserInfoList, bool matchUserInfoList)
		{
			if (web == null)
			{
				throw new SPException(SPResource.GetString("ContextWebNotFound", new object[0]));
			}
			string text;
			if (input != null)
			{
				text = input;
				input = input.Trim();
			}
			else
			{
				text = "null";
			}
			if (matchUserInfoList && SPPrincipalType.User != (SPPrincipalType.User & scopes) && SPPrincipalType.SecurityGroup != (SPPrincipalType.SecurityGroup & scopes))
			{
				ULS.SendTraceTag(17838231U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.High, "Request is asking for match to be in the user info list but the scopes indicate that we aren't looking for items that can be in the user info list. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList });
			}
			if (matchUserInfoList && !addToUserInfoList && SPPrincipalSource.UserInfoList != (sources & SPPrincipalSource.UserInfoList))
			{
				ULS.SendTraceTag(17838232U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.High, "Request is asking for match to be in the user info list but the sources don't include the user info list and we aren't adding the match to the user info list. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList });
			}
			SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(web, input, scopes, sources, null, inputIsEmailOnly);
			if (addToUserInfoList && spprincipalInfo != null && spprincipalInfo.PrincipalId < 0 && (SPPrincipalType.User == spprincipalInfo.PrincipalType || SPPrincipalType.SecurityGroup == spprincipalInfo.PrincipalType))
			{
				SPPrincipalInfo spprincipalInfo2 = spprincipalInfo;
				web.SiteUsers.Add(spprincipalInfo.LoginName, spprincipalInfo.Email, spprincipalInfo.DisplayName, string.Empty, spprincipalInfo.OtherMails);
				spprincipalInfo = SPUtility.ResolvePrincipal(web, matchUserInfoList ? spprincipalInfo.LoginName : input, spprincipalInfo.PrincipalType, matchUserInfoList ? SPPrincipalSource.UserInfoList : sources, null, inputIsEmailOnly);
				if (spprincipalInfo == null)
				{
					ULS.SendTraceTag(17838233U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Unexpected, "No match for resolve operation after just adding item. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}', AddedItemLoginName: '{7}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList, spprincipalInfo2.LoginName });
				}
			}
			if (spprincipalInfo != null && matchUserInfoList && spprincipalInfo.PrincipalId < 0 && string.Compare(input, spprincipalInfo.LoginName, StringComparison.OrdinalIgnoreCase) != 0 && (spprincipalInfo.PrincipalType == SPPrincipalType.User || spprincipalInfo.PrincipalType == SPPrincipalType.SecurityGroup))
			{
				ULS.SendTraceTag(17838234U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Found prinicpal but not a match in user info list so re-running resolve. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}', MatchPrincipalId: '{7}', MatchLoginName: '{8}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList, spprincipalInfo.PrincipalId, spprincipalInfo.LoginName });
				SPPrincipalInfo spprincipalInfo3 = SPUtility.ResolvePrincipal(web, spprincipalInfo.LoginName, spprincipalInfo.PrincipalType, SPPrincipalSource.UserInfoList, null, inputIsEmailOnly);
				if (spprincipalInfo3 != null)
				{
					ULS.SendTraceTag(17838235U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Found prinicpal from user info list. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}', MatchPrincipalId: '{7}', MatchLoginName: '{8}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList, spprincipalInfo3.PrincipalId, spprincipalInfo3.LoginName });
					spprincipalInfo = spprincipalInfo3;
				}
				else
				{
					ULS.SendTraceTag(17838236U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Match was not found from user info list so using previous result. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}', MatchPrincipalId: '{7}', MatchLoginName: '{8}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList, spprincipalInfo.PrincipalId, spprincipalInfo.LoginName });
				}
			}
			else if (spprincipalInfo == null)
			{
				ULS.SendTraceTag(17838237U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "No match for resolve operation. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList });
			}
			else if (!matchUserInfoList)
			{
				ULS.SendTraceTag(17838238U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Verbose, "Match user to be in user info list is not enabled for this operation so go with the found item. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}', MatchLoginName: '{7}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList, spprincipalInfo.LoginName });
			}
			else if (-1 != spprincipalInfo.PrincipalId)
			{
				ULS.SendTraceTag(17838239U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Verbose, "Match found in user info list.SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}', MatchPrincipalId: '{7}', MatchLoginName: '{8}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList, spprincipalInfo.PrincipalId, spprincipalInfo.LoginName });
			}
			else if (string.IsNullOrEmpty(input) || string.Equals(input, spprincipalInfo.LoginName, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(17838240U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Match was found with fully qualified input but it wasn't in the user info list. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}',  PrincipalLoginName: '{7}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList, spprincipalInfo.LoginName });
			}
			else if (SPPrincipalType.User != spprincipalInfo.PrincipalType && SPPrincipalType.SecurityGroup != spprincipalInfo.PrincipalType)
			{
				ULS.SendTraceTag(17838241U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Match was found but it is of a type that can't be from the user info list. SPWeb: '{0}', Input: '{1}', Scopes: '{2}', Sources: '{3}', InputIsEmailOnly: '{4}', AddToUserInfoList: '{5}', MatchUserInfoList: '{6}', PrincipalType: '{7}', PrincipalLoginName: '{8}'.", new object[] { web.ID, text, scopes, sources, inputIsEmailOnly, addToUserInfoList, matchUserInfoList, spprincipalInfo.PrincipalType, spprincipalInfo.LoginName });
			}
			return spprincipalInfo;
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x001C0428 File Offset: 0x001BE628
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPPrincipalInfo ResolvePrincipal(SPWeb web, string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, bool inputIsEmailOnly)
		{
			if (web == null || web.Site == null || web.Site.WebApplication == null || web.Site.WebApplication.IisSettings == null)
			{
				throw new ArgumentNullException();
			}
			bool flag = web.Site.WebApplication.IisSettings.Count == 0;
			if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				ULS.SendTraceTag(22147278U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Unexpected, "User does not have permissions necessary for resolve. Web: '{0}'.", new object[] { web.ID });
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
			if (web.IsADAccountCreationMode)
			{
				sources = SPPrincipalSource.UserInfoList;
			}
			else if ((sources & SPPrincipalSource.Windows) != SPPrincipalSource.None && web.Site.IisSettings != null && web.Site.IisSettings.AuthenticationMode != AuthenticationMode.Windows && web.Site.WebApplication.PeoplePickerSettings != null && web.Site.WebApplication.PeoplePickerSettings.NoWindowsAccountsForNonWindowsAuthenticationMode)
			{
				sources ^= SPPrincipalSource.Windows;
			}
			SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipalInternal(web, null, null, input, scopes, sources, usersContainer, inputIsEmailOnly, flag);
			if (usersContainer != null && spprincipalInfo != null && spprincipalInfo.PrincipalType != SPPrincipalType.SharePointGroup && usersContainer.GetByLoginNoThrow(spprincipalInfo.LoginName) == null)
			{
				return null;
			}
			if (spprincipalInfo == null && SPWorkflowIdentityMapper.IsGroupResolveRequestFromWorkflow2013(scopes, input))
			{
				spprincipalInfo = SPWorkflowIdentityMapper.ResolveGroupForWorkflow(web, input, inputIsEmailOnly);
			}
			return spprincipalInfo;
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x001C0584 File Offset: 0x001BE784
		internal static SPPrincipalInfo ResolvePrincipal(SPWeb web, string input, SPPrincipalType scopes, string[] entityTypes, SPPrincipalSource sources, SPUserCollection usersContainer, bool inputIsEmailOnly)
		{
			if (web == null)
			{
				ULS.SendTraceTag(17838242U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Unexpected, "SPWeb is null.");
				throw new ArgumentNullException("web");
			}
			if (web.Site == null)
			{
				ULS.SendTraceTag(17838243U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Unexpected, "SPWeb.Site is null. Web: '{0}'.", new object[] { web.ID });
				throw new ArgumentException(null, "web");
			}
			if (null == web.Site.WebApplication)
			{
				ULS.SendTraceTag(17838272U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Unexpected, "SPWeb.Site.WebApplication is null. Web: '{0}'.", new object[] { web.ID });
				throw new ArgumentException(null, "web");
			}
			if (web.Site.WebApplication.IisSettings == null)
			{
				ULS.SendTraceTag(17838273U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Unexpected, "SPWeb.Site.WebApplication.IisSettings is null. Web: '{0}'.", new object[] { web.ID });
				throw new ArgumentException(null, "web");
			}
			if (!SPClaimEntityTypes.ArePrincipalTypeAndEntityTypeConsistent(scopes, entityTypes))
			{
				ULS.SendTraceTag(17838274U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Unexpected, "The scopes and entity types are not consistent. Web: '{0}'.", new object[] { web.ID });
				throw new InvalidOperationException();
			}
			if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				ULS.SendTraceTag(17838275U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Unexpected, "User does not have permissions necessary for resolve. Web: '{0}'.", new object[] { web.ID });
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
			if (web.IsADAccountCreationMode)
			{
				ULS.SendTraceTag(17838276U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Web is in AD account creation mode so setting scope to UserInfoList. Web: '{0}'.", new object[] { web.ID });
				sources = SPPrincipalSource.UserInfoList;
			}
			else if ((sources & SPPrincipalSource.Windows) != SPPrincipalSource.None && web.Site.IisSettings != null && web.Site.IisSettings.AuthenticationMode != AuthenticationMode.Windows && web.Site.WebApplication.PeoplePickerSettings != null && web.Site.WebApplication.PeoplePickerSettings.NoWindowsAccountsForNonWindowsAuthenticationMode)
			{
				ULS.SendTraceTag(17838277U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Removing windows scopes. Web: '{0}'.", new object[] { web.ID });
				sources ^= SPPrincipalSource.Windows;
			}
			bool flag = 0 == web.Site.WebApplication.IisSettings.Count;
			SPUtility.SPPrincipalEntityType spprincipalEntityType = new SPUtility.SPPrincipalEntityType(scopes, entityTypes);
			SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipalInternalV2(web, null, null, input, spprincipalEntityType, sources, usersContainer, inputIsEmailOnly, flag);
			if (usersContainer != null && spprincipalInfo != null && SPPrincipalType.SharePointGroup != spprincipalInfo.PrincipalType && usersContainer.GetByLoginNoThrow(spprincipalInfo.LoginName) == null)
			{
				ULS.SendTraceTag(17838278U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Resolve item is not in users container so discarding match. Web: '{0}'.", new object[] { web.ID });
				spprincipalInfo = null;
			}
			else if (spprincipalInfo == null)
			{
				ULS.SendTraceTag(17838279U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "No resolved matching item. Web: '{0}'.", new object[] { web.ID });
			}
			else
			{
				ULS.SendTraceTag(17838280U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Found resolved matching item. Web: '{0}'.", new object[] { web.ID });
			}
			return spprincipalInfo;
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x001C08D4 File Offset: 0x001BEAD4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable(Name = "ResolvePrincipal", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permission to Browse UserInfo list.")]
		public static SPPrincipalInfo ResolvePrincipal_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web, [ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)] string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, bool inputIsEmailOnly)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPPrincipalInfo spprincipalInfo = null;
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters();
			clientPeoplePickerQueryParameters.AllowEmailAddresses = true;
			clientPeoplePickerQueryParameters.AllowMultipleEntities = false;
			clientPeoplePickerQueryParameters.MaximumEntitySuggestions = 1;
			clientPeoplePickerQueryParameters.PrincipalSource = sources;
			clientPeoplePickerQueryParameters.PrincipalType = scopes;
			clientPeoplePickerQueryParameters.QueryString = input;
			clientPeoplePickerQueryParameters.Web = web;
			if (usersContainer != null && usersContainer.UserCollectionType == SPUserCollectionType.UCT_GroupUsers && usersContainer.WithinGroup != null)
			{
				clientPeoplePickerQueryParameters.SharePointGroup = usersContainer.WithinGroup;
				clientPeoplePickerQueryParameters.SharePointGroupID = usersContainer.WithinGroup.ID;
			}
			PickerEntity pickerEntity = ClientPeoplePicker.ClientPeoplePickerResolveUser_Client(clientPeoplePickerQueryParameters);
			if (pickerEntity != null)
			{
				SPPrincipalInfo principalInfoFromPickerEntity = SPUtility.GetPrincipalInfoFromPickerEntity(null, inputIsEmailOnly, pickerEntity);
				if (!principalInfoFromPickerEntity.IsShareByEmailGuestUser)
				{
					spprincipalInfo = principalInfoFromPickerEntity;
				}
			}
			if (usersContainer != null && spprincipalInfo != null && spprincipalInfo.PrincipalType != SPPrincipalType.SharePointGroup && usersContainer.GetByLoginNoThrow(spprincipalInfo.LoginName) == null)
			{
				return null;
			}
			return spprincipalInfo;
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x001C09A4 File Offset: 0x001BEBA4
		internal static bool IsClaimsAuthOperation(SPWeb web, SPWebApplication webApplication, SPPrincipalType scopes)
		{
			bool flag = false;
			if (scopes == SPPrincipalType.SharePointGroup)
			{
				return false;
			}
			if (web != null)
			{
				flag = web.Site.WebApplication.UseClaimsAuthentication;
			}
			else if (null != webApplication)
			{
				flag = webApplication.UseClaimsAuthentication;
			}
			return flag;
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x001C09E0 File Offset: 0x001BEBE0
		internal static Uri GetClaimsOperationUri(SPWebApplication webApplication, SPUrlZone? urlZone)
		{
			return SPUtility.GetClaimsOperationUri(null, webApplication, urlZone);
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x001C09EC File Offset: 0x001BEBEC
		internal static Uri GetClaimsOperationUri(SPWeb web)
		{
			return SPUtility.GetClaimsOperationUri(web, null, null);
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x001C0A0C File Offset: 0x001BEC0C
		internal static Uri GetClaimsOperationUri(SPWeb web, SPWebApplication webApplication, SPUrlZone? urlZone)
		{
			Uri uri = null;
			if (web != null)
			{
				uri = new Uri(web.Url);
			}
			else if (null != webApplication)
			{
				uri = webApplication.GetResponseUri((urlZone != null) ? urlZone.Value : SPUrlZone.Default);
				if (SPClaimsOperationContext.Current == null || (SPClaimsOperationSource.SiteWithSiteSubscription != SPClaimsOperationContext.Current.Source && SPClaimsOperationSource.SiteWithoutSiteSubscription != SPClaimsOperationContext.Current.Source))
				{
					SPThreadContext.Items["SPActiveDirectoryClaimProviderIgnoreContext"] = null;
				}
			}
			return uri;
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x001C0A81 File Offset: 0x001BEC81
		internal static SPClaimProviderOperationOptions GetClaimsOperationMode(SPWebApplication webApplication, SPUrlZone? urlZone)
		{
			return SPUtility.GetClaimsOperationMode(null, webApplication, urlZone);
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x001C0A8C File Offset: 0x001BEC8C
		internal static SPClaimProviderOperationOptions GetClaimsOperationMode(SPWeb web)
		{
			return SPUtility.GetClaimsOperationMode(web, null, null);
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x001C0AAC File Offset: 0x001BECAC
		internal static SPClaimProviderOperationOptions GetClaimsOperationMode(SPWeb web, SPWebApplication webApplication, SPUrlZone? urlZone)
		{
			SPClaimProviderOperationOptions spclaimProviderOperationOptions = SPClaimProviderOperationOptions.None;
			if (null != webApplication && urlZone == null)
			{
				spclaimProviderOperationOptions |= SPClaimProviderOperationOptions.AllZones;
			}
			if (web != null)
			{
				spclaimProviderOperationOptions |= SPClaimProviderOperationOptions.AllZones;
			}
			return spclaimProviderOperationOptions;
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x001C0ADC File Offset: 0x001BECDC
		internal static SPPrincipalInfo GetPrincipalInfoFromPickerEntity(SPPrincipalInfo user, bool inputIsEmailOnly, PickerEntity entity)
		{
			SPPrincipalInfo spprincipalInfo;
			if (user != null && SPUtility.StsCompareStrings(user.LoginName, entity.Key))
			{
				spprincipalInfo = user;
			}
			else
			{
				int num = -1;
				string text = entity.EntityData[PeopleEditor.PeopleInfo.SPUserId] as string;
				if (string.IsNullOrEmpty(text) || !int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
				{
					text = entity.EntityData[PeopleEditor.PeopleInfo.SPGroupId] as string;
					if (!string.IsNullOrEmpty(text))
					{
						int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num);
					}
				}
				spprincipalInfo = new SPPrincipalInfo(inputIsEmailOnly ? MatchType.EmailAddress : MatchType.AccountName, SPClaimEntityTypes.ConvertToPrincipalType(entity.EntityType), entity.Key, num, entity.EntityData[PeopleEditorEntityDataKeys.Email] as string, entity.EntityData[PeopleEditorEntityDataKeys.SIPAddress] as string, entity.EntityData[PeopleEditorEntityDataKeys.MobilePhone] as string, entity.DisplayText, entity.EntityData[PeopleEditorEntityDataKeys.Department] as string, entity.EntityData[PeopleEditorEntityDataKeys.JobTitle] as string, PeopleEditor.FIsGuestUserEntity(entity));
			}
			if (spprincipalInfo != null)
			{
				ULS.SendTraceTag(17838281U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPUtility:GetPrincipalInfoFromPickerEntity: Principal Info:[MatchType={0}, PrincipalType={1},LoginName={2},Id={3},Email={4},Sip={5}]", new object[] { spprincipalInfo.MatchType, spprincipalInfo.PrincipalType, spprincipalInfo.LoginName, spprincipalInfo.PrincipalId, spprincipalInfo.Email, spprincipalInfo.SIPAddress });
			}
			return spprincipalInfo;
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x001C0C60 File Offset: 0x001BEE60
		private static SPPrincipalInfo ResolvePrincipalClaimsV2(SPWeb web, SPWebApplication webApplication, SPUrlZone? urlZone, string input, SPUtility.SPPrincipalEntityType types, SPPrincipalSource sources, SPPrincipalInfo user, bool inputIsEmailOnly)
		{
			SPPrincipalInfo spprincipalInfo = null;
			PickerEntity[] array = null;
			string text = string.Format(CultureInfo.InvariantCulture, "Web: '{0}', WebApp: '{1}', Input: '{2}', PrincipalType: '{3}', PrincipalSource: '{4}'", new object[]
			{
				(web != null) ? web.ID.ToString() : "null",
				(webApplication != null) ? webApplication.Id.ToString() : "null",
				input ?? "",
				types.Scopes,
				sources
			});
			if ((sources & SPPrincipalSource.MembershipProvider) != SPPrincipalSource.None || (sources & SPPrincipalSource.RoleProvider) != SPPrincipalSource.None)
			{
				Uri claimsOperationUri = SPUtility.GetClaimsOperationUri(web, webApplication, urlZone);
				SPClaimProviderOperationOptions claimsOperationMode = SPUtility.GetClaimsOperationMode(web, webApplication, urlZone);
				if (inputIsEmailOnly)
				{
					SPClaim spclaim = new SPClaim(global::System.IdentityModel.Claims.ClaimTypes.Email, input, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.SecurityTokenService));
					array = SPClaimProviderOperations.Resolve(claimsOperationUri, claimsOperationMode, null, types.EntityTypes, spclaim);
				}
				else if (SPClaimEncodingManager.IsEncodedClaim(input))
				{
					array = SPClaimProviderOperations.Resolve(claimsOperationUri, claimsOperationMode, null, types.EntityTypes, SPClaimEncodingManager.DecodeClaim(input));
				}
				else
				{
					array = SPClaimProviderOperations.Resolve(claimsOperationUri, claimsOperationMode, null, types.EntityTypes, input);
				}
			}
			if (array != null && array.Length == 1 && array[0].MultipleMatches.Count != 0)
			{
				ULS.SendTraceTag(17838282U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Verbose, "Found multiple matches from single provider for resolution. {0}.", new object[] { text });
			}
			else if (array != null && array.Length == 1 && array[0].MultipleMatches.Count == 0)
			{
				spprincipalInfo = SPUtility.GetPrincipalInfoFromPickerEntity(user, inputIsEmailOnly, array[0]);
				ULS.SendTraceTag(17838283U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Verbose, "Found unique match for resolution. {0}.", new object[] { text });
			}
			else if (array != null && array.Length > 1)
			{
				ULS.SendTraceTag(17838284U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Found multiple matches for resolution. {0}, MatchCount: '{1}'.", new object[] { text, array.Length });
			}
			if (spprincipalInfo == null && user != null)
			{
				spprincipalInfo = user;
				ULS.SendTraceTag(17838285U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Verbose, "Using user info list match for resolution. {0}.", new object[] { text });
			}
			return spprincipalInfo;
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x001C0E7C File Offset: 0x001BF07C
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static SPPrincipalInfo ResolvePrincipalInternal(SPWeb web, SPWebApplication webApp, SPUrlZone? urlZone, string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, bool inputIsEmailOnly, bool alwaysAddWindowsResolver)
		{
			SPUtility.SPPrincipalEntityType spprincipalEntityType = new SPUtility.SPPrincipalEntityType(scopes, sources, web, webApp, urlZone);
			return SPUtility.ResolvePrincipalInternalV2(web, webApp, urlZone, input, spprincipalEntityType, sources, usersContainer, inputIsEmailOnly, alwaysAddWindowsResolver);
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x001C0EAC File Offset: 0x001BF0AC
		private static SPPrincipalInfo ResolvePrincipalClaimsV2UsingFindPeople(SPWeb web, string input, SPPrincipalType scopes, SPUserCollection usersContainer, SPPrincipalSource sources, bool inputIsEmailOnly)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPPrincipalInfo spprincipalInfo = null;
			List<PickerEntity> list = ClientPeoplePicker.ResolveEntityUsingFindPeople(new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters
			{
				AllowEmailAddresses = true,
				AllowMultipleEntities = false,
				MaximumEntitySuggestions = 1,
				PrincipalSource = sources,
				PrincipalType = scopes,
				QueryString = input
			});
			if (list != null && list.Count != 0)
			{
				SPPrincipalInfo principalInfoFromPickerEntity = SPUtility.GetPrincipalInfoFromPickerEntity(null, inputIsEmailOnly, list[0]);
				spprincipalInfo = principalInfoFromPickerEntity;
			}
			if (usersContainer != null && spprincipalInfo != null && spprincipalInfo.PrincipalType != SPPrincipalType.SharePointGroup && usersContainer.GetByLoginNoThrow(spprincipalInfo.LoginName) == null)
			{
				return null;
			}
			return spprincipalInfo;
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x001C0F44 File Offset: 0x001BF144
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		private static SPPrincipalInfo ResolvePrincipalInternalV2(SPWeb web, SPWebApplication webApp, SPUrlZone? urlZone, string input, SPUtility.SPPrincipalEntityType types, SPPrincipalSource sources, SPUserCollection usersContainer, bool inputIsEmailOnly, bool alwaysAddWindowsResolver)
		{
			if (input != null)
			{
				input = input.Trim();
			}
			if (string.IsNullOrEmpty(input))
			{
				ULS.SendTraceTag(17838291U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Input is null or empty so skipping resolve.");
				return null;
			}
			bool flag = SPUtility.IsClaimsAuthOperation(web, webApp, types.Scopes);
			string text = null;
			SPPrincipalResolver spprincipalResolver = null;
			SPWebApplication spwebApplication = webApp;
			if (spwebApplication == null && web != null)
			{
				spwebApplication = web.Site.WebApplication;
			}
			if (((!flag && !inputIsEmailOnly) || (flag && alwaysAddWindowsResolver)) && (sources & (SPPrincipalSource.UserInfoList | SPPrincipalSource.Windows)) != SPPrincipalSource.None && SPUtility.ShouldUseSidResolver(input, spwebApplication, inputIsEmailOnly))
			{
				try
				{
					bool flag2 = alwaysAddWindowsResolver || spwebApplication == null;
					if (!flag2 && spwebApplication != null)
					{
						if (web == null && urlZone != null)
						{
							flag2 = webApp.IisSettings[urlZone.Value].AuthenticationMode == AuthenticationMode.Windows;
						}
						else
						{
							foreach (SPIisSettings spiisSettings in spwebApplication.IisSettings.Values)
							{
								if (spiisSettings.AuthenticationMode == AuthenticationMode.Windows)
								{
									flag2 = true;
									break;
								}
							}
						}
					}
					if (flag2)
					{
						string text2 = null;
						string text3 = null;
						SPAdvApi32.SID_NAME_USE sid_NAME_USE = SPAdvApi32.SID_NAME_USE.SidTypeInvalid;
						SecurityIdentifier securityIdentifier = (SecurityIdentifier)new NTAccount(input).Translate(typeof(SecurityIdentifier));
						byte[] array = new byte[securityIdentifier.BinaryLength];
						securityIdentifier.GetBinaryForm(array, 0);
						text = PeopleEditor.GetAccountFromSid(array, out text2, out text3, out sid_NAME_USE);
						if (sid_NAME_USE == SPAdvApi32.SID_NAME_USE.SidTypeWellKnownGroup && SPUserUtility.ShouldWellknownGroupBeTreatedAsUser(securityIdentifier))
						{
							sid_NAME_USE = SPAdvApi32.SID_NAME_USE.SidTypeUser;
						}
						if (SPUserUtility.IsAllowedAccount(text2, web, webApp))
						{
							spprincipalResolver = new SPActiveDirectoryPrincipalBySIDResolver(web, (web == null) ? webApp : web.Site.WebApplication, text2, text, array, sid_NAME_USE, false);
						}
					}
				}
				catch (IdentityNotMappedException ex)
				{
					ULS.SendTraceTag(17838292U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Could not find idenitty for input. Input: '{0}', Exception: '{1}'.", new object[] { input, ex });
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(17838293U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Exception getting AD sid resolver. Input: '{0}', Exception: '{1}'.", new object[] { input, ex2 });
				}
			}
			SPPrincipalInfo spprincipalInfo = null;
			if (web != null && (sources & SPPrincipalSource.UserInfoList) != SPPrincipalSource.None)
			{
				if (SPUtility.IsDutyOfCarePeoplePicker(web))
				{
					ULS.SendTraceTag(17838294U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "ResolvePrincipalInternal2:Not resolving entities through UserInfo because of DutyOfCarePeoplePicker");
				}
				else
				{
					try
					{
						spprincipalInfo = SPUserUtility.ResolveAgainstUserInfoList(web, input, inputIsEmailOnly, text, types.Scopes);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(17838295U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Error in resolving user in userinfo list. Input: '{0}', Exception: '{1}'.", new object[] { input, ex3 });
					}
					if (spprincipalInfo == null)
					{
						ULS.SendTraceTag(17838296U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "No match in user info list. Input : {0}.", new object[] { input });
					}
					else
					{
						if (spprincipalInfo.MatchType == MatchType.AccountName || spprincipalInfo.MatchType == MatchType.MobilePhone)
						{
							ULS.SendTraceTag(17838297U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Found match in user info list. Input : {0}.", new object[] { input });
							return spprincipalInfo;
						}
						ULS.SendTraceTag(17838298U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Discarding found match in user info list because it's not on the account name or mobile phone. Input : {0}.", new object[] { input });
					}
				}
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseFindPeopleInPeoplePicker) && SPUtility.ShouldUseFindPeopleInPeoplePicker(web))
			{
				ULS.SendTraceTag(19693890U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "Trying RearchPrincipal using FindPeople");
				return SPUtility.ResolvePrincipalClaimsV2UsingFindPeople(web, input, types.Scopes, usersContainer, sources, inputIsEmailOnly);
			}
			if (flag)
			{
				SPPrincipalInfo spprincipalInfo2 = SPUtility.ResolvePrincipalClaimsV2(web, webApp, urlZone, input, types, sources, spprincipalInfo, inputIsEmailOnly);
				if (spprincipalInfo2 != null || !alwaysAddWindowsResolver)
				{
					return spprincipalInfo2;
				}
				if (SPGlobal.GetIsSPO(false) && SPClaimEncodingManager.IsEncodedClaim(input))
				{
					ULS.SendTraceTag(17838299U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Input is an encoded claim so skipping legacy resolvers. FoundMatch: '{0}'.", new object[] { null != spprincipalInfo2 });
					return spprincipalInfo2;
				}
			}
			ICollection<SPUrlZone> collection = null;
			List<SPPrincipalResolver> list;
			if (web != null)
			{
				collection = web.Site.WebApplication.IisSettings.Keys;
				list = SPUserUtility.CreatePrincipalResolvers(web.Site.WebApplication, collection, new SPUrlZone?(web.Site.Zone), spprincipalResolver, web.GetSiteUserAccountDirectoryPath(), alwaysAddWindowsResolver, false);
			}
			else
			{
				if (webApp != null)
				{
					if (urlZone != null)
					{
						collection = new List<SPUrlZone>();
						collection.Add(urlZone.Value);
					}
					else
					{
						collection = webApp.IisSettings.Keys;
					}
				}
				list = SPUserUtility.CreatePrincipalResolvers(webApp, collection, urlZone, spprincipalResolver, null, alwaysAddWindowsResolver, false);
			}
			SPPrincipalInfo spprincipalInfo3 = null;
			foreach (SPPrincipalResolver spprincipalResolver2 in list)
			{
				try
				{
					if (spprincipalResolver2.SupportsPrincipal(types.Scopes, sources))
					{
						spprincipalInfo3 = spprincipalResolver2.ResolvePrincipal(input, inputIsEmailOnly, types.Scopes, sources, usersContainer);
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(17838300U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Error in resolving value. Value: '<name>{0}</name>', Exception: '{1}'.", new object[] { input, ex4 });
				}
				if (spprincipalInfo3 != null)
				{
					if (spprincipalInfo != null && SPUtility.StsCompareStrings(spprincipalInfo.LoginName, spprincipalInfo3.LoginName))
					{
						return spprincipalInfo;
					}
					return spprincipalInfo3;
				}
			}
			return spprincipalInfo;
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x001C14E4 File Offset: 0x001BF6E4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public static SPPrincipalInfo ResolveWindowsPrincipal(SPWebApplication webApp, string input, SPPrincipalType scopes, bool inputIsEmailOnly)
		{
			return SPUtility.ResolveWindowsPrincipal(null, webApp, input, scopes, inputIsEmailOnly);
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x001C14F0 File Offset: 0x001BF6F0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public static SPPrincipalInfo ResolveWindowsPrincipal(SPWeb web, SPWebApplication webApp, string input, SPPrincipalType scopes, bool inputIsEmailOnly)
		{
			return SPUtility.ResolveWindowsPrincipal(web, webApp, input, scopes, inputIsEmailOnly, false);
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x001C1500 File Offset: 0x001BF700
		internal static SPPrincipalInfo ResolveWindowsPrincipal(SPWeb web, SPWebApplication webApp, string input, SPPrincipalType scopes, bool inputIsEmailOnly, bool includeUpnInOperations)
		{
			SPPrincipalInfo spprincipalInfo = null;
			if (input == null)
			{
				return null;
			}
			input = input.Trim();
			if (string.IsNullOrEmpty(input))
			{
				return null;
			}
			SPPrincipalResolver spprincipalResolver = null;
			SPPrincipalSource spprincipalSource = SPPrincipalSource.Windows;
			if (SPUtility.ShouldUseSidResolver(input, webApp, inputIsEmailOnly))
			{
				try
				{
					string text = null;
					string text2 = null;
					SPAdvApi32.SID_NAME_USE sid_NAME_USE = SPAdvApi32.SID_NAME_USE.SidTypeInvalid;
					SecurityIdentifier securityIdentifier = (SecurityIdentifier)new NTAccount(input).Translate(typeof(SecurityIdentifier));
					byte[] array = new byte[securityIdentifier.BinaryLength];
					securityIdentifier.GetBinaryForm(array, 0);
					string accountFromSid = PeopleEditor.GetAccountFromSid(array, out text, out text2, out sid_NAME_USE);
					if (sid_NAME_USE == SPAdvApi32.SID_NAME_USE.SidTypeWellKnownGroup && SPUserUtility.ShouldWellknownGroupBeTreatedAsUser(securityIdentifier))
					{
						sid_NAME_USE = SPAdvApi32.SID_NAME_USE.SidTypeUser;
					}
					if (SPUserUtility.IsAllowedAccount(text, web, webApp))
					{
						spprincipalResolver = new SPActiveDirectoryPrincipalBySIDResolver(web, webApp, text, accountFromSid, array, sid_NAME_USE, includeUpnInOperations);
					}
				}
				catch (Exception)
				{
				}
			}
			List<SPPrincipalResolver> list = SPUserUtility.CreatePrincipalResolvers(webApp, new List<SPUrlZone>(), null, spprincipalResolver, (web == null) ? null : web.GetSiteUserAccountDirectoryPath(), true, includeUpnInOperations);
			foreach (SPPrincipalResolver spprincipalResolver2 in list)
			{
				try
				{
					if (spprincipalResolver2.SupportsPrincipal(scopes, spprincipalSource))
					{
						spprincipalInfo = spprincipalResolver2.ResolvePrincipal(input, inputIsEmailOnly, scopes, spprincipalSource, null);
					}
				}
				catch (DirectoryServicesCOMException ex)
				{
					ULS.SendTraceTag(17838301U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Verbose, "Error in resolving user.");
					string text3 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
					VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
					IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.AuthZenDirectoryCOMExceptionExtendedLog, new KeyValuePair<string, string>[0]);
					if (expFeature.Enabled)
					{
						ULS.SendTraceTag(17838302U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Error in resolving user. User: '{0}', ResolverInformation: '{1}', Extended COM Exception Error Code: '{2}', Error Message: '{3}', Exception: '{4}', ExceptionStackTrace: '{5}', CurrentStack: '{6}'.", new object[]
						{
							input,
							(spprincipalResolver2 == null) ? string.Empty : spprincipalResolver2.Information,
							ex.ExtendedError,
							ex.ExtendedErrorMessage,
							ex,
							ex.StackTrace,
							text3 ?? string.Empty
						});
					}
					else
					{
						ULS.SendTraceTag(17838303U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Error in resolving user. User: '{0}', ResolverInformation: '{1}', Exception: '{2}', ExceptionStackTrace: '{3}', CurrentStack: '{4}'.", new object[]
						{
							input,
							(spprincipalResolver2 == null) ? string.Empty : spprincipalResolver2.Information,
							ex,
							ex.StackTrace,
							text3 ?? string.Empty
						});
					}
				}
				catch (Exception ex2)
				{
					string text4 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
					ULS.SendTraceTag(17838304U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Error in resolving user. User: '{0}', ResolverInformation: '{1}', Exception: '{2}', ExceptionStackTrace: '{3}', CurrentStack: '{4}'.", new object[]
					{
						input,
						(spprincipalResolver2 == null) ? string.Empty : spprincipalResolver2.Information,
						ex2,
						ex2.StackTrace,
						text4 ?? string.Empty
					});
				}
				if (spprincipalInfo != null)
				{
					return spprincipalInfo;
				}
			}
			return null;
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x001C182C File Offset: 0x001BFA2C
		internal static bool ShouldUseSidResolver(string input, SPWebApplication webApp, bool inputIsEmailOnly = false)
		{
			if (webApp != null && webApp.PeoplePickerSettings.NoUpnResolveWhenResolvingEmailAddress && inputIsEmailOnly && !SPUtility.IsSidFormat(input))
			{
				ULS.SendTraceTag(573935905U, ULSCat.msoulscat_WSS_Resolve, ULSTraceLevel.Medium, "Not using SidResolver for this request. NoUpnResolveWhenResolvingEmailAddress: '{0}',input: {1}, inputIsEmailOnly: {2}.", new object[]
				{
					webApp.PeoplePickerSettings.NoUpnResolveWhenResolvingEmailAddress,
					input,
					inputIsEmailOnly
				});
				return false;
			}
			return (input != null && input.IndexOf('\\') > 0) || (webApp != null && !webApp.PeoplePickerSettings.ActiveDirectoryRestrictIsolatedNameLevel);
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x001C18C4 File Offset: 0x001BFAC4
		private static bool IsSidFormat(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return false;
			}
			string text = "^S-\\d-\\d+-(\\d+-){0,14}\\d+$";
			return Regex.IsMatch(value, text, RegexOptions.IgnoreCase);
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x001C18EC File Offset: 0x001BFAEC
		internal static bool RenderDeltaInternal(HttpContext ctx)
		{
			if (ctx != null)
			{
				string text = ctx.Request.Headers["Pragma"];
				if (text != null && text.Contains("SharePointAjaxDelta="))
				{
					return true;
				}
				string text2 = ctx.Request.Headers["X-Sharepoint"];
				if (text2 != null && text2.Contains("SharePointAjaxDelta="))
				{
					return true;
				}
				if ("POST" == ctx.Request.HttpMethod)
				{
					string text3 = ctx.Request.Form["AjaxDelta"];
					return !string.IsNullOrEmpty(text3) && text3.Trim() == "1";
				}
			}
			return false;
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x001C1998 File Offset: 0x001BFB98
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static bool IsInitialContentForStartPage(HttpContext ctx, bool requireIsDelta)
		{
			return ctx != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(ctx.Request, "isStartPlt1")) && (!requireIsDelta || SPUtility.RenderDeltaInternal(ctx));
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x001C19C4 File Offset: 0x001BFBC4
		internal static void SetBrowserCacheHeaders(HttpContext context)
		{
			if (context != null && context.Response != null)
			{
				HttpCachePolicy cache = context.Response.Cache;
				cache.SetCacheability(HttpCacheability.ServerAndPrivate);
				cache.SetLastModified(context.Timestamp);
				cache.SetExpires(context.Timestamp.AddDays(-15.0));
				cache.SetMaxAge(SPUtility.IsInitialContentForStartPage(HttpContext.Current, true) ? TimeSpan.FromSeconds(30.0) : TimeSpan.Zero);
				cache.SetOmitVaryStar(true);
			}
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x001C1A47 File Offset: 0x001BFC47
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool FIsFatalException(Exception e)
		{
			return SPUtility.FIsProcessCriticalException(e) || e is BadImageFormatException || e is MissingMethodException;
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x001C1A64 File Offset: 0x001BFC64
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool FIsProcessCriticalException(Exception ex)
		{
			return ex is AccessViolationException || ex is AppDomainUnloadedException || ex is OutOfMemoryException || ex is StackOverflowException || ex is SecurityException || ex is SEHException || ex is ThreadAbortException;
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x001C1AA4 File Offset: 0x001BFCA4
		public static long ConvertDateTimeToJavaScriptTimeStamp(DateTime dt)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			return (long)dt.ToUniversalTime().Subtract(dateTime).TotalMilliseconds;
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x001C1AE0 File Offset: 0x001BFCE0
		internal static string GetDateTimeString(DateTime? date)
		{
			string text;
			if (date == null)
			{
				text = "null";
			}
			else
			{
				text = SPUtility.GetDateTimeString(date.Value);
			}
			return text;
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x001C1B0C File Offset: 0x001BFD0C
		internal static string GetDateTimeString(DateTime date)
		{
			string text;
			try
			{
				text = date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				try
				{
					text = date.ToString(CultureInfo.InvariantCulture);
				}
				catch (Exception)
				{
					text = "N/A";
				}
			}
			return text;
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x001C1B68 File Offset: 0x001BFD68
		internal static string GetSubscriptionIdFromContext(string context)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(24155405U), ULSCat.msoulscat_WSS_Auth, "context", context);
			string text = null;
			try
			{
				using (SPSite siteFromContext = SPUtility.GetSiteFromContext(context))
				{
					if (siteFromContext.SiteSubscription != null)
					{
						text = siteFromContext.SiteSubscription.Id.ToString();
						ULS.SendTraceTag(18483417U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Using site subscription '{0}' for SPSite '{1}' at '{2}'.", new object[] { text, siteFromContext.ID, context });
					}
					else if (SPGlobal.IsSPO)
					{
						ULS.SendTraceTag(18483418U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IsSPO: true. But no site subscription for SPSite '{0}' at '{1}'.", new object[] { siteFromContext.ID, context });
					}
					else
					{
						ULS.SendTraceTag(18483419U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsSPO:false. No site subscription for SPSite '{0}' at '{1}'.", new object[] { siteFromContext.ID, context });
					}
				}
			}
			catch (FileNotFoundException ex)
			{
				string text2 = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(18483420U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Could not find SPSite for '{0}'. Stack: '{1}'.", new object[] { context, text2 });
			}
			catch (Exception ex2)
			{
				string text3 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(18483421U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Could not find SPSite for '{0}'. Stack: '{1}'.", new object[] { context, text3 });
			}
			return text;
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x001C1D10 File Offset: 0x001BFF10
		private static SPSite GetSiteFromContext(string context)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(24155406U), ULSCat.msoulscat_WSS_Auth, "context", context);
			SPSite spsite;
			if (SPKillSwitch.IsActivated(SPUtility.DoNotSetContextsForSiteKillSwitch, "7/24/2017", "Load the SPSite as context site."))
			{
				spsite = new SPSite(SPFarm.Local, new Uri(context), true, SPUserToken.SystemAccount);
			}
			else
			{
				spsite = new SPSite(context, SPUserToken.SystemAccount);
			}
			return spsite;
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x001C1D75 File Offset: 0x001BFF75
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static byte[] GetBinaryUserId(string fullName)
		{
			if (SPUtility.IsWindowsAuthenticationModeLoginName(fullName))
			{
				ULS.SendTraceTag(21764102U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The fullName is not a windows user identifier.");
				throw new ArgumentException();
			}
			return SPUtility.GetBinaryUserIDFromFullName(new UTF8Encoding(), fullName);
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x001C1DA6 File Offset: 0x001BFFA6
		public static byte[] GetBinaryUserIdFromUserId(string userId)
		{
			if (SPUtility.IsWindowsAuthenticationModeLoginName(userId))
			{
				ULS.SendTraceTag(21764103U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userId is not a windows user identifier.");
				throw new ArgumentException(null, "userId");
			}
			return SPUtility.GetBinaryUserIDFromFullUserKey(new UTF8Encoding(), userId);
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x001C1DE0 File Offset: 0x001BFFE0
		public static string TryGetStringFromBinaryUserId(byte[] binaryUserId, out Exception ex)
		{
			ex = null;
			if (binaryUserId == null)
			{
				ULS.SendTraceTag(21764104U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The binaryUserId is null.");
				throw new ArgumentNullException("binaryUserId");
			}
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			string text;
			try
			{
				text = utf8Encoding.GetString(binaryUserId);
			}
			catch (Exception ex2)
			{
				ex = ex2;
				text = null;
			}
			return text;
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x001C1E40 File Offset: 0x001C0040
		public static string GetUserKeyFromUserName(string userName)
		{
			if (userName == null)
			{
				ULS.SendTraceTag(21764105U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userName is null.");
				throw new ArgumentNullException("userName");
			}
			if (string.IsNullOrEmpty(userName))
			{
				ULS.SendTraceTag(21764106U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userName is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "userName");
			}
			if (userName.Length > 249)
			{
				ULS.SendTraceTag(21764107U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userName beyong the maxium length.");
				throw new SPException(SPResource.GetString("InvalidLoginAccount", new object[] { userName }));
			}
			if (SPUtility.IsWindowsAuthenticationModeLoginName(userName))
			{
				ULS.SendTraceTag(21764108U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userName is not a windows user identifier.");
				throw new SPException(SPResource.GetString("InvalidLoginAccount", new object[] { userName }));
			}
			string providerName = SPUtility.GetProviderName(userName);
			if (!string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(21764109U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userName is not a claim windows username.");
				throw new SPException(SPResource.GetString("InvalidLoginAccount", new object[] { userName }));
			}
			return SPUtility.GetFullUserKeyFromFullName(userName);
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x001C1F78 File Offset: 0x001C0178
		internal static string GetFullUserKeyFromFullName(string fullName)
		{
			bool flag = false;
			if (SPKillSwitch.IsActivated(SPUtility.s_UseEnhancedUserKeyPipeline, "6/28/2017", "Replacing flight with killswitch."))
			{
				ULS.SendTraceTag(21764110U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Old flighted code call that should not happen.");
				if (SPSecurity.UseMembershipUserKey)
				{
					string providerName = SPUtility.GetProviderName(fullName);
					string accountName = SPUtility.GetAccountName(fullName);
					if (string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
					{
						string providerUserKey = SPClaimProviderManager.GetProviderUserKey(accountName);
						return SPUtility.FormatAccountName(providerName, providerUserKey);
					}
				}
				return fullName;
			}
			if (string.IsNullOrEmpty(fullName))
			{
				ULS.SendTraceTag(17838337U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "The fullName was null or empty.");
				throw new ArgumentNullException("fullName");
			}
			string providerName2;
			if ((providerName2 = SPUtility.GetProviderName(fullName)) == null || string.IsNullOrEmpty(providerName2))
			{
				ULS.SendTraceTag(17838338U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The fullName was not a claims user name as it didn't have a provider. FullName: '{0}'.", new object[] { fullName });
				throw new ArgumentException("fullName");
			}
			if (!string.Equals(providerName2, "i", StringComparison.OrdinalIgnoreCase) && !(flag = string.Equals(providerName2, "c", StringComparison.OrdinalIgnoreCase)))
			{
				ULS.SendTraceTag(17838339U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The fullName was not a claims user name as the provider was unknown. FullName: '{0}'.", new object[] { fullName });
				throw new ArgumentException("fullName");
			}
			string text;
			if (!SPSecurity.UseMembershipUserKey)
			{
				ULS.SendTraceTag(17838340U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "SPSecurity.UseMembershipUserKey is returning false so using input fullname as user key. FullName: '{0}'.", new object[] { fullName });
				text = fullName;
			}
			else if (flag)
			{
				text = fullName;
				ULS.SendTraceTag(17838341U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting user key for non-user so using input fullname as user key. FullName: '{0}'.", new object[] { fullName });
			}
			else
			{
				ULS.SendTraceTag(17838342U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting user key for user. FullName: '{0}'.", new object[] { fullName });
				string accountName2 = SPUtility.GetAccountName(fullName);
				string providerUserKey2 = SPClaimProviderManager.GetProviderUserKey(accountName2);
				text = SPUtility.FormatAccountName(providerName2, providerUserKey2);
				if (string.IsNullOrEmpty(providerUserKey2))
				{
					ULS.SendTraceTag(17838343U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Failed to get user key value. Value was null or empty. Throwing exception. FullName: '{0}'.", new object[] { fullName });
					throw new InvalidOperationException();
				}
				if (string.Equals(text, fullName, StringComparison.OrdinalIgnoreCase))
				{
					if (SPApplicationOnlyIdentity.IsSharePointApplicationClaimUserName(fullName))
					{
						ULS.SendTraceTag(17838345U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Successfully got user key for user. FullName: '{0}'.", new object[] { fullName });
					}
					else
					{
						ULS.SendTraceTag(17838346U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.High, "User key and fullName are identical. FullName: '{0}'.", new object[] { fullName });
					}
				}
				else
				{
					ULS.SendTraceTag(17838347U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Successfully got user key for user. FullName: '{0}'.", new object[] { fullName });
				}
			}
			return text;
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x001C2208 File Offset: 0x001C0408
		internal static string GetFullUserKeyFromIdentity(IIdentity identity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19173584U), ULSCat.msoulscat_WSS_UserKey, "identity", identity);
			string text = null;
			if (SPClaimUserKeyUtility.TryGetUserKeyString(identity, out text))
			{
				ULS.SendTraceTag(19173585U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key from identity. Name: '{0}', UserKey: '{1}'.", new object[] { identity.Name, text });
			}
			else
			{
				text = SPUtility.GetFullUserKeyFromLoginName(identity.Name);
				ULS.SendTraceTag(19173586U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key from name. Name: '{0}', UserKey: '{1}'.", new object[] { identity.Name, text });
			}
			return text;
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x001C22A0 File Offset: 0x001C04A0
		internal static string GetFullUserKeyFromIdentityNoThrow(IClaimsIdentity claimsIdentity)
		{
			string text = null;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseEnhancedUserKeyPipelineForUserEngagement))
			{
				ULS.SendTraceTag(21764111U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Old flighted code call that should not happen.");
				try
				{
					if (claimsIdentity == null)
					{
						throw new ArgumentNullException("claimsIdentity");
					}
					if (!SPSecurity.UseMembershipUserKey)
					{
						throw new InvalidOperationException();
					}
					text = null;
					if (claimsIdentity.IsAuthenticated && !string.IsNullOrEmpty(claimsIdentity.Name))
					{
						string providerUserKey = SPClaimProviderManager.GetProviderUserKey(claimsIdentity, claimsIdentity.Name);
						text = SPUtility.FormatAccountName("i", providerUserKey);
					}
					return text;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17838348U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Exception getting user key form claim identity. ClaimIdentity Name: '{0}', Exception: '{1}'.", new object[]
					{
						(claimsIdentity == null) ? "null" : claimsIdentity.Name,
						ex
					});
					return null;
				}
			}
			try
			{
				if (claimsIdentity == null)
				{
					ULS.SendTraceTag(17838349U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimsIdentity is null.");
					text = null;
				}
				else if (!claimsIdentity.IsAuthenticated)
				{
					ULS.SendTraceTag(17838350U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "The claimsIdentity's is not authenticated.");
					text = null;
				}
				else if (string.IsNullOrEmpty(claimsIdentity.Name))
				{
					ULS.SendTraceTag(17838351U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimsIdentity's Name property is null or empty.");
					text = null;
				}
				else if (!SPSecurity.UseMembershipUserKey)
				{
					ULS.SendTraceTag(17838352U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "SPSecurity.UseMembershipUserKey is returning false. CaimIdentity Name: '{0}'.", new object[] { claimsIdentity.Name });
					text = null;
				}
				else if (claimsIdentity is WindowsClaimsIdentity)
				{
					if (!SPSecurity.RunningInSecurityTokenServiceContext)
					{
						ULS.SendTraceTag(17838353U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Current thread identity is windows claim identity but not on a call to the security token service.");
						text = null;
					}
					else if (!SPUtility.IsWindowsNT4StyleAccountName(claimsIdentity.Name))
					{
						ULS.SendTraceTag(17838354U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Current thread identity is windows claim identity but not a domain\\username. ClaimIdentity Name: '{0}'.", new object[] { claimsIdentity.Name });
						text = null;
					}
					else
					{
						try
						{
							SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(claimsIdentity.Name);
							SPClaim userKeyClaim = SPClaimUserKeyUtility.GetUserKeyClaim(claimsIdentity, spclaim);
							text = SPClaimUserKeyUtility.GetUserKeyStringFromUserKeyClaim(userKeyClaim);
							ULS.SendTraceTag(17838355U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Current thread identity is claim auth. Result: '{0}'.", new object[] { text });
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(17838356U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting user key claim for windows user. ClaimIdentity Name: '{0}', Exception: '{1}'.", new object[] { claimsIdentity.Name, ex2 });
							text = null;
						}
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(17838357U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Failed to get user key value. Value is null or empty. ClaimIdentity Name: '{0}'.", new object[] { claimsIdentity.Name });
						}
						else
						{
							ULS.SendTraceTag(17838358U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key from claims identity. ClaimIdentity Name: '{0}'.", new object[] { claimsIdentity.Name });
						}
					}
				}
				else
				{
					ULS.SendTraceTag(17838359U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting user key for identity. ClaimIdentity Name: '{0}'.", new object[] { claimsIdentity.Name });
					try
					{
						text = SPClaimUserKeyUtility.GetUserKeyString(claimsIdentity);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(17838360U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting user key value for claims identity. ClaimIdentity Name: '{0}', Exception: '{1}'.", new object[] { claimsIdentity.Name, ex3 });
						text = null;
					}
					if (string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(17838361U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Failed to get user key value. Value is null or empty. ClaimIdentity Name: '{0}'", new object[] { claimsIdentity.Name });
					}
					else
					{
						ULS.SendTraceTag(17838362U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key from claims identity. ClaimIdentity Name: '{0}'.", new object[] { claimsIdentity.Name });
					}
				}
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(17838363U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting user key form claim identity. ClaimIdentity Name: '{0}', Exception: '{1}'.", new object[]
				{
					(claimsIdentity == null) ? "null" : claimsIdentity.Name,
					ex4
				});
				text = null;
			}
			return text;
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x001C26C8 File Offset: 0x001C08C8
		private static SPSecurity.IdentityLoggingInfo GetLoggingInfoFromWebNoThrow(HttpContext context)
		{
			if (context == null)
			{
				ULS.SendTraceTag(17838364U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "The context was null.");
				return null;
			}
			string text = null;
			string text2 = null;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseEnhancedUserKeyPipelineForUserEngagement))
			{
				ULS.SendTraceTag(21764112U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Old flighted code call that should not happen.");
				try
				{
					SPWeb spweb = SPControl.TryGetContextWeb(context);
					if (spweb != null && spweb.CurrentUser != null && spweb.CurrentUser.SystemUserKey != null)
					{
						return new SPSecurity.IdentityLoggingInfo(spweb.CurrentUser.LoginName, spweb.CurrentUser.SystemUserKey);
					}
					return null;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17838365U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Exception getting user key form SPWeb's current user. Exception: '{0}'.", new object[] { ex });
					text2 = null;
					goto IL_0191;
				}
			}
			try
			{
				SPWeb spweb2 = SPControl.TryGetContextWeb(context);
				if (spweb2 == null)
				{
					ULS.SendTraceTag(17838366U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Could not get SPWeb so could not get user key.");
					text2 = null;
				}
				else if (spweb2.CurrentUser == null)
				{
					ULS.SendTraceTag(17838367U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "SPWeb does not have current user so could not get user key.");
					text2 = null;
				}
				else if (string.IsNullOrEmpty(spweb2.CurrentUser.SystemUserKey))
				{
					ULS.SendTraceTag(17838368U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "SPWeb's current user does not have user key.");
					text2 = null;
				}
				else
				{
					ULS.SendTraceTag(17838369U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key from SPWeb's current user.");
					text = spweb2.CurrentUser.LoginName;
					text2 = spweb2.CurrentUser.SystemUserKey;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17838370U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting user key form SPWeb's current user. Exception: '{0}'.", new object[] { ex2 });
				text2 = null;
			}
			IL_0191:
			return new SPSecurity.IdentityLoggingInfo(text, text2);
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x001C288C File Offset: 0x001C0A8C
		internal static string GetFullUserKeyFromLoginName(string userNameSuffix)
		{
			string text;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseEnhancedUserKeyPipelineForUserEngagement))
			{
				ULS.SendTraceTag(21764113U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Old flighted code call that should not happen.");
				string providerUserKey = SPClaimProviderManager.GetProviderUserKey(userNameSuffix);
				text = SPUtility.FormatAccountName(providerUserKey);
			}
			else
			{
				if (userNameSuffix == null)
				{
					ULS.SendTraceTag(17838400U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userNameSuffix is null.");
					throw new ArgumentNullException("userNameSuffix");
				}
				if (string.IsNullOrEmpty(userNameSuffix))
				{
					ULS.SendTraceTag(17838401U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userNameSuffix is empty.");
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "userNameSuffix");
				}
				if (!SPSecurity.UseMembershipUserKey)
				{
					ULS.SendTraceTag(17838402U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "SPSecurity.UseMembershipUserKey is returning false. Throwing exception. UserNameSuffix: '{0}'.", new object[] { userNameSuffix });
					throw new InvalidOperationException();
				}
				ULS.SendTraceTag(17838403U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting user key for user name suffix. UserNameSuffix: '{0}'.", new object[] { userNameSuffix });
				text = SPClaimUserKeyUtility.GetUserKeyString(userNameSuffix);
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(17838404U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Failed to get user key value. Value is null or empty. Throwing exception. UserNameSuffix: '{0}'.", new object[] { userNameSuffix });
					throw new InvalidOperationException();
				}
				if (text.EndsWith(userNameSuffix, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(17838406U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.High, "Successfully got user key for user. User key and userNameSuffix are identical. UserNameSuffix: '{0}'.", new object[] { userNameSuffix });
				}
				else
				{
					ULS.SendTraceTag(17838407U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Successfully got user key for user. UserNameSuffix: '{0}'.", new object[] { userNameSuffix });
				}
			}
			return text;
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x001C2A0F File Offset: 0x001C0C0F
		internal static byte[] GetBinaryUserIDFromFullUserKey(UTF8Encoding encoding, string userKey)
		{
			return encoding.GetBytes(userKey.ToLowerInvariant());
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x001C2A1D File Offset: 0x001C0C1D
		internal static byte[] GetBinaryUserIDFromFullName(UTF8Encoding encoding, string fullName)
		{
			return encoding.GetBytes(SPUtility.GetFullUserKeyFromFullName(fullName).ToLowerInvariant());
		}

		// Token: 0x040011C9 RID: 4553
		public const string ImagesVersion = "rev=43";

		// Token: 0x040011CA RID: 4554
		public const string ImagesVersionStr = "43";

		// Token: 0x040011CB RID: 4555
		private const long MaxFileSize = 2147483648L;

		// Token: 0x040011CC RID: 4556
		private const string MaxFileSizeLimitForOdcDownload = "MaxFileSizeLimitForODCDownload";

		// Token: 0x040011CD RID: 4557
		internal const int Slop = 90;

		// Token: 0x040011CE RID: 4558
		public const int MaxLeafNameLength = 128;

		// Token: 0x040011CF RID: 4559
		public const int MaxUserAccountNameLength = 249;

		// Token: 0x040011D0 RID: 4560
		public const int MaxUserLogonLength = 251;

		// Token: 0x040011D1 RID: 4561
		public const string AccessDeniedPage = "AccessDenied.aspx";

		// Token: 0x040011D2 RID: 4562
		public const string ErrorPage = "error.aspx";

		// Token: 0x040011D3 RID: 4563
		public const string ErrorText = "ErrorText";

		// Token: 0x040011D4 RID: 4564
		public const string ErrorDetails = "ErrorDetails";

		// Token: 0x040011D5 RID: 4565
		public const string ErrorID = "ErrorID";

		// Token: 0x040011D6 RID: 4566
		public const string ErrorLinkTextID = "ErrorLinkTextID";

		// Token: 0x040011D7 RID: 4567
		public const string ErrorLinkNavigateUrl = "ErrorLinkNavigateUrl";

		// Token: 0x040011D8 RID: 4568
		public const string ErrorHelpLinkText = "ErrorHelpLinkText";

		// Token: 0x040011D9 RID: 4569
		public const string ErrorHelpKey = "ErrorHelpKey";

		// Token: 0x040011DA RID: 4570
		public const string ErrorCorrelationId = "ErrorCorrelationId";

		// Token: 0x040011DB RID: 4571
		public const string ErrorTitle = "Title";

		// Token: 0x040011DC RID: 4572
		public const string ErrorIsDetailsShown = "IsDetailsShown";

		// Token: 0x040011DD RID: 4573
		internal const string ErrorCategory = "ErrorCategory";

		// Token: 0x040011DE RID: 4574
		internal const string ClientWorkload = "Workload";

		// Token: 0x040011DF RID: 4575
		internal const string ClientOperationName = "Name";

		// Token: 0x040011E0 RID: 4576
		public const string ConfirmationPageText = "ConfirmationText";

		// Token: 0x040011E1 RID: 4577
		public const string ConfirmationPageId = "ConfirmationID";

		// Token: 0x040011E2 RID: 4578
		public const string SuccessPage = "success.aspx";

		// Token: 0x040011E3 RID: 4579
		public const string IEditableSiteMapProviderEditMode = "IEditableSiteMapProvider_IsRendering";

		// Token: 0x040011E4 RID: 4580
		public const string IEditableSiteMapProviderRequireDataRefresh = "IEditableSiteMapProvider_RequiresDataRefresh";

		// Token: 0x040011E5 RID: 4581
		public const string IEditableSiteMapProviderStartingNodeUrl = "IEditableSiteMapProvider_StartingNodeUrl";

		// Token: 0x040011E6 RID: 4582
		public const string SLAPIErrorCallStack = "SLAPIErrorCallStack";

		// Token: 0x040011E7 RID: 4583
		internal const string SuccessText = "SuccessText";

		// Token: 0x040011E8 RID: 4584
		internal const string SuccessTextParam = "SuccessPrm";

		// Token: 0x040011E9 RID: 4585
		internal const string LinkText = "LinkText";

		// Token: 0x040011EA RID: 4586
		internal const string LinkUrl = "LinkUrl";

		// Token: 0x040011EB RID: 4587
		internal const string NextUrl = "NextUrl";

		// Token: 0x040011EC RID: 4588
		internal const string Icon = "icon";

		// Token: 0x040011ED RID: 4589
		internal const string IgnoreRedirectValidation = "IgnoreRedirectValidation";

		// Token: 0x040011EE RID: 4590
		private const string ResourceThrottledPage = "Throttle.htm";

		// Token: 0x040011EF RID: 4591
		internal const string KEY_Source = "Source";

		// Token: 0x040011F0 RID: 4592
		private const string KEY_NextUsing = "NextUsing";

		// Token: 0x040011F1 RID: 4593
		private const string KEY_NextPage = "NextPage";

		// Token: 0x040011F2 RID: 4594
		internal const string KEY_WebRelativeSource = "WebRelativeSource";

		// Token: 0x040011F3 RID: 4595
		internal const string VALUE_WebRelativeSource = "1";

		// Token: 0x040011F4 RID: 4596
		internal const string KEY_RedirectUriFlags = "RedirectUriFlags";

		// Token: 0x040011F5 RID: 4597
		internal const int VALUE_RedirectUriFlags_WebRelative = 1;

		// Token: 0x040011F6 RID: 4598
		internal const int VALUE_RedirectUriFlags_Base64UrlEncoded = 2;

		// Token: 0x040011F7 RID: 4599
		internal const string DesignFlag = "designRender";

		// Token: 0x040011F8 RID: 4600
		internal const string AuthenticatedWopiRequestFlag = "IsAuthenticatedWopiRequest";

		// Token: 0x040011F9 RID: 4601
		internal const string DEFAULT_MASTERPAGE_GALLERY_URL = "_catalogs/masterpage";

		// Token: 0x040011FA RID: 4602
		public const string DEFAULT_ROOTWEB_MASTERPAGE_GALLERY_URL = "~sitecollection/_catalogs/masterpage";

		// Token: 0x040011FB RID: 4603
		internal const string DEFAULT_MASTERPAGE_CSS_FILE_FIELD = "DefaultCssFile";

		// Token: 0x040011FC RID: 4604
		internal const string DEFAULT_APP_CSS_FILE = "corev15app.css";

		// Token: 0x040011FD RID: 4605
		internal const string DEFAULT_CSS_REGISTRATION_ALIAS = "default";

		// Token: 0x040011FE RID: 4606
		internal const string DEFAULT_WEB_LOGO_FILENAME = "siteicon.png";

		// Token: 0x040011FF RID: 4607
		internal const string SQUARE_WEB_LOGO_FILENAME_SMALL = "SharePointLogoSquare32.png";

		// Token: 0x04001200 RID: 4608
		internal const string SQUARE_WEB_LOGO_FILENAME_MEDIUM = "SharePointLogoSquare48.png";

		// Token: 0x04001201 RID: 4609
		internal const string SQUARE_WEB_LOGO_FILENAME_LARGE = "SharePointLogoSquare96.png";

		// Token: 0x04001202 RID: 4610
		internal const string ATTACHMENT_URLTOKEN = "Attachments";

		// Token: 0x04001203 RID: 4611
		internal const string FORMS_URLTOKEN = "Forms";

		// Token: 0x04001204 RID: 4612
		internal const string LISTS_URLTOKEN = "Lists";

		// Token: 0x04001205 RID: 4613
		internal const int MaxIdleTimeout = 50000;

		// Token: 0x04001206 RID: 4614
		internal const int ConnectionLeaseTimeout = 60000;

		// Token: 0x04001207 RID: 4615
		internal const int MaxConcurrentHttpOperations = 50;

		// Token: 0x04001208 RID: 4616
		internal const string TEMPLATES_PATH = "Template";

		// Token: 0x04001209 RID: 4617
		internal const string FEATURES_PATH = "Template\\Features";

		// Token: 0x0400120A RID: 4618
		internal const string RESOURCES_PATH = "Resources";

		// Token: 0x0400120B RID: 4619
		internal const string CONFIG_RESOURCES_PATH = "CONFIG\\Resources";

		// Token: 0x0400120C RID: 4620
		internal const string CONFIG_ADMIN_RESOURCES_PATH = "CONFIG\\AdminResources";

		// Token: 0x0400120D RID: 4621
		internal const string XSD_WSS_PATH = "template\\xml\\wss.xsd";

		// Token: 0x0400120E RID: 4622
		internal const string UserCodeXsdTemplateRelativePath = "template\\xml\\usercode.xsd";

		// Token: 0x0400120F RID: 4623
		internal const string AppSolutionXsdTemplateRelativePath = "template\\xml\\appsolution.xsd";

		// Token: 0x04001210 RID: 4624
		internal const string AppHostWebSolutionXsdTemplateRelativePath = "template\\xml\\apphostwebfeatures.xsd";

		// Token: 0x04001211 RID: 4625
		internal const string AppHostWebClientSideSolutionXsdTemplateRelativePath = "template\\xml\\apphostwebclientsidefeatures.xsd";

		// Token: 0x04001212 RID: 4626
		internal const string userAgent_RosebudUA = "Microsoft Data Access Internet Publishing Provider";

		// Token: 0x04001213 RID: 4627
		internal const string userAgent_DAVRedir = "Microsoft-WebDAV-MiniRedir";

		// Token: 0x04001214 RID: 4628
		internal const string userAgent_Mozilla = "Mozilla";

		// Token: 0x04001215 RID: 4629
		internal const string userAgent_FrontPage = "Mozilla/4.0 (compatible; MS FrontPage ";

		// Token: 0x04001216 RID: 4630
		internal const string userAgent_Office12 = "MSOffice 12";

		// Token: 0x04001217 RID: 4631
		internal const string userAgent_NonBrowser = "non-browser";

		// Token: 0x04001218 RID: 4632
		internal const string userAgent_MSOffice = "ms-office";

		// Token: 0x04001219 RID: 4633
		internal const string userAgent_MSSearch = "MS Search";

		// Token: 0x0400121A RID: 4634
		internal const string userAgent_Mango = "Microsoft Office Mobile /14.0";

		// Token: 0x0400121B RID: 4635
		internal const string userAgent_Robot = "Robot";

		// Token: 0x0400121C RID: 4636
		internal const string userAgent_NGSC = "SkyDriveSync";

		// Token: 0x0400121D RID: 4637
		internal const string userAgent_ATP = "MS Scanner ATP";

		// Token: 0x0400121E RID: 4638
		internal const string userAgent_OfficePODS = "OfficePods";

		// Token: 0x0400121F RID: 4639
		internal const string Header_Content_Length = "Content-Length";

		// Token: 0x04001220 RID: 4640
		internal const string Header_ReadOnlyIntent = "X-ReadOnlyIntent";

		// Token: 0x04001221 RID: 4641
		internal const string HttpHeaderNameClientId = "X-SP-ClientId";

		// Token: 0x04001222 RID: 4642
		internal const string HttpHeaderNameContext = "X-SP-Context";

		// Token: 0x04001223 RID: 4643
		private const string HttpHeaderDownloadForAVScan = "X-DownloadForAVScan";

		// Token: 0x04001224 RID: 4644
		internal const string QueryStringParamNameAccessToken = "access_token";

		// Token: 0x04001225 RID: 4645
		internal const string UsageRequestIdContextKey = "Microsoft.SharePoint.Client.RequestId";

		// Token: 0x04001226 RID: 4646
		internal const string InternalAppTitleContextKey = "X-SP-Internal-Workload-AppTitle";

		// Token: 0x04001227 RID: 4647
		internal const string V_FORMS_AUTH_NOT_BROWSER = "917656";

		// Token: 0x04001228 RID: 4648
		internal const int NO_DESIRED_VERSION_SPECIFIED = 0;

		// Token: 0x04001229 RID: 4649
		private const long MinTimePropertyValueTicks = 599266080000000000L;

		// Token: 0x0400122A RID: 4650
		internal const long DocLibPropertyMaxLength = 255L;

		// Token: 0x0400122B RID: 4651
		internal const long MaxValidationFormulaLength = 1024L;

		// Token: 0x0400122C RID: 4652
		internal const long MaxValidationMessageLength = 1024L;

		// Token: 0x0400122D RID: 4653
		internal const string SkyDriveProSyncClientRequest = "Microsoft Office SkyDrive Pro";

		// Token: 0x0400122E RID: 4654
		internal const string SkyDriveProSyncClientDomainHeader = "X-MachineDomainInfo";

		// Token: 0x0400122F RID: 4655
		internal const string SkyDriveProSyncClientMachineID = "X-MachineId";

		// Token: 0x04001230 RID: 4656
		internal const string SPListNextOptInCookieName = "splnu";

		// Token: 0x04001231 RID: 4657
		private const string GuidRegex = "^([a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}|\\([a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}\\)|\\{[a-fA-F\\d]{8}-([a-fA-F\\d]{4}-){3}[a-fA-F\\d]{12}\\}|[a-fA-F\\d]{32})$";

		// Token: 0x04001232 RID: 4658
		private const string GuidRegexSp = "^\\{0[x|X][a-fA-F\\d]{8},(0[x|X][a-fA-F\\d]{4},){2}\\{(0[x|X][a-fA-F\\d]{2},){7}0[x|X][a-fA-F\\d]{2}\\}\\}$";

		// Token: 0x04001233 RID: 4659
		public const string AppPrincipalQueryParameter = "AppPrincipal";

		// Token: 0x04001234 RID: 4660
		public const string AppTitleQueryParameter = "AppTitle";

		// Token: 0x04001235 RID: 4661
		public const string AppSourceRedirectPageName = "AppSourceRedirect.aspx";

		// Token: 0x04001236 RID: 4662
		public const string PostSourceUriQueryParameter = "PostSourceUri";

		// Token: 0x04001237 RID: 4663
		public const string SourceQueryParameter = "Source";

		// Token: 0x04001238 RID: 4664
		private const string MyManagedPath = "my";

		// Token: 0x04001239 RID: 4665
		private const string PersonalManagedPath = "personal";

		// Token: 0x0400123A RID: 4666
		private const string MyPersonalManagedPath = "my/personal";

		// Token: 0x0400123B RID: 4667
		private const string FOLLOW_LINK_ENABLED = "FollowLinkEnabled";

		// Token: 0x0400123C RID: 4668
		private const int messageHeaderHardLimit = 998;

		// Token: 0x0400123D RID: 4669
		private const string KEY_DisallowResponseEnd = "Microsoft.SharePoint.DisallowResponseEnd";

		// Token: 0x0400123E RID: 4670
		private const string ShareablePropertyName = "Shareable";

		// Token: 0x0400123F RID: 4671
		public const string RequestHdrNoLinkOnErrPage = "strNoLinksOnErrPage";

		// Token: 0x04001240 RID: 4672
		public const string strTRUE = "TRUE";

		// Token: 0x04001241 RID: 4673
		private const string strUplevelBrowserKey = "UplevelBrowser";

		// Token: 0x04001242 RID: 4674
		private const string strInternetExplorer = "IE";

		// Token: 0x04001243 RID: 4675
		private const string strNetscape = "Netscape";

		// Token: 0x04001244 RID: 4676
		private const string EmptyImnPawnHtml = "<span class='ms-spimn-presenceLink'>{0}<img class='{1}' src='{2}' {3} alt='' />{4}</span>";

		// Token: 0x04001245 RID: 4677
		internal const string NoAdditionalHeaderAtEndRequestKey = "no-additional-http-header-at-end-request";

		// Token: 0x04001246 RID: 4678
		internal const string LayoutsUrlPrefix = "~layouts/";

		// Token: 0x04001247 RID: 4679
		internal const string WebRelativeLayoutsUrlPrefix = "~siteLayouts/";

		// Token: 0x04001248 RID: 4680
		internal const string SiteRelativeLayoutsUrlPrefix = "~siteCollectionLayouts/";

		// Token: 0x04001249 RID: 4681
		internal const string LCIDToken = "~lcid";

		// Token: 0x0400124A RID: 4682
		internal const string HttpUrlPrefix = "http:";

		// Token: 0x0400124B RID: 4683
		internal const string HttpsUrlPrefix = "https:";

		// Token: 0x0400124C RID: 4684
		internal const string HttpUrlScheme = "http";

		// Token: 0x0400124D RID: 4685
		internal const string HttpsUrlScheme = "https";

		// Token: 0x0400124E RID: 4686
		private const string ScriptResourceAxd = "/ScriptResource.axd";

		// Token: 0x0400124F RID: 4687
		public const string CustomXslAttribute = "__designer:CustomXsl";

		// Token: 0x04001250 RID: 4688
		private const int ShortGuidLength = 22;

		// Token: 0x04001251 RID: 4689
		private const string CURRENT_THEME_FOLDER = "15";

		// Token: 0x04001252 RID: 4690
		private const int MaxAppWebDomainIdsChars = 14;

		// Token: 0x04001253 RID: 4691
		internal const string RteRenderingFlag = "SPRteRendering";

		// Token: 0x04001254 RID: 4692
		internal const int CompatibilityLevel14 = 14;

		// Token: 0x04001255 RID: 4693
		public const int CompatibilityLevel15 = 15;

		// Token: 0x04001256 RID: 4694
		internal const string LAYOUTS_PATH = "Template\\layouts";

		// Token: 0x04001257 RID: 4695
		internal const string IMAGES_PATH = "Template\\images";

		// Token: 0x04001258 RID: 4696
		private const string RELATIVE_LAYOUTS_URL = "_layouts/";

		// Token: 0x04001259 RID: 4697
		private const string LAYOUTS_URL = "/_layouts/";

		// Token: 0x0400125A RID: 4698
		private const string RELATIVE_LAYOUTS_LATESTVERSION_INTERNAL = "_layouts/15/";

		// Token: 0x0400125B RID: 4699
		internal const string LAYOUTS_LATESTVERSION_INTERNAL = "/_layouts/15/";

		// Token: 0x0400125C RID: 4700
		internal const string OAuthExchangedCookieName = "SPOIDCRL";

		// Token: 0x0400125D RID: 4701
		internal const string FBA_Header_FormBasedAuthAccepted = "X-FORMS_BASED_AUTH_ACCEPTED";

		// Token: 0x0400125E RID: 4702
		internal const string FBA_Header_Required = "X-Forms_Based_Auth_Required";

		// Token: 0x0400125F RID: 4703
		internal const string FBA_Header_ReturnUrl = "X-Forms_Based_Auth_Return_Url";

		// Token: 0x04001260 RID: 4704
		internal const string FBA_Header_Error = "X-MSDAVEXT_Error";

		// Token: 0x04001261 RID: 4705
		internal const string FBA_Cookie_Name = "FedAuth";

		// Token: 0x04001262 RID: 4706
		internal const string IDCRL_Header_Accepted = "X-IDCRL_ACCEPTED";

		// Token: 0x04001263 RID: 4707
		internal const string IDCRL_Header_Accepted_Value_True = "t";

		// Token: 0x04001264 RID: 4708
		internal const string IDCRL_Header_Accepted_Value_False = "f";

		// Token: 0x04001265 RID: 4709
		internal const string WwwAuthenticateHeader = "WWW-Authenticate";

		// Token: 0x04001266 RID: 4710
		internal const string NTLMAuthHeader = "NTLM";

		// Token: 0x04001267 RID: 4711
		internal const string NegotiateAuthHeader = "Negotiate";

		// Token: 0x04001268 RID: 4712
		internal const string BasicAuthHeader = "Basic";

		// Token: 0x04001269 RID: 4713
		public const string AuthenticatePage = "Authenticate.aspx";

		// Token: 0x0400126A RID: 4714
		public const string SignoutPage = "SignOut.aspx";

		// Token: 0x0400126B RID: 4715
		internal const string AjaxLoadQueryString = "AjaxDelta";

		// Token: 0x0400126C RID: 4716
		internal const string IsStartPlt1QueryString = "isStartPlt1";

		// Token: 0x0400126D RID: 4717
		internal const string SharePointAjaxDelta = "SharePointAjaxDelta";

		// Token: 0x0400126E RID: 4718
		internal const string SharePointAjaxDeltaEq = "SharePointAjaxDelta=";

		// Token: 0x0400126F RID: 4719
		internal static readonly Guid SPHostFileKillSwitchGuid = new Guid("947d5f11-0e76-4287-8666-b11fb488fa5f");

		// Token: 0x04001270 RID: 4720
		internal static readonly Guid PerformGrooveAuditAfterDBRoundTripKillswitchGuid = new Guid("e223be06-3a3d-43c9-9d45-e54f2b4939f7");

		// Token: 0x04001271 RID: 4721
		internal static readonly Guid LoggingForAppWebDNSEntriesKillSwitch = new Guid("{0E672C69-FB59-4694-93D6-318B61E689A5}");

		// Token: 0x04001272 RID: 4722
		private static readonly Guid TOAAUserPropertyModificationsKillSwitch = new Guid("b47e2f1f-cfad-4075-b035-91ee54b6e161");

		// Token: 0x04001273 RID: 4723
		private static SPVolatileCache<string, string> s_layoutsFileHashCache = new SPVolatileCache<string, string>("Layouts File Hash Cache");

		// Token: 0x04001274 RID: 4724
		private static SPVolatileCache<string, SPBasePermissions> s_permLookupCache = new SPVolatileCache<string, SPBasePermissions>("Permissions Lookup Cache");

		// Token: 0x04001275 RID: 4725
		private static XmlSchemaSet s_xschsetSharePoint;

		// Token: 0x04001276 RID: 4726
		private static bool csiSandboxCreationFails = false;

		// Token: 0x04001277 RID: 4727
		private static string CurrentProcessName = null;

		// Token: 0x04001278 RID: 4728
		private static string SpucWorkerProxyProcessName = "SPUCWorkerProcessProxy";

		// Token: 0x04001279 RID: 4729
		private static string SpucWorkerProcessName = "SPUCWorkerProcess";

		// Token: 0x0400127A RID: 4730
		private static string SpucHostProcessName = "SPUCHostService";

		// Token: 0x0400127B RID: 4731
		internal static readonly Guid UseCookieForWorkloadAppTitleAttributionKillSwitchId = new Guid("CCA5356F-03BA-4EA2-9166-A3BE32FC1EB6");

		// Token: 0x0400127C RID: 4732
		private static readonly Guid AuditAddingWebTemplateIdKillSwitch = new Guid("047DCF5B-2160-4994-ACD8-E216A7EB2304");

		// Token: 0x0400127D RID: 4733
		internal static string WorkloadAttributionCookieName = "SPWorkLoadAttribution";

		// Token: 0x0400127E RID: 4734
		internal static string WorkloadAttributionCookieAppTitle = "AppTitle";

		// Token: 0x0400127F RID: 4735
		internal static string WorkloadAttributionCookieRequestUrl = "Url";

		// Token: 0x04001280 RID: 4736
		private static readonly HashSet<Type> TypeConverterAllowList = new HashSet<Type>
		{
			typeof(bool),
			typeof(double),
			typeof(string),
			typeof(int),
			typeof(DateTime),
			typeof(SPFieldUrlValue),
			typeof(SPFieldUserValue),
			typeof(SPFieldUserValueCollection)
		};

		// Token: 0x04001281 RID: 4737
		private static readonly HashSet<Type> safeIDictionaryTypes = new HashSet<Type>
		{
			typeof(DictionaryBase),
			typeof(Hashtable),
			typeof(SortedList),
			typeof(IOrderedDictionary),
			typeof(OrderedDictionary),
			typeof(ListDictionary),
			typeof(HybridDictionary),
			typeof(Dictionary<, >),
			typeof(SortedDictionary<, >),
			typeof(SortedList<, >),
			typeof(ConcurrentDictionary<, >),
			typeof(StringDictionary),
			typeof(NameValueCollection)
		};

		// Token: 0x04001282 RID: 4738
		private static readonly HashSet<Type> safeWCFWellKnownAssemblyTypes = new HashSet<Type>
		{
			typeof(int),
			typeof(long),
			typeof(double),
			typeof(float),
			typeof(decimal),
			typeof(bool),
			typeof(byte),
			typeof(sbyte),
			typeof(uint),
			typeof(ulong),
			typeof(char),
			typeof(DateTime),
			typeof(TimeSpan),
			typeof(Guid),
			typeof(string),
			typeof(Uri),
			typeof(Version),
			typeof(SortedList),
			typeof(SortedList<, >),
			typeof(Dictionary<, >),
			typeof(Collection<>)
		};

		// Token: 0x04001283 RID: 4739
		private static Regex s_UIVersionRegexOp = null;

		// Token: 0x04001284 RID: 4740
		private static Random s_randomGenerator;

		// Token: 0x04001285 RID: 4741
		private static string[] s_aspNetSuffixes = new string[] { ".aspx", ".svc", ".ashx", ".asmx" };

		// Token: 0x04001286 RID: 4742
		private static Hashtable s_htLightBoxExtentions;

		// Token: 0x04001287 RID: 4743
		internal static readonly string OneNoteDotComHost = "https://app.onenote.com/notebook/";

		// Token: 0x04001288 RID: 4744
		internal static readonly string SPOPrefix = "1%7C";

		// Token: 0x04001289 RID: 4745
		private static Hashtable mimeTypesIndex;

		// Token: 0x0400128A RID: 4746
		private static readonly Guid BlogFeatureId = new Guid("FAF00902-6BAB-4583-BD02-84DB191801D8");

		// Token: 0x0400128B RID: 4747
		private static readonly Guid IsSearchRequestKillSwitch = new Guid("125db9d0-8669-4d0b-a913-8ab15ad0d9cc");

		// Token: 0x0400128C RID: 4748
		private static readonly Guid VroomDisallowResponseEndKillSwitch = Guid.Parse("9f2cc524-2c94-4804-b416-fd7e3fbe998c");

		// Token: 0x0400128D RID: 4749
		private static readonly Guid DoNotRedirectVroomRequestsToThrottleHtmKillSwitch = Guid.Parse("a93397c4-3321-496f-968b-063b174d38e7");

		// Token: 0x0400128E RID: 4750
		private static bool? useCookieWorkaround = null;

		// Token: 0x0400128F RID: 4751
		private static PropertyInfo ShareablePropertyInfo = null;

		// Token: 0x04001290 RID: 4752
		private static NameValueCollection _htmlProgMap;

		// Token: 0x04001291 RID: 4753
		private static NameValueCollection _handleUrlMap;

		// Token: 0x04001292 RID: 4754
		private static readonly string ImnPawnHtml = "{0}<a href='#' onclick='IMNImageOnClick(event);return false;' class='{1}' {2}>{3}<img name='imnmark' class='{4}' title='' ShowOfflinePawn='1' src='{5}' {6} alt='";

		// Token: 0x04001293 RID: 4755
		private static int s_ImnId;

		// Token: 0x04001294 RID: 4756
		private static readonly Type[] ObjectType = new Type[]
		{
			null,
			typeof(string),
			typeof(int),
			typeof(DateTime)
		};

		// Token: 0x04001295 RID: 4757
		internal static readonly Guid ContinueForTypeMismatchKillSwitch = new Guid("760F6B80-38F1-492B-ACE4-58D1B2B6863A");

		// Token: 0x04001296 RID: 4758
		internal static readonly Guid AttachmentsDecodedUrlKillSwitch = new Guid("5E9F90B3-3C2D-415D-A053-18087A419344");

		// Token: 0x04001297 RID: 4759
		internal static readonly Guid DeleteAttachmentsBeforeAddKillSwitch = new Guid("F4F8FF3D-7A00-460F-8BC9-D42D8D0D7184");

		// Token: 0x04001298 RID: 4760
		internal static readonly Guid UseAttachmentLeafnameKillSwitch = new Guid("0CBC4C4D-0E95-4244-B798-99FCD7D31BBC");

		// Token: 0x04001299 RID: 4761
		private static SPVolatileCache<string, MemberInfo> m_memberInfoCacheTable = new SPVolatileCache<string, MemberInfo>();

		// Token: 0x0400129A RID: 4762
		private static readonly char[] s_mphex2ch = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};

		// Token: 0x0400129B RID: 4763
		private static readonly char[] s_rgSlash = new char[] { '/' };

		// Token: 0x0400129C RID: 4764
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticReadonlyField)]
		public static readonly string WebRelativeUrlPrefix = "~site/";

		// Token: 0x0400129D RID: 4765
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticReadonlyField)]
		public static readonly string SiteRelativeUrlPrefix = "~sitecollection/";

		// Token: 0x0400129E RID: 4766
		internal static string[] ResolveUserAdProperties = new string[]
		{
			"objectSID", "mail", "mobile", "displayName", "title", "department", "proxyAddresses", "cn", "samAccountName", "groupType",
			"userAccountControl", "distinguishedName", "objectClass"
		};

		// Token: 0x0400129F RID: 4767
		internal static string[] ResolveUserAdPropertiesWithUpn = new string[]
		{
			"objectSID", "mail", "mobile", "displayName", "title", "department", "proxyAddresses", "cn", "samAccountName", "groupType",
			"userAccountControl", "distinguishedName", "objectClass", "userPrincipalName"
		};

		// Token: 0x040012A0 RID: 4768
		private static XmlSchemaSet _scriptxSchemaSet;

		// Token: 0x040012A1 RID: 4769
		private static string[] blogPages = new string[] { "Category.aspx", "Post.aspx", "Default.aspx", "Date.aspx", "MonthlyArchive.aspx" };

		// Token: 0x040012A2 RID: 4770
		private static string _ApplicationPoolName = string.Empty;

		// Token: 0x040012A3 RID: 4771
		private static readonly Guid _AppPoolNameFromCmdlineKillSwitch = new Guid("601da122-f559-4fe1-8196-be7dfde99234");

		// Token: 0x040012A4 RID: 4772
		private static string[] GlobalListNames = new string[]
		{
			"Lists", "Docs", "WebParts", "ComMd", "Webs", "Workflow", "WFTemp", "Solutions", "Self", "UserInfo",
			"AppPrincipals"
		};

		// Token: 0x040012A5 RID: 4773
		private static readonly HashSet<string> s_globalList = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"Lists", "Docs", "WebParts", "ComMd", "Webs", "Workflow", "WFTemp", "Solutions", "Self", "UserInfo",
			"AppPrincipals"
		};

		// Token: 0x040012A6 RID: 4774
		private static SPUtility.ContentDBEqualityComparer contentDbEqualityComparer = new SPUtility.ContentDBEqualityComparer();

		// Token: 0x040012A7 RID: 4775
		internal static readonly Guid SecurityTrimRecycleBinKillSwitchV3 = new Guid("08f02cf0-5248-4f07-92a4-f95f15ba0059");

		// Token: 0x040012A8 RID: 4776
		internal static readonly Guid RequestUsageFileSyncKillSwitch = new Guid("BADCBA65-8322-45EF-A02C-1021651F7DE3");

		// Token: 0x040012A9 RID: 4777
		internal static readonly Guid RequestUsageWopiRequestKillSwitch = new Guid("c059f17e-bca5-40a5-9c4c-6ba360ef1d90");

		// Token: 0x040012AA RID: 4778
		internal static Guid s_guidPWASiteFeatureGuid = new Guid("{697C64B9-3DFF-4981-9394-0A62632120EC}");

		// Token: 0x040012AB RID: 4779
		private static readonly Guid CanonicalizeLayoutsPaths = new Guid("E6EAAF3C-17F4-4F1B-B0F9-005B08921088");

		// Token: 0x040012AC RID: 4780
		private static string s_strRegLoc;

		// Token: 0x040012AD RID: 4781
		private static string s_genericSetupPathBase;

		// Token: 0x040012AE RID: 4782
		private static int s_genericSetupPathVersion;

		// Token: 0x040012AF RID: 4783
		private static bool s_genericSetupPathInitialized;

		// Token: 0x040012B0 RID: 4784
		private static readonly Guid s_StopUsingSpcontext = new Guid("69E23215-1C6B-45AE-B498-915B2900A28E");

		// Token: 0x040012B1 RID: 4785
		private static Guid DoNotSetContextsForSiteKillSwitch = new Guid("40603418-296F-4743-B7AF-DB4C081B0466");

		// Token: 0x040012B2 RID: 4786
		private static readonly Guid s_UseEnhancedUserKeyPipeline = new Guid("88D08A9D-059A-43DC-A8D2-4C578BA7E98F");

		// Token: 0x020001DE RID: 478
		private class CobaltEndpointImpl : CobaltEndpoint
		{
			// Token: 0x06001B90 RID: 7056 RVA: 0x001C326B File Offset: 0x001C146B
			public CobaltEndpointImpl(SPFile spFile)
			{
				this._spFile = spFile;
			}

			// Token: 0x06001B91 RID: 7057 RVA: 0x001C327C File Offset: 0x001C147C
			public override void ExecuteRequestBatch(RequestBatch requestBatch)
			{
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, new DisposalEscrow(), this._spFile, null, null, null);
			}

			// Token: 0x040012C4 RID: 4804
			private readonly SPFile _spFile;
		}

		// Token: 0x020001DF RID: 479
		internal class ScriptxSectionInfo
		{
			// Token: 0x1700063D RID: 1597
			// (get) Token: 0x06001B92 RID: 7058 RVA: 0x001C32A5 File Offset: 0x001C14A5
			// (set) Token: 0x06001B93 RID: 7059 RVA: 0x001C32AD File Offset: 0x001C14AD
			public bool AllTokens { get; set; }

			// Token: 0x1700063E RID: 1598
			// (get) Token: 0x06001B94 RID: 7060 RVA: 0x001C32B6 File Offset: 0x001C14B6
			// (set) Token: 0x06001B95 RID: 7061 RVA: 0x001C32BE File Offset: 0x001C14BE
			public IEnumerable<string> Tokens { get; set; }
		}

		// Token: 0x020001E0 RID: 480
		internal class ResxScriptxInfo
		{
			// Token: 0x1700063F RID: 1599
			// (get) Token: 0x06001B97 RID: 7063 RVA: 0x001C32CF File Offset: 0x001C14CF
			// (set) Token: 0x06001B98 RID: 7064 RVA: 0x001C32D7 File Offset: 0x001C14D7
			public bool FilePresent { get; set; }

			// Token: 0x17000640 RID: 1600
			// (get) Token: 0x06001B99 RID: 7065 RVA: 0x001C32E0 File Offset: 0x001C14E0
			// (set) Token: 0x06001B9A RID: 7066 RVA: 0x001C32E8 File Offset: 0x001C14E8
			public bool JustCached { get; set; }

			// Token: 0x17000641 RID: 1601
			// (get) Token: 0x06001B9B RID: 7067 RVA: 0x001C32F1 File Offset: 0x001C14F1
			// (set) Token: 0x06001B9C RID: 7068 RVA: 0x001C32F9 File Offset: 0x001C14F9
			public bool CamelCaseIdentifiers { get; set; }

			// Token: 0x17000642 RID: 1602
			// (get) Token: 0x06001B9D RID: 7069 RVA: 0x001C3302 File Offset: 0x001C1502
			// (set) Token: 0x06001B9E RID: 7070 RVA: 0x001C330A File Offset: 0x001C150A
			public string JavascriptClassName { get; set; }

			// Token: 0x17000643 RID: 1603
			// (get) Token: 0x06001B9F RID: 7071 RVA: 0x001C3313 File Offset: 0x001C1513
			// (set) Token: 0x06001BA0 RID: 7072 RVA: 0x001C331B File Offset: 0x001C151B
			public DateTime LastModified { get; set; }

			// Token: 0x17000644 RID: 1604
			// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x001C3324 File Offset: 0x001C1524
			// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x001C332C File Offset: 0x001C152C
			public IDictionary<string, SPUtility.ScriptxSectionInfo> SectionInfo { get; set; }

			// Token: 0x06001BA3 RID: 7075 RVA: 0x001C3335 File Offset: 0x001C1535
			public ResxScriptxInfo()
			{
				this.CamelCaseIdentifiers = true;
			}

			// Token: 0x06001BA4 RID: 7076 RVA: 0x001C3368 File Offset: 0x001C1568
			public bool IncludeAllTokens(IEnumerable<string> sectionFilter)
			{
				if (!this.FilePresent)
				{
					return true;
				}
				if (sectionFilter != null)
				{
					return sectionFilter.Any<string>((string section) => this.SectionInfo[section].AllTokens);
				}
				return this.SectionInfo.Any<KeyValuePair<string, SPUtility.ScriptxSectionInfo>>((KeyValuePair<string, SPUtility.ScriptxSectionInfo> kvpair) => kvpair.Value.AllTokens);
			}
		}

		// Token: 0x020001E1 RID: 481
		internal class ResxInfo
		{
			// Token: 0x17000645 RID: 1605
			// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x001C33BD File Offset: 0x001C15BD
			// (set) Token: 0x06001BA8 RID: 7080 RVA: 0x001C33C5 File Offset: 0x001C15C5
			public bool FilePresent { get; set; }

			// Token: 0x17000646 RID: 1606
			// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x001C33CE File Offset: 0x001C15CE
			// (set) Token: 0x06001BAA RID: 7082 RVA: 0x001C33D6 File Offset: 0x001C15D6
			public string JavascriptClassName { get; set; }

			// Token: 0x17000647 RID: 1607
			// (get) Token: 0x06001BAB RID: 7083 RVA: 0x001C33DF File Offset: 0x001C15DF
			// (set) Token: 0x06001BAC RID: 7084 RVA: 0x001C33E7 File Offset: 0x001C15E7
			public DateTime LastModified { get; set; }

			// Token: 0x17000648 RID: 1608
			// (get) Token: 0x06001BAD RID: 7085 RVA: 0x001C33F0 File Offset: 0x001C15F0
			// (set) Token: 0x06001BAE RID: 7086 RVA: 0x001C33F8 File Offset: 0x001C15F8
			public IDictionary<string, string> TokenValues { get; set; }
		}

		// Token: 0x020001E2 RID: 482
		// (Invoke) Token: 0x06001BB1 RID: 7089
		private delegate void AddressReader(MailAddress a);

		// Token: 0x020001E3 RID: 483
		// (Invoke) Token: 0x06001BB5 RID: 7093
		private delegate MailAddress FromAddressGenerator(SPWeb web);

		// Token: 0x020001E4 RID: 484
		// (Invoke) Token: 0x06001BB9 RID: 7097
		internal delegate void ProvisionWikiPage(SPFile wikipage);

		// Token: 0x020001E5 RID: 485
		internal enum SPItemIdType
		{
			// Token: 0x040012D3 RID: 4819
			ItemId,
			// Token: 0x040012D4 RID: 4820
			RecurrenceInstanceId,
			// Token: 0x040012D5 RID: 4821
			MasterSeriesId
		}

		// Token: 0x020001E6 RID: 486
		[Flags]
		internal enum AppWebUrlParsing
		{
			// Token: 0x040012D7 RID: 4823
			None = 0,
			// Token: 0x040012D8 RID: 4824
			AppSiteDomainPrefix = 1,
			// Token: 0x040012D9 RID: 4825
			SubscriptionName = 2,
			// Token: 0x040012DA RID: 4826
			AppSiteDomainId = 4,
			// Token: 0x040012DB RID: 4827
			AppWebDomainId = 8,
			// Token: 0x040012DC RID: 4828
			All = -1
		}

		// Token: 0x020001E7 RID: 487
		private class ContentDBEqualityComparer : IEqualityComparer<SPContentDatabase>
		{
			// Token: 0x06001BBC RID: 7100 RVA: 0x001C3409 File Offset: 0x001C1609
			public bool Equals(SPContentDatabase x, SPContentDatabase y)
			{
				return x.Id == y.Id;
			}

			// Token: 0x06001BBD RID: 7101 RVA: 0x001C341C File Offset: 0x001C161C
			public int GetHashCode(SPContentDatabase obj)
			{
				return obj.Id.GetHashCode();
			}
		}

		// Token: 0x020001E8 RID: 488
		private enum SyncClientAuditLogs
		{
			// Token: 0x040012DE RID: 4830
			Block_Sync_Client,
			// Token: 0x040012DF RID: 4831
			Allow_Sync_Client
		}

		// Token: 0x020001E9 RID: 489
		private class SPPrincipalEntityType
		{
			// Token: 0x06001BBF RID: 7103 RVA: 0x001C3445 File Offset: 0x001C1645
			public SPPrincipalEntityType(SPPrincipalType scopes, string[] entityTypes)
			{
				this.m_Scopes = scopes;
				this.m_EntityTypes = entityTypes;
			}

			// Token: 0x06001BC0 RID: 7104 RVA: 0x001C345C File Offset: 0x001C165C
			public SPPrincipalEntityType(SPPrincipalType scopes, SPPrincipalSource sources, SPWeb web, SPWebApplication webApplication, SPUrlZone? urlZone)
			{
				this.m_Scopes = scopes;
				if (web == null && null == webApplication)
				{
					ULS.SendTraceTag(17838305U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No web or webapp so this can't be a claims operation. Not calculating EntityTypes.");
					this.m_EntityTypes = null;
					return;
				}
				if ((sources & SPPrincipalSource.MembershipProvider) == SPPrincipalSource.None && (sources & SPPrincipalSource.RoleProvider) == SPPrincipalSource.None)
				{
					ULS.SendTraceTag(17838306U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sources don't include claim provider sources data. Not calculating EntityTypes.");
					this.m_EntityTypes = null;
					return;
				}
				Uri claimsOperationUri;
				if (null == (claimsOperationUri = SPUtility.GetClaimsOperationUri(web, webApplication, urlZone)))
				{
					ULS.SendTraceTag(17838307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not load url for web so couldn't calculate EntityTypes. Web: '{0}', WebApp: '{1}'.", new object[]
					{
						(web != null) ? web.ID.ToString() : "null",
						(webApplication != null) ? webApplication.Id.ToString() : "null"
					});
					return;
				}
				this.m_EntityTypes = SPClaimEntityTypes.ConvertFromPrincipalType(claimsOperationUri, scopes);
				ULS.SendTraceTag(17838336U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "EntityTypes calculated. Web: '{0}', WebApp: '{1}', EntityTypeCount: '{2}'.", new object[]
				{
					(web != null) ? web.ID.ToString() : "null",
					(webApplication != null) ? webApplication.Id.ToString() : "null",
					this.m_EntityTypes.Length
				});
			}

			// Token: 0x17000649 RID: 1609
			// (get) Token: 0x06001BC1 RID: 7105 RVA: 0x001C35D4 File Offset: 0x001C17D4
			public SPPrincipalType Scopes
			{
				get
				{
					return this.m_Scopes;
				}
			}

			// Token: 0x1700064A RID: 1610
			// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x001C35DC File Offset: 0x001C17DC
			public string[] EntityTypes
			{
				get
				{
					return this.m_EntityTypes;
				}
			}

			// Token: 0x040012E0 RID: 4832
			private SPPrincipalType m_Scopes;

			// Token: 0x040012E1 RID: 4833
			private string[] m_EntityTypes;
		}
	}
}
