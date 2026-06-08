using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class GenericRequestBatchOption : RequestBatchOptionBase<GenericRequestBatchOption.InputType, GenericRequestBatchOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestBatchOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 4u);

		public string DocUrl { get; set; }

		public ProtocolVersionNumber ClientProtocolVersionNumber { get; set; }

		public string ResourceId { get; set; }

		public bool UseResourceId { get; set; }

		public string ParentFolderResourceId { get; set; }

		public string CorrelationId { get; set; }

		public bool? ShouldReturnDisambiguatedFileName { get; set; }

		public string ClientPersistableFileId { get; set; }

		public InputType()
		{
			ClientProtocolVersionNumber = ProtocolVersionNumber.Current;
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<GenericRequestBatchOption>().Input = this;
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
			byte b = 0;
			checked
			{
				b = (byte)(b | (UseResourceId ? 1 : 0));
				ulong num = 0uL;
				num += StringBinarySerializer.GetBinarySerializedSize(DocUrl);
				num += ProtocolVersionNumber.GetBinarySerializedSize(ClientProtocolVersionNumber);
				num += StringBinarySerializer.GetBinarySerializedSize(ResourceId);
				num += StringBinarySerializer.GetBinarySerializedSize(ParentFolderResourceId);
				num += StringBinarySerializer.GetBinarySerializedSize(CorrelationId);
				num++;
				if (ShouldReturnDisambiguatedFileName.HasValue)
				{
					num += BoolBinarySerializer.GetBinarySerializedSize(ShouldReturnDisambiguatedFileName.Value);
				}
				num++;
				num += StringBinarySerializer.GetBinarySerializedSize(ClientPersistableFileId);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, DocUrl);
				ProtocolVersionNumber.WriteToBinary(binarySerializationWriter.BinaryWriter, ClientProtocolVersionNumber);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ResourceId);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ParentFolderResourceId);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CorrelationId);
				if (ShouldReturnDisambiguatedFileName.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					BoolBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ShouldReturnDisambiguatedFileName.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				binarySerializationWriter.BinaryWriter.Write(b);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ClientPersistableFileId);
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
					DocUrl = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						ClientProtocolVersionNumber = ProtocolVersionNumber.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							ResourceId = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								ParentFolderResourceId = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									CorrelationId = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									if (binaryItemGroupReader.MoreItems)
									{
										if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
										{
											ShouldReturnDisambiguatedFileName = BoolBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
										}
										if (binaryItemGroupReader.MoreItems)
										{
											byte b = binaryItemGroupReader.BinaryReader.ReadByte();
											if (binaryItemGroupReader.MoreItems)
											{
												ClientPersistableFileId = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
												UseResourceId = (b & 1) > 0;
											}
										}
									}
								}
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			DocUrl = ((source.DocUrl != null) ? ((string)source.DocUrl.Clone()) : null);
			ClientProtocolVersionNumber = ((source.ClientProtocolVersionNumber != null) ? ((ProtocolVersionNumber)source.ClientProtocolVersionNumber.Clone()) : null);
			ResourceId = ((source.ResourceId != null) ? ((string)source.ResourceId.Clone()) : null);
			UseResourceId = source.UseResourceId;
			ParentFolderResourceId = ((source.ParentFolderResourceId != null) ? ((string)source.ParentFolderResourceId.Clone()) : null);
			CorrelationId = ((source.CorrelationId != null) ? ((string)source.CorrelationId.Clone()) : null);
			ShouldReturnDisambiguatedFileName = source.ShouldReturnDisambiguatedFileName;
			ClientPersistableFileId = ((source.ClientPersistableFileId != null) ? ((string)source.ClientPersistableFileId.Clone()) : null);
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestBatchOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 4u);

		public ProtocolVersionNumber ServerProtocolVersionNumber { get; set; }

		public string DocUrl { get; set; }

		public bool DocUrlIsEncoded { get; set; }

		public string WebUrl { get; set; }

		public bool WebUrlIsEncoded { get; set; }

		public string ResourceId { get; set; }

		public string SuggestedFileName { get; set; }

		public ulong HealthScore { get; set; }

		public ulong RequestIntervalOverride { get; set; }

		public OutputType()
		{
			ServerProtocolVersionNumber = ProtocolVersionNumber.Current;
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<GenericRequestBatchOption>().Output = this;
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
			byte b = 0;
			checked
			{
				b = (byte)(b | (DocUrlIsEncoded ? 1 : 0));
				b = (byte)(b | (WebUrlIsEncoded ? 2 : 0));
				ulong num = 0uL;
				num += ProtocolVersionNumber.GetBinarySerializedSize(ServerProtocolVersionNumber);
				num += StringBinarySerializer.GetBinarySerializedSize(DocUrl);
				num += StringBinarySerializer.GetBinarySerializedSize(WebUrl);
				num += StringBinarySerializer.GetBinarySerializedSize(ResourceId);
				num += StringBinarySerializer.GetBinarySerializedSize(SuggestedFileName);
				num += UInt64BinarySerializer.GetBinarySerializedSize(HealthScore);
				num++;
				num += UInt64BinarySerializer.GetBinarySerializedSize(RequestIntervalOverride);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				ProtocolVersionNumber.WriteToBinary(binarySerializationWriter.BinaryWriter, ServerProtocolVersionNumber);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, DocUrl);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, WebUrl);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ResourceId);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, SuggestedFileName);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, HealthScore);
				binarySerializationWriter.BinaryWriter.Write(b);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, RequestIntervalOverride);
				writer.Finish();
			}
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					ServerProtocolVersionNumber = ProtocolVersionNumber.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						DocUrl = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							WebUrl = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								ResourceId = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									SuggestedFileName = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									if (binaryItemGroupReader.MoreItems)
									{
										HealthScore = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
										if (binaryItemGroupReader.MoreItems)
										{
											byte b = binaryItemGroupReader.BinaryReader.ReadByte();
											if (binaryItemGroupReader.MoreItems)
											{
												RequestIntervalOverride = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
												DocUrlIsEncoded = (b & 1) > 0;
												WebUrlIsEncoded = (b & 2) > 0;
											}
										}
									}
								}
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			ServerProtocolVersionNumber = ((source.ServerProtocolVersionNumber != null) ? ((ProtocolVersionNumber)source.ServerProtocolVersionNumber.Clone()) : null);
			DocUrl = ((source.DocUrl != null) ? ((string)source.DocUrl.Clone()) : null);
			DocUrlIsEncoded = source.DocUrlIsEncoded;
			WebUrl = ((source.WebUrl != null) ? ((string)source.WebUrl.Clone()) : null);
			WebUrlIsEncoded = source.WebUrlIsEncoded;
			ResourceId = ((source.ResourceId != null) ? ((string)source.ResourceId.Clone()) : null);
			SuggestedFileName = ((source.SuggestedFileName != null) ? ((string)source.SuggestedFileName.Clone()) : null);
			HealthScore = source.HealthScore;
			RequestIntervalOverride = source.RequestIntervalOverride;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestBatchOptionKind Kind => RequestBatchOptionKind.GenericRequestBatchOption;

	public GenericRequestBatchOption()
	{
	}

	protected GenericRequestBatchOption(GenericRequestBatchOption source)
		: base((RequestBatchOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new GenericRequestBatchOption(this);
	}
}
