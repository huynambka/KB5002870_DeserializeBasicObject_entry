using System.Globalization;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Host;

internal interface IListDataLinkFactory
{
	IExternalDataLink CreateLink(Application app, string siteUrl, string listName, out CultureInfo listCulture);
}
