using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AssociationGroupMoreThanOneAssociatorOrDisassociatorError : AssociationGroupError
{
	internal AssociationGroupMoreThanOneAssociatorOrDisassociatorError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationGroupMoreThanOneAssociatorOrDisassociator"), base.ContainingAssociationGroupName, base.ContainingEntityName, base.ContainingEntityVersion.ToString(), base.ContainingEntityNamespace);
	}
}
