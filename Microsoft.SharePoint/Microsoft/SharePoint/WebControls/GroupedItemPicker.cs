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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023DC RID: 9180
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class GroupedItemPicker : Control, IPostBackDataHandler
	{
		// Token: 0x17006C16 RID: 27670
		// (get) Token: 0x060168C1 RID: 92353 RVA: 0x0089FD80 File Offset: 0x0089DF80
		// (set) Token: 0x060168C2 RID: 92354 RVA: 0x0089FD88 File Offset: 0x0089DF88
		public string GroupControlId
		{
			get
			{
				return this.m_groupControlId;
			}
			set
			{
				this.m_groupControlId = value;
			}
		}

		// Token: 0x17006C17 RID: 27671
		// (get) Token: 0x060168C3 RID: 92355 RVA: 0x0089FD91 File Offset: 0x0089DF91
		// (set) Token: 0x060168C4 RID: 92356 RVA: 0x0089FD99 File Offset: 0x0089DF99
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
				this.m_candidateControlId = value;
			}
		}

		// Token: 0x17006C18 RID: 27672
		// (get) Token: 0x060168C5 RID: 92357 RVA: 0x0089FDB0 File Offset: 0x0089DFB0
		// (set) Token: 0x060168C6 RID: 92358 RVA: 0x0089FDB8 File Offset: 0x0089DFB8
		public string ResultControlId
		{
			get
			{
				return this.m_resultControlId;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_resultControlId = value;
			}
		}

		// Token: 0x17006C19 RID: 27673
		// (get) Token: 0x060168C7 RID: 92359 RVA: 0x0089FDCF File Offset: 0x0089DFCF
		// (set) Token: 0x060168C8 RID: 92360 RVA: 0x0089FDD7 File Offset: 0x0089DFD7
		public string AddButtonId
		{
			get
			{
				return this.m_addButtonId;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_addButtonId = value;
			}
		}

		// Token: 0x17006C1A RID: 27674
		// (get) Token: 0x060168C9 RID: 92361 RVA: 0x0089FDEE File Offset: 0x0089DFEE
		// (set) Token: 0x060168CA RID: 92362 RVA: 0x0089FDF6 File Offset: 0x0089DFF6
		public string RemoveButtonId
		{
			get
			{
				return this.m_removeButtonId;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_removeButtonId = value;
			}
		}

		// Token: 0x17006C1B RID: 27675
		// (get) Token: 0x060168CB RID: 92363 RVA: 0x0089FE0D File Offset: 0x0089E00D
		// (set) Token: 0x060168CC RID: 92364 RVA: 0x0089FE15 File Offset: 0x0089E015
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

		// Token: 0x17006C1C RID: 27676
		// (get) Token: 0x060168CD RID: 92365 RVA: 0x0089FE2C File Offset: 0x0089E02C
		// (set) Token: 0x060168CE RID: 92366 RVA: 0x0089FE34 File Offset: 0x0089E034
		public int MinimumWidth
		{
			get
			{
				return this.m_minimumWidth;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_minimumWidth = value;
			}
		}

		// Token: 0x17006C1D RID: 27677
		// (get) Token: 0x060168CF RID: 92367 RVA: 0x0089FE4C File Offset: 0x0089E04C
		// (set) Token: 0x060168D0 RID: 92368 RVA: 0x0089FE4F File Offset: 0x0089E04F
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

		// Token: 0x17006C1E RID: 27678
		// (get) Token: 0x060168D1 RID: 92369 RVA: 0x0089FE51 File Offset: 0x0089E051
		// (set) Token: 0x060168D2 RID: 92370 RVA: 0x0089FE59 File Offset: 0x0089E059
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

		// Token: 0x060168D3 RID: 92371 RVA: 0x0089FE70 File Offset: 0x0089E070
		public void AddChoice(string id, string name, string description, string group)
		{
			this.AddItem(id, name, description, group);
		}

		// Token: 0x060168D4 RID: 92372 RVA: 0x0089FE7D File Offset: 0x0089E07D
		public void AddItem(string id, string name, string description, string group)
		{
			if (description == null)
			{
				description = string.Empty;
			}
			this.AddItemHtml(id, name, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(description), group);
		}

		// Token: 0x060168D5 RID: 92373 RVA: 0x0089FE9C File Offset: 0x0089E09C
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

		// Token: 0x060168D6 RID: 92374 RVA: 0x0089FF39 File Offset: 0x0089E139
		public void Clear()
		{
			this.m_choices = null;
			this.m_data = null;
			this.m_initial = null;
			this.m_initialSelection = null;
			this.m_updateSelectedItems = false;
		}

		// Token: 0x060168D7 RID: 92375 RVA: 0x0089FF60 File Offset: 0x0089E160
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

		// Token: 0x060168D8 RID: 92376 RVA: 0x008A0030 File Offset: 0x0089E230
		public void AddInitialSelection(string id, string name)
		{
			this.AddSelectedItem(id, name);
		}

		// Token: 0x060168D9 RID: 92377 RVA: 0x008A003C File Offset: 0x0089E23C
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
			if (this.m_initialSelection == null)
			{
				this.m_initialSelection = new List<PickerItem>();
			}
			this.m_initialSelection.Add(new PickerItem(this.m_order++, id, name, "", ""));
			this.m_updateSelectedItems = true;
		}

		// Token: 0x060168DA RID: 92378 RVA: 0x008A00D4 File Offset: 0x0089E2D4
		private string GetInitialSelectionString(StringBuilder sb)
		{
			if (this.m_initial != null)
			{
				return this.m_initial;
			}
			if (this.m_initialSelection == null || this.m_initialSelection.Count == 0)
			{
				return "";
			}
			TokenWriter tokenWriter = new TokenWriter(sb);
			foreach (PickerItem pickerItem in this.m_initialSelection)
			{
				tokenWriter.Write(pickerItem.Id);
				tokenWriter.Write(pickerItem.Name);
			}
			this.m_initial = tokenWriter.ToString();
			return this.m_initial;
		}

		// Token: 0x17006C1F RID: 27679
		// (get) Token: 0x060168DB RID: 92379 RVA: 0x008A017C File Offset: 0x0089E37C
		public ICollection SelectedIds
		{
			get
			{
				string[] tokens = TokenWriter.GetTokens(this.m_current);
				List<string> list = new List<string>();
				for (int i = 0; i < tokens.Length; i += 2)
				{
					list.Add(tokens[i]);
				}
				return list;
			}
		}

		// Token: 0x17006C20 RID: 27680
		// (get) Token: 0x060168DC RID: 92380 RVA: 0x008A01B3 File Offset: 0x0089E3B3
		internal string[] SelectedTokens
		{
			get
			{
				return TokenWriter.GetTokens(this.m_current);
			}
		}

		// Token: 0x060168DD RID: 92381 RVA: 0x008A01C0 File Offset: 0x0089E3C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
		}

		// Token: 0x060168DE RID: 92382 RVA: 0x008A01C4 File Offset: 0x0089E3C4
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
			text = values[this.UniqueID + "$initial"];
			if (text == null)
			{
				text = "";
			}
			this.m_initial = text;
			return false;
		}

		// Token: 0x060168DF RID: 92383 RVA: 0x008A0240 File Offset: 0x0089E440
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			HtmlSelect htmlSelect = null;
			if (!string.IsNullOrEmpty(this.GroupControlId))
			{
				htmlSelect = (HtmlSelect)Menu.FindControlByWalking(this, this.GroupControlId);
			}
			HtmlSelect htmlSelect2 = (HtmlSelect)Menu.FindControlByWalking(this, this.CandidateControlId);
			HtmlSelect htmlSelect3 = (HtmlSelect)Menu.FindControlByWalking(this, this.ResultControlId);
			HtmlButton htmlButton = (HtmlButton)Menu.FindControlByWalking(this, this.AddButtonId);
			HtmlButton htmlButton2 = (HtmlButton)Menu.FindControlByWalking(this, this.RemoveButtonId);
			HtmlGenericControl htmlGenericControl = null;
			if (!string.IsNullOrEmpty(this.DescriptionControlId))
			{
				htmlGenericControl = (HtmlGenericControl)Menu.FindControlByWalking(this, this.DescriptionControlId);
				if (htmlGenericControl.InnerText.Length == 0)
				{
					throw new SPException("descriptionControl must have non-empty text. Use a space at least");
				}
			}
			ScriptLink.Register(this, this.Page, "groupeditempicker.js", false);
			string clientID = this.ClientID;
			string text = clientID + "_m";
			string text2 = "var " + text + " = new Object();\n";
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(GroupedItemPicker), this.ClientID + "_cs", text2);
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
			stringBuilder.Append(this.ClientID + "_data");
			stringBuilder.Append("\",\"");
			stringBuilder.Append(this.ClientID + "_initial");
			stringBuilder.Append("\",\"");
			stringBuilder.Append(this.ClientID);
			stringBuilder.Append("\",");
			stringBuilder.Append(this.m_minimumWidth);
			stringBuilder.Append(",");
			stringBuilder.Append("true");
			if (this.Page.IsPostBack && !this.m_updateSelectedItems)
			{
				stringBuilder.Append(",false);");
			}
			else
			{
				stringBuilder.Append(",true);");
			}
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(GroupedItemPicker), this.ClientID + "_startup", stringBuilder.ToString());
			if (htmlSelect != null)
			{
				text2 = "GipRefreshGroup(" + text + ");";
				htmlSelect.Attributes["onchange"] = text2;
			}
			text2 = "GipSelectCandidateItems(" + text + ");";
			htmlSelect2.Attributes["onchange"] = text2;
			text2 = "GipAddSelectedItems(" + text + "); return false";
			htmlButton.Attributes["onclick"] = text2;
			htmlSelect2.Attributes["ondblclick"] = text2;
			text2 = "GipSelectResultItems(" + text + ");";
			htmlSelect3.Attributes["onchange"] = text2;
			text2 = "GipRemoveSelectedItems(" + text + "); return false";
			htmlButton2.Attributes["onclick"] = text2;
			htmlSelect3.Attributes["ondblclick"] = text2;
		}

		// Token: 0x060168E0 RID: 92384 RVA: 0x008A05F8 File Offset: 0x0089E7F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			StringBuilder stringBuilder = new StringBuilder();
			writer.WriteBeginTag("input");
			writer.WriteAttribute("id", this.ClientID);
			writer.WriteAttribute("name", this.UniqueID);
			writer.WriteAttribute("type", "hidden");
			if (this.m_current != null)
			{
				writer.WriteAttribute("value", this.Context.Server.HtmlEncode(this.m_current));
			}
			writer.Write('>');
			writer.WriteEndTag("input");
			writer.WriteBeginTag("input");
			writer.WriteAttribute("id", this.ClientID + "_data");
			writer.WriteAttribute("name", this.UniqueID + "$data");
			writer.WriteAttribute("type", "hidden");
			writer.WriteAttribute("value", this.Context.Server.HtmlEncode(this.GetDataString(stringBuilder)));
			writer.Write('>');
			writer.WriteEndTag("input");
			writer.WriteBeginTag("input");
			writer.WriteAttribute("id", this.ClientID + "_initial");
			writer.WriteAttribute("name", this.UniqueID + "$initial");
			writer.WriteAttribute("type", "hidden");
			writer.WriteAttribute("value", this.Context.Server.HtmlEncode(this.GetInitialSelectionString(stringBuilder)));
			writer.Write('>');
			writer.WriteEndTag("input");
			base.Render(writer);
		}

		// Token: 0x0400E6A3 RID: 59043
		private bool m_updateSelectedItems;

		// Token: 0x0400E6A4 RID: 59044
		private string m_groupControlId;

		// Token: 0x0400E6A5 RID: 59045
		private string m_candidateControlId;

		// Token: 0x0400E6A6 RID: 59046
		private string m_resultControlId;

		// Token: 0x0400E6A7 RID: 59047
		private string m_addButtonId;

		// Token: 0x0400E6A8 RID: 59048
		private string m_removeButtonId;

		// Token: 0x0400E6A9 RID: 59049
		private string m_descriptionControlId;

		// Token: 0x0400E6AA RID: 59050
		private int m_minimumWidth;

		// Token: 0x0400E6AB RID: 59051
		private IComparer<PickerItem> m_comparer = new ChoiceComparer();

		// Token: 0x0400E6AC RID: 59052
		private List<PickerItem> m_choices;

		// Token: 0x0400E6AD RID: 59053
		private int m_order;

		// Token: 0x0400E6AE RID: 59054
		private List<PickerItem> m_initialSelection;

		// Token: 0x0400E6AF RID: 59055
		private string m_data;

		// Token: 0x0400E6B0 RID: 59056
		private string m_initial;

		// Token: 0x0400E6B1 RID: 59057
		private string m_current;
	}
}
