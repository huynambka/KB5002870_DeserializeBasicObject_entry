using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F83 RID: 3971
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static class PeopleEditorEntityDataKeys
	{
		// Token: 0x04005D09 RID: 23817
		public static readonly string AccountName = PeopleEditor.PeopleInfo.AccountName;

		// Token: 0x04005D0A RID: 23818
		public static readonly string DisplayName = PeopleEditor.PeopleInfo.DisplayName;

		// Token: 0x04005D0B RID: 23819
		public static readonly string Department = PeopleEditor.PeopleInfo.Department;

		// Token: 0x04005D0C RID: 23820
		public static readonly string Email = PeopleEditor.PeopleInfo.Email;

		// Token: 0x04005D0D RID: 23821
		public static readonly string UserId = PeopleEditor.PeopleInfo.SPUserId;

		// Token: 0x04005D0E RID: 23822
		public static readonly string SharePointGroupId = PeopleEditor.PeopleInfo.SPGroupId;

		// Token: 0x04005D0F RID: 23823
		public static readonly string SIPAddress = PeopleEditor.PeopleInfo.SIPAddress;

		// Token: 0x04005D10 RID: 23824
		public static readonly string PrincipalType = PeopleEditor.PeopleInfo.PrincipalType;

		// Token: 0x04005D11 RID: 23825
		public static readonly string MobilePhone = PeopleEditor.PeopleInfo.MobilePhone;

		// Token: 0x04005D12 RID: 23826
		public static readonly string JobTitle = PeopleEditor.PeopleInfo.JobTitle;

		// Token: 0x04005D13 RID: 23827
		public static readonly string WorkPhone = PeopleEditor.PeopleInfo.WorkPhone;

		// Token: 0x04005D14 RID: 23828
		public static readonly string Location = PeopleEditor.PeopleInfo.Location;

		// Token: 0x04005D15 RID: 23829
		public static readonly string OtherMails = PeopleEditor.PeopleInfo.OtherMails;

		// Token: 0x04005D16 RID: 23830
		internal static string[] arrStrDataKeys = new string[]
		{
			PeopleEditorEntityDataKeys.AccountName,
			PeopleEditorEntityDataKeys.DisplayName,
			PeopleEditorEntityDataKeys.Department,
			PeopleEditorEntityDataKeys.Email,
			PeopleEditorEntityDataKeys.UserId,
			PeopleEditorEntityDataKeys.SharePointGroupId,
			PeopleEditorEntityDataKeys.SIPAddress,
			PeopleEditorEntityDataKeys.PrincipalType,
			PeopleEditorEntityDataKeys.MobilePhone,
			PeopleEditorEntityDataKeys.JobTitle,
			PeopleEditorEntityDataKeys.WorkPhone,
			PeopleEditorEntityDataKeys.Location,
			PeopleEditorEntityDataKeys.OtherMails
		};
	}
}
