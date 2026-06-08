using System;

namespace Microsoft.SharePoint.Administration;

internal class SPResourceAccessUpdateArgs : EventArgs
{
	private string m_message;

	public string Message => m_message;

	public SPResourceAccessUpdateArgs(string resourceName, string resourceType, string securityGroup, string permission)
	{
		m_message = SPResource.GetString("SecureResourceSuccess", resourceName, resourceType, securityGroup, permission);
	}
}
