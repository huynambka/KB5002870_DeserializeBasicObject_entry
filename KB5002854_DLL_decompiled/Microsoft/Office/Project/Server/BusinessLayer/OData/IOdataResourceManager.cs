using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal interface IOdataResourceManager
{
	string GetStringValue(string stringId, CultureInfo ci);

	string GetResourceIdForString(string stringValue, CultureInfo ci);
}
