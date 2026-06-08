using System.Collections.Generic;

namespace Microsoft.SharePoint.JSGrid;

public class FilterComparisonOperator
{
	public delegate bool SingleValueComparer(object dataValue1, object dataValue2, IFilterExpressionUtility utility);

	public delegate bool MultiValueComparer(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility);

	public string ID { get; private set; }

	public SingleValueComparer SingleValueCompare { get; private set; }

	public MultiValueComparer MultiValueCompare { get; private set; }

	public FilterComparisonOperator(string id, SingleValueComparer svc, MultiValueComparer mvc)
	{
		ID = id;
		SingleValueCompare = svc;
		MultiValueCompare = mvc;
	}
}
