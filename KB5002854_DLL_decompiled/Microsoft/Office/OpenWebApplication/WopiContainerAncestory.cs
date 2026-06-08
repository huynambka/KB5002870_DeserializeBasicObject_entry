using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiContainerAncestory
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiContainerPointer[] AncestorsWithRootFirst;

	public WopiContainerAncestory()
	{
		AncestorsWithRootFirst = null;
	}
}
