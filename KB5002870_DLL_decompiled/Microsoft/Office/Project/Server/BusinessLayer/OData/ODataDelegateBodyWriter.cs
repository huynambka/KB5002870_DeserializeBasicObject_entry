using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Xml;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class ODataDelegateBodyWriter : BodyWriter
{
	private readonly IPlatformContext platformContext;

	private readonly OperationContext operationContext;

	private readonly Message odataMessage;

	private ICommunicationObject appServerChannel;

	protected ODataDelegateBodyWriter(Message odataResponseMessage, OperationContext currentContext, IPlatformContext platformContext, ICommunicationObject appServerChannel)
		: base(isBuffered: false)
	{
		odataMessage = odataResponseMessage;
		this.platformContext = platformContext;
		this.appServerChannel = appServerChannel;
		operationContext = currentContext;
	}

	public static ODataDelegateBodyWriter GetInstace(Message odataResponseMessage, OperationContext currentContext, IPlatformContext platformContext, ICommunicationObject appServerChannel)
	{
		return new ODataDelegateBodyWriter(odataResponseMessage, currentContext, platformContext, appServerChannel);
	}

	protected override void OnWriteBodyContents(XmlDictionaryWriter writer)
	{
		try
		{
			using XmlDictionaryReader reader = odataMessage.GetReaderAtBodyContents();
			writer.WriteNode(reader, defattr: false);
		}
		finally
		{
			GracefullyCloseChannel(appServerChannel);
			if (platformContext != null)
			{
				platformContext.Dispose();
			}
			if (operationContext != null)
			{
				GracefullyCloseChannel(operationContext.Channel);
			}
		}
	}

	private void GracefullyCloseChannel(ICommunicationObject channel)
	{
		if (channel == null)
		{
			return;
		}
		if (channel.State != CommunicationState.Faulted)
		{
			try
			{
				channel.Close();
			}
			catch (CommunicationException)
			{
			}
			catch (TimeoutException)
			{
			}
		}
		if (channel.State == CommunicationState.Faulted)
		{
			channel.Abort();
		}
	}
}
