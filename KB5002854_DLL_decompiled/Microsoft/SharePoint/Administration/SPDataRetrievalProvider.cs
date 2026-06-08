using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("A37630D9-3D77-448f-BA5B-8F0117DA9656")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDataRetrievalProvider : SPAutoSerializingObject
{
	[Persisted]
	private bool m_Enabled = true;

	[Persisted]
	private int m_MaxResponseSize = 10000;

	[Persisted]
	private bool m_Update;

	[Persisted]
	private int m_Timeout = 30;

	[Persisted]
	private bool m_dataSrcCtrlEnabled = true;

	[Persisted]
	private Collection<string> m_OleDbProviders = new Collection<string>();

	public bool Enabled
	{
		get
		{
			return m_Enabled;
		}
		set
		{
			m_Enabled = value;
		}
	}

	public int MaximumResponseSize
	{
		get
		{
			return m_MaxResponseSize;
		}
		set
		{
			m_MaxResponseSize = value;
		}
	}

	public bool UpdateAllowed
	{
		get
		{
			return m_Update;
		}
		set
		{
			m_Update = value;
		}
	}

	public int RequestTimeout
	{
		get
		{
			return m_Timeout;
		}
		set
		{
			m_Timeout = value;
		}
	}

	public bool DataSourceControlEnabled
	{
		get
		{
			return m_dataSrcCtrlEnabled;
		}
		set
		{
			m_dataSrcCtrlEnabled = value;
		}
	}

	public Collection<string> OleDbProviders => m_OleDbProviders;
}
