using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SharePoint.ClientExtensions.Deployment;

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
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if ((SPPersistedObject)(object)properties.Definition == (SPPersistedObject)null || properties.Definition.Properties == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Feature definition is null or feature properties are null.");
			throw new ArgumentException(Resources.ResourceManager.GetString("ImportModel_InvalidFeatureDefinition"), "properties");
		}
		if ((int)properties.Definition.Scope != 0)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "BDC import model feature receiver expects feature be 'Farm' scoped.");
			throw new ArgumentException(Resources.ResourceManager.GetString("ImportModel_FarmFeatureExpected"), "properties");
		}
		featureName = ((SPPersistedObject)properties.Definition).DisplayName;
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Activating feature {0}.", featureName);
		parentFarm = ((SPPersistedObject)properties.Definition).Farm;
		string featureFolder = GetFeatureFolder(properties.Definition);
		string modelFilePath = GetModelFilePath(properties.Definition.Properties["ModelFileName"], featureFolder);
		string[] resourceModelFilesPaths = GetResourceModelFilesPaths(properties.Definition.Properties["ResourceFiles"], featureFolder);
		ReadModel(modelFilePath);
		Dictionary<string, LobSystemAssemblies> lobSystemAssemblies = GetLobSystemAssemblies(properties.Definition.Properties, featureFolder);
		bool incrementalUpdate = GetIncrementalUpdate(properties.Definition.Properties["IncrementalUpdate"]);
		CreateAdministrationMetadataCatalog(properties.Definition.Properties["SiteUrl"]);
		ImportBdcArtifacts(featureFolder, modelFilePath, resourceModelFilesPaths, lobSystemAssemblies, incrementalUpdate);
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Feature {0} was sucessfully activated.", featureName);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if ((SPPersistedObject)(object)properties.Definition == (SPPersistedObject)null || properties.Definition.Properties == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Feature definition is null or feature properties are null.");
			throw new ArgumentException(Resources.ResourceManager.GetString("ImportModel_InvalidFeatureDefinition"), "properties");
		}
		featureName = ((SPPersistedObject)properties.Definition).DisplayName;
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Deactivating feature {0}.", featureName);
		parentFarm = ((SPPersistedObject)properties.Definition).Farm;
		string featureFolder = GetFeatureFolder(properties.Definition);
		string modelFilePath = GetModelFilePath(properties.Definition.Properties["ModelFileName"], featureFolder);
		ReadModel(modelFilePath);
		bool incrementalUpdate = GetIncrementalUpdate(properties.Definition.Properties["IncrementalUpdate"]);
		CreateAdministrationMetadataCatalog(properties.Definition.Properties["SiteUrl"]);
		ExportAndDeleteModel(GetModelName(), featureFolder, incrementalUpdate);
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Feature {0} was sucessfully deactivated.", featureName);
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
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid value for IncrementalUpdate property.");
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
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Saving the state of the existing '{0}' model", modelName);
		text = amc.ExportPackage(modelName, (PackageContents)15);
		exportedLobSystems = ExportLobSystem(model);
		ExportModel(text, featureFolder);
		DeleteModel(model, deleteNoCascade: false);
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "State saved sucessfully for model '{0}'.");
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
			dictionary.Add(((MetadataObject)item).Name, lobSystemAssemblies);
		}
		return dictionary;
	}

	private void ImportTheSavedModel(string modelContents, Dictionary<string, LobSystemAssemblies> lobSystemsAssemblies, bool incrementalUpdate)
	{
		Model val = ImportModel(modelContents, (PackageContents)15, incrementalUpdate);
		LobSystemCollection allReferencedLobSystems = val.AllReferencedLobSystems;
		foreach (LobSystem item in allReferencedLobSystems)
		{
			if (lobSystemsAssemblies.TryGetValue(((MetadataObject)item).Name, out var value) && value.MainAssembly != null)
			{
				item.PersistAssembly(value.MainAssembly, (IList<byte[]>)value.DependentAssemblies);
			}
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Imported the saved model.");
	}

	private string GetModelName()
	{
		XmlNodeList elementsByTagName = modelDocument.GetElementsByTagName("Model");
		if (elementsByTagName == null || elementsByTagName.Count != 1)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Model file {0} is not valid. 'Model' root element not found.", modelFileName);
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_InvalidModelFile"), new object[1] { modelFileName }));
		}
		XmlAttribute xmlAttribute = elementsByTagName[0].Attributes["Name"];
		if (xmlAttribute == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Model file {0} is not valid. 'Model' root element does not have a 'Name' attribute.", modelFileName);
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_ModelNoName"), new object[1] { modelFileName }));
		}
		return xmlAttribute.Value;
	}

	private string GetModelFilePath(SPFeatureProperty featureProperty, string featureFolder)
	{
		if (featureProperty == null || string.IsNullOrEmpty(featureProperty.Value))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ImportModel_MissingModelFileName"), "properties");
		}
		modelFileName = featureProperty.Value;
		string empty = string.Empty;
		try
		{
			empty = Path.Combine(featureFolder, modelFileName);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Feature property 'ModelFileName' has invalid value. Feature activation failed with the following message: {0}", ex.Message);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_InvalidPropertyValue"), new object[2] { "ModelFileName", ex.Message }));
		}
		if (!File.Exists(empty))
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Model file '{0}' does not exist. ", empty);
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_ModelFileNotFound"), new object[1] { empty }));
		}
		return empty;
	}

	private static string GetFeatureFolder(SPFeatureDefinition featureDefinition)
	{
		if ((SPPersistedObject)(object)featureDefinition == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("featureDefinition");
		}
		string text = Path.Combine(SPUtility.GetVersionedGenericSetupPath("Template\\Features", featureDefinition.CompatibilityLevel), ((SPPersistedObject)featureDefinition).DisplayName);
		if (!Directory.Exists(text))
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Feature folder {0} does not exists.", text);
			throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_FeatureFolderNotFound"), new object[1] { text }));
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
				string modelContents = amc.ExportPackage(modelName, (PackageContents)15);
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
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exported model '{0}' to file {1}.", modelFileName, text);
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
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Feature property '{0}' has invalid value. Feature activation failed with the following message: {1}", key, ex.Message);
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_InvalidPropertyValue"), new object[2] { key, ex.Message }));
				}
				if (!File.Exists(array[i]))
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Assembly file '{0}' does not exist.", array[i]);
					throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_AssemblyFileNotFound"), new object[1] { array[i] }));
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
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Feature property 'ResourceFiles' has invalid value. Feature activation failed with the following message: {0}", ex.Message);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_InvalidPropertyValue"), new object[2] { "ResourceFiles", ex.Message }));
			}
			if (!File.Exists(array[i]))
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Resource file {0} does not exist.", array[i]);
				throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_ResourceFileNotFound"), new object[1] { array[i] }));
			}
		}
		return array;
	}

	private void ReadModel(string modelFilePath)
	{
		try
		{
			using XmlReader reader = XmlReader.Create(modelFilePath);
			modelDocument.Load(reader);
		}
		catch (XmlException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Model file has invalid Xml.");
			throw;
		}
	}

	private void ImportBdcArtifacts(string featureFolder, string modelFilePath, string[] resourceFilesPaths, Dictionary<string, LobSystemAssemblies> lobSystemAssemblies, bool incrementalUpdate)
	{
		Model val = null;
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
			val = ImportModelFromFile(modelFilePath, (PackageContents)15, incrementalUpdate2);
			if (resourceFilesPaths != null)
			{
				foreach (string filePath in resourceFilesPaths)
				{
					ImportModelFromFile(filePath, (PackageContents)14, incrementalUpdate2);
				}
			}
			LobSystemCollection allReferencedLobSystems = val.AllReferencedLobSystems;
			foreach (LobSystem item in allReferencedLobSystems)
			{
				if (lobSystemAssemblies.TryGetValue(((MetadataObject)item).Name, out var value))
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Importing assemblies for {0} lob system.");
					if (value.MainAssembly != null)
					{
						item.PersistAssembly(value.MainAssembly, (IList<byte[]>)value.DependentAssemblies);
					}
				}
			}
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error occurred during feature activation. Error Message: {0}", ex.Message);
			throw;
		}
		finally
		{
			if (!flag && !incrementalUpdate)
			{
				DeleteModel(val, deleteNoCascade: false);
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Model import failed, recovering previous model");
					ImportTheSavedModel(text, exportedLobSystems, incrementalUpdate);
				}
			}
		}
	}

	private Model ImportModelFromFile(string filePath, PackageContents packageContents, bool incrementalUpdate)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		string fileContents;
		using (StreamReader streamReader = new StreamReader(filePath))
		{
			fileContents = streamReader.ReadToEnd();
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Importing {0} file.", filePath);
		return ImportModel(fileContents, packageContents, incrementalUpdate);
	}

	private Model ImportModel(string fileContents, PackageContents packageContents, bool incrementalUpdate)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		string[] array = null;
		Model val = null;
		try
		{
			val = amc.ImportPackage(fileContents, ref array, packageContents, (string)null, incrementalUpdate, Guid.NewGuid());
		}
		catch (PackageFormatException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error occurred during import.");
			throw;
		}
		if (array != null && array.Length > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine();
			string[] array2 = array;
			foreach (string value in array2)
			{
				stringBuilder.AppendLine(value);
			}
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Model file '{0}' has the following validation errors:{1}", modelFileName, stringBuilder.ToString());
			List<Entity> list = new List<Entity>((IEnumerable<Entity>)val.AllEntities);
			if (list.Count > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine();
				ActivationError[] array3 = Entity.Validate((IList<Entity>)list, amc);
				ActivationError[] array4 = array3;
				foreach (ActivationError val2 in array4)
				{
					stringBuilder2.AppendLine(((object)val2).ToString());
				}
				if (array3.Length > 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_EntityActivationFailed"), new object[2]
					{
						modelFileName,
						stringBuilder2.ToString()
					}), "ModelFileName");
				}
			}
		}
		return val;
	}

	private Model GetModel(string modelName)
	{
		Model val = null;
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
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		string text;
		if (siteUrlProperty == null || string.IsNullOrEmpty(siteUrlProperty.Value))
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Feature definition is missing 'SiteUrl' property, determining default webApp.");
			text = GetDefaultWebAppUrl();
		}
		else
		{
			text = siteUrlProperty.Value;
		}
		try
		{
			return new SPSite(text);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Property 'SiteUrl' contains an invalid URL. Import failed with the following exception message: {0}", ex.Message);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_InvalidSiteUrl"), new object[1] { ex.Message }), "properties");
		}
	}

	private string GetDefaultWebAppUrl()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		Uri uri = null;
		bool flag = true;
		SPWebServiceCollection val = new SPWebServiceCollection(parentFarm);
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				Uri responseUri = item2.GetResponseUri((SPUrlZone)0);
				if (item2.IsAdministrationWebApplication || ((responseUri.Port != 80 || !responseUri.Scheme.ToUpperInvariant().Equals("HTTP")) && (responseUri.Port != 443 || !responseUri.Scheme.ToUpperInvariant().Equals("HTTPS"))))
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
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Feature {0} definition is missing 'SiteUrl' property and it cannot be determined.", featureName);
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_CannotDetermineSiteUrl"), new object[1] { featureName }), "properties");
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Using {0} as default Web Application URL.", uri.OriginalString);
		return uri.OriginalString;
	}

	private void CreateAdministrationMetadataCatalog(SPFeatureProperty siteUrlProperty)
	{
		SPServiceContext val = null;
		SPSite val2 = null;
		try
		{
			val2 = GetSite(siteUrlProperty);
			val = SPServiceContext.GetContext(val2);
		}
		catch (Exception)
		{
			if (val2 != null)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Failed to create context for the service using site {0}.", val2.Url);
			}
			throw;
		}
		finally
		{
			if (val2 != null)
			{
				val2.Dispose();
			}
		}
		BdcService value = ((SPPersistedObjectCollection<SPService>)(object)parentFarm.Services).GetValue<BdcService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to contact BdcService.");
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ImportModel_CannotContactBdcService"));
		}
		amc = value.GetAdministrationMetadataCatalog(val);
		if (amc == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to create AdministrationMetadataCatalog.");
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ImportModel_CannotCreateAdminCatalog"));
		}
	}

	private static void DeleteModel(Model model, bool deleteNoCascade)
	{
		if (model == null)
		{
			return;
		}
		string name = ((MetadataObject)model).Name;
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
				((MetadataObject)model).Delete();
			}
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleted the {0} model.", name);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Failed to delete the model {0}.", name);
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
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Assembly file '{0}' exceeds the maximum length of {1}.", assemblyPath, int.MaxValue);
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ImportModel_AssemblyTooBig"), new object[1] { assemblyPath }));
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
