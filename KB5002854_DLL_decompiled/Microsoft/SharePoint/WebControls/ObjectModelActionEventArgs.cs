using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls;

public class ObjectModelActionEventArgs : EventArgs
{
	private string m_operation;

	private SPPersistedObject m_obj;

	public string Operation => m_operation;

	public SPPersistedObject PersistedObject => m_obj;

	public ObjectModelActionEventArgs(string operation, SPPersistedObject obj)
	{
		m_operation = operation;
		m_obj = obj;
	}
}
