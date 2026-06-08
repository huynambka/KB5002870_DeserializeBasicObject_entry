using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class SPChangeMessage
{
	internal SPChangeToken m_token;

	internal Type m_changeObjectType;

	internal SPChangeType m_changeType;

	internal Exception m_ex;

	internal List<string> m_changeInfoAttribNames = new List<string>();

	internal List<string> m_changeInfoAttribValues = new List<string>();

	public SPChangeMessage(SPChange change)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (change == null)
		{
			throw SPUtility.GetStandardArgumentNullException("change");
		}
		m_token = change.ChangeToken;
		m_changeObjectType = ((object)change).GetType();
		m_changeType = change.ChangeType;
	}
}
