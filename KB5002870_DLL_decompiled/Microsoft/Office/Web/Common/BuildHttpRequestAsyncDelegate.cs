using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;

namespace Microsoft.Office.Web.Common;

public delegate IHttpRequestAsync BuildHttpRequestAsyncDelegate(string url, string httpMethod, HttpRequestAsyncLogPrefix logPrefix, HttpRequestPerfTrackers trackers, AsyncBeginEndFilter beginEndFilter, AsyncEndFilter filter, List<string> allowedDomains, NameValueCollection requestHeaders, string userAgent, Stream requestStream, int requestStreamLength, Stream responseStream, int responseStreamLength, int timeoutMilliseconds);
