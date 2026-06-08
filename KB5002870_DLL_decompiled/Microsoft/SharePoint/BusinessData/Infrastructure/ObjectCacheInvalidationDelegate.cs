using System;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal delegate void ObjectCacheInvalidationDelegate(Type source, EventArgs args);
