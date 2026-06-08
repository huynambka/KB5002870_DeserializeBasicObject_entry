using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "EmailProperties", ServerTypeId = "{fab1608d-fdfb-4c8c-bb0a-9b9cc3618a15}", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class EmailProperties
{
	private Collection<string> m_to;

	private Collection<string> m_cc;

	private Collection<string> m_bcc;

	private Dictionary<string, string> m_additionalHeaders;

	[ClientCallable]
	public Collection<string> To
	{
		get
		{
			if (m_to == null)
			{
				m_to = new Collection<string>();
			}
			return m_to;
		}
		internal set
		{
			m_to = value;
		}
	}

	[ClientCallable]
	public Collection<string> CC
	{
		get
		{
			if (m_cc == null)
			{
				m_cc = new Collection<string>();
			}
			return m_cc;
		}
		internal set
		{
			m_cc = value;
		}
	}

	[ClientCallable]
	public Collection<string> BCC
	{
		get
		{
			if (m_bcc == null)
			{
				m_bcc = new Collection<string>();
			}
			return m_bcc;
		}
		internal set
		{
			m_bcc = value;
		}
	}

	[ClientCallable]
	public string Subject { get; set; }

	[ClientCallable]
	public string Body { get; set; }

	[ClientCallable]
	public Dictionary<string, string> AdditionalHeaders
	{
		get
		{
			if (m_additionalHeaders == null)
			{
				m_additionalHeaders = new Dictionary<string, string>();
			}
			return m_additionalHeaders;
		}
		internal set
		{
			m_additionalHeaders = value;
		}
	}

	[ClientCallable]
	public string From { get; set; }
}
