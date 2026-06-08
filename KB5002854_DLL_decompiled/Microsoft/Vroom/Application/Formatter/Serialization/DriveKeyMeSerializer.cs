using System;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Keys;

namespace Microsoft.Vroom.Application.Formatter.Serialization;

[PerRequestLifetime]
[ServiceImplementation(typeof(IStringSerializer<DriveKey>), Name = "Me")]
internal class DriveKeyMeSerializer : IStringSerializer<DriveKey>
{
	internal const string SelmaKey = "Me";

	public string Serialize(DriveKey instance)
	{
		throw new NotImplementedException();
	}

	public DriveKey Deserialize(string serialized)
	{
		if (serialized.Equals("me", StringComparison.OrdinalIgnoreCase))
		{
			return DriveKey.MeFromContext;
		}
		if (serialized.Equals("default", StringComparison.OrdinalIgnoreCase))
		{
			return DriveKey.DefaultFromContext;
		}
		return null;
	}
}
