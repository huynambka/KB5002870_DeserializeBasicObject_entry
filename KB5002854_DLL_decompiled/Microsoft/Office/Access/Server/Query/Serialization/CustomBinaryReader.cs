using System;
using System.IO;
using System.Text;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class CustomBinaryReader : BinaryReader
{
	private CustomSerializationContext m_context = new CustomSerializationContext();

	private ICustomSerializationMapper m_mapper;

	internal ICustomSerializationMapper Mapper => m_mapper;

	internal CustomSerializationContext Context => m_context;

	internal CustomBinaryReader(Stream input, Encoding encoding, ICustomSerializationMapper mapper)
		: base(input, encoding)
	{
		m_mapper = mapper;
	}

	public override string ReadString()
	{
		string result = null;
		if (ReadBoolean())
		{
			return result;
		}
		return base.ReadString();
	}

	public override int ReadInt32()
	{
		return Read7BitEncodedInt();
	}

	internal object ReadObject()
	{
		short helperId = ReadInt16();
		ISerializationHelper helperForHelperId = SerializationHelperSelector.GetHelperForHelperId(helperId);
		return helperForHelperId.Read(this);
	}

	internal DateTime ReadDateTime()
	{
		return DateTime.FromBinary(ReadInt64());
	}

	internal Guid ReadGuid()
	{
		return new Guid(ReadBytes(16));
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}
}
