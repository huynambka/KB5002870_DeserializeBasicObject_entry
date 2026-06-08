using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal interface ISimpleDateConverter
{
	SimpleDate ConvertDateTime(DateTime date);

	DateTime ConvertSimpleDate(SimpleDate date);
}
