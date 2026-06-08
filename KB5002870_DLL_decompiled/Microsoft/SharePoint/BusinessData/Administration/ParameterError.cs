using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class ParameterError : MethodError
{
	private string containingParameterName;

	protected string ContainingParameterName => containingParameterName;

	internal ParameterError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
		containingParameterName = errorStruct.ContainingParameterName;
	}

	public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
	{
		if (base.ErrorObject == null)
		{
			Method method = (Method)base.GetObjectInError(catalog);
			foreach (Parameter item in new List<Parameter>(method.Parameters))
			{
				if (item.Name.Equals(containingParameterName))
				{
					base.ErrorObject = item;
					return base.ErrorObject;
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { containingParameterName }));
		}
		return base.ErrorObject;
	}
}
