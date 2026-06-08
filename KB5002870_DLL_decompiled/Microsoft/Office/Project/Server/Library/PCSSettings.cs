using System.Collections.Generic;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Library;

internal class PCSSettings : Settings<PCSSettingDefinition>
{
	private static int _sendReceiveTimeoutScalingFactor = 4;

	private static double _openCloseTimeoutScalingFactor = 0.2;

	private static int _maxReceivedMessageMaxBufferSizeScalingFactor = 1;

	private static int _bufferPoolSizeScalingFactor = 8;

	public int MaximumWorkersCount
	{
		get
		{
			return _settingValues[PCSSettingKey.MaximumWorkersCount.ToString()];
		}
		set
		{
			_settingValues[PCSSettingKey.MaximumWorkersCount.ToString()] = value;
		}
	}

	public int EditingSessionTimeout => _settingValues[PCSSettingKey.EditingSessionTimeout.ToString()];

	public int MaximumSessionsPerUser => _settingValues[PCSSettingKey.MaximumSessionsPerUser.ToString()];

	public int CachePersistence => _settingValues[PCSSettingKey.CachePersistence.ToString()];

	public int MinimumMemoryRequired => _settingValues[PCSSettingKey.MinimumMemoryRequired.ToString()];

	public int MaximumSessionLength => _settingValues[PCSSettingKey.MaximumSessionLength.ToString()];

	public int RequestTimeLimits => _settingValues[PCSSettingKey.RequestTimeLimits.ToString()];

	public int ResponseSizeLimits => _settingValues[PCSSettingKey.ResponseSizeLimits.ToString()];

	public int MaximumProjectSize => _settingValues[PCSSettingKey.MaximumProjectSize.ToString()];

	public int NetTcpPort => _settingValues[PCSSettingKey.NetTcpPort.ToString()];

	public static int SendReceiveTimeoutScalingFactor => _sendReceiveTimeoutScalingFactor;

	public static double OpenCloseTimeoutScalingFactor => _openCloseTimeoutScalingFactor;

	public static int MaxReceivedMessageMaxBufferSizeScalingFactor => _maxReceivedMessageMaxBufferSizeScalingFactor;

	public static int BufferPoolSizeScalingFactor => _bufferPoolSizeScalingFactor;

	public PCSSettings(IEnumerable<KeyValuePair<string, int>> pcsSettingValues)
		: base(pcsSettingValues)
	{
		SanityChecks();
	}

	protected override void SanityChecks()
	{
		int num = base[PCSSettingKey.MaximumWorkersCount.ToString()];
		int num2 = base[PCSSettingKey.EditingSessionTimeout.ToString()];
		int num3 = base[PCSSettingKey.MaximumSessionsPerUser.ToString()];
		int num4 = base[PCSSettingKey.MinimumMemoryRequired.ToString()];
		int num5 = base[PCSSettingKey.MaximumSessionLength.ToString()];
		int num6 = base[PCSSettingKey.CachePersistence.ToString()];
		if (num <= 0)
		{
			ULS.SendTraceTag(2883610u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "setting {0} has an unusual value", PCSSettingKey.MaximumWorkersCount);
		}
		if (num2 <= 0)
		{
			ULS.SendTraceTag(2883611u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "setting {0} has an unusual value", PCSSettingKey.EditingSessionTimeout);
		}
		if (num3 <= 0)
		{
			ULS.SendTraceTag(2883612u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "setting {0} has an unusual value", PCSSettingKey.MaximumSessionsPerUser);
		}
		if (num4 < 0)
		{
			ULS.SendTraceTag(2883613u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "setting {0} has an unusual value", PCSSettingKey.MinimumMemoryRequired);
		}
		if (num5 <= 0)
		{
			ULS.SendTraceTag(2883614u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "setting {0} has an unusual value", PCSSettingKey.MaximumSessionLength);
		}
		if (num6 < num2)
		{
			ULS.SendTraceTag(2883615u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "setting {0} cannot have a value of {1}, which is less than that of setting {2}, with a value of {3}", PCSSettingKey.CachePersistence, num6, PCSSettingKey.EditingSessionTimeout, num2);
			base[PCSSettingKey.CachePersistence.ToString()] = num2;
			ULS.SendTraceTag(2883616u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "setting {0} has been updated to have a value which is equal to that of setting {1}", PCSSettingKey.CachePersistence, PCSSettingKey.EditingSessionTimeout);
		}
	}
}
