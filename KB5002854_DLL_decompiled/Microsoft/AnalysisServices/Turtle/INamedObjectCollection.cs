using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

public interface INamedObjectCollection<TItem> : IObjectCollection<TItem>, IList<TItem>, ICollection<TItem>, IEnumerable<TItem>, IEnumerable where TItem : MetadataObject, INamedObject
{
	TItem this[string name] { get; }
}
