using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ValueData
{
	private object m_objValue;

	public object Value
	{
		get
		{
			return m_objValue;
		}
		set
		{
			m_objValue = value;
		}
	}
}
