using System;
using System.Collections.Generic;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class GetCommonMembershipsWebServiceRedirection : UserMembershipUserProfileWebServiceRedirectionBase
{
	private const string GetCommonMembershipsSoapStart = "<GetCommonMembershipsResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetCommonMembershipsResult>";

	private const string GetCommonMembershipsSoapEnd = "</GetCommonMembershipsResult></GetCommonMembershipsResponse>";

	internal const string WebMethodName = "GetCommonMemberships";

	private XPathNavigator _inputSubDOM;

	protected override string SoapResponseStart => "<GetCommonMembershipsResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetCommonMembershipsResult>";

	protected override string SoapResponseEnd => "</GetCommonMembershipsResult></GetCommonMembershipsResponse>";

	internal GetCommonMembershipsWebServiceRedirection(XPathNavigator inputSubDOM)
	{
		_inputSubDOM = inputSubDOM;
	}

	private static MembershipData[] GetCommonMemberships(string accountName)
	{
		try
		{
			UserProfile userProfile = UserProfileWebServiceRedirectionBase.GetUserProfile(accountName);
			MemberGroup[] commonMemberships = userProfile.Memberships.GetCommonMemberships();
			List<MembershipData> list = new List<MembershipData>(commonMemberships.Length);
			MemberGroup[] array = commonMemberships;
			foreach (MemberGroup memberGroup in array)
			{
				list.Add(UserMembershipUserProfileWebServiceRedirectionBase.MembershipDataFromMemberGroup(memberGroup));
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
		MembershipData[] commonMemberships = GetCommonMemberships(text);
		XmlDocument xmlDocument = WebServiceRedirectionBase.SerializeData(commonMemberships);
		if (xmlDocument != null)
		{
			nodeList = xmlDocument.SelectNodes("/ArrayOfMembershipData/*");
		}
		return ConstructFakeSoapResponse(nodeList);
	}
}
