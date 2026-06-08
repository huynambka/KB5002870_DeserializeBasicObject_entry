using System;

namespace Microsoft.Office.Access.Services.Database;

internal class ProtocolUpgradeAction
{
	private readonly Version m_version;

	private readonly bool m_isParkingVersion;

	private readonly bool m_breaksClientCompatibility;

	private readonly Action<SecureSqlCommand> m_action;

	public Version Version => m_version;

	public bool IsParkingVersion => m_isParkingVersion;

	public bool BreaksClientCompatibility => m_breaksClientCompatibility;

	public Action<SecureSqlCommand> Action => m_action;

	private ProtocolUpgradeAction(Version version, bool isParkingVersion, bool breaksClientCompatibility, Action<SecureSqlCommand> action)
	{
		m_version = version;
		m_isParkingVersion = isParkingVersion;
		m_breaksClientCompatibility = breaksClientCompatibility;
		m_action = action;
	}

	public static ProtocolUpgradeAction CreateAction(Version version, bool parkingVersion, Action<SecureSqlCommand> action)
	{
		return new ProtocolUpgradeAction(version, parkingVersion, breaksClientCompatibility: true, action);
	}

	public static ProtocolUpgradeAction CreateClientCompatibleAction(Version version, bool parkingVersion, Action<SecureSqlCommand> action)
	{
		return new ProtocolUpgradeAction(version, parkingVersion, breaksClientCompatibility: false, action);
	}
}
