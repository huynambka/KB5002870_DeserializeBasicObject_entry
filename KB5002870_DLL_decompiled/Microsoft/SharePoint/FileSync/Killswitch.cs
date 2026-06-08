using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.FileSync;

internal class Killswitch
{
	private enum DefaultKillswitchBehavior
	{
		DoNothing,
		ThrowException
	}

	private string m_name;

	private int m_debugFlag;

	private DefaultKillswitchBehavior m_type;

	public static readonly Killswitch Global = new Killswitch("DisableSkyDriveSync", 100, DefaultKillswitchBehavior.DoNothing);

	public static readonly Killswitch WriteAccess = new Killswitch("DisableSkyDriveSync_Write", 102, DefaultKillswitchBehavior.DoNothing);

	public int DebugFlag => m_debugFlag;

	private Killswitch(string name, int debugFlag, DefaultKillswitchBehavior type)
	{
		m_name = name;
		m_debugFlag = debugFlag;
		m_type = type;
	}

	public void Test()
	{
		bool flag = SPFarm.LocalOrThrow.ServerDebugFlags.Contains(m_debugFlag);
		if (m_type == DefaultKillswitchBehavior.ThrowException)
		{
			flag = !flag;
		}
		if (flag)
		{
			throw new SyncDriveNotAvailableException("SPFileSync_Disabled");
		}
	}
}
