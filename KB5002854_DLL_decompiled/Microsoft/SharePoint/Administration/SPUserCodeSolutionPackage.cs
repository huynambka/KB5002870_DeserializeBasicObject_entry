using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Cab;

namespace Microsoft.SharePoint.Administration;

internal class SPUserCodeSolutionPackage : SPSolutionPackage
{
	internal sealed class DefinitionsCabinetStreamContext : ICabinetCreateStreamContext
	{
		private Stream m_stream;

		private byte[] m_manifest;

		private Dictionary<string, SolutionFile> m_cabFileInfos;

		private SPUserCodeSolutionPackage m_solutionPackage;

		internal DefinitionsCabinetStreamContext(SPUserCodeSolutionPackage solutionPackage, Stream stream, byte[] manifest, Dictionary<string, SolutionFile> cabFileInfos)
		{
			m_stream = stream;
			m_manifest = manifest;
			m_solutionPackage = solutionPackage;
			m_cabFileInfos = cabFileInfos;
		}

		public string GetCabinetName(int cabinetNumber)
		{
			return string.Empty;
		}

		public Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName)
		{
			return m_stream;
		}

		public void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream)
		{
		}

		public Stream OpenFileReadStream(string name, out FileAttributes attributes, out DateTime lastWriteTime)
		{
			Stream stream = null;
			if (name.Equals("manifest.xml", StringComparison.OrdinalIgnoreCase))
			{
				stream = new MemoryStream(m_manifest);
			}
			else
			{
				SolutionFile solutionFile = m_cabFileInfos[name];
				string text = null;
				text = ((!string.IsNullOrEmpty(solutionFile.FileDir)) ? (solutionFile.FileDir + Path.DirectorySeparatorChar + solutionFile.FileName) : solutionFile.FileName);
				stream = m_solutionPackage.LoadFileAsStream(text);
			}
			attributes = FileAttributes.Archive;
			lastWriteTime = DateTime.Now;
			return stream;
		}

		public void CloseFileReadStream(string path, Stream stream)
		{
			stream.Close();
		}
	}

	private const int MaxFileSize = 1073741824;

	internal const bool DefaultFormatIsSolutionFiles = true;

	private Guid? m_appInstanceId;

	private string m_cabDir;

	private string m_TempDir;

	private string m_solutionHash;

	private SPUserSolutionWebPartData m_solutionWebPartData;

	internal string TempDirectory => m_TempDir;

	internal string CabExtractDirectory => m_cabDir;

	internal virtual bool ValidAtSiteScope => true;

	internal virtual bool ValidAtWebScope => false;

	internal override string DefaultFeatureAndElementsManifestXsd => Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("template\\xml\\wss.xsd", 15);

	internal override string SolutionHash => m_solutionHash;

	internal SPUserCodeSolutionPackage(Guid? appInstanceId, string name, string solutionHash, string cabDir, string tempDir, SPUserSolutionWebPartData solutionWebPartData)
		: base(name)
	{
		if (string.IsNullOrEmpty(solutionHash))
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solutionHash");
		}
		m_appInstanceId = appInstanceId;
		m_solutionHash = solutionHash;
		m_cabDir = cabDir;
		m_TempDir = tempDir;
		m_solutionWebPartData = solutionWebPartData;
	}

	internal List<SPUserCodeAssemblyFileDefinition> GetAssemblyFileDefinitions()
	{
		List<SPUserCodeAssemblyFileDefinition> list = new List<SPUserCodeAssemblyFileDefinition>();
		foreach (SolutionFile solutionPackageFile in base.SolutionPackageFiles)
		{
			switch (solutionPackageFile.FileType)
			{
			case SolutionFileType.GlobalAssembly:
			case SolutionFileType.ApplicationAssembly:
			{
				string text = solutionPackageFile.FileName;
				if (!string.IsNullOrEmpty(solutionPackageFile.FileDir))
				{
					text = solutionPackageFile.FileDir + Path.DirectorySeparatorChar + text;
				}
				if (text.Length != 0)
				{
					if (!solutionPackageFile.HasStrongName)
					{
						throw new SPException(SPResource.GetString("SolutionFarmFeatureNoStrongNameAssembly"));
					}
					if (!FileExists(text))
					{
						throw new SPException(SPResource.GetString("FileNotFoundInPackage", text));
					}
					SPUserCodeAssemblyFileDefinition sPUserCodeAssemblyFileDefinition = new SPUserCodeAssemblyFileDefinition();
					sPUserCodeAssemblyFileDefinition.FileName = text;
					using (FileStream fileStream = new FileStream(ConvertSolutionRelativeToFullPath(text), FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						sPUserCodeAssemblyFileDefinition.FileContents = new byte[fileStream.Length];
						fileStream.Read(sPUserCodeAssemblyFileDefinition.FileContents, 0, (int)fileStream.Length);
						fileStream.Close();
					}
					list.Add(sPUserCodeAssemblyFileDefinition);
				}
				break;
			}
			}
		}
		XmlDocument xmlDocument = new XmlDocument();
		string xml = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><configuration><SharePoint><SafeControls/></SharePoint><runtime><assemblyBinding xmlns=\"urn:schemas-microsoft-com:asm.v1\"/></runtime></configuration>";
		xmlDocument.LoadXml(xml);
		bool flag = UpdateSafeControlEntries(xmlDocument, install: true);
		bool flag2 = UpdateBindingRedirectEntries(xmlDocument, install: true);
		if (flag || flag2)
		{
			SPUserCodeAssemblyFileDefinition sPUserCodeAssemblyFileDefinition2 = new SPUserCodeAssemblyFileDefinition();
			sPUserCodeAssemblyFileDefinition2.FileName = "web.config";
			using MemoryStream memoryStream = new MemoryStream();
			xmlDocument.Save(memoryStream);
			sPUserCodeAssemblyFileDefinition2.FileContents = memoryStream.ToArray();
			list.Add(sPUserCodeAssemblyFileDefinition2);
		}
		return list;
	}

	internal SPUserSolution GetSolutionFromPackage(SPFeatureDefinitionScope featDefScope, SPSolutionLevel solutionLevel, SPSite site, SPWeb web, bool formatSolutionFiles, out Dictionary<string, SPUserSolutionFile> solutionFiles)
	{
		solutionFiles = null;
		SPUserSolution sPUserSolution = null;
		Guid? solutionWebId = ((SPFeatureDefinitionScope.Web == featDefScope) ? new Guid?(web.ID) : ((Guid?)null));
		SPFeatureDefinitionCollection sPFeatureDefinitionCollection = ((featDefScope == SPFeatureDefinitionScope.Web) ? web.FeatureDefinitions : site.FeatureDefinitions);
		byte[] array = null;
		Dictionary<string, SPUserSolutionFile> dictionary = null;
		bool hasAssemblies = false;
		if (base.WspFeatures != null)
		{
			SPFeatureDefinition sPFeatureDefinition = null;
			foreach (WspSolutionFeature wspFeature in base.WspFeatures)
			{
				sPFeatureDefinition = sPFeatureDefinitionCollection[wspFeature.FeatureId];
				if (sPFeatureDefinition != null && !object.Equals(sPFeatureDefinition.SolutionId, SolutionId))
				{
					SPUserSolution sPUserSolution2 = ((featDefScope == SPFeatureDefinitionScope.Web) ? web.Solutions[sPFeatureDefinition.SolutionId] : site.Solutions[sPFeatureDefinition.SolutionId]);
					string strMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureDefinitionExistsInAnotherSolution", wspFeature.FeatureId, (sPUserSolution2 != null) ? sPUserSolution2.Name : SolutionId.ToString());
					throw new SPException(strMessage);
				}
			}
			List<string> list = null;
			Dictionary<string, SolutionFile> dictionary2 = null;
			if (formatSolutionFiles)
			{
				dictionary = new Dictionary<string, SPUserSolutionFile>();
			}
			else
			{
				list = new List<string>();
				dictionary2 = new Dictionary<string, SolutionFile>();
			}
			byte[] array2 = null;
			XmlDocument xmlDocument = LoadFileAsXmlDocument("manifest.xml");
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("sln:Solution/sln:Assemblies/sln:Assembly", base.NamespaceManager);
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				hasAssemblies = true;
			}
			XmlNodeList xmlNodeList2 = xmlDocument.DocumentElement.SelectNodes("sln:FeatureManifests/sln:FeatureManifest", base.NamespaceManager);
			foreach (XmlNode item in xmlNodeList2)
			{
				string text = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(item, "Location");
				text = "Template\\Features" + '\\' + text;
				item.Attributes["Location"].Value = text;
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				xmlDocument.Save(memoryStream);
				array2 = memoryStream.ToArray();
			}
			foreach (SolutionFile solutionPackageFile in base.SolutionPackageFiles)
			{
				switch (solutionPackageFile.FileType)
				{
				case SolutionFileType.FeatureElement:
				case SolutionFileType.FeatureFile:
				{
					string text2 = m_cabDir;
					bool flag = string.IsNullOrEmpty(solutionPackageFile.FileDir);
					if (!flag)
					{
						text2 = text2 + Path.DirectorySeparatorChar + solutionPackageFile.FileDir;
						if (!SPSolutionPackage.PathIsUnderDirectory(m_cabDir, text2))
						{
							flag = true;
						}
					}
					if (flag)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureElementNotUnderFeaturesPath"));
					}
					string extension = Path.GetExtension(solutionPackageFile.FileName);
					if (!string.IsNullOrEmpty(extension) && IsWebpartFileExtension(extension))
					{
						string text3 = Path.Combine(text2, solutionPackageFile.FileName);
						XmlDocument xmlDocument2 = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(text3))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument2.Load(xmlTextReader);
						}
						XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument2.NameTable);
						xmlNamespaceManager.AddNamespace("wpv3", "http://schemas.microsoft.com/WebPart/v3");
						xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
						if (xmlDocument2.DocumentElement.SelectSingleNode("wpv3:webPart/wpv3:metaData", xmlNamespaceManager) is XmlElement xmlElement)
						{
							string text4 = null;
							XmlElement xmlElement2 = xmlElement.SelectSingleNode("sp:Solution", xmlNamespaceManager) as XmlElement;
							if (xmlElement.SelectSingleNode("wpv3:type", xmlNamespaceManager) is XmlElement xmlElement3)
							{
								text4 = xmlElement3.GetAttribute("name");
							}
							if (base.ContainsAssemblies && xmlElement2 == null && base.SolutionPackageFiles != null && !string.IsNullOrEmpty(text4))
							{
								bool flag2 = false;
								string text5 = null;
								string[] array3 = text4.Split(',');
								if (array3.Length > 1)
								{
									text5 = array3[1];
									text5 = text5.Trim();
								}
								if (!string.IsNullOrEmpty(text5))
								{
									foreach (SolutionFile solutionPackageFile2 in base.SolutionPackageFiles)
									{
										if (solutionPackageFile2.FileType == SolutionFileType.ApplicationAssembly || solutionPackageFile2.FileType == SolutionFileType.GlobalAssembly)
										{
											AssemblyName assemblyName = solutionPackageFile2.AssemblyName;
											if (assemblyName != null && string.Compare(text5, assemblyName.Name, StringComparison.OrdinalIgnoreCase) == 0)
											{
												flag2 = true;
												break;
											}
										}
									}
								}
								if (flag2)
								{
									string value = SolutionId.ToString();
									Queue queue = new Queue();
									queue.Enqueue(new DictionaryEntry("SolutionId", value));
									queue.Enqueue(new DictionaryEntry("xmlns", "http://schemas.microsoft.com/sharepoint/"));
									xmlElement2 = SPActionUtility.FillInXmlNode(xmlDocument2, "Solution", queue) as XmlElement;
									xmlElement.AppendChild(xmlElement2);
									xmlDocument2.Save(text3);
								}
							}
						}
					}
					string text6 = solutionPackageFile.FileDir + '\\' + solutionPackageFile.FileName;
					string text7 = "Template\\Features" + '\\' + text6;
					if (formatSolutionFiles)
					{
						if (!dictionary.ContainsKey(text7))
						{
							string content = Path.Combine(text2, solutionPackageFile.FileName);
							SPUserSolutionFileFlags flags = ConvertFromSolutionPackageFileTypeToSolutionFileFlags(solutionPackageFile);
							SPUserSolutionFile sPUserSolutionFile = new SPUserSolutionFile(SolutionId, solutionWebId, solutionLevel, text7, flags, DateTime.UtcNow, solutionPackageFile.FeatureId);
							sPUserSolutionFile.SetContent(content);
							dictionary.Add(text7, sPUserSolutionFile);
						}
					}
					else if (!dictionary2.ContainsKey(text7))
					{
						list.Add(text7);
						dictionary2.Add(text7, solutionPackageFile);
					}
					break;
				}
				}
			}
			if (formatSolutionFiles)
			{
				SPUserSolutionFile sPUserSolutionFile2 = new SPUserSolutionFile(SolutionId, solutionWebId, solutionLevel, "manifest.xml", SPUserSolutionFileFlags.SolutionFileTypeManifest, DateTime.UtcNow, null);
				sPUserSolutionFile2.SetContent(array2);
				dictionary.Add("manifest.xml", sPUserSolutionFile2);
			}
			else
			{
				list.Add("manifest.xml");
				using Stream stream = new MemoryStream();
				DefinitionsCabinetStreamContext streamContext = new DefinitionsCabinetStreamContext(this, stream, array2, dictionary2);
				using CabinetCreator cabinetCreator = new CabinetCreator();
				cabinetCreator.Create(streamContext, list);
				stream.Seek(0L, SeekOrigin.Begin);
				int num = (int)stream.Length;
				array = new byte[num];
				stream.Read(array, 0, num);
			}
		}
		byte[] webPartData = null;
		if (m_solutionWebPartData != null)
		{
			webPartData = m_solutionWebPartData.GetWebPartDataXml();
		}
		SPUserSolutionFlags sPUserSolutionFlags;
		if (formatSolutionFiles)
		{
			sPUserSolutionFlags = SPUserSolutionFlags.FormatSolutionFiles;
			if (dictionary != null && dictionary.Count > 0)
			{
				sPUserSolutionFlags |= SPUserSolutionFlags.HasFeatureDefinitions;
			}
			solutionFiles = dictionary;
		}
		else
		{
			sPUserSolutionFlags = SPUserSolutionFlags.FormatMiniCab;
			if (array != null)
			{
				sPUserSolutionFlags |= SPUserSolutionFlags.HasFeatureDefinitions;
			}
		}
		return new SPUserSolution(base.Name, SolutionId, solutionWebId, solutionLevel, m_appInstanceId, featDefScope, m_solutionHash, SPUserSolutionStatus.Deactivated, hasAssemblies, sPUserSolutionFlags, delayLoad: false, array, webPartData);
	}

	internal void AddFeatureDefinitions(SPSite site, SPWeb web, bool force, SPUserSolution solution)
	{
		SPFeatureDefinitionCollection featdefCollection = ((web != null) ? web.FeatureDefinitions : site.FeatureDefinitions);
		SPFeatureDefinitionContext featureDefinitionContext = solution.FeatureDefinitionContext;
		AddFeatureDefinitions(featdefCollection, featureDefinitionContext, force, site, web);
	}

	internal void CloseTempDirectory(bool delete)
	{
		if (delete)
		{
			SPSolutionLanguagePack.DeleteTempDir(TempDirectory);
		}
	}

	protected override void ValidateSolutionManifest()
	{
		XmlTextReader xmlStreamReader = LoadFileAsXmlTextReader("manifest.xml");
		Microsoft.SharePoint.Utilities.SPUtility.XsdValidateXml(xmlStreamReader, "manifest.xml", Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("template\\xml\\usercode.xsd", 15), "Solution", SPUserSolutionManifestValidationCallBack);
	}

	private void SPUserSolutionManifestValidationCallBack(object sender, ValidationEventArgs evtargs)
	{
		XmlSchemaException exception = evtargs.Exception;
		string strMessage = ((exception == null) ? (SPResource.GetString("SolutionManifestFailedValidation", SolutionId, "manifest.xml") + ": " + evtargs.Message) : (SPResource.GetString("SandBoxedSolutionManifestFailedValidationWithDetails", SolutionId, "manifest.xml", exception.LineNumber, exception.LinePosition) + ": " + evtargs.Message));
		throw new SPException(strMessage);
	}

	protected override bool FileExists(string solutionRelativePath)
	{
		string path = ConvertSolutionRelativeToFullPath(solutionRelativePath);
		return File.Exists(path);
	}

	protected override bool DirectoryExists(string solutionRelativePath)
	{
		string path = ConvertSolutionRelativeToFullPath(solutionRelativePath);
		return Directory.Exists(path);
	}

	protected override XmlDocument LoadFileAsXmlDocument(string solutionRelativePath)
	{
		string url = ConvertSolutionRelativeToFullPath(solutionRelativePath);
		XmlDocument xmlDocument = new XmlDocument();
		using XmlTextReader xmlTextReader = new XmlTextReader(url);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDocument.Load(xmlTextReader);
		return xmlDocument;
	}

	protected override XmlTextReader LoadFileAsXmlTextReader(string solutionRelativePath)
	{
		string url = ConvertSolutionRelativeToFullPath(solutionRelativePath);
		XmlTextReader xmlTextReader = new XmlTextReader(url);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return xmlTextReader;
	}

	protected override AssemblyName GetAssemblyName(string solutionRelativePath)
	{
		string assemblyFile = ConvertSolutionRelativeToFullPath(solutionRelativePath);
		return AssemblyName.GetAssemblyName(assemblyFile);
	}

	protected override bool ShouldRemoveFileWebConfigEntries(SolutionFile file)
	{
		return false;
	}

	protected override void LogError(string error)
	{
	}

	protected override Stream LoadFileAsStream(string solutionRelativePath)
	{
		string path = ConvertSolutionRelativeToFullPath(solutionRelativePath);
		return File.OpenRead(path);
	}

	private string ConvertSolutionRelativeToFullPath(string solutionRelativePath)
	{
		return m_cabDir + "\\" + solutionRelativePath;
	}

	internal static void AddToSolutionsTable(SPSite site, SPUserSolution solution, string solutionValidatorsHash, int solutionGalleryItemId, Dictionary<string, SPUserSolutionFile> solutionFiles)
	{
		if (Guid.Empty.Equals(solution.SolutionId))
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solution");
		}
		if (solution.SolutionWebId.HasValue && Guid.Empty.Equals(solution.SolutionWebId))
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solution.SolutionWebId");
		}
		if (solution.SolutionLevel == SPSolutionLevel.None)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solution.SolutionLevel");
		}
		if (solution.Parent != null)
		{
			ULS.SendTraceTag(2369614u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Solution {0} already has a parent", solution.SolutionId);
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solution.Parent");
		}
		SPUserSolutionStatus sPUserSolutionStatus = SPUserSolutionStatus.Activated;
		if (!solution.Flags.HasFlag(SPUserSolutionFlags.FormatMiniCab) && solution.Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions))
		{
			sPUserSolutionStatus = SPUserSolutionStatus.Installing;
		}
		string name = solution.Name;
		Guid? siteId = site.ID;
		Guid? solutionWebId = solution.SolutionWebId;
		Guid? solutionId = solution.SolutionId;
		Guid? appInstanceId = solution.AppInstanceId;
		int? solutionLevel = (int)solution.SolutionLevel;
		string signature = solution.Signature;
		int? solutionGalleryItemId2 = solutionGalleryItemId;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddSolution(name, siteId, solutionWebId, solutionId, appInstanceId, solutionLevel, signature, solutionValidatorsHash, solutionGalleryItemId2, (short)sPUserSolutionStatus, (byte)(solution.HasAssemblies ? 1 : 0), solution.Definitions, solution.WebPartData, (int)solution.Flags))
		{
			site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		if (solution.Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions) && !solution.Flags.HasFlag(SPUserSolutionFlags.FormatMiniCab))
		{
			try
			{
				foreach (SPUserSolutionFile value in solutionFiles.Values)
				{
					using Stream stream = value.LoadFileContent();
					if (stream.Length > 1073741824)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileTooLargeException"));
					}
					byte[] array = new byte[stream.Length];
					stream.Read(array, 0, (int)stream.Length);
					using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_AddOrUpdateSolutionFile(site.ID, solution.SolutionId, solution.SolutionWebId, (int)solution.SolutionLevel, SolutionFilePath: value.SolutionFilePath, SolutionHash: solution.Signature, Flags: (int)value.Flags, LastModifiedTime: value.LastModifiedTime, Size: array.Length, Content: array, FeatureId: value.FeatureId);
					site.SqlSession.ExecuteNonQuery(sPSqlCommand2);
					if (sPSqlCommand2.ReturnValue != 0)
					{
						ULS.SendTraceTag(2369615u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "An error occured adding solutionfile {0} from solution {1} to the database. Errorcode {2}", value.SolutionFilePath, solution.SolutionId, sPSqlCommand2.ReturnValue);
						throw new SPException(SPResource.GetString("ErrorAddingSolutionFile", solution.SolutionId, value.SolutionFilePath));
					}
				}
				using (SPSqlCommand sPSqlCommand3 = SPStoredProceduresContent.proc_UpdateSolutionStatus(site.ID, solution.SolutionWebId, solution.SolutionId, (int)solution.SolutionLevel, solution.Signature, 1))
				{
					site.SqlSession.ExecuteNonQuery(sPSqlCommand3);
				}
				solution.Status = SPUserSolutionStatus.Activated;
			}
			catch
			{
				try
				{
					using (SPSqlCommand sPSqlCommand4 = SPStoredProceduresContent.proc_RemoveSolution(site.ID, solution.SolutionWebId, solution.SolutionId, (int)solution.SolutionLevel, solution.Signature))
					{
						site.SqlSession.ExecuteNonQuery(sPSqlCommand4);
					}
					solution.Status = SPUserSolutionStatus.Deactivated;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2369616u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Exception occured trying to Remove solution {0} on failed actviate. {1}", solution.SolutionId, ex.ToString());
				}
				throw;
			}
		}
		site.UserSolutionActivated = true;
	}

	internal bool UpdateSolutionValidationInfo(SPSite site, SPWeb web, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage)
	{
		bool flag = false;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSolution(site.ID, web?.ID, SolutionId, 1, m_solutionHash, solutionValidatorsHash, string.IsNullOrEmpty(solutionValidationErrorUrl) ? null : solutionValidationErrorUrl, string.IsNullOrEmpty(solutionValidationErrorMessage) ? null : solutionValidationErrorMessage);
		site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		return sPSqlCommand.ReturnValue == 0;
	}

	internal static void GetSolutionInfo(SPSite site, SPWeb web, Guid solutionId, SPSolutionLevel solutionLevel, out string solutionHash, out string solutionValidatorsHash, out string solutionValidationErrorUrl, out string solutionValidationErrorMessage)
	{
		double resourceValue = 0.0;
		bool resourceQuotaExceeded = false;
		GetSolutionInfo(site, web, solutionId, solutionLevel, out solutionHash, out solutionValidatorsHash, out solutionValidationErrorUrl, out solutionValidationErrorMessage, out resourceValue, out resourceQuotaExceeded);
	}

	internal static void GetSolutionInfo(SPSite site, SPWeb web, Guid solutionId, SPSolutionLevel solutionLevel, out string solutionHash, out string solutionValidatorsHash, out string solutionValidationErrorUrl, out string solutionValidationErrorMessage, out double resourceValue, out bool resourceQuotaExceeded)
	{
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSolutionInfo(site.ID, web?.ID, solutionId, (int)solutionLevel);
			solutionHash = string.Empty;
			solutionValidatorsHash = string.Empty;
			solutionValidationErrorUrl = string.Empty;
			solutionValidationErrorMessage = string.Empty;
			resourceValue = 0.0;
			resourceQuotaExceeded = false;
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				solutionHash = sqlDataReader.GetString(0);
				solutionValidatorsHash = sqlDataReader.GetString(1);
				if (!sqlDataReader.IsDBNull(2))
				{
					solutionValidationErrorUrl = sqlDataReader.GetString(2);
					ULS.SendTraceTag(3224975u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Solution (Hash={0}, ValidatorsHash={1}) has ValidationErrorUrl={2}.", solutionHash, solutionValidatorsHash, solutionValidationErrorUrl);
				}
				if (!sqlDataReader.IsDBNull(3))
				{
					solutionValidationErrorMessage = sqlDataReader.GetString(3);
					ULS.SendTraceTag(3224976u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Solution (Hash={0}, ValidatorsHash={1}) has ValidationErrorMessage={2}.", solutionHash, solutionValidatorsHash, solutionValidationErrorMessage);
				}
				double num = (double)sqlDataReader[4];
				int num2 = (int)sqlDataReader[5];
				resourceQuotaExceeded = (((int)sqlDataReader[6] != 0) ? true : false);
				if (resourceQuotaExceeded)
				{
					ULS.SendTraceTag(3224977u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Solution (Hash={0}, ValidatorsHash={1}) has exceeded its resource quota ({2}).", solutionHash, solutionValidatorsHash, sqlDataReader[6]);
				}
				if (num2 > 0)
				{
					resourceValue = num / (double)num2;
				}
			}
		}
	}

	internal bool FeatureDefinitionExists(Guid featureId, SPFeatureScope featureScope)
	{
		foreach (WspSolutionFeature wspFeature in base.WspFeatures)
		{
			if (wspFeature.FeatureId.Equals(featureId) && wspFeature.Scope.Equals(featureScope))
			{
				return true;
			}
		}
		return false;
	}

	private SPUserSolutionFileFlags ConvertFromSolutionPackageFileTypeToSolutionFileFlags(SolutionFile solutionFile)
	{
		SPUserSolutionFileFlags sPUserSolutionFileFlags = SPUserSolutionFileFlags.None;
		switch (solutionFile.FileType)
		{
		case SolutionFileType.FeatureElement:
			return SPUserSolutionFileFlags.SolutionFileTypeFeatureElement;
		case SolutionFileType.FeatureFile:
			return SPUserSolutionFileFlags.SolutionFileTypeFeatureFile;
		default:
			ULS.SendTraceTag(2369617u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Unknown FileType for solution generation. Solution {0}, File {1}, Type {2}", SolutionId, solutionFile.FileName, solutionFile.FileType);
			throw new ArgumentOutOfRangeException("solutionFile");
		}
	}
}
