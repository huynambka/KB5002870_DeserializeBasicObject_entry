namespace Cobalt;

public static class VersioningRequestsExtensions
{
	public static GetVersionListRequest GetVersionList(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<GetVersionListRequest>();
	}

	public static RestoreVersionRequest RestoreVersion(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<RestoreVersionRequest>();
	}
}
