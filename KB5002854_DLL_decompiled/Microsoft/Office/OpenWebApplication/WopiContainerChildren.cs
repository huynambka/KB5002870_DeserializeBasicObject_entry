using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiContainerChildren
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiContainerPointer[] ChildContainers;

	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiContainerChildFile[] ChildFiles;

	public WopiContainerChildren()
	{
		ChildContainers = null;
		ChildFiles = null;
	}
}
