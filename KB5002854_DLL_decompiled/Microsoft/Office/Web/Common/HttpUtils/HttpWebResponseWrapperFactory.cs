using System.Net;

namespace Microsoft.Office.Web.Common.HttpUtils;

public delegate HttpWebResponseWrapper HttpWebResponseWrapperFactory(HttpWebResponse response);
