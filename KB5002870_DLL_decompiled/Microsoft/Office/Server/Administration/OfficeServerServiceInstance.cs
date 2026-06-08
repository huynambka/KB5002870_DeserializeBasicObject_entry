using System.Runtime.InteropServices;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Guid("4274DBC4-7D52-474F-961B-58D84F5C28FF")]
internal sealed class OfficeServerServiceInstance : SPServiceInstance
{
	[Persisted]
	private long m_ExpirationFileTime = long.MinValue;

	[Persisted]
	private int m_DaysLeftWhenTaskWasAdded = int.MaxValue;

	public override string TypeName => StringResourceManager.GetString("OfficeServerServiceTypeName");

	internal long ExpirationFileTime
	{
		get
		{
			return m_ExpirationFileTime;
		}
		set
		{
			m_ExpirationFileTime = value;
		}
	}

	internal int DaysLeftWhenTaskWasAdded
	{
		get
		{
			return m_DaysLeftWhenTaskWasAdded;
		}
		set
		{
			m_DaysLeftWhenTaskWasAdded = value;
		}
	}

	public OfficeServerServiceInstance()
	{
	}

	public OfficeServerServiceInstance(string name, SPServer server, OfficeServerService service)
		: base(name, server, (SPService)(object)service)
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between I4 and Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between I4 and Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between I4 and Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole && 2 != (int)serverRole && 1 != (int)serverRole && 5 != (int)serverRole && 6 != (int)serverRole)
		{
			return 8 == (int)serverRole;
		}
		return true;
	}
}
