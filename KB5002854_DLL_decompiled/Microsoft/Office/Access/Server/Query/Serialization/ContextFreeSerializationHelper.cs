using System;
using System.Reflection;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal abstract class ContextFreeSerializationHelper : ISerializationHelper
{
	private short m_helperId;

	private Type m_type;

	public Type ObjectType
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public short HelperId
	{
		get
		{
			return m_helperId;
		}
		set
		{
			m_helperId = value;
		}
	}

	internal ContextFreeSerializationHelper(Type type)
	{
		m_type = type;
	}

	public abstract object Read(CustomBinaryReader reader);

	public abstract void Write(CustomBinaryWriter writer, object graph);

	internal virtual object CreateInstance()
	{
		return Activator.CreateInstance(ObjectType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null, null);
	}
}
