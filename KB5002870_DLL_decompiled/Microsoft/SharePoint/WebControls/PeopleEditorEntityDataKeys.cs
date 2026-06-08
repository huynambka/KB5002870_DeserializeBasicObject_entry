using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public static class PeopleEditorEntityDataKeys
{
	public static readonly string AccountName = PeopleEditor.PeopleInfo.AccountName;

	public static readonly string DisplayName = PeopleEditor.PeopleInfo.DisplayName;

	public static readonly string Department = PeopleEditor.PeopleInfo.Department;

	public static readonly string Email = PeopleEditor.PeopleInfo.Email;

	public static readonly string UserId = PeopleEditor.PeopleInfo.SPUserId;

	public static readonly string SharePointGroupId = PeopleEditor.PeopleInfo.SPGroupId;

	public static readonly string SIPAddress = PeopleEditor.PeopleInfo.SIPAddress;

	public static readonly string PrincipalType = PeopleEditor.PeopleInfo.PrincipalType;

	public static readonly string MobilePhone = PeopleEditor.PeopleInfo.MobilePhone;

	public static readonly string JobTitle = PeopleEditor.PeopleInfo.JobTitle;

	public static readonly string WorkPhone = PeopleEditor.PeopleInfo.WorkPhone;

	public static readonly string Location = PeopleEditor.PeopleInfo.Location;

	public static readonly string OtherMails = PeopleEditor.PeopleInfo.OtherMails;

	internal static string[] arrStrDataKeys = new string[13]
	{
		AccountName, DisplayName, Department, Email, UserId, SharePointGroupId, SIPAddress, PrincipalType, MobilePhone, JobTitle,
		WorkPhone, Location, OtherMails
	};
}
