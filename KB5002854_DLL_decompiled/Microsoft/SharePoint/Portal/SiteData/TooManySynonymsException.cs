using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TooManySynonymsException : ArgumentException
{
	private Guid m_KeywordGuid;

	private int m_Limit;

	public Guid KeywordGuid => m_KeywordGuid;

	public int Limit => m_Limit;

	public TooManySynonymsException(string message, Guid KeywordGuid, int Limit, Exception inner)
		: base(message, inner)
	{
		m_KeywordGuid = KeywordGuid;
		m_Limit = Limit;
	}
}
