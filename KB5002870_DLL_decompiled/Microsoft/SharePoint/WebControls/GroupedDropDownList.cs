using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class GroupedDropDownList : Control, IPostBackDataHandler
{
	private string m_groupControlId;

	private string m_candidateControlId;

	private string m_descriptionControlId;

	private IComparer<PickerItem> m_comparer = new ChoiceComparer();

	private List<PickerItem> m_choices;

	private int m_order;

	private string m_data;

	private string m_current;

	public string GroupControlId
	{
		get
		{
			return m_groupControlId;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_groupControlId = value;
		}
	}

	public string CandidateControlId
	{
		get
		{
			return m_candidateControlId;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_candidateControlId = value;
		}
	}

	public string DescriptionControlId
	{
		get
		{
			return m_descriptionControlId;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_descriptionControlId = value;
		}
	}

	public IComparer<PickerItem> Comparer
	{
		get
		{
			return m_comparer;
		}
		set
		{
			if (m_comparer == null)
			{
				throw new ArgumentNullException();
			}
			m_comparer = value;
		}
	}

	public string Value
	{
		get
		{
			return m_current;
		}
		set
		{
			m_current = value;
		}
	}

	public string ScriptVariable => ClientID + "_m";

	public void AddChoice(string id, string name, string description, string group)
	{
		AddItem(id, name, description, group);
	}

	public void AddItem(string id, string name, string description, string group)
	{
		if (description == null)
		{
			description = string.Empty;
		}
		AddItemHtml(id, name, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(description), group);
	}

	public void AddItemHtml(string id, string name, string descriptionHtml, string group)
	{
		if (id == null)
		{
			throw new ArgumentNullException("id");
		}
		if (id.Length == 0)
		{
			throw new ArgumentOutOfRangeException("id");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (name.Length == 0)
		{
			throw new ArgumentOutOfRangeException("name");
		}
		if (descriptionHtml == null)
		{
			descriptionHtml = string.Empty;
		}
		if (group == null)
		{
			group = string.Empty;
		}
		if (m_choices == null)
		{
			m_choices = new List<PickerItem>();
		}
		m_choices.Add(new PickerItem(m_order++, id, name, descriptionHtml, group));
	}

	public void Clear()
	{
		m_choices = null;
		m_data = null;
		m_current = null;
	}

	private string GetDataString(StringBuilder sb)
	{
		if (m_data != null)
		{
			return m_data;
		}
		if (m_choices == null || m_choices.Count == 0)
		{
			return "";
		}
		TokenWriter tokenWriter = new TokenWriter(sb);
		m_choices.Sort(m_comparer);
		foreach (PickerItem choice in m_choices)
		{
			tokenWriter.Write(choice.Id);
			tokenWriter.Write(choice.Name);
			tokenWriter.Write(choice.DescriptionHtml);
			tokenWriter.Write(choice.Group);
		}
		m_data = tokenWriter.ToString();
		return m_data;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackDataHandler.RaisePostDataChangedEvent()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection values)
	{
		string text = values[UniqueID];
		if (text == null)
		{
			text = "";
		}
		m_current = text;
		text = values[UniqueID + "$data"];
		if (text == null)
		{
			text = "";
		}
		m_data = text;
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		HtmlSelect htmlSelect = (HtmlSelect)Menu.FindControlByWalking(this, GroupControlId);
		HtmlSelect htmlSelect2 = (HtmlSelect)Menu.FindControlByWalking(this, CandidateControlId);
		ScriptLink.Register(this, Page, "groupeditempicker.js", localizable: false);
		string scriptVariable = ScriptVariable;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var ");
		stringBuilder.Append(scriptVariable);
		stringBuilder.Append(" = new Object();\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(GroupedDropDownList), ClientID + "_cs", stringBuilder.ToString());
		stringBuilder.Remove(0, stringBuilder.Length);
		stringBuilder.Append("GixInitializeGroup(");
		stringBuilder.Append(scriptVariable);
		stringBuilder.Append(",\"");
		stringBuilder.Append(htmlSelect.ClientID);
		stringBuilder.Append("\",\"");
		stringBuilder.Append(htmlSelect2.ClientID);
		stringBuilder.Append("\",\"");
		if (DescriptionControlId != null)
		{
			HtmlGenericControl htmlGenericControl = (HtmlGenericControl)Menu.FindControlByWalking(this, DescriptionControlId);
			if (htmlGenericControl.InnerText.Length == 0)
			{
				throw new Exception("descriptionControl must have non-empty text. Use a space at least");
			}
			stringBuilder.Append(htmlGenericControl.ClientID);
		}
		stringBuilder.Append("\",\"");
		stringBuilder.Append(ClientID + "_data");
		stringBuilder.Append("\",\"");
		stringBuilder.Append(ClientID);
		if (Page.IsPostBack)
		{
			stringBuilder.Append("\",false);");
		}
		else
		{
			stringBuilder.Append("\",true);");
		}
		SPPageContentManager.RegisterStartupScript(Page, typeof(GroupedDropDownList), ClientID + "_startup", stringBuilder.ToString());
		stringBuilder.Remove(0, stringBuilder.Length);
		stringBuilder.Append("GixRefreshGroup(");
		stringBuilder.Append(scriptVariable);
		stringBuilder.Append(");");
		htmlSelect.Attributes["onchange"] = stringBuilder.ToString();
		stringBuilder.Remove(0, stringBuilder.Length);
		stringBuilder.Append("function GixRefreshGroupOnLoad() {GixRefreshGroupOnLoadCore(");
		stringBuilder.Append(scriptVariable);
		stringBuilder.Append("); }\n");
		stringBuilder.Append("if (typeof(_spBodyOnLoadFunctionNames) != 'undefined') _spBodyOnLoadFunctionNames.push('GixRefreshGroupOnLoad');");
		SPPageContentManager.RegisterStartupScript(Page, typeof(GroupedDropDownList), ClientID + "_groupRefresh", stringBuilder.ToString());
		stringBuilder.Remove(0, stringBuilder.Length);
		stringBuilder.Append("GixSelectItem(");
		stringBuilder.Append(scriptVariable);
		stringBuilder.Append(");");
		htmlSelect2.Attributes["onchange"] = stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		StringBuilder sb = new StringBuilder();
		writer.WriteBeginTag("input");
		writer.WriteAttribute("id", ClientID);
		writer.WriteAttribute("name", UniqueID);
		writer.WriteAttribute("type", "hidden");
		writer.WriteAttribute("value", Context.Server.HtmlEncode(m_current));
		writer.Write('>');
		writer.WriteEndTag("input");
		writer.WriteBeginTag("input");
		writer.WriteAttribute("id", ClientID + "_data");
		writer.WriteAttribute("name", UniqueID + "$data");
		writer.WriteAttribute("type", "hidden");
		writer.WriteAttribute("value", Context.Server.HtmlEncode(GetDataString(sb)));
		writer.Write('>');
		writer.WriteEndTag("input");
		base.Render(writer);
	}
}
