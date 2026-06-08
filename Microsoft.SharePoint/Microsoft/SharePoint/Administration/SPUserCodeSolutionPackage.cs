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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A42 RID: 2626
	internal class SPUserCodeSolutionPackage : SPSolutionPackage
	{
		// Token: 0x06006DAA RID: 28074 RVA: 0x00335998 File Offset: 0x00333B98
		internal SPUserCodeSolutionPackage(Guid? appInstanceId, string name, string solutionHash, string cabDir, string tempDir, SPUserSolutionWebPartData solutionWebPartData)
			: base(name)
		{
			if (string.IsNullOrEmpty(solutionHash))
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solutionHash");
			}
			this.m_appInstanceId = appInstanceId;
			this.m_solutionHash = solutionHash;
			this.m_cabDir = cabDir;
			this.m_TempDir = tempDir;
			this.m_solutionWebPartData = solutionWebPartData;
		}

		// Token: 0x17001F15 RID: 7957
		// (get) Token: 0x06006DAB RID: 28075 RVA: 0x003359E5 File Offset: 0x00333BE5
		internal string TempDirectory
		{
			get
			{
				return this.m_TempDir;
			}
		}

		// Token: 0x17001F16 RID: 7958
		// (get) Token: 0x06006DAC RID: 28076 RVA: 0x003359ED File Offset: 0x00333BED
		internal string CabExtractDirectory
		{
			get
			{
				return this.m_cabDir;
			}
		}

		// Token: 0x17001F17 RID: 7959
		// (get) Token: 0x06006DAD RID: 28077 RVA: 0x003359F5 File Offset: 0x00333BF5
		internal virtual bool ValidAtSiteScope
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001F18 RID: 7960
		// (get) Token: 0x06006DAE RID: 28078 RVA: 0x003359F8 File Offset: 0x00333BF8
		internal virtual bool ValidAtWebScope
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001F19 RID: 7961
		// (get) Token: 0x06006DAF RID: 28079 RVA: 0x003359FB File Offset: 0x00333BFB
		internal override string DefaultFeatureAndElementsManifestXsd
		{
			get
			{
				return Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("template\\xml\\wss.xsd", 15);
			}
		}

		// Token: 0x17001F1A RID: 7962
		// (get) Token: 0x06006DB0 RID: 28080 RVA: 0x00335A09 File Offset: 0x00333C09
		internal override string SolutionHash
		{
			get
			{
				return this.m_solutionHash;
			}
		}

		// Token: 0x06006DB1 RID: 28081 RVA: 0x00335A14 File Offset: 0x00333C14
		internal List<SPUserCodeAssemblyFileDefinition> GetAssemblyFileDefinitions()
		{
			List<SPUserCodeAssemblyFileDefinition> list = new List<SPUserCodeAssemblyFileDefinition>();
			foreach (SPSolutionPackage.SolutionFile solutionFile in base.SolutionPackageFiles)
			{
				switch (solutionFile.FileType)
				{
				case SPSolutionPackage.SolutionFileType.GlobalAssembly:
				case SPSolutionPackage.SolutionFileType.ApplicationAssembly:
				{
					string text = solutionFile.FileName;
					if (!string.IsNullOrEmpty(solutionFile.FileDir))
					{
						text = solutionFile.FileDir + Path.DirectorySeparatorChar + text;
					}
					if (text.Length != 0)
					{
						if (!solutionFile.HasStrongName)
						{
							throw new SPException(SPResource.GetString("SolutionFarmFeatureNoStrongNameAssembly", new object[0]));
						}
						if (!this.FileExists(text))
						{
							throw new SPException(SPResource.GetString("FileNotFoundInPackage", new object[] { text }));
						}
						SPUserCodeAssemblyFileDefinition spuserCodeAssemblyFileDefinition = new SPUserCodeAssemblyFileDefinition();
						spuserCodeAssemblyFileDefinition.FileName = text;
						using (FileStream fileStream = new FileStream(this.ConvertSolutionRelativeToFullPath(text), FileMode.Open, FileAccess.Read, FileShare.Read))
						{
							spuserCodeAssemblyFileDefinition.FileContents = new byte[fileStream.Length];
							fileStream.Read(spuserCodeAssemblyFileDefinition.FileContents, 0, (int)fileStream.Length);
							fileStream.Close();
						}
						list.Add(spuserCodeAssemblyFileDefinition);
					}
					break;
				}
				}
			}
			XmlDocument xmlDocument = new XmlDocument();
			string text2 = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><configuration><SharePoint><SafeControls/></SharePoint><runtime><assemblyBinding xmlns=\"urn:schemas-microsoft-com:asm.v1\"/></runtime></configuration>";
			xmlDocument.LoadXml(text2);
			bool flag = base.UpdateSafeControlEntries(xmlDocument, true);
			bool flag2 = base.UpdateBindingRedirectEntries(xmlDocument, true);
			if (flag || flag2)
			{
				SPUserCodeAssemblyFileDefinition spuserCodeAssemblyFileDefinition2 = new SPUserCodeAssemblyFileDefinition();
				spuserCodeAssemblyFileDefinition2.FileName = "web.config";
				using (MemoryStream memoryStream = new MemoryStream())
				{
					xmlDocument.Save(memoryStream);
					spuserCodeAssemblyFileDefinition2.FileContents = memoryStream.ToArray();
					list.Add(spuserCodeAssemblyFileDefinition2);
				}
			}
			return list;
		}

		// Token: 0x06006DB2 RID: 28082 RVA: 0x00335C24 File Offset: 0x00333E24
		internal SPUserSolution GetSolutionFromPackage(SPFeatureDefinitionScope featDefScope, SPSolutionLevel solutionLevel, SPSite site, SPWeb web, bool formatSolutionFiles, out Dictionary<string, SPUserSolutionFile> solutionFiles)
		{
			solutionFiles = null;
			Guid? guid = ((SPFeatureDefinitionScope.Web == featDefScope) ? new Guid?(web.ID) : null);
			SPFeatureDefinitionCollection spfeatureDefinitionCollection = ((featDefScope == SPFeatureDefinitionScope.Web) ? web.FeatureDefinitions : site.FeatureDefinitions);
			byte[] array = null;
			Dictionary<string, SPUserSolutionFile> dictionary = null;
			bool flag = false;
			if (base.WspFeatures != null)
			{
				foreach (SPSolutionPackage.WspSolutionFeature wspSolutionFeature in base.WspFeatures)
				{
					SPFeatureDefinition spfeatureDefinition = spfeatureDefinitionCollection[wspSolutionFeature.FeatureId];
					if (spfeatureDefinition != null && !object.Equals(spfeatureDefinition.SolutionId, this.SolutionId))
					{
						SPUserSolution spuserSolution = ((featDefScope == SPFeatureDefinitionScope.Web) ? web.Solutions[spfeatureDefinition.SolutionId] : site.Solutions[spfeatureDefinition.SolutionId]);
						string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureDefinitionExistsInAnotherSolution", new object[]
						{
							wspSolutionFeature.FeatureId,
							(spuserSolution != null) ? spuserSolution.Name : this.SolutionId.ToString()
						});
						throw new SPException(@string);
					}
				}
				List<string> list = null;
				Dictionary<string, SPSolutionPackage.SolutionFile> dictionary2 = null;
				if (formatSolutionFiles)
				{
					dictionary = new Dictionary<string, SPUserSolutionFile>();
				}
				else
				{
					list = new List<string>();
					dictionary2 = new Dictionary<string, SPSolutionPackage.SolutionFile>();
				}
				byte[] array2 = null;
				XmlDocument xmlDocument = this.LoadFileAsXmlDocument("manifest.xml");
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("sln:Solution/sln:Assemblies/sln:Assembly", base.NamespaceManager);
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					flag = true;
				}
				XmlNodeList xmlNodeList2 = xmlDocument.DocumentElement.SelectNodes("sln:FeatureManifests/sln:FeatureManifest", base.NamespaceManager);
				foreach (object obj in xmlNodeList2)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string text = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(xmlNode, "Location");
					text = "Template\\Features" + '\\' + text;
					xmlNode.Attributes["Location"].Value = text;
				}
				using (MemoryStream memoryStream = new MemoryStream())
				{
					xmlDocument.Save(memoryStream);
					array2 = memoryStream.ToArray();
				}
				foreach (SPSolutionPackage.SolutionFile solutionFile in base.SolutionPackageFiles)
				{
					switch (solutionFile.FileType)
					{
					case SPSolutionPackage.SolutionFileType.FeatureElement:
					case SPSolutionPackage.SolutionFileType.FeatureFile:
					{
						string text2 = this.m_cabDir;
						bool flag2 = string.IsNullOrEmpty(solutionFile.FileDir);
						if (!flag2)
						{
							text2 = text2 + Path.DirectorySeparatorChar + solutionFile.FileDir;
							if (!SPSolutionPackage.PathIsUnderDirectory(this.m_cabDir, text2))
							{
								flag2 = true;
							}
						}
						if (flag2)
						{
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureElementNotUnderFeaturesPath", new object[0]));
						}
						string extension = Path.GetExtension(solutionFile.FileName);
						if (!string.IsNullOrEmpty(extension) && base.IsWebpartFileExtension(extension))
						{
							string text3 = Path.Combine(text2, solutionFile.FileName);
							XmlDocument xmlDocument2 = new XmlDocument();
							using (XmlTextReader xmlTextReader = new XmlTextReader(text3))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument2.Load(xmlTextReader);
							}
							XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument2.NameTable);
							xmlNamespaceManager.AddNamespace("wpv3", "http://schemas.microsoft.com/WebPart/v3");
							xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
							XmlElement xmlElement = xmlDocument2.DocumentElement.SelectSingleNode("wpv3:webPart/wpv3:metaData", xmlNamespaceManager) as XmlElement;
							if (xmlElement != null)
							{
								string text4 = null;
								XmlElement xmlElement2 = xmlElement.SelectSingleNode("sp:Solution", xmlNamespaceManager) as XmlElement;
								XmlElement xmlElement3 = xmlElement.SelectSingleNode("wpv3:type", xmlNamespaceManager) as XmlElement;
								if (xmlElement3 != null)
								{
									text4 = xmlElement3.GetAttribute("name");
								}
								if (base.ContainsAssemblies && xmlElement2 == null && base.SolutionPackageFiles != null && !string.IsNullOrEmpty(text4))
								{
									bool flag3 = false;
									string text5 = null;
									string[] array3 = text4.Split(new char[] { ',' });
									if (array3.Length > 1)
									{
										text5 = array3[1];
										text5 = text5.Trim();
									}
									if (!string.IsNullOrEmpty(text5))
									{
										foreach (SPSolutionPackage.SolutionFile solutionFile2 in base.SolutionPackageFiles)
										{
											if (solutionFile2.FileType == SPSolutionPackage.SolutionFileType.ApplicationAssembly || solutionFile2.FileType == SPSolutionPackage.SolutionFileType.GlobalAssembly)
											{
												AssemblyName assemblyName = solutionFile2.AssemblyName;
												if (assemblyName != null && string.Compare(text5, assemblyName.Name, StringComparison.OrdinalIgnoreCase) == 0)
												{
													flag3 = true;
													break;
												}
											}
										}
									}
									if (flag3)
									{
										string text6 = this.SolutionId.ToString();
										Queue queue = new Queue();
										queue.Enqueue(new DictionaryEntry("SolutionId", text6));
										queue.Enqueue(new DictionaryEntry("xmlns", "http://schemas.microsoft.com/sharepoint/"));
										xmlElement2 = SPActionUtility.FillInXmlNode(xmlDocument2, "Solution", queue) as XmlElement;
										xmlElement.AppendChild(xmlElement2);
										xmlDocument2.Save(text3);
									}
								}
							}
						}
						string text7 = solutionFile.FileDir + '\\' + solutionFile.FileName;
						string text8 = "Template\\Features" + '\\' + text7;
						if (formatSolutionFiles)
						{
							if (!dictionary.ContainsKey(text8))
							{
								string text9 = Path.Combine(text2, solutionFile.FileName);
								SPUserSolutionFileFlags spuserSolutionFileFlags = this.ConvertFromSolutionPackageFileTypeToSolutionFileFlags(solutionFile);
								SPUserSolutionFile spuserSolutionFile = new SPUserSolutionFile(this.SolutionId, guid, solutionLevel, text8, spuserSolutionFileFlags, DateTime.UtcNow, new Guid?(solutionFile.FeatureId));
								spuserSolutionFile.SetContent(text9);
								dictionary.Add(text8, spuserSolutionFile);
							}
						}
						else if (!dictionary2.ContainsKey(text8))
						{
							list.Add(text8);
							dictionary2.Add(text8, solutionFile);
						}
						break;
					}
					}
				}
				if (formatSolutionFiles)
				{
					SPUserSolutionFile spuserSolutionFile2 = new SPUserSolutionFile(this.SolutionId, guid, solutionLevel, "manifest.xml", SPUserSolutionFileFlags.SolutionFileTypeManifest, DateTime.UtcNow, null);
					spuserSolutionFile2.SetContent(array2);
					dictionary.Add("manifest.xml", spuserSolutionFile2);
				}
				else
				{
					list.Add("manifest.xml");
					using (Stream stream = new MemoryStream())
					{
						SPUserCodeSolutionPackage.DefinitionsCabinetStreamContext definitionsCabinetStreamContext = new SPUserCodeSolutionPackage.DefinitionsCabinetStreamContext(this, stream, array2, dictionary2);
						using (CabinetCreator cabinetCreator = new CabinetCreator())
						{
							cabinetCreator.Create(definitionsCabinetStreamContext, list);
							stream.Seek(0L, SeekOrigin.Begin);
							int num = (int)stream.Length;
							array = new byte[num];
							stream.Read(array, 0, num);
						}
					}
				}
			}
			byte[] array4 = null;
			if (this.m_solutionWebPartData != null)
			{
				array4 = this.m_solutionWebPartData.GetWebPartDataXml();
			}
			SPUserSolutionFlags spuserSolutionFlags;
			if (formatSolutionFiles)
			{
				spuserSolutionFlags = SPUserSolutionFlags.FormatSolutionFiles;
				if (dictionary != null && dictionary.Count > 0)
				{
					spuserSolutionFlags |= SPUserSolutionFlags.HasFeatureDefinitions;
				}
				solutionFiles = dictionary;
			}
			else
			{
				spuserSolutionFlags = SPUserSolutionFlags.FormatMiniCab;
				if (array != null)
				{
					spuserSolutionFlags |= SPUserSolutionFlags.HasFeatureDefinitions;
				}
			}
			return new SPUserSolution(base.Name, this.SolutionId, guid, solutionLevel, this.m_appInstanceId, featDefScope, this.m_solutionHash, SPUserSolutionStatus.Deactivated, flag, spuserSolutionFlags, false, array, array4);
		}

		// Token: 0x06006DB3 RID: 28083 RVA: 0x0033641C File Offset: 0x0033461C
		internal void AddFeatureDefinitions(SPSite site, SPWeb web, bool force, SPUserSolution solution)
		{
			SPFeatureDefinitionCollection spfeatureDefinitionCollection = ((web != null) ? web.FeatureDefinitions : site.FeatureDefinitions);
			SPFeatureDefinitionContext featureDefinitionContext = solution.FeatureDefinitionContext;
			base.AddFeatureDefinitions(spfeatureDefinitionCollection, featureDefinitionContext, force, site, web, 0);
		}

		// Token: 0x06006DB4 RID: 28084 RVA: 0x0033644F File Offset: 0x0033464F
		internal void CloseTempDirectory(bool delete)
		{
			if (delete)
			{
				SPSolutionLanguagePack.DeleteTempDir(this.TempDirectory);
			}
		}

		// Token: 0x06006DB5 RID: 28085 RVA: 0x00336460 File Offset: 0x00334660
		protected override void ValidateSolutionManifest()
		{
			XmlTextReader xmlTextReader = this.LoadFileAsXmlTextReader("manifest.xml");
			Microsoft.SharePoint.Utilities.SPUtility.XsdValidateXml(xmlTextReader, "manifest.xml", Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("template\\xml\\usercode.xsd", 15), "Solution", new ValidationEventHandler(this.SPUserSolutionManifestValidationCallBack));
		}

		// Token: 0x06006DB6 RID: 28086 RVA: 0x003364A4 File Offset: 0x003346A4
		private void SPUserSolutionManifestValidationCallBack(object sender, ValidationEventArgs evtargs)
		{
			XmlSchemaException exception = evtargs.Exception;
			string text;
			if (exception != null)
			{
				text = SPResource.GetString("SandBoxedSolutionManifestFailedValidationWithDetails", new object[] { this.SolutionId, "manifest.xml", exception.LineNumber, exception.LinePosition }) + ": " + evtargs.Message;
			}
			else
			{
				text = SPResource.GetString("SolutionManifestFailedValidation", new object[] { this.SolutionId, "manifest.xml" }) + ": " + evtargs.Message;
			}
			throw new SPException(text);
		}

		// Token: 0x06006DB7 RID: 28087 RVA: 0x00336554 File Offset: 0x00334754
		protected override bool FileExists(string solutionRelativePath)
		{
			string text = this.ConvertSolutionRelativeToFullPath(solutionRelativePath);
			return File.Exists(text);
		}

		// Token: 0x06006DB8 RID: 28088 RVA: 0x00336570 File Offset: 0x00334770
		protected override bool DirectoryExists(string solutionRelativePath)
		{
			string text = this.ConvertSolutionRelativeToFullPath(solutionRelativePath);
			return Directory.Exists(text);
		}

		// Token: 0x06006DB9 RID: 28089 RVA: 0x0033658C File Offset: 0x0033478C
		protected override XmlDocument LoadFileAsXmlDocument(string solutionRelativePath)
		{
			string text = this.ConvertSolutionRelativeToFullPath(solutionRelativePath);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(text))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument;
		}

		// Token: 0x06006DBA RID: 28090 RVA: 0x003365DC File Offset: 0x003347DC
		protected override XmlTextReader LoadFileAsXmlTextReader(string solutionRelativePath)
		{
			string text = this.ConvertSolutionRelativeToFullPath(solutionRelativePath);
			return new XmlTextReader(text)
			{
				DtdProcessing = DtdProcessing.Prohibit
			};
		}

		// Token: 0x06006DBB RID: 28091 RVA: 0x00336600 File Offset: 0x00334800
		protected override AssemblyName GetAssemblyName(string solutionRelativePath)
		{
			string text = this.ConvertSolutionRelativeToFullPath(solutionRelativePath);
			return AssemblyName.GetAssemblyName(text);
		}

		// Token: 0x06006DBC RID: 28092 RVA: 0x0033661B File Offset: 0x0033481B
		protected override bool ShouldRemoveFileWebConfigEntries(SPSolutionPackage.SolutionFile file)
		{
			return false;
		}

		// Token: 0x06006DBD RID: 28093 RVA: 0x0033661E File Offset: 0x0033481E
		protected override void LogError(string error)
		{
		}

		// Token: 0x06006DBE RID: 28094 RVA: 0x00336620 File Offset: 0x00334820
		protected override Stream LoadFileAsStream(string solutionRelativePath)
		{
			string text = this.ConvertSolutionRelativeToFullPath(solutionRelativePath);
			return File.OpenRead(text);
		}

		// Token: 0x06006DBF RID: 28095 RVA: 0x0033663B File Offset: 0x0033483B
		private string ConvertSolutionRelativeToFullPath(string solutionRelativePath)
		{
			return this.m_cabDir + "\\" + solutionRelativePath;
		}

		// Token: 0x06006DC0 RID: 28096 RVA: 0x00336650 File Offset: 0x00334850
		internal static void AddToSolutionsTable(SPSite site, SPUserSolution solution, string solutionValidatorsHash, int solutionGalleryItemId, Dictionary<string, SPUserSolutionFile> solutionFiles)
		{
			if (Guid.Empty.Equals(solution.SolutionId))
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solution");
			}
			if (solution.SolutionWebId != null && Guid.Empty.Equals(solution.SolutionWebId))
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solution.SolutionWebId");
			}
			if (solution.SolutionLevel == SPSolutionLevel.None)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solution.SolutionLevel");
			}
			if (solution.Parent != null)
			{
				ULS.SendTraceTag(2369614U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Solution {0} already has a parent", new object[] { solution.SolutionId });
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("solution.Parent");
			}
			SPUserSolutionStatus spuserSolutionStatus = SPUserSolutionStatus.Activated;
			if (!solution.Flags.HasFlag(SPUserSolutionFlags.FormatMiniCab) && solution.Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions))
			{
				spuserSolutionStatus = SPUserSolutionStatus.Installing;
			}
			string name = solution.Name;
			Guid? guid = new Guid?(site.ID);
			Guid? solutionWebId = solution.SolutionWebId;
			Guid? guid2 = new Guid?(solution.SolutionId);
			Guid? appInstanceId = solution.AppInstanceId;
			int? num = new int?((int)solution.SolutionLevel);
			string signature = solution.Signature;
			int? num2 = new int?(solutionGalleryItemId);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddSolution(name, guid, solutionWebId, guid2, appInstanceId, num, signature, solutionValidatorsHash, num2, new short?((short)spuserSolutionStatus), new byte?(solution.HasAssemblies ? 1 : 0), solution.Definitions, solution.WebPartData, new int?((int)solution.Flags)))
			{
				site.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
			if (solution.Flags.HasFlag(SPUserSolutionFlags.HasFeatureDefinitions) && !solution.Flags.HasFlag(SPUserSolutionFlags.FormatMiniCab))
			{
				try
				{
					foreach (SPUserSolutionFile spuserSolutionFile in solutionFiles.Values)
					{
						using (Stream stream = spuserSolutionFile.LoadFileContent())
						{
							if (stream.Length > 1073741824L)
							{
								throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileTooLargeException", new object[0]));
							}
							byte[] array = new byte[stream.Length];
							stream.Read(array, 0, (int)stream.Length);
							Guid? guid3 = new Guid?(site.ID);
							Guid? guid4 = new Guid?(solution.SolutionId);
							Guid? solutionWebId2 = solution.SolutionWebId;
							int? num3 = new int?((int)solution.SolutionLevel);
							string solutionFilePath = spuserSolutionFile.SolutionFilePath;
							using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_AddOrUpdateSolutionFile(guid3, guid4, solutionWebId2, num3, solution.Signature, solutionFilePath, new int?((int)spuserSolutionFile.Flags), new DateTime?(spuserSolutionFile.LastModifiedTime), new int?(array.Length), array, spuserSolutionFile.FeatureId))
							{
								site.SqlSession.ExecuteNonQuery(spsqlCommand2);
								if (spsqlCommand2.ReturnValue != 0)
								{
									ULS.SendTraceTag(2369615U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "An error occured adding solutionfile {0} from solution {1} to the database. Errorcode {2}", new object[] { spuserSolutionFile.SolutionFilePath, solution.SolutionId, spsqlCommand2.ReturnValue });
									throw new SPException(SPResource.GetString("ErrorAddingSolutionFile", new object[] { solution.SolutionId, spuserSolutionFile.SolutionFilePath }));
								}
							}
						}
					}
					using (SPSqlCommand spsqlCommand3 = SPStoredProceduresContent.proc_UpdateSolutionStatus(new Guid?(site.ID), solution.SolutionWebId, new Guid?(solution.SolutionId), new int?((int)solution.SolutionLevel), solution.Signature, new short?(1)))
					{
						site.SqlSession.ExecuteNonQuery(spsqlCommand3);
					}
					solution.Status = SPUserSolutionStatus.Activated;
				}
				catch
				{
					try
					{
						using (SPSqlCommand spsqlCommand4 = SPStoredProceduresContent.proc_RemoveSolution(new Guid?(site.ID), solution.SolutionWebId, new Guid?(solution.SolutionId), new int?((int)solution.SolutionLevel), solution.Signature))
						{
							site.SqlSession.ExecuteNonQuery(spsqlCommand4);
						}
						solution.Status = SPUserSolutionStatus.Deactivated;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2369616U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Exception occured trying to Remove solution {0} on failed actviate. {1}", new object[]
						{
							solution.SolutionId,
							ex.ToString()
						});
					}
					throw;
				}
			}
			site.UserSolutionActivated = true;
		}

		// Token: 0x06006DC1 RID: 28097 RVA: 0x00336B84 File Offset: 0x00334D84
		internal bool UpdateSolutionValidationInfo(SPSite site, SPWeb web, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage)
		{
			bool flag = false;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSolution(new Guid?(site.ID), (web == null) ? null : new Guid?(web.ID), new Guid?(this.SolutionId), new int?(1), this.m_solutionHash, solutionValidatorsHash, string.IsNullOrEmpty(solutionValidationErrorUrl) ? null : solutionValidationErrorUrl, string.IsNullOrEmpty(solutionValidationErrorMessage) ? null : solutionValidationErrorMessage))
			{
				site.SqlSession.ExecuteNonQuery(spsqlCommand);
				flag = spsqlCommand.ReturnValue == 0;
			}
			return flag;
		}

		// Token: 0x06006DC2 RID: 28098 RVA: 0x00336C2C File Offset: 0x00334E2C
		internal static void GetSolutionInfo(SPSite site, SPWeb web, Guid solutionId, SPSolutionLevel solutionLevel, out string solutionHash, out string solutionValidatorsHash, out string solutionValidationErrorUrl, out string solutionValidationErrorMessage)
		{
			double num = 0.0;
			bool flag = false;
			SPUserCodeSolutionPackage.GetSolutionInfo(site, web, solutionId, solutionLevel, out solutionHash, out solutionValidatorsHash, out solutionValidationErrorUrl, out solutionValidationErrorMessage, out num, out flag);
		}

		// Token: 0x06006DC3 RID: 28099 RVA: 0x00336C5C File Offset: 0x00334E5C
		internal static void GetSolutionInfo(SPSite site, SPWeb web, Guid solutionId, SPSolutionLevel solutionLevel, out string solutionHash, out string solutionValidatorsHash, out string solutionValidationErrorUrl, out string solutionValidationErrorMessage, out double resourceValue, out bool resourceQuotaExceeded)
		{
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSolutionInfo(new Guid?(site.ID), (web == null) ? null : new Guid?(web.ID), new Guid?(solutionId), new int?((int)solutionLevel)))
				{
					solutionHash = string.Empty;
					solutionValidatorsHash = string.Empty;
					solutionValidationErrorUrl = string.Empty;
					solutionValidationErrorMessage = string.Empty;
					resourceValue = 0.0;
					resourceQuotaExceeded = false;
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read())
						{
							solutionHash = sqlDataReader.GetString(0);
							solutionValidatorsHash = sqlDataReader.GetString(1);
							if (!sqlDataReader.IsDBNull(2))
							{
								solutionValidationErrorUrl = sqlDataReader.GetString(2);
								ULS.SendTraceTag(3224975U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Solution (Hash={0}, ValidatorsHash={1}) has ValidationErrorUrl={2}.", new object[] { solutionHash, solutionValidatorsHash, solutionValidationErrorUrl });
							}
							if (!sqlDataReader.IsDBNull(3))
							{
								solutionValidationErrorMessage = sqlDataReader.GetString(3);
								ULS.SendTraceTag(3224976U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Solution (Hash={0}, ValidatorsHash={1}) has ValidationErrorMessage={2}.", new object[] { solutionHash, solutionValidatorsHash, solutionValidationErrorMessage });
							}
							double num = (double)sqlDataReader[4];
							int num2 = (int)sqlDataReader[5];
							resourceQuotaExceeded = (int)sqlDataReader[6] != 0;
							if (resourceQuotaExceeded)
							{
								ULS.SendTraceTag(3224977U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Solution (Hash={0}, ValidatorsHash={1}) has exceeded its resource quota ({2}).", new object[]
								{
									solutionHash,
									solutionValidatorsHash,
									sqlDataReader[6]
								});
							}
							if (num2 > 0)
							{
								resourceValue = num / (double)num2;
							}
						}
					}
				}
			}
		}

		// Token: 0x06006DC4 RID: 28100 RVA: 0x00336E8C File Offset: 0x0033508C
		internal bool FeatureDefinitionExists(Guid featureId, SPFeatureScope featureScope)
		{
			foreach (SPSolutionPackage.WspSolutionFeature wspSolutionFeature in base.WspFeatures)
			{
				if (wspSolutionFeature.FeatureId.Equals(featureId) && wspSolutionFeature.Scope.Equals(featureScope))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006DC5 RID: 28101 RVA: 0x00336F08 File Offset: 0x00335108
		private SPUserSolutionFileFlags ConvertFromSolutionPackageFileTypeToSolutionFileFlags(SPSolutionPackage.SolutionFile solutionFile)
		{
			SPUserSolutionFileFlags spuserSolutionFileFlags;
			switch (solutionFile.FileType)
			{
			case SPSolutionPackage.SolutionFileType.FeatureElement:
				spuserSolutionFileFlags = SPUserSolutionFileFlags.SolutionFileTypeFeatureElement;
				break;
			case SPSolutionPackage.SolutionFileType.FeatureFile:
				spuserSolutionFileFlags = SPUserSolutionFileFlags.SolutionFileTypeFeatureFile;
				break;
			default:
				ULS.SendTraceTag(2369617U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Unknown FileType for solution generation. Solution {0}, File {1}, Type {2}", new object[] { this.SolutionId, solutionFile.FileName, solutionFile.FileType });
				throw new ArgumentOutOfRangeException("solutionFile");
			}
			return spuserSolutionFileFlags;
		}

		// Token: 0x04004040 RID: 16448
		private const int MaxFileSize = 1073741824;

		// Token: 0x04004041 RID: 16449
		internal const bool DefaultFormatIsSolutionFiles = true;

		// Token: 0x04004042 RID: 16450
		private Guid? m_appInstanceId;

		// Token: 0x04004043 RID: 16451
		private string m_cabDir;

		// Token: 0x04004044 RID: 16452
		private string m_TempDir;

		// Token: 0x04004045 RID: 16453
		private string m_solutionHash;

		// Token: 0x04004046 RID: 16454
		private SPUserSolutionWebPartData m_solutionWebPartData;

		// Token: 0x02000A44 RID: 2628
		internal sealed class DefinitionsCabinetStreamContext : ICabinetCreateStreamContext
		{
			// Token: 0x06006DCB RID: 28107 RVA: 0x00336F87 File Offset: 0x00335187
			internal DefinitionsCabinetStreamContext(SPUserCodeSolutionPackage solutionPackage, Stream stream, byte[] manifest, Dictionary<string, SPSolutionPackage.SolutionFile> cabFileInfos)
			{
				this.m_stream = stream;
				this.m_manifest = manifest;
				this.m_solutionPackage = solutionPackage;
				this.m_cabFileInfos = cabFileInfos;
			}

			// Token: 0x06006DCC RID: 28108 RVA: 0x00336FAC File Offset: 0x003351AC
			public string GetCabinetName(int cabinetNumber)
			{
				return string.Empty;
			}

			// Token: 0x06006DCD RID: 28109 RVA: 0x00336FB3 File Offset: 0x003351B3
			public Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName)
			{
				return this.m_stream;
			}

			// Token: 0x06006DCE RID: 28110 RVA: 0x00336FBB File Offset: 0x003351BB
			public void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream)
			{
			}

			// Token: 0x06006DCF RID: 28111 RVA: 0x00336FC0 File Offset: 0x003351C0
			public Stream OpenFileReadStream(string name, out FileAttributes attributes, out DateTime lastWriteTime)
			{
				Stream stream;
				if (name.Equals("manifest.xml", StringComparison.OrdinalIgnoreCase))
				{
					stream = new MemoryStream(this.m_manifest);
				}
				else
				{
					SPSolutionPackage.SolutionFile solutionFile = this.m_cabFileInfos[name];
					string text;
					if (string.IsNullOrEmpty(solutionFile.FileDir))
					{
						text = solutionFile.FileName;
					}
					else
					{
						text = solutionFile.FileDir + Path.DirectorySeparatorChar + solutionFile.FileName;
					}
					stream = this.m_solutionPackage.LoadFileAsStream(text);
				}
				attributes = FileAttributes.Archive;
				lastWriteTime = DateTime.Now;
				return stream;
			}

			// Token: 0x06006DD0 RID: 28112 RVA: 0x00337049 File Offset: 0x00335249
			public void CloseFileReadStream(string path, Stream stream)
			{
				stream.Close();
			}

			// Token: 0x04004047 RID: 16455
			private Stream m_stream;

			// Token: 0x04004048 RID: 16456
			private byte[] m_manifest;

			// Token: 0x04004049 RID: 16457
			private Dictionary<string, SPSolutionPackage.SolutionFile> m_cabFileInfos;

			// Token: 0x0400404A RID: 16458
			private SPUserCodeSolutionPackage m_solutionPackage;
		}
	}
}
