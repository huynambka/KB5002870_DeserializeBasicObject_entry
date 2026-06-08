using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "BasePermissions", ServerTypeId = "{db780e5a-6bc6-41ad-8e64-9dfa761afb6d}", ValueObject = true, SampleUrl = "{apiroot}/web/lists({listid})/effectivebasepermissions")]
internal class SPBasePermissions_Client
{
	private SPBasePermissions m_perm;

	private uint m_high;

	private uint m_low;

	[ClientCallable(Internal = true)]
	public uint High
	{
		get
		{
			return m_high;
		}
		set
		{
			m_high = value;
			ulong perm = ((ulong)m_high << 32) | m_low;
			m_perm = (SPBasePermissions)perm;
		}
	}

	[ClientCallable(Internal = true)]
	public uint Low
	{
		get
		{
			return m_low;
		}
		set
		{
			m_low = value;
			ulong perm = ((ulong)m_high << 32) | m_low;
			m_perm = (SPBasePermissions)perm;
		}
	}

	public SPBasePermissions BasePermissions => m_perm;

	public SPBasePermissions_Client()
	{
	}

	public SPBasePermissions_Client(ulong perm)
	{
		Init(perm);
	}

	public SPBasePermissions_Client(SPBasePermissions perm)
	{
		Init((ulong)perm);
	}

	private void Init(ulong perm)
	{
		ulong num = perm;
		num >>= 32;
		ulong num2 = perm;
		num2 &= 0xFFFFFFFFu;
		m_high = (uint)num;
		m_low = (uint)num2;
		m_perm = (SPBasePermissions)perm;
	}
}
