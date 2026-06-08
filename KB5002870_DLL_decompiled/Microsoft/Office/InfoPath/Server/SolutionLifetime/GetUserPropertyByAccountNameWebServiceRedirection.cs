using System;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class GetUserPropertyByAccountNameWebServiceRedirection : UserProfileWebServiceRedirectionBase
{
	private const string GetUserPropertyByAccountNameSoapStart = "<GetUserPropertyByAccountNameResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetUserPropertyByAccountNameResult>";

	private const string GetUserPropertyByAccountNameSoapEnd = "</GetUserPropertyByAccountNameResult></GetUserPropertyByAccountNameResponse>";

	internal const string WebMethodName = "GetUserPropertyByAccountName";

	private XPathNavigator _inputSubDOM;

	protected override string SoapResponseStart => "<GetUserPropertyByAccountNameResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetUserPropertyByAccountNameResult>";

	protected override string SoapResponseEnd => "</GetUserPropertyByAccountNameResult></GetUserPropertyByAccountNameResponse>";

	internal GetUserPropertyByAccountNameWebServiceRedirection(XPathNavigator inputSubDOM)
	{
		_inputSubDOM = inputSubDOM;
	}

	internal override XmlDocument Execute()
	{
		XPathNavigator xPathNavigator = _inputSubDOM.SelectSingleNode("//tns:accountName", InputDOMNamespaceManager);
		XPathNavigator xPathNavigator2 = _inputSubDOM.SelectSingleNode("//tns:propertyName", InputDOMNamespaceManager);
		string text = xPathNavigator.Value;
		string value = xPathNavigator2.Value;
		XmlNode xmlNode = null;
		if (string.IsNullOrEmpty(text))
		{
			string text2 = null;
			text = ((!SPClaimUserUtility.TryGetClaimsUserNameFromIdentity(HttpContext.Current.User.Identity, ref text2)) ? HttpContext.Current.User.Identity.Name : text2);
		}
		if (!string.IsNullOrEmpty(value))
		{
			XmlDocument userProfileByNameInternal = UserProfileWebServiceRedirectionBase.GetUserProfileByNameInternal(text);
			if (userProfileByNameInternal != null)
			{
				XmlNodeList xmlNodeList = userProfileByNameInternal.SelectNodes("/ArrayOfPropertyData/*");
				if (xmlNodeList != null)
				{
					foreach (XmlNode item in xmlNodeList)
					{
						if (item != null)
						{
							XmlNode xmlNode3 = item.SelectSingleNode("Name");
							if (xmlNode3 != null && string.Equals(xmlNode3.InnerText, value, StringComparison.OrdinalIgnoreCase))
							{
								xmlNode = item;
								break;
							}
						}
					}
				}
			}
		}
		if (xmlNode == null)
		{
			throw new InvalidOperationException();
		}
		return ConstructFakeSoapResponse(xmlNode.ChildNodes);
	}
}
