using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

[DataContract]
internal sealed class SPKeyValuePair<TKey, TValue>
{
	[DataMember]
	public TKey Key { get; set; }

	[DataMember]
	public TValue Value { get; set; }
}
