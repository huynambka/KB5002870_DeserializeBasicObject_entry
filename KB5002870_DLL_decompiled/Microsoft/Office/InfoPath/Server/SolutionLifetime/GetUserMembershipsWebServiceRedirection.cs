using System;
using System.Collections.Generic;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class GetUserMembershipsWebServiceRedirection : UserMembershipUserProfileWebServiceRedirectionBase
{
	private const string GetUserMembershipsSoapStart = "<GetUserMembershipsResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetUserMembershipsResult>";

	private const string GetUserMembershipsSoapEnd = "</GetUserMembershipsResult></GetUserMembershipsResponse>";

	internal const string WebMethodName = "GetUserMemberships";

	private XPathNavigator _inputSubDOM;

	protected override string SoapResponseStart => "<GetUserMembershipsResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetUserMembershipsResult>";

	protected override string SoapResponseEnd => "</GetUserMembershipsResult></GetUserMembershipsResponse>";

	internal GetUserMembershipsWebServiceRedirection(XPathNavigator inputSubDOM)
	{
		_inputSubDOM = inputSubDOM;
	}

	private static MembershipData MembershipDataFromMembership(Membership membership, bool bCanGetPrivacy)
	{
		MembershipData membershipData = UserMembershipUserProfileWebServiceRedirectionBase.MembershipDataFromMemberGroup(membership.MembershipGroup);
		membershipData.Group = membership.Group;
		membershipData.ID = membership.ID;
		if (bCanGetPrivacy)
		{
			membershipData.Privacy = membership.PrivacyLevel;
		}
		return membershipData;
	}

	private static MembershipData[] GetUserMemberships(UserProfile objProfile)
	{
		try
		{
			bool bCanGetPrivacy = objProfile.IsSelf || objProfile.ProfileManager.IsProfileAdmin;
			Membership[] items = objProfile.Memberships.GetItems();
			List<MembershipData> list = new List<MembershipData>(items.Length);
			Membership[] array = items;
			foreach (Membership membership in array)
			{
				list.Add(MembershipDataFromMembership(membership, bCanGetPrivacy));
			}
			return list.ToArray();
		}
		catch (Exception)
		{
			throw;
		}
	}

	internal override XmlDocument Execute()
	{
		XPathNavigator xPathNavigator = _inputSubDOM.SelectSingleNode("//tns:accountName", InputDOMNamespaceManager);
		string text = xPathNavigator.Value;
		XmlNodeList nodeList = null;
		if (string.IsNullOrEmpty(text))
		{
			string text2 = null;
			text = ((!SPClaimUserUtility.TryGetClaimsUserNameFromIdentity(HttpContext.Current.User.Identity, ref text2)) ? HttpContext.Current.User.Identity.Name : text2);
		}
		UserProfile userProfile = UserProfileWebServiceRedirectionBase.GetUserProfile(text);
		MembershipData[] userMemberships = GetUserMemberships(userProfile);
		XmlDocument xmlDocument = WebServiceRedirectionBase.SerializeData(userMemberships);
		if (xmlDocument != null)
		{
			nodeList = xmlDocument.SelectNodes("/ArrayOfMembershipData/*");
		}
		return ConstructFakeSoapResponse(nodeList);
	}
}
