using System;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class GetCommonManagerWebServiceRedirection : UserProfileWebServiceRedirectionBase
{
	private const string GetCommonManagerEmpty = "<GetCommonManagerResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\" />";

	private const string GetCommonManagerSoapStart = "<GetCommonManagerResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetCommonManagerResult>";

	private const string GetCommonManagerSoapEnd = "</GetCommonManagerResult></GetCommonManagerResponse>";

	internal const string WebMethodName = "GetCommonManager";

	private XPathNavigator _inputSubDOM;

	protected override string SoapResponseStart => "<GetCommonManagerResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\"><GetCommonManagerResult>";

	protected override string SoapResponseEnd => "</GetCommonManagerResult></GetCommonManagerResponse>";

	internal GetCommonManagerWebServiceRedirection(XPathNavigator inputSubDOM)
	{
		_inputSubDOM = inputSubDOM;
	}

	internal override XmlDocument Execute()
	{
		XPathNavigator xPathNavigator = _inputSubDOM.SelectSingleNode("//tns:accountName", InputDOMNamespaceManager);
		string text = xPathNavigator.Value;
		if (string.IsNullOrEmpty(text))
		{
			string text2 = null;
			text = ((!SPClaimUserUtility.TryGetClaimsUserNameFromIdentity(HttpContext.Current.User.Identity, ref text2)) ? HttpContext.Current.User.Identity.Name : text2);
		}
		XmlDocument xmlDocument = null;
		XmlNodeList xmlNodeList = null;
		ContactData commonManager = GetCommonManager(text);
		xmlDocument = WebServiceRedirectionBase.SerializeData(commonManager);
		if (xmlDocument != null)
		{
			xmlNodeList = xmlDocument.SelectNodes("/ContactData/*");
			return ConstructFakeSoapResponse(xmlNodeList);
		}
		return WebServiceRedirectionBase.LoadXmlFromString("<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><GetCommonManagerResponse xmlns=\"http://microsoft.com/webservices/SharePointPortalServer/UserProfileService\" /></soap:Body></soap:Envelope>");
	}

	private static ContactData GetCommonManager(string accountName)
	{
		try
		{
			UserProfile userProfile = UserProfileWebServiceRedirectionBase.GetUserProfile(accountName);
			return GetContactData(userProfile.GetCommonManager());
		}
		catch (Exception)
		{
			throw;
		}
	}

	private static ContactData GetContactData(UserProfile colleague)
	{
		if (colleague == null)
		{
			return null;
		}
		ContactData contactData = new ContactData();
		contactData.UserProfileID = (Guid)colleague["UserProfile_GUID"].Value;
		contactData.AccountName = (string)colleague["AccountName"].Value;
		contactData.Email = (string)colleague["WorkEmail"].Value;
		contactData.Name = (string)colleague["PreferredName"].Value;
		contactData.Title = (string)colleague["Title"].Value;
		if (colleague.PublicUrl != null)
		{
			contactData.Url = colleague.PublicUrl.ToString();
		}
		return contactData;
	}
}
