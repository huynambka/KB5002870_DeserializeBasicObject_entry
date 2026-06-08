using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class FieldListRenderer : Control
{
	public SPWeb Web;

	public DropDownList GroupFilter;

	private string Filter;

	private string m_allColumnsGroup;

	private ArrayList list;

	private string AllColumnsGroup
	{
		get
		{
			if (m_allColumnsGroup == null)
			{
				m_allColumnsGroup = SPResource.GetString(Web.UICulture, "AllColumnsGroup", new object[0]);
			}
			return m_allColumnsGroup;
		}
	}

	protected new SPSite Site => Web.Site;

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		list = new ArrayList();
		if (!Page.IsPostBack)
		{
			Filter = AllColumnsGroup;
		}
		else
		{
			Filter = GroupFilter.SelectedValue;
		}
		SPIgnoreCustomFieldTypeErrorsInScope val = new SPIgnoreCustomFieldTypeErrorsInScope(Web.AvailableFields);
		try
		{
			foreach (SPField item in (SPBaseCollection)Web.AvailableFields)
			{
				SPField val2 = item;
				if (ContentTypePageUtil.CanBeAdded(val2))
				{
					list.Add(val2);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!Page.IsPostBack)
		{
			ContentTypePageUtil.FetchFieldGroups(list, GroupFilter, AllColumnsGroup, AllColumnsGroup);
			Filter = SPRequestParameterUtility.GetValue<string>(Context.Request, "Filter");
			if (GroupFilter.SelectedItem != null)
			{
				GroupFilter.SelectedItem.Selected = false;
			}
			ListItem listItem = GroupFilter.Items.FindByValue(Filter);
			if (listItem != null)
			{
				listItem.Selected = true;
				return;
			}
			GroupFilter.Items[0].Selected = true;
			Filter = AllColumnsGroup;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		SPWebCollection val = null;
		if (!Web.IsRootWeb)
		{
			val = Site.AllWebs;
		}
		string text = Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(Web) + "/mngfield.aspx?Filter=") + SPHttpUtility.UrlKeyValueEncode(Filter);
		list.Sort(new FieldGroupNameComparer());
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = true;
		for (int i = 0; i < list.Count; i++)
		{
			SPField val2 = (SPField)list[i];
			if (val2.Group != Filter && Filter != AllColumnsGroup)
			{
				continue;
			}
			if (flag || ((SPField)list[i - 1]).Group != val2.Group)
			{
				output.Write("<tr><td colspan='3' class='ms-vb2'><b>");
				SPHttpUtility.HtmlEncode(val2.Group, (TextWriter)output);
				output.Write("</b></td></tr>");
				flag = false;
			}
			output.Write("<tr><td class='ms-vb2'>&#160;&#160;&#160;");
			if (string.Compare(val2.Scope, Web.ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				output.Write("<a id='LinkEditField");
				output.Write(val2.Id);
				output.Write("' href=\"");
				SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(val2.Scope, true), (TextWriter)output);
				if (!val2.Scope.EndsWith("/"))
				{
					output.Write("/");
				}
				output.Write(SPUtility.GetLayoutsFolder(Web));
				if (UsingNewEditPage(val2))
				{
					output.Write("/FldEditEx.aspx?");
				}
				else
				{
					output.Write("/fldedit.aspx?");
				}
				if (val2.InternalName.Length < 200)
				{
					output.Write("field=");
					SPHttpUtility.UrlKeyValueEncode(val2.InternalName, (TextWriter)output);
				}
				else
				{
					output.Write("fieldid=");
					SPHttpUtility.UrlKeyValueEncode(val2.Id.ToString(), (TextWriter)output);
				}
				output.Write("&amp;Source=");
				SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncode(text, true), (TextWriter)output);
				output.Write("\" title=\"");
				if (!string.IsNullOrEmpty(val2.Description))
				{
					SPHttpUtility.HtmlEncode(val2.Description, (TextWriter)output);
				}
				else
				{
					SPHttpUtility.HtmlEncode(val2.Title, (TextWriter)output);
				}
				output.Write("\">");
				SPHttpUtility.HtmlEncode(val2.Title, (TextWriter)output);
				output.Write("</a>");
			}
			else
			{
				SPHttpUtility.HtmlEncode(val2.Title, (TextWriter)output);
			}
			output.Write("</td><td class='ms-vb2'>");
			string text2;
			try
			{
				text2 = val2.TypeDisplayName;
			}
			catch (ArgumentException)
			{
				text2 = val2.TypeAsString;
			}
			SPHttpUtility.HtmlEncode(text2, (TextWriter)output);
			output.Write("</td><td colspan='2' class='ms-vb2'>");
			if (string.Compare(val2.Scope, Web.ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				SPHttpUtility.HtmlEncode(Web.Title, (TextWriter)output);
			}
			else
			{
				SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					string text3;
					if (dictionary.ContainsKey(val2.Scope))
					{
						text3 = dictionary[val2.Scope];
					}
					else
					{
						text3 = val[val2.Scope].Title;
						dictionary.Add(val2.Scope, text3);
					}
					output.Write("<a href=\"");
					SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(val2.Scope, false), (TextWriter)output);
					if (!val2.Scope.EndsWith("/"))
					{
						output.Write("/");
					}
					output.Write(SPUtility.GetLayoutsFolder(Web) + "/mngfield.aspx\">");
					SPHttpUtility.HtmlEncode(text3, (TextWriter)output);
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
		SQM.AddToAvgDp((SQMDP)4767, (uint)list.Count);
		SQM.SetDpIfMax((SQMDP)4766, (uint)list.Count);
	}

	private bool UsingNewEditPage(SPField field)
	{
		if (!Enum.IsDefined(typeof(SPFieldType), field.TypeAsString))
		{
			return true;
		}
		try
		{
			if (!string.IsNullOrEmpty(field.FieldTypeDefinition.FieldEditorUserControl))
			{
				return true;
			}
		}
		catch (ArgumentException)
		{
		}
		return false;
	}
}
