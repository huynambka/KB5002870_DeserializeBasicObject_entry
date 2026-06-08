using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200228D RID: 8845
	[ControlValueProperty("SelectedValue")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ExpandableDropDownList : WebControl, IPostBackDataHandler
	{
		// Token: 0x06015B7E RID: 88958 RVA: 0x008522BB File Offset: 0x008504BB
		public ExpandableDropDownList()
			: base(HtmlTextWriterTag.Select)
		{
		}

		// Token: 0x17006739 RID: 26425
		// (get) Token: 0x06015B7F RID: 88959 RVA: 0x008522C5 File Offset: 0x008504C5
		public ListItemCollection SubsetItems
		{
			get
			{
				if (this.m_subsetItems == null)
				{
					this.m_subsetItems = new ListItemCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.m_subsetItems).TrackViewState();
					}
				}
				return this.m_subsetItems;
			}
		}

		// Token: 0x1700673A RID: 26426
		// (get) Token: 0x06015B80 RID: 88960 RVA: 0x008522F3 File Offset: 0x008504F3
		public ListItemCollection Items
		{
			get
			{
				if (this.m_items == null)
				{
					this.m_items = new ListItemCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.m_items).TrackViewState();
					}
				}
				return this.m_items;
			}
		}

		// Token: 0x1700673B RID: 26427
		// (get) Token: 0x06015B81 RID: 88961 RVA: 0x00852321 File Offset: 0x00850521
		private bool Expandable
		{
			get
			{
				return this.SubsetItems.Count != 0 && this.Items.Count > this.SubsetItems.Count;
			}
		}

		// Token: 0x06015B82 RID: 88962 RVA: 0x0085234C File Offset: 0x0085054C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = new string[]
			{
				"Items" + this.ClientID,
				"SubsetItems" + this.ClientID
			};
			ListItemCollection[] array2 = new ListItemCollection[] { this.Items, this.SubsetItems };
			for (int i = 0; i < 2; i++)
			{
				stringBuilder.Length = 0;
				foreach (object obj in array2[i])
				{
					ListItem listItem = (ListItem)obj;
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append("\"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(listItem.Text));
					stringBuilder.Append("\",\"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(listItem.Value));
					stringBuilder.Append("\"");
				}
				SPPageContentManager.RegisterArrayDeclaration(this.Page, array[i], stringBuilder.ToString());
			}
			SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "ExpandedDropDownOnChange", string.Format(CultureInfo.InvariantCulture, "var ExpandableDropDownList_MoreText = '{0}';var ExpandableDropDownList_LessText = '{1}';", new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("HelpUIMoreItems", new object[0])),
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("LessItems", new object[0]))
			}) + "\r\nfunction ExpandableDropDownList_OnChange(dropDownId, allItems, subsetItems, expandable)\r\n{\r\n    var oDropDown = document.getElementById(dropDownId);\r\n    var oExpanded = document.getElementById(dropDownId + '_Expanded');\r\n    var oLastValue = document.getElementById(dropDownId + '_LastValue');\r\n    if (expandable && oDropDown != null && oExpanded != null && oLastValue != null)\r\n    {\r\n        if (oDropDown.selectedIndex >= 0)\r\n        {\r\n            if (oExpanded.value == '0' && \r\n                oDropDown.selectedIndex == oDropDown.options.length -1)\r\n            {\r\n                var items = allItems;\r\n\t\t        oDropDown.options.length=0;\r\n                oDropDown.options[0] = new Option(ExpandableDropDownList_LessText, '');\r\n\t\t        for(var i=1; i < items.length / 2 +1 ; i++)\r\n\t\t        {\r\n\t\t\t        oDropDown.options[i] = new Option(items[2*i-2], items[2*i-1]);\r\n\t\t\t        if(oDropDown.options[i].value == oLastValue.value)\r\n\t\t\t\t        oDropDown.selectedIndex = i;\r\n\t\t        }\r\n                if (oDropDown.selectedIndex <= 0)\r\n                    oDropDown.selectedIndex = 1;\r\n                oExpanded.value = '1';\r\n            }\r\n            else if (oExpanded.value == '1' &&\r\n                    oDropDown.selectedIndex == 0)\r\n            {\r\n                var items = subsetItems;\r\n\t\t        oDropDown.options.length=0;\r\n                var i = 0;\r\n\t\t        for(i=0; i < items.length / 2 ; i++)\r\n\t\t        {\r\n\t\t\t        oDropDown.options[i] = new Option(items[2*i], items[2*i+1]);\r\n\t\t\t        if(oDropDown.options[i].value == oLastValue.value)\r\n\t\t\t\t        oDropDown.selectedIndex = i;\r\n\t\t        }\r\n\t\t        oDropDown.options[i] = new Option(ExpandableDropDownList_MoreText, '');\r\n                if (oDropDown.selectedIndex = i)\r\n                    oDropDown.selectedIndex = 0;\r\n                oExpanded.value = '0';\r\n            }\r\n            else\r\n            {\r\n                oLastValue.value = oDropDown.options[oDropDown.selectedIndex].value;\r\n            }\r\n        }\r\n    }\r\n}\r\n");
			base.OnPreRender(e);
		}

		// Token: 0x06015B83 RID: 88963 RVA: 0x008524FC File Offset: 0x008506FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			string text = "ExpandableDropDownList_OnChange('{0}', Items{0}, SubsetItems{0}, {1})";
			text = string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				SPHttpUtility.NoEncode(this.ClientID),
				this.Expandable ? "true" : "false"
			});
			writer.AddAttribute(HtmlTextWriterAttribute.Onchange, text);
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID);
		}

		// Token: 0x06015B84 RID: 88964 RVA: 0x00852568 File Offset: 0x00850768
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderContents(HtmlTextWriter writer)
		{
			ListItemCollection listItemCollection;
			if (this.Expanded || !this.Expandable)
			{
				listItemCollection = this.Items;
			}
			else
			{
				listItemCollection = this.SubsetItems;
			}
			if (this.Expanded && this.Expandable)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Value, "", true);
				writer.RenderBeginTag(HtmlTextWriterTag.Option);
				SPHttpUtility.HtmlEncode(SPResource.GetString("LessItems", new object[0]), writer);
				writer.RenderEndTag();
			}
			foreach (object obj in listItemCollection)
			{
				ListItem listItem = (ListItem)obj;
				writer.AddAttribute(HtmlTextWriterAttribute.Value, listItem.Value, true);
				if (listItem.Value == this.SelectedValue)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Selected, "selected");
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Option);
				SPHttpUtility.HtmlEncode(listItem.Text, writer);
				writer.RenderEndTag();
			}
			if (!this.Expanded && this.Expandable)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Value, "", true);
				writer.RenderBeginTag(HtmlTextWriterTag.Option);
				SPHttpUtility.HtmlEncode(SPResource.GetString("HelpUIMoreItems", new object[0]), writer);
				writer.RenderEndTag();
			}
		}

		// Token: 0x06015B85 RID: 88965 RVA: 0x008526A4 File Offset: 0x008508A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_Expanded");
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID + "$Expanded");
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
			writer.AddAttribute(HtmlTextWriterAttribute.Value, this.Expanded ? "1" : "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_LastValue");
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID + "$LastValue");
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
		}

		// Token: 0x1700673C RID: 26428
		// (get) Token: 0x06015B86 RID: 88966 RVA: 0x0085276A File Offset: 0x0085096A
		// (set) Token: 0x06015B87 RID: 88967 RVA: 0x0085277C File Offset: 0x0085097C
		public bool Expanded
		{
			get
			{
				return !this.Expandable || this.m_expanded;
			}
			set
			{
				this.m_expanded = value;
			}
		}

		// Token: 0x1700673D RID: 26429
		// (get) Token: 0x06015B88 RID: 88968 RVA: 0x00852785 File Offset: 0x00850985
		// (set) Token: 0x06015B89 RID: 88969 RVA: 0x0085278D File Offset: 0x0085098D
		public string SelectedValue
		{
			get
			{
				return this.m_selectedValue;
			}
			set
			{
				this.m_selectedValue = value;
			}
		}

		// Token: 0x06015B8A RID: 88970 RVA: 0x00852798 File Offset: 0x00850998
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Triplet triplet = (Triplet)savedState;
				base.LoadViewState(triplet.First);
				((IStateManager)this.SubsetItems).LoadViewState(triplet.Second);
				((IStateManager)this.Items).LoadViewState(triplet.Third);
				return;
			}
			base.LoadViewState(null);
		}

		// Token: 0x06015B8B RID: 88971 RVA: 0x008527E8 File Offset: 0x008509E8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = ((IStateManager)this.SubsetItems).SaveViewState();
			object obj3 = ((IStateManager)this.Items).SaveViewState();
			if (obj != null || obj2 != null || obj3 != null)
			{
				return new Triplet(obj, obj2, obj3);
			}
			return null;
		}

		// Token: 0x06015B8C RID: 88972 RVA: 0x00852827 File Offset: 0x00850A27
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.SubsetItems).TrackViewState();
			((IStateManager)this.Items).TrackViewState();
		}

		// Token: 0x06015B8D RID: 88973 RVA: 0x00852848 File Offset: 0x00850A48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			this.SelectedValue = postCollection[this.UniqueID];
			string text = postCollection[this.UniqueID + "$Expanded"];
			if (text != null && text == "1")
			{
				this.Expanded = true;
			}
			else
			{
				this.Expanded = false;
			}
			return false;
		}

		// Token: 0x06015B8E RID: 88974 RVA: 0x0085289F File Offset: 0x00850A9F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
		}

		// Token: 0x0400DFE3 RID: 57315
		private const string ScriptFunctionVariables = "var ExpandableDropDownList_MoreText = '{0}';var ExpandableDropDownList_LessText = '{1}';";

		// Token: 0x0400DFE4 RID: 57316
		private const string ScriptFunction = "\r\nfunction ExpandableDropDownList_OnChange(dropDownId, allItems, subsetItems, expandable)\r\n{\r\n    var oDropDown = document.getElementById(dropDownId);\r\n    var oExpanded = document.getElementById(dropDownId + '_Expanded');\r\n    var oLastValue = document.getElementById(dropDownId + '_LastValue');\r\n    if (expandable && oDropDown != null && oExpanded != null && oLastValue != null)\r\n    {\r\n        if (oDropDown.selectedIndex >= 0)\r\n        {\r\n            if (oExpanded.value == '0' && \r\n                oDropDown.selectedIndex == oDropDown.options.length -1)\r\n            {\r\n                var items = allItems;\r\n\t\t        oDropDown.options.length=0;\r\n                oDropDown.options[0] = new Option(ExpandableDropDownList_LessText, '');\r\n\t\t        for(var i=1; i < items.length / 2 +1 ; i++)\r\n\t\t        {\r\n\t\t\t        oDropDown.options[i] = new Option(items[2*i-2], items[2*i-1]);\r\n\t\t\t        if(oDropDown.options[i].value == oLastValue.value)\r\n\t\t\t\t        oDropDown.selectedIndex = i;\r\n\t\t        }\r\n                if (oDropDown.selectedIndex <= 0)\r\n                    oDropDown.selectedIndex = 1;\r\n                oExpanded.value = '1';\r\n            }\r\n            else if (oExpanded.value == '1' &&\r\n                    oDropDown.selectedIndex == 0)\r\n            {\r\n                var items = subsetItems;\r\n\t\t        oDropDown.options.length=0;\r\n                var i = 0;\r\n\t\t        for(i=0; i < items.length / 2 ; i++)\r\n\t\t        {\r\n\t\t\t        oDropDown.options[i] = new Option(items[2*i], items[2*i+1]);\r\n\t\t\t        if(oDropDown.options[i].value == oLastValue.value)\r\n\t\t\t\t        oDropDown.selectedIndex = i;\r\n\t\t        }\r\n\t\t        oDropDown.options[i] = new Option(ExpandableDropDownList_MoreText, '');\r\n                if (oDropDown.selectedIndex = i)\r\n                    oDropDown.selectedIndex = 0;\r\n                oExpanded.value = '0';\r\n            }\r\n            else\r\n            {\r\n                oLastValue.value = oDropDown.options[oDropDown.selectedIndex].value;\r\n            }\r\n        }\r\n    }\r\n}\r\n";

		// Token: 0x0400DFE5 RID: 57317
		private ListItemCollection m_subsetItems;

		// Token: 0x0400DFE6 RID: 57318
		private ListItemCollection m_items;

		// Token: 0x0400DFE7 RID: 57319
		private bool m_expanded;

		// Token: 0x0400DFE8 RID: 57320
		private string m_selectedValue;
	}
}
