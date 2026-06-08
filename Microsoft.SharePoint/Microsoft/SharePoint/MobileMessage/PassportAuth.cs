using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001579 RID: 5497
	internal abstract class PassportAuth
	{
		// Token: 0x0600E0CA RID: 57546
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = false)]
		internal abstract void GetServiceToken(string userId, string password, string serviceTarget, out string rawCookies, out string redirectedUrl);

		// Token: 0x0600E0CC RID: 57548 RVA: 0x0058B760 File Offset: 0x00589960
		// Note: this type is marked as 'beforefieldinit'.
		static PassportAuth()
		{
			string[] array = new string[2];
			array[0] = "*/*";
			PassportAuth.s_Accept = array;
		}

		// Token: 0x04008D62 RID: 36194
		protected const string s_UserAgentName = "Oms Passport";

		// Token: 0x04008D63 RID: 36195
		protected const string s_RequestHeaders = "Content-Type: text/xml; charset=utf-8\r\nSOAPAction: \"http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXms\"\r\nContent-Length: {0}\r\n";

		// Token: 0x04008D64 RID: 36196
		protected const string s_RequestBodys = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><DeliverXms xmlns=\"http://schemas.microsoft.com/office/Outlook/2006/OMS\"><xmsData/></DeliverXms></soap:Body></soap:Envelope>";

		// Token: 0x04008D65 RID: 36197
		protected const string s_AuthenticationInfo = "Authentication-Info";

		// Token: 0x04008D66 RID: 36198
		protected const string s_TName = "tname =";

		// Token: 0x04008D67 RID: 36199
		protected const int s_MaxRedirects = 5;

		// Token: 0x04008D68 RID: 36200
		protected static string[] s_Accept;
	}
}
