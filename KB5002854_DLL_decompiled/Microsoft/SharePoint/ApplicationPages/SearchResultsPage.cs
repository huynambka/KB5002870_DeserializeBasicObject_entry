using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SearchResultsPage : UnsecuredLayoutsPageBase
{
	protected DropDownList SearchScope;

	protected TextBox SearchString;

	protected ImageButton ImgGoSearch;

	protected ClusteredHyperlink CHLGoSearch;

	protected override bool AllowAnonymousAccess => true;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreInit(e);
		((Page)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		bool flag = false;
		string text = null;
		string text2 = null;
		text2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "k");
		string text3 = "searchresults.aspx";
		if (string.IsNullOrEmpty(text2))
		{
			text2 = ((Page)this).Request.Params.Get("SearchString");
			if (!string.IsNullOrEmpty(text2))
			{
				flag = true;
			}
		}
		text = SPRequestParameterUtility.TryGetValueCheckType<Guid>(((Page)this).Request, "u");
		if (text != null)
		{
			Guid guid = new Guid(text);
			SPList val = contextWeb.Lists[guid];
			if (val != null)
			{
				text = SPHttpUtility.HtmlEncode(contextWeb.Site.MakeFullUrl(val.RootFolderUrl));
				SearchScope.Items.Add(new ListItem(SPResource.GetString("SearchThisList", new object[0]), text));
				flag = true;
			}
		}
		if (flag)
		{
			StringBuilder stringBuilder = new StringBuilder(text3);
			if (!string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(text))
			{
				stringBuilder.Append("?k=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2));
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("&u=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
				}
			}
			SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)5, ((Control)(object)this).Context);
			return;
		}
		if (SearchScope.Items.Count == 0)
		{
			string url = contextWeb.Url;
			if (text == null)
			{
				text = url;
			}
			else if (string.Compare(url, text, ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				SearchScope.Items.Add(new ListItem(SPResource.GetString("SearchThisList", new object[0]), text));
			}
			SearchScope.Items.Add(new ListItem(SPResource.GetString("SearchThisSite", new object[0]), url));
			SearchScope.SelectedIndex = 0;
		}
		if (string.IsNullOrEmpty(SearchString.Text) && text2 != null)
		{
			SearchString.Text = text2;
		}
		string text4 = "\r\n            function GoSearch()\r\n            {\r\n                var searchStr = document.getElementById('" + SearchString.ClientID.ToString() + "').value;\r\n \r\n                var dropdown = document.getElementById('" + SearchScope.ClientID.ToString() + "');\r\n\r\n                var scopeStr = dropdown.options[dropdown.selectedIndex].value;\r\n\r\n                if('' != searchStr)\r\n                {\r\n                    var url = '" + text3 + "?k=' + escapeProperly(searchStr) + '&u=' + escapeProperly(scopeStr);\r\n                    var frm = document.forms[0];\r\n                    frm.action = url;\r\n                    frm.submit();\r\n                }\r\n            }\r\n";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__WSS_SEARCH_ONCLICK__", text4);
	}
}
