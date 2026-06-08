namespace Microsoft.SharePoint.SoapServer;

public interface ICopy
{
	uint CopyIntoItemsLocal(string SourceUrl, DestinationUrlCollection DestinationUrls, out CopyResultCollection Results);

	uint CopyIntoItems(string SourceUrl, DestinationUrlCollection DestinationUrls, FieldInformationCollection Fields, byte[] Stream, out CopyResultCollection Results);

	uint GetItem(string Url, out FieldInformationCollection Fields, out byte[] Stream);
}
