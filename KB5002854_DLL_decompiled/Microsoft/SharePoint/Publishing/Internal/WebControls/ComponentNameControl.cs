using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ComponentNameControl : Control
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		Label label = new Label();
		label.ID = "ComponentNameControlLabel";
		label.Text = ((SnippetMasterPage)Page.Master).ComponentObject.Name;
		label.Font.Bold = true;
		Controls.Add(label);
		base.CreateChildControls();
	}
}
