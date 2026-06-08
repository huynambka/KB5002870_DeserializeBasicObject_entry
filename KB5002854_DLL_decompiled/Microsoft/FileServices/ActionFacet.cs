using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "action", RequiredRight = ResourceRight.None, ServerTypeId = "BF9903C6-109D-4BC8-94D1-17529EB5728B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class ActionFacet
{
	[ClientCallableProperty(Name = "create", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public CreateFacet Create { get; internal set; }

	[ClientCallableProperty(Name = "edit", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public EditFacet Edit { get; internal set; }

	[ClientCallableProperty(Name = "version", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public VersionFacet Version { get; internal set; }

	[ClientCallableProperty(Name = "rename", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public RenameFacet Rename { get; internal set; }

	[ClientCallableProperty(Name = "comment", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public CommentFacet Comment { get; internal set; }

	[ClientCallableProperty(Name = "mention", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public MentionFacet Mention { get; internal set; }

	[ClientCallableProperty(Name = "delete", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public DeleteFacet Delete { get; internal set; }

	[ClientCallableProperty(Name = "restore", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public RestoreFacet Restore { get; internal set; }

	[ClientCallableProperty(Name = "move", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public MoveFacet Move { get; internal set; }

	[ClientCallableProperty(Name = "share", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public SharingFacet Share { get; internal set; }

	[ClientCallableProperty(Name = "checkin", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public CheckinFacet Checkin { get; internal set; }

	[ClientCallableProperty(Name = "checkout", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public CheckoutFacet Checkout { get; internal set; }

	[ClientCallableProperty(Name = "discardCheckout", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public DiscardCheckoutFacet DiscardCheckout { get; internal set; }

	internal ActionFacet()
	{
	}
}
