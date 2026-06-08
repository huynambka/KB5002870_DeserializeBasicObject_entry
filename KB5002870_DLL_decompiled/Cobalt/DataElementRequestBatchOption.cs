using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.DataElementSync;
using Cobalt.Serialization;

namespace Cobalt;

public class DataElementRequestBatchOption : RequestBatchOptionBase<DataElementRequestBatchOption.InputType, DataElementRequestBatchOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestBatchOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 6u);

		public ImmutableList<SyncFragment> RequestSyncFragments { get; set; }

		public InputType()
		{
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<DataElementRequestBatchOption>().Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			byte value = 0;
			ulong num = 0uL;
			num = checked(num + 1);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			binarySerializationWriter.BinaryWriter.Write(value);
			writer.WriteBeginElement(2);
			if (RequestSyncFragments != null)
			{
				Enumerator<SyncFragment> enumerator = RequestSyncFragments.GetEnumerator();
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
			writer.Finish();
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
					binaryItemGroupReader.BinaryReader.ReadByte();
				}
				binaryItemGroupReader.EnsureFinished();
			}
			RequestSyncFragments = ImmutableList<SyncFragment>.Empty;
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId != 2)
				{
					continue;
				}
				Builder<SyncFragment> val = ImmutableList.CreateBuilder<SyncFragment>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						SyncFragment syncFragment = SyncFragment.Deserialize((BinarySerializationReader)serializationReader2);
						val.Add(syncFragment);
					}
				}
				RequestSyncFragments = val.ToImmutable();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			RequestSyncFragments = source.RequestSyncFragments;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestBatchOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 6u);

		public OutputType()
		{
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<DataElementRequestBatchOption>().Output = this;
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

	public override RequestBatchOptionKind Kind => RequestBatchOptionKind.DataElementRequestBatchOption;

	public DataElementRequestBatchOption()
	{
	}

	protected DataElementRequestBatchOption(DataElementRequestBatchOption source)
		: base((RequestBatchOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new DataElementRequestBatchOption(this);
	}
}
