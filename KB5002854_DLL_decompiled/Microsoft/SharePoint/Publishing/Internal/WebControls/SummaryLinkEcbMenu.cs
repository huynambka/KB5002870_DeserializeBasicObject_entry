using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class SummaryLinkEcbMenu : Menu
{
	private SummaryLinkWebPart owningControl;

	protected SummaryLinkWebPart OwningControl
	{
		get
		{
			Control control = (Control)(object)this;
			while (control.NamingContainer != null)
			{
				if (control is SummaryLinkWebPart summaryLinkWebPart)
				{
					owningControl = summaryLinkWebPart;
					break;
				}
				control = control.NamingContainer;
			}
			if (owningControl == null)
			{
				throw new SummaryLinkWebPartException(Resources.GetString("ErrorEcbMenuNeedsSummaryLinkWebPart"));
			}
			return owningControl;
		}
	}
}
