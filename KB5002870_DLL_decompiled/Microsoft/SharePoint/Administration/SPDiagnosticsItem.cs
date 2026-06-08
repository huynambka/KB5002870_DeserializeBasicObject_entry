using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDiagnosticsItem
{
	private readonly string m_name;

	private readonly uint m_messageId;

	private uint m_itemId;

	private readonly bool m_hidden;

	private string m_localizedName;

	public uint MessageId => m_messageId;

	public bool Hidden => m_hidden;

	public string Name => m_name;

	public string LocalizedName
	{
		get
		{
			return m_localizedName ?? m_name;
		}
		internal set
		{
			m_localizedName = value;
		}
	}

	public uint Id
	{
		get
		{
			return m_itemId;
		}
		internal set
		{
			m_itemId = value;
		}
	}

	public SPDiagnosticsItem(string name, uint messageId, uint itemId, bool hidden)
		: this(name, null, messageId, itemId, hidden)
	{
	}

	public SPDiagnosticsItem(string name, string localizedName, uint messageId, uint itemId, bool hidden)
	{
		m_name = name;
		m_localizedName = localizedName;
		m_messageId = messageId;
		m_itemId = itemId;
		m_hidden = hidden;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return m_name;
	}
}
