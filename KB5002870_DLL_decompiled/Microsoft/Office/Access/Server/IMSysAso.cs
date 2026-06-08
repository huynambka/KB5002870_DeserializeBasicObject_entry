using System.Globalization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal interface IMSysAso
{
	CultureInfo CollationLocale { get; }

	SPWeb Web { get; }

	IMSysAsoItem FindItem(string objectName, AccessServerObjectType objectType);
}
