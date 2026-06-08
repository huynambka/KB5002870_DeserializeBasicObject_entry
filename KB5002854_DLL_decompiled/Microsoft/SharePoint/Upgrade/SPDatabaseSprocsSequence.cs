using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

public abstract class SPDatabaseSprocsSequence : SPDatabaseSequence, IBuildVersioned
{
	private static Guid storedProcedureCheckSumId1 = new Guid("C017847A-635D-4358-AD4A-2F53857BF911");

	private static Guid storedProcedureCheckSumId2 = new Guid("C017847A-635D-4358-AD4A-2F53857BF912");

	private SPStoredProcedureVerifier m_spv;

	private Version m_sqlFileSignature1;

	private Version m_sqlFileSignature2;

	protected abstract string SqlFilePath { get; }

	protected virtual IXPathNavigable SqlXPathNavigable => null;

	public abstract Version TargetBuildVersion { get; }

	internal virtual bool RefreshTriggersAndViews => false;

	protected virtual string SchemaName => "dbo";

	protected virtual Guid StoredProcedureChecksumId1 => storedProcedureCheckSumId1;

	protected virtual Guid StoredProcedureChecksumId2 => storedProcedureCheckSumId2;

	protected virtual SPStoredProcedureVerifier StoredProcedureVerifier
	{
		get
		{
			if (m_spv == null)
			{
				if (SqlXPathNavigable != null)
				{
					m_spv = new SPStoredProcedureVerifier(base.SqlSession, base.Log, SqlXPathNavigable, 600, RefreshTriggersAndViews, SchemaName, NonModifiableFunctions);
				}
				else
				{
					m_spv = new SPStoredProcedureVerifier(base.SqlSession, base.Log, SqlFilePath, 600, RefreshTriggersAndViews, SchemaName, NonModifiableFunctions);
				}
				m_spv.SetPermissionManager(new SPDataAccessPermissionManager(SchemaName));
			}
			return m_spv;
		}
	}

	public virtual Version BuildVersion
	{
		get
		{
			return GetVersion(SPConstant.BuildVersionId, null);
		}
		set
		{
			SetVersion(SPConstant.BuildVersionId, value);
		}
	}

	public Version MinSupportedBuildVersion => SPConstant.MinSupportedBuildVersion;

	public override bool PlaceHolderSequence => 0 == base.Actions.Count;

	public override bool ContinueOnFailure => base.Session.InBootStrap;

	public override bool CanUpgrade => true;

	public override void Upgrade()
	{
		if (NeedsUpgrade && IsDatabaseSignatureChanged())
		{
			base.Log.DebugTag(3465762u, string.Format(CultureInfo.InvariantCulture, "Refreshing stored procedures and functions."));
			StoredProcedureVerifier.RefreshAll(createDBRoles: false);
			base.Upgrade();
		}
	}

	public override void PostUpgrade()
	{
		if (NeedsUpgrade && IsDatabaseSignatureChanged())
		{
			if (StoredProcedureVerifier.RetrieveIncorrectlyModifiedStoredProcedures())
			{
				throw new SPUpgradeException(SPResource.GetString("DatabaseUpgrade_FailedToCreateObjectsErrorMessage"));
			}
			UpdateVersionAndCheckSum();
		}
		base.PostUpgrade();
	}

	private static Version ConvertByteArrayToVersion(byte[] bytes, int offset)
	{
		int major = Math.Abs(BitConverter.ToInt32(bytes, offset));
		offset += 4;
		int minor = Math.Abs(BitConverter.ToInt32(bytes, offset));
		offset += 4;
		int build = Math.Abs(BitConverter.ToInt32(bytes, offset));
		offset += 4;
		int revision = Math.Abs(BitConverter.ToInt32(bytes, offset));
		return new Version(major, minor, build, revision);
	}

	private void InitDatabaseSignature()
	{
		if (!(m_sqlFileSignature1 != null))
		{
			byte[] sqlFileHash = StoredProcedureVerifier.SqlFileHash;
			if (sqlFileHash == null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "SQL file hash is null"));
			}
			if (sqlFileHash.Length != 32)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "SQL file hash size [{0}] is unexpected. expecting 32", new object[1] { sqlFileHash.Length }));
			}
			m_sqlFileSignature1 = ConvertByteArrayToVersion(sqlFileHash, 0);
			m_sqlFileSignature2 = ConvertByteArrayToVersion(sqlFileHash, 16);
		}
	}

	internal bool IsDatabaseSignatureChanged()
	{
		InitDatabaseSignature();
		Version version = SPDatabaseSequence.GetVersion(base.Database, StoredProcedureChecksumId1, null, base.SqlSession, null);
		Version version2 = SPDatabaseSequence.GetVersion(base.Database, StoredProcedureChecksumId2, null, base.SqlSession, null);
		if (version == null || version2 == null)
		{
			return true;
		}
		if (version.Equals(m_sqlFileSignature1) && version2.Equals(m_sqlFileSignature2))
		{
			return false;
		}
		return true;
	}

	private void UpdateVersionAndCheckSum()
	{
		base.Log.DebugTag(20492308u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to Update SchemaVersions for <Id:{0}, Version:{1}>,  <Id:{2}, Version:{3}>, <Id:{4}, Version:{5}> .", Convert.ToString(base.Id), Convert.ToString(base.TargetSchemaVersion), Convert.ToString(StoredProcedureChecksumId1), Convert.ToString(m_sqlFileSignature1), Convert.ToString(StoredProcedureChecksumId2), Convert.ToString(m_sqlFileSignature2)));
		string sqlstrCmd = "\r\n                EXEC proc_SetVersion @SchemaVersionId, @SchemaVersion\r\n                EXEC proc_SetVersion @CheckSumId1, @CheckSum1\r\n                EXEC proc_SetVersion @CheckSumId2, @CheckSum2";
		using SqlCommand sqlCommand = SPSqlCommandFactory.Make(sqlstrCmd);
		sqlCommand.Parameters.AddWithValue("@SchemaVersionId", base.Id);
		sqlCommand.Parameters.AddWithValue("@SchemaVersion", base.TargetSchemaVersion.ToString());
		sqlCommand.Parameters.AddWithValue("@CheckSumId1", StoredProcedureChecksumId1);
		sqlCommand.Parameters.AddWithValue("@CheckSum1", m_sqlFileSignature1.ToString());
		sqlCommand.Parameters.AddWithValue("@CheckSumId2", StoredProcedureChecksumId2);
		sqlCommand.Parameters.AddWithValue("@CheckSum2", m_sqlFileSignature2.ToString());
		base.SqlSession.ExecuteNonQuery(sqlCommand);
	}
}
