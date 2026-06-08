using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ReorderTopNavigation : WebAdminPageBase
{
	protected Repeater rptrNavNodes;

	protected int m_iCount;

	public int RowOrdinal;

	public int ItemCount => m_iCount;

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
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		SPNavigationNodeCollection topNavigationBar = ((UnsecuredLayoutsPageBase)this).Web.Navigation.TopNavigationBar;
		rptrNavNodes.DataSource = null;
		if (topNavigationBar != null && ((SPBaseCollection)topNavigationBar).Count > 0)
		{
			ArrayList arrayList = new ArrayList();
			foreach (SPNavigationNode item in (SPBaseCollection)topNavigationBar)
			{
				SPNavigationNode val = item;
				arrayList.Add(new Triplet(val.Title, val.ParentId.ToString(), val.Url));
			}
			m_iCount = arrayList.Count;
			rptrNavNodes.DataSource = arrayList;
		}
		rptrNavNodes.DataBind();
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
		string text = "topnav.aspx";
		SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
