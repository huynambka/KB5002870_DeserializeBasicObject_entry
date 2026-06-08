using System;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Host;

internal interface IListCsdlWriter
{
	string GetListCsdl(Application app, string siteUrl, Guid listID, out string tableName);

	string GetListCsdlForRefresh(Application app, string siteUrl, string listInternalName, string tableName);
}
