using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class UserGroupWebServiceRedirectionBase : WebServiceRedirectionBase
{
	private XmlNamespaceManager _manager;

	protected override XmlNamespaceManager InputDOMNamespaceManager
	{
		get
		{
			if (_manager == null)
			{
				_manager = WebServiceHelper.CreateNamespaceManager("tns", "http://schemas.microsoft.com/sharepoint/soap/directory/");
			}
			return _manager;
		}
	}

	internal static bool ValidateRequestType(Uri destination)
	{
		return destination.AbsolutePath.IndexOf("_vti_bin/usergroup.asmx", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	protected XmlDocument ConstructFakeSoapResponse(SoapXmlElement soapDoc)
	{
		if (soapDoc != null)
		{
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				XmlWriter xmlWriter = new XmlTextWriter(stringWriter);
				soapDoc.WriteXml(xmlWriter);
				return base.ConstructFakeSoapResponse(stringWriter.ToString());
			}
		}
		return base.ConstructFakeSoapResponse(string.Empty);
	}
}
