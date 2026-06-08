using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWebProvisioningProperties
{
	private SPWeb m_web;

	private string m_sData;

	public SPWeb Web
	{
		get
		{
			return m_web;
		}
		internal set
		{
			m_web = value;
		}
	}

	public string Data
	{
		get
		{
			return m_sData;
		}
		internal set
		{
			m_sData = value;
		}
	}
}
