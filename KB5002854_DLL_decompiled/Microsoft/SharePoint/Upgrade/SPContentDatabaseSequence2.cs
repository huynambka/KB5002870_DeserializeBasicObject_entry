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

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPContentDatabaseAction2))]
[BackwardsCompatibleSchemaVersion("15.0.13.0")]
[Guid("1A707EF5-45B2-4235-9327-021E5F9B8BB0")]
[Phase(2)]
[TargetSchemaVersion("16.0.7.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal sealed class SPContentDatabaseSequence2 : SPDatabaseWssSequence
{
	private class FeatureUpgader
	{
		private const string c_featureUpgradeVersions = "FeatureUpgradeVersions";

		private const string c_featureName = "Feature";

		private const string c_features = "Features";

		private const string c_id = "ID";

		private const string c_version = "Version";

		private SPContentDatabase ContentBase { get; set; }

		private SPLog Log { get; set; }

		private SqlSession SqlSession { get; set; }

		public FeatureUpgader(SPContentDatabase contentDB, SPLog log, SqlSession sqlSession)
		{
			ContentBase = contentDB;
			Log = log;
			SqlSession = sqlSession;
		}

		private long MaxFeatureIdForGhosting(SPFeatureDefinition featureDef)
		{
			long num = SPUpgradeSession.ConvertVersionToNumber(featureDef.Version);
			long num2 = num;
			long num3 = 0L;
			bool flag = false;
			foreach (SPFeatureUpgradeAction upgradeAction in featureDef.UpgradeActions)
			{
				long num4 = ((upgradeAction.VersionRange.EndVersion == null) ? num : SPUpgradeSession.ConvertVersionToNumber(upgradeAction.VersionRange.EndVersion));
				if (upgradeAction.SkipForGhostedViews)
				{
					long num5 = ((upgradeAction.VersionRange.BeginVersion == null) ? 0 : SPUpgradeSession.ConvertVersionToNumber(upgradeAction.VersionRange.BeginVersion));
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
					num2 = num3 + 1;
				}
				if (num2 <= num)
				{
					return num2;
				}
			}
			return 0L;
		}

		private Dictionary<Guid, Version> CollectFeatureVersions(string featureXml)
		{
			Dictionary<Guid, Version> dictionary = new Dictionary<Guid, Version>();
			if (!string.IsNullOrEmpty(featureXml))
			{
				try
				{
					using XmlReader xmlReader = XmlReader.Create(new StringReader(featureXml));
					while (xmlReader.Read())
					{
						if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "Feature")
						{
							dictionary.Add(new Guid(xmlReader.GetAttribute("ID")), new Version(xmlReader.GetAttribute("Version")));
						}
					}
				}
				catch (Exception ex)
				{
					Log.WarningTag(4490327u, string.Format(CultureInfo.InvariantCulture, "Exception occured when writing Feature node for ghosting: [{0}], skipping. {1}", new object[2] { featureXml, ex }));
				}
			}
			return dictionary;
		}

		private void WriteFeatureVersions(Dictionary<Guid, Version> newFeaturesDict)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter))
			{
				xmlWriter.WriteStartElement("Features");
				foreach (KeyValuePair<Guid, Version> item in newFeaturesDict)
				{
					xmlWriter.WriteStartElement("Feature");
					xmlWriter.WriteAttributeString("ID", item.Key.ToString("B"));
					xmlWriter.WriteAttributeString("Version", item.Value.ToString());
					xmlWriter.WriteEndElement();
					Log.DebugTag(4490328u, string.Format(CultureInfo.InvariantCulture, "Runtime feature Upgrader to Skip for Ghosted views for feature Id = {0} from version {1}", new object[2] { item.Key, item.Value }));
				}
				xmlWriter.WriteEndElement();
			}
			ContentBase.SetDatabaseInformation("FeatureUpgradeVersions", stringWriter.ToString());
		}

		public void BumpFeatureVersions()
		{
			try
			{
				Log.InfoTag(4490329u, "Start bump feature versions");
				BumpFeatureVersionsCore();
				Log.InfoTag(4490330u, "End bump feature versions");
			}
			catch (Exception ex)
			{
				Log.WarningTag(4490331u, string.Format(CultureInfo.InvariantCulture, "Exception occured when Bump Feature Vesions. {0}", new object[1] { ex }));
			}
		}

		private void BumpFeatureVersionsCore()
		{
			string databaseInformation = ContentBase.GetDatabaseInformation("FeatureUpgradeVersions");
			Dictionary<Guid, Version> dictionary = CollectFeatureVersions(databaseInformation);
			SPFarm local = SPFarm.Local;
			List<SPFeatureDefinition> featureDefintionList = local.FeatureDefinitions.GetFeatureDefintionList(15);
			Dictionary<Guid, Version> dictionary2 = new Dictionary<Guid, Version>();
			Dictionary<SPFeatureDefinition, long> dictionary3 = new Dictionary<SPFeatureDefinition, long>();
			bool flag = false;
			foreach (SPFeatureDefinition item in featureDefintionList)
			{
				try
				{
					SPFeatureScope scope = item.Scope;
					if (scope != SPFeatureScope.Site && scope != SPFeatureScope.Web)
					{
						continue;
					}
					Version version = item.Version;
					dictionary2.Add(item.Id, version);
					if (!dictionary.ContainsKey(item.Id) || !(dictionary[item.Id] == version))
					{
						flag = true;
						long num = MaxFeatureIdForGhosting(item);
						if (num > 0)
						{
							dictionary3.Add(item, num);
						}
					}
				}
				catch (SPException ex)
				{
					Log.WarningTag(4490332u, string.Format(CultureInfo.InvariantCulture, "Exception occured when querying feature with id [{0}], skipping. {1}", new object[2] { item.FeatureId, ex }));
				}
			}
			if (flag)
			{
				WriteFeatureVersions(dictionary2);
			}
			BumpSQLFeatureVersions(dictionary3);
		}

		private void BumpSQLFeatureVersions(Dictionary<SPFeatureDefinition, long> featureMaxVersionDict)
		{
			if (featureMaxVersionDict.Count == 0)
			{
				return;
			}
			foreach (KeyValuePair<SPFeatureDefinition, long> item in featureMaxVersionDict)
			{
				using SqlCommand sqlCommand = new SqlCommand("dbo.proc_UpdateUncustomizedFeatureVersion");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@FeatureId", SqlDbType.UniqueIdentifier);
				sqlParameter.Value = item.Key.Id;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
				sqlParameter2.Value = item.Key.Version.ToString();
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TargetVersion", SqlDbType.BigInt);
				sqlParameter3.Value = item.Value;
				Log.DebugTag(4490333u, string.Format(CultureInfo.InvariantCulture, "upgrade features [Id = {0}] from content database [{1}]", new object[2]
				{
					item.Key.Id,
					ContentBase
				}));
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
	}

	private SPContentDatabase ContentDatabase => base.UpgradableObject as SPContentDatabase;

	public override void PostUpgrade()
	{
		base.Log.InfoTag(2459585u, "Start SPContentDatabase2 PostUpgrade");
		DeprecateFeatures();
		if (ContentDatabase.SupportsSQLFeatureUpgrade)
		{
			FeatureUpgader featureUpgader = new FeatureUpgader(ContentDatabase, base.Log, base.SqlSession);
			featureUpgader.BumpFeatureVersions();
		}
		base.PostUpgrade();
		base.Log.InfoTag(2459586u, "End SPContentDatabase2 PostUpgrade");
	}

	private void DeprecateFeatures()
	{
		base.Log.InfoTag(2459587u, "Start DeprecateFeatures");
		List<Guid> list = SPManager.Instance.FeatureUpgradeConfiguration.DeprecateFeatureList(bContentOnly: true);
		if (list != null && list.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                    DECLARE @DeprecatedFeatures TABLE(\r\n                        FeatureId uniqueidentifier)\r\n                    ");
			foreach (Guid item in list)
			{
				stringBuilder.Append("INSERT INTO @DeprecatedFeatures VALUES ('");
				stringBuilder.Append(item.ToString());
				stringBuilder.Append("')\n");
				base.Log.DebugTag(2459588u, string.Format(CultureInfo.InvariantCulture, "Deprecating content scoped feature [Id = {0}] from content database [{1}]", new object[2] { item, ContentDatabase }));
			}
			stringBuilder.Append("\r\n                    DELETE\r\n                        FTVF\r\n                    FROM\r\n                        @DeprecatedFeatures AS DF\r\n                    INNER JOIN\r\n                        Features AS F\r\n                    ON\r\n                        F.FeatureId = DF.FeatureId\r\n                    CROSS APPLY\r\n                        TVF_Features_PK(F.SiteId, F.WebId, F.SolutionLevel, F.FeatureId) AS FTVF\r\n                    OPTION (FORCE ORDER) \r\n                    ");
			base.Log.VerboseTag(2459589u, stringBuilder.ToString());
			using SqlCommand command = SPSqlCommandFactory.Make(stringBuilder.ToString());
			base.SqlSession.ExecuteNonQuery(command);
		}
		base.Log.InfoTag(2459590u, "End DeprecateFeatures");
	}
}
