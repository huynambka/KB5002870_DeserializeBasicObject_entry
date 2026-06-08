using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Services;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Administration.WebServices;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class ContentDeploymentRemoteImport : WebService
{
	internal static string GetWebServiceUrl(string adminPortUrl)
	{
		Uri baseUri = new Uri(adminPortUrl);
		Uri uri = new Uri(baseUri, "_vti_adm/ContentDeploymentRemoteImport.asmx");
		return uri.ToString();
	}

	[WebMethod]
	public string GetRemoteAdminServerUrl(string clientVersion)
	{
		try
		{
			ValidateRequest(HttpContext.Current, skipDesignatedWFEValidation: true);
			string fullBuildVersion = OfficeVersion.FullBuildVersion;
			if (string.Compare(clientVersion, fullBuildVersion, StringComparison.OrdinalIgnoreCase) != 0)
			{
				ULS.SendTraceTag(879847733u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "ContentDeploymentRemoteImport.GetRemoteAdminServerUrl(): The web-service (ie destination) and client (ie source) versions do not match and this could cause problems. They are '{0}' and '{1}' respectively", fullBuildVersion, clientVersion);
			}
			ContentDeploymentConfiguration instance = ContentDeploymentConfiguration.GetInstance();
			return instance.AdminServerUrl;
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1664693101u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.GetRemoteAdminServerUrl(): caught exception '{0}'.", ex.ToString());
			throw PublishingSoapException.HandleException(ex);
		}
	}

	[WebMethod]
	public VirtualServerInformation[] GetVirtualServersInformation()
	{
		try
		{
			ValidateRequest(HttpContext.Current, skipDesignatedWFEValidation: true);
			List<VirtualServerInformation> list = new List<VirtualServerInformation>();
			SPWebService contentService = SPWebService.ContentService;
			foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
			{
				VirtualServerInformation virtualServerInformation = new VirtualServerInformation();
				virtualServerInformation.VirtualServerName = (string.IsNullOrEmpty(((SPPersistedObject)item).Name) ? item.DefaultServerComment : ((SPPersistedObject)item).Name);
				virtualServerInformation.VirtualServerUrl = item.GetResponseUri((SPUrlZone)0).ToString();
				list.Add(virtualServerInformation);
			}
			return list.ToArray();
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1664693102u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.GetVirtualServersInformation(): caught exception '{0}'.", ex.ToString());
			throw PublishingSoapException.HandleException(ex);
		}
	}

	[WebMethod]
	public string[] GetSiteCollectionNames(string virtualServerUrl)
	{
		try
		{
			ValidateRequest(HttpContext.Current, skipDesignatedWFEValidation: true);
			CommonUtilities.ConfirmNotNullOrEmpty(virtualServerUrl, "virtualServerUrl");
			SPWebApplication val = SPWebApplication.Lookup(new Uri(virtualServerUrl));
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				return val.Sites.Names;
			}
			ULS.SendTraceWithCallStackTag(1664693103u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.GetSiteCollectionNames(): The specified virtualServer was not found (or isn't extended).");
			throw new ArgumentOutOfRangeException("virtualServerUrl");
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1664693104u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.GetSiteCollectionNames(): caught exception '{0}'.", ex.ToString());
			throw PublishingSoapException.HandleException(ex);
		}
	}

	[WebMethod]
	public Guid CreateJob(string description, Guid sourceId, string destinationServerUrl, string destinationSiteCollection, SPIncludeSecurity includeSecurity, SPImportUserInfoDateTimeOption includeUserInfoDateTime, bool enableEventReceivers, bool fileCompression)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		ContentDeploymentJob contentDeploymentJob = null;
		try
		{
			ULS.SendTraceTag(1664693105u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.CreateJob(): Begin. SourceId='{0}', destinationServerUrl='{1}', destinationSiteCollection='{2}', includeSecurity='{3}', includeUserInfoDateTime={4}', enableEventReceivers='{5}', fileCompression='{6}'.", sourceId, destinationServerUrl, destinationSiteCollection, includeSecurity, includeUserInfoDateTime, enableEventReceivers, fileCompression);
			ValidateRequest(HttpContext.Current);
			ContentDeploymentJobCollection allJobs = ContentDeploymentJob.GetAllJobs();
			contentDeploymentJob = allJobs.Add();
			string remoteImportJobsName = ContentDeploymentJob.GetRemoteImportJobsName(sourceId);
			try
			{
				ContentDeploymentJob instance;
				using (instance = ContentDeploymentJob.GetInstance(remoteImportJobsName))
				{
					instance.Delete();
				}
			}
			catch (ArgumentOutOfRangeException)
			{
				ULS.SendTraceTag(1664693106u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.CreateJob(): Did not find existing job with name='{0}'. No need to delete anything.", remoteImportJobsName);
			}
			contentDeploymentJob.JobType = ContentDeploymentJobType.RemoteImport;
			contentDeploymentJob.Name = remoteImportJobsName;
			contentDeploymentJob.Description = description;
			contentDeploymentJob.IsEnabled = true;
			contentDeploymentJob.IsQuickDeployJob = false;
			contentDeploymentJob.NotificationSettings = ContentDeploymentNotificationSettings.None;
			contentDeploymentJob.RemoteJobDestinationServerUri = new Uri(destinationServerUrl);
			contentDeploymentJob.RemoteJobDestinationSiteCollection = destinationSiteCollection;
			contentDeploymentJob.RemoteJobIncludeSecurity = includeSecurity;
			contentDeploymentJob.RemoteJobIncludeUserInfoDateTime = includeUserInfoDateTime;
			contentDeploymentJob.RemoteEnableEventReceivers = enableEventReceivers;
			contentDeploymentJob.RemoteFileCompression = fileCompression;
			contentDeploymentJob.RemoteSourceJobId = sourceId;
			contentDeploymentJob.Update();
			ULS.SendTraceTag(1664693107u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.CreateJob(): Begin. SourceId='{0}'. Created job Id='{1}'.", sourceId, contentDeploymentJob.Id);
			return contentDeploymentJob.Id;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceWithCallStackTag(1664693108u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.CreateJob(): caught exception '{0}'.", ex2.ToString());
			throw PublishingSoapException.HandleException(ex2);
		}
		finally
		{
			if (contentDeploymentJob != null)
			{
				contentDeploymentJob.Dispose();
				contentDeploymentJob = null;
			}
		}
	}

	[WebMethod]
	public ContentDeploymentRemoteJobStatus GetJobStatus(Guid jobId)
	{
		try
		{
			ULS.SendTraceTag(1664693109u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.GetJobStatus(): Begin. JobId='{0}'.", jobId);
			ValidateRequest(HttpContext.Current);
			using ContentDeploymentJob contentDeploymentJob = ContentDeploymentJob.GetInstance(jobId);
			EnsureRemoteImportJob(contentDeploymentJob);
			contentDeploymentJob.CheckReportStatusVsTimerJobStatus();
			using ContentDeploymentJobReport jobReport = contentDeploymentJob.LastReport;
			ContentDeploymentRemoteJobStatus contentDeploymentRemoteJobStatus = ContentDeploymentRemoteJobStatus.CreateNew(jobReport);
			ULS.SendTraceTag(1664693110u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.RunJob(): GetJobStatus. JobId='{0}'. RemoteStatus='{1}'.", jobId, (contentDeploymentRemoteJobStatus == null) ? "NULL" : contentDeploymentRemoteJobStatus.Status.ToString());
			return contentDeploymentRemoteJobStatus;
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1664693111u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.GetJobStatus(): caught exception '{0}'.", ex.ToString());
			throw PublishingSoapException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RunJob(Guid jobId)
	{
		try
		{
			ULS.SendTraceTag(1664693112u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.RunJob(): Begin. JobId='{0}'.", jobId);
			ValidateRequest(HttpContext.Current);
			using (ContentDeploymentJob contentDeploymentJob = ContentDeploymentJob.GetInstance(jobId))
			{
				EnsureRemoteImportJob(contentDeploymentJob);
				contentDeploymentJob.Run(runAsynchronously: true);
			}
			ULS.SendTraceTag(1664693113u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.RunJob(): End. JobId='{0}'.", jobId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1664693114u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.RunJob(): caught exception '{0}'.", ex.ToString());
			throw PublishingSoapException.HandleException(ex);
		}
	}

	[WebMethod]
	public void DeleteJob(Guid jobId)
	{
		try
		{
			ULS.SendTraceTag(1664693296u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.DeleteJob(): Begin. JobId='{0}'.", jobId);
			ValidateRequest(HttpContext.Current);
			using (ContentDeploymentJob contentDeploymentJob = ContentDeploymentJob.GetInstance(jobId))
			{
				EnsureRemoteImportJob(contentDeploymentJob);
				contentDeploymentJob.Delete();
			}
			ULS.SendTraceTag(1664693297u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.DeleteJob(): End. JobId='{0}'.", jobId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1664693298u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.DeleteJob(): caught exception '{0}'.", ex.ToString());
			throw PublishingSoapException.HandleException(ex);
		}
	}

	[WebMethod]
	public void CancelJob(Guid jobId)
	{
		try
		{
			ULS.SendTraceTag(1664693299u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.CancelJob(): Begin. JobId='{0}'.", jobId);
			ValidateRequest(HttpContext.Current);
			using (ContentDeploymentJob contentDeploymentJob = ContentDeploymentJob.GetInstance(jobId))
			{
				EnsureRemoteImportJob(contentDeploymentJob);
				contentDeploymentJob.Cancel();
			}
			ULS.SendTraceTag(1664693300u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.CancelJob(): End. JobId='{0}'.", jobId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1664693301u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.CancelJob(): caught exception '{0}'.", ex.ToString());
			throw PublishingSoapException.HandleException(ex);
		}
	}

	[WebMethod]
	public void DeleteImportLogs(Guid sourceJobId)
	{
		try
		{
			ULS.SendTraceTag(1664693302u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.DeleteImportLogs(): Begin. SourceJobId='{0}'.", sourceJobId);
			ValidateRequest(HttpContext.Current);
			ContentDeploymentJob.DeleteDirectoryAsProcessAccount(ContentDeploymentJob.GetPathForJobsPrimeLogs(sourceJobId));
			ULS.SendTraceTag(1664693303u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentRemoteImport.DeleteImportLogs(): End. SourceJobId='{0}'.", sourceJobId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1664693304u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.DeleteImportLogs(): caught exception '{0}'.", ex.ToString());
			throw PublishingSoapException.HandleException(ex);
		}
	}

	private static void ValidateRequest(HttpContext context)
	{
		ValidateRequest(context, skipDesignatedWFEValidation: true);
	}

	private static void ValidateRequest(HttpContext context, bool skipDesignatedWFEValidation)
	{
		CommonUtilities.EnsureAuthentication(context);
		ContentDeploymentConfiguration instance = ContentDeploymentConfiguration.GetInstance();
		if (!instance.AcceptIncomingJobs)
		{
			string message = string.Format(CultureInfo.InvariantCulture, Resources.GetString("CDErrorDeployWebServiceIncomingRequestsNotEnabled"), new object[2]
			{
				SPHttpUtility.HtmlEncode(CommonUtilities.CurrentUri.ToString()),
				CommonUtilities.GetUrlDisplayLink(ContentDeploymentConfiguration.SettingsPageUrl, Resources.GetString("CDSettingsPageTitle"))
			});
			ULS.SendTraceWithCallStackTag(1664693305u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.ValidateRequest(): farm is not configured to accept incoming cd jobs.");
			throw new ContentDeploymentException(message);
		}
		HttpRequest request = HttpContext.Current.Request;
		if (instance.RequiresSecureConnection && !request.IsSecureConnection)
		{
			string message = Resources.GetFormattedString("CDErrorDeployNonSslRequest", CommonUtilities.GetUrlDisplayLink(ContentDeploymentConfiguration.SettingsPageUrl, Resources.GetString("CDSettingsPageTitle")));
			ULS.SendTraceWithCallStackTag(1664693345u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.ValidateRequest(): Confiuration is set to only accept SSL but request is not on a secure connection.");
			throw new ContentDeploymentException(message);
		}
		if (!skipDesignatedWFEValidation && string.Compare(CommonUtilities.CurrentUri.Authority, instance.AdminServerUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			string message = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("CDErrorDeployNonDesignatedWfe"));
			ULS.SendTraceWithCallStackTag(1664693346u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.ValidateRequest(): server servicing this request is not the designated web-front-end server for CD jobs.");
			throw new ContentDeploymentException(message);
		}
	}

	private static void EnsureRemoteImportJob(ContentDeploymentJob job)
	{
		if (job.JobType != ContentDeploymentJobType.RemoteImport)
		{
			ULS.SendTraceWithCallStackTag(1664693347u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentRemoteImport.EnsureRemoteImportJob(): Job must be a remote import job. JobName='{0}'. JonType='{1}'.", (job == null) ? "NULL" : job.Name, (job == null) ? "NULL" : job.JobType.ToString());
			throw new InvalidOperationException(Resources.GetFormattedString("CDWebServiceInvalidJobType", job.Name));
		}
	}
}
