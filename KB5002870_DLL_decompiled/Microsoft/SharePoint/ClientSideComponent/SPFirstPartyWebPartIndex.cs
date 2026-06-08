using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPFirstPartyWebPartIndex : SPManifestServerQueryResult
{
	private string manifestJson = string.Empty;

	private SPClientSideWebPartComponent[] webParts;

	[DataMember(Name = "Manifest")]
	public override string Manifest
	{
		get
		{
			return manifestJson;
		}
		set
		{
			//IL_0016: Expected O, but got Unknown
			try
			{
				webParts = JsonConvert.DeserializeObject<SPClientSideWebPartComponent[]>(value);
				manifestJson = value;
			}
			catch (JsonException ex)
			{
				JsonException innerException = ex;
				throw new ArgumentException("Object is not of type SPFirstPartyWebPartIndex", "value", (Exception)(object)innerException);
			}
		}
	}

	internal SPClientSideWebPartComponent[] FirstPartyWebParts => webParts;
}
