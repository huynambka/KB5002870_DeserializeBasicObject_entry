namespace Microsoft.Office.Server.Search.EmailDigest;

internal interface IProfilePictureSource
{
	UserPicture GetDocumentProfilePicture(string userEmail);
}
