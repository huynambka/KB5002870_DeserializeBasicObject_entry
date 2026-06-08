using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Administration.CrossFarm;

[Serializable]
internal class SPCrossFarmMessagePayload
{
	public const int AcceptedVersion = 0;

	private static DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(SPCrossFarmMessagePayload));

	private static readonly Guid WriteCustomPropertiesToGenevaKillSwitch = new Guid("B88BB580-C45E-43E1-8666-6EB1D20EE98E");

	[OptionalField]
	private int retryCount;

	[OptionalField]
	private string idField;

	[OptionalField]
	private UserObjectTypeEnum userObjectType;

	[OptionalField]
	private DateTime createdDateTime;

	public int RetryCount
	{
		get
		{
			return retryCount;
		}
		set
		{
			retryCount = value;
		}
	}

	public string Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	public DateTime CreatedDateTime
	{
		get
		{
			return createdDateTime;
		}
		set
		{
			createdDateTime = value;
		}
	}

	public int MessageVersion { get; set; }

	public string UserObjectId { get; set; }

	public UserObjectTypeEnum UserObjectType
	{
		get
		{
			return userObjectType;
		}
		set
		{
			userObjectType = value;
		}
	}

	public string MessageType { get; set; }

	public byte[] MessageContent { get; set; }

	public byte[] Serialize()
	{
		byte[] array = null;
		using MemoryStream memoryStream = new MemoryStream();
		serializer.WriteObject(memoryStream, this);
		return memoryStream.ToArray();
	}

	public Dictionary<string, object> CustomInfoToLog()
	{
		if (!SPKillSwitch.IsActivated(WriteCustomPropertiesToGenevaKillSwitch, "2/12/2018", "WriteCustomPropertiesToGenevaKillSwitch"))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("CrossFarmMessageId", Id);
			dictionary.Add("CrossFarmMessageType", MessageType);
			dictionary.Add("CrossFarmMessageRetryCount", RetryCount);
			dictionary.Add("CrossFarmMessageUserObjectId", UserObjectId);
			dictionary.Add("CrossFarmMessageUserObjectType", UserObjectType);
			return dictionary;
		}
		return null;
	}

	public static SPCrossFarmMessagePayload Deserialize(byte[] messageData)
	{
		SPCrossFarmMessagePayload sPCrossFarmMessagePayload = null;
		using MemoryStream stream = new MemoryStream(messageData);
		sPCrossFarmMessagePayload = serializer.ReadObject(stream) as SPCrossFarmMessagePayload;
		if (sPCrossFarmMessagePayload != null)
		{
			if (sPCrossFarmMessagePayload.MessageVersion == 0)
			{
				return sPCrossFarmMessagePayload;
			}
			ULS.SendTraceTag(19539214u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarm message deserialization failed with Version mismatch");
			throw new SerializationException("SPCrossFarm message deserialization failed with Version mismatch");
		}
		return sPCrossFarmMessagePayload;
	}
}
