using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

public class ImportModelReceiver : SPFeatureReceiver
{
	private class LobSystemAssemblies
	{
		internal byte[] MainAssembly;

		internal List<byte[]> DependentAssemblies;
	}

	private const string FileSuffix = "_yyyy_MM_dd_HH_mm_ss_fff";

	private AdministrationMetadataCatalog amc;

	private XmlDocument modelDocument = new XmlDocument();

	private string modelFileName;

	private SPFarm parentFarm;

	private string featureName;

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Definition == null || properties.Definition.Properties == null)
		{
			ULS.SendTraceTag(2101529u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature definition is null or feature properties are null.");
			throw new ArgumentException(SPResource.GetString("ImportModel_InvalidFeatureDefinition"), "properties");
		}
		if (properties.Definition.Scope != SPFeatureScope.Farm)
		{
			ULS.SendTraceTag(2101530u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BDC import model feature receiver expects feature be 'Farm' scoped.");
			throw new ArgumentException(SPResource.GetString("ImportModel_FarmFeatureExpected"), "properties");
		}
		featureName = properties.Definition.DisplayName;
		ULS.SendTraceTag(2101531u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activating feature {0}.", featureName);
		parentFarm = properties.Definition.Farm;
		string featureFolder = GetFeatureFolder(properties.Definition);
		string modelFilePath = GetModelFilePath(properties.Definition.Properties["ModelFileName"], featureFolder);
		string[] resourceModelFilesPaths = GetResourceModelFilesPaths(properties.Definition.Properties["ResourceFiles"], featureFolder);
		ReadModel(modelFilePath);
		Dictionary<string, LobSystemAssemblies> lobSystemAssemblies = GetLobSystemAssemblies(properties.Definition.Properties, featureFolder);
		bool incrementalUpdate = GetIncrementalUpdate(properties.Definition.Properties["IncrementalUpdate"]);
		CreateAdministrationMetadataCatalog(properties.Definition.Properties["SiteUrl"]);
		ImportBdcArtifacts(featureFolder, modelFilePath, resourceModelFilesPaths, lobSystemAssemblies, incrementalUpdate);
		ULS.SendTraceTag(2101532u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature {0} was sucessfully activated.", featureName);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Definition == null || properties.Definition.Properties == null)
		{
			ULS.SendTraceTag(2101533u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature definition is null or feature properties are null.");
			throw new ArgumentException(SPResource.GetString("ImportModel_InvalidFeatureDefinition"), "properties");
		}
		featureName = properties.Definition.DisplayName;
		ULS.SendTraceTag(2101534u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Deactivating feature {0}.", featureName);
		parentFarm = properties.Definition.Farm;
		string featureFolder = GetFeatureFolder(properties.Definition);
		string modelFilePath = GetModelFilePath(properties.Definition.Properties["ModelFileName"], featureFolder);
		ReadModel(modelFilePath);
		bool incrementalUpdate = GetIncrementalUpdate(properties.Definition.Properties["IncrementalUpdate"]);
		CreateAdministrationMetadataCatalog(properties.Definition.Properties["SiteUrl"]);
		ExportAndDeleteModel(GetModelName(), featureFolder, incrementalUpdate);
		ULS.SendTraceTag(2101535u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature {0} was sucessfully deactivated.", featureName);
	}

	private static bool GetIncrementalUpdate(SPFeatureProperty incrementalUpdateProperty)
	{
		if (incrementalUpdateProperty == null || string.IsNullOrEmpty(incrementalUpdateProperty.Value))
		{
			return false;
		}
		try
		{
			return Convert.ToBoolean(incrementalUpdateProperty.Value, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(2101536u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid value for IncrementalUpdate property.");
			throw;
		}
	}

	private string SaveExistingModelAndDelete(string modelName, string featureFolder, out Dictionary<string, LobSystemAssemblies> exportedLobSystems)
	{
		string text = null;
		exportedLobSystems = null;
		if (string.IsNullOrEmpty(modelName))
		{
			return null;
		}
		Model model = GetModel(modelName);
		if (model == null)
		{
			return null;
		}
		ULS.SendTraceTag(2101537u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Saving the state of the existing '{0}' model", modelName);
		text = amc.ExportPackage(modelName, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
		exportedLobSystems = ExportLobSystem(model);
		ExportModel(text, featureFolder);
		DeleteModel(model, deleteNoCascade: false);
		ULS.SendTraceTag(2101538u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "State saved sucessfully for model '{0}'.");
		return text;
	}

	private static Dictionary<string, LobSystemAssemblies> ExportLobSystem(Model model)
	{
		LobSystemCollection ownedReferencedLobSystems = model.OwnedReferencedLobSystems;
		Dictionary<string, LobSystemAssemblies> dictionary = new Dictionary<string, LobSystemAssemblies>();
		foreach (LobSystem item in ownedReferencedLobSystems)
		{
			if (!item.HasProxyAssembly)
			{
				continue;
			}
			LobSystemAssemblies lobSystemAssemblies = new LobSystemAssemblies();
			IList<byte[]> allAssemblies = item.GetAllAssemblies();
			if (allAssemblies != null && allAssemblies.Count > 0)
			{
				lobSystemAssemblies.MainAssembly = allAssemblies[0];
				if (allAssemblies.Count > 1)
				{
					allAssemblies.RemoveAt(0);
					lobSystemAssemblies.DependentAssemblies = new List<byte[]>(allAssemblies.Count);
					lobSystemAssemblies.DependentAssemblies.AddRange(allAssemblies);
				}
			}
			dictionary.Add(item.Name, lobSystemAssemblies);
		}
		return dictionary;
	}

	private void ImportTheSavedModel(string modelContents, Dictionary<string, LobSystemAssemblies> lobSystemsAssemblies, bool incrementalUpdate)
	{
		Model model = ImportModel(modelContents, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties, incrementalUpdate);
		LobSystemCollection allReferencedLobSystems = model.AllReferencedLobSystems;
		foreach (LobSystem item in allReferencedLobSystems)
		{
			if (lobSystemsAssemblies.TryGetValue(item.Name, out var value) && value.MainAssembly != null)
			{
				item.PersistAssembly(value.MainAssembly, value.DependentAssemblies);
			}
		}
		ULS.SendTraceTag(2101539u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Imported the saved model.");
	}

	private string GetModelName()
	{
		XmlNodeList elementsByTagName = modelDocument.GetElementsByTagName("Model");
		if (elementsByTagName == null || elementsByTagName.Count != 1)
		{
			ULS.SendTraceTag(2101568u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Model file {0} is not valid. 'Model' root element not found.", modelFileName);
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidModelFile"), new object[1] { modelFileName }));
		}
		XmlAttribute xmlAttribute = elementsByTagName[0].Attributes["Name"];
		if (xmlAttribute == null)
		{
			ULS.SendTraceTag(2101569u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Model file {0} is not valid. 'Model' root element does not have a 'Name' attribute.", modelFileName);
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_ModelNoName"), new object[1] { modelFileName }));
		}
		return xmlAttribute.Value;
	}

	private string GetModelFilePath(SPFeatureProperty featureProperty, string featureFolder)
	{
		if (featureProperty == null || string.IsNullOrEmpty(featureProperty.Value))
		{
			throw new ArgumentException(SPResource.GetString("ImportModel_MissingModelFileName"), "featureProperty");
		}
		modelFileName = featureProperty.Value;
		string empty = string.Empty;
		try
		{
			empty = Path.Combine(featureFolder, modelFileName);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(2101570u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature property 'ModelFileName' has invalid value. Feature activation failed with the following message: {0}", ex.Message);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidPropertyValue"), new object[2] { "ModelFileName", ex.Message }));
		}
		if (!File.Exists(empty))
		{
			ULS.SendTraceTag(2101571u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Model file '{0}' does not exist. ", empty);
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_ModelFileNotFound"), new object[1] { empty }));
		}
		return empty;
	}

	private static string GetFeatureFolder(SPFeatureDefinition featureDefinition)
	{
		if (featureDefinition == null)
		{
			throw new ArgumentNullException("featureDefinition");
		}
		string text = Path.Combine(SPUtility.GetVersionedGenericSetupPath("Template\\Features", 15), featureDefinition.DisplayName);
		if (!Directory.Exists(text))
		{
			ULS.SendTraceTag(2101572u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature folder {0} does not exists.", text);
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_FeatureFolderNotFound"), new object[1] { text }));
		}
		return text;
	}

	private void ExportAndDeleteModel(string modelName, string targetDirectory, bool incrementalUpdate)
	{
		Model model = GetModel(modelName);
		if (model != null)
		{
			if (!incrementalUpdate)
			{
				string modelContents = amc.ExportPackage(modelName, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
				ExportModel(modelContents, targetDirectory);
			}
			DeleteModel(model, incrementalUpdate);
		}
	}

	private void ExportModel(string modelContents, string targetDirectory)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(modelFileName);
		string text = string.Format(CultureInfo.InvariantCulture, "{0}{1}.xml", new object[2]
		{
			Path.Combine(targetDirectory, fileNameWithoutExtension),
			DateTime.Now.ToString("_yyyy_MM_dd_HH_mm_ss_fff", CultureInfo.InvariantCulture)
		});
		using (StreamWriter streamWriter = new StreamWriter(text))
		{
			streamWriter.Write(modelContents);
			streamWriter.Flush();
		}
		ULS.SendTraceTag(2101573u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exported model '{0}' to file {1}.", modelFileName, text);
	}

	private Dictionary<string, LobSystemAssemblies> GetLobSystemAssemblies(SPFeaturePropertyCollection featurePropertyCollection, string featureFolder)
	{
		XmlNodeList elementsByTagName = modelDocument.GetElementsByTagName("LobSystem");
		Dictionary<string, string> dictionary = new Dictionary<string, string>(elementsByTagName.Count);
		foreach (XmlNode item in elementsByTagName)
		{
			XmlAttribute xmlAttribute = item.Attributes["Name"];
			if (xmlAttribute != null)
			{
				string value = xmlAttribute.Value;
				if (featurePropertyCollection[value] != null && !string.IsNullOrEmpty(featurePropertyCollection[value].Value))
				{
					string value2 = featurePropertyCollection[value].Value;
					dictionary.Add(value, value2);
				}
			}
		}
		Dictionary<string, LobSystemAssemblies> dictionary2 = new Dictionary<string, LobSystemAssemblies>();
		foreach (string key in dictionary.Keys)
		{
			string[] array = ParseSemicolonDelimitedNames(dictionary[key]);
			LobSystemAssemblies lobSystemAssemblies = new LobSystemAssemblies();
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					array[i] = Path.Combine(featureFolder, array[i]);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(2101574u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature property '{0}' has invalid value. Feature activation failed with the following message: {1}", key, ex.Message);
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidPropertyValue"), new object[2] { key, ex.Message }));
				}
				if (!File.Exists(array[i]))
				{
					ULS.SendTraceTag(2101575u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Assembly file '{0}' does not exist.", array[i]);
					throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_AssemblyFileNotFound"), new object[1] { array[i] }));
				}
				if (i == 0)
				{
					lobSystemAssemblies.MainAssembly = GetAssemblyBytes(array[0]);
					continue;
				}
				if (lobSystemAssemblies.DependentAssemblies == null)
				{
					lobSystemAssemblies.DependentAssemblies = new List<byte[]>(array.Length - 1);
				}
				lobSystemAssemblies.DependentAssemblies.Add(GetAssemblyBytes(array[i]));
			}
			dictionary2.Add(key, lobSystemAssemblies);
		}
		return dictionary2;
	}

	private static string[] GetResourceModelFilesPaths(SPFeatureProperty featureProperty, string featureFolder)
	{
		if (featureProperty == null || string.IsNullOrEmpty(featureProperty.Value))
		{
			return null;
		}
		string[] array = ParseSemicolonDelimitedNames(featureProperty.Value);
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				array[i] = Path.Combine(featureFolder, array[i]);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(2101576u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature property 'ResourceFiles' has invalid value. Feature activation failed with the following message: {0}", ex.Message);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidPropertyValue"), new object[2] { "ResourceFiles", ex.Message }));
			}
			if (!File.Exists(array[i]))
			{
				ULS.SendTraceTag(2101577u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Resource file {0} does not exist.", array[i]);
				throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_ResourceFileNotFound"), new object[1] { array[i] }));
			}
		}
		return array;
	}

	private void ReadModel(string modelFilePath)
	{
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(modelFilePath);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			modelDocument.Load(xmlTextReader);
		}
		catch (XmlException)
		{
			ULS.SendTraceTag(2101578u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Model file has invalid Xml.");
			throw;
		}
	}

	private void ImportBdcArtifacts(string featureFolder, string modelFilePath, string[] resourceFilesPaths, Dictionary<string, LobSystemAssemblies> lobSystemAssemblies, bool incrementalUpdate)
	{
		Model model = null;
		bool flag = false;
		string text = null;
		Dictionary<string, LobSystemAssemblies> exportedLobSystems = null;
		try
		{
			string modelName = GetModelName();
			bool incrementalUpdate2 = true;
			if (!incrementalUpdate)
			{
				text = SaveExistingModelAndDelete(modelName, featureFolder, out exportedLobSystems);
				incrementalUpdate2 = false;
			}
			else if (GetModel(modelName) == null)
			{
				incrementalUpdate2 = false;
			}
			model = ImportModelFromFile(modelFilePath, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties, incrementalUpdate2);
			if (resourceFilesPaths != null)
			{
				foreach (string filePath in resourceFilesPaths)
				{
					ImportModelFromFile(filePath, PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties, incrementalUpdate2);
				}
			}
			LobSystemCollection allReferencedLobSystems = model.AllReferencedLobSystems;
			foreach (LobSystem item in allReferencedLobSystems)
			{
				if (lobSystemAssemblies.TryGetValue(item.Name, out var value))
				{
					ULS.SendTraceTag(2101579u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Importing assemblies for {0} lob system.");
					if (value.MainAssembly != null)
					{
						item.PersistAssembly(value.MainAssembly, value.DependentAssemblies);
					}
				}
			}
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2101580u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error occurred during feature activation. Error Message: {0}", ex.Message);
			throw;
		}
		finally
		{
			if (!flag && !incrementalUpdate)
			{
				DeleteModel(model, deleteNoCascade: false);
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(2101581u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Model import failed, recovering previous model");
					ImportTheSavedModel(text, exportedLobSystems, incrementalUpdate);
				}
			}
		}
	}

	private Model ImportModelFromFile(string filePath, PackageContents packageContents, bool incrementalUpdate)
	{
		string fileContents;
		using (StreamReader streamReader = new StreamReader(filePath))
		{
			fileContents = streamReader.ReadToEnd();
		}
		ULS.SendTraceTag(2101582u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Importing {0} file.", filePath);
		return ImportModel(fileContents, packageContents, incrementalUpdate);
	}

	private Model ImportModel(string fileContents, PackageContents packageContents, bool incrementalUpdate)
	{
		string[] errors = null;
		Model model = null;
		try
		{
			model = amc.ImportPackage(fileContents, out errors, packageContents, null, incrementalUpdate, Guid.NewGuid());
		}
		catch (PackageFormatException)
		{
			ULS.SendTraceTag(2101583u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error occurred during import.");
			throw;
		}
		if (errors != null && errors.Length > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine();
			string[] array = errors;
			foreach (string value in array)
			{
				stringBuilder.AppendLine(value);
			}
			ULS.SendTraceTag(2101584u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Model file '{0}' has the following validation errors:{1}", modelFileName, stringBuilder.ToString());
			List<Entity> list = new List<Entity>(model.AllEntities);
			if (list.Count > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine();
				ActivationError[] array2 = Entity.Validate(list, amc);
				ActivationError[] array3 = array2;
				foreach (ActivationError activationError in array3)
				{
					stringBuilder2.AppendLine(activationError.ToString());
				}
				if (array2.Length > 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_EntityActivationFailed"), new object[2]
					{
						modelFileName,
						stringBuilder2.ToString()
					}), "ModelFileName");
				}
			}
		}
		return model;
	}

	private Model GetModel(string modelName)
	{
		Model model = null;
		try
		{
			return amc.GetModel(modelName);
		}
		catch (MetadataObjectNotFoundException)
		{
			return null;
		}
	}

	private SPSite GetSite(SPFeatureProperty siteUrlProperty)
	{
		string requestUrl;
		if (siteUrlProperty == null || string.IsNullOrEmpty(siteUrlProperty.Value))
		{
			ULS.SendTraceTag(2101585u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature definition is missing 'SiteUrl' property, determining default webApp.");
			requestUrl = GetDefaultWebAppUrl();
		}
		else
		{
			requestUrl = siteUrlProperty.Value;
		}
		try
		{
			return new SPSite(requestUrl);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(2101586u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Property 'SiteUrl' contains an invalid URL. Import failed with the following exception message: {0}", ex.Message);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidSiteUrl"), new object[1] { ex.Message }), "siteUrlProperty");
		}
	}

	private string GetDefaultWebAppUrl()
	{
		Uri uri = null;
		bool flag = true;
		SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(parentFarm);
		foreach (SPWebService item in sPWebServiceCollection)
		{
			foreach (SPWebApplication webApplication in item.WebApplications)
			{
				Uri responseUri = webApplication.GetResponseUri(SPUrlZone.Default);
				if (webApplication.IsAdministrationWebApplication || ((responseUri.Port != 80 || !responseUri.Scheme.ToUpperInvariant().Equals("HTTP")) && (responseUri.Port != 443 || !responseUri.Scheme.ToUpperInvariant().Equals("HTTPS"))))
				{
					continue;
				}
				if (uri == null)
				{
					flag = false;
					uri = responseUri;
					continue;
				}
				string[] array = responseUri.Host.Split('.');
				string[] array2 = uri.Host.Split('.');
				if (uri.Port == 80 && responseUri.Port == 443)
				{
					continue;
				}
				if (uri.Port == 443 && responseUri.Port == 80)
				{
					uri = responseUri;
				}
				else if (array2.Length > array.Length)
				{
					flag = false;
					uri = responseUri;
				}
				else if (array2.Length == array.Length)
				{
					bool flag2 = responseUri.Segments[0].ToUpperInvariant().Equals("WWW");
					bool flag3 = uri.Segments[0].ToUpperInvariant().Equals("WWW");
					if (!flag2 || flag3)
					{
						flag = ((flag2 || !flag3) ? true : false);
						continue;
					}
					flag = false;
					uri = responseUri;
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(2101588u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature {0} definition is missing 'SiteUrl' property and it cannot be determined.", featureName);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_CannotDetermineSiteUrl"), new object[1] { featureName }), "properties");
		}
		ULS.SendTraceTag(2101589u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Using {0} as default Web Application URL.", uri.OriginalString);
		return uri.OriginalString;
	}

	private void CreateAdministrationMetadataCatalog(SPFeatureProperty siteUrlProperty)
	{
		SPServiceContext serviceContext = null;
		SPSite sPSite = null;
		try
		{
			sPSite = GetSite(siteUrlProperty);
			serviceContext = SPServiceContext.GetContext(sPSite);
		}
		catch (Exception)
		{
			if (sPSite != null)
			{
				ULS.SendTraceTag(2101590u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to create context for the service using site {0}.", sPSite.Url);
			}
			throw;
		}
		finally
		{
			sPSite?.Dispose();
		}
		BdcService value = parentFarm.Services.GetValue<BdcService>();
		if (value == null)
		{
			ULS.SendTraceTag(2101592u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to contact BdcService.");
			throw new InvalidOperationException(SPResource.GetString("ImportModel_CannotContactBdcService"));
		}
		amc = value.GetAdministrationMetadataCatalog(serviceContext);
		if (amc == null)
		{
			ULS.SendTraceTag(2101593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to create AdministrationMetadataCatalog.");
			throw new InvalidOperationException(SPResource.GetString("ImportModel_CannotCreateAdminCatalog"));
		}
	}

	private static void DeleteModel(Model model, bool deleteNoCascade)
	{
		if (model == null)
		{
			return;
		}
		string name = model.Name;
		try
		{
			if (deleteNoCascade)
			{
				EntityCollection ownedEntities = model.OwnedEntities;
				foreach (Entity item in ownedEntities)
				{
					item.Deactivate();
				}
				model.DeleteNoCascade();
			}
			else
			{
				model.Delete();
			}
			ULS.SendTraceTag(2101594u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Deleted the {0} model.", name);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(2101595u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete the model {0}.", name);
			throw;
		}
	}

	private static byte[] GetAssemblyBytes(string assemblyPath)
	{
		if (string.IsNullOrEmpty(assemblyPath))
		{
			throw new ArgumentNullException("assemblyPath");
		}
		byte[] array = null;
		using FileStream fileStream = new FileStream(assemblyPath, FileMode.Open, FileAccess.Read);
		if (fileStream.Length < int.MaxValue)
		{
			array = new byte[fileStream.Length];
			return File.ReadAllBytes(assemblyPath);
		}
		ULS.SendTraceTag(2101596u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Assembly file '{0}' exceeds the maximum length of {1}.", assemblyPath, int.MaxValue);
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_AssemblyTooBig"), new object[1] { assemblyPath }));
	}

	private static string[] ParseSemicolonDelimitedNames(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return new string[0];
		}
		string[] array = value.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i].Trim();
		}
		return array;
	}
}
