using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

[DataContract]
public class TransactionLogItem
{
	[DataMember]
	public TransactionLogItemType logType { get; set; }

	[DataMember]
	public string id { get; set; }

	[DataMember]
	public List<string> values { get; set; }
}
