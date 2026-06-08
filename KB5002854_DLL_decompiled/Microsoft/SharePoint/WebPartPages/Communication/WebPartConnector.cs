using System.Collections;
using System.Web.UI;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class WebPartConnector : Control, IConnector
{
	private bool _ensureInterfacesCalled;

	private ArrayList _interfaceProperties;

	private WebPart _webPart;

	internal ArrayList InterfaceProperties
	{
		get
		{
			if (_interfaceProperties == null)
			{
				_interfaceProperties = new ArrayList();
			}
			if (!_ensureInterfacesCalled)
			{
				_ensureInterfacesCalled = true;
				_webPart.EnsureInterfaces();
			}
			return _interfaceProperties;
		}
	}

	internal WebPart WebPart => _webPart;

	public WebPartConnector(WebPart webPart)
	{
		_webPart = webPart;
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		if (InterfaceProperties != null && interfaceName != null)
		{
			foreach (InterfaceProperties interfaceProperty in InterfaceProperties)
			{
				if (interfaceName == interfaceProperty.InterfaceName)
				{
					return interfaceProperty;
				}
			}
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", WebPart.GetEffectiveTitleUnencoded(_webPart), interfaceName));
	}

	public virtual ConnectionRunAt CanRunAt()
	{
		return _webPart.CanRunAt();
	}

	public virtual void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
		_webPart.PartCommunicationConnect(interfaceName, connectedPart, connectedInterfaceName, runAt);
	}

	public virtual void PartCommunicationInit()
	{
		_webPart.PartCommunicationInit();
	}

	public virtual void PartCommunicationMain()
	{
		_webPart.PartCommunicationMain();
	}
}
