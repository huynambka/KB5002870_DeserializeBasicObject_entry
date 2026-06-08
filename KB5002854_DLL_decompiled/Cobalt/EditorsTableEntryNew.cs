using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class EditorsTableEntryNew : IDiagnosticDumpable, ICobaltSerializable, ICloneable
{
	public DateTime DtTimeout { get; private set; }

	public ArrayGuid ClientId { get; private set; }

	public string UserName { get; private set; }

	public string UserLogin { get; private set; }

	public string SipAddress { get; private set; }

	public string EmailAddress { get; private set; }

	public bool HasEditPermission { get; private set; }

	public ImmutableDictionary<string, PropertyValue> Properties { get; private set; }

	public FormattedString DiagnosticDumpName => "Editors Table Entry";

	public EditorsTableEntryNew(DateTime dtTimeout, ArrayGuid clientId, string userName, string userLogin, string sipAddress, string emailAddress, bool hasEditPermission = false, ImmutableDictionary<string, PropertyValue> properties = null)
	{
		DtTimeout = dtTimeout;
		ClientId = clientId;
		UserName = userName;
		UserLogin = userLogin;
		SipAddress = sipAddress;
		EmailAddress = emailAddress;
		HasEditPermission = hasEditPermission;
		Properties = properties ?? ImmutableDictionary<string, PropertyValue>.Empty;
	}

	public static EditorsTableEntryNew CreateFromCopy(EditorsTableEntryNew copyFrom, DateTime? dtTimeout = null, ArrayGuid? clientId = null, string userName = null, string userLogin = null, string sipAddress = null, string emailAddress = null, bool? hasEditPermission = null, ImmutableDictionary<string, PropertyValue> properties = null)
	{
		EditorsTableEntryNew editorsTableEntryNew = new EditorsTableEntryNew();
		editorsTableEntryNew.DtTimeout = dtTimeout ?? copyFrom.DtTimeout;
		editorsTableEntryNew.ClientId = clientId ?? copyFrom.ClientId;
		editorsTableEntryNew.UserName = userName ?? copyFrom.UserName;
		editorsTableEntryNew.UserLogin = userLogin ?? copyFrom.UserLogin;
		editorsTableEntryNew.SipAddress = sipAddress ?? copyFrom.SipAddress;
		editorsTableEntryNew.EmailAddress = emailAddress ?? copyFrom.EmailAddress;
		editorsTableEntryNew.HasEditPermission = hasEditPermission ?? copyFrom.HasEditPermission;
		editorsTableEntryNew.Properties = properties ?? copyFrom.Properties;
		return editorsTableEntryNew;
	}

	public bool HasTimedOut()
	{
		return HasTimedOut(DateTime.UtcNow);
	}

	public bool HasTimedOut(DateTime timeNow)
	{
		return timeNow >= DtTimeout;
	}

	public object ToDiagnosticDump()
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Timeout", DtTimeout);
		diagnosticDumpTable.AddRow("ClientId", ClientId);
		diagnosticDumpTable.AddRow("UserName", UserName);
		diagnosticDumpTable.AddRow("UserLogin", UserLogin);
		diagnosticDumpTable.AddRow("SipAddress", SipAddress);
		diagnosticDumpTable.AddRow("EmailAddress", EmailAddress);
		diagnosticDumpTable.AddRow("HasEditPermission", HasEditPermission);
		if (Properties != null)
		{
			Enumerator<string, PropertyValue> enumerator = Properties.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, PropertyValue> current = enumerator.Current;
					diagnosticDumpTable.AddRow(current.Key, current.Value);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		return diagnosticDumpTable;
	}

	public EditorsTableEntryNew()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		byte b = 0;
		checked
		{
			b = (byte)(b | (HasEditPermission ? 1 : 0));
			ulong num = 0uL;
			num += DateTimeBinarySerializer.GetBinarySerializedSize(DtTimeout);
			num += ArrayGuid.GetBinarySerializedSize(ClientId);
			num += StringBinarySerializer.GetBinarySerializedSize(UserName);
			num += StringBinarySerializer.GetBinarySerializedSize(UserLogin);
			num += StringBinarySerializer.GetBinarySerializedSize(SipAddress);
			num += StringBinarySerializer.GetBinarySerializedSize(EmailAddress);
			num++;
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, DtTimeout);
			ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, ClientId);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, UserName);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, UserLogin);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, SipAddress);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, EmailAddress);
			binarySerializationWriter.BinaryWriter.Write(b);
			writer.WriteBeginElement(2);
			if (Properties != null)
			{
				Enumerator<string, PropertyValue> enumerator = Properties.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, PropertyValue> current = enumerator.Current;
						writer.WriteBeginElement(1);
						ulong num2 = 0uL;
						num2 += StringBinarySerializer.GetBinarySerializedSize(current.Key);
						((IBinarySerializationWriter)writer).WriteBeginItemGroup(0, num2);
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
			writer.WriteEndElement();
		}
	}

	public static EditorsTableEntryNew Deserialize(SerializationReader reader)
	{
		return new EditorsTableEntryNew(reader);
	}

	private EditorsTableEntryNew(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				DtTimeout = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ClientId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						UserName = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							UserLogin = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								SipAddress = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									EmailAddress = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									if (binaryItemGroupReader.MoreItems)
									{
										byte b = binaryItemGroupReader.BinaryReader.ReadByte();
										HasEditPermission = (b & 1) > 0;
									}
								}
							}
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		Properties = ImmutableDictionary<string, PropertyValue>.Empty;
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 2)
			{
				continue;
			}
			Builder<string, PropertyValue> val = ImmutableDictionary.CreateBuilder<string, PropertyValue>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					BinaryItemGroupReader binaryItemGroupReader2 = (BinaryItemGroupReader)serializationReader2.SkipToItemGroup(0);
					string key = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader2.BinaryReader);
					serializationReader2.SkipRemainingItemGroups();
					SerializationReader serializationReader3 = serializationReader2.ReadAndExpectNextChild(1);
					PropertyValue value = PropertyValue.Deserialize((BinarySerializationReader)serializationReader3);
					serializationReader2.EnsureReadFinished();
					KeyValuePair<string, PropertyValue> keyValuePair = new KeyValuePair<string, PropertyValue>(key, value);
					val.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			Properties = val.ToImmutable();
		}
	}

	protected EditorsTableEntryNew(EditorsTableEntryNew source)
	{
		DtTimeout = source.DtTimeout;
		ClientId = source.ClientId;
		UserName = ((source.UserName != null) ? ((string)source.UserName.Clone()) : null);
		UserLogin = ((source.UserLogin != null) ? ((string)source.UserLogin.Clone()) : null);
		SipAddress = ((source.SipAddress != null) ? ((string)source.SipAddress.Clone()) : null);
		EmailAddress = ((source.EmailAddress != null) ? ((string)source.EmailAddress.Clone()) : null);
		HasEditPermission = source.HasEditPermission;
		Properties = source.Properties;
	}

	public virtual object Clone()
	{
		return new EditorsTableEntryNew(this);
	}
}
