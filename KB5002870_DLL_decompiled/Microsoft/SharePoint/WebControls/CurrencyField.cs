using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CurrencyField : BaseNumberField
{
	protected override string DefaultTemplateName => "CurrencyField";

	protected override double ParseValue()
	{
		return double.Parse(Text, NumberStyles.Currency, Thread.CurrentThread.CurrentCulture);
	}
}
