using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Application;

[XmlType(Namespace = "http://schemas.microsoft.com/office/Excel/Server/WebServices/ExcelServerInternalService/")]
public class CommandResult
{
	private string m_transientEditSessionToken;

	private int m_stateId;

	private string m_spreadsheetData;

	private bool m_editSessionIsDirty;

	private bool m_editSessionHasMultipleCollaborationUsers;

	private string m_requestId;

	private ServerHealthInformation m_healthInformation;

	private CollaborationResult m_collaborationResult;

	private bool m_validateOnAccess;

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

	public ServerHealthInformation HealthInformation
	{
		get
		{
			ValidateOnAccess();
			return m_healthInformation;
		}
		set
		{
			ValidateOnAccess();
			m_healthInformation = value;
		}
	}

	public CollaborationResult CollaborationResult
	{
		get
		{
			ValidateOnAccess();
			return m_collaborationResult;
		}
		set
		{
			ValidateOnAccess();
			m_collaborationResult = value;
		}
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
