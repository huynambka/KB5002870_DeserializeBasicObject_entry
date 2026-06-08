using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPMemberScopeRule
{
	public HashSet<string> SecurityGroupIds { get; set; }

	public string AdministratorUnitId { get; set; }

	public bool HideLocalPartnerAccounts { get; set; }
}
