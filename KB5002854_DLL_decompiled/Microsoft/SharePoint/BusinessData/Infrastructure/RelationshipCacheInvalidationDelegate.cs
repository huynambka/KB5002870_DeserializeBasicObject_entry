using System;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal delegate void RelationshipCacheInvalidationDelegate(Type source, EventArgs args);
