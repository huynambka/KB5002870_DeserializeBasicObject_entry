using System;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class Base64SerializationId
{
	private Guid _id;

	internal Base64SerializationId()
	{
		_id = Guid.NewGuid();
	}

	internal Base64SerializationId(EnhancedBinaryReader reader)
	{
		string g = reader.ReadString();
		_id = new Guid(g);
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_id.ToString());
	}

	internal string AsString()
	{
		return "B64I" + _id.ToString();
	}

	public override bool Equals(object obj)
	{
		if (obj is Base64SerializationId base64SerializationId)
		{
			return base64SerializationId._id.Equals(_id);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _id.GetHashCode();
	}
}
