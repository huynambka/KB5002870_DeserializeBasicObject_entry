using System;
using Microsoft.Office.Access.Server.Query.Serialization;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectParameter : QueryObjectInputElement, ICustomSerializable
{
	private string m_name;

	private QueryObjectParameterType m_type;

	internal string Name => m_name;

	internal QueryObjectParameterType Type => m_type;

	internal override string QualifiedName => m_name;

	internal QueryObjectParameter(string name, QueryObjectParameterType type)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		m_name = name;
		m_type = type;
	}

	public void Serialize(CustomBinaryWriter writer)
	{
		writer.Write(m_name);
		writer.Write((byte)m_type);
	}

	public void Deserialize(CustomBinaryReader reader)
	{
		m_name = reader.ReadString();
		m_type = (QueryObjectParameterType)reader.ReadByte();
	}
}
