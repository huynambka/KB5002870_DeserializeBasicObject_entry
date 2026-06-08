using System.ComponentModel;
using System.Globalization;

namespace Microsoft.AnalysisServices.Common;

internal static class CommonExtensions
{
	internal static CultureInfo uiCulture;

	internal static void ApplyResourcesSQMEx(this ComponentResourceManager resources, object value, string objectName)
	{
		resources.ApplyResources(value, objectName, uiCulture);
	}
}
