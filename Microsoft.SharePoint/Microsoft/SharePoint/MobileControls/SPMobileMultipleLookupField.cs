using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200260C RID: 9740
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileMultipleLookupField : SPMobileLookupField
	{
		// Token: 0x06017B58 RID: 97112 RVA: 0x009007D4 File Offset: 0x008FE9D4
		protected override MobileControl CreateChoiceControl()
		{
			if (base.LookupListItems == null)
			{
				return null;
			}
			this.SelectionListControl.Items.Clear();
			this.SelectionListControl.SelectType = ListSelectType.CheckBox;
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
				MobileListItem mobileListItem = new MobileListItem(ellipsisString, text);
				if (!this.Page.IsPostBack && this.LookupIds != null)
				{
					mobileListItem.Selected = this.LookupIds.Contains(splistItem.ID);
				}
				this.SelectionListControl.Items.Add(mobileListItem);
			}
			return this.SelectionListControl;
		}

		// Token: 0x17007230 RID: 29232
		// (get) Token: 0x06017B59 RID: 97113 RVA: 0x00900904 File Offset: 0x008FEB04
		public override object Value
		{
			get
			{
				SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
				foreach (object obj in this.SelectionListControl.Items)
				{
					MobileListItem mobileListItem = (MobileListItem)obj;
					if (mobileListItem.Selected)
					{
						spfieldLookupValueCollection.Add(new SPFieldLookupValue
						{
							LookupId = Convert.ToInt32(mobileListItem.Value, CultureInfo.InvariantCulture)
						});
					}
				}
				return spfieldLookupValueCollection;
			}
		}

		// Token: 0x17007231 RID: 29233
		// (get) Token: 0x06017B5A RID: 97114 RVA: 0x00900990 File Offset: 0x008FEB90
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

		// Token: 0x0400F2B6 RID: 62134
		private List<int> lookupIds;
	}
}
