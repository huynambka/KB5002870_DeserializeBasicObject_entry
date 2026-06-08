using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class AssociationGroupError : ActivationError
{
	private string containingAssociationGroupName;

	protected string ContainingAssociationGroupName => containingAssociationGroupName;

	internal AssociationGroupError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
		containingAssociationGroupName = errorStruct.ContainingAssociationGroupName;
	}

	public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
	{
		if (base.ErrorObject == null)
		{
			Entity entity = (Entity)base.GetObjectInError(catalog);
			foreach (AssociationGroup item in new List<AssociationGroup>(entity.AssociationGroups))
			{
				if (item.Name.Equals(containingAssociationGroupName))
				{
					base.ErrorObject = item;
					return base.ErrorObject;
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { containingAssociationGroupName }));
		}
		return base.ErrorObject;
	}
}
