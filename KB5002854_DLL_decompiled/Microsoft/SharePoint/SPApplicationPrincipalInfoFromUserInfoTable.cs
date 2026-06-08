namespace Microsoft.SharePoint;

internal class SPApplicationPrincipalInfoFromUserInfoTable
{
	public int Id { get; set; }

	public string Title { get; set; }

	public string Email { get; set; }

	public bool IsActive { get; set; }

	public byte[] STSToken { get; set; }

	public int Flags { get; set; }
}
