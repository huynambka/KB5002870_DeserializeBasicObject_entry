using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class WssCellRequestOption : RequestOptionBase<WssCellRequestOption.InputType, WssCellRequestOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

		public bool? Coalesce { get; set; }

		public bool? GetFileProps { get; set; }

		public bool? CoauthVersioning { get; set; }

		public string Etag { get; set; }

		public string ContentChangeUnit { get; set; }

		public string ClientFileId { get; set; }

		public bool? ExpectNoFileExists { get; set; }

		public LockId? SchemaLockId { get; set; }

		public LockId? ExclusiveLockId { get; set; }

		public ulong? Timeout { get; set; }

		public ulong RequestPriority { get; set; }

		public DateTime? LastModifiedTime { get; set; }

		public InputType()
		{
		}

		public override void AddToOptionCollection(RequestOptionCollection optionCollection)
		{
			optionCollection.Option<WssCellRequestOption>().Input = this;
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
			ulong num = 0uL;
			checked
			{
				num++;
				if (Coalesce.HasValue)
				{
					num += BoolBinarySerializer.GetBinarySerializedSize(Coalesce.Value);
				}
				num++;
				if (GetFileProps.HasValue)
				{
					num += BoolBinarySerializer.GetBinarySerializedSize(GetFileProps.Value);
				}
				num++;
				if (CoauthVersioning.HasValue)
				{
					num += BoolBinarySerializer.GetBinarySerializedSize(CoauthVersioning.Value);
				}
				num += StringBinarySerializer.GetBinarySerializedSize(Etag);
				num += StringBinarySerializer.GetBinarySerializedSize(ContentChangeUnit);
				num += StringBinarySerializer.GetBinarySerializedSize(ClientFileId);
				num++;
				if (ExpectNoFileExists.HasValue)
				{
					num += BoolBinarySerializer.GetBinarySerializedSize(ExpectNoFileExists.Value);
				}
				num++;
				if (SchemaLockId.HasValue)
				{
					num += LockId.GetBinarySerializedSize(SchemaLockId.Value);
				}
				num++;
				if (ExclusiveLockId.HasValue)
				{
					num += LockId.GetBinarySerializedSize(ExclusiveLockId.Value);
				}
				num++;
				if (Timeout.HasValue)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(Timeout.Value);
				}
				num += UInt64BinarySerializer.GetBinarySerializedSize(RequestPriority);
				num++;
				if (LastModifiedTime.HasValue)
				{
					num += DateTimeBinarySerializer.GetBinarySerializedSize(LastModifiedTime.Value);
				}
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				if (Coalesce.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					BoolBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Coalesce.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				if (GetFileProps.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					BoolBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, GetFileProps.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				if (CoauthVersioning.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					BoolBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CoauthVersioning.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Etag);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ContentChangeUnit);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ClientFileId);
				if (ExpectNoFileExists.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					BoolBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ExpectNoFileExists.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				if (SchemaLockId.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, SchemaLockId.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				if (ExclusiveLockId.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, ExclusiveLockId.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				if (Timeout.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Timeout.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, RequestPriority);
				if (LastModifiedTime.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, LastModifiedTime.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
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
					if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
					{
						Coalesce = BoolBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
					if (binaryItemGroupReader.MoreItems)
					{
						if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
						{
							GetFileProps = BoolBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
						if (binaryItemGroupReader.MoreItems)
						{
							if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
							{
								CoauthVersioning = BoolBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							}
							if (binaryItemGroupReader.MoreItems)
							{
								Etag = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									ContentChangeUnit = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									if (binaryItemGroupReader.MoreItems)
									{
										ClientFileId = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
										if (binaryItemGroupReader.MoreItems)
										{
											if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
											{
												ExpectNoFileExists = BoolBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
											}
											if (binaryItemGroupReader.MoreItems)
											{
												if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
												{
													SchemaLockId = LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
												}
												if (binaryItemGroupReader.MoreItems)
												{
													if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
													{
														ExclusiveLockId = LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
													}
													if (binaryItemGroupReader.MoreItems)
													{
														if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
														{
															Timeout = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
														}
														if (binaryItemGroupReader.MoreItems)
														{
															RequestPriority = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
															if (binaryItemGroupReader.MoreItems && binaryItemGroupReader.BinaryReader.ReadByte() > 0)
															{
																LastModifiedTime = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
															}
														}
													}
												}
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
			Coalesce = source.Coalesce;
			GetFileProps = source.GetFileProps;
			CoauthVersioning = source.CoauthVersioning;
			Etag = ((source.Etag != null) ? ((string)source.Etag.Clone()) : null);
			ContentChangeUnit = ((source.ContentChangeUnit != null) ? ((string)source.ContentChangeUnit.Clone()) : null);
			ClientFileId = ((source.ClientFileId != null) ? ((string)source.ClientFileId.Clone()) : null);
			ExpectNoFileExists = source.ExpectNoFileExists;
			SchemaLockId = source.SchemaLockId;
			ExclusiveLockId = source.ExclusiveLockId;
			Timeout = source.Timeout;
			RequestPriority = source.RequestPriority;
			LastModifiedTime = source.LastModifiedTime;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

		public string Etag { get; set; }

		public DateTime? CreateTime { get; set; }

		public DateTime? LastModifiedTime { get; set; }

		public string ModifiedBy { get; set; }

		public string CoalesceErrorMessage { get; set; }

		public string LockType { get; set; }

		public bool? HaveOnlyDemotionChanges { get; set; }

		public OutputType()
		{
		}

		public override void AddToOptionCollection(RequestOptionCollection optionCollection)
		{
			optionCollection.Option<WssCellRequestOption>().Output = this;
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
			ulong num = 0uL;
			checked
			{
				num += StringBinarySerializer.GetBinarySerializedSize(Etag);
				num++;
				if (CreateTime.HasValue)
				{
					num += DateTimeBinarySerializer.GetBinarySerializedSize(CreateTime.Value);
				}
				num++;
				if (LastModifiedTime.HasValue)
				{
					num += DateTimeBinarySerializer.GetBinarySerializedSize(LastModifiedTime.Value);
				}
				num += StringBinarySerializer.GetBinarySerializedSize(ModifiedBy);
				num += StringBinarySerializer.GetBinarySerializedSize(CoalesceErrorMessage);
				num += StringBinarySerializer.GetBinarySerializedSize(LockType);
				num++;
				if (HaveOnlyDemotionChanges.HasValue)
				{
					num += BoolBinarySerializer.GetBinarySerializedSize(HaveOnlyDemotionChanges.Value);
				}
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Etag);
				if (CreateTime.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CreateTime.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				if (LastModifiedTime.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, LastModifiedTime.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ModifiedBy);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CoalesceErrorMessage);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, LockType);
				if (HaveOnlyDemotionChanges.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					BoolBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, HaveOnlyDemotionChanges.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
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
					Etag = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
						{
							CreateTime = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
						if (binaryItemGroupReader.MoreItems)
						{
							if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
							{
								LastModifiedTime = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							}
							if (binaryItemGroupReader.MoreItems)
							{
								ModifiedBy = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									CoalesceErrorMessage = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									if (binaryItemGroupReader.MoreItems)
									{
										LockType = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
										if (binaryItemGroupReader.MoreItems && binaryItemGroupReader.BinaryReader.ReadByte() > 0)
										{
											HaveOnlyDemotionChanges = BoolBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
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
			Etag = ((source.Etag != null) ? ((string)source.Etag.Clone()) : null);
			CreateTime = source.CreateTime;
			LastModifiedTime = source.LastModifiedTime;
			ModifiedBy = ((source.ModifiedBy != null) ? ((string)source.ModifiedBy.Clone()) : null);
			CoalesceErrorMessage = ((source.CoalesceErrorMessage != null) ? ((string)source.CoalesceErrorMessage.Clone()) : null);
			LockType = ((source.LockType != null) ? ((string)source.LockType.Clone()) : null);
			HaveOnlyDemotionChanges = source.HaveOnlyDemotionChanges;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestOptionKind Kind => RequestOptionKind.WssCellRequestOption;

	public WssCellRequestOption()
	{
	}

	protected WssCellRequestOption(WssCellRequestOption source)
		: base((RequestOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new WssCellRequestOption(this);
	}

	public void SerializeInputAttributes(XmlAttributeCache cache)
	{
		if (base.Input.Coalesce.HasValue)
		{
			cache.SetAttribute("Coalesce", base.Input.Coalesce.Value);
		}
		if (!string.IsNullOrEmpty(base.Input.ClientFileId))
		{
			cache.SetAttribute("ClientFileID", base.Input.ClientFileId);
		}
		if (base.Input.CoauthVersioning.HasValue)
		{
			cache.SetAttribute("CoauthVersioning", base.Input.CoauthVersioning.Value);
		}
		if (!string.IsNullOrEmpty(base.Input.ContentChangeUnit))
		{
			cache.SetAttribute("ContentChangeUnit", base.Input.ContentChangeUnit);
		}
		if (!string.IsNullOrEmpty(base.Input.Etag))
		{
			cache.SetAttribute("Etag", base.Input.Etag);
		}
		if (base.Input.ExclusiveLockId.HasValue)
		{
			cache.SetAttribute("ExclusiveLockID", base.Input.ExclusiveLockId.Value);
		}
		if (base.Input.ExpectNoFileExists.HasValue)
		{
			cache.SetAttribute("ExpectNoFileExists", base.Input.ExpectNoFileExists.Value);
		}
		if (base.Input.GetFileProps.HasValue)
		{
			cache.SetAttribute("GetFileProps", base.Input.GetFileProps.Value);
		}
		if (base.Input.SchemaLockId.HasValue)
		{
			cache.SetAttribute("SchemaLockID", base.Input.SchemaLockId.Value);
		}
		if (base.Input.Timeout.HasValue)
		{
			cache.SetAttribute("Timeout", base.Input.Timeout.Value);
		}
		if (base.Input.LastModifiedTime.HasValue)
		{
			cache.SetAttribute("LastModifiedTime", expectedFileTimeUtc: true, base.Input.LastModifiedTime.Value);
		}
	}

	public void SerializeOutputAttributes(XmlAttributeCache cache)
	{
		if (!string.IsNullOrEmpty(base.Output.Etag))
		{
			cache.SetAttribute("Etag", base.Output.Etag);
		}
		if (!string.IsNullOrEmpty(base.Output.CoalesceErrorMessage))
		{
			cache.SetAttribute("CoalesceErrorMessage", base.Output.CoalesceErrorMessage);
		}
		if (base.Output.CreateTime.HasValue)
		{
			cache.SetAttribute("CreateTime", expectedFileTimeUtc: true, base.Output.CreateTime.Value);
		}
		if (base.Output.HaveOnlyDemotionChanges.HasValue)
		{
			cache.SetAttribute("HaveOnlyDemotionChanges", base.Output.HaveOnlyDemotionChanges.Value);
		}
		if (base.Output.LastModifiedTime.HasValue)
		{
			cache.SetAttribute("LastModifiedTime", expectedFileTimeUtc: true, base.Output.LastModifiedTime.Value);
		}
		if (!string.IsNullOrEmpty(base.Output.LockType))
		{
			cache.SetAttribute("LockType", base.Output.LockType);
		}
		if (!string.IsNullOrEmpty(base.Output.ModifiedBy))
		{
			cache.SetAttribute("ModifiedBy", base.Output.ModifiedBy);
		}
	}

	public void DeserializeInputAttributes(XmlAttributeCache cache)
	{
		if (cache.HasAttribute("Coalesce"))
		{
			base.Input.Coalesce = cache.AttributeAsBool("Coalesce");
		}
		if (cache.HasAttribute("ClientFileID"))
		{
			base.Input.ClientFileId = cache.AttributeAsString("ClientFileID");
		}
		if (cache.HasAttribute("CoauthVersioning"))
		{
			base.Input.CoauthVersioning = cache.AttributeAsBool("CoauthVersioning");
		}
		if (cache.HasAttribute("ContentChangeUnit"))
		{
			base.Input.ContentChangeUnit = cache.AttributeAsString("ContentChangeUnit");
		}
		if (cache.HasAttribute("Etag"))
		{
			base.Input.Etag = cache.AttributeAsString("Etag");
		}
		if (cache.HasAttribute("ExclusiveLockID"))
		{
			base.Input.ExclusiveLockId = cache.AttributeAsLockId("ExclusiveLockID");
		}
		if (cache.HasAttribute("ExpectNoFileExists"))
		{
			base.Input.ExpectNoFileExists = cache.AttributeAsBool("ExpectNoFileExists");
		}
		if (cache.HasAttribute("GetFileProps"))
		{
			base.Input.GetFileProps = cache.AttributeAsBool("GetFileProps");
		}
		if (cache.HasAttribute("SchemaLockID"))
		{
			base.Input.SchemaLockId = cache.AttributeAsLockId("SchemaLockID");
		}
		if (cache.HasAttribute("Timeout"))
		{
			base.Input.Timeout = cache.AttributeAsUInt64("Timeout");
		}
		if (cache.HasAttribute("LastModifiedTime"))
		{
			base.Input.LastModifiedTime = cache.AttributeAsDateTime("LastModifiedTime", expectedFileTimeUtc: true);
		}
	}

	public void DeserializeOutputAttributes(XmlAttributeCache cache)
	{
		if (cache.HasAttribute("Etag"))
		{
			base.Output.Etag = cache.AttributeAsString("Etag");
		}
		if (cache.HasAttribute("CoalesceErrorMessage"))
		{
			base.Output.CoalesceErrorMessage = cache.AttributeAsString("CoalesceErrorMessage");
		}
		if (cache.HasAttribute("CreateTime"))
		{
			base.Output.CreateTime = cache.AttributeAsDateTime("CreateTime", expectedFileTimeUtc: true);
		}
		if (cache.HasAttribute("HaveOnlyDemotionChanges"))
		{
			base.Output.HaveOnlyDemotionChanges = cache.AttributeAsBool("HaveOnlyDemotionChanges");
		}
		if (cache.HasAttribute("LastModifiedTime"))
		{
			base.Output.LastModifiedTime = cache.AttributeAsDateTime("LastModifiedTime", expectedFileTimeUtc: true);
		}
		if (cache.HasAttribute("LockType"))
		{
			base.Output.LockType = cache.AttributeAsString("LockType");
		}
		if (cache.HasAttribute("ModifiedBy"))
		{
			base.Output.ModifiedBy = cache.AttributeAsString("ModifiedBy");
		}
	}
}
