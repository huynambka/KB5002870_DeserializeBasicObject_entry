namespace AbsBlobStore;

internal static class HostContainerExtensions
{
	public static string StorageAccountName(this AbsContainer container)
	{
		return container.Uri.GetAccountName();
	}
}
