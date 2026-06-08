using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class TypeDescriptorError : ParameterError
{
	private string containingTypeDescriptorName;

	private uint containingTypeDescriptorId;

	protected string ContainingTypeDescriptorName => containingTypeDescriptorName;

	protected uint ContainingTypeDescriptorId => containingTypeDescriptorId;

	protected TypeDescriptorError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
		containingTypeDescriptorName = errorStruct.ContainingTypeDescriptorName;
		containingTypeDescriptorId = errorStruct.ContainingTypeDescriptorId;
	}

	public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
	{
		if (base.ErrorObject == null)
		{
			base.ErrorObject = TypeDescriptor.GetById(containingTypeDescriptorId, catalog);
		}
		return base.ErrorObject;
	}
}
