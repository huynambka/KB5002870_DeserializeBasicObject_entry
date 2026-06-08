using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IExpirationFormula
{
	DateTime? ComputeExpireDate(SPListItem item, XmlNode parametersData);
}
