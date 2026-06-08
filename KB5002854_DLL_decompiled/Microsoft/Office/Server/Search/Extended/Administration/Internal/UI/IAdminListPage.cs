using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;

namespace Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public interface IAdminListPage : IPostBackEventHandler
{
	List<GridColumn> CreateSchema();

	object FetchData(string searchKey, string searchValue, int offset, int pageSize, string sortExpression);

	bool DeleteData(NameValueCollection item);
}
