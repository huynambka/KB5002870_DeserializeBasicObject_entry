using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
public class CategoryInfo
{
	[DataMember]
	public string Id;

	[DataMember]
	public string LocalizedTitle;
}
