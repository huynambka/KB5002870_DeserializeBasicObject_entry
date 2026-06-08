using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class CheckOutFileWebServiceRedirection : ListsWebServiceRedirectionBase
{
	private const string CheckOutFileSoapStart = "<CheckOutFileResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\"><CheckOutFileResult>";

	private const string CheckOutFileSoapEnd = "</CheckOutFileResult></CheckOutFileResponse>";

	internal const string WebMethodName = "CheckOutFile";

	private SPSite _site;

	private XPathNavigator _inputSubDOM;

	protected override string SoapResponseStart => "<CheckOutFileResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\"><CheckOutFileResult>";

	protected override string SoapResponseEnd => "</CheckOutFileResult></CheckOutFileResponse>";

	internal CheckOutFileWebServiceRedirection(SPSite site, XPathNavigator inputSubDOM)
	{
		_site = site;
		_inputSubDOM = inputSubDOM;
	}

	internal override XmlDocument Execute()
	{
		XPathNavigator xPathNavigator = _inputSubDOM.SelectSingleNode("//tns:pageUrl", InputDOMNamespaceManager);
		XPathNavigator xPathNavigator2 = _inputSubDOM.SelectSingleNode("//tns:checkoutToLocal", InputDOMNamespaceManager);
		XPathNavigator xPathNavigator3 = _inputSubDOM.SelectSingleNode("//tns:lastmodified", InputDOMNamespaceManager);
		return CheckOutFileInternal(_site, xPathNavigator.Value, xPathNavigator2.Value, xPathNavigator3.Value);
	}

	private XmlDocument CheckOutFileInternal(SPSite site, string pageNode, string checkoutNode, string lastmodifiedNode)
	{
		bool value = false;
		SPWeb val = site.OpenWeb(pageNode);
		SPListItem listItem = val.GetListItem(pageNode);
		SPFile file = listItem.File;
		bool flag = bool.Parse(checkoutNode);
		if (file != null)
		{
			try
			{
				val.AllowUnsafeUpdates = true;
				site.AllowUnsafeUpdates = true;
				file.CheckOut(flag, lastmodifiedNode);
				value = true;
			}
			catch (Exception)
			{
				value = false;
			}
			finally
			{
				val.AllowUnsafeUpdates = false;
				site.AllowUnsafeUpdates = false;
			}
		}
		return ConstructFakeSoapResponse(value);
	}
}
