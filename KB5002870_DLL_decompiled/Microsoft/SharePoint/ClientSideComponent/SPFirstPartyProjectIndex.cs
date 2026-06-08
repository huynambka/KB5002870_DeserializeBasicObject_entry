using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPFirstPartyProjectIndex : SPManifestServerQueryResult
{
	private string manifestJson = string.Empty;

	private Dictionary<string, string> projectMap;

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
				projectMap = JsonConvert.DeserializeObject<Dictionary<string, string>>(value);
				manifestJson = value;
			}
			catch (JsonException ex)
			{
				JsonException innerException = ex;
				throw new ArgumentException("Object is not of type Dictionary<string, string>", "value", (Exception)(object)innerException);
			}
		}
	}

	internal Dictionary<string, string> ProjectMap => projectMap;
}
