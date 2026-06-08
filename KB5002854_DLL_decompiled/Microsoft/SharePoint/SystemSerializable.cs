using System;
using System.Runtime.Serialization;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Microsoft.SharePoint;

[Serializable]
internal class SystemSerializable<TCobaltObject> : ISerializable where TCobaltObject : ICobaltSerializable
{
	private const string ValueName = "CobaltSerializable";

	private readonly TCobaltObject _cobaltObject;

	public TCobaltObject CobaltObject => _cobaltObject;

	public SystemSerializable(TCobaltObject cobaltObject)
	{
		_cobaltObject = cobaltObject;
	}

	public SystemSerializable(SerializationInfo serializationInfo, StreamingContext context)
	{
		Atom data = (Atom)serializationInfo.GetValue("CobaltSerializable", typeof(Atom));
		_cobaltObject = CobaltSerializable.Deserialize<TCobaltObject>(data);
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("CobaltSerializable", CobaltSerializable.Serialize(_cobaltObject));
	}
}
