using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025F1 RID: 9713
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLookupField : SPMobileChoiceField
	{
		// Token: 0x170071E7 RID: 29159
		// (get) Token: 0x06017AAF RID: 96943 RVA: 0x008FE5A8 File Offset: 0x008FC7A8
		protected override string OptionNumberLimitKey
		{
			get
			{
				return "mobile_lookupfieldoptionnumberlimit";
			}
		}

		// Token: 0x170071E8 RID: 29160
		// (get) Token: 0x06017AB0 RID: 96944 RVA: 0x008FE5AF File Offset: 0x008FC7AF
		protected override string OptionTextLengthLimitKey
		{
			get
			{
				return "mobile_lookupfieldoptiontextlimit";
			}
		}

		// Token: 0x170071E9 RID: 29161
		// (get) Token: 0x06017AB1 RID: 96945 RVA: 0x008FE5B6 File Offset: 0x008FC7B6
		protected override string DisplaySelectionNumberLimitKey
		{
			get
			{
				return "mobile_multilookup_displaylimitforselectedlookups";
			}
		}

		// Token: 0x170071EA RID: 29162
		// (get) Token: 0x06017AB2 RID: 96946 RVA: 0x008FE5BD File Offset: 0x008FC7BD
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

		// Token: 0x06017AB3 RID: 96947 RVA: 0x008FE5D4 File Offset: 0x008FC7D4
		protected override MobileControl CreateControlForDisplay()
		{
			if (this.LookupField != null && (this.LookupField is SPFieldDateTime || this.LookupField is SPFieldNumber))
			{
				return this.CreateControlForView();
			}
			return base.CreateControlForDisplay();
		}

		// Token: 0x06017AB4 RID: 96948 RVA: 0x008FE608 File Offset: 0x008FC808
		protected override MobileControl CreateControlForView()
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

		// Token: 0x06017AB5 RID: 96949 RVA: 0x008FE66C File Offset: 0x008FC86C
		protected override MobileControl CreateChoiceControl()
		{
			if (this.LookupListItems == null)
			{
				return null;
			}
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
				MobileListItem mobileListItem = new MobileListItem(ellipsisString, text);
				if (!this.Page.IsPostBack)
				{
					mobileListItem.Selected = splistItem.ID.Equals(this.LookupId);
				}
				this.SelectionListControl.Items.Add(mobileListItem);
			}
			if (!base.Required)
			{
				MobileListItem noneOption = this.NoneOption;
				this.SelectionListControl.Items.Insert(0, noneOption);
			}
			return this.SelectionListControl;
		}

		// Token: 0x170071EB RID: 29163
		// (get) Token: 0x06017AB6 RID: 96950 RVA: 0x008FE7B0 File Offset: 0x008FC9B0
		internal MobileListItem NoneOption
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = Convert.ToString(0, invariantCulture);
				string text2 = SPResource.GetString("LookupFieldNoneOption", new object[0]);
				text2 = SPMobileUtility.GetEllipsisString(text2, base.OptionTextLengthLimit);
				return new MobileListItem(text2, text);
			}
		}

		// Token: 0x170071EC RID: 29164
		// (get) Token: 0x06017AB7 RID: 96951 RVA: 0x008FE7F0 File Offset: 0x008FC9F0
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

		// Token: 0x170071ED RID: 29165
		// (get) Token: 0x06017AB8 RID: 96952 RVA: 0x008FE8B0 File Offset: 0x008FCAB0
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

		// Token: 0x170071EE RID: 29166
		// (get) Token: 0x06017AB9 RID: 96953 RVA: 0x008FE8EC File Offset: 0x008FCAEC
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

		// Token: 0x170071EF RID: 29167
		// (get) Token: 0x06017ABA RID: 96954 RVA: 0x008FE928 File Offset: 0x008FCB28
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

		// Token: 0x170071F0 RID: 29168
		// (get) Token: 0x06017ABB RID: 96955 RVA: 0x008FE966 File Offset: 0x008FCB66
		protected virtual IList<int> LookupIds
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170071F1 RID: 29169
		// (get) Token: 0x06017ABC RID: 96956 RVA: 0x008FE96C File Offset: 0x008FCB6C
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

		// Token: 0x170071F2 RID: 29170
		// (get) Token: 0x06017ABD RID: 96957 RVA: 0x008FE9B0 File Offset: 0x008FCBB0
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

		// Token: 0x170071F3 RID: 29171
		// (get) Token: 0x06017ABE RID: 96958 RVA: 0x008FE9F0 File Offset: 0x008FCBF0
		internal override bool IsViewFilterField
		{
			get
			{
				if (this.LookupField != null)
				{
					SPMobileBaseFieldControl fieldRenderingMobileControl = this.LookupField.FieldRenderingMobileControl;
					fieldRenderingMobileControl.Field = this.LookupField;
					return fieldRenderingMobileControl.IsViewFilterField;
				}
				return false;
			}
		}

		// Token: 0x0400F297 RID: 62103
		private SPListItemCollection m_lookupListItems;

		// Token: 0x0400F298 RID: 62104
		private SPList m_LookupList;

		// Token: 0x0400F299 RID: 62105
		private SPField m_LookupField;

		// Token: 0x0400F29A RID: 62106
		private int m_LookupId;

		// Token: 0x0400F29B RID: 62107
		private string m_LookupValue;

		// Token: 0x0400F29C RID: 62108
		private object m_LookupFieldValue;
	}
}
