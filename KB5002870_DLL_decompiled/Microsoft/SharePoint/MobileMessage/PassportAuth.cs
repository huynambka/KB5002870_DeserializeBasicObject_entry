using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

internal abstract class PassportAuth
{
	protected const string s_UserAgentName = "Oms Passport";

	protected const string s_RequestHeaders = "Content-Type: text/xml; charset=utf-8\r\nSOAPAction: \"http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXms\"\r\nContent-Length: {0}\r\n";

	protected const string s_RequestBodys = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><DeliverXms xmlns=\"http://schemas.microsoft.com/office/Outlook/2006/OMS\"><xmsData/></DeliverXms></soap:Body></soap:Envelope>";

	protected const string s_AuthenticationInfo = "Authentication-Info";

	protected const string s_TName = "tname =";

	protected const int s_MaxRedirects = 5;

	protected static string[] s_Accept = new string[2] { "*/*", null };

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = false)]
	internal abstract void GetServiceToken(string userId, string password, string serviceTarget, out string rawCookies, out string redirectedUrl);
}
