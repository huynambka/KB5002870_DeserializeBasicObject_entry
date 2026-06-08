using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001780 RID: 6016
	internal class FeatureSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F98E RID: 63886 RVA: 0x006196A8 File Offset: 0x006178A8
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			Guid guid = new Guid(info.GetString("Id"));
			SPFeature spfeature = null;
			SPWeb parentWeb = FeatureSerializer.GetParentWeb(base.InfoHelper, base.ImportObjectManager);
			if (parentWeb != null)
			{
				base.InitializeLoggerObject("WebFeature", "FeatureDefinitionName");
			}
			else
			{
				base.InitializeLoggerObject("SiteFeature", "FeatureDefinitionName");
			}
			string text = null;
			if (base.InfoHelper.Contains("Version"))
			{
				text = info.GetString("Version");
			}
			Version version = SPUtility.CanonicalizeVersion(text);
			string text2 = null;
			if (base.InfoHelper.Contains("Properties"))
			{
				text2 = info.GetString("Properties");
			}
			if (parentWeb != null)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", new object[] { parentWeb.ServerRelativeUrl }));
				spfeature = this.AddFeature(parentWeb.Features, guid, version, text2, SPFeatureActivateFlags.Move);
			}
			else
			{
				SPSite site = base.ImportObjectManager.Site;
				SPFeatureActivateFlags spfeatureActivateFlags = (base.ImportObjectManager.CurrentWeb.IsRootWeb ? SPFeatureActivateFlags.Move : SPFeatureActivateFlags.Activate);
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", new object[] { site.ServerRelativeUrl }));
				using (SPSite spsite = new SPSite(site.Url))
				{
					spfeature = this.AddFeature(spsite.Features, guid, version, text2, spfeatureActivateFlags);
				}
				site.ClearFeatures();
			}
			return spfeature;
		}

		// Token: 0x0600F98F RID: 63887 RVA: 0x00619854 File Offset: 0x00617A54
		private SPFeature AddFeature(SPFeatureCollection features, Guid featureId, Version version, string properties, SPFeatureActivateFlags activateFlags)
		{
			SerializationInfo info = base.InfoHelper.Info;
			int @int = info.GetInt32("FeatureDefinitionScope");
			SPFeatureDefinitionScope spfeatureDefinitionScope = (SPFeatureDefinitionScope)@int;
			SPFeatureDefinitionScope spfeatureDefinitionScope2 = spfeatureDefinitionScope;
			SPSite site = base.ImportObjectManager.Site;
			SPFeatureDefinition spfeatureDefinition = ((site != null) ? features.GetFeatureDefinition(featureId, spfeatureDefinitionScope2, site.CompatibilityLevel) : features.GetFeatureDefinition(featureId, spfeatureDefinitionScope2));
			if (spfeatureDefinitionScope2 == SPFeatureDefinitionScope.Web && spfeatureDefinition == null)
			{
				string @string = SPResource.GetString("FeatureReliesOnMissingSiteScopeSolution", new object[0]);
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, string.Format(CultureInfo.CurrentUICulture, @string, new object[] { featureId }));
				return null;
			}
			if (spfeatureDefinitionScope2 == SPFeatureDefinitionScope.Site && spfeatureDefinition == null)
			{
				if (base.ImportSettings.ActivateSolutions)
				{
					string string2 = SPResource.GetString("FeatureImportFailed", new object[0]);
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, string2);
					if (base.ImportSettings.HaltOnWarning)
					{
						throw new SPException(string2);
					}
				}
				else
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("FeatureImportFailed", new object[0]));
				}
				return null;
			}
			SPFeaturePropertyCollection spfeaturePropertyCollection = null;
			SPFeature spfeature = null;
			if (!string.IsNullOrEmpty(properties))
			{
				spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
				spfeaturePropertyCollection.BuildPropertyCollectionFromXml(properties);
			}
			if (features[featureId] == null)
			{
				try
				{
					int num = ((spfeatureDefinition != null) ? spfeatureDefinition.CompatibilityLevel : ((site != null) ? site.CompatibilityLevel : SPUtility.ContextCompatibilityLevel));
					return features.AddInternal(featureId, num, version, spfeaturePropertyCollection, activateFlags, false, false, spfeatureDefinitionScope2);
				}
				catch (Exception ex)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex.Message);
					spfeature = null;
					if (base.ImportSettings.HaltOnWarning)
					{
						throw;
					}
					return spfeature;
				}
			}
			try
			{
				spfeature = features[featureId];
				spfeature.Properties = spfeaturePropertyCollection;
				spfeature.CommitProperties();
			}
			catch (Exception ex2)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex2.Message);
				spfeature = null;
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
			return spfeature;
		}

		// Token: 0x0600F990 RID: 63888 RVA: 0x00619A94 File Offset: 0x00617C94
		private static SPWeb GetParentWeb(SerializationInfoHelper infoHelper, ImportObjectManager objectManager)
		{
			if (!infoHelper.Contains("WebId"))
			{
				return null;
			}
			Guid guid = new Guid(infoHelper.Info.GetString("WebId"));
			if (guid.Equals(Guid.Empty))
			{
				return null;
			}
			return objectManager.GetWeb(objectManager.GetTargetId(guid));
		}

		// Token: 0x0600F991 RID: 63889 RVA: 0x00619AE6 File Offset: 0x00617CE6
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			this.GetDataFromObjectModel(obj, info, context);
		}

		// Token: 0x0600F992 RID: 63890 RVA: 0x00619AF4 File Offset: 0x00617CF4
		protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
		{
			base.InitializeExport(info, context.Context as ExportStreamingContext);
			bool flag = false;
			if (obj == null)
			{
				throw new ArgumentNullException("exportObject");
			}
			ExportObject exportObject = obj as ExportObject;
			SPFeature spfeature = exportObject.SPObject as SPFeature;
			if (spfeature.Definition == null)
			{
				return;
			}
			string text = spfeature.Definition.RootDirectory;
			int num = text.LastIndexOf("\\") + 1;
			if (num >= 0)
			{
				text = text.Substring(num);
			}
			if (text.Length == 0)
			{
				flag = true;
				text = spfeature.Definition.GetTitleWithDefault(CultureInfo.InvariantCulture);
			}
			base.LoggerObject = new SPLoggerObject("Feature", text);
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("Exporting", new object[0]));
			if (!flag)
			{
				ExportRequirementsManager requirementsManager = base.ExportContext.RequirementsManager;
				requirementsManager.AddFeatureDefinition(spfeature.Definition);
			}
			info.AddValue("Id", spfeature.DefinitionId);
			info.AddValue("FeatureDefinitionName", text);
			info.AddValue("Version", spfeature.Version.ToString(4));
			info.AddValue("IsUserSolutionFeature", flag);
			SPFeatureDefinitionScope featureDefinitionScope = spfeature.FeatureDefinitionScope;
			info.AddValue("FeatureDefinitionScope", (int)featureDefinitionScope);
			SPWeb spweb = spfeature.Parent as SPWeb;
			if (spweb != null)
			{
				info.AddValue("WebId", spweb.ID);
			}
			info.AddValue("Properties", SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(spfeature.Properties));
		}
	}
}
