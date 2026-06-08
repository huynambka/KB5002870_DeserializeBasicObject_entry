using System;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

internal delegate void RelationshipCacheInvalidationDelegate(Type source, EventArgs args);
