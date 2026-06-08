using System;

namespace Microsoft.SharePoint.Client;

public sealed class RESTfulUpdateOperationContext
{
	private RESTfulRequestProcessor m_requestProcessor;

	private RESTfulUpdateOperationType m_operationType;

	private object m_entity;

	public static RESTfulUpdateOperationContext Current
	{
		get
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null)
			{
				RESTfulRequestProcessor requestProcessor = current.RequestProcessor;
				if (requestProcessor != null)
				{
					return requestProcessor.RESTfulUpdateOperationContext;
				}
			}
			return null;
		}
	}

	public bool EnforceDataValidation => m_requestProcessor.EnforceDataValidation;

	public NamedClientValueCollection RequestValues => m_requestProcessor.RequestValues;

	public RESTfulUpdateOperationType UpdateOperationType => m_operationType;

	internal object Entity => m_entity;

	internal RESTfulUpdateOperationContext(RESTfulRequestProcessor requestProcessor, RESTfulUpdateOperationType operationType, object entity)
	{
		if (requestProcessor == null)
		{
			throw new ArgumentNullException("requestProcessor");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		m_requestProcessor = requestProcessor;
		m_operationType = operationType;
		m_entity = entity;
	}
}
