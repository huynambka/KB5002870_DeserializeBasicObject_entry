using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class TopSelectTextBuilder : CommonTableExpressionTextBuilder
{
	protected int topValue;

	protected override string SelectFromCteStatement => string.Format(CultureInfo.InvariantCulture, "SELECT {0} FROM {1} WHERE RowNumber <= {2}", new object[3] { base.SelectedColumnNamesString, CteName, topValue });

	public TopSelectTextBuilder(int top)
	{
		topValue = top;
	}
}
