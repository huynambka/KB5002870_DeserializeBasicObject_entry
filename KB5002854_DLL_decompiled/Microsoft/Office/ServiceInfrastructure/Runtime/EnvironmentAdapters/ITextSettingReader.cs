using System;
using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface ITextSettingReader
{
	DateTime EffectiveConfigurationTime { get; }

	IEnumerable<TextSetting> ReadSettings();
}
