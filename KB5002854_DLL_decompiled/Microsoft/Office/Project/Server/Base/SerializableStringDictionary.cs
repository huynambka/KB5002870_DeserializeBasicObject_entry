using System;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Project.Server.Base;

[Serializable]
internal class SerializableStringDictionary : StringDictionary, ISerializable
{
	public SerializableStringDictionary()
	{
	}

	public SerializableStringDictionary(SerializationInfo info, StreamingContext context)
	{
		int @int = info.GetInt32("Count");
		for (int i = 0; i < @int; i++)
		{
			Add(info.GetString($"K{i}"), info.GetString($"V{i}"));
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		int num = 0;
		info.AddValue("Count", Count);
		foreach (string key in Keys)
		{
			info.AddValue($"K{num}", key);
			info.AddValue($"V{num}", this[key]);
			num++;
		}
	}
}
