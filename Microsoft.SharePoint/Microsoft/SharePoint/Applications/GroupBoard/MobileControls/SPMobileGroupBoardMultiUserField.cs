using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034E7 RID: 13543
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal class SPMobileGroupBoardMultiUserField : SPMobileUserField
	{
		// Token: 0x1700A27F RID: 41599
		// (get) Token: 0x0601F95F RID: 129375 RVA: 0x00AF6CA4 File Offset: 0x00AF4EA4
		public override object Value
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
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

		// Token: 0x0601F960 RID: 129376 RVA: 0x00AF6D38 File Offset: 0x00AF4F38
		protected override MobileControl CreateChoiceControl()
		{
			if (this.ReadOnly)
			{
				return this.CreateControlForDisplay();
			}
			this.SelectionListControl.Items.Clear();
			this.SelectionListControl.SelectType = ListSelectType.CheckBox;
			int num = base.OptionNumberLimit;
			IList list = this.QueryEntities();
			int num2 = 0;
			while (num2 < list.Count && num2 < num)
			{
				object obj = list[num2];
				int num3 = 0;
				string text = null;
				SPUser spuser = obj as SPUser;
				if (spuser != null)
				{
					if (!spuser.LoginName.Equals("SHAREPOINT\\system"))
					{
						num3 = spuser.ID;
						text = spuser.Name;
					}
					else
					{
						num++;
					}
				}
				else
				{
					SPGroup spgroup = obj as SPGroup;
					if (spgroup != null)
					{
						num3 = spgroup.ID;
						text = spgroup.Name;
					}
				}
				string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
				string text2 = Convert.ToString(num3, CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(ellipsisString) && !string.IsNullOrEmpty(text2))
				{
					MobileListItem mobileListItem = new MobileListItem(ellipsisString, text2);
					if (this.LookupIds != null && !this.Page.IsPostBack)
					{
						mobileListItem.Selected = this.LookupIds.Contains(num3);
					}
					this.SelectionListControl.Items.Add(mobileListItem);
				}
				num2++;
			}
			return this.SelectionListControl;
		}

		// Token: 0x1700A280 RID: 41600
		// (get) Token: 0x0601F961 RID: 129377 RVA: 0x00AF6E7C File Offset: 0x00AF507C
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

		// Token: 0x04019E08 RID: 105992
		private List<int> m_lookupIds;
	}
}
