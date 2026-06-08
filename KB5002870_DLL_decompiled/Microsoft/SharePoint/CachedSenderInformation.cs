namespace Microsoft.SharePoint;

internal sealed class CachedSenderInformation
{
	private string senderFullName;

	private string senderPictureUrl;

	private bool senderInfoCached;

	internal bool SenderInfoCached => senderInfoCached;

	internal string SenderFullName => senderFullName;

	internal string SenderPictureUrl => senderPictureUrl;

	internal CachedSenderInformation()
	{
	}

	internal void CacheSenderInfo(string fullName, string pictureUrl)
	{
		senderFullName = fullName;
		senderPictureUrl = pictureUrl;
		senderInfoCached = true;
	}
}
