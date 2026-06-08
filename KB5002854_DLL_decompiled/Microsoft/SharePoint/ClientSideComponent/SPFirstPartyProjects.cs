using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPFirstPartyProjects : SPManifestServerQueryResult
{
	private string manifestJson = string.Empty;

	private Dictionary<string, SPClientSideManifestQueryResult> projectMap;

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
				projectMap = JsonConvert.DeserializeObject<Dictionary<string, SPClientSideManifestQueryResult>>(value);
				manifestJson = value;
			}
			catch (JsonException ex)
			{
				JsonException innerException = ex;
				throw new ArgumentException("Object is not of type Dictionary<string, SPClientSideManifestQueryResult>", "value", (Exception)(object)innerException);
			}
		}
	}

	internal SPClientSideManifestQueryResult GetManifest(string project)
	{
		if (!projectMap.TryGetValue(project, out var value))
		{
			return null;
		}
		return value;
	}
}
