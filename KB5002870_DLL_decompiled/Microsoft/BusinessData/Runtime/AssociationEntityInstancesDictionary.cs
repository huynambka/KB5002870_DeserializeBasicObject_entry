using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

[Serializable]
public sealed class AssociationEntityInstancesDictionary : Dictionary<IAssociation, EntityInstanceCollection>
{
	public AssociationEntityInstancesDictionary()
	{
	}

	public AssociationEntityInstancesDictionary(int capacity)
		: base(capacity)
	{
	}

	private AssociationEntityInstancesDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
