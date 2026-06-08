using System;
using System.Collections.Generic;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

public interface IOsiSettings
{
	IEnumerable<IOsiSetting> DefinedSettings { get; }

	event EventHandler<SettingChangedEventArgs> OnChanged;
}
