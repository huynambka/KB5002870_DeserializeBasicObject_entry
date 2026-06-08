using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002554 RID: 9556
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileLookupField : SPMobileChoiceField
	{
		// Token: 0x1700704C RID: 28748
		// (get) Token: 0x06017708 RID: 96008 RVA: 0x008EFDAE File Offset: 0x008EDFAE
		protected override string OptionNumberLimitKey
		{
			get
			{
				return "mobile_lookupfieldoptionnumberlimit";
			}
		}

		// Token: 0x1700704D RID: 28749
		// (get) Token: 0x06017709 RID: 96009 RVA: 0x008EFDB5 File Offset: 0x008EDFB5
		protected override string OptionTextLengthLimitKey
		{
			get
			{
				return "mobile_lookupfieldoptiontextlimit";
			}
		}

		// Token: 0x1700704E RID: 28750
		// (get) Token: 0x0601770A RID: 96010 RVA: 0x008EFDBC File Offset: 0x008EDFBC
		protected override string DisplaySelectionNumberLimitKey
		{
			get
			{
				return "mobile_multilookup_displaylimitforselectedlookups";
			}
		}

		// Token: 0x1700704F RID: 28751
		// (get) Token: 0x0601770B RID: 96011 RVA: 0x008EFDC3 File Offset: 0x008EDFC3
		public override int OptionCount
		{
			get
			{
				if (this.LookupListItems != null)
				{
					return this.LookupListItems.Count;
				}
				return 0;
			}
		}

		// Token: 0x0601770C RID: 96012 RVA: 0x008EFDDA File Offset: 0x008EDFDA
		protected override Control CreateControlForDisplay()
		{
			if (this.LookupField != null && (this.LookupField is SPFieldDateTime || this.LookupField is SPFieldNumber))
			{
				return this.CreateControlForView();
			}
			return base.CreateControlForDisplay();
		}

		// Token: 0x0601770D RID: 96013 RVA: 0x008EFE0C File Offset: 0x008EE00C
		protected override Control CreateControlForView()
		{
			SPFieldLookup spfieldLookup = this.Field as SPFieldLookup;
			if (spfieldLookup != null && this.ItemFieldValue != null)
			{
				int num = 0;
				if (this.NeedEllipsisRendering)
				{
					num = this.TextLengthLimit;
				}
				string fieldValueAsText = spfieldLookup.GetFieldValueAsText(this.ItemFieldValue);
				this.LabelControl.Text = SPMobileUtility.GetEllipsisString(fieldValueAsText, num);
				return this.LabelControl;
			}
			return base.CreateControlForView();
		}

		// Token: 0x0601770E RID: 96014 RVA: 0x008EFE70 File Offset: 0x008EE070
		protected override Control CreateChoiceControl()
		{
			if (this.LookupListItems == null)
			{
				return null;
			}
			base.SelectType = SPMobileBaseChoiceField.ListSelectType.DropDown;
			this.SelectionListControl.Items.Clear();
			int num = 0;
			foreach (object obj in this.LookupListItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (base.OptionNumberLimit > 0 && num++ >= base.OptionNumberLimit)
				{
					break;
				}
				object obj2 = splistItem[this.LookupField.InternalName];
				string fieldValueAsText = this.LookupField.GetFieldValueAsText(obj2);
				string ellipsisString = SPMobileUtility.GetEllipsisString(fieldValueAsText, base.OptionTextLengthLimit);
				string text = Convert.ToString(splistItem.ID, CultureInfo.InvariantCulture);
				ListItem listItem = new ListItem(SPHttpUtility.HtmlEncode(ellipsisString), text);
				if (!this.Page.IsPostBack)
				{
					listItem.Selected = splistItem.ID.Equals(this.LookupId);
				}
				this.SelectionListControl.Items.Add(listItem);
			}
			if (!base.Required)
			{
				ListItem noneOption = this.NoneOption;
				this.SelectionListControl.Items.Insert(0, noneOption);
			}
			return this.SelectionListControl;
		}

		// Token: 0x17007050 RID: 28752
		// (get) Token: 0x0601770F RID: 96015 RVA: 0x008EFFC0 File Offset: 0x008EE1C0
		internal ListItem NoneOption
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = Convert.ToString(0, invariantCulture);
				string text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "LookupFieldNoneOption", new object[0]);
				text2 = SPMobileUtility.GetEllipsisString(text2, base.OptionTextLengthLimit);
				return new ListItem(SPHttpUtility.HtmlEncode(text2), text);
			}
		}

		// Token: 0x17007051 RID: 28753
		// (get) Token: 0x06017710 RID: 96016 RVA: 0x008F000C File Offset: 0x008EE20C
		internal SPListItemCollection LookupListItems
		{
			get
			{
				if (this.m_lookupListItems == null && this.LookupField != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<FieldRef Name='Title'/>");
					stringBuilder.Append("<FieldRef Name='ID'/>");
					stringBuilder.Append("<FieldRef Name='" + this.LookupField.InternalName + "'/>");
					SPQuery spquery = new SPQuery();
					spquery.RowLimit = (uint)SPMobileUtility.GetRowLimit(this.Web);
					spquery.ViewFields = stringBuilder.ToString();
					spquery.Query = "<OrderBy><FieldRef Name='" + this.LookupField.InternalName + "'/></OrderBy>";
					this.m_lookupListItems = this.LookupList.GetItems(spquery);
				}
				return this.m_lookupListItems;
			}
		}

		// Token: 0x17007052 RID: 28754
		// (get) Token: 0x06017711 RID: 96017 RVA: 0x008F00CC File Offset: 0x008EE2CC
		protected virtual SPList LookupList
		{
			get
			{
				if (this.m_LookupList == null)
				{
					SPFieldLookup spfieldLookup = this.Field as SPFieldLookup;
					if (spfieldLookup != null)
					{
						this.m_LookupList = SPMobileUtility.GetLookupList(spfieldLookup, this.Web);
					}
				}
				return this.m_LookupList;
			}
		}

		// Token: 0x17007053 RID: 28755
		// (get) Token: 0x06017712 RID: 96018 RVA: 0x008F0108 File Offset: 0x008EE308
		protected virtual SPField LookupField
		{
			get
			{
				if (this.m_LookupField == null)
				{
					SPFieldLookup spfieldLookup = this.Field as SPFieldLookup;
					if (spfieldLookup != null)
					{
						this.m_LookupField = SPMobileUtility.GetLookupField(spfieldLookup, this.Web);
					}
				}
				return this.m_LookupField;
			}
		}

		// Token: 0x17007054 RID: 28756
		// (get) Token: 0x06017713 RID: 96019 RVA: 0x008F0144 File Offset: 0x008EE344
		protected virtual int LookupId
		{
			get
			{
				if (this.m_LookupId == 0 && this.LookupFieldValue != null)
				{
					SPFieldLookupValue spfieldLookupValue = this.LookupFieldValue as SPFieldLookupValue;
					if (spfieldLookupValue != null)
					{
						this.m_LookupId = spfieldLookupValue.LookupId;
					}
				}
				return this.m_LookupId;
			}
		}

		// Token: 0x17007055 RID: 28757
		// (get) Token: 0x06017714 RID: 96020 RVA: 0x008F0182 File Offset: 0x008EE382
		protected virtual IList<int> LookupIds
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17007056 RID: 28758
		// (get) Token: 0x06017715 RID: 96021 RVA: 0x008F0188 File Offset: 0x008EE388
		protected virtual string LookupValue
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_LookupValue) && this.LookupFieldValue != null)
				{
					SPFieldLookupValue spfieldLookupValue = this.LookupFieldValue as SPFieldLookupValue;
					if (spfieldLookupValue != null)
					{
						this.m_LookupValue = spfieldLookupValue.LookupValue;
					}
				}
				return this.m_LookupValue;
			}
		}

		// Token: 0x17007057 RID: 28759
		// (get) Token: 0x06017716 RID: 96022 RVA: 0x008F01CC File Offset: 0x008EE3CC
		protected virtual object LookupFieldValue
		{
			get
			{
				if (this.m_LookupFieldValue == null)
				{
					string text = Convert.ToString(this.ItemFieldValue, CultureInfo.InvariantCulture);
					this.m_LookupFieldValue = this.Field.GetFieldValue(text);
				}
				return this.m_LookupFieldValue;
			}
		}

		// Token: 0x17007058 RID: 28760
		// (get) Token: 0x06017717 RID: 96023 RVA: 0x008F020C File Offset: 0x008EE40C
		internal override bool IsViewFilterField
		{
			get
			{
				if (this.LookupField != null)
				{
					SPMobileBaseFieldControl fieldRenderingMobileWebControl = this.LookupField.FieldRenderingMobileWebControl;
					fieldRenderingMobileWebControl.Field = this.LookupField;
					return fieldRenderingMobileWebControl.IsViewFilterField;
				}
				return false;
			}
		}

		// Token: 0x0400F1C0 RID: 61888
		private SPListItemCollection m_lookupListItems;

		// Token: 0x0400F1C1 RID: 61889
		private SPList m_LookupList;

		// Token: 0x0400F1C2 RID: 61890
		private SPField m_LookupField;

		// Token: 0x0400F1C3 RID: 61891
		private int m_LookupId;

		// Token: 0x0400F1C4 RID: 61892
		private string m_LookupValue;

		// Token: 0x0400F1C5 RID: 61893
		private object m_LookupFieldValue;
	}
}
