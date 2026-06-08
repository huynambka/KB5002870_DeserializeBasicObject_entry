using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("4F0D8E06-2C46-49f6-83E2-94B9925ACBDA")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPQuotaTemplate : SPQuota
{
	[Persisted]
	private string m_NameQuota;

	public string Name
	{
		get
		{
			return m_NameQuota;
		}
		set
		{
			m_NameQuota = value;
		}
	}

	public string Value => base.QuotaID.ToString();

	public SPQuotaTemplate()
	{
		m_NameQuota = string.Empty;
	}
}
