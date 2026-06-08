using System.Web;

namespace Microsoft.Office.Web.Common.WebService;

public delegate string GetLock(HttpContextBase context, bool hasSharedLock);
