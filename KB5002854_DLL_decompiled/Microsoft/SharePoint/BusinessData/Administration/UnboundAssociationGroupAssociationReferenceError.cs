using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UnboundAssociationGroupAssociationReferenceError : AssociationGroupError
{
	private string agAssociationReferenceName;

	private string agAssociationEntityReferenceName;

	private string agAssociationEntityReferenceNamespace;

	protected string AGAssociationReferenceName => agAssociationReferenceName;

	protected string AGAssociationEntityReferenceName => agAssociationEntityReferenceName;

	protected string AGAssociationEntityReferenceNamespace => agAssociationEntityReferenceNamespace;

	internal UnboundAssociationGroupAssociationReferenceError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
		agAssociationReferenceName = errorStruct.AGAssociationReferenceName;
		agAssociationEntityReferenceName = errorStruct.AGAssociationEntityReferenceName;
		agAssociationEntityReferenceNamespace = errorStruct.AGAssociationEntityReferenceNamespace;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_UnboundAssociationGroupAssociationReferencesRemainAfterActivation"), base.ContainingAssociationGroupName, base.ContainingEntityName, base.ContainingEntityVersion.ToString(), base.ContainingEntityNamespace, AGAssociationReferenceName, AGAssociationEntityReferenceName, AGAssociationEntityReferenceNamespace);
	}

	public AssociationGroupAssociationReference GetAssociationGroupAssociationReference(AdministrationMetadataCatalog catalog)
	{
		return new AssociationGroupAssociationReference(AGAssociationReferenceName, new EntityReference(AGAssociationEntityReferenceNamespace, AGAssociationEntityReferenceName, catalog), isReverse: false, 0u, 0u, 0, catalog);
	}
}
