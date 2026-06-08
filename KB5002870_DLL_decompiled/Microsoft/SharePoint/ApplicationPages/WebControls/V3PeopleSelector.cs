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

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class V3PeopleSelector : PeopleEditor
{
	private const string PEOPLE_SCRIPT_RESOLVED = "\r\nvar sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(2,'{0}');\r\nif (sel) sel.onPeopleUpdated(); ";

	private const string PEOPLE_SCRIPT_ONLOAD = "\r\nfunction _Init_{0}(){{\r\n  new SP.UI.ApplicationPages.V3PeopleSelector(document.getElementById('{0}'),'{1}');\r\n}} \r\nExecuteOrDelayUntilScriptLoaded(_Init_{0}, '{2}');";

	public string ScopeKey { get; set; }

	private int GetInitialUserId()
	{
		int? num = SPRequestParameterUtility.TryGetValue<int?>(Context.Request, "AccountId");
		if (num.HasValue)
		{
			return num.Value;
		}
		return SPContext.Current.Web.CurrentUser?.ID ?? (-1);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!Page.IsPostBack)
		{
			int initialUserId = GetInitialUserId();
			if (initialUserId != -1)
			{
				IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUtility.GetPrincipalInfoByIds(SPContext.Current.Web, new List<int> { initialUserId });
				SPPrincipalInfo sPPrincipalInfo = principalInfoByIds[initialUserId];
				if (sPPrincipalInfo != null)
				{
					UpdateEntities(new ArrayList { PeopleEditor.ConvertPrincipalInfoToPickerEntity(sPPrincipalInfo) });
				}
			}
		}
		else if (SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.SPCalendarView")) is SPCalendarView sPCalendarView && sPCalendarView.ViewType != "weekgroup" && sPCalendarView.ViewType != "daygroup" && base.ResolvedEntities.Count > 0)
		{
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			PickerEntity pickerEntity = SelectSingleEntity(currentUser);
			if ((string)pickerEntity.EntityData["PrincipalType"] == "SharePointGroup")
			{
				int id = Convert.ToInt32(pickerEntity.EntityData["SPGroupID"], CultureInfo.InvariantCulture);
				SPGroup byIDNoThrow = SPContext.Current.Web.SiteGroups.GetByIDNoThrow(id);
				if (byIDNoThrow.ContainsCurrentUser)
				{
					SelectUser(currentUser.ID);
				}
				else if (byIDNoThrow.CanCurrentUserViewMembership && byIDNoThrow.Users.Count > 0)
				{
					SelectUser(byIDNoThrow.Users[0].ID);
				}
				else
				{
					UpdateEntities(new ArrayList());
				}
			}
			else if (pickerEntity.EntityData.ContainsKey("SPUserID"))
			{
				int userId = Convert.ToInt32(pickerEntity.EntityData["SPUserID"], CultureInfo.InvariantCulture);
				SelectUser(userId);
			}
			else
			{
				UpdateEntities(new ArrayList());
			}
		}
		base.AfterCallbackClientScript = string.Format(CultureInfo.InvariantCulture, "\r\nvar sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(2,'{0}');\r\nif (sel) sel.onPeopleUpdated(); ", new object[1] { ScopeKey });
		base.OnPreRender(e);
		base.DownLevelTextBox.TextMode = ((base.Rows != 1) ? TextBoxMode.MultiLine : TextBoxMode.SingleLine);
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(V3PeopleSelector), "PEOPLE_SCRIPT_ONLOAD" + ClientID, string.Format(CultureInfo.InvariantCulture, "\r\nfunction _Init_{0}(){{\r\n  new SP.UI.ApplicationPages.V3PeopleSelector(document.getElementById('{0}'),'{1}');\r\n}} \r\nExecuteOrDelayUntilScriptLoaded(_Init_{0}, '{2}');", new object[3] { ClientID, ScopeKey, "SP.UI.ApplicationPages.Calendar.js" }));
	}

	private PickerEntity SelectSingleEntity(SPUser currentUser)
	{
		foreach (PickerEntity resolvedEntity in base.ResolvedEntities)
		{
			if (resolvedEntity.EntityData.ContainsKey("SPUserID"))
			{
				int num = Convert.ToInt32(resolvedEntity.EntityData["SPUserID"], CultureInfo.InvariantCulture);
				if (currentUser != null && currentUser.ID == num)
				{
					return resolvedEntity;
				}
			}
		}
		return (PickerEntity)base.ResolvedEntities[0];
	}

	private void SelectUser(int userId)
	{
		IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUtility.GetPrincipalInfoByIds(SPContext.Current.Web, new List<int> { userId });
		SPPrincipalInfo sPPrincipalInfo = principalInfoByIds[userId];
		if (sPPrincipalInfo != null)
		{
			PickerEntity value = PeopleEditor.ConvertPrincipalInfoToPickerEntity(sPPrincipalInfo);
			UpdateEntities(new ArrayList { value });
		}
	}
}
