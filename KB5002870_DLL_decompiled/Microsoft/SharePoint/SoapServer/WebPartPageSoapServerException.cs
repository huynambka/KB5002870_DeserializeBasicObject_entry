using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.SoapServer;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WebPartPageSoapServerException : SoapServerException
{
	protected WebPartPageSoapServerException(XmlNode details)
		: base(details)
	{
	}

	public new static Exception HandleException(Exception ex)
	{
		return HandleException(ex, "GenericErrorText");
	}

	internal static Exception HandleException(Exception ex, string defaultMessageID)
	{
		if (ex == null)
		{
			return SoapServerException.MakeSoapException("NULL SOAP exception.");
		}
		if (ex is UnauthorizedAccessException || ex is SoapServerException || ex is SPException || ex is COMException || ex is WebPartPageUserException || ex is OutOfMemoryException || ex is WebPartPageSoapServerException || ex is DataSourceControlDisabledException || ex is NeedSsoCredentialsException || ex is NeedHybridSsoCredentialsException)
		{
			return SoapServerException.HandleException(ex);
		}
		if (ex != null)
		{
			ULS.SendTraceTag(1635149433u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SOAP exception: {0}", ex);
		}
		string strError = WebPartPageResource.GetString(defaultMessageID);
		for (Exception innerException = ex.InnerException; innerException != null; innerException = innerException.InnerException)
		{
		}
		return SoapServerException.MakeSoapException(strError);
	}
}
