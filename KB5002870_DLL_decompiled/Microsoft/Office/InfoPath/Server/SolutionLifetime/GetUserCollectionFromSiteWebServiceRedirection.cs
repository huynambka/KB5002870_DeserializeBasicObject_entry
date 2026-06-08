using System.Xml;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class GetUserCollectionFromSiteWebServiceRedirection : UserGroupWebServiceRedirectionBase
{
	private const string GetUserCollectionFromSiteSoapStart = "<GetUserCollectionFromSiteResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/directory/\"><GetUserCollectionFromSiteResult>";

	private const string GetUserCollectionFromSiteSoapEnd = "</GetUserCollectionFromSiteResult></GetUserCollectionFromSiteResponse>";

	internal const string WebMethodName = "GetUserCollectionFromSite";

	protected override string SoapResponseStart => "<GetUserCollectionFromSiteResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/directory/\"><GetUserCollectionFromSiteResult>";

	protected override string SoapResponseEnd => "</GetUserCollectionFromSiteResult></GetUserCollectionFromSiteResponse>";

	internal GetUserCollectionFromSiteWebServiceRedirection()
	{
	}

	internal override XmlDocument Execute()
	{
		SoapXmlElement soapDoc = null;
		using (UserGroup userGroup = new UserGroup())
		{
			soapDoc = userGroup.GetUserCollectionFromSite();
		}
		return ConstructFakeSoapResponse(soapDoc);
	}
}
