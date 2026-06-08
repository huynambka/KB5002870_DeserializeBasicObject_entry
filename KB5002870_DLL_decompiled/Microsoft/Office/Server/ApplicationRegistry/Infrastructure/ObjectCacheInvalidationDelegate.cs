using System;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

internal delegate void ObjectCacheInvalidationDelegate(Type source, EventArgs args);
