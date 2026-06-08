using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02001EFE RID: 7934
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class WebPartPageSoapServerException : SoapServerException
	{
		// Token: 0x06013AB1 RID: 80561 RVA: 0x007A063D File Offset: 0x0079E83D
		protected WebPartPageSoapServerException(XmlNode details)
			: base(details)
		{
		}

		// Token: 0x06013AB2 RID: 80562 RVA: 0x007A0646 File Offset: 0x0079E846
		public new static Exception HandleException(Exception ex)
		{
			return WebPartPageSoapServerException.HandleException(ex, "GenericErrorText");
		}

		// Token: 0x06013AB3 RID: 80563 RVA: 0x007A0654 File Offset: 0x0079E854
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
				ULS.SendTraceTag(1635149433U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SOAP exception: {0}", new object[] { ex });
			}
			string @string = WebPartPageResource.GetString(defaultMessageID);
			for (Exception ex2 = ex.InnerException; ex2 != null; ex2 = ex2.InnerException)
			{
			}
			return SoapServerException.MakeSoapException(@string);
		}
	}
}
