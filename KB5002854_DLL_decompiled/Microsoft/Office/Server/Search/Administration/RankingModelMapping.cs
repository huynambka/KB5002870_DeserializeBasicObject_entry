using System;
using System.Data;

namespace Microsoft.Office.Server.Search.Administration;

internal class RankingModelMapping
{
	private Guid modelId;

	private Guid internalModelId;

	private SearchObjectOwner owner;

	private bool isDefault;

	private static readonly MemberDescription<RankingModelMapping> ModelIdField = new MemberDescription<RankingModelMapping>("ModelId", SqlDbType.UniqueIdentifier, nullable: false, (RankingModelMapping rm) => rm.modelId, null);

	private static readonly MemberDescription<RankingModelMapping> InternalModelIdField = new MemberDescription<RankingModelMapping>("InternalModelId", SqlDbType.UniqueIdentifier, nullable: false, (RankingModelMapping rm) => rm.internalModelId, null);

	private static readonly MemberDescription<RankingModelMapping> IsDefaultField = new MemberDescription<RankingModelMapping>("IsDefault", SqlDbType.Bit, nullable: false, (RankingModelMapping rm) => rm.isDefault, null);

	public Guid ModelId => modelId;

	public Guid InternalModelId => internalModelId;

	public SearchObjectOwner Owner => owner;

	public bool IsDefault => isDefault;

	internal RankingModelMapping(IDataReader reader)
	{
		modelId = ModelIdField.Read<Guid>(reader);
		internalModelId = InternalModelIdField.Read<Guid>(reader);
		owner = new SearchObjectOwner(reader);
		isDefault = IsDefaultField.Read<bool>(reader);
	}
}
