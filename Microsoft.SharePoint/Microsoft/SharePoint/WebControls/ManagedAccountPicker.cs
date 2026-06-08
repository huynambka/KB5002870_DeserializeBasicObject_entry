using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022E7 RID: 8935
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ManagedAccountPicker : DropDownList
	{
		// Token: 0x17006854 RID: 26708
		// (get) Token: 0x06015E58 RID: 89688 RVA: 0x00861F67 File Offset: 0x00860167
		public SPManagedAccount ManagedAccount
		{
			get
			{
				return this.m_idToObjectMap[this.SelectedValue];
			}
		}

		// Token: 0x06015E59 RID: 89689 RVA: 0x00861F7C File Offset: 0x0086017C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			SPFarmManagedAccountCollection spfarmManagedAccountCollection = new SPFarmManagedAccountCollection(SPFarm.Local);
			SortedList sortedList = new SortedList();
			foreach (SPManagedAccount spmanagedAccount in spfarmManagedAccountCollection)
			{
				string username = spmanagedAccount.Username;
				sortedList.Add(username.ToLower(CultureInfo.InvariantCulture), username);
				this.m_idToObjectMap[username] = spmanagedAccount;
			}
			foreach (object obj in sortedList.GetValueList())
			{
				string text = (string)obj;
				this.Items.Add(new ListItem(text));
			}
		}

		// Token: 0x06015E5A RID: 89690 RVA: 0x0086205C File Offset: 0x0086025C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.DoesUserHavePermissions)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(SPResource.GetString("ManagedAccountPickerTitle", new object[0])));
				base.Render(writer);
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-descriptiontext");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PeoplePickerNoPermission", new object[0])));
			writer.RenderEndTag();
		}

		// Token: 0x17006855 RID: 26709
		// (get) Token: 0x06015E5B RID: 89691 RVA: 0x008620CC File Offset: 0x008602CC
		private bool DoesUserHavePermissions
		{
			get
			{
				return SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo);
			}
		}

		// Token: 0x0400E0BE RID: 57534
		private Dictionary<string, SPManagedAccount> m_idToObjectMap = new Dictionary<string, SPManagedAccount>();
	}
}
