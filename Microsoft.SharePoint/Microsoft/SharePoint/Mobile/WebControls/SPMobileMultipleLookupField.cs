using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002555 RID: 9557
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileMultipleLookupField : SPMobileLookupField
	{
		// Token: 0x06017719 RID: 96025 RVA: 0x008F024C File Offset: 0x008EE44C
		protected override Control CreateChoiceControl()
		{
			if (base.LookupListItems == null)
			{
				return null;
			}
			base.SelectType = SPMobileBaseChoiceField.ListSelectType.CheckBox;
			this.SelectionListControl.Items.Clear();
			int num = 0;
			foreach (object obj in base.LookupListItems)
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
				if (!this.Page.IsPostBack && this.LookupIds != null)
				{
					listItem.Selected = this.LookupIds.Contains(splistItem.ID);
				}
				this.SelectionListControl.Items.Add(listItem);
			}
			return this.SelectionListControl;
		}

		// Token: 0x17007059 RID: 28761
		// (get) Token: 0x0601771A RID: 96026 RVA: 0x008F037C File Offset: 0x008EE57C
		public override object Value
		{
			get
			{
				SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
				foreach (object obj in this.SelectionListControl.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						spfieldLookupValueCollection.Add(new SPFieldLookupValue
						{
							LookupId = Convert.ToInt32(listItem.Value, CultureInfo.InvariantCulture)
						});
					}
				}
				return spfieldLookupValueCollection;
			}
		}

		// Token: 0x1700705A RID: 28762
		// (get) Token: 0x0601771B RID: 96027 RVA: 0x008F0408 File Offset: 0x008EE608
		protected override IList<int> LookupIds
		{
			get
			{
				if (this.lookupIds == null)
				{
					SPFieldLookupValueCollection spfieldLookupValueCollection = this.LookupFieldValue as SPFieldLookupValueCollection;
					if (spfieldLookupValueCollection == null)
					{
						return null;
					}
					this.lookupIds = new List<int>(spfieldLookupValueCollection.Count);
					for (int i = 0; i < spfieldLookupValueCollection.Count; i++)
					{
						this.lookupIds.Add(spfieldLookupValueCollection[i].LookupId);
					}
				}
				return this.lookupIds;
			}
		}

		// Token: 0x0400F1C6 RID: 61894
		private List<int> lookupIds;
	}
}
