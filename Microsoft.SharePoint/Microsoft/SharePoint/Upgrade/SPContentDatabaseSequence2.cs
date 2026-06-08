using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003340 RID: 13120
	[BackwardsCompatibleSchemaVersion("15.0.13.0")]
	[Phase(2)]
	[TargetSchemaVersion("16.0.7.0")]
	[ActionBaseType(typeof(SPContentDatabaseAction2))]
	[TargetUpgradableObject(typeof(SPContentDatabase))]
	[Guid("1A707EF5-45B2-4235-9327-021E5F9B8BB0")]
	internal sealed class SPContentDatabaseSequence2 : SPDatabaseWssSequence
	{
		// Token: 0x17009F06 RID: 40710
		// (get) Token: 0x0601ECAA RID: 126122 RVA: 0x00A9A1F4 File Offset: 0x00A983F4
		private SPContentDatabase ContentDatabase
		{
			get
			{
				return base.UpgradableObject as SPContentDatabase;
			}
		}

		// Token: 0x0601ECAB RID: 126123 RVA: 0x00A9A204 File Offset: 0x00A98404
		public override void PostUpgrade()
		{
			base.Log.InfoTag(2459585U, "Start SPContentDatabase2 PostUpgrade");
			this.DeprecateFeatures();
			if (this.ContentDatabase.SupportsSQLFeatureUpgrade)
			{
				SPContentDatabaseSequence2.FeatureUpgader featureUpgader = new SPContentDatabaseSequence2.FeatureUpgader(this.ContentDatabase, base.Log, base.SqlSession);
				featureUpgader.BumpFeatureVersions();
			}
			base.PostUpgrade();
			base.Log.InfoTag(2459586U, "End SPContentDatabase2 PostUpgrade");
		}

		// Token: 0x0601ECAC RID: 126124 RVA: 0x00A9A274 File Offset: 0x00A98474
		private void DeprecateFeatures()
		{
			base.Log.InfoTag(2459587U, "Start DeprecateFeatures");
			List<Guid> list = SPManager.Instance.FeatureUpgradeConfiguration.DeprecateFeatureList(true);
			if (list != null && list.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\r\n                    DECLARE @DeprecatedFeatures TABLE(\r\n                        FeatureId uniqueidentifier)\r\n                    ");
				foreach (Guid guid in list)
				{
					stringBuilder.Append("INSERT INTO @DeprecatedFeatures VALUES ('");
					stringBuilder.Append(guid.ToString());
					stringBuilder.Append("')\n");
					base.Log.DebugTag(2459588U, string.Format(CultureInfo.InvariantCulture, "Deprecating content scoped feature [Id = {0}] from content database [{1}]", new object[] { guid, this.ContentDatabase }));
				}
				stringBuilder.Append("\r\n                    DELETE\r\n                        FTVF\r\n                    FROM\r\n                        @DeprecatedFeatures AS DF\r\n                    INNER JOIN\r\n                        Features AS F\r\n                    ON\r\n                        F.FeatureId = DF.FeatureId\r\n                    CROSS APPLY\r\n                        TVF_Features_PK(F.SiteId, F.WebId, F.SolutionLevel, F.FeatureId) AS FTVF\r\n                    OPTION (FORCE ORDER) \r\n                    ");
				base.Log.VerboseTag(2459589U, stringBuilder.ToString());
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(stringBuilder.ToString()))
				{
					base.SqlSession.ExecuteNonQuery(sqlCommand);
				}
			}
			base.Log.InfoTag(2459590U, "End DeprecateFeatures");
		}

		// Token: 0x02003341 RID: 13121
		private class FeatureUpgader
		{
			// Token: 0x0601ECAE RID: 126126 RVA: 0x00A9A3E0 File Offset: 0x00A985E0
			public FeatureUpgader(SPContentDatabase contentDB, SPLog log, SqlSession sqlSession)
			{
				this.ContentBase = contentDB;
				this.Log = log;
				this.SqlSession = sqlSession;
			}

			// Token: 0x17009F07 RID: 40711
			// (get) Token: 0x0601ECAF RID: 126127 RVA: 0x00A9A3FD File Offset: 0x00A985FD
			// (set) Token: 0x0601ECB0 RID: 126128 RVA: 0x00A9A405 File Offset: 0x00A98605
			private SPContentDatabase ContentBase { get; set; }

			// Token: 0x17009F08 RID: 40712
			// (get) Token: 0x0601ECB1 RID: 126129 RVA: 0x00A9A40E File Offset: 0x00A9860E
			// (set) Token: 0x0601ECB2 RID: 126130 RVA: 0x00A9A416 File Offset: 0x00A98616
			private SPLog Log { get; set; }

			// Token: 0x17009F09 RID: 40713
			// (get) Token: 0x0601ECB3 RID: 126131 RVA: 0x00A9A41F File Offset: 0x00A9861F
			// (set) Token: 0x0601ECB4 RID: 126132 RVA: 0x00A9A427 File Offset: 0x00A98627
			private SqlSession SqlSession { get; set; }

			// Token: 0x0601ECB5 RID: 126133 RVA: 0x00A9A430 File Offset: 0x00A98630
			private long MaxFeatureIdForGhosting(SPFeatureDefinition featureDef)
			{
				long num = SPUpgradeSession.ConvertVersionToNumber(featureDef.Version);
				long num2 = num;
				long num3 = 0L;
				bool flag = false;
				foreach (SPFeatureUpgradeAction spfeatureUpgradeAction in featureDef.UpgradeActions)
				{
					long num4 = ((spfeatureUpgradeAction.VersionRange.EndVersion == null) ? num : SPUpgradeSession.ConvertVersionToNumber(spfeatureUpgradeAction.VersionRange.EndVersion));
					if (spfeatureUpgradeAction.SkipForGhostedViews)
					{
						long num5 = ((spfeatureUpgradeAction.VersionRange.BeginVersion == null) ? 0L : SPUpgradeSession.ConvertVersionToNumber(spfeatureUpgradeAction.VersionRange.BeginVersion));
						if (num4 >= num2 && num5 < num2)
						{
							num2 = num5;
							flag = true;
						}
					}
					else if (num4 > num3)
					{
						num3 = num4;
					}
				}
				if (flag)
				{
					if (num2 <= num3)
					{
						num2 = num3 + 1L;
					}
					if (num2 <= num)
					{
						return num2;
					}
				}
				return 0L;
			}

			// Token: 0x0601ECB6 RID: 126134 RVA: 0x00A9A520 File Offset: 0x00A98720
			private Dictionary<Guid, Version> CollectFeatureVersions(string featureXml)
			{
				Dictionary<Guid, Version> dictionary = new Dictionary<Guid, Version>();
				if (!string.IsNullOrEmpty(featureXml))
				{
					try
					{
						using (XmlReader xmlReader = XmlReader.Create(new StringReader(featureXml)))
						{
							while (xmlReader.Read())
							{
								if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "Feature")
								{
									dictionary.Add(new Guid(xmlReader.GetAttribute("ID")), new Version(xmlReader.GetAttribute("Version")));
								}
							}
						}
					}
					catch (Exception ex)
					{
						this.Log.WarningTag(4490327U, string.Format(CultureInfo.InvariantCulture, "Exception occured when writing Feature node for ghosting: [{0}], skipping. {1}", new object[] { featureXml, ex }));
					}
				}
				return dictionary;
			}

			// Token: 0x0601ECB7 RID: 126135 RVA: 0x00A9A5F4 File Offset: 0x00A987F4
			private void WriteFeatureVersions(Dictionary<Guid, Version> newFeaturesDict)
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter))
				{
					xmlWriter.WriteStartElement("Features");
					foreach (KeyValuePair<Guid, Version> keyValuePair in newFeaturesDict)
					{
						xmlWriter.WriteStartElement("Feature");
						xmlWriter.WriteAttributeString("ID", keyValuePair.Key.ToString("B"));
						xmlWriter.WriteAttributeString("Version", keyValuePair.Value.ToString());
						xmlWriter.WriteEndElement();
						this.Log.DebugTag(4490328U, string.Format(CultureInfo.InvariantCulture, "Runtime feature Upgrader to Skip for Ghosted views for feature Id = {0} from version {1}", new object[] { keyValuePair.Key, keyValuePair.Value }));
					}
					xmlWriter.WriteEndElement();
				}
				this.ContentBase.SetDatabaseInformation("FeatureUpgradeVersions", stringWriter.ToString());
			}

			// Token: 0x0601ECB8 RID: 126136 RVA: 0x00A9A720 File Offset: 0x00A98920
			public void BumpFeatureVersions()
			{
				try
				{
					this.Log.InfoTag(4490329U, "Start bump feature versions");
					this.BumpFeatureVersionsCore();
					this.Log.InfoTag(4490330U, "End bump feature versions");
				}
				catch (Exception ex)
				{
					this.Log.WarningTag(4490331U, string.Format(CultureInfo.InvariantCulture, "Exception occured when Bump Feature Vesions. {0}", new object[] { ex }));
				}
			}

			// Token: 0x0601ECB9 RID: 126137 RVA: 0x00A9A7A0 File Offset: 0x00A989A0
			private void BumpFeatureVersionsCore()
			{
				string databaseInformation = this.ContentBase.GetDatabaseInformation("FeatureUpgradeVersions");
				Dictionary<Guid, Version> dictionary = this.CollectFeatureVersions(databaseInformation);
				SPFarm local = SPFarm.Local;
				List<SPFeatureDefinition> featureDefintionList = local.FeatureDefinitions.GetFeatureDefintionList(15);
				Dictionary<Guid, Version> dictionary2 = new Dictionary<Guid, Version>();
				Dictionary<SPFeatureDefinition, long> dictionary3 = new Dictionary<SPFeatureDefinition, long>();
				bool flag = false;
				foreach (SPFeatureDefinition spfeatureDefinition in featureDefintionList)
				{
					try
					{
						SPFeatureScope scope = spfeatureDefinition.Scope;
						if (scope == SPFeatureScope.Site || scope == SPFeatureScope.Web)
						{
							Version version = spfeatureDefinition.Version;
							dictionary2.Add(spfeatureDefinition.Id, version);
							if (!dictionary.ContainsKey(spfeatureDefinition.Id) || !(dictionary[spfeatureDefinition.Id] == version))
							{
								flag = true;
								long num = this.MaxFeatureIdForGhosting(spfeatureDefinition);
								if (num > 0L)
								{
									dictionary3.Add(spfeatureDefinition, num);
								}
							}
						}
					}
					catch (SPException ex)
					{
						this.Log.WarningTag(4490332U, string.Format(CultureInfo.InvariantCulture, "Exception occured when querying feature with id [{0}], skipping. {1}", new object[] { spfeatureDefinition.FeatureId, ex }));
					}
				}
				if (flag)
				{
					this.WriteFeatureVersions(dictionary2);
				}
				this.BumpSQLFeatureVersions(dictionary3);
			}

			// Token: 0x0601ECBA RID: 126138 RVA: 0x00A9A908 File Offset: 0x00A98B08
			private void BumpSQLFeatureVersions(Dictionary<SPFeatureDefinition, long> featureMaxVersionDict)
			{
				if (featureMaxVersionDict.Count == 0)
				{
					return;
				}
				foreach (KeyValuePair<SPFeatureDefinition, long> keyValuePair in featureMaxVersionDict)
				{
					using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_UpdateUncustomizedFeatureVersion"))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						SqlParameter sqlParameter = sqlCommand.Parameters.Add("@FeatureId", SqlDbType.UniqueIdentifier);
						sqlParameter.Value = keyValuePair.Key.Id;
						SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
						sqlParameter2.Value = keyValuePair.Key.Version.ToString();
						SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TargetVersion", SqlDbType.BigInt);
						sqlParameter3.Value = keyValuePair.Value;
						this.Log.DebugTag(4490333U, string.Format(CultureInfo.InvariantCulture, "upgrade features [Id = {0}] from content database [{1}]", new object[]
						{
							keyValuePair.Key.Id,
							this.ContentBase
						}));
						this.SqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
			}

			// Token: 0x04019496 RID: 103574
			private const string c_featureUpgradeVersions = "FeatureUpgradeVersions";

			// Token: 0x04019497 RID: 103575
			private const string c_featureName = "Feature";

			// Token: 0x04019498 RID: 103576
			private const string c_features = "Features";

			// Token: 0x04019499 RID: 103577
			private const string c_id = "ID";

			// Token: 0x0401949A RID: 103578
			private const string c_version = "Version";
		}
	}
}
