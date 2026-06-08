namespace AbsBlobStore.Migration;

public class ProvisionedMigrationContainersInfo
{
	public ResourceSaSInfo DataContainer { get; set; }

	public ResourceSaSInfo MetadataContainer { get; set; }

	public byte[] EncryptionKey { get; set; }

	public ProvisionedMigrationContainersInfo()
	{
	}

	public ProvisionedMigrationContainersInfo(ResourceSaSInfo dataContainer, ResourceSaSInfo metadataContainer)
	{
		DataContainer = dataContainer;
		MetadataContainer = metadataContainer;
	}
}
