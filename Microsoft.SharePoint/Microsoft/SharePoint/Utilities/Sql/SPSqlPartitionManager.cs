using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x0200169B RID: 5787
	internal class SPSqlPartitionManager : SqlPartitionManager
	{
		// Token: 0x0600EB84 RID: 60292 RVA: 0x005C3674 File Offset: 0x005C1874
		public SPSqlPartitionManager(IEnumerable<SqlSchema> schemas, SPLog log)
			: base(schemas, log)
		{
		}

		// Token: 0x0600EB85 RID: 60293 RVA: 0x005C3680 File Offset: 0x005C1880
		protected internal override void WriteExtensionVersions(BinaryWriter bw, SPDatabase database)
		{
			SPContentDatabase spcontentDatabase = database as SPContentDatabase;
			if (spcontentDatabase == null)
			{
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "The database is not a content database. Extensions will not be serialized.", new object[0]));
				return;
			}
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)spcontentDatabase.DatabaseExtensions))
			{
				bw.Write(spcontentDatabaseExtension.GetType().AssemblyQualifiedName);
				bw.Write(spcontentDatabaseExtension.Version.ToString());
			}
		}

		// Token: 0x0600EB86 RID: 60294 RVA: 0x005C371C File Offset: 0x005C191C
		protected internal override void VerifyExtensionVersions(SPDatabase toDatabase, Dictionary<Type, Version> extensionVersions)
		{
			SPContentDatabase spcontentDatabase = toDatabase as SPContentDatabase;
			if (spcontentDatabase == null)
			{
				return;
			}
			List<SPContentDatabaseExtension> list = new List<SPContentDatabaseExtension>();
			list.AddRange(spcontentDatabase.DatabaseExtensions);
			foreach (KeyValuePair<Type, Version> keyValuePair in extensionVersions)
			{
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Extension collection: {0} {1}.", new object[]
				{
					keyValuePair.Key.Name,
					keyValuePair.Value.ToString()
				}));
			}
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension in list)
			{
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Database extension: {0} {1}.", new object[]
				{
					spcontentDatabaseExtension.GetType().Name,
					spcontentDatabaseExtension.Version.ToString()
				}));
			}
			if (list.Count != extensionVersions.Count)
			{
				throw new InvalidOperationException("The extension set does not match.");
			}
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension2 in list)
			{
				Version version;
				if (!extensionVersions.TryGetValue(spcontentDatabaseExtension2.GetType(), out version))
				{
					throw new InvalidOperationException("The extension set does not match.");
				}
				if (!this.IsRestoreCompatibleVersion(spcontentDatabaseExtension2, version))
				{
					string text = string.Format(CultureInfo.InvariantCulture, "The extension {0} is of version {1}, and the backup was on version {2}. These versions are incompatible.", new object[]
					{
						spcontentDatabaseExtension2.GetType().FullName,
						spcontentDatabaseExtension2.Version,
						version
					});
					throw new InvalidOperationException(text);
				}
			}
		}

		// Token: 0x0600EB87 RID: 60295 RVA: 0x005C3908 File Offset: 0x005C1B08
		private bool IsRestoreCompatibleVersion(SPContentDatabaseExtension extension, Version restoreVersion)
		{
			string fullName = extension.GetType().FullName;
			this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Comparing extension {0} version {1} against restore version {2}.", new object[] { fullName, extension.Version, restoreVersion }));
			if (restoreVersion > extension.Version)
			{
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "The extension is from a version older than the restore.", new object[0]));
				return false;
			}
			Type mainSequenceType = extension.MainSequenceType;
			SPActionSequence spactionSequence = (SPActionSequence)Activator.CreateInstance(mainSequenceType);
			foreach (SPAction spaction in spactionSequence.GetActionsAs<SPAction>())
			{
				TargetSchemaVersionAttribute versionAttribute = spaction.VersionAttribute;
				Version targetSchemaVersion = versionAttribute.TargetSchemaVersion;
				if (targetSchemaVersion <= restoreVersion)
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Ignoring action {0} because it is older than the restore.", new object[] { targetSchemaVersion }));
				}
				else if (targetSchemaVersion > extension.Version)
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Ignoring action {0} because it is newer than the database.", new object[] { targetSchemaVersion }));
				}
				else
				{
					if (versionAttribute.BreaksSerialization)
					{
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Action {0} is unsafe because it breaks serialization.", new object[] { targetSchemaVersion }));
						return false;
					}
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Action {0} is safe.", new object[] { targetSchemaVersion }));
				}
			}
			return true;
		}
	}
}
