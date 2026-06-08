using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.IdMapping;

namespace Microsoft.Ceres.ContentEngine.ContentPush;

public class IdMappingService : IIdMappingService
{
	internal IMappingStorage IdStorage { get; set; }

	public long Map(ExternalKey externalId)
	{
		return IdStorage.Map(externalId);
	}

	public IList<long> Map(IList<ExternalKey> externalIds)
	{
		return IdStorage.Map(externalIds);
	}

	public ExternalKey GetExternalId(long internalId)
	{
		return IdStorage.GetMapping(internalId);
	}

	public IList<ExternalKey> GetExternalId(IList<long> internalIds)
	{
		return IdStorage.GetMapping(internalIds);
	}

	public void DeleteMapping(long internalIdentifier)
	{
		IdStorage.DeleteMapping(internalIdentifier);
	}

	public void DeleteMapping(IList<long> internalIdentifiers)
	{
		IdStorage.DeleteMapping(internalIdentifiers);
	}
}
