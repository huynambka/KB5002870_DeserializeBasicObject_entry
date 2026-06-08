using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ReorderPage : LayoutsPageBase
{
	protected const string strListDTM = "ListDTM";

	protected const string strItem = "Item";

	protected const string strItemOrder = "ItemOrder";

	protected const string strTableName = "ItemTable";

	protected const string strRetUrl = "Source";

	protected const string strPageFirstRow = "PageFirstRow";

	protected const string strPOrder = "p_Order";

	protected Label LabelReorderMessage;

	protected Button BtnSave;

	protected SPWeb m_web;

	protected SPList m_list;

	protected SPListItemCollection m_listItems;

	protected int m_pageFirstRow = 1;

	protected int m_rowLimit = 100;

	protected string m_nextPageLink;

	protected string m_sourceUrl;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 4);

	protected override void OnLoad(EventArgs e)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List");
		m_sourceUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		try
		{
			if (!SPUtility.RedirectValidate(m_sourceUrl, m_web))
			{
				m_sourceUrl = null;
			}
		}
		catch
		{
			m_sourceUrl = null;
		}
		if (!value.HasValue)
		{
			throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "List" }));
		}
		m_list = m_web.Lists[value.Value];
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_list;
		if (m_list.EnableModeration)
		{
			throw new SPException(SPResource.GetString("ModeratedListOrderError", new object[0]));
		}
		if ((m_list.ReadSecurity != 1 || m_list.WriteSecurity != 1) && !m_list.DoesUserHavePermissionsForUI((SPBasePermissions)2048))
		{
			throw new SPException(SPResource.GetString("NoPermissions", new object[0]));
		}
		int? value2 = SPRequestParameterUtility.GetValue<int?>(((Page)this).Request, "PageFirstRow");
		if (value2.HasValue)
		{
			m_pageFirstRow = value2.Value;
		}
		SPQuery val = new SPQuery();
		if (SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "Paged", "TRUE", StringComparison.Ordinal))
		{
			string query = "Paged=TRUE";
			string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "p_Order");
			if (value3 != null)
			{
				AppendQueryParam(ref query, "p_Order", value3, isFirstParam: false);
			}
			val.ListItemCollectionPosition = new SPListItemCollectionPosition(query);
			m_rowLimit++;
		}
		val.RowLimit = (uint)m_rowLimit;
		val.Query = "<OrderBy><FieldRef Name=\"Order\" /></OrderBy>";
		string value4 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		if (!string.IsNullOrEmpty(value4))
		{
			string urlKeyValue = SPUtility.GetUrlKeyValue(value4, "RootFolder");
			if (!string.IsNullOrEmpty(urlKeyValue))
			{
				if (!SPKillSwitch.IsActivated(new Guid("E9848601-224A-4DDA-B28F-9E6354580796"), "09/05/2016", "Use SPResourcePath KillSwitch"))
				{
					val.Folder = m_web.GetFolder(SPResourcePath.FromDecodedUrl(urlKeyValue));
				}
				else
				{
					val.Folder = m_web.GetFolder(urlKeyValue);
				}
			}
		}
		m_listItems = m_list.GetItems(val);
		if (!((Page)this).IsPostBack)
		{
			RenderNonPostBack();
		}
	}

	private void RenderNonPostBack()
	{
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "ListDTM", m_list.LastItemModifiedDate.ToString());
		if (m_listItems.ListItemCollectionPosition != null)
		{
			int num = m_pageFirstRow + m_rowLimit - 1;
			SPListItem val = m_listItems[((SPBaseCollection)m_listItems).Count - 2];
			string text = ((SPItem)val)["Order"].ToString();
			m_nextPageLink = SPUtility.GetWebLayoutsFolder(m_web) + "reorder.aspx";
			AppendQueryParam(ref m_nextPageLink, "List", m_list.ID.ToString("B").ToUpper(), isFirstParam: true);
			AppendQueryParam(ref m_nextPageLink, "Paged", "TRUE", isFirstParam: false);
			AppendQueryParam(ref m_nextPageLink, "PageFirstRow", num.ToString(), isFirstParam: false);
			AppendQueryParam(ref m_nextPageLink, "p_Order", text.ToString(), isFirstParam: false);
			if (m_sourceUrl != null)
			{
				AppendQueryParam(ref m_nextPageLink, "Source", SPHttpUtility.UrlKeyValueEncode(m_sourceUrl), isFirstParam: false);
			}
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ListDTM", (SPRequestParameterSource)1);
		if (string.Equals(m_list.LastItemModifiedDate.ToString(), value))
		{
			int num = m_pageFirstRow - 1;
			int[] array = new int[((SPBaseCollection)m_listItems).Count];
			for (int i = 0; i < ((SPBaseCollection)m_listItems).Count; i++)
			{
				array[i] = num + SPRequestParameterUtility.GetValue<short>(((Control)(object)this).Page.Request, "ItemOrder" + i, (SPRequestParameterSource)1);
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "MovedItems", (SPRequestParameterSource)1);
			if (value2 != string.Empty)
			{
				string[] array2 = value2.Split(',');
				bool[] array3 = new bool[array2.Length];
				for (int j = 0; j < array3.Length; j++)
				{
					array3[j] = array2[j] == "1";
				}
				m_listItems.ReorderItems(array3, array, num);
			}
			if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				((LayoutsPageBase)this).SendResponseForPopUI();
			}
			else
			{
				SPUtility.Redirect(m_list.DefaultViewUrl, (SPRedirectFlags)17, ((Control)(object)this).Context);
			}
		}
		else
		{
			string text = "<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td>";
			text = text + "<IMG src=\"/" + SPUtility.ContextLayoutsFolder + "/images/warn_lg.gif\"></td><td>&nbsp;</td>";
			text += "<TD class=\"ms-error\" id=ErrorMessage>";
			string text2 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("ReorderStaleData", new object[1] { "\n" }));
			string text3 = "</TD></tr></table>";
			LabelReorderMessage.Text = text + text2 + text3;
			RenderNonPostBack();
		}
	}

	private static void AppendQueryParam(ref string query, string key, string val, bool isFirstParam)
	{
		if (isFirstParam)
		{
			query += "?";
		}
		else
		{
			query += "&";
		}
		query = query + key + "=" + val;
	}
}
