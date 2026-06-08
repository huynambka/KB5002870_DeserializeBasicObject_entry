using System;
using System.Collections.Immutable;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("EditorsTable", "EditorsPropertyCheckRequest")]
[Request(RequestCategory.EditorsTable)]
[RequestSupportsCProtocol]
public class EditorsPropertyCheckRequest : RequestBase<EditorsPropertyCheckRequest.InputType, EditorsPropertyCheckRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 70u);

		public ImmutableList<ArrayGuid> ExcludeClients { get; set; }

		public ImmutableList<Property> RequiredProperties { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			EditorsPropertyCheckRequest editorsPropertyCheckRequest = requestBatch.CreateRequest<EditorsPropertyCheckRequest>();
			editorsPropertyCheckRequest.Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			ulong num = 0uL;
			checked
			{
				if (ExcludeClients != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)ExcludeClients.Count);
					Enumerator<ArrayGuid> enumerator = ExcludeClients.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ArrayGuid current = enumerator.Current;
							num += ArrayGuid.GetBinarySerializedSize(current);
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				if (ExcludeClients != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)ExcludeClients.Count);
					Enumerator<ArrayGuid> enumerator2 = ExcludeClients.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							ArrayGuid current2 = enumerator2.Current;
							ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, current2);
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
				}
				writer.WriteBeginElement(2);
				if (RequiredProperties != null)
				{
					Enumerator<Property> enumerator3 = RequiredProperties.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							enumerator3.Current?.Serialize(writer, 1, 0);
						}
					}
					finally
					{
						((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
					}
				}
				writer.WriteEndElement();
				writer.Finish();
			}
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Builder<ArrayGuid> val = ImmutableList.CreateBuilder<ArrayGuid>();
					for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
					{
						ArrayGuid arrayGuid = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						val.Add(arrayGuid);
					}
					ExcludeClients = val.ToImmutable();
				}
				binaryItemGroupReader.EnsureFinished();
			}
			RequiredProperties = ImmutableList<Property>.Empty;
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId != 2)
				{
					continue;
				}
				Builder<Property> val2 = ImmutableList.CreateBuilder<Property>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						Property property = Property.Deserialize((BinarySerializationReader)serializationReader2);
						val2.Add(property);
					}
				}
				RequiredProperties = val2.ToImmutable();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			ExcludeClients = source.ExcludeClients;
			RequiredProperties = source.RequiredProperties;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	[RequestOutput]
	public class OutputType : RequestOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 70u);

		public OutputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			Request request = requestBatch.GetRequest(requestId);
			request.OutputObject = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			writer.Finish();
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
		}

		protected OutputType(OutputType source)
			: base(source)
		{
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.EditorsPropertyCheckRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		xmlWriter.WriteStartElement("ExcludeClients");
		Enumerator<ArrayGuid> enumerator = (base.Input.ExcludeClients ?? ImmutableList<ArrayGuid>.Empty).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ArrayGuid current = enumerator.Current;
				xmlWriter.WriteStartElement("ClientId");
				xmlWriter.WriteAttributeString("Guid", current.ToString());
				xmlWriter.WriteEndElement();
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("RequiredProperties");
		Enumerator<Property> enumerator2 = (base.Input.RequiredProperties ?? ImmutableList<Property>.Empty).GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				Property current2 = enumerator2.Current;
				current2.WriteToXml(xmlWriter);
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
		}
		xmlWriter.WriteEndElement();
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
		ImmutableList<ArrayGuid> excludeClients = ImmutableList<ArrayGuid>.Empty;
		ImmutableList<Property> requiredProperties = ImmutableList<Property>.Empty;
		XmlReaderIterator xmlReaderIterator = new XmlReaderIterator(xmlReader);
		if (xmlReaderIterator.GoFirstChild())
		{
			do
			{
				if (xmlReaderIterator.Name.Equals("ExcludeClients", StringComparison.OrdinalIgnoreCase))
				{
					Builder<ArrayGuid> val = ImmutableList.CreateBuilder<ArrayGuid>();
					if (xmlReaderIterator.GoFirstChild())
					{
						do
						{
							if (xmlReaderIterator.Name.Equals("ClientId", StringComparison.OrdinalIgnoreCase))
							{
								val.Add(xmlReaderIterator.GetElementAttributes().AttributeAsGuid("Guid"));
							}
						}
						while (xmlReaderIterator.GoNextChildOrPop());
					}
					excludeClients = val.ToImmutable();
				}
				else
				{
					if (!xmlReaderIterator.Name.Equals("RequiredProperties", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					Builder<Property> val2 = ImmutableList.CreateBuilder<Property>();
					if (xmlReaderIterator.GoFirstChild())
					{
						do
						{
							val2.Add(Property.LoadFromXml(xmlReaderIterator.Reader));
						}
						while (xmlReaderIterator.GoNextChildOrPop());
					}
					requiredProperties = val2.ToImmutable();
				}
			}
			while (xmlReaderIterator.GoNextChildOrPop());
		}
		base.Input = new InputType
		{
			ExcludeClients = excludeClients,
			RequiredProperties = requiredProperties
		};
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Output = new OutputType();
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
