using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class UnboundAssociationGroupAssociationReference : UnboundAssociationReference
{
	private bool isReverse;

	public bool IsReverse => isReverse;

	public UnboundAssociationGroupAssociationReference(string associationName, string associationEntityName, string associationEntityNamespace, bool isReverse)
		: base(associationName, new UnboundEntityReference(associationEntityNamespace, associationEntityName))
	{
		this.isReverse = isReverse;
	}
}
