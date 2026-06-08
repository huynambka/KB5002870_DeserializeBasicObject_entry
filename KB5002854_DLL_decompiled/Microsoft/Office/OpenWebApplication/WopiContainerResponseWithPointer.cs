using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiContainerResponseWithPointer
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiContainerPointer ContainerPointer { get; set; }

	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiCheckContainerResponse ContainerInfo { get; set; }

	public WopiContainerResponseWithPointer()
	{
		ContainerPointer = null;
		ContainerInfo = null;
	}
}
