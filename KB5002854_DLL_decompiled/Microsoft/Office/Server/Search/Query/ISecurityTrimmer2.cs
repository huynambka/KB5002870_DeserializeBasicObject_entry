using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Principal;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

[Obsolete("This interface is deprecated. Please use ISecurityTrimmerPost instead.")]
public interface ISecurityTrimmer2
{
	[Obsolete("This method is deprecated, moved to the ISecurityTrimmerPost interface instead.")]
	void Initialize(NameValueCollection staticProperties, SearchServiceApplication searchApplication);

	[Obsolete("This method is deprecated, moved to the ISecurityTrimmerPost interface instead.")]
	BitArray CheckAccess(IList<string> documentCrawlUrls, IDictionary<string, object> sessionProperties, IIdentity userIdentity);
}
