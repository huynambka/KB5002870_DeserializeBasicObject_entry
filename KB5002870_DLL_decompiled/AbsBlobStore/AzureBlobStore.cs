using System;
using System.Collections.Generic;
using System.Globalization;

namespace AbsBlobStore;

internal class AzureBlobStore : BlobStore
{
	private IList<BlobContainerGroup> _blobContainerGroups = new List<BlobContainerGroup>();

	internal override IList<BlobContainerGroup> BlobContainerGroups => _blobContainerGroups;

	internal override ulong StorageAccountCapacity => 527765581332480uL;

	public AzureBlobStore()
		: this(HostServices.Singleton.GetHostContainers())
	{
	}

	public AzureBlobStore(AbsContainerPoolPair pools)
	{
		if (pools == null)
		{
			throw new ErrorException(ErrorCodes.IncorrectHostContainerConfig, "Null pools");
		}
		if (pools.PrimaryPool == null)
		{
			throw new ErrorException(ErrorCodes.IncorrectHostContainerConfig, "Null primary pool");
		}
		if (pools.DRPool == null)
		{
			throw new ErrorException(ErrorCodes.IncorrectHostContainerConfig, "Null dr pool");
		}
		BlobStore.ValidateAbsContainerPool(pools.PrimaryPool);
		BlobStore.ValidateAbsContainerPool(pools.DRPool);
		IList<BlobContainer> list = CreateBlobContainers(pools.PrimaryPool.Containers, ContainerGroupMemberType.NearContainer);
		IList<BlobContainer> list2 = CreateBlobContainers(pools.DRPool.Containers, ContainerGroupMemberType.FarContainer);
		if (list.Count != list2.Count)
		{
			throw new ErrorException(ErrorCodes.IncorrectHostContainerConfig, string.Format(CultureInfo.InvariantCulture, "near = {0}, far = {1}", new object[2] { list.Count, list2.Count }));
		}
		for (int i = 0; i < list.Count; i = checked(i + 1))
		{
			_blobContainerGroups.Add(new BlobContainerGroup(list[i], list2[i]));
		}
	}

	public override List<Uri> GenerateListOfPrimaryReadCredentials(ref DateTime expirationDate)
	{
		return GenerateListOfReadCredentials(ref expirationDate, ContainerGroupMemberType.NearContainer);
	}

	public override List<Uri> GenerateListOfDRReadCredentials(ref DateTime expirationDate)
	{
		return GenerateListOfReadCredentials(ref expirationDate, ContainerGroupMemberType.FarContainer);
	}

	private List<Uri> GenerateListOfReadCredentials(ref DateTime expirationDate, ContainerGroupMemberType containerType)
	{
		List<Uri> list = new List<Uri>();
		foreach (BlobContainerGroup blobContainerGroup in _blobContainerGroups)
		{
			BlobContainer blobContainer = ((containerType == ContainerGroupMemberType.NearContainer) ? blobContainerGroup.NearContainer : blobContainerGroup.FarContainer);
			list.Add(blobContainer.GetReadSasUri(ref expirationDate));
		}
		return list;
	}

	internal override BlobContainer CreateBlobContainer(int index, AbsContainer container, ContainerGroupMemberType containerType)
	{
		return Utils.CreateBlobContainer(index, container, containerType);
	}
}
