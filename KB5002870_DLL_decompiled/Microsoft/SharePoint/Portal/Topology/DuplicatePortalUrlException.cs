using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class DuplicatePortalUrlException : Exception
{
	private string m_Message;

	private Uri m_Url;

	private PortalZone m_Zone;

	public Uri Url => m_Url;

	public PortalZone Zone => m_Zone;

	public override string Message => m_Message;

	internal DuplicatePortalUrlException(PortalZone zone, Uri url, Exception innerException)
		: base(null, innerException)
	{
		if (null == url)
		{
			throw new ArgumentNullException("url");
		}
		m_Zone = zone;
		m_Url = url;
		m_Message = string.Format(CultureInfo.CurrentCulture, "Duplicate {0} zone url.", new object[1] { Enum.GetName(typeof(PortalZone), zone) });
	}
}
