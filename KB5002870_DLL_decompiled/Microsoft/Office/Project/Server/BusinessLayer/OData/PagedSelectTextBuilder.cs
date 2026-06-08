using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class PagedSelectTextBuilder : CommonTableExpressionTextBuilder
{
	protected int skipValue;

	private int topValue;

	protected override string SelectFromCteStatement => string.Format(CultureInfo.InvariantCulture, "SELECT {0} FROM {1} WHERE RowNumber > {2} AND RowNumber <= {3}", base.SelectedColumnNamesString, CteName, skipValue, topValue + skipValue);

	public PagedSelectTextBuilder(int skip, int top)
	{
		skipValue = skip;
		topValue = top;
	}
}
