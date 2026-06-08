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

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200103B RID: 4155
	public class ImportModelReceiver : SPFeatureReceiver
	{
		// Token: 0x0600A887 RID: 43143 RVA: 0x00442968 File Offset: 0x00440B68
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (properties.Definition == null || properties.Definition.Properties == null)
			{
				ULS.SendTraceTag(2101529U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature definition is null or feature properties are null.");
				throw new ArgumentException(SPResource.GetString("ImportModel_InvalidFeatureDefinition", new object[0]), "properties");
			}
			if (properties.Definition.Scope != SPFeatureScope.Farm)
			{
				ULS.SendTraceTag(2101530U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BDC import model feature receiver expects feature be 'Farm' scoped.");
				throw new ArgumentException(SPResource.GetString("ImportModel_FarmFeatureExpected", new object[0]), "properties");
			}
			this.featureName = properties.Definition.DisplayName;
			ULS.SendTraceTag(2101531U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Activating feature {0}.", new object[] { this.featureName });
			this.parentFarm = properties.Definition.Farm;
			string featureFolder = ImportModelReceiver.GetFeatureFolder(properties.Definition);
			string modelFilePath = this.GetModelFilePath(properties.Definition.Properties["ModelFileName"], featureFolder);
			string[] resourceModelFilesPaths = ImportModelReceiver.GetResourceModelFilesPaths(properties.Definition.Properties["ResourceFiles"], featureFolder);
			this.ReadModel(modelFilePath);
			Dictionary<string, ImportModelReceiver.LobSystemAssemblies> lobSystemAssemblies = this.GetLobSystemAssemblies(properties.Definition.Properties, featureFolder);
			bool incrementalUpdate = ImportModelReceiver.GetIncrementalUpdate(properties.Definition.Properties["IncrementalUpdate"]);
			this.CreateAdministrationMetadataCatalog(properties.Definition.Properties["SiteUrl"]);
			this.ImportBdcArtifacts(featureFolder, modelFilePath, resourceModelFilesPaths, lobSystemAssemblies, incrementalUpdate);
			ULS.SendTraceTag(2101532U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature {0} was sucessfully activated.", new object[] { this.featureName });
		}

		// Token: 0x0600A888 RID: 43144 RVA: 0x00442B28 File Offset: 0x00440D28
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (properties.Definition == null || properties.Definition.Properties == null)
			{
				ULS.SendTraceTag(2101533U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature definition is null or feature properties are null.");
				throw new ArgumentException(SPResource.GetString("ImportModel_InvalidFeatureDefinition", new object[0]), "properties");
			}
			this.featureName = properties.Definition.DisplayName;
			ULS.SendTraceTag(2101534U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Deactivating feature {0}.", new object[] { this.featureName });
			this.parentFarm = properties.Definition.Farm;
			string featureFolder = ImportModelReceiver.GetFeatureFolder(properties.Definition);
			string modelFilePath = this.GetModelFilePath(properties.Definition.Properties["ModelFileName"], featureFolder);
			this.ReadModel(modelFilePath);
			bool incrementalUpdate = ImportModelReceiver.GetIncrementalUpdate(properties.Definition.Properties["IncrementalUpdate"]);
			this.CreateAdministrationMetadataCatalog(properties.Definition.Properties["SiteUrl"]);
			this.ExportAndDeleteModel(this.GetModelName(), featureFolder, incrementalUpdate);
			ULS.SendTraceTag(2101535U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature {0} was sucessfully deactivated.", new object[] { this.featureName });
		}

		// Token: 0x0600A889 RID: 43145 RVA: 0x00442C78 File Offset: 0x00440E78
		private static bool GetIncrementalUpdate(SPFeatureProperty incrementalUpdateProperty)
		{
			if (incrementalUpdateProperty == null || string.IsNullOrEmpty(incrementalUpdateProperty.Value))
			{
				return false;
			}
			bool flag;
			try
			{
				flag = Convert.ToBoolean(incrementalUpdateProperty.Value, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(2101536U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid value for IncrementalUpdate property.");
				throw;
			}
			return flag;
		}

		// Token: 0x0600A88A RID: 43146 RVA: 0x00442CD4 File Offset: 0x00440ED4
		private string SaveExistingModelAndDelete(string modelName, string featureFolder, out Dictionary<string, ImportModelReceiver.LobSystemAssemblies> exportedLobSystems)
		{
			exportedLobSystems = null;
			if (string.IsNullOrEmpty(modelName))
			{
				return null;
			}
			Model model = this.GetModel(modelName);
			if (model == null)
			{
				return null;
			}
			ULS.SendTraceTag(2101537U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Saving the state of the existing '{0}' model", new object[] { modelName });
			string text = this.amc.ExportPackage(modelName, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
			exportedLobSystems = ImportModelReceiver.ExportLobSystem(model);
			this.ExportModel(text, featureFolder);
			ImportModelReceiver.DeleteModel(model, false);
			ULS.SendTraceTag(2101538U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "State saved sucessfully for model '{0}'.");
			return text;
		}

		// Token: 0x0600A88B RID: 43147 RVA: 0x00442D5C File Offset: 0x00440F5C
		private static Dictionary<string, ImportModelReceiver.LobSystemAssemblies> ExportLobSystem(Model model)
		{
			LobSystemCollection ownedReferencedLobSystems = model.OwnedReferencedLobSystems;
			Dictionary<string, ImportModelReceiver.LobSystemAssemblies> dictionary = new Dictionary<string, ImportModelReceiver.LobSystemAssemblies>();
			foreach (LobSystem lobSystem in ownedReferencedLobSystems)
			{
				if (lobSystem.HasProxyAssembly)
				{
					ImportModelReceiver.LobSystemAssemblies lobSystemAssemblies = new ImportModelReceiver.LobSystemAssemblies();
					IList<byte[]> allAssemblies = lobSystem.GetAllAssemblies();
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
					dictionary.Add(lobSystem.Name, lobSystemAssemblies);
				}
			}
			return dictionary;
		}

		// Token: 0x0600A88C RID: 43148 RVA: 0x00442E24 File Offset: 0x00441024
		private void ImportTheSavedModel(string modelContents, Dictionary<string, ImportModelReceiver.LobSystemAssemblies> lobSystemsAssemblies, bool incrementalUpdate)
		{
			Model model = this.ImportModel(modelContents, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties, incrementalUpdate);
			LobSystemCollection allReferencedLobSystems = model.AllReferencedLobSystems;
			foreach (LobSystem lobSystem in allReferencedLobSystems)
			{
				ImportModelReceiver.LobSystemAssemblies lobSystemAssemblies;
				if (lobSystemsAssemblies.TryGetValue(lobSystem.Name, out lobSystemAssemblies) && lobSystemAssemblies.MainAssembly != null)
				{
					lobSystem.PersistAssembly(lobSystemAssemblies.MainAssembly, lobSystemAssemblies.DependentAssemblies);
				}
			}
			ULS.SendTraceTag(2101539U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Imported the saved model.");
		}

		// Token: 0x0600A88D RID: 43149 RVA: 0x00442EBC File Offset: 0x004410BC
		private string GetModelName()
		{
			XmlNodeList elementsByTagName = this.modelDocument.GetElementsByTagName("Model");
			if (elementsByTagName == null || elementsByTagName.Count != 1)
			{
				ULS.SendTraceTag(2101568U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Model file {0} is not valid. 'Model' root element not found.", new object[] { this.modelFileName });
				throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidModelFile", new object[0]), new object[] { this.modelFileName }));
			}
			XmlAttribute xmlAttribute = elementsByTagName[0].Attributes["Name"];
			if (xmlAttribute == null)
			{
				ULS.SendTraceTag(2101569U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Model file {0} is not valid. 'Model' root element does not have a 'Name' attribute.", new object[] { this.modelFileName });
				throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_ModelNoName", new object[0]), new object[] { this.modelFileName }));
			}
			return xmlAttribute.Value;
		}

		// Token: 0x0600A88E RID: 43150 RVA: 0x00442FBC File Offset: 0x004411BC
		private string GetModelFilePath(SPFeatureProperty featureProperty, string featureFolder)
		{
			if (featureProperty == null || string.IsNullOrEmpty(featureProperty.Value))
			{
				throw new ArgumentException(SPResource.GetString("ImportModel_MissingModelFileName", new object[0]), "featureProperty");
			}
			this.modelFileName = featureProperty.Value;
			string text = string.Empty;
			try
			{
				text = Path.Combine(featureFolder, this.modelFileName);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(2101570U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature property 'ModelFileName' has invalid value. Feature activation failed with the following message: {0}", new object[] { ex.Message });
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidPropertyValue", new object[0]), new object[] { "ModelFileName", ex.Message }));
			}
			if (!File.Exists(text))
			{
				ULS.SendTraceTag(2101571U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Model file '{0}' does not exist. ", new object[] { text });
				throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_ModelFileNotFound", new object[0]), new object[] { text }));
			}
			return text;
		}

		// Token: 0x0600A88F RID: 43151 RVA: 0x004430E4 File Offset: 0x004412E4
		private static string GetFeatureFolder(SPFeatureDefinition featureDefinition)
		{
			if (featureDefinition == null)
			{
				throw new ArgumentNullException("featureDefinition");
			}
			string text = Path.Combine(SPUtility.GetVersionedGenericSetupPath("Template\\Features", 15), featureDefinition.DisplayName);
			if (!Directory.Exists(text))
			{
				ULS.SendTraceTag(2101572U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature folder {0} does not exists.", new object[] { text });
				throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_FeatureFolderNotFound", new object[0]), new object[] { text }));
			}
			return text;
		}

		// Token: 0x0600A890 RID: 43152 RVA: 0x00443174 File Offset: 0x00441374
		private void ExportAndDeleteModel(string modelName, string targetDirectory, bool incrementalUpdate)
		{
			Model model = this.GetModel(modelName);
			if (model == null)
			{
				return;
			}
			if (!incrementalUpdate)
			{
				string text = this.amc.ExportPackage(modelName, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
				this.ExportModel(text, targetDirectory);
			}
			ImportModelReceiver.DeleteModel(model, incrementalUpdate);
		}

		// Token: 0x0600A891 RID: 43153 RVA: 0x004431B0 File Offset: 0x004413B0
		private void ExportModel(string modelContents, string targetDirectory)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(this.modelFileName);
			string text = string.Format(CultureInfo.InvariantCulture, "{0}{1}.xml", new object[]
			{
				Path.Combine(targetDirectory, fileNameWithoutExtension),
				DateTime.Now.ToString("_yyyy_MM_dd_HH_mm_ss_fff", CultureInfo.InvariantCulture)
			});
			using (StreamWriter streamWriter = new StreamWriter(text))
			{
				streamWriter.Write(modelContents);
				streamWriter.Flush();
			}
			ULS.SendTraceTag(2101573U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exported model '{0}' to file {1}.", new object[] { this.modelFileName, text });
		}

		// Token: 0x0600A892 RID: 43154 RVA: 0x00443268 File Offset: 0x00441468
		private Dictionary<string, ImportModelReceiver.LobSystemAssemblies> GetLobSystemAssemblies(SPFeaturePropertyCollection featurePropertyCollection, string featureFolder)
		{
			XmlNodeList elementsByTagName = this.modelDocument.GetElementsByTagName("LobSystem");
			Dictionary<string, string> dictionary = new Dictionary<string, string>(elementsByTagName.Count);
			foreach (object obj in elementsByTagName)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttribute xmlAttribute = xmlNode.Attributes["Name"];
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
			Dictionary<string, ImportModelReceiver.LobSystemAssemblies> dictionary2 = new Dictionary<string, ImportModelReceiver.LobSystemAssemblies>();
			foreach (string text in dictionary.Keys)
			{
				string[] array = ImportModelReceiver.ParseSemicolonDelimitedNames(dictionary[text]);
				ImportModelReceiver.LobSystemAssemblies lobSystemAssemblies = new ImportModelReceiver.LobSystemAssemblies();
				for (int i = 0; i < array.Length; i++)
				{
					try
					{
						array[i] = Path.Combine(featureFolder, array[i]);
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(2101574U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature property '{0}' has invalid value. Feature activation failed with the following message: {1}", new object[] { text, ex.Message });
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidPropertyValue", new object[0]), new object[] { text, ex.Message }));
					}
					if (!File.Exists(array[i]))
					{
						ULS.SendTraceTag(2101575U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Assembly file '{0}' does not exist.", new object[] { array[i] });
						throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_AssemblyFileNotFound", new object[0]), new object[] { array[i] }));
					}
					if (i == 0)
					{
						lobSystemAssemblies.MainAssembly = ImportModelReceiver.GetAssemblyBytes(array[0]);
					}
					else
					{
						if (lobSystemAssemblies.DependentAssemblies == null)
						{
							lobSystemAssemblies.DependentAssemblies = new List<byte[]>(array.Length - 1);
						}
						lobSystemAssemblies.DependentAssemblies.Add(ImportModelReceiver.GetAssemblyBytes(array[i]));
					}
				}
				dictionary2.Add(text, lobSystemAssemblies);
			}
			return dictionary2;
		}

		// Token: 0x0600A893 RID: 43155 RVA: 0x00443514 File Offset: 0x00441714
		private static string[] GetResourceModelFilesPaths(SPFeatureProperty featureProperty, string featureFolder)
		{
			if (featureProperty == null || string.IsNullOrEmpty(featureProperty.Value))
			{
				return null;
			}
			string[] array = ImportModelReceiver.ParseSemicolonDelimitedNames(featureProperty.Value);
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					array[i] = Path.Combine(featureFolder, array[i]);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(2101576U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature property 'ResourceFiles' has invalid value. Feature activation failed with the following message: {0}", new object[] { ex.Message });
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidPropertyValue", new object[0]), new object[] { "ResourceFiles", ex.Message }));
				}
				if (!File.Exists(array[i]))
				{
					ULS.SendTraceTag(2101577U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Resource file {0} does not exist.", new object[] { array[i] });
					throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_ResourceFileNotFound", new object[0]), new object[] { array[i] }));
				}
			}
			return array;
		}

		// Token: 0x0600A894 RID: 43156 RVA: 0x0044363C File Offset: 0x0044183C
		private void ReadModel(string modelFilePath)
		{
			try
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(modelFilePath))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					this.modelDocument.Load(xmlTextReader);
				}
			}
			catch (XmlException)
			{
				ULS.SendTraceTag(2101578U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Model file has invalid Xml.");
				throw;
			}
		}

		// Token: 0x0600A895 RID: 43157 RVA: 0x004436A8 File Offset: 0x004418A8
		private void ImportBdcArtifacts(string featureFolder, string modelFilePath, string[] resourceFilesPaths, Dictionary<string, ImportModelReceiver.LobSystemAssemblies> lobSystemAssemblies, bool incrementalUpdate)
		{
			Model model = null;
			bool flag = false;
			string text = null;
			Dictionary<string, ImportModelReceiver.LobSystemAssemblies> dictionary = null;
			try
			{
				string modelName = this.GetModelName();
				bool flag2 = true;
				if (!incrementalUpdate)
				{
					text = this.SaveExistingModelAndDelete(modelName, featureFolder, out dictionary);
					flag2 = false;
				}
				else if (this.GetModel(modelName) == null)
				{
					flag2 = false;
				}
				model = this.ImportModelFromFile(modelFilePath, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties, flag2);
				if (resourceFilesPaths != null)
				{
					foreach (string text2 in resourceFilesPaths)
					{
						this.ImportModelFromFile(text2, PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties, flag2);
					}
				}
				LobSystemCollection allReferencedLobSystems = model.AllReferencedLobSystems;
				foreach (LobSystem lobSystem in allReferencedLobSystems)
				{
					ImportModelReceiver.LobSystemAssemblies lobSystemAssemblies2;
					if (lobSystemAssemblies.TryGetValue(lobSystem.Name, out lobSystemAssemblies2))
					{
						ULS.SendTraceTag(2101579U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Importing assemblies for {0} lob system.");
						if (lobSystemAssemblies2.MainAssembly != null)
						{
							lobSystem.PersistAssembly(lobSystemAssemblies2.MainAssembly, lobSystemAssemblies2.DependentAssemblies);
						}
					}
				}
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2101580U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error occurred during feature activation. Error Message: {0}", new object[] { ex.Message });
				throw;
			}
			finally
			{
				if (!flag && !incrementalUpdate)
				{
					ImportModelReceiver.DeleteModel(model, false);
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(2101581U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Model import failed, recovering previous model");
						this.ImportTheSavedModel(text, dictionary, incrementalUpdate);
					}
				}
			}
		}

		// Token: 0x0600A896 RID: 43158 RVA: 0x00443854 File Offset: 0x00441A54
		private Model ImportModelFromFile(string filePath, PackageContents packageContents, bool incrementalUpdate)
		{
			string text;
			using (StreamReader streamReader = new StreamReader(filePath))
			{
				text = streamReader.ReadToEnd();
			}
			ULS.SendTraceTag(2101582U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Importing {0} file.", new object[] { filePath });
			return this.ImportModel(text, packageContents, incrementalUpdate);
		}

		// Token: 0x0600A897 RID: 43159 RVA: 0x004438B8 File Offset: 0x00441AB8
		private Model ImportModel(string fileContents, PackageContents packageContents, bool incrementalUpdate)
		{
			string[] array = null;
			Model model = null;
			try
			{
				model = this.amc.ImportPackage(fileContents, out array, packageContents, null, incrementalUpdate, Guid.NewGuid());
			}
			catch (PackageFormatException)
			{
				ULS.SendTraceTag(2101583U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error occurred during import.");
				throw;
			}
			if (array != null && array.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine();
				foreach (string text in array)
				{
					stringBuilder.AppendLine(text);
				}
				ULS.SendTraceTag(2101584U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Model file '{0}' has the following validation errors:{1}", new object[]
				{
					this.modelFileName,
					stringBuilder.ToString()
				});
				List<Entity> list = new List<Entity>(model.AllEntities);
				if (list.Count > 0)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.AppendLine();
					ActivationError[] array3 = Entity.Validate(list, this.amc);
					foreach (ActivationError activationError in array3)
					{
						stringBuilder2.AppendLine(activationError.ToString());
					}
					if (array3.Length > 0)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_EntityActivationFailed", new object[0]), new object[]
						{
							this.modelFileName,
							stringBuilder2.ToString()
						}), "ModelFileName");
					}
				}
			}
			return model;
		}

		// Token: 0x0600A898 RID: 43160 RVA: 0x00443A30 File Offset: 0x00441C30
		private Model GetModel(string modelName)
		{
			Model model = null;
			try
			{
				model = this.amc.GetModel(modelName);
			}
			catch (MetadataObjectNotFoundException)
			{
				return null;
			}
			return model;
		}

		// Token: 0x0600A899 RID: 43161 RVA: 0x00443A68 File Offset: 0x00441C68
		private SPSite GetSite(SPFeatureProperty siteUrlProperty)
		{
			string text;
			if (siteUrlProperty == null || string.IsNullOrEmpty(siteUrlProperty.Value))
			{
				ULS.SendTraceTag(2101585U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature definition is missing 'SiteUrl' property, determining default webApp.");
				text = this.GetDefaultWebAppUrl();
			}
			else
			{
				text = siteUrlProperty.Value;
			}
			SPSite spsite;
			try
			{
				spsite = new SPSite(text);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(2101586U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Property 'SiteUrl' contains an invalid URL. Import failed with the following exception message: {0}", new object[] { ex.Message });
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_InvalidSiteUrl", new object[0]), new object[] { ex.Message }), "siteUrlProperty");
			}
			return spsite;
		}

		// Token: 0x0600A89A RID: 43162 RVA: 0x00443B28 File Offset: 0x00441D28
		private string GetDefaultWebAppUrl()
		{
			Uri uri = null;
			bool flag = true;
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(this.parentFarm);
			foreach (SPWebService spwebService in spwebServiceCollection)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					Uri responseUri = spwebApplication.GetResponseUri(SPUrlZone.Default);
					if (!spwebApplication.IsAdministrationWebApplication && ((responseUri.Port == 80 && responseUri.Scheme.ToUpperInvariant().Equals("HTTP")) || (responseUri.Port == 443 && responseUri.Scheme.ToUpperInvariant().Equals("HTTPS"))))
					{
						if (uri == null)
						{
							flag = false;
							uri = responseUri;
						}
						else
						{
							string[] array = responseUri.Host.Split(new char[] { '.' });
							string[] array2 = uri.Host.Split(new char[] { '.' });
							if (uri.Port != 80 || responseUri.Port != 443)
							{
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
									if (flag2 && !flag3)
									{
										flag = false;
										uri = responseUri;
									}
									else
									{
										flag = flag2 || !flag3;
									}
								}
							}
						}
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(2101588U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature {0} definition is missing 'SiteUrl' property and it cannot be determined.", new object[] { this.featureName });
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_CannotDetermineSiteUrl", new object[0]), new object[] { this.featureName }), "properties");
			}
			ULS.SendTraceTag(2101589U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Using {0} as default Web Application URL.", new object[] { uri.OriginalString });
			return uri.OriginalString;
		}

		// Token: 0x0600A89B RID: 43163 RVA: 0x00443DCC File Offset: 0x00441FCC
		private void CreateAdministrationMetadataCatalog(SPFeatureProperty siteUrlProperty)
		{
			SPServiceContext spserviceContext = null;
			SPSite spsite = null;
			try
			{
				spsite = this.GetSite(siteUrlProperty);
				spserviceContext = SPServiceContext.GetContext(spsite);
			}
			catch (Exception)
			{
				if (spsite != null)
				{
					ULS.SendTraceTag(2101590U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to create context for the service using site {0}.", new object[] { spsite.Url });
				}
				throw;
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
			BdcService value = this.parentFarm.Services.GetValue<BdcService>();
			if (value == null)
			{
				ULS.SendTraceTag(2101592U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to contact BdcService.");
				throw new InvalidOperationException(SPResource.GetString("ImportModel_CannotContactBdcService", new object[0]));
			}
			this.amc = value.GetAdministrationMetadataCatalog(spserviceContext);
			if (this.amc == null)
			{
				ULS.SendTraceTag(2101593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to create AdministrationMetadataCatalog.");
				throw new InvalidOperationException(SPResource.GetString("ImportModel_CannotCreateAdminCatalog", new object[0]));
			}
		}

		// Token: 0x0600A89C RID: 43164 RVA: 0x00443ECC File Offset: 0x004420CC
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
					foreach (Entity entity in ownedEntities)
					{
						entity.Deactivate();
					}
					model.DeleteNoCascade();
				}
				else
				{
					model.Delete();
				}
				ULS.SendTraceTag(2101594U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Deleted the {0} model.", new object[] { name });
			}
			catch (Exception)
			{
				ULS.SendTraceTag(2101595U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete the model {0}.", new object[] { name });
				throw;
			}
		}

		// Token: 0x0600A89D RID: 43165 RVA: 0x00443F94 File Offset: 0x00442194
		private static byte[] GetAssemblyBytes(string assemblyPath)
		{
			if (string.IsNullOrEmpty(assemblyPath))
			{
				throw new ArgumentNullException("assemblyPath");
			}
			byte[] array = null;
			using (FileStream fileStream = new FileStream(assemblyPath, FileMode.Open, FileAccess.Read))
			{
				if (fileStream.Length >= 2147483647L)
				{
					ULS.SendTraceTag(2101596U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Assembly file '{0}' exceeds the maximum length of {1}.", new object[] { assemblyPath, int.MaxValue });
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ImportModel_AssemblyTooBig", new object[0]), new object[] { assemblyPath }));
				}
				array = new byte[fileStream.Length];
				array = File.ReadAllBytes(assemblyPath);
			}
			return array;
		}

		// Token: 0x0600A89E RID: 43166 RVA: 0x0044405C File Offset: 0x0044225C
		private static string[] ParseSemicolonDelimitedNames(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return new string[0];
			}
			string[] array = value.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			return array;
		}

		// Token: 0x040060D9 RID: 24793
		private const string FileSuffix = "_yyyy_MM_dd_HH_mm_ss_fff";

		// Token: 0x040060DA RID: 24794
		private AdministrationMetadataCatalog amc;

		// Token: 0x040060DB RID: 24795
		private XmlDocument modelDocument = new XmlDocument();

		// Token: 0x040060DC RID: 24796
		private string modelFileName;

		// Token: 0x040060DD RID: 24797
		private SPFarm parentFarm;

		// Token: 0x040060DE RID: 24798
		private string featureName;

		// Token: 0x0200103C RID: 4156
		private class LobSystemAssemblies
		{
			// Token: 0x040060DF RID: 24799
			internal byte[] MainAssembly;

			// Token: 0x040060E0 RID: 24800
			internal List<byte[]> DependentAssemblies;
		}
	}
}
