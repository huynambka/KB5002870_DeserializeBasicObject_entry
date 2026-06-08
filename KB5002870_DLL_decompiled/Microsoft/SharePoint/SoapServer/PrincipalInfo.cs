using System.Xml.Serialization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public struct PrincipalInfo
{
	public string AccountName;

	public int UserInfoID;

	public string DisplayName;

	public string Email;

	public string Department;

	public string Title;

	public bool IsResolved;

	public PrincipalInfo[] MoreMatches;

	public SPPrincipalType PrincipalType;
}
