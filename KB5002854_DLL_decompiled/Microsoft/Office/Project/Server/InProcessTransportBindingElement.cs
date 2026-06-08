using System;
using System.Globalization;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server;

public class InProcessTransportBindingElement : TransportBindingElement
{
	public override string Scheme => "inproc";

	public InProcessTransportBindingElement()
	{
	}

	protected InProcessTransportBindingElement(InProcessTransportBindingElement other)
		: base(other)
	{
	}

	public override IChannelFactory<TChannel> BuildChannelFactory<TChannel>(BindingContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ULS.SendTraceTag(1385955u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Creating a new in process channel factory.");
		return (IChannelFactory<TChannel>)new InProcessServiceHost.InProcessChannelFactory(this, context);
	}

	public override IChannelListener<TChannel> BuildChannelListener<TChannel>(BindingContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (!CanBuildChannelListener<TChannel>(context))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Unsupported channel type: {0}.", new object[1] { typeof(TChannel).Name }));
		}
		ULS.SendTraceTag(1385984u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Creating a new in process channel listener.");
		return (IChannelListener<TChannel>)new InProcessServiceHost.InProcessChannelListener(this, context);
	}

	public override bool CanBuildChannelFactory<TChannel>(BindingContext context)
	{
		return typeof(TChannel) == typeof(IDuplexChannel);
	}

	public override bool CanBuildChannelListener<TChannel>(BindingContext context)
	{
		return typeof(TChannel) == typeof(IDuplexChannel);
	}

	public override BindingElement Clone()
	{
		return new InProcessTransportBindingElement(this);
	}

	public override T GetProperty<T>(BindingContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (typeof(T) == typeof(MessageVersion))
		{
			return MessageVersion.Soap12WSAddressing10 as T;
		}
		return base.GetProperty<T>(context);
	}
}
