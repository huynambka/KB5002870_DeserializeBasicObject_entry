using System;
using System.Globalization;
using System.Net;
using System.Web;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.FileServices;

internal static class FileServiceUtility
{
	private const string NoCapabilitiesOrLicenseErrorCode = "NoCapabilitiesOrLicense";

	internal static string ProvisionPersonalDocumentLibraryAndThrow()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		SPWeb web = SPControl.GetContextWeb(HttpContext.Current);
		try
		{
			string documentLibraryUrl = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				PeopleManager pplManager = new PeopleManager();
				SPSecurity.RunWithAllowUnsafeUpdates(web, (Action)delegate
				{
					try
					{
						documentLibraryUrl = pplManager.GetDefaultDocumentLibrary(null, createSiteIfNotExists: true, PersonalSiteCreationPriority.High);
					}
					catch (ClientServiceException ex2)
					{
						HttpStatusCode? httpStatusCode = ex2.ErrorInformation.HttpStatusCode;
						if (httpStatusCode != HttpStatusCode.Unauthorized || !httpStatusCode.HasValue || !ex2.ErrorInformation.Message.Contains("NoCapabilitiesOrLicense"))
						{
							ULS.SendTraceTag(36466887u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, $"ClientServiceException occured that was not license related. Ex: {ex2}");
							throw;
						}
						throw new NotAllowedFileServiceException(MonitoringDataProvider.ProvisionPersonalSiteAndThrowMonitoringData, exposeMessageToClient: true, isExpected: true, null, "You do not have access to create this personal site or you do not have a valid license");
					}
				});
			});
			if (!string.IsNullOrEmpty(documentLibraryUrl))
			{
				ULS.SendTraceTag(25298051u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "MySite is present immediately after provisioning request. It was either already provisioned or did so synchronously");
				return documentLibraryUrl;
			}
			MonitoringData provisionPersonalSiteAndThrowMonitoringData = MonitoringDataProvider.ProvisionPersonalSiteAndThrowMonitoringData;
			string message = SPResource.GetString(CultureInfo.CurrentUICulture, "FileService_MySiteProvisioningError", new object[0]);
			throw new ItemNotFoundFileServiceException(provisionPersonalSiteAndThrowMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ProvisionPersonalSiteAndThrowMonitoringData, e);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	internal static bool CheckIfMySiteContext()
	{
		ISPWebWrapper currentWeb = SPObjectFactory.Instance.CurrentWeb;
		if (currentWeb.TemplateId != 54)
		{
			return currentWeb.TemplateId == 21;
		}
		return true;
	}

	internal static bool DeprecatedCheckIfMySiteContext()
	{
		if (!SPContext.IsCurrentContextInitialized)
		{
			ULS.SendTraceTag(19173404u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SPContext.IsCurrentContextInitialized is false");
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "SPContext.IsCurrentContextInitialized is false");
		}
		if (SPContext.Current.Web == null)
		{
			ULS.SendTraceTag(19173405u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Current context web is null");
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Current context web is null");
		}
		if (SPContext.Current.Web.WebTemplateId != 54)
		{
			return SPContext.Current.Web.WebTemplateId == 21;
		}
		return true;
	}

	internal static bool CheckIfMySiteHostContext()
	{
		if (!SPContext.IsCurrentContextInitialized)
		{
			ULS.SendTraceTag(19173406u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SPContext.IsCurrentContextInitialized is false");
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "SPContext.IsCurrentContextInitialized is false");
		}
		if (SPContext.Current.Web == null)
		{
			ULS.SendTraceTag(19173407u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Current context web is null");
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Current context web is null");
		}
		return SPContext.Current.Web.WebTemplateId == 54;
	}
}
