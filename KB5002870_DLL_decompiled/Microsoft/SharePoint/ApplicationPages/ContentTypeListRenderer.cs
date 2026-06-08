using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class ContentTypeListRenderer : Control
{
	public SPWeb Web;

	public new SPSite Site;

	public DropDownList GroupFilter;

	private ArrayList m_list;

	private ArrayList GetWebContentTypes()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ArrayList arrayList = new ArrayList();
		foreach (SPContentType item in (SPBaseCollection)Web.AvailableContentTypes)
		{
			SPContentType val = item;
			if (!ContentTypePageUtil.IsInHiddenGroup(val))
			{
				arrayList.Add(val);
			}
		}
		return arrayList;
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		m_list = new ArrayList();
		if (Page.IsPostBack)
		{
			string selectedValue = GroupFilter.SelectedValue;
			if (!(selectedValue == SPResource.GetString(Web.UICulture, "AllContentTypesGroup", new object[0])))
			{
				m_list = new ArrayList();
				{
					foreach (SPContentType item in (SPBaseCollection)Web.AvailableContentTypes)
					{
						SPContentType val = item;
						if (val.Group == selectedValue)
						{
							m_list.Add(val);
						}
					}
					return;
				}
			}
			m_list = GetWebContentTypes();
		}
		else
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AllContentTypesGroup", new object[0]);
			m_list = GetWebContentTypes();
			ContentTypePageUtil.FetchContentTypeGroups(m_list, GroupFilter, text, text);
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected O, but got Unknown
		m_list.Sort(new ContentTypeGroupNameComparer());
		SPWebCollection val = null;
		if (!Web.IsRootWeb)
		{
			val = Site.AllWebs;
		}
		string text = "";
		SPContentTypeCollection availableContentTypes = Web.AvailableContentTypes;
		Dictionary<string, SPWeb> dictionary = new Dictionary<string, SPWeb>();
		for (int i = 0; i < m_list.Count; i++)
		{
			SPContentType val2 = (SPContentType)m_list[i];
			if (i == 0 || ((SPContentType)m_list[i - 1]).Group != val2.Group)
			{
				output.Write("<tr>\r\n                                <td colspan='3' class='ms-vb2' style='padding-top:3px; padding-left:4px;'><b><h3 class='ms-standardheader'>");
				SPHttpUtility.HtmlEncode(val2.Group, (TextWriter)output);
				output.Write("</h3></b></td></tr>");
				text = string.Empty;
			}
			text = ((text == "") ? "ms-alternating" : "");
			output.Write("<tr class=\"");
			output.Write(text);
			output.Write("\"><td class='ms-vb2'>&#160;&#160;&#160;");
			if (string.Compare(val2.Scope, Web.ServerRelativeUrl, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				output.Write("<a id='LinkEditType");
				output.Write(((object)val2.Id/*cast due to .constrained prefix*/).ToString());
				output.Write("' href=\"javascript:GoToPage('");
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(val2.Scope, false), (TextWriter)output);
				if (!val2.Scope.EndsWith("/"))
				{
					output.Write("/");
				}
				output.Write(SPUtility.ContextLayoutsFolder + "/ManageContentType.aspx?ctype=");
				output.Write(((object)val2.Id/*cast due to .constrained prefix*/).ToString());
				output.Write("');\" title=\"");
				SPHttpUtility.HtmlEncode(val2.Description, (TextWriter)output);
				output.Write("\">");
				SPHttpUtility.HtmlEncode(val2.Name, (TextWriter)output);
				output.Write("</a>");
			}
			else
			{
				SPHttpUtility.HtmlEncode(val2.Name, (TextWriter)output);
			}
			output.Write("</td><td class='ms-vb2'>");
			SPContentType parent = GetParent(availableContentTypes, val2.Id);
			if (parent != null)
			{
				SPHttpUtility.HtmlEncode(parent.Name, (TextWriter)output);
			}
			else
			{
				output.Write("&#160;");
			}
			output.Write("</td><td class='ms-vb2'>");
			if (string.Compare(val2.Scope, Web.ServerRelativeUrl, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				SPHttpUtility.HtmlEncode(Web.Title, (TextWriter)output);
			}
			else
			{
				SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					SPWeb val4 = null;
					if (dictionary.ContainsKey(val2.Scope))
					{
						val4 = dictionary[val2.Scope];
					}
					else
					{
						val4 = val[val2.Scope];
						dictionary.Add(val2.Scope, val4);
					}
					string title = val4.Title;
					output.Write("<a href=\"");
					SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(val2.Scope, false), (TextWriter)output);
					if (!val2.Scope.EndsWith("/"))
					{
						output.Write("/");
					}
					output.Write(SPUtility.ContextLayoutsFolder + "/mngctype.aspx\">");
					SPHttpUtility.HtmlEncode(title, (TextWriter)output);
					output.Write("</a>");
				}
				catch (UnauthorizedAccessException)
				{
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			output.Write("</td></tr>");
		}
		SQM.AddToAvgDp((SQMDP)4765, (uint)m_list.Count);
		SQM.SetDpIfMax((SQMDP)4764, (uint)m_list.Count);
	}

	private static SPContentType GetParent(SPContentTypeCollection cts, SPContentTypeId contentTypeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId parent = ((SPContentTypeId)(ref contentTypeId)).Parent;
		SPContentType val = null;
		while (((SPContentTypeId)(ref parent)).Length > 0)
		{
			SPContentType val2 = cts[parent];
			if (val2 != null)
			{
				val = val2;
				break;
			}
			parent = ((SPContentTypeId)(ref parent)).Parent;
		}
		if (val == null)
		{
			val = cts[SPBuiltInContentTypeId.System];
		}
		return val;
	}
}
