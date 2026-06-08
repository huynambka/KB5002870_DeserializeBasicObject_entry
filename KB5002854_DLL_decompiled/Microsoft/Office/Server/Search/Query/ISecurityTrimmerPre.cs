using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

public interface ISecurityTrimmerPre
{
	void Initialize(NameValueCollection staticProperties, SearchServiceApplication searchApplication);

	IEnumerable<Tuple<Claim, bool>> AddAccess(IDictionary<string, object> sessionProperties, IIdentity userIdentity);
}
