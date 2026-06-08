using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SkipSelectTextBuilder : CommonTableExpressionTextBuilder
{
	protected int skipValue;

	protected override string SelectFromCteStatement => string.Format(CultureInfo.InvariantCulture, "SELECT {0} FROM {1} WHERE RowNumber > {2}", new object[3] { base.SelectedColumnNamesString, CteName, skipValue });

	public SkipSelectTextBuilder(int skip)
	{
		skipValue = skip;
	}
}
