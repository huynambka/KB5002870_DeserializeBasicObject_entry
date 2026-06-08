using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.ExchangeSync;

internal abstract class ExchangeUpdateProcessor
{
	protected IPlatformContext context;

	protected ProcessExchangeSyncMessage messageProcessor;

	protected ResourceDataSet resourceData;

	protected Guid resource;

	public ExchangeUpdateProcessor(IPlatformContext context, ProcessExchangeSyncMessage messageProcessor, Guid resource)
	{
		this.context = context;
		this.messageProcessor = messageProcessor;
		this.resource = resource;
	}

	protected void RetrieveResourceData()
	{
		if (!(Guid.Empty == resource))
		{
			resourceData = context.Dal.Resource.ReadResourcesWithoutFac(resource.ToString(string.Empty, CultureInfo.InvariantCulture));
		}
	}

	public abstract void Process(bool finalQueueRetry);
}
