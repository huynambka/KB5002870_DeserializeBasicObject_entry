using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt.OpcSchema;

public class PartIterator : GraphIterator<PartRoot>
{
	public PartIterator(PartRoot root)
		: base((Func<PartRoot, IEnumerable<PartRoot>>)GetChildParts, (Action<PartRoot, PartRoot>)null, root, iterateAllPaths: false, includeFirstCycleNode: false)
	{
	}

	public PartIterator(PackageRoot root)
		: base((Func<PartRoot, IEnumerable<PartRoot>>)GetChildParts, (Action<PartRoot, PartRoot>)null, GetChildParts(root), iterateAllPaths: false, includeFirstCycleNode: false)
	{
	}

	public static IEnumerable<PartRoot> GetChildParts(RelationshipSource root)
	{
		return from rel in root.InternalRelationships
			where rel.TargetPart != null
			select rel.TargetPart;
	}
}
