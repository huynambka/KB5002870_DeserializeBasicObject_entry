using System;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestInput : ICobaltSerializable
{
	public ulong Id { get; set; }

	public RequestKind Kind { get; set; }

	public RequestInputData InputData { get; set; }

	public RequestOptionCollectionInput OptionCollectionInput { get; set; }

	public RequestDependencyType DependencyType { get; set; }

	public ImmutableList<RequestBatchInputDependency> Dependencies { get; set; }

	public RequestInput()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(Id);
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Kind));
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)DependencyType));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Id);
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Kind);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)DependencyType);
		if (InputData != null)
		{
			InputData.Serialize(writer, 2, 0);
		}
		if (OptionCollectionInput != null)
		{
			OptionCollectionInput.Serialize(writer, 3, 0);
		}
		writer.WriteBeginElement(4);
		if (Dependencies != null)
		{
			Enumerator<RequestBatchInputDependency> enumerator = Dependencies.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current?.Serialize(writer, 1, 0);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public static RequestInput Deserialize(SerializationReader reader)
	{
		return new RequestInput(reader);
	}

	private RequestInput(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Id = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Kind = (RequestKind)checked((uint)num);
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num2 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						DependencyType = (RequestDependencyType)checked((uint)num2);
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		Dependencies = ImmutableList<RequestBatchInputDependency>.Empty;
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 2:
				InputData = RequestInputData.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 3:
				OptionCollectionInput = RequestOptionCollectionInput.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 4:
			{
				Builder<RequestBatchInputDependency> val = ImmutableList.CreateBuilder<RequestBatchInputDependency>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						RequestBatchInputDependency requestBatchInputDependency = RequestBatchInputDependency.Deserialize((BinarySerializationReader)serializationReader2);
						val.Add(requestBatchInputDependency);
					}
				}
				Dependencies = val.ToImmutable();
				break;
			}
			}
		}
	}

	public RequestInput(Request request)
	{
		Id = request.RequestId;
		Kind = request.Kind;
		InputData = (RequestInputData)request.InputObject;
		OptionCollectionInput = new RequestOptionCollectionInput(request.RequestOptions);
		DependencyType = request.DependencyType;
		Dependencies = ImmutableList.CreateRange<RequestBatchInputDependency>(request.Dependencies.Select((RequestDependency x) => new RequestBatchInputDependency(x)));
	}

	public void ApplyToRequestBatch(RequestBatch requestBatch)
	{
		checked
		{
			InputData.AddToRequestInRequestBatch(requestBatch, (uint)Id);
			Request request = requestBatch.GetRequest((uint)Id);
			OptionCollectionInput.ApplyInput(request.RequestOptions);
		}
	}

	public void ApplyDependencies(RequestBatch requestBatch)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			Request request = requestBatch.GetRequest((uint)Id);
			request.DependencyType = DependencyType;
			if (Dependencies == null)
			{
				return;
			}
			Enumerator<RequestBatchInputDependency> enumerator = Dependencies.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					RequestBatchInputDependency current = enumerator.Current;
					request.AddDependency(new RequestDependency(requestBatch.GetRequest((uint)current.RequestIdDependentOn), current.ResultTrigger, current.TriggerOnErrorIsFound));
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
	}
}
