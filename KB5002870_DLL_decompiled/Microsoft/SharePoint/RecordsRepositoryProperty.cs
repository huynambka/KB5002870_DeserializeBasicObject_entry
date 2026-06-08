using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/")]
public sealed class RecordsRepositoryProperty
{
	public string Name;

	public string DisplayName;

	public string Value;

	public string Type;

	public string Other;
}
