using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class GetUserProfileByNameWebServiceRedirection : UserProfileWebServiceRedirectionBase
{
	private const string GetUserProfileByNameSoapStart = "<GetUserProfileByNameResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetUserProfileByNameResult>";

	private const string GetUserProfileByNameSoapEnd = "</GetUserProfileByNameResult></GetUserProfileByNameResponse>";

	internal const string WebMethodName = "GetUserProfileByName";

	private XPathNavigator _inputSubDOM;

	protected override string SoapResponseStart => "<GetUserProfileByNameResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetUserProfileByNameResult>";

	protected override string SoapResponseEnd => "</GetUserProfileByNameResult></GetUserProfileByNameResponse>";

	internal GetUserProfileByNameWebServiceRedirection(XPathNavigator inputSubDOM)
	{
		_inputSubDOM = inputSubDOM;
	}

	internal override XmlDocument Execute()
	{
		XPathNavigator xPathNavigator = _inputSubDOM.SelectSingleNode("//tns:AccountName", InputDOMNamespaceManager);
		string text = xPathNavigator.Value;
		if (string.IsNullOrEmpty(text))
		{
			string text2 = null;
			text = ((!SPClaimUserUtility.TryGetClaimsUserNameFromIdentity(HttpContext.Current.User.Identity, ref text2)) ? HttpContext.Current.User.Identity.Name : text2);
		}
		XmlDocument userProfileByNameInternal = UserProfileWebServiceRedirectionBase.GetUserProfileByNameInternal(text);
		XmlNodeList nodeList = null;
		if (userProfileByNameInternal != null)
		{
			nodeList = userProfileByNameInternal.SelectNodes("/ArrayOfPropertyData/*");
		}
		return ConstructFakeSoapResponse(nodeList);
	}
}
