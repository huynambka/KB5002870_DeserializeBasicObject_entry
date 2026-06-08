using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class RecordsRepositoryExpirationAction : BaseExpirationAction
{
	private const string strNamespace = "Microsoft.Office.RecordsManagement.RecordsRepository";

	public const string strPolicyId = "Microsoft.Office.RecordsManagement.RecordsRepository.RecordsRepositoryExpirationAction";

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override ExpirationPostActions RunExpirationWithPostActions(SPListItem item, XmlNode parametersData, DateTime expireDate)
	{
		if (item == null)
		{
			return ExpirationPostActions.None;
		}
		return ExpirationPostActions.ExemptFromPolicy | ExpirationPostActions.Audit;
	}
}
