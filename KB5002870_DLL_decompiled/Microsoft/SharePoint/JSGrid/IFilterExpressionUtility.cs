using System.Globalization;

namespace Microsoft.SharePoint.JSGrid;

public interface IFilterExpressionUtility
{
	GridField GridField { get; }

	CultureInfo LocaleCulture { get; }
}
