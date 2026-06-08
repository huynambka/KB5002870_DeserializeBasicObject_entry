using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class IdentifierCountMismatchError : MethodError
{
	private string tdIDEntityReferenceName;

	private string tdIDEntityReferenceNamespace;

	protected string TDIDEntityReferenceName => tdIDEntityReferenceName;

	protected string TDIDEntityReferenceNamespace => tdIDEntityReferenceNamespace;

	internal IdentifierCountMismatchError(ActivationErrorRecordStruct errorStruct)
		: base(errorStruct)
	{
		tdIDEntityReferenceName = errorStruct.TDIDEntityReferenceName;
		tdIDEntityReferenceNamespace = errorStruct.TDIDEntityReferenceNamespace;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_IdentifierSetsDifferDuringSwitchActiveEntityOperation"), base.ContainingMethodName, base.ContainingEntityName, base.ContainingEntityVersion.ToString(), base.ContainingEntityNamespace, TDIDEntityReferenceName, TDIDEntityReferenceNamespace);
	}
}
