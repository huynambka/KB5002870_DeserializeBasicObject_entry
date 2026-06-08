using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Keys;

namespace Microsoft.Vroom.Application.Formatter.Serialization;

[ServiceImplementation(typeof(IStringSerializer<ItemKey, DriveKey>))]
[SingletonLifetime]
internal class ItemKeySerializer : IStringSerializer<ItemKey, DriveKey>
{
	public string Serialize(ItemKey instance, DriveKey context)
	{
		if (instance.RelativePath != null)
		{
			throw new NotSupportedException("Serializing item keys with a relative path is not supported.");
		}
		if (context == null)
		{
			throw new ArgumentException("No drive key provided");
		}
		byte[] array = ComputeDriveHash(context);
		byte[] array2 = new byte[20];
		array.CopyTo(array2, 0);
		instance.ItemId.ToByteArray().CopyTo(array2, 4);
		return "01" + Base32Encoding.ConvertToBase32(array2);
	}

	public ItemKey Deserialize(string serialized, DriveKey context)
	{
		if (string.IsNullOrEmpty(serialized))
		{
			throw new ArgumentNullException("serialized");
		}
		byte[] driveHash = null;
		Guid itemId;
		if (serialized.Equals("root", StringComparison.OrdinalIgnoreCase))
		{
			itemId = VroomSPConstants.RootFolderId;
		}
		else
		{
			if (serialized.Length != 34 || !serialized.StartsWith("01"))
			{
				return null;
			}
			IList<byte> source = Base32Encoding.ConvertFromBase32(serialized.Substring(2));
			driveHash = source.Take(4).ToArray();
			itemId = new Guid(source.Skip(4).ToArray());
		}
		ItemKey itemKey = new ItemKey(itemId);
		itemKey.DriveHash = driveHash;
		return itemKey;
	}

	internal static byte[] ComputeDriveHash(DriveKey driveKey)
	{
		byte[] array = new byte[32];
		driveKey.SiteKey.SiteId.ToByteArray().CopyTo(array, 0);
		driveKey.SiteKey.WebId.ToByteArray().CopyTo(array, 16);
		uint num = 0u;
		using (SHA256 sHA = SHA256.Create())
		{
			byte[] array2 = sHA.ComputeHash(array);
			for (int i = 0; i < 4; i++)
			{
				num <<= 8;
				num |= array2[i];
			}
		}
		return BitConverter.GetBytes(num);
	}
}
