using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class GetUserCollectionFromGroupWebServiceRedirection : UserGroupWebServiceRedirectionBase
{
	private const string GetUserCollectionFromGroupSoapStart = "<GetUserCollectionFromGroupResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/directory/\"><GetUserCollectionFromGroupResult>";

	private const string GetUserCollectionFromGroupSoapEnd = "</GetUserCollectionFromGroupResult></GetUserCollectionFromGroupResponse>";

	internal const string WebMethodName = "GetUserCollectionFromGroup";

	private XPathNavigator _inputSubDOM;

	protected override string SoapResponseStart => "<GetUserCollectionFromGroupResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/directory/\"><GetUserCollectionFromGroupResult>";

	protected override string SoapResponseEnd => "</GetUserCollectionFromGroupResult></GetUserCollectionFromGroupResponse>";

	internal GetUserCollectionFromGroupWebServiceRedirection(XPathNavigator inputSubDOM)
	{
		_inputSubDOM = inputSubDOM;
	}

	internal override XmlDocument Execute()
	{
		XPathNavigator xPathNavigator = _inputSubDOM.SelectSingleNode("//tns:groupName", InputDOMNamespaceManager);
		string value = xPathNavigator.Value;
		SoapXmlElement soapDoc = null;
		using (UserGroup userGroup = new UserGroup())
		{
			soapDoc = userGroup.GetUserCollectionFromGroup(value);
		}
		return ConstructFakeSoapResponse(soapDoc);
	}
}
