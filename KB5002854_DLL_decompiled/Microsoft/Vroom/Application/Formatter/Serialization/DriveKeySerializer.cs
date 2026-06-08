using System.Collections.Generic;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Models.Keys;

namespace Microsoft.Vroom.Application.Formatter.Serialization;

[ServiceImplementation(typeof(IStringSerializer<DriveKey>))]
[SingletonLifetime]
internal class DriveKeySerializer : IStringSerializer<DriveKey>
{
	private readonly ISelma selma;

	public DriveKeySerializer(ISelma selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
	}

	public string Serialize(DriveKey instance)
	{
		IStringSerializer<DriveKey> stringSerializer = selma.Get<IStringSerializer<DriveKey>>("Composite");
		return stringSerializer.Serialize(instance);
	}

	public DriveKey Deserialize(string serialized)
	{
		foreach (IStringSerializer<DriveKey> item in EnumerateDeserializers())
		{
			DriveKey driveKey = item.Deserialize(serialized);
			if (driveKey != null)
			{
				return driveKey;
			}
		}
		return null;
	}

	private IEnumerable<IStringSerializer<DriveKey>> EnumerateDeserializers()
	{
		yield return selma.Get<IStringSerializer<DriveKey>>("Me");
		yield return selma.Get<IStringSerializer<DriveKey>>("Composite");
	}
}
