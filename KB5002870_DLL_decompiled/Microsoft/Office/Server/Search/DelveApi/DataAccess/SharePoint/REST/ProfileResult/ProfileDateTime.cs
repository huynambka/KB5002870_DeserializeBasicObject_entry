using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal class ProfileDateTime
{
	[DataMember]
	internal int DateTimeType { get; set; }

	[DataMember]
	[JsonProperty(ItemConverterType = typeof(JavaScriptDateTimeConverter))]
	internal DateTime DateTimeValue { get; set; }
}
