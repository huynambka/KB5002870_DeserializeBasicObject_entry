using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

public interface IObjectCollection<TItem> : IList<TItem>, ICollection<TItem>, IEnumerable<TItem>, IEnumerable where TItem : MetadataObject
{
}
