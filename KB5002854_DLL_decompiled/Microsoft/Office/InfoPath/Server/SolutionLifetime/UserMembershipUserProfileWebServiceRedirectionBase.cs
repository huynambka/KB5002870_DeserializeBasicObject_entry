using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class UserMembershipUserProfileWebServiceRedirectionBase : UserProfileWebServiceRedirectionBase
{
	protected static MembershipData MembershipDataFromMemberGroup(MemberGroup group)
	{
		MembershipData membershipData = new MembershipData();
		membershipData.DisplayName = group.DisplayName;
		membershipData.MemberGroupID = group.Id;
		membershipData.MailNickname = group.MailNickName;
		membershipData.Source = group.Source;
		membershipData.Url = group.Url;
		membershipData.MemberGroup = new MemberGroupData();
		membershipData.MemberGroup.SourceInternal = group.SourceInternal;
		membershipData.MemberGroup.SourceReference = group.SourceReference;
		return membershipData;
	}
}
