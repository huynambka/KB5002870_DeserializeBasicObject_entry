using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TooManyAudienceException : ArgumentException
{
	private Guid m_LstID;

	private int m_Limit;

	public Guid LstID => m_LstID;

	public int Limit => m_Limit;

	public TooManyAudienceException(string message, Guid LstID, int Limit, Exception inner)
		: base(message, inner)
	{
		m_LstID = LstID;
		m_Limit = Limit;
	}
}
