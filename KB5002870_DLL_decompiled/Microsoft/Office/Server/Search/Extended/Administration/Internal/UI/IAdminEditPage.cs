using System.Collections.Specialized;
using Microsoft.Office.Server.Search.Extended.Administration.Common;

namespace Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;

public interface IAdminEditPage
{
	object FetchData(NameValueCollection item);

	bool SaveData(Mode mode);

	void BindData(object dataObj);
}
