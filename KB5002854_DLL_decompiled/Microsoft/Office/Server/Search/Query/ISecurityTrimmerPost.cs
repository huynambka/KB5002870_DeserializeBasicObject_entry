using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Principal;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

public interface ISecurityTrimmerPost
{
	void Initialize(NameValueCollection staticProperties, SearchServiceApplication searchApplication);

	BitArray CheckAccess(IList<string> documentUrls, IList<string> documentAcls, IDictionary<string, object> sessionProperties, IIdentity userIdentity);
}
