using System;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;

namespace Microsoft.Office.Project.Server;

public class InProcessTransportElement : BindingElementExtensionElement
{
	public override Type BindingElementType => typeof(InProcessTransportBindingElement);

	protected override BindingElement CreateBindingElement()
	{
		InProcessTransportBindingElement inProcessTransportBindingElement = new InProcessTransportBindingElement();
		ApplyConfiguration(inProcessTransportBindingElement);
		return inProcessTransportBindingElement;
	}
}
