using System;
using System.Collections;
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
public sealed class GroupedItemPicker : Control, IPostBackDataHandler
{
	private bool m_updateSelectedItems;

	private string m_groupControlId;

	private string m_candidateControlId;

	private string m_resultControlId;

	private string m_addButtonId;

	private string m_removeButtonId;

	private string m_descriptionControlId;

	private int m_minimumWidth;

	private IComparer<PickerItem> m_comparer = new ChoiceComparer();

	private List<PickerItem> m_choices;

	private int m_order;

	private List<PickerItem> m_initialSelection;

	private string m_data;

	private string m_initial;

	private string m_current;

	public string GroupControlId
	{
		get
		{
			return m_groupControlId;
		}
		set
		{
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
			m_candidateControlId = value;
		}
	}

	public string ResultControlId
	{
		get
		{
			return m_resultControlId;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_resultControlId = value;
		}
	}

	public string AddButtonId
	{
		get
		{
			return m_addButtonId;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_addButtonId = value;
		}
	}

	public string RemoveButtonId
	{
		get
		{
			return m_removeButtonId;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_removeButtonId = value;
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

	public int MinimumWidth
	{
		get
		{
			return m_minimumWidth;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_minimumWidth = value;
		}
	}

	public bool AlwaysAllowRemove
	{
		get
		{
			return true;
		}
		set
		{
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

	public ICollection SelectedIds
	{
		get
		{
			string[] tokens = TokenWriter.GetTokens(m_current);
			List<string> list = new List<string>();
			for (int i = 0; i < tokens.Length; i += 2)
			{
				list.Add(tokens[i]);
			}
			return list;
		}
	}

	internal string[] SelectedTokens => TokenWriter.GetTokens(m_current);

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
		m_initial = null;
		m_initialSelection = null;
		m_updateSelectedItems = false;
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

	public void AddInitialSelection(string id, string name)
	{
		AddSelectedItem(id, name);
	}

	public void AddSelectedItem(string id, string name)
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
		if (m_initialSelection == null)
		{
			m_initialSelection = new List<PickerItem>();
		}
		m_initialSelection.Add(new PickerItem(m_order++, id, name, "", ""));
		m_updateSelectedItems = true;
	}

	private string GetInitialSelectionString(StringBuilder sb)
	{
		if (m_initial != null)
		{
			return m_initial;
		}
		if (m_initialSelection == null || m_initialSelection.Count == 0)
		{
			return "";
		}
		TokenWriter tokenWriter = new TokenWriter(sb);
		foreach (PickerItem item in m_initialSelection)
		{
			tokenWriter.Write(item.Id);
			tokenWriter.Write(item.Name);
		}
		m_initial = tokenWriter.ToString();
		return m_initial;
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
		text = values[UniqueID + "$initial"];
		if (text == null)
		{
			text = "";
		}
		m_initial = text;
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		HtmlSelect htmlSelect = null;
		if (!string.IsNullOrEmpty(GroupControlId))
		{
			htmlSelect = (HtmlSelect)Menu.FindControlByWalking(this, GroupControlId);
		}
		HtmlSelect htmlSelect2 = (HtmlSelect)Menu.FindControlByWalking(this, CandidateControlId);
		HtmlSelect htmlSelect3 = (HtmlSelect)Menu.FindControlByWalking(this, ResultControlId);
		HtmlButton htmlButton = (HtmlButton)Menu.FindControlByWalking(this, AddButtonId);
		HtmlButton htmlButton2 = (HtmlButton)Menu.FindControlByWalking(this, RemoveButtonId);
		HtmlGenericControl htmlGenericControl = null;
		if (!string.IsNullOrEmpty(DescriptionControlId))
		{
			htmlGenericControl = (HtmlGenericControl)Menu.FindControlByWalking(this, DescriptionControlId);
			if (htmlGenericControl.InnerText.Length == 0)
			{
				throw new SPException("descriptionControl must have non-empty text. Use a space at least");
			}
		}
		ScriptLink.Register(this, Page, "groupeditempicker.js", localizable: false);
		string clientID = ClientID;
		string text = clientID + "_m";
		string script = "var " + text + " = new Object();\n";
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(GroupedItemPicker), ClientID + "_cs", script);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GipInitializeGroup(");
		stringBuilder.Append(text);
		stringBuilder.Append(",\"");
		if (htmlSelect != null)
		{
			stringBuilder.Append(htmlSelect.ClientID);
		}
		stringBuilder.Append("\",\"");
		stringBuilder.Append(htmlSelect2.ClientID);
		stringBuilder.Append("\",\"");
		stringBuilder.Append(htmlSelect3.ClientID);
		stringBuilder.Append("\",\"");
		if (htmlGenericControl != null)
		{
			stringBuilder.Append(htmlGenericControl.ClientID);
		}
		stringBuilder.Append("\",\"");
		stringBuilder.Append(htmlButton.ClientID);
		stringBuilder.Append("\",\"");
		stringBuilder.Append(htmlButton2.ClientID);
		stringBuilder.Append("\",\"");
		stringBuilder.Append(ClientID + "_data");
		stringBuilder.Append("\",\"");
		stringBuilder.Append(ClientID + "_initial");
		stringBuilder.Append("\",\"");
		stringBuilder.Append(ClientID);
		stringBuilder.Append("\",");
		stringBuilder.Append(m_minimumWidth);
		stringBuilder.Append(",");
		stringBuilder.Append("true");
		if (Page.IsPostBack && !m_updateSelectedItems)
		{
			stringBuilder.Append(",false);");
		}
		else
		{
			stringBuilder.Append(",true);");
		}
		SPPageContentManager.RegisterStartupScript(Page, typeof(GroupedItemPicker), ClientID + "_startup", stringBuilder.ToString());
		if (htmlSelect != null)
		{
			script = "GipRefreshGroup(" + text + ");";
			htmlSelect.Attributes["onchange"] = script;
		}
		script = "GipSelectCandidateItems(" + text + ");";
		htmlSelect2.Attributes["onchange"] = script;
		script = "GipAddSelectedItems(" + text + "); return false";
		htmlButton.Attributes["onclick"] = script;
		htmlSelect2.Attributes["ondblclick"] = script;
		script = "GipSelectResultItems(" + text + ");";
		htmlSelect3.Attributes["onchange"] = script;
		script = "GipRemoveSelectedItems(" + text + "); return false";
		htmlButton2.Attributes["onclick"] = script;
		htmlSelect3.Attributes["ondblclick"] = script;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		StringBuilder sb = new StringBuilder();
		writer.WriteBeginTag("input");
		writer.WriteAttribute("id", ClientID);
		writer.WriteAttribute("name", UniqueID);
		writer.WriteAttribute("type", "hidden");
		if (m_current != null)
		{
			writer.WriteAttribute("value", Context.Server.HtmlEncode(m_current));
		}
		writer.Write('>');
		writer.WriteEndTag("input");
		writer.WriteBeginTag("input");
		writer.WriteAttribute("id", ClientID + "_data");
		writer.WriteAttribute("name", UniqueID + "$data");
		writer.WriteAttribute("type", "hidden");
		writer.WriteAttribute("value", Context.Server.HtmlEncode(GetDataString(sb)));
		writer.Write('>');
		writer.WriteEndTag("input");
		writer.WriteBeginTag("input");
		writer.WriteAttribute("id", ClientID + "_initial");
		writer.WriteAttribute("name", UniqueID + "$initial");
		writer.WriteAttribute("type", "hidden");
		writer.WriteAttribute("value", Context.Server.HtmlEncode(GetInitialSelectionString(sb)));
		writer.Write('>');
		writer.WriteEndTag("input");
		base.Render(writer);
	}
}
