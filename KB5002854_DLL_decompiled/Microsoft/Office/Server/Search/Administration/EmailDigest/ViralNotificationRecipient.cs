namespace Microsoft.Office.Server.Search.Administration.EmailDigest;

public sealed class ViralNotificationRecipient
{
	public string UserId { get; set; }

	public int ViewedCount { get; set; }

	public bool Processed { get; set; }
}
