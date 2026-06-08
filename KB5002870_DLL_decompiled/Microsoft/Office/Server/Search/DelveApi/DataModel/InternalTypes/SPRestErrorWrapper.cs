using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

[DataContract]
internal sealed class SPRestErrorWrapper
{
	internal sealed class SPRestError
	{
		internal sealed class SPRestErrorMessage
		{
			[DataMember]
			[JsonProperty(PropertyName = "value")]
			public string Message { get; set; }
		}

		[DataMember]
		[JsonProperty(PropertyName = "code")]
		public string Code { get; set; }

		[DataMember]
		[JsonProperty(PropertyName = "message")]
		public SPRestErrorMessage Message { get; set; }
	}

	[DataMember]
	[JsonProperty(PropertyName = "error")]
	public SPRestError Error { get; set; }
}
