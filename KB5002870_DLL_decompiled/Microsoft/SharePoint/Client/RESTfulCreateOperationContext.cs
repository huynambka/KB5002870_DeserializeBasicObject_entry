using System;

namespace Microsoft.SharePoint.Client;

public sealed class RESTfulCreateOperationContext
{
	private RESTfulRequestProcessor m_requestProcessor;

	private object m_parentCollection;

	public static RESTfulCreateOperationContext Current
	{
		get
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null)
			{
				RESTfulRequestProcessor requestProcessor = current.RequestProcessor;
				if (requestProcessor != null)
				{
					return requestProcessor.RESTfulCreateOperationContext;
				}
			}
			return null;
		}
	}

	public bool EnforceDataValidation => m_requestProcessor.EnforceDataValidation;

	public NamedClientValueCollection RequestValues => m_requestProcessor.RequestValues;

	public string TypeName { get; internal set; }

	internal object ParentCollection => m_parentCollection;

	internal RESTfulCreateOperationContext(RESTfulRequestProcessor requestProcessor, object parentCollection)
	{
		if (requestProcessor == null)
		{
			throw new ArgumentNullException("requestProcessor");
		}
		if (parentCollection == null)
		{
			throw new ArgumentNullException("parentCollection");
		}
		m_requestProcessor = requestProcessor;
		m_parentCollection = parentCollection;
	}

	public void Update(object value)
	{
		m_requestProcessor.UpdateEntityObjectWithRequestValues(value);
	}
}
