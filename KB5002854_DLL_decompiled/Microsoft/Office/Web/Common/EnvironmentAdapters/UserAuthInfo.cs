using Microsoft.Office.ConnectedServices.Definitions;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class UserAuthInfo
{
	public StorageHost StorageHost { get; set; }

	public IdentityProvider IdentityProvider { get; set; }

	public string Cid { get; set; }

	public string Puid { get; set; }

	public string DisplayName { get; set; }

	public string FileSource { get; set; }

	public string PrincipalName { get; set; }

	public string TenantId { get; set; }

	public string ObjectId { get; set; }

	public bool IsAuthenticated { get; set; }

	public UserAuthInfo()
	{
		StorageHost = (StorageHost)0;
		IdentityProvider = (IdentityProvider)(-1);
		Cid = (Puid = (DisplayName = (FileSource = (PrincipalName = (TenantId = (ObjectId = null))))));
		IsAuthenticated = false;
	}
}
