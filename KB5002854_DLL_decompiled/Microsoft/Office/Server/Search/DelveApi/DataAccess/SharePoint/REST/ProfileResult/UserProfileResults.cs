using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
[JsonObject(/*Could not decode attribute arguments.*/)]
internal class UserProfileResults<T>
{
	[DataMember(Name = "results")]
	public T Results { get; set; }
}
