using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000D69 RID: 3433
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class V3PeopleSelector : PeopleEditor
	{
		// Token: 0x17002C6C RID: 11372
		// (get) Token: 0x060093F2 RID: 37874 RVA: 0x003F8A07 File Offset: 0x003F6C07
		// (set) Token: 0x060093F3 RID: 37875 RVA: 0x003F8A0F File Offset: 0x003F6C0F
		public string ScopeKey { get; set; }

		// Token: 0x060093F4 RID: 37876 RVA: 0x003F8A18 File Offset: 0x003F6C18
		private int GetInitialUserId()
		{
			int? num = SPRequestParameterUtility.TryGetValue<int?>(this.Context.Request, "AccountId");
			if (num != null)
			{
				return num.Value;
			}
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser == null)
			{
				return -1;
			}
			return currentUser.ID;
		}

		// Token: 0x060093F5 RID: 37877 RVA: 0x003F8A68 File Offset: 0x003F6C68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (!this.Page.IsPostBack)
			{
				int initialUserId = this.GetInitialUserId();
				if (initialUserId != -1)
				{
					IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUtility.GetPrincipalInfoByIds(SPContext.Current.Web, new List<int> { initialUserId });
					SPPrincipalInfo spprincipalInfo = principalInfoByIds[initialUserId];
					if (spprincipalInfo != null)
					{
						base.UpdateEntities(new ArrayList { PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo) });
					}
				}
			}
			else
			{
				SPCalendarView spcalendarView = SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.SPCalendarView")) as SPCalendarView;
				if (spcalendarView != null && spcalendarView.ViewType != "weekgroup" && spcalendarView.ViewType != "daygroup" && base.ResolvedEntities.Count > 0)
				{
					SPUser currentUser = SPContext.Current.Web.CurrentUser;
					PickerEntity pickerEntity = this.SelectSingleEntity(currentUser);
					if ((string)pickerEntity.EntityData["PrincipalType"] == "SharePointGroup")
					{
						int num = Convert.ToInt32(pickerEntity.EntityData["SPGroupID"], CultureInfo.InvariantCulture);
						SPGroup byIDNoThrow = SPContext.Current.Web.SiteGroups.GetByIDNoThrow(num);
						if (byIDNoThrow.ContainsCurrentUser)
						{
							this.SelectUser(currentUser.ID);
						}
						else if (byIDNoThrow.CanCurrentUserViewMembership && byIDNoThrow.Users.Count > 0)
						{
							this.SelectUser(byIDNoThrow.Users[0].ID);
						}
						else
						{
							base.UpdateEntities(new ArrayList());
						}
					}
					else if (pickerEntity.EntityData.ContainsKey("SPUserID"))
					{
						int num2 = Convert.ToInt32(pickerEntity.EntityData["SPUserID"], CultureInfo.InvariantCulture);
						this.SelectUser(num2);
					}
					else
					{
						base.UpdateEntities(new ArrayList());
					}
				}
			}
			base.AfterCallbackClientScript = string.Format(CultureInfo.InvariantCulture, "\r\nvar sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(2,'{0}');\r\nif (sel) sel.onPeopleUpdated(); ", new object[] { this.ScopeKey });
			base.OnPreRender(e);
			base.DownLevelTextBox.TextMode = ((base.Rows == 1) ? TextBoxMode.SingleLine : TextBoxMode.MultiLine);
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(V3PeopleSelector), "PEOPLE_SCRIPT_ONLOAD" + this.ClientID, string.Format(CultureInfo.InvariantCulture, "\r\nfunction _Init_{0}(){{\r\n  new SP.UI.ApplicationPages.V3PeopleSelector(document.getElementById('{0}'),'{1}');\r\n}} \r\nExecuteOrDelayUntilScriptLoaded(_Init_{0}, '{2}');", new object[] { this.ClientID, this.ScopeKey, "SP.UI.ApplicationPages.Calendar.js" }));
		}

		// Token: 0x060093F6 RID: 37878 RVA: 0x003F8CF0 File Offset: 0x003F6EF0
		private PickerEntity SelectSingleEntity(SPUser currentUser)
		{
			foreach (object obj in base.ResolvedEntities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				if (pickerEntity.EntityData.ContainsKey("SPUserID"))
				{
					int num = Convert.ToInt32(pickerEntity.EntityData["SPUserID"], CultureInfo.InvariantCulture);
					if (currentUser != null && currentUser.ID == num)
					{
						return pickerEntity;
					}
				}
			}
			return (PickerEntity)base.ResolvedEntities[0];
		}

		// Token: 0x060093F7 RID: 37879 RVA: 0x003F8D98 File Offset: 0x003F6F98
		private void SelectUser(int userId)
		{
			IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUtility.GetPrincipalInfoByIds(SPContext.Current.Web, new List<int> { userId });
			SPPrincipalInfo spprincipalInfo = principalInfoByIds[userId];
			if (spprincipalInfo != null)
			{
				PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
				base.UpdateEntities(new ArrayList { pickerEntity });
			}
		}

		// Token: 0x04005246 RID: 21062
		private const string PEOPLE_SCRIPT_RESOLVED = "\r\nvar sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(2,'{0}');\r\nif (sel) sel.onPeopleUpdated(); ";

		// Token: 0x04005247 RID: 21063
		private const string PEOPLE_SCRIPT_ONLOAD = "\r\nfunction _Init_{0}(){{\r\n  new SP.UI.ApplicationPages.V3PeopleSelector(document.getElementById('{0}'),'{1}');\r\n}} \r\nExecuteOrDelayUntilScriptLoaded(_Init_{0}, '{2}');";
	}
}
