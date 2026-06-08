using System;
using System.IO;
using System.Text;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class CustomBinaryWriter : BinaryWriter
{
	private CustomSerializationContext m_context = new CustomSerializationContext();

	private ICustomSerializationMapper m_mapper;

	internal ICustomSerializationMapper Mapper => m_mapper;

	internal CustomSerializationContext Context => m_context;

	internal CustomBinaryWriter(Stream output, Encoding encoding, ICustomSerializationMapper mapper)
		: base(output, encoding)
	{
		m_mapper = mapper;
	}

	public override void Write(int value)
	{
		Write7BitEncodedInt(value);
	}

	public override void Write(string value)
	{
		if (value == null)
		{
			Write(value: true);
			return;
		}
		Write(value: false);
		base.Write(value);
	}

	internal void WriteObject(object graph)
	{
		ISerializationHelper helperForObject = SerializationHelperSelector.GetHelperForObject(graph);
		Write(helperForObject.HelperId);
		helperForObject.Write(this, graph);
	}

	internal void Write(Guid value)
	{
		Write(value.ToByteArray());
	}

	internal void Write(DateTime value)
	{
		Write(value.ToBinary());
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}
}
