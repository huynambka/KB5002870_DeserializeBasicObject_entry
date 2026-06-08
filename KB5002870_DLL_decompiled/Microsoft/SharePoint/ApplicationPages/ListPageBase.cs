using System;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListPageBase : LayoutsPageBase
{
	private SPList m_List;

	protected SPList List
	{
		get
		{
			if (m_List == null)
			{
				m_List = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List", (SPRequestParameterSource)2).Value, true);
			}
			return m_List;
		}
	}

	protected string ListEditPageLayoutsRelativeUrl => "listedit.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(List.ID);

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		ThrowIfNoListQueryString();
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)List;
	}

	public static void ThrowIfNoListQueryString()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "List", (SPRequestParameterSource)2);
		if (value == null)
		{
			throw new SPException(SPResource.GetString("InvalidQueryString", new object[1] { "List" }));
		}
	}

	public static string RenderListDescription(SPWeb spWeb, SPList spList)
	{
		if (spList.Description == string.Empty)
		{
			return string.Empty;
		}
		return SPUtility.AutoHyperLinking(spWeb, spList.Description);
	}
}
