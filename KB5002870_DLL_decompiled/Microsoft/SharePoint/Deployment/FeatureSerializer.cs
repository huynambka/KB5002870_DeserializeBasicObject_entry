using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class FeatureSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		Guid featureId = new Guid(info.GetString("Id"));
		SPFeature result = null;
		SPWeb parentWeb = GetParentWeb(base.InfoHelper, base.ImportObjectManager);
		if (parentWeb != null)
		{
			InitializeLoggerObject("WebFeature", "FeatureDefinitionName");
		}
		else
		{
			InitializeLoggerObject("SiteFeature", "FeatureDefinitionName");
		}
		string versionString = null;
		if (base.InfoHelper.Contains("Version"))
		{
			versionString = info.GetString("Version");
		}
		Version version = SPUtility.CanonicalizeVersion(versionString);
		string properties = null;
		if (base.InfoHelper.Contains("Properties"))
		{
			properties = info.GetString("Properties");
		}
		if (parentWeb != null)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", parentWeb.ServerRelativeUrl));
			result = AddFeature(parentWeb.Features, featureId, version, properties, SPFeatureActivateFlags.Move);
		}
		else
		{
			SPSite site = base.ImportObjectManager.Site;
			SPFeatureActivateFlags activateFlags = ((!base.ImportObjectManager.CurrentWeb.IsRootWeb) ? SPFeatureActivateFlags.Activate : SPFeatureActivateFlags.Move);
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", site.ServerRelativeUrl));
			using (SPSite sPSite = new SPSite(site.Url))
			{
				result = AddFeature(sPSite.Features, featureId, version, properties, activateFlags);
			}
			site.ClearFeatures();
		}
		return result;
	}

	private SPFeature AddFeature(SPFeatureCollection features, Guid featureId, Version version, string properties, SPFeatureActivateFlags activateFlags)
	{
		SerializationInfo info = base.InfoHelper.Info;
		int @int = info.GetInt32("FeatureDefinitionScope");
		SPFeatureDefinitionScope sPFeatureDefinitionScope = (SPFeatureDefinitionScope)@int;
		SPFeatureDefinitionScope sPFeatureDefinitionScope2 = sPFeatureDefinitionScope;
		SPSite site = base.ImportObjectManager.Site;
		SPFeatureDefinition sPFeatureDefinition = ((site != null) ? features.GetFeatureDefinition(featureId, sPFeatureDefinitionScope2, site.CompatibilityLevel) : features.GetFeatureDefinition(featureId, sPFeatureDefinitionScope2));
		if (sPFeatureDefinitionScope2 == SPFeatureDefinitionScope.Web && sPFeatureDefinition == null)
		{
			string format = SPResource.GetString("FeatureReliesOnMissingSiteScopeSolution");
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, string.Format(CultureInfo.CurrentUICulture, format, new object[1] { featureId }));
			return null;
		}
		if (sPFeatureDefinitionScope2 == SPFeatureDefinitionScope.Site && sPFeatureDefinition == null)
		{
			if (base.ImportSettings.ActivateSolutions)
			{
				string text = SPResource.GetString("FeatureImportFailed");
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, text);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw new SPException(text);
				}
			}
			else
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("FeatureImportFailed"));
			}
			return null;
		}
		SPFeaturePropertyCollection sPFeaturePropertyCollection = null;
		SPFeature sPFeature = null;
		if (!string.IsNullOrEmpty(properties))
		{
			sPFeaturePropertyCollection = new SPFeaturePropertyCollection(null);
			sPFeaturePropertyCollection.BuildPropertyCollectionFromXml(properties);
		}
		if (features[featureId] == null)
		{
			try
			{
				int compatibilityLevel = ((sPFeatureDefinition != null) ? sPFeatureDefinition.CompatibilityLevel : (site?.CompatibilityLevel ?? SPUtility.ContextCompatibilityLevel));
				sPFeature = features.AddInternal(featureId, compatibilityLevel, version, sPFeaturePropertyCollection, activateFlags, force: false, fMarkOnly: false, sPFeatureDefinitionScope2);
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex.Message);
				sPFeature = null;
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
		else
		{
			try
			{
				sPFeature = features[featureId];
				sPFeature.Properties = sPFeaturePropertyCollection;
				sPFeature.CommitProperties();
			}
			catch (Exception ex2)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex2.Message);
				sPFeature = null;
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
		return sPFeature;
	}

	private static SPWeb GetParentWeb(SerializationInfoHelper infoHelper, ImportObjectManager objectManager)
	{
		if (infoHelper.Contains("WebId"))
		{
			Guid objectId = new Guid(infoHelper.Info.GetString("WebId"));
			if (objectId.Equals(Guid.Empty))
			{
				return null;
			}
			return objectManager.GetWeb(objectManager.GetTargetId(objectId));
		}
		return null;
	}

	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		GetDataFromObjectModel(obj, info, context);
	}

	protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
	{
		InitializeExport(info, context.Context as ExportStreamingContext);
		bool flag = false;
		if (obj == null)
		{
			throw new ArgumentNullException("exportObject");
		}
		ExportObject exportObject = obj as ExportObject;
		SPFeature sPFeature = exportObject.SPObject as SPFeature;
		if (!(sPFeature.Definition == null))
		{
			string text = sPFeature.Definition.RootDirectory;
			int num = text.LastIndexOf("\\") + 1;
			if (num >= 0)
			{
				text = text.Substring(num);
			}
			if (text.Length == 0)
			{
				flag = true;
				text = sPFeature.Definition.GetTitleWithDefault(CultureInfo.InvariantCulture);
			}
			base.LoggerObject = new SPLoggerObject("Feature", text);
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("Exporting"));
			if (!flag)
			{
				ExportRequirementsManager requirementsManager = base.ExportContext.RequirementsManager;
				requirementsManager.AddFeatureDefinition(sPFeature.Definition);
			}
			info.AddValue("Id", sPFeature.DefinitionId);
			info.AddValue("FeatureDefinitionName", text);
			info.AddValue("Version", sPFeature.Version.ToString(4));
			info.AddValue("IsUserSolutionFeature", flag);
			SPFeatureDefinitionScope featureDefinitionScope = sPFeature.FeatureDefinitionScope;
			info.AddValue("FeatureDefinitionScope", (int)featureDefinitionScope);
			if (sPFeature.Parent is SPWeb sPWeb)
			{
				info.AddValue("WebId", sPWeb.ID);
			}
			info.AddValue("Properties", SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(sPFeature.Properties));
		}
	}
}
