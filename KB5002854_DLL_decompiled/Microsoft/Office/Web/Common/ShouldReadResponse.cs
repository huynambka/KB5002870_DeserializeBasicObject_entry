using System.Net;

namespace Microsoft.Office.Web.Common;

public delegate bool ShouldReadResponse(HttpWebResponse httpWebResponse, object state);
