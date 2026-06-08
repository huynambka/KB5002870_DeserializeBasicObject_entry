using System;
using Microsoft.Office.Access.Server.Data;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Execution;

[Serializable]
public class WorkflowInitiationData
{
	private int m_macroLimit;

	private Guid m_listID;

	private int m_itemID;

	private KeyValuePair[] m_oldItemFields;

	private KeyValuePair[] m_newItemFields;

	private KeyValuePair[] m_macroParameters;

	private string m_sessionId;

	private string m_macroName;

	private string m_macroInstanceId;

	[NonSerialized]
	private byte[] m_userTokenBytes;

	public int MacroLimit
	{
		get
		{
			return m_macroLimit;
		}
		set
		{
			m_macroLimit = value;
		}
	}

	public KeyValuePair[] OldItemFields
	{
		get
		{
			return m_oldItemFields;
		}
		set
		{
			m_oldItemFields = value;
		}
	}

	public KeyValuePair[] NewItemFields
	{
		get
		{
			return m_newItemFields;
		}
		set
		{
			m_newItemFields = value;
		}
	}

	public KeyValuePair[] MacroParameters
	{
		get
		{
			return m_macroParameters;
		}
		set
		{
			m_macroParameters = value;
		}
	}

	public string SessionId
	{
		get
		{
			return m_sessionId;
		}
		set
		{
			m_sessionId = value;
		}
	}

	public Guid ListID
	{
		get
		{
			return m_listID;
		}
		set
		{
			m_listID = value;
		}
	}

	public int ItemID
	{
		get
		{
			return m_itemID;
		}
		set
		{
			m_itemID = value;
		}
	}

	public string MacroName
	{
		get
		{
			return m_macroName;
		}
		set
		{
			m_macroName = value;
		}
	}

	public string Parameter
	{
		get
		{
			return m_sessionId;
		}
		set
		{
			m_sessionId = value;
		}
	}

	public string MacroInstanceId
	{
		get
		{
			return m_macroInstanceId;
		}
		set
		{
			m_macroInstanceId = value;
		}
	}

	internal SPUserToken GetUserToken()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return new SPUserToken(m_userTokenBytes);
	}

	internal void SetUserTokenBytes(SPUserToken token)
	{
		m_userTokenBytes = token.BinaryToken;
	}
}
