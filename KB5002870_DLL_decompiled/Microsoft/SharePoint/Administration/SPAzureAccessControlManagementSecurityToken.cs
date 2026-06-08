using System;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlManagementSecurityToken
{
	private string m_TokenValue;

	private DateTime m_ValidTo;

	internal string TokenValue => m_TokenValue;

	internal DateTime ValidTo => m_ValidTo;

	internal SPAzureAccessControlManagementSecurityToken(string tokenValue, DateTime validTo)
	{
		if (string.IsNullOrEmpty(tokenValue))
		{
			throw new ArgumentNullException("tokenValue");
		}
		if (default(DateTime) == validTo)
		{
			throw new ArgumentOutOfRangeException("validTo");
		}
		m_TokenValue = tokenValue;
		m_ValidTo = validTo;
	}
}
