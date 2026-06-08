using System;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ReorderQuickLaunch : WebAdminPageBase
{
	protected SPNavigationNodeCollection spNavCollQuickLaunch;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected void Page_Load(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			InitPage();
		}
	}

	protected void InitPage()
	{
		spNavCollQuickLaunch = ((UnsecuredLayoutsPageBase)this).Web.Navigation.QuickLaunch;
	}

	protected void OnSubmit(object sender, EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "MovedItems", (SPRequestParameterSource)1);
		if (value != string.Empty)
		{
			string[] array = value.Split(',', ';');
			int num = array.Length / 3;
			for (int i = 0; i < num * 3; i += 3)
			{
				SPNavigationNode nodeById = ((UnsecuredLayoutsPageBase)this).Web.Navigation.GetNodeById(int.Parse(array[i]));
				if (nodeById != null)
				{
					int num2 = int.Parse(array[i + 1]);
					int num3 = int.Parse(array[i + 2]);
					if (num3 == 0)
					{
						nodeById.Children[num2].MoveToFirst(nodeById.Children);
					}
					else if (num2 < num3)
					{
						nodeById.Children[num2].Move(nodeById.Children, nodeById.Children[num3]);
					}
					else
					{
						nodeById.Children[num2].Move(nodeById.Children, nodeById.Children[num3 - 1]);
					}
				}
			}
		}
		ULS.SendTraceTag(3541074u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "FeatureUsageEvent: MySite Quicklaunch nav reordered.");
		string text = "quiklnch.aspx";
		SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
