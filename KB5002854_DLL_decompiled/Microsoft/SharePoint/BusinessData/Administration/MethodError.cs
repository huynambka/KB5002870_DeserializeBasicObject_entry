using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class MethodError : ActivationError
{
	private string containingMethodName;

	protected string ContainingMethodName => containingMethodName;

	internal MethodError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
		containingMethodName = errorStruct.ContainingMethodName;
	}

	public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
	{
		if (base.ErrorObject == null)
		{
			Entity entity = (Entity)base.GetObjectInError(catalog);
			foreach (Method item in new List<Method>(entity.Methods))
			{
				if (item.Name.Equals(containingMethodName))
				{
					base.ErrorObject = item;
					return base.ErrorObject;
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { containingMethodName }));
		}
		return base.ErrorObject;
	}
}
