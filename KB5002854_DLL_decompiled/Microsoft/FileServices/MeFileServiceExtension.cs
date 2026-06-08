using System;
using Microsoft.CoreServices;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices;

internal static class MeFileServiceExtension
{
	internal static Drive Drive(CurrentUserRequestContext requestUserContext)
	{
		AssertDriveConditions();
		try
		{
			SPSite mySite = requestUserContext.MySite;
			SPWeb mySiteRootWeb = requestUserContext.MySiteRootWeb;
			SPDocumentLibrary documentLibrary = FileService.DefaultDocumentLibrary(mySiteRootWeb);
			return new Drive(mySite, mySiteRootWeb, documentLibrary, isDefault: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7647891u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, ex.ToString());
			throw;
		}
	}

	internal static void AssertDriveConditions()
	{
		if (!FileServiceUtility.DeprecatedCheckIfMySiteContext())
		{
			string message = "The current web is not a mysite web - 'me' cannot be used.";
			throw new NotSupportedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.WebTemplateId == 54 && FileServiceHelper.IsAppOnlyRequest())
		{
			string message2 = "Call was made to the default drive, which is not supported for apponly tokens.";
			throw new InvalidRequestFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
		}
	}
}
