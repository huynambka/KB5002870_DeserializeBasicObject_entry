using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UnboundAssociationReferenceError : TypeDescriptorError
{
	private string tDAssociationReferenceName;

	private string tDAssociationEntityReferenceName;

	private string tDAssociationEntityReferenceNamespace;

	protected string TDAssociationReferenceName => tDAssociationReferenceName;

	protected string TDAssociationEntityReferenceName => tDAssociationEntityReferenceName;

	protected string TDAssociationEntityReferenceNamespace => tDAssociationEntityReferenceNamespace;

	internal UnboundAssociationReferenceError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
		tDAssociationReferenceName = errorStruct.TDAssociationReferenceName;
		tDAssociationEntityReferenceName = errorStruct.TDAssociationEntityReferenceName;
		tDAssociationEntityReferenceNamespace = errorStruct.TDAssociationEntityReferenceNamespace;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_UnboundAssociationReferencesRemainAfterActivation"), base.ContainingTypeDescriptorName, base.ContainingParameterName, base.ContainingMethodName, base.ContainingEntityName, base.ContainingEntityVersion.ToString(), base.ContainingEntityNamespace, TDAssociationReferenceName, TDAssociationEntityReferenceName, TDAssociationEntityReferenceNamespace);
	}

	public AssociationReference GetAssociationReference(AdministrationMetadataCatalog catalog)
	{
		return new AssociationReference(TDAssociationReferenceName, new EntityReference(TDAssociationEntityReferenceNamespace, TDAssociationEntityReferenceName, catalog), catalog);
	}
}
