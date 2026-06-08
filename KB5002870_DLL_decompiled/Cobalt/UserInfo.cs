using System;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomFromFields]
public class UserInfo : ICobaltSerializable, ICloneable
{
	public string LoginName { get; set; }

	public string UserName { get; set; }

	public string EmailAddress { get; set; }

	public UserInfo()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += StringBinarySerializer.GetBinarySerializedSize(LoginName);
			num += StringBinarySerializer.GetBinarySerializedSize(UserName);
			num += StringBinarySerializer.GetBinarySerializedSize(EmailAddress);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, LoginName);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, UserName);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, EmailAddress);
			writer.WriteEndElement();
		}
	}

	public static UserInfo Deserialize(SerializationReader reader)
	{
		return new UserInfo(reader);
	}

	private UserInfo(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				LoginName = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					UserName = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						EmailAddress = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected UserInfo(UserInfo source)
	{
		LoginName = ((source.LoginName != null) ? ((string)source.LoginName.Clone()) : null);
		UserName = ((source.UserName != null) ? ((string)source.UserName.Clone()) : null);
		EmailAddress = ((source.EmailAddress != null) ? ((string)source.EmailAddress.Clone()) : null);
	}

	public virtual object Clone()
	{
		return new UserInfo(this);
	}
}
