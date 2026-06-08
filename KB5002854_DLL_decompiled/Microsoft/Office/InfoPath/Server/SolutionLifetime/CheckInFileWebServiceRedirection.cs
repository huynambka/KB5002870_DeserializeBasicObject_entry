using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class CheckInFileWebServiceRedirection : ListsWebServiceRedirectionBase
{
	private const string CheckInFileSoapStart = "<CheckInFileResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\"><CheckInFileResult>";

	private const string CheckInFileSoapEnd = "</CheckInFileResult></CheckInFileResponse>";

	internal const string WebMethodName = "CheckInFile";

	private SPSite _site;

	private XPathNavigator _inputSubDOM;

	protected override string SoapResponseStart => "<CheckInFileResponse xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\"><CheckInFileResult>";

	protected override string SoapResponseEnd => "</CheckInFileResult></CheckInFileResponse>";

	internal CheckInFileWebServiceRedirection(SPSite site, XPathNavigator inputSubDOM)
	{
		_site = site;
		_inputSubDOM = inputSubDOM;
	}

	internal override XmlDocument Execute()
	{
		XPathNavigator xPathNavigator = _inputSubDOM.SelectSingleNode("//tns:pageUrl", InputDOMNamespaceManager);
		XPathNavigator xPathNavigator2 = _inputSubDOM.SelectSingleNode("//tns:comment", InputDOMNamespaceManager);
		XPathNavigator xPathNavigator3 = _inputSubDOM.SelectSingleNode("//tns:CheckinType", InputDOMNamespaceManager);
		return CheckInFileInternal(_site, xPathNavigator.Value, xPathNavigator2.Value, xPathNavigator3.Value);
	}

	private XmlDocument CheckInFileInternal(SPSite site, string pageNode, string commentNode, string typeNode)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		bool value = false;
		SPWeb val = site.OpenWeb(pageNode);
		SPListItem listItem = val.GetListItem(pageNode);
		SPFile file = listItem.File;
		if (file != null)
		{
			SPCheckinType val2 = (SPCheckinType)(typeNode switch
			{
				"0" => 0, 
				"1" => 1, 
				"2" => 2, 
				_ => throw new ArgumentException("CheckinType"), 
			});
			try
			{
				val.AllowUnsafeUpdates = true;
				site.AllowUnsafeUpdates = true;
				file.CheckIn(commentNode, val2);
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
