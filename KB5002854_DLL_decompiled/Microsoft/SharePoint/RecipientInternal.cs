using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint;

internal class RecipientInternal
{
	public string Email { get; set; }

	public string Alias { get; set; }

	public string ObjectId { get; set; }

	public string Provider { get; set; }

	internal RecipientInternal()
	{
		Email = null;
		Alias = null;
		ObjectId = null;
		Provider = null;
	}

	internal RecipientInternal(Recipient recipient)
	{
		Email = recipient.Email;
		Alias = recipient.Alias;
		ObjectId = recipient.ObjectId;
		Provider = null;
	}
}
