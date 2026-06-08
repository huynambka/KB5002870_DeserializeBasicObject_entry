using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class SPSqlPartitionManager : SqlPartitionManager
{
	public SPSqlPartitionManager(IEnumerable<SqlSchema> schemas, SPLog log)
		: base(schemas, log)
	{
	}

	protected internal override void WriteExtensionVersions(BinaryWriter bw, SPDatabase database)
	{
		SPContentDatabase sPContentDatabase = database as SPContentDatabase;
		if (sPContentDatabase == null)
		{
			m_log.Debug(string.Format(CultureInfo.InvariantCulture, "The database is not a content database. Extensions will not be serialized."));
			return;
		}
		foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)sPContentDatabase.DatabaseExtensions)
		{
			bw.Write(item.GetType().AssemblyQualifiedName);
			bw.Write(item.Version.ToString());
		}
	}

	protected internal override void VerifyExtensionVersions(SPDatabase toDatabase, Dictionary<Type, Version> extensionVersions)
	{
		SPContentDatabase sPContentDatabase = toDatabase as SPContentDatabase;
		if (sPContentDatabase == null)
		{
			return;
		}
		List<SPContentDatabaseExtension> list = new List<SPContentDatabaseExtension>();
		list.AddRange(sPContentDatabase.DatabaseExtensions);
		foreach (KeyValuePair<Type, Version> extensionVersion in extensionVersions)
		{
			m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Extension collection: {0} {1}.", new object[2]
			{
				extensionVersion.Key.Name,
				extensionVersion.Value.ToString()
			}));
		}
		foreach (SPContentDatabaseExtension item in list)
		{
			m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Database extension: {0} {1}.", new object[2]
			{
				item.GetType().Name,
				item.Version.ToString()
			}));
		}
		if (list.Count != extensionVersions.Count)
		{
			throw new InvalidOperationException("The extension set does not match.");
		}
		foreach (SPContentDatabaseExtension item2 in list)
		{
			if (!extensionVersions.TryGetValue(item2.GetType(), out var value))
			{
				throw new InvalidOperationException("The extension set does not match.");
			}
			if (!IsRestoreCompatibleVersion(item2, value))
			{
				string message = string.Format(CultureInfo.InvariantCulture, "The extension {0} is of version {1}, and the backup was on version {2}. These versions are incompatible.", new object[3]
				{
					item2.GetType().FullName,
					item2.Version,
					value
				});
				throw new InvalidOperationException(message);
			}
		}
	}

	private bool IsRestoreCompatibleVersion(SPContentDatabaseExtension extension, Version restoreVersion)
	{
		string fullName = extension.GetType().FullName;
		m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Comparing extension {0} version {1} against restore version {2}.", new object[3] { fullName, extension.Version, restoreVersion }));
		if (restoreVersion > extension.Version)
		{
			m_log.Debug(string.Format(CultureInfo.InvariantCulture, "The extension is from a version older than the restore."));
			return false;
		}
		Type mainSequenceType = extension.MainSequenceType;
		SPActionSequence sPActionSequence = (SPActionSequence)Activator.CreateInstance(mainSequenceType);
		foreach (SPAction actionsA in sPActionSequence.GetActionsAs<SPAction>())
		{
			TargetSchemaVersionAttribute versionAttribute = actionsA.VersionAttribute;
			Version targetSchemaVersion = versionAttribute.TargetSchemaVersion;
			if (targetSchemaVersion <= restoreVersion)
			{
				m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Ignoring action {0} because it is older than the restore.", new object[1] { targetSchemaVersion }));
				continue;
			}
			if (targetSchemaVersion > extension.Version)
			{
				m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Ignoring action {0} because it is newer than the database.", new object[1] { targetSchemaVersion }));
				continue;
			}
			if (versionAttribute.BreaksSerialization)
			{
				m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Action {0} is unsafe because it breaks serialization.", new object[1] { targetSchemaVersion }));
				return false;
			}
			m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Action {0} is safe.", new object[1] { targetSchemaVersion }));
		}
		return true;
	}
}
