using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal abstract class ContextSensitiveSerializationHelper : ContextFreeSerializationHelper
{
	internal ContextSensitiveSerializationHelper(Type type)
		: base(type)
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		int key = reader.ReadInt32();
		object obj = reader.Context.GetObject(key);
		if (obj == null)
		{
			bool flag = false;
			obj = Create(reader);
			if (obj != null)
			{
				reader.Context.RememberObject(obj);
				flag = true;
			}
			obj = ReadDirect(reader, obj);
			if (!flag)
			{
				reader.Context.RememberObject(obj);
			}
		}
		return obj;
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		int instanceId = writer.Context.GetInstanceId(graph);
		if (instanceId != -1)
		{
			writer.Write(instanceId);
			return;
		}
		instanceId = writer.Context.RememberObject(graph);
		writer.Write(instanceId);
		WriteDirect(writer, graph);
	}

	internal virtual object Create(CustomBinaryReader reader)
	{
		return base.CreateInstance();
	}

	internal abstract object ReadDirect(CustomBinaryReader reader, object graph);

	internal abstract void WriteDirect(CustomBinaryWriter writer, object graph);
}
