using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Hosting;

[Guid("DA800437-5FF3-4eda-BFD3-8B1927086DCF")]
public interface IHostConfigurationSettings
{
	void SetSetting(string settingName, object settingValue, params string[] indexes);

	object GetSetting(string settingName, params string[] indexes);
}
