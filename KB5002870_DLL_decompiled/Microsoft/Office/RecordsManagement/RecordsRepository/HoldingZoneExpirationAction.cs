using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[Obsolete("This retention action is no longer supported.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HoldingZoneExpirationAction : IExpirationAction
{
	private const string strNamespace = "Microsoft.Office.RecordsManagement.RecordsRepository";

	public const string strPolicyId = "Microsoft.Office.RecordsManagement.RecordsRepository.HoldingZoneExpirationAction";

	public void OnExpiration(SPListItem item, XmlNode parametersData, DateTime expiredDate)
	{
		throw new NotImplementedException();
	}
}
