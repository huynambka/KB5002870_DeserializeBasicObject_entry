using System;
using Cobalt.Serialization;

namespace Cobalt;

public class ConcreteNotImplementedOutputData : OutputData
{
	public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		throw new NotImplementedException();
	}

	public override object Clone()
	{
		throw new NotImplementedException();
	}
}
