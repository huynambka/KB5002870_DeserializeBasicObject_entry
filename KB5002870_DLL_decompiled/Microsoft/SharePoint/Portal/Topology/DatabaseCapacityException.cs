using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class DatabaseCapacityException : Exception
{
	private string m_Message;

	private TeamSite m_TeamSite;

	public TeamSite TeamSite => m_TeamSite;

	public override string Message => m_Message;

	internal DatabaseCapacityException(TeamSite teamSite, Exception innerException)
		: base(null, innerException)
	{
		if (teamSite == null)
		{
			throw new ArgumentNullException("teamSite");
		}
		m_TeamSite = teamSite;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("No database with sufficient capacity could be found to provision team site '{0}'.", m_TeamSite.UrlPath);
		m_Message = stringBuilder.ToString();
	}
}
