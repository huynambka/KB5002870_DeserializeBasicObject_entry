using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal class RichHashSet<T> : HashSet<T>, IReadOnlyHashSet<T>, IEnumerable<T>, IEnumerable
{
}
