using System.Collections.Generic;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public interface IAppSettingsProvider
{
	Dictionary<string, string> GetAppSettings(BaseDocument baseDoc);
}
