using System;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class ListsWebServiceRedirectionBase : WebServiceRedirectionBase
{
	private XmlNamespaceManager _manager;

	protected override XmlNamespaceManager InputDOMNamespaceManager
	{
		get
		{
			if (_manager == null)
			{
				_manager = WebServiceHelper.CreateNamespaceManager("tns", "http://schemas.microsoft.com/sharepoint/soap/");
			}
			return _manager;
		}
	}

	internal static bool ValidateRequestType(Uri destination)
	{
		return destination.AbsolutePath.IndexOf("_vti_bin/lists.asmx", StringComparison.OrdinalIgnoreCase) >= 0;
	}
}
