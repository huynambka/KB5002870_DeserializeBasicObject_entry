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
	// Token: 0x02002613 RID: 9747
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileMultiUserField : SPMobileUserField
	{
		// Token: 0x06017BAB RID: 97195 RVA: 0x00901DB4 File Offset: 0x008FFFB4
		protected override MobileControl CreateChoiceControl()
		{
			this.SelectionListControl.Items.Clear();
			this.SelectionListControl.SelectType = ListSelectType.CheckBox;
			int num = 0;
			foreach (int num2 in base.EntityDictionary.Keys)
			{
				if (base.OptionNumberLimit > 0 && num++ >= base.OptionNumberLimit)
				{
					break;
				}
				string text = base.EntityDictionary[num2];
				string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
				string text2 = Convert.ToString(num2, CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(ellipsisString) && !string.IsNullOrEmpty(text2))
				{
					MobileListItem mobileListItem = new MobileListItem(ellipsisString, text2);
					if (this.LookupIds != null && !this.Page.IsPostBack)
					{
						mobileListItem.Selected = this.LookupIds.Contains(num2);
					}
					this.SelectionListControl.Items.Add(mobileListItem);
				}
			}
			return this.SelectionListControl;
		}

		// Token: 0x17007264 RID: 29284
		// (get) Token: 0x06017BAC RID: 97196 RVA: 0x00901EC8 File Offset: 0x009000C8
		public override object Value
		{
			get
			{
				SPFieldUserValueCollection spfieldUserValueCollection = new SPFieldUserValueCollection();
				foreach (object obj in this.SelectionListControl.Items)
				{
					MobileListItem mobileListItem = (MobileListItem)obj;
					if (mobileListItem.Selected)
					{
						spfieldUserValueCollection.Add(new SPFieldUserValue(this.Web)
						{
							LookupId = Convert.ToInt32(mobileListItem.Value, CultureInfo.InvariantCulture)
						});
					}
				}
				return spfieldUserValueCollection;
			}
		}

		// Token: 0x17007265 RID: 29285
		// (get) Token: 0x06017BAD RID: 97197 RVA: 0x00901F5C File Offset: 0x0090015C
		protected override IList<int> LookupIds
		{
			get
			{
				SPFieldUserValueCollection spfieldUserValueCollection = this.ItemFieldValue as SPFieldUserValueCollection;
				if (spfieldUserValueCollection == null)
				{
					return null;
				}
				this.m_lookupIds = new List<int>(spfieldUserValueCollection.Count);
				for (int i = 0; i < spfieldUserValueCollection.Count; i++)
				{
					this.m_lookupIds.Add(spfieldUserValueCollection[i].LookupId);
				}
				return this.m_lookupIds;
			}
		}

		// Token: 0x0400F2C7 RID: 62151
		private List<int> m_lookupIds;
	}
}
