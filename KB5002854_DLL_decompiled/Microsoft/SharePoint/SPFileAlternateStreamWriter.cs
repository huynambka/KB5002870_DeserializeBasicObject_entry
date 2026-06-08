using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint;

internal delegate void SPFileAlternateStreamWriter(uint streamIndex, Stream data, Dictionary<object, object> propChanges, string contentTag);
