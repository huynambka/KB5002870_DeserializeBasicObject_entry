using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003596 RID: 13718
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WhereaboutsAddMembersField : UserField
	{
		// Token: 0x1700A3CB RID: 41931
		// (get) Token: 0x0601FE55 RID: 130645 RVA: 0x00B0DD80 File Offset: 0x00B0BF80
		public override object Value
		{
			get
			{
				string text = (string)base.Value;
				if (!string.IsNullOrEmpty(text))
				{
					SPFieldUserValueCollection spfieldUserValueCollection = new SPFieldUserValueCollection(this.Web, text);
					HashSet<SPFieldUserValue> usersHashSet = this.GetUsersHashSet(spfieldUserValueCollection);
					foreach (SPFieldUserValue spfieldUserValue in usersHashSet)
					{
						this.AddItem(spfieldUserValue);
					}
				}
				return text;
			}
		}

		// Token: 0x0601FE56 RID: 130646 RVA: 0x00B0DDFC File Offset: 0x00B0BFFC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page.IsPostBack && base.List.BaseTemplate == SPListTemplateType.Whereabouts)
			{
				SPFormContext formContext = base.ItemContext.FormContext;
				formContext.OnSaveHandler = (EventHandler)Delegate.Combine(formContext.OnSaveHandler, new EventHandler(this.HandleOnSave));
			}
		}

		// Token: 0x0601FE57 RID: 130647 RVA: 0x00B0DE5C File Offset: 0x00B0C05C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.Field == null)
			{
				return;
			}
			Control control = this.Parent.FindControl("WhereaboutsListField");
			if (control != null && base.List.BaseTemplate != SPListTemplateType.Whereabouts)
			{
				control.Visible = false;
				return;
			}
			SPFieldUser spfieldUser = (SPFieldUser)this.Field;
			spfieldUser.AllowMultipleValues = true;
			base.CreateChildControls();
		}

		// Token: 0x0601FE58 RID: 130648 RVA: 0x00B0DEBC File Offset: 0x00B0C0BC
		private HashSet<SPFieldUserValue> GetUsersHashSet(SPFieldUserValueCollection userValues)
		{
			HashSet<SPFieldUserValue> hashSet = new HashSet<SPFieldUserValue>();
			bool flag = false;
			foreach (SPFieldUserValue spfieldUserValue in userValues)
			{
				SPGroup byIDNoThrow = this.Web.SiteGroups.GetByIDNoThrow(spfieldUserValue.LookupId);
				if (byIDNoThrow == null)
				{
					if (spfieldUserValue.LookupId == -1)
					{
						SPUser byLoginNoThrow = this.Web.AllUsers.GetByLoginNoThrow(spfieldUserValue.LookupValue);
						if (byLoginNoThrow != null)
						{
							spfieldUserValue.LookupId = byLoginNoThrow.ID;
						}
					}
					hashSet.Add(spfieldUserValue);
					if (!flag && spfieldUserValue.LookupId != -1)
					{
						flag = true;
					}
				}
				else
				{
					if (!byIDNoThrow.CanCurrentUserViewMembership)
					{
						base.IsValid = false;
						base.ErrorMessage = SPResource.GetString("GroupMemberAccessDenied", new object[0]);
						break;
					}
					foreach (object obj in byIDNoThrow.Users)
					{
						SPUser spuser = (SPUser)obj;
						SPFieldUserValue spfieldUserValue2 = new SPFieldUserValue(this.Web, spuser.ID, spuser.LoginName);
						hashSet.Add(spfieldUserValue2);
						if (!flag && spfieldUserValue2.LookupId != -1)
						{
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				SPQuery spquery = new SPQuery();
				spquery.RowLimit = Math.Min((uint)hashSet.Count, this.Web.Site.WebApplication.MaxItemsPerThrottledOperation);
				spquery.ViewFields = "<FieldRef Name=\"Name\"/>";
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<Where>");
				stringBuilder.Append("<In>");
				stringBuilder.Append("<FieldRef Name=\"Name\" LookupId=\"TRUE\"/>");
				stringBuilder.Append("<Values>");
				foreach (SPFieldUserValue spfieldUserValue3 in hashSet)
				{
					if (spfieldUserValue3.LookupId != -1)
					{
						stringBuilder.Append("<Value Type=\"Integer\">" + spfieldUserValue3.LookupId.ToString(CultureInfo.InvariantCulture) + "</Value>");
					}
				}
				stringBuilder.Append("</Values>");
				stringBuilder.Append("</In>");
				stringBuilder.Append("</Where>");
				spquery.Query = stringBuilder.ToString();
				SPListItemCollection items = base.List.GetItems(spquery);
				foreach (object obj2 in items)
				{
					SPListItem splistItem = (SPListItem)obj2;
					string text = splistItem["Name"].ToString();
					int num = int.Parse(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
					SPFieldUserValue spfieldUserValue4 = null;
					foreach (SPFieldUserValue spfieldUserValue5 in hashSet)
					{
						if (spfieldUserValue5.LookupId == num)
						{
							spfieldUserValue4 = spfieldUserValue5;
							break;
						}
					}
					hashSet.Remove(spfieldUserValue4);
				}
			}
			return hashSet;
		}

		// Token: 0x0601FE59 RID: 130649 RVA: 0x00B0E260 File Offset: 0x00B0C460
		private void AddItem(SPFieldUserValue userValue)
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			GroupBoardUtility.GetWAChoices(ref empty, ref empty2, ref empty3);
			SPListItem splistItem = base.List.AddItem();
			splistItem["Title"] = ((userValue.User == null) ? userValue.LookupValue : userValue.User.Name);
			splistItem["Name"] = userValue.LookupId.ToString(CultureInfo.InvariantCulture) + ";#" + userValue.LookupValue;
			splistItem["Whereabout"] = empty;
			splistItem["From"] = null;
			splistItem["Until"] = null;
			splistItem["GoFromHome"] = 0;
			splistItem["GoingHome"] = 0;
			splistItem["MyWhereabout1"] = SPResource.GetString("WAMyWhereabout1FieldDefaultValue", new object[0]);
			splistItem["MyWhereabout2"] = SPResource.GetString("WAMyWhereabout2FieldDefaultValue", new object[0]);
			splistItem.Update();
		}

		// Token: 0x0601FE5A RID: 130650 RVA: 0x00B0E36D File Offset: 0x00B0C56D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected void HandleOnSave(object sender, EventArgs e)
		{
		}
	}
}
