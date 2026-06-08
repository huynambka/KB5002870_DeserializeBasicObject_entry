using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract(Namespace = "http://schemas.microsoft.com/office/Access/2010/11/Server/WebServices/AccessServerInternalService/")]
public sealed class CommandParameter
{
	private string m_workbookId;

	private int m_stateId;

	private string m_protocolClientId;

	private Guid m_requestSiteId;

	private RequestContext m_requestContext;

	private Guid m_correlationId;

	private string m_requestId;

	private int m_completeResponseTimeout;

	private bool m_partnerRequest;

	private string m_userFriendlyDisplayName;

	private string m_zone;

	private string m_appPrincipalIdentifier;

	[DataMember]
	public string WorkbookId
	{
		get
		{
			return m_workbookId;
		}
		set
		{
			m_workbookId = value;
		}
	}

	[DataMember]
	public int StateId
	{
		get
		{
			return m_stateId;
		}
		set
		{
			m_stateId = value;
		}
	}

	[DataMember]
	public string ProtocolClientId
	{
		get
		{
			return m_protocolClientId;
		}
		set
		{
			m_protocolClientId = value;
		}
	}

	[DataMember]
	public string UserFriendlyDisplayName
	{
		get
		{
			return m_userFriendlyDisplayName;
		}
		set
		{
			m_userFriendlyDisplayName = value;
		}
	}

	[DataMember]
	public string Zone
	{
		get
		{
			return m_zone;
		}
		set
		{
			m_zone = value;
		}
	}

	[DataMember]
	public string AppPrincipalIdentifier
	{
		get
		{
			return m_appPrincipalIdentifier;
		}
		set
		{
			m_appPrincipalIdentifier = value;
		}
	}

	[DataMember]
	public Guid RequestSiteId
	{
		get
		{
			return m_requestSiteId;
		}
		set
		{
			m_requestSiteId = value;
		}
	}

	[DataMember]
	internal RequestContext RequestContext
	{
		get
		{
			return m_requestContext;
		}
		set
		{
			m_requestContext = value;
		}
	}

	[DataMember]
	public Guid CorrelationId
	{
		get
		{
			return m_correlationId;
		}
		set
		{
			m_correlationId = value;
		}
	}

	[DataMember]
	public string RequestId
	{
		get
		{
			return m_requestId;
		}
		set
		{
			m_requestId = value;
		}
	}

	[DataMember]
	public int CompleteResponseTimeout
	{
		get
		{
			return m_completeResponseTimeout;
		}
		set
		{
			m_completeResponseTimeout = value;
		}
	}

	internal bool PartnerRequest
	{
		get
		{
			return m_partnerRequest;
		}
		set
		{
			m_partnerRequest = value;
		}
	}

	public CommandParameter()
	{
	}

	internal CommandParameter(string protocolClientId)
	{
		ProtocolClientId = protocolClientId;
		StateId = -1;
	}

	internal static CommandParameter CreateEmpty()
	{
		return new CommandParameter(string.Empty);
	}

	internal bool IsProtocolClientId(string protocolClientIdToCheck)
	{
		return HelperMethods.IsProtocolClientId(ProtocolClientId, protocolClientIdToCheck);
	}
}
