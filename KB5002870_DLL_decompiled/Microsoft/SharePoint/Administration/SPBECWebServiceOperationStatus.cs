using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPBECWebServiceOperationStatus
{
	private SPBECWebServiceOperationResponseType m_ResponseType;

	private List<string> m_RedirectionServiceEndpoints;

	private Exception m_Exception;

	internal SPBECWebServiceOperationResponseType ResponseType => m_ResponseType;

	internal List<string> RedirectionServiceEndpoints
	{
		get
		{
			return m_RedirectionServiceEndpoints;
		}
		set
		{
			m_RedirectionServiceEndpoints = value;
		}
	}

	internal Exception Exception
	{
		get
		{
			return m_Exception;
		}
		set
		{
			m_Exception = value;
		}
	}

	internal SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType responseType)
	{
		m_ResponseType = responseType;
		m_RedirectionServiceEndpoints = new List<string>();
	}
}
