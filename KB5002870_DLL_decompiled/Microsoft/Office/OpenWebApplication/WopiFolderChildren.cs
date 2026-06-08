using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiFolderChildren
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiFolderChild[] Children;

	public WopiFolderChildren()
	{
		Children = null;
	}
}
