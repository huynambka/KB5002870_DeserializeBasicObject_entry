using System.Xml;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class GetGroupCollectionFromWebWebServiceRedirection : UserGroupWebServiceRedirectionBase
{
	private const string GetGroupCollectionFromWebSoapStart = "<GetGroupCollectionFromWebResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/directory/\"><GetGroupCollectionFromWebResult>";

	private const string GetGroupCollectionFromWebSoapEnd = "</GetGroupCollectionFromWebResult></GetGroupCollectionFromWebResponse>";

	internal const string WebMethodName = "GetGroupCollectionFromWeb";

	protected override string SoapResponseStart => "<GetGroupCollectionFromWebResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/directory/\"><GetGroupCollectionFromWebResult>";

	protected override string SoapResponseEnd => "</GetGroupCollectionFromWebResult></GetGroupCollectionFromWebResponse>";

	internal GetGroupCollectionFromWebWebServiceRedirection()
	{
	}

	internal override XmlDocument Execute()
	{
		SoapXmlElement soapDoc = null;
		using (UserGroup userGroup = new UserGroup())
		{
			soapDoc = userGroup.GetGroupCollectionFromWeb();
		}
		return ConstructFakeSoapResponse(soapDoc);
	}
}
