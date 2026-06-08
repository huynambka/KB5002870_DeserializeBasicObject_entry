using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "04005B67-4C09-433B-8D7A-0F8037CEB7A5", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class ActionFacet
{
	[ClientCallable(Name = "create")]
	[DataMember]
	public CreateFacet Create { get; internal set; }

	[ClientCallable(Name = "edit")]
	[DataMember]
	public EditFacet Edit { get; internal set; }

	[ClientCallable(Name = "version")]
	[DataMember]
	public VersionFacet Version { get; internal set; }

	[ClientCallable(Name = "rename")]
	[DataMember]
	public RenameFacet Rename { get; internal set; }

	[ClientCallable(Name = "comment")]
	[DataMember]
	public GetCommentFacet Comment { get; internal set; }

	[ClientCallable(Name = "mention")]
	[DataMember]
	public GetMentionFacet Mention { get; internal set; }

	[ClientCallable(Name = "delete")]
	[DataMember]
	public DeleteFacet Delete { get; internal set; }

	[ClientCallable(Name = "restore")]
	[DataMember]
	public RestoreFacet Restore { get; internal set; }

	[ClientCallable(Name = "move")]
	[DataMember]
	public MoveFacet Move { get; internal set; }

	[ClientCallable(Name = "share")]
	[DataMember]
	public SharingFacet Share { get; internal set; }

	[ClientCallable(Name = "checkin")]
	[DataMember]
	public CheckinFacet Checkin { get; internal set; }

	[ClientCallable(Name = "checkout")]
	[DataMember]
	public CheckoutFacet Checkout { get; internal set; }

	[ClientCallable(Name = "discardCheckout")]
	[DataMember]
	public DiscardCheckoutFacet DiscardCheckout { get; internal set; }
}
