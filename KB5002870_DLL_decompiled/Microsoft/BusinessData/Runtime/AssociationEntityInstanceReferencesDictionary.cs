using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public sealed class AssociationEntityInstanceReferencesDictionary : Dictionary<IAssociation, EntityInstanceReferenceCollection>
{
	public AssociationEntityInstanceReferencesDictionary()
	{
	}

	public AssociationEntityInstanceReferencesDictionary(int capacity)
		: base(capacity)
	{
	}
}
