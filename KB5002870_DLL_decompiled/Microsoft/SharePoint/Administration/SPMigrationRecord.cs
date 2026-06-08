using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPMigrationRecord : SPMigrationMappingData
{
	private bool m_OldIsGroup;

	private string m_OldName;

	private string m_OldKey;

	public string Name => m_OldName;

	public string Key => m_OldKey;

	internal bool IsGroup => m_OldIsGroup;

	internal SPMigrationRecord(SPMigrationEntity entity)
		: base(entity.MigratedName)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(20283781u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		if (entity.IncludesKey)
		{
			MigratedKey = entity.MigratedKey;
			IncludesKey = entity.IncludesKey;
			m_OldKey = entity.Key;
		}
		if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled() && !string.IsNullOrWhiteSpace(entity.MigratedTitle))
		{
			MigratedTitle = entity.MigratedTitle;
		}
		m_OldName = entity.Name;
		m_OldIsGroup = entity.IsGroup;
		if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
		{
			MigratedEmail = entity.MigratedEmail;
		}
	}
}
