using System.Globalization;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossListDataLinkFactory : IListDataLinkFactory
{
	public IExternalDataLink CreateLink(Application app, string siteUrl, string listName, out CultureInfo listCulture)
	{
		return new MossListDataProvider(app, siteUrl, listName, out listCulture);
	}
}
