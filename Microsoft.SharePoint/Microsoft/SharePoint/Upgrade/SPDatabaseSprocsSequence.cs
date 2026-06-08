using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003333 RID: 13107
	public abstract class SPDatabaseSprocsSequence : SPDatabaseSequence, IBuildVersioned
	{
		// Token: 0x17009EDA RID: 40666
		// (get) Token: 0x0601EC57 RID: 126039
		protected abstract string SqlFilePath { get; }

		// Token: 0x17009EDB RID: 40667
		// (get) Token: 0x0601EC58 RID: 126040 RVA: 0x00A98C80 File Offset: 0x00A96E80
		protected virtual IXPathNavigable SqlXPathNavigable
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17009EDC RID: 40668
		// (get) Token: 0x0601EC59 RID: 126041
		public abstract Version TargetBuildVersion { get; }

		// Token: 0x17009EDD RID: 40669
		// (get) Token: 0x0601EC5A RID: 126042 RVA: 0x00A98C83 File Offset: 0x00A96E83
		internal virtual bool RefreshTriggersAndViews
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009EDE RID: 40670
		// (get) Token: 0x0601EC5B RID: 126043 RVA: 0x00A98C86 File Offset: 0x00A96E86
		protected virtual string SchemaName
		{
			get
			{
				return "dbo";
			}
		}

		// Token: 0x17009EDF RID: 40671
		// (get) Token: 0x0601EC5C RID: 126044 RVA: 0x00A98C8D File Offset: 0x00A96E8D
		protected virtual Guid StoredProcedureChecksumId1
		{
			get
			{
				return SPDatabaseSprocsSequence.storedProcedureCheckSumId1;
			}
		}

		// Token: 0x17009EE0 RID: 40672
		// (get) Token: 0x0601EC5D RID: 126045 RVA: 0x00A98C94 File Offset: 0x00A96E94
		protected virtual Guid StoredProcedureChecksumId2
		{
			get
			{
				return SPDatabaseSprocsSequence.storedProcedureCheckSumId2;
			}
		}

		// Token: 0x17009EE1 RID: 40673
		// (get) Token: 0x0601EC5E RID: 126046 RVA: 0x00A98C9C File Offset: 0x00A96E9C
		protected virtual SPStoredProcedureVerifier StoredProcedureVerifier
		{
			get
			{
				if (this.m_spv == null)
				{
					if (this.SqlXPathNavigable != null)
					{
						this.m_spv = new SPStoredProcedureVerifier(base.SqlSession, base.Log, this.SqlXPathNavigable, 600, this.RefreshTriggersAndViews, this.SchemaName, this.NonModifiableFunctions);
					}
					else
					{
						this.m_spv = new SPStoredProcedureVerifier(base.SqlSession, base.Log, this.SqlFilePath, 600, this.RefreshTriggersAndViews, this.SchemaName, this.NonModifiableFunctions);
					}
					this.m_spv.SetPermissionManager(new SPDataAccessPermissionManager(this.SchemaName));
				}
				return this.m_spv;
			}
		}

		// Token: 0x17009EE2 RID: 40674
		// (get) Token: 0x0601EC5F RID: 126047 RVA: 0x00A98D42 File Offset: 0x00A96F42
		// (set) Token: 0x0601EC60 RID: 126048 RVA: 0x00A98D50 File Offset: 0x00A96F50
		public virtual Version BuildVersion
		{
			get
			{
				return base.GetVersion(SPConstant.BuildVersionId, null);
			}
			set
			{
				base.SetVersion(SPConstant.BuildVersionId, value);
			}
		}

		// Token: 0x17009EE3 RID: 40675
		// (get) Token: 0x0601EC61 RID: 126049 RVA: 0x00A98D5E File Offset: 0x00A96F5E
		public Version MinSupportedBuildVersion
		{
			get
			{
				return SPConstant.MinSupportedBuildVersion;
			}
		}

		// Token: 0x17009EE4 RID: 40676
		// (get) Token: 0x0601EC62 RID: 126050 RVA: 0x00A98D65 File Offset: 0x00A96F65
		public override bool PlaceHolderSequence
		{
			get
			{
				return 0 == base.Actions.Count;
			}
		}

		// Token: 0x0601EC63 RID: 126051 RVA: 0x00A98D78 File Offset: 0x00A96F78
		public override void Upgrade()
		{
			if (this.NeedsUpgrade && this.IsDatabaseSignatureChanged())
			{
				base.Log.DebugTag(3465762U, string.Format(CultureInfo.InvariantCulture, "Refreshing stored procedures and functions.", new object[0]));
				this.StoredProcedureVerifier.RefreshAll(false);
				base.Upgrade();
			}
		}

		// Token: 0x0601EC64 RID: 126052 RVA: 0x00A98DCC File Offset: 0x00A96FCC
		public override void PostUpgrade()
		{
			if (this.NeedsUpgrade && this.IsDatabaseSignatureChanged())
			{
				if (this.StoredProcedureVerifier.RetrieveIncorrectlyModifiedStoredProcedures())
				{
					throw new SPUpgradeException(SPResource.GetString("DatabaseUpgrade_FailedToCreateObjectsErrorMessage", new object[0]));
				}
				this.UpdateVersionAndCheckSum();
			}
			base.PostUpgrade();
		}

		// Token: 0x17009EE5 RID: 40677
		// (get) Token: 0x0601EC65 RID: 126053 RVA: 0x00A98E18 File Offset: 0x00A97018
		public override bool ContinueOnFailure
		{
			get
			{
				return base.Session.InBootStrap;
			}
		}

		// Token: 0x17009EE6 RID: 40678
		// (get) Token: 0x0601EC66 RID: 126054 RVA: 0x00A98E25 File Offset: 0x00A97025
		public override bool CanUpgrade
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601EC67 RID: 126055 RVA: 0x00A98E28 File Offset: 0x00A97028
		private static Version ConvertByteArrayToVersion(byte[] bytes, int offset)
		{
			int num = Math.Abs(BitConverter.ToInt32(bytes, offset));
			offset += 4;
			int num2 = Math.Abs(BitConverter.ToInt32(bytes, offset));
			offset += 4;
			int num3 = Math.Abs(BitConverter.ToInt32(bytes, offset));
			offset += 4;
			int num4 = Math.Abs(BitConverter.ToInt32(bytes, offset));
			return new Version(num, num2, num3, num4);
		}

		// Token: 0x0601EC68 RID: 126056 RVA: 0x00A98E84 File Offset: 0x00A97084
		private void InitDatabaseSignature()
		{
			if (this.m_sqlFileSignature1 != null)
			{
				return;
			}
			byte[] sqlFileHash = this.StoredProcedureVerifier.SqlFileHash;
			if (sqlFileHash == null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "SQL file hash is null", new object[0]));
			}
			if (sqlFileHash.Length != 32)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "SQL file hash size [{0}] is unexpected. expecting 32", new object[] { sqlFileHash.Length }));
			}
			this.m_sqlFileSignature1 = SPDatabaseSprocsSequence.ConvertByteArrayToVersion(sqlFileHash, 0);
			this.m_sqlFileSignature2 = SPDatabaseSprocsSequence.ConvertByteArrayToVersion(sqlFileHash, 16);
		}

		// Token: 0x0601EC69 RID: 126057 RVA: 0x00A98F14 File Offset: 0x00A97114
		internal bool IsDatabaseSignatureChanged()
		{
			this.InitDatabaseSignature();
			Version version = SPDatabaseSequence.GetVersion(base.Database, this.StoredProcedureChecksumId1, null, base.SqlSession, null);
			Version version2 = SPDatabaseSequence.GetVersion(base.Database, this.StoredProcedureChecksumId2, null, base.SqlSession, null);
			return version == null || version2 == null || !version.Equals(this.m_sqlFileSignature1) || !version2.Equals(this.m_sqlFileSignature2);
		}

		// Token: 0x0601EC6A RID: 126058 RVA: 0x00A98F90 File Offset: 0x00A97190
		private void UpdateVersionAndCheckSum()
		{
			base.Log.DebugTag(20492308U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to Update SchemaVersions for <Id:{0}, Version:{1}>,  <Id:{2}, Version:{3}>, <Id:{4}, Version:{5}> .", new object[]
			{
				Convert.ToString(base.Id),
				Convert.ToString(base.TargetSchemaVersion),
				Convert.ToString(this.StoredProcedureChecksumId1),
				Convert.ToString(this.m_sqlFileSignature1),
				Convert.ToString(this.StoredProcedureChecksumId2),
				Convert.ToString(this.m_sqlFileSignature2)
			}));
			string text = "\r\n                EXEC proc_SetVersion @SchemaVersionId, @SchemaVersion\r\n                EXEC proc_SetVersion @CheckSumId1, @CheckSum1\r\n                EXEC proc_SetVersion @CheckSumId2, @CheckSum2";
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
			{
				sqlCommand.Parameters.AddWithValue("@SchemaVersionId", base.Id);
				sqlCommand.Parameters.AddWithValue("@SchemaVersion", base.TargetSchemaVersion.ToString());
				sqlCommand.Parameters.AddWithValue("@CheckSumId1", this.StoredProcedureChecksumId1);
				sqlCommand.Parameters.AddWithValue("@CheckSum1", this.m_sqlFileSignature1.ToString());
				sqlCommand.Parameters.AddWithValue("@CheckSumId2", this.StoredProcedureChecksumId2);
				sqlCommand.Parameters.AddWithValue("@CheckSum2", this.m_sqlFileSignature2.ToString());
				base.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x040193DD RID: 103389
		private static Guid storedProcedureCheckSumId1 = new Guid("C017847A-635D-4358-AD4A-2F53857BF911");

		// Token: 0x040193DE RID: 103390
		private static Guid storedProcedureCheckSumId2 = new Guid("C017847A-635D-4358-AD4A-2F53857BF912");

		// Token: 0x040193DF RID: 103391
		private SPStoredProcedureVerifier m_spv;

		// Token: 0x040193E0 RID: 103392
		private Version m_sqlFileSignature1;

		// Token: 0x040193E1 RID: 103393
		private Version m_sqlFileSignature2;
	}
}
