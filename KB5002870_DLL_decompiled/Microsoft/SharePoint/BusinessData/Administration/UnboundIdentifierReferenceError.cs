using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UnboundIdentifierReferenceError : TypeDescriptorError
{
	private string tDIDReferenceName;

	private string tDIDTypeName;

	private string tDIDEntityReferenceName;

	private string tDIDEntityReferenceNamespace;

	protected string TDIDReferenceName => tDIDReferenceName;

	protected string TDIDTypeName => tDIDTypeName;

	protected string TDIDEntityReferenceName => tDIDEntityReferenceName;

	protected string TDIDEntityReferenceNamespace => tDIDEntityReferenceNamespace;

	internal UnboundIdentifierReferenceError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
		tDIDReferenceName = errorStruct.TDIDReferenceName;
		tDIDTypeName = errorStruct.TDIDReferenceTypeName;
		tDIDEntityReferenceName = errorStruct.TDIDEntityReferenceName;
		tDIDEntityReferenceNamespace = errorStruct.TDIDEntityReferenceNamespace;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_UnboundIdentifierReferencesRemainAfterActivation"), base.ContainingTypeDescriptorName, base.ContainingParameterName, base.ContainingMethodName, base.ContainingEntityName, base.ContainingEntityVersion.ToString(), base.ContainingEntityNamespace, TDIDReferenceName, TDIDTypeName, TDIDEntityReferenceName, TDIDEntityReferenceNamespace);
	}

	public IdentifierReference GetIdentifierReference(AdministrationMetadataCatalog catalog)
	{
		return new IdentifierReference(TDIDReferenceName, new EntityReference(TDIDEntityReferenceNamespace, TDIDEntityReferenceName, catalog), catalog);
	}
}
