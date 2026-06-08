using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class DestinationNotFromContainingLobSystemError : MethodError
{
	private string associationName;

	internal DestinationNotFromContainingLobSystemError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
		associationName = errorStruct.AGAssociationReferenceName;
	}

	public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
	{
		if (base.ErrorObject == null)
		{
			Method method = (Method)base.GetObjectInError(catalog);
			foreach (MethodInstance item in new List<MethodInstance>(method.MethodInstances))
			{
				if (item.Name.Equals(associationName))
				{
					base.ErrorObject = item;
					return base.ErrorObject;
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { associationName }));
		}
		return base.ErrorObject;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_DestinationNotFromContainingLobSystem"), associationName, base.ContainingEntityName, base.ContainingEntityVersion.ToString(), base.ContainingEntityNamespace);
	}
}
