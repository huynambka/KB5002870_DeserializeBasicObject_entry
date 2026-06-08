using System;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class ListProviderQueryInformation : IBinaryDeserializable, IBinarySerializable
{
	internal bool Remote { get; set; }

	internal string AbsoluteWebUrl { get; set; }

	internal Guid ListId { get; set; }

	internal SPContentTypeId ContentTypeId { get; set; }

	internal string RootFolder { get; set; }

	internal ListProviderQueryInformation()
	{
	}

	internal ListProviderQueryInformation(EnhancedBinaryReader reader)
	{
		Deserialize(reader);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Remote = reader.ReadBoolean();
		ListId = reader.ReadGuid();
		ContentTypeId = new SPContentTypeId(reader.ReadString());
		AbsoluteWebUrl = reader.ReadStringOrNull();
		RootFolder = reader.ReadStringOrNull();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		writer.Write(Remote);
		writer.Write(ListId);
		writer.Write(((object)ContentTypeId/*cast due to .constrained prefix*/).ToString());
		writer.WriteStringOrNull(AbsoluteWebUrl);
		writer.WriteStringOrNull(RootFolder);
	}
}
