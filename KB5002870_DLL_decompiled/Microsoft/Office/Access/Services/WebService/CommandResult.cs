using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract(Namespace = "http://schemas.microsoft.com/office/Access/2010/11/Server/WebServices/AccessServerInternalService/")]
public sealed class CommandResult
{
	private string m_transientEditSessionToken;

	private int m_stateId;

	private string m_spreadsheetData;

	private bool m_editSessionIsDirty;

	private bool m_editSessionHasMultipleCollaborationUsers;

	private string m_requestId;

	private ServerHealthInformation m_serverHealthInformation;

	private bool m_validateOnAccess;

	[DataMember]
	public string TransientEditSessionToken
	{
		get
		{
			ValidateOnAccess();
			return m_transientEditSessionToken;
		}
		set
		{
			ValidateOnAccess();
			m_transientEditSessionToken = value;
		}
	}

	[DataMember]
	public int StateId
	{
		get
		{
			ValidateOnAccess();
			return m_stateId;
		}
		set
		{
			ValidateOnAccess();
			m_stateId = value;
		}
	}

	[DataMember]
	public string SpreadsheetData
	{
		get
		{
			ValidateOnAccess();
			return m_spreadsheetData;
		}
		set
		{
			ValidateOnAccess();
			m_spreadsheetData = value;
		}
	}

	[DataMember]
	public ServerHealthInformation HealthInformation
	{
		get
		{
			ValidateOnAccess();
			return m_serverHealthInformation;
		}
		set
		{
			ValidateOnAccess();
			m_serverHealthInformation = value;
		}
	}

	[DataMember]
	public bool EditSessionIsDirty
	{
		get
		{
			ValidateOnAccess();
			return m_editSessionIsDirty;
		}
		set
		{
			ValidateOnAccess();
			m_editSessionIsDirty = value;
		}
	}

	[DataMember]
	public bool EditSessionHasMultipleCollaborationUsers
	{
		get
		{
			ValidateOnAccess();
			return m_editSessionHasMultipleCollaborationUsers;
		}
		set
		{
			ValidateOnAccess();
			m_editSessionHasMultipleCollaborationUsers = value;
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

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (HealthInformation != null)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "HealthScore: {0}", new object[1] { HealthInformation.HealthScore });
		}
		if (StateId != 0)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", StateId: {0}, EditSessionIsDirty: {1}, EditSessionHasMultipleCollaborationUsers: {2}, TransientEditSessionToken: {3}", StateId, EditSessionIsDirty, EditSessionHasMultipleCollaborationUsers, TransientEditSessionToken);
		}
		if (!string.IsNullOrEmpty(RequestId))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " RequestId: {0}", new object[1] { RequestId });
		}
		return stringBuilder.ToString();
	}

	public void StartValidatingOnAccess()
	{
		m_validateOnAccess = true;
	}

	private void ValidateOnAccess()
	{
		if (m_validateOnAccess && !string.IsNullOrEmpty(m_requestId))
		{
			throw new InvalidOperationException("CommandResult properties are indeterminate while an asynchronous operation is in progress (RequestId has a value)");
		}
	}
}
