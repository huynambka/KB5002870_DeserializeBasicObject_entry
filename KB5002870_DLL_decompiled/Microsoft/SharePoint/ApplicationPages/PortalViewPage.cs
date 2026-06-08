using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PortalViewPage : LayoutsPageBase
{
	private CultureInfo culinfo;

	private CompareInfo cmpinfo;

	protected HtmlGenericControl DivView;

	protected string toolbar = "ms-toolbar";

	protected string tableBegin = "<TABLE";

	protected string openATag = "<a";

	protected string closeATag = "</a>";

	protected string endtable = "</TABLE>";

	protected int iStart;

	protected bool fIncludeNewItem;

	protected string listUrl = "";

	protected string relListUrl = "";

	protected string newitem = "javascript:NewItem('";

	protected string idparam = "?ID=";

	protected string spsparam = "PortalTemplate=1&";

	protected string spsfirstparam = "?PortalTemplate=1";

	protected string ctxinfo = "ContextInfo();";

	protected string spsctxinfo = "ctx.isPortalTemplate=true;";

	protected string nbsp = "&nbsp;";

	protected string listUrlQueryName = "ListUrl";

	protected string includeNewItemQueryName = "IncludeNewItem";

	protected string sortFieldQueryName = "SortField";

	protected string pagedQueryName = "Paged";

	protected string sourceQueryName = "Source";

	private SPWeb web;

	private SPView view;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		HtcMenuClientFiles.RegisterScript((Page)(object)this, ((Control)(object)this).Context);
		web = SPControl.GetContextWeb(((Control)(object)this).Context);
		string originalString = SPAlternateUrl.ContextUri.OriginalString;
		int num = originalString.IndexOf(listUrlQueryName);
		int num2 = originalString.IndexOf(includeNewItemQueryName);
		int num3 = originalString.IndexOf(sortFieldQueryName);
		int num4 = originalString.IndexOf(pagedQueryName);
		if (num2 > 0)
		{
			fIncludeNewItem = SPRequestParameterUtility.GetValue<bool?>(((Control)(object)this).Context.Request, includeNewItemQueryName).Value;
		}
		if (num3 > 0 || num4 > 0)
		{
			SPControl.SetQueryStringParameters(((Control)(object)this).Context, web);
		}
		string text = null;
		if (num > 0)
		{
			listUrl = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, listUrlQueryName).ToString();
			text = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, sourceQueryName);
			view = web.GetViewFromUrl(listUrl);
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)view.ParentList;
			string text2 = view.RenderAsHtml(true, fIncludeNewItem, text);
			culinfo = CultureInfo.CurrentCulture;
			cmpinfo = CompareInfo.GetCompareInfo(culinfo.Name);
			bool flag = true;
			int startIndex = 0;
			while (flag)
			{
				int num5 = cmpinfo.IndexOf(text2, ctxinfo, startIndex, CompareOptions.IgnoreCase);
				if (num5 > 0)
				{
					num5 += ctxinfo.Length + 1;
					text2 = text2.Insert(num5, spsctxinfo);
					startIndex = num5;
				}
				else
				{
					flag = false;
				}
			}
			bool flag2 = true;
			startIndex = 0;
			while (flag2)
			{
				int num6 = cmpinfo.IndexOf(text2, idparam, startIndex, CompareOptions.IgnoreCase);
				if (num6 > 0)
				{
					num6++;
					text2 = text2.Insert(num6, spsparam);
					startIndex = num6;
				}
				else
				{
					flag2 = false;
				}
			}
			int num7 = cmpinfo.IndexOf(text2, toolbar, iStart, CompareOptions.IgnoreCase);
			if (num7 > 0)
			{
				string text3 = "";
				if (fIncludeNewItem)
				{
					text3 = "<TR><td colspan=\"5\" class=\"ms-sectionline\"></td></TR><TR><TABLE><TR><TD>";
					int num8 = cmpinfo.IndexOf(text2, openATag, iStart, CompareOptions.IgnoreCase);
					int num9 = cmpinfo.IndexOf(text2, closeATag, num8, CompareOptions.IgnoreCase);
					num9 += closeATag.Length;
					text3 = text3 + text2.Substring(num8, num9 - num8) + "</TD><TD>";
					num8 = cmpinfo.IndexOf(text2, openATag, num9, CompareOptions.IgnoreCase);
					num9 = cmpinfo.IndexOf(text2, closeATag, num8, CompareOptions.IgnoreCase);
					num9 += closeATag.Length;
					text3 = text3 + text2.Substring(num8, num9 - num8) + "</TD></TR></TABLE></TR>";
					bool flag3 = true;
					startIndex = 0;
					while (flag3)
					{
						int num10 = cmpinfo.IndexOf(text3, newitem, startIndex, CompareOptions.IgnoreCase);
						if (num10 > 0)
						{
							num10 += newitem.Length + 1;
							int num11 = text3.IndexOf("'", num10);
							if (num11 > 0)
							{
								text3 = text3.Insert(num11, spsfirstparam);
							}
							startIndex = num11;
						}
						else
						{
							flag3 = false;
						}
					}
				}
				int num12 = cmpinfo.LastIndexOf(text2, tableBegin, num7, CompareOptions.IgnoreCase);
				if (num12 > 0)
				{
					int num13 = text2.IndexOf(nbsp, num12);
					if (num13 > 0)
					{
						int num14 = cmpinfo.IndexOf(text2, endtable, num13, CompareOptions.IgnoreCase);
						num14 += endtable.Length;
						text2 = text2.Remove(num12, num14 - num12);
					}
				}
				int num15 = cmpinfo.LastIndexOf(text2, endtable, CompareOptions.IgnoreCase);
				if (num15 > 0)
				{
					text2 = text2.Insert(num15, text3);
				}
			}
			DivView.InnerHtml = text2;
			return;
		}
		throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { listUrlQueryName }));
	}
}
