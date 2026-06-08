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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WhereaboutsAddMembersField : UserField
{
	public override object Value
	{
		get
		{
			string text = (string)base.Value;
			if (!string.IsNullOrEmpty(text))
			{
				SPFieldUserValueCollection userValues = new SPFieldUserValueCollection(Web, text);
				HashSet<SPFieldUserValue> usersHashSet = GetUsersHashSet(userValues);
				foreach (SPFieldUserValue item in usersHashSet)
				{
					AddItem(item);
				}
			}
			return text;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Page.IsPostBack && base.List.BaseTemplate == SPListTemplateType.Whereabouts)
		{
			SPFormContext formContext = base.ItemContext.FormContext;
			formContext.OnSaveHandler = (EventHandler)Delegate.Combine(formContext.OnSaveHandler, new EventHandler(HandleOnSave));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (Field != null)
		{
			Control control = Parent.FindControl("WhereaboutsListField");
			if (control != null && base.List.BaseTemplate != SPListTemplateType.Whereabouts)
			{
				control.Visible = false;
				return;
			}
			SPFieldUser sPFieldUser = (SPFieldUser)Field;
			sPFieldUser.AllowMultipleValues = true;
			base.CreateChildControls();
		}
	}

	private HashSet<SPFieldUserValue> GetUsersHashSet(SPFieldUserValueCollection userValues)
	{
		HashSet<SPFieldUserValue> hashSet = new HashSet<SPFieldUserValue>();
		bool flag = false;
		foreach (SPFieldUserValue userValue in userValues)
		{
			SPGroup byIDNoThrow = Web.SiteGroups.GetByIDNoThrow(userValue.LookupId);
			if (byIDNoThrow == null)
			{
				if (userValue.LookupId == -1)
				{
					SPUser byLoginNoThrow = Web.AllUsers.GetByLoginNoThrow(userValue.LookupValue);
					if (byLoginNoThrow != null)
					{
						userValue.LookupId = byLoginNoThrow.ID;
					}
				}
				hashSet.Add(userValue);
				if (!flag && userValue.LookupId != -1)
				{
					flag = true;
				}
				continue;
			}
			if (!byIDNoThrow.CanCurrentUserViewMembership)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("GroupMemberAccessDenied");
				break;
			}
			foreach (SPUser user in byIDNoThrow.Users)
			{
				SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(Web, user.ID, user.LoginName);
				hashSet.Add(sPFieldUserValue);
				if (!flag && sPFieldUserValue.LookupId != -1)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.RowLimit = Math.Min((uint)hashSet.Count, Web.Site.WebApplication.MaxItemsPerThrottledOperation);
			sPQuery.ViewFields = "<FieldRef Name=\"Name\"/>";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where>");
			stringBuilder.Append("<In>");
			stringBuilder.Append("<FieldRef Name=\"Name\" LookupId=\"TRUE\"/>");
			stringBuilder.Append("<Values>");
			foreach (SPFieldUserValue item2 in hashSet)
			{
				if (item2.LookupId != -1)
				{
					stringBuilder.Append("<Value Type=\"Integer\">" + item2.LookupId.ToString(CultureInfo.InvariantCulture) + "</Value>");
				}
			}
			stringBuilder.Append("</Values>");
			stringBuilder.Append("</In>");
			stringBuilder.Append("</Where>");
			sPQuery.Query = stringBuilder.ToString();
			SPListItemCollection items = base.List.GetItems(sPQuery);
			foreach (SPListItem item3 in items)
			{
				string text = item3["Name"].ToString();
				int num = int.Parse(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
				SPFieldUserValue item = null;
				foreach (SPFieldUserValue item4 in hashSet)
				{
					if (item4.LookupId == num)
					{
						item = item4;
						break;
					}
				}
				hashSet.Remove(item);
			}
		}
		return hashSet;
	}

	private void AddItem(SPFieldUserValue userValue)
	{
		string stIn = string.Empty;
		string stOOF = string.Empty;
		string stHome = string.Empty;
		GroupBoardUtility.GetWAChoices(ref stIn, ref stOOF, ref stHome);
		SPListItem sPListItem = base.List.AddItem();
		sPListItem["Title"] = ((userValue.User == null) ? userValue.LookupValue : userValue.User.Name);
		sPListItem["Name"] = userValue.LookupId.ToString(CultureInfo.InvariantCulture) + ";#" + userValue.LookupValue;
		sPListItem["Whereabout"] = stIn;
		sPListItem["From"] = null;
		sPListItem["Until"] = null;
		sPListItem["GoFromHome"] = 0;
		sPListItem["GoingHome"] = 0;
		sPListItem["MyWhereabout1"] = SPResource.GetString("WAMyWhereabout1FieldDefaultValue");
		sPListItem["MyWhereabout2"] = SPResource.GetString("WAMyWhereabout2FieldDefaultValue");
		sPListItem.Update();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected void HandleOnSave(object sender, EventArgs e)
	{
	}
}
