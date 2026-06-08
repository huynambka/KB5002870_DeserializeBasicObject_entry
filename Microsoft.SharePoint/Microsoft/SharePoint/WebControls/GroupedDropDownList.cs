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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023DD RID: 9181
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class GroupedDropDownList : Control, IPostBackDataHandler
	{
		// Token: 0x17006C21 RID: 27681
		// (get) Token: 0x060168E2 RID: 92386 RVA: 0x008A07AA File Offset: 0x0089E9AA
		// (set) Token: 0x060168E3 RID: 92387 RVA: 0x008A07B2 File Offset: 0x0089E9B2
		public string GroupControlId
		{
			get
			{
				return this.m_groupControlId;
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
				this.m_groupControlId = value;
			}
		}

		// Token: 0x17006C22 RID: 27682
		// (get) Token: 0x060168E4 RID: 92388 RVA: 0x008A07DC File Offset: 0x0089E9DC
		// (set) Token: 0x060168E5 RID: 92389 RVA: 0x008A07E4 File Offset: 0x0089E9E4
		public string CandidateControlId
		{
			get
			{
				return this.m_candidateControlId;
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
				this.m_candidateControlId = value;
			}
		}

		// Token: 0x17006C23 RID: 27683
		// (get) Token: 0x060168E6 RID: 92390 RVA: 0x008A080E File Offset: 0x0089EA0E
		// (set) Token: 0x060168E7 RID: 92391 RVA: 0x008A0816 File Offset: 0x0089EA16
		public string DescriptionControlId
		{
			get
			{
				return this.m_descriptionControlId;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_descriptionControlId = value;
			}
		}

		// Token: 0x17006C24 RID: 27684
		// (get) Token: 0x060168E8 RID: 92392 RVA: 0x008A082D File Offset: 0x0089EA2D
		// (set) Token: 0x060168E9 RID: 92393 RVA: 0x008A0835 File Offset: 0x0089EA35
		public IComparer<PickerItem> Comparer
		{
			get
			{
				return this.m_comparer;
			}
			set
			{
				if (this.m_comparer == null)
				{
					throw new ArgumentNullException();
				}
				this.m_comparer = value;
			}
		}

		// Token: 0x060168EA RID: 92394 RVA: 0x008A084C File Offset: 0x0089EA4C
		public void AddChoice(string id, string name, string description, string group)
		{
			this.AddItem(id, name, description, group);
		}

		// Token: 0x060168EB RID: 92395 RVA: 0x008A0859 File Offset: 0x0089EA59
		public void AddItem(string id, string name, string description, string group)
		{
			if (description == null)
			{
				description = string.Empty;
			}
			this.AddItemHtml(id, name, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(description), group);
		}

		// Token: 0x060168EC RID: 92396 RVA: 0x008A0878 File Offset: 0x0089EA78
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
			if (this.m_choices == null)
			{
				this.m_choices = new List<PickerItem>();
			}
			this.m_choices.Add(new PickerItem(this.m_order++, id, name, descriptionHtml, group));
		}

		// Token: 0x060168ED RID: 92397 RVA: 0x008A0915 File Offset: 0x0089EB15
		public void Clear()
		{
			this.m_choices = null;
			this.m_data = null;
			this.m_current = null;
		}

		// Token: 0x060168EE RID: 92398 RVA: 0x008A092C File Offset: 0x0089EB2C
		private string GetDataString(StringBuilder sb)
		{
			if (this.m_data != null)
			{
				return this.m_data;
			}
			if (this.m_choices == null || this.m_choices.Count == 0)
			{
				return "";
			}
			TokenWriter tokenWriter = new TokenWriter(sb);
			this.m_choices.Sort(this.m_comparer);
			foreach (PickerItem pickerItem in this.m_choices)
			{
				tokenWriter.Write(pickerItem.Id);
				tokenWriter.Write(pickerItem.Name);
				tokenWriter.Write(pickerItem.DescriptionHtml);
				tokenWriter.Write(pickerItem.Group);
			}
			this.m_data = tokenWriter.ToString();
			return this.m_data;
		}

		// Token: 0x17006C25 RID: 27685
		// (get) Token: 0x060168EF RID: 92399 RVA: 0x008A09FC File Offset: 0x0089EBFC
		// (set) Token: 0x060168F0 RID: 92400 RVA: 0x008A0A04 File Offset: 0x0089EC04
		public string Value
		{
			get
			{
				return this.m_current;
			}
			set
			{
				this.m_current = value;
			}
		}

		// Token: 0x17006C26 RID: 27686
		// (get) Token: 0x060168F1 RID: 92401 RVA: 0x008A0A0D File Offset: 0x0089EC0D
		public string ScriptVariable
		{
			get
			{
				return this.ClientID + "_m";
			}
		}

		// Token: 0x060168F2 RID: 92402 RVA: 0x008A0A1F File Offset: 0x0089EC1F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
		}

		// Token: 0x060168F3 RID: 92403 RVA: 0x008A0A24 File Offset: 0x0089EC24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection values)
		{
			string text = values[this.UniqueID];
			if (text == null)
			{
				text = "";
			}
			this.m_current = text;
			text = values[this.UniqueID + "$data"];
			if (text == null)
			{
				text = "";
			}
			this.m_data = text;
			return false;
		}

		// Token: 0x060168F4 RID: 92404 RVA: 0x008A0A78 File Offset: 0x0089EC78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			HtmlSelect htmlSelect = (HtmlSelect)Menu.FindControlByWalking(this, this.GroupControlId);
			HtmlSelect htmlSelect2 = (HtmlSelect)Menu.FindControlByWalking(this, this.CandidateControlId);
			ScriptLink.Register(this, this.Page, "groupeditempicker.js", false);
			string scriptVariable = this.ScriptVariable;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var ");
			stringBuilder.Append(scriptVariable);
			stringBuilder.Append(" = new Object();\n");
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(GroupedDropDownList), this.ClientID + "_cs", stringBuilder.ToString());
			stringBuilder.Remove(0, stringBuilder.Length);
			stringBuilder.Append("GixInitializeGroup(");
			stringBuilder.Append(scriptVariable);
			stringBuilder.Append(",\"");
			stringBuilder.Append(htmlSelect.ClientID);
			stringBuilder.Append("\",\"");
			stringBuilder.Append(htmlSelect2.ClientID);
			stringBuilder.Append("\",\"");
			if (this.DescriptionControlId != null)
			{
				HtmlGenericControl htmlGenericControl = (HtmlGenericControl)Menu.FindControlByWalking(this, this.DescriptionControlId);
				if (htmlGenericControl.InnerText.Length == 0)
				{
					throw new Exception("descriptionControl must have non-empty text. Use a space at least");
				}
				stringBuilder.Append(htmlGenericControl.ClientID);
			}
			stringBuilder.Append("\",\"");
			stringBuilder.Append(this.ClientID + "_data");
			stringBuilder.Append("\",\"");
			stringBuilder.Append(this.ClientID);
			if (this.Page.IsPostBack)
			{
				stringBuilder.Append("\",false);");
			}
			else
			{
				stringBuilder.Append("\",true);");
			}
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(GroupedDropDownList), this.ClientID + "_startup", stringBuilder.ToString());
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
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(GroupedDropDownList), this.ClientID + "_groupRefresh", stringBuilder.ToString());
			stringBuilder.Remove(0, stringBuilder.Length);
			stringBuilder.Append("GixSelectItem(");
			stringBuilder.Append(scriptVariable);
			stringBuilder.Append(");");
			htmlSelect2.Attributes["onchange"] = stringBuilder.ToString();
		}

		// Token: 0x060168F5 RID: 92405 RVA: 0x008A0D30 File Offset: 0x0089EF30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			StringBuilder stringBuilder = new StringBuilder();
			writer.WriteBeginTag("input");
			writer.WriteAttribute("id", this.ClientID);
			writer.WriteAttribute("name", this.UniqueID);
			writer.WriteAttribute("type", "hidden");
			writer.WriteAttribute("value", this.Context.Server.HtmlEncode(this.m_current));
			writer.Write('>');
			writer.WriteEndTag("input");
			writer.WriteBeginTag("input");
			writer.WriteAttribute("id", this.ClientID + "_data");
			writer.WriteAttribute("name", this.UniqueID + "$data");
			writer.WriteAttribute("type", "hidden");
			writer.WriteAttribute("value", this.Context.Server.HtmlEncode(this.GetDataString(stringBuilder)));
			writer.Write('>');
			writer.WriteEndTag("input");
			base.Render(writer);
		}

		// Token: 0x0400E6B2 RID: 59058
		private string m_groupControlId;

		// Token: 0x0400E6B3 RID: 59059
		private string m_candidateControlId;

		// Token: 0x0400E6B4 RID: 59060
		private string m_descriptionControlId;

		// Token: 0x0400E6B5 RID: 59061
		private IComparer<PickerItem> m_comparer = new ChoiceComparer();

		// Token: 0x0400E6B6 RID: 59062
		private List<PickerItem> m_choices;

		// Token: 0x0400E6B7 RID: 59063
		private int m_order;

		// Token: 0x0400E6B8 RID: 59064
		private string m_data;

		// Token: 0x0400E6B9 RID: 59065
		private string m_current;
	}
}
