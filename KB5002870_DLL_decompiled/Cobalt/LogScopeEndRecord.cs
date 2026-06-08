using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class LogScopeEndRecord : LogRecord
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

	public LogParams LogParams { get; set; }

	public ImmutableDictionary<string, PropertyValue> Properties { get; set; }

	public LogScopeEndRecord()
	{
	}

	protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		base.Serialize(polyWriter);
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		if (LogParams != null)
		{
			LogParams.Serialize(writer, 2, 0);
		}
		writer.WriteBeginElement(3);
		if (Properties != null)
		{
			Enumerator<string, PropertyValue> enumerator = Properties.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, PropertyValue> current = enumerator.Current;
					writer.WriteBeginElement(1);
					ulong num = 0uL;
					num = checked(num + StringBinarySerializer.GetBinarySerializedSize(current.Key));
					((IBinarySerializationWriter)writer).WriteBeginItemGroup(0, num);
					StringBinarySerializer.WriteToBinary(((IBinarySerializationWriter)writer).BinaryWriter, current.Key);
					current.Value.Serialize(writer, 1, 0);
					writer.WriteEndElement();
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		writer.WriteEndElement();
		writer.Finish();
	}

	public LogScopeEndRecord(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
		Properties = ImmutableDictionary<string, PropertyValue>.Empty;
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 2:
				LogParams = LogParams.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 3:
			{
				Builder<string, PropertyValue> val = ImmutableDictionary.CreateBuilder<string, PropertyValue>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						BinaryItemGroupReader binaryItemGroupReader = (BinaryItemGroupReader)serializationReader2.SkipToItemGroup(0);
						string key = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						serializationReader2.SkipRemainingItemGroups();
						SerializationReader serializationReader3 = serializationReader2.ReadAndExpectNextChild(1);
						PropertyValue value = PropertyValue.Deserialize((BinarySerializationReader)serializationReader3);
						serializationReader2.EnsureReadFinished();
						KeyValuePair<string, PropertyValue> keyValuePair = new KeyValuePair<string, PropertyValue>(key, value);
						val.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				Properties = val.ToImmutable();
				break;
			}
			}
		}
	}
}
