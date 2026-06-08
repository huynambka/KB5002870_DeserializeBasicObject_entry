using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Remoting;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008B7 RID: 2231
	internal class SPFarmSolutionPackage : SPSolutionPackage
	{
		// Token: 0x06005C0D RID: 23565 RVA: 0x002BF08B File Offset: 0x002BD28B
		internal SPFarmSolutionPackage(string name, string cabDir)
			: base(name)
		{
			this._cabDir = cabDir;
		}

		// Token: 0x170019CA RID: 6602
		// (get) Token: 0x06005C0E RID: 23566 RVA: 0x002BF09B File Offset: 0x002BD29B
		internal string CabFileLocation
		{
			get
			{
				return this._cabDir;
			}
		}

		// Token: 0x170019CB RID: 6603
		// (get) Token: 0x06005C0F RID: 23567 RVA: 0x002BF0A3 File Offset: 0x002BD2A3
		internal override string DefaultFeatureAndElementsManifestXsd
		{
			get
			{
				return SPUtility.GetVersionedGenericSetupPath("template\\xml\\wss.xsd", 15);
			}
		}

		// Token: 0x06005C10 RID: 23568 RVA: 0x002BF0B4 File Offset: 0x002BD2B4
		internal SPDeployStatus EnableWebApplication(string vrPath, bool globalInstall, TextWriter logWriter, bool force, int compatibilityLevel)
		{
			this._errorsOccurred = false;
			this._warningsOccurred = false;
			this._logWriter = logWriter;
			ULS.SendTraceTag(896361846U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : EnableWebApplication. Name : '{0}' VrPath : '{1}' Install : '{2}'. Force : '{3}'", new object[]
			{
				base.Name,
				(vrPath.Length > 0) ? vrPath : "global install",
				globalInstall ? "Global" : "Bin",
				force ? "True" : "False"
			});
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			string empty4 = string.Empty;
			this.ErrorMessage = string.Empty;
			this.WarningMessage = string.Empty;
			this._globallyInstalled = globalInstall;
			this.UpdateFiles(vrPath, true, force, compatibilityLevel);
			if (base.ContainsCasPolicy)
			{
				this.GetCasPolicyInformationWebConfig(vrPath, true, out empty4, out empty3, out empty2, out empty);
				if (empty2.Length > 0 && empty.Length > 0)
				{
					string tempFileName = Path.GetTempFileName();
					try
					{
						this.FileCopy(empty2, tempFileName, true);
						if (this.UpdatePolicyFile(tempFileName, true))
						{
							this.BackupFile(empty2);
							this.FileCopy(tempFileName, empty, true);
						}
					}
					finally
					{
						try
						{
							File.Delete(tempFileName);
						}
						catch
						{
							ULS.SendTraceTag(896361847U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Cannot delete temp file {0} ", new object[] { tempFileName });
						}
					}
				}
			}
			if (base.ContainsWebConfigEntities || base.ContainsCasPolicy)
			{
				if (vrPath.Length <= 0)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
				}
				this.UpdateWebConfig(vrPath, empty4, empty3, empty2, empty, true);
			}
			this._globalFilesInstalled = true;
			if (this._errorsOccurred)
			{
				return SPDeployStatus.Error;
			}
			if (!this._warningsOccurred)
			{
				return SPDeployStatus.Success;
			}
			return SPDeployStatus.Warning;
		}

		// Token: 0x06005C11 RID: 23569 RVA: 0x002BF288 File Offset: 0x002BD488
		internal SPDeployStatus DisableWebApplication(string vrPath, bool globallyInstalled, int globalPkgRefs, int globalGrpRefs, int vserverGrpRefs, TextWriter logWriter, int compatibilityLevel, int globalCompatibilityLevelRefs)
		{
			this._errorsOccurred = false;
			this._logWriter = logWriter;
			this._warningsOccurred = false;
			this.ErrorMessage = string.Empty;
			this.WarningMessage = string.Empty;
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			string empty4 = string.Empty;
			this._globallyInstalled = globallyInstalled;
			ULS.SendTraceTag(896361848U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : DisableWebApplication. Name : '{0}' Langpack globally Installed : {1}", new object[]
			{
				base.Name,
				globallyInstalled ? "True" : "False"
			});
			ULS.SendTraceTag(896361849U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : WebApps this langpack is globally installed: {0}. This is used to decide Lang neutral and langspecific global files", new object[] { globalPkgRefs });
			ULS.SendTraceTag(896361850U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : WebApps all langpacks globally installed: {0}. This is used to decide Lang neutral global files", new object[] { globalGrpRefs });
			ULS.SendTraceTag(896362032U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Number of global installs in this web app: {0}. This is used to decide Lang neutral web app specific file like dwp files.", new object[] { vserverGrpRefs });
			this._removeLangNeutralGlobalFiles = true;
			this._removeLangSpecGlobalFiles = true;
			this._removeLangNeutralVserverFiles = true;
			bool globalInstall = this.GlobalInstall;
			if (globalPkgRefs > 1)
			{
				this._removeLangNeutralGlobalFiles = false;
				this._removeLangSpecGlobalFiles = false;
			}
			else if (globalGrpRefs > 1)
			{
				this._removeLangNeutralGlobalFiles = false;
			}
			if (vserverGrpRefs > 1)
			{
				this._removeLangNeutralVserverFiles = false;
			}
			if (globalCompatibilityLevelRefs > 1)
			{
				this._removeLangSpecGlobalFiles = false;
			}
			ULS.SendTraceTag(896362041U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Remove lang neutral global files : {0}", new object[] { this._removeLangNeutralGlobalFiles ? "True" : "False" });
			ULS.SendTraceTag(896362081U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Remove lang specific global files : {0}", new object[] { this._removeLangSpecGlobalFiles ? "True" : "False" });
			ULS.SendTraceTag(896362082U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Remove lang neutral web application files : {0}", new object[] { this._removeLangNeutralVserverFiles ? "True" : "False" });
			if (base.ContainsCasPolicy)
			{
				this.GetCasPolicyInformationWebConfig(vrPath, false, out empty4, out empty3, out empty2, out empty);
				if (empty2.Length > 0)
				{
					string tempFileName = Path.GetTempFileName();
					try
					{
						this.FileCopy(empty2, tempFileName, true);
						if (this.UpdatePolicyFile(tempFileName, false))
						{
							this.BackupFile(empty2);
							this.FileCopy(tempFileName, empty2, true);
						}
					}
					finally
					{
						try
						{
							File.Delete(tempFileName);
						}
						catch
						{
							ULS.SendTraceTag(896362083U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Cannot delete temp file {0} ", new object[] { tempFileName });
						}
					}
				}
			}
			if (base.ContainsWebConfigEntities)
			{
				if (vrPath.Length <= 0)
				{
					throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
				}
				this.UpdateWebConfig(vrPath, string.Empty, string.Empty, string.Empty, string.Empty, false);
			}
			this.UpdateFiles(vrPath, false, false, compatibilityLevel);
			if (this._errorsOccurred)
			{
				return SPDeployStatus.Error;
			}
			if (!this._warningsOccurred)
			{
				return SPDeployStatus.Success;
			}
			return SPDeployStatus.Warning;
		}

		// Token: 0x06005C12 RID: 23570 RVA: 0x002BF59C File Offset: 0x002BD79C
		internal void AddFeatureDefinitions(bool force, int compatibilityLevel)
		{
			SPFeatureDefinitionCollection featureDefinitions = SPFarm.Local.FeatureDefinitions;
			SPFeatureDefinitionContext spfeatureDefinitionContext = new SPFarmFeatureDefinitionContext();
			base.AddFeatureDefinitions(featureDefinitions, spfeatureDefinitionContext, force, null, null, compatibilityLevel);
		}

		// Token: 0x06005C13 RID: 23571 RVA: 0x002BF5C8 File Offset: 0x002BD7C8
		internal void RemoveFeatureDefinitions(int compatibilityLevel)
		{
			if (base.PackageSolutionType != SPSolutionPackage.SolutionType.WspSolution)
			{
				return;
			}
			SPFeatureDefinitionCollection featureDefinitions = SPFarm.Local.FeatureDefinitions;
			if (compatibilityLevel == 0)
			{
				compatibilityLevel = base.CompatibilityLevel;
			}
			foreach (SPSolutionPackage.WspSolutionFeature wspSolutionFeature in base.WspFeatures)
			{
				try
				{
					featureDefinitions.Remove(wspSolutionFeature.FeatureId, compatibilityLevel, true);
				}
				catch (ArgumentException)
				{
				}
			}
		}

		// Token: 0x06005C14 RID: 23572 RVA: 0x002BF654 File Offset: 0x002BD854
		internal void DeploymentCallout(SPSolution solution, SPWebApplication webApp)
		{
			if (base.HasCallout)
			{
				ULS.SendTraceTag(896362084U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Getting solution receiver instance from assembly '{0}' and type '{1}' for solution '{2}'.", new object[] { base.CalloutAssemblyString, base.CalloutTypeName, base.Name });
				SPSolutionReceiver receiverInstance = Microsoft.SharePoint.Utilities.SPUtilityInternal.GetReceiverInstance<SPSolutionReceiver>(base.CalloutAssemblyString, base.CalloutTypeName);
				try
				{
					ULS.SendTraceTag(896362085U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Creating SPSolutionReceiverProperties object...");
					SPSolutionReceiverProperties spsolutionReceiverProperties = new SPSolutionReceiverProperties();
					spsolutionReceiverProperties.Solution = solution;
					spsolutionReceiverProperties.WebApplication = webApp;
					ULS.SendTraceTag(896362086U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Calling 'SolutionDeploying' method of solution receiver for solution '{0}'.", new object[] { base.Name });
					receiverInstance.SolutionDeploying(spsolutionReceiverProperties);
				}
				catch (Exception ex)
				{
					if (ex is TargetInvocationException)
					{
						ULS.SendTraceTag(896362087U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Solution Deployment : Call out target method 'SolutionDeploying' threw the an exception for solution '{0}': {1}", new object[] { base.Name, ex });
						Exception innerException = ex.InnerException;
						if (innerException != null)
						{
							throw innerException;
						}
					}
					throw;
				}
				ULS.SendTraceTag(896362088U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Call out method 'SolutionDeploying' completed successfully for solution '{0}'.", new object[] { base.Name });
				return;
			}
			ULS.SendTraceTag(896362089U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : No deployment call out defined for solution '{0}'.", new object[] { base.Name });
		}

		// Token: 0x06005C15 RID: 23573 RVA: 0x002BF7C4 File Offset: 0x002BD9C4
		protected override void ValidateSolutionManifest()
		{
			XmlTextReader xmlTextReader = this.LoadFileAsXmlTextReader("manifest.xml");
			SPUtility.XsdValidateXml(xmlTextReader, "manifest.xml", this.DefaultFeatureAndElementsManifestXsd, "Solution", new ValidationEventHandler(this.SPFarmSolutionManifestValidationCallBack));
		}

		// Token: 0x06005C16 RID: 23574 RVA: 0x002BF800 File Offset: 0x002BDA00
		private void SPFarmSolutionManifestValidationCallBack(object sender, ValidationEventArgs evtargs)
		{
			XmlSchemaException exception = evtargs.Exception;
			string text;
			if (exception != null)
			{
				text = SPResource.GetString("SolutionManifestFailedValidationWithDetails", new object[] { this.SolutionId, "manifest.xml", exception.LineNumber, exception.LinePosition }) + ": " + evtargs.Message;
			}
			else
			{
				text = SPResource.GetString("SolutionManifestFailedValidation", new object[] { this.SolutionId, "manifest.xml" }) + ": " + evtargs.Message;
			}
			throw new SPException(text);
		}

		// Token: 0x06005C17 RID: 23575 RVA: 0x002BF8AD File Offset: 0x002BDAAD
		protected override bool FileExists(string solutionRelativePath)
		{
			return File.Exists(this.SolutionRelativeToFullPath(solutionRelativePath));
		}

		// Token: 0x06005C18 RID: 23576 RVA: 0x002BF8BB File Offset: 0x002BDABB
		protected override bool DirectoryExists(string solutionRelativePath)
		{
			return Directory.Exists(this.SolutionRelativeToFullPath(solutionRelativePath));
		}

		// Token: 0x06005C19 RID: 23577 RVA: 0x002BF8CC File Offset: 0x002BDACC
		protected override XmlDocument LoadFileAsXmlDocument(string solutionRelativePath)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(this.SolutionRelativeToFullPath(solutionRelativePath)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument;
		}

		// Token: 0x06005C1A RID: 23578 RVA: 0x002BF918 File Offset: 0x002BDB18
		protected override XmlTextReader LoadFileAsXmlTextReader(string solutionRelativePath)
		{
			return new XmlTextReader(this.SolutionRelativeToFullPath(solutionRelativePath))
			{
				DtdProcessing = DtdProcessing.Prohibit
			};
		}

		// Token: 0x06005C1B RID: 23579 RVA: 0x002BF93A File Offset: 0x002BDB3A
		protected override Stream LoadFileAsStream(string solutionRelativePath)
		{
			return File.OpenRead(this.SolutionRelativeToFullPath(solutionRelativePath));
		}

		// Token: 0x06005C1C RID: 23580 RVA: 0x002BF948 File Offset: 0x002BDB48
		protected override AssemblyName GetAssemblyName(string solutionRelativePath)
		{
			return AssemblyName.GetAssemblyName(this.SolutionRelativeToFullPath(solutionRelativePath));
		}

		// Token: 0x06005C1D RID: 23581 RVA: 0x002BF956 File Offset: 0x002BDB56
		protected override bool ShouldRemoveFileWebConfigEntries(SPSolutionPackage.SolutionFile file)
		{
			return this._removeLangNeutralVserverFiles || this.IsLangSpecific(file);
		}

		// Token: 0x06005C1E RID: 23582 RVA: 0x002BF969 File Offset: 0x002BDB69
		private string SolutionRelativeToFullPath(string solutionRelativePath)
		{
			return this.CabFileLocation + "\\" + solutionRelativePath;
		}

		// Token: 0x170019CC RID: 6604
		// (get) Token: 0x06005C1F RID: 23583 RVA: 0x002BF97C File Offset: 0x002BDB7C
		private bool GlobalInstall
		{
			get
			{
				return this._globallyInstalled;
			}
		}

		// Token: 0x06005C20 RID: 23584 RVA: 0x002BF984 File Offset: 0x002BDB84
		private bool GetCasPolicyInformationWebConfig(string vrPath, bool install, out string currentPolicyName, out string newPolicyName, out string currentCasPolicyFile, out string newCasPolicyFile)
		{
			currentPolicyName = string.Empty;
			newPolicyName = string.Empty;
			currentCasPolicyFile = string.Empty;
			newCasPolicyFile = string.Empty;
			XmlDocument xmlDocument = this.LoadWebConfig(vrPath);
			if (xmlDocument == null)
			{
				ULS.SendTraceTag(896362090U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Web.config MISSING at {0} ", new object[] { vrPath });
				return false;
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//configuration/system.web/trust");
			if (xmlNode == null)
			{
				ULS.SendTraceTag(896362091U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : No trust node in Web.config at {0}. Xpath : {1} ", new object[] { vrPath, "//configuration/system.web/trust" });
				throw new SPException(SPResource.GetString("CasDeployNoTrustNode", new object[]
				{
					base.Name,
					this.GetWebConfigPath(vrPath)
				}));
			}
			string text = SPUtility.XmlGetAttrVal(xmlNode, "level");
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(896362092U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing level attr in trust node in Web.config at {0}. Xpath : {1} ", new object[] { vrPath, "//configuration/system.web/trust" });
				return false;
			}
			if (string.Compare(text, "full", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				ULS.SendTraceTag(896362093U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Full trust in trust node in Web.config at {0}. Xpath : {1} ", new object[] { vrPath, "//configuration/system.web/trust" });
				return true;
			}
			currentPolicyName = text;
			if (string.Compare(text, "WSS_Custom", StringComparison.OrdinalIgnoreCase) == 0)
			{
				newPolicyName = text;
			}
			else
			{
				newPolicyName = "WSS_Custom";
			}
			string text2 = "//configuration/system.web/securityPolicy/trustLevel[@name=\"" + currentPolicyName + "\"]";
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode(text2);
			if (xmlNode2 == null)
			{
				ULS.SendTraceTag(896362098U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : No policy file for policy {0} in web.config at {1}. Xpath : {2} ", new object[] { currentPolicyName, vrPath, text2 });
				return false;
			}
			string text3 = SPUtility.XmlGetAttrVal(xmlNode2, "policyFile");
			if (string.IsNullOrEmpty(text3))
			{
				ULS.SendTraceTag(896362094U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : No policy file attribute for policy {0} in web.config at {1}. Xpath : {2} ", new object[] { currentPolicyName, vrPath, text2 });
				return false;
			}
			if (!File.Exists(text3))
			{
				ULS.SendTraceTag(896362095U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : MISSING Policy File {0} for policy {1} in web.config at {2}.", new object[] { text3, currentPolicyName, vrPath });
				return false;
			}
			currentCasPolicyFile = text3;
			if (install)
			{
				if (string.Compare(text, "WSS_Custom", StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					ULS.SendTraceTag(896362096U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "CAS Deployment : Current trust policy is wss_custom in trust node in Web.config at {0}. Xpath : {1} ", new object[] { vrPath, "//configuration/system.web/trust" });
					newCasPolicyFile = currentCasPolicyFile;
				}
				else
				{
					newCasPolicyFile = this.CreateCustomPolicyFileName(currentCasPolicyFile);
				}
				ULS.SendTraceTag(896362097U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : New policy file is  {0} ", new object[] { newCasPolicyFile });
			}
			return true;
		}

		// Token: 0x06005C21 RID: 23585 RVA: 0x002BFC50 File Offset: 0x002BDE50
		private string CreateCustomPolicyFileName(string file)
		{
			string fullPath = Path.GetFullPath(file);
			string directoryName = Path.GetDirectoryName(fullPath);
			string fileName = Path.GetFileName(fullPath);
			string text = "wss_custom_" + fileName;
			string text2 = Path.Combine(directoryName, text);
			if (text2.Length > 259)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fullPath);
				string extension = Path.GetExtension(fullPath);
				int num = 259 - directoryName.Length - 1 - extension.Length;
				if (num >= "wss_custom_".Length)
				{
					int num2 = num - "wss_custom_".Length;
					text2 = Path.Combine(directoryName, "wss_custom_" + fileNameWithoutExtension.Substring(0, num2) + extension);
				}
				else
				{
					text2 = Path.Combine(directoryName, "wss_custom_".Substring(0, num) + extension);
				}
			}
			ULS.SendTraceTag(896362099U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : New policy file is {0}", new object[] { text2 });
			if (!File.Exists(text2))
			{
				return text2;
			}
			int num3 = 259 - text2.Length;
			if (num3 >= Guid.NewGuid().ToString().Length)
			{
				ULS.SendTraceTag(896362100U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : File Exists. Appending guid to the policy filename");
				return this.AppendGuid(text2);
			}
			ULS.SendTraceTag(896362101U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : File Exists. No space to append Guid for unique name. New policy file is {0}", new object[] { text2 });
			return text2;
		}

		// Token: 0x06005C22 RID: 23586 RVA: 0x002BFDC0 File Offset: 0x002BDFC0
		private string AppendDateTime(string file)
		{
			DateTime now = DateTime.Now;
			string text = string.Format(CultureInfo.InvariantCulture, "_{0}_{1}_{2}_{3}_{4}_{5}", new object[]
			{
				now.Year.ToString("0000", CultureInfo.InvariantCulture),
				now.Month.ToString("00", CultureInfo.InvariantCulture),
				now.Day.ToString("00", CultureInfo.InvariantCulture),
				now.Hour.ToString("00", CultureInfo.InvariantCulture),
				now.Minute.ToString("00", CultureInfo.InvariantCulture),
				now.Second.ToString("00", CultureInfo.InvariantCulture)
			});
			string text2 = Path.GetFileNameWithoutExtension(file) + text + Path.GetExtension(file);
			return Path.Combine(Path.GetDirectoryName(file), text2);
		}

		// Token: 0x06005C23 RID: 23587 RVA: 0x002BFEB8 File Offset: 0x002BE0B8
		private string AppendGuid(string file)
		{
			string text = string.Concat(new object[]
			{
				Path.GetFileNameWithoutExtension(file),
				"_",
				Guid.NewGuid(),
				Path.GetExtension(file)
			});
			return Path.Combine(Path.GetDirectoryName(file), text);
		}

		// Token: 0x06005C24 RID: 23588 RVA: 0x002BFF08 File Offset: 0x002BE108
		private void BackupFile(string file)
		{
			try
			{
				string text = Path.ChangeExtension(file, ".bak");
				if (File.Exists(text))
				{
					text = this.AppendDateTime(text);
				}
				this.FileCopy(file, text, true);
				ULS.SendTraceTag(896362102U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Created a backup of file {0}. Backup file is {1}", new object[] { file, text });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(896362103U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Error while backing current policy file {0}. Exception : {1}", new object[] { file, ex.Message });
			}
		}

		// Token: 0x06005C25 RID: 23589 RVA: 0x002BFFA0 File Offset: 0x002BE1A0
		private bool UpdatePolicyFile(string file, bool install)
		{
			ULS.SendTraceTag(896362104U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Processing policy file {0}. {1} policies", new object[]
			{
				file,
				install ? "Adding" : "Removing"
			});
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(file))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			bool flag;
			if (install)
			{
				flag = this.AddCasPoliciesXml(xmlDocument, file);
			}
			else
			{
				flag = this.RemoveCasPoliciesXml(xmlDocument, false);
			}
			if (flag)
			{
				xmlDocument.Save(file);
			}
			else
			{
				ULS.SendTraceTag(896362105U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Policy file {0} NOT changed and so not saving.");
			}
			return flag;
		}

		// Token: 0x06005C26 RID: 23590 RVA: 0x002C0054 File Offset: 0x002BE254
		private bool AddCasPoliciesXml(XmlDocument xmlPolicy, string pathPolicyFile)
		{
			bool flag = false;
			ULS.SendTraceTag(896362106U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Adding CAS policy nodes to the policy file {0}.", new object[] { pathPolicyFile });
			try
			{
				this.RemoveCasPoliciesXml(xmlPolicy, true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(896362288U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Error while removing nodes while adding CAS policy. Exception : {0}", new object[] { ex.Message });
			}
			XmlNode xmlNode = xmlPolicy.SelectSingleNode("//configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets");
			if (xmlNode == null)
			{
				ULS.SendTraceTag(896362289U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing NamedPermissionSets node in policy file {0}.", new object[] { pathPolicyFile });
				return flag;
			}
			XmlNode xmlNode2 = xmlPolicy.SelectSingleNode("//configuration/mscorlib/security/policy/PolicyLevel/CodeGroup[@class=\"FirstMatchCodeGroup\"]");
			if (xmlNode2 == null)
			{
				ULS.SendTraceTag(896362290U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing FirstMatch CodeGroup node in policy file {0}.", new object[] { pathPolicyFile });
				throw new SPException(SPResource.GetString("CasDeployNoFirstMatchCodeGroup", new object[] { base.Name, pathPolicyFile }));
			}
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode("IMembershipCondition");
			foreach (SPSolutionPackage.CasPolicy casPolicy in base.WspCasPolicies)
			{
				XmlNode xmlNode4 = xmlPolicy.ImportNode(casPolicy.PermissionSet, true);
				xmlNode.PrependChild(xmlNode4);
				ULS.SendTraceTag(896362291U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Added CAS Permission Set. Xml : {0}", new object[] { xmlNode4.OuterXml });
				foreach (XmlElement xmlElement in casPolicy.CodeGroups)
				{
					XmlNode xmlNode5 = xmlPolicy.ImportNode(xmlElement, true);
					xmlNode2.InsertAfter(xmlNode5, xmlNode3);
					ULS.SendTraceTag(896362292U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Added CAS CodeGroup. Xml : {0}", new object[] { xmlNode5.OuterXml });
				}
				flag = true;
			}
			ULS.SendTraceTag(896362293U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Finished adding CAS policy nodes to the policy file {0}.", new object[] { pathPolicyFile });
			return flag;
		}

		// Token: 0x06005C27 RID: 23591 RVA: 0x002C02A0 File Offset: 0x002BE4A0
		private bool RemoveCasPoliciesXml(XmlDocument xmlPolicy, bool ignoreError)
		{
			bool flag = false;
			ULS.SendTraceTag(896362294U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Removing CAS policy nodes from the policy file.");
			XmlNode xmlNode = xmlPolicy.SelectSingleNode("//configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets");
			if (xmlNode == null && !ignoreError)
			{
				ULS.SendTraceTag(896362295U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Missing NamedPermissionSets node in policy file.");
			}
			foreach (SPSolutionPackage.CasPolicy casPolicy in base.WspCasPolicies)
			{
				string text = SPUtility.XmlGetAttrVal(casPolicy.PermissionSet, "Name");
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(896362296U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing Name attribute in CasPolicy structure.");
				}
				else
				{
					XmlNode xmlNode2 = xmlPolicy.SelectSingleNode("//configuration/mscorlib/security/policy/PolicyLevel/CodeGroup[@class=\"FirstMatchCodeGroup\"]");
					if (xmlNode2 == null)
					{
						goto IL_01BD;
					}
					XmlNodeList xmlNodeList = xmlNode2.SelectNodes("CodeGroup[@PermissionSetName=\"" + text + "\"]");
					if ((xmlNodeList != null && xmlNodeList.Count != 0) || ignoreError)
					{
						if (xmlNodeList.Count != casPolicy.CodeGroups.Count)
						{
							ULS.SendTraceTag(896362337U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Count of CodeGroup nodes in CasPolicy structure : {0}. in policyFile : {1}", new object[]
							{
								casPolicy.CodeGroups.Count,
								xmlNodeList.Count
							});
						}
						using (IEnumerator enumerator2 = xmlNodeList.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								object obj = enumerator2.Current;
								XmlNode xmlNode3 = (XmlNode)obj;
								xmlNode2.RemoveChild(xmlNode3);
								ULS.SendTraceTag(896362338U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Removed CAS CodeGroup. Xml : {0}", new object[] { xmlNode3.OuterXml });
								flag = true;
							}
							goto IL_01D6;
						}
						goto IL_01BD;
					}
					ULS.SendTraceTag(896362297U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing CodeGroup node for Permission Set {0} in policy file.", new object[] { text });
					IL_01D6:
					ULS.SendTraceTag(896362340U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Removing node for PermissionSet {0}", new object[] { text });
					if (xmlNode == null)
					{
						continue;
					}
					XmlNode xmlNode4 = xmlNode.SelectSingleNode("PermissionSet[@Name=\"" + text + "\"]");
					if (xmlNode4 != null)
					{
						xmlNode.RemoveChild(xmlNode4);
						ULS.SendTraceTag(896362341U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Removed CAS Permission Set. Xml : {0}", new object[] { xmlNode4.OuterXml });
						flag = true;
						continue;
					}
					if (!ignoreError)
					{
						ULS.SendTraceTag(896362342U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Missing PermissionSet node with Name {0} in policy file", new object[] { text });
						continue;
					}
					continue;
					IL_01BD:
					if (!ignoreError)
					{
						ULS.SendTraceTag(896362339U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing FirstMatch CodeGroup node in policy file.");
						goto IL_01D6;
					}
					goto IL_01D6;
				}
			}
			ULS.SendTraceTag(896362343U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Finished removing CAS policy nodes to the policy file.");
			return flag;
		}

		// Token: 0x06005C28 RID: 23592 RVA: 0x002C0590 File Offset: 0x002BE790
		private void UpdateWebConfig(string vrPath, string currentPolicyName, string newPolicyName, string currentCasPolicyFile, string newCasPolicyFile, bool install)
		{
			if (!install && !File.Exists(this.GetWebConfigPath(vrPath)))
			{
				return;
			}
			XmlDocument xmlDocument = this.LoadWebConfig(vrPath);
			if (xmlDocument == null)
			{
				return;
			}
			ULS.SendTraceTag(896362344U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Updating web.config Path - {0}", new object[] { this.GetWebConfigPath(vrPath) });
			bool flag = base.UpdateSafeControlEntries(xmlDocument, install);
			bool flag2 = this.UpdateTrustLevel(xmlDocument, this.GetWebConfigPath(vrPath), currentPolicyName, newPolicyName, currentCasPolicyFile, newCasPolicyFile, install);
			bool flag3 = base.UpdateBindingRedirectEntries(xmlDocument, install);
			if (flag || flag2 || flag3)
			{
				this.BackupFile(this.GetWebConfigPath(vrPath));
				ULS.SendTraceTag(896362345U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Saving web.config Path - {0}", new object[] { this.GetWebConfigPath(vrPath) });
				this.SaveWebConfig(vrPath, xmlDocument);
				return;
			}
			ULS.SendTraceTag(896362346U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : NO changes to web.config. NOT Saving Path - {0}", new object[] { this.GetWebConfigPath(vrPath) });
		}

		// Token: 0x06005C29 RID: 23593 RVA: 0x002C0690 File Offset: 0x002BE890
		private bool UpdateTrustLevel(XmlDocument xmlWebConfig, string pathWebConfig, string currentPolicyName, string newPolicyName, string currentCasPolicyFile, string newCasPolicyFile, bool install)
		{
			bool flag = false;
			if (install)
			{
				ULS.SendTraceTag(896362347U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Updating Cas Policy in Web.config. CurrentPolicy {0}, New Policy {1}, CurrentPolicyFile {2}, NewPolicyFile {3} ", new object[] { currentPolicyName, newPolicyName, currentCasPolicyFile, newCasPolicyFile });
				if (newPolicyName.Length == 0 || newCasPolicyFile.Length == 0)
				{
					ULS.SendTraceTag(896362348U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : New policy name or file is empty. Not updating Cas policy");
					return flag;
				}
				if (string.Equals(currentPolicyName, newPolicyName) && string.Compare(currentCasPolicyFile, newCasPolicyFile, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					ULS.SendTraceTag(896362349U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : All attributes are the same. Not updating CAS in web.config");
					return flag;
				}
				if (currentPolicyName != newPolicyName)
				{
					XmlNode xmlNode = xmlWebConfig.SelectSingleNode("//configuration/system.web/trust");
					if (xmlNode == null)
					{
						ULS.SendTraceTag(896362354U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Trust level node for policy {0} not found. XPath : {1}", new object[] { currentPolicyName, "//configuration/system.web/trust" });
						throw new SPException(SPResource.GetString("CasDeployNoTrustNode", new object[] { base.Name, pathWebConfig }));
					}
					ULS.SendTraceTag(896362351U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Trust node found. XPath : {0}. Current level : {1} Setting level to {2}", new object[]
					{
						"//configuration/system.web/trust",
						(xmlNode.Attributes["level"] == null) ? "attribute not found" : xmlNode.Attributes["level"].Value,
						currentPolicyName
					});
					XmlElement xmlElement = (XmlElement)xmlNode;
					xmlElement.SetAttribute("level", newPolicyName);
				}
				else
				{
					ULS.SendTraceTag(896362355U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Current Policy name {0} is the same as new policy. Not updating trust node.", new object[] { currentPolicyName });
				}
				string text = "//configuration/system.web/securityPolicy/trustLevel[@name=\"" + newPolicyName + "\"]";
				XmlNode xmlNode2 = xmlWebConfig.SelectSingleNode(text);
				if (xmlNode2 != null)
				{
					XmlElement xmlElement2 = (XmlElement)xmlNode2;
					xmlElement2.SetAttribute("policyFile", newCasPolicyFile);
					ULS.SendTraceTag(896362356U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Setting attribute {0} for trust level node. XPath : {1}. Value - {2}", new object[] { "policyFile", text, newCasPolicyFile });
				}
				else
				{
					ULS.SendTraceTag(896362357U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Trust level node for policy {0} not found. XPath : {1}. Creating new node.", new object[] { newPolicyName, text });
					XmlNode xmlNode3 = xmlWebConfig.SelectSingleNode("//configuration/system.web/securityPolicy");
					XmlElement xmlElement3 = xmlWebConfig.CreateElement("trustLevel", null);
					xmlElement3.SetAttribute("name", newPolicyName);
					xmlElement3.SetAttribute("policyFile", newCasPolicyFile);
					xmlNode3.AppendChild(xmlElement3);
				}
				flag = true;
			}
			return flag;
		}

		// Token: 0x06005C2A RID: 23594 RVA: 0x002C0920 File Offset: 0x002BEB20
		private XmlDocument LoadWebConfig(string vrPath)
		{
			string webConfigPath = this.GetWebConfigPath(vrPath);
			XmlDocument xmlDocument2;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(webConfigPath))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				xmlDocument2 = xmlDocument;
			}
			catch (Exception ex)
			{
				this.LogError(SPResource.GetString((ex is FileNotFoundException) ? "WebConfigNotFound" : "WebConfigInvalid", new object[] { webConfigPath }));
				xmlDocument2 = null;
			}
			return xmlDocument2;
		}

		// Token: 0x06005C2B RID: 23595 RVA: 0x002C09BC File Offset: 0x002BEBBC
		private string GetWebConfigPath(string vrPath)
		{
			return vrPath + "\\web.config";
		}

		// Token: 0x06005C2C RID: 23596 RVA: 0x002C09CC File Offset: 0x002BEBCC
		private void SaveWebConfig(string vrPath, XmlDocument webConfig)
		{
			string webConfigPath = this.GetWebConfigPath(vrPath);
			try
			{
				webConfig.Save(webConfigPath);
			}
			catch
			{
				this.LogError(SPResource.GetString("FailedToSaveWebConfig", new object[] { webConfigPath }));
				throw;
			}
		}

		// Token: 0x06005C2D RID: 23597 RVA: 0x002C0A1C File Offset: 0x002BEC1C
		private void CopyDirectory(string srcDir, string destDir, bool install, bool force)
		{
			string[] fileSystemEntries = Directory.GetFileSystemEntries(srcDir);
			foreach (string text in fileSystemEntries)
			{
				string fileName = Path.GetFileName(text);
				if (Directory.Exists(text))
				{
					this.CopyDirectory(text, destDir + "\\" + fileName, install, force);
				}
				else
				{
					this.UpdateFile(srcDir, fileName, destDir, fileName, install, force);
				}
			}
		}

		// Token: 0x06005C2E RID: 23598 RVA: 0x002C0A80 File Offset: 0x002BEC80
		private static string GetAppResourceDir(SPSolutionPackage.SolutionFileType fileType)
		{
			if (fileType == SPSolutionPackage.SolutionFileType.ApplicationResource)
			{
				return "resources";
			}
			if (fileType == SPSolutionPackage.SolutionFileType.ApplicationGlobalResource)
			{
				return "App_GlobalResources";
			}
			ULS.SendTraceTag(1667839538U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : GetAppResourceDir - Unknown file type {0}", new object[] { fileType.ToString() });
			return string.Empty;
		}

		// Token: 0x06005C2F RID: 23599 RVA: 0x002C0AD4 File Offset: 0x002BECD4
		private void UpdateFiles(string vrPath, bool install, bool force, int compatibilityLevel)
		{
			if (compatibilityLevel == 0)
			{
				compatibilityLevel = base.CompatibilityLevel;
			}
			if (install)
			{
				this.CreateDirectories(vrPath, compatibilityLevel);
			}
			foreach (SPSolutionPackage.SolutionFile solutionFile in base.SolutionPackageFiles)
			{
				SPSolutionPackage.SolutionFileType solutionFileTypeForDeployment = this.GetSolutionFileTypeForDeployment(solutionFile);
				ULS.SendTraceTag(896362362U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : UpdateFiles - Processing file {0} of Type {1} FileDir {2}", new object[]
				{
					solutionFile.FileName,
					solutionFileTypeForDeployment.ToString(),
					solutionFile.FileDir
				});
				string text = this.CabFileLocation;
				if (solutionFile.FileDir.Length != 0)
				{
					text = text + "\\" + solutionFile.FileDir;
				}
				if (solutionFile.FileName.Length != 0)
				{
					if (!File.Exists(text + "\\" + solutionFile.FileName))
					{
						throw new FileNotFoundException(SPResource.GetString(CultureInfo.InvariantCulture, "FileNotFoundInPackage", new object[] { solutionFile.FileDir + "\\" + solutionFile.FileName }));
					}
				}
				else if (!Directory.Exists(text))
				{
					throw new FileNotFoundException(SPResource.GetString(CultureInfo.InvariantCulture, "FileNotFoundInPackage", new object[] { solutionFile.FileDir }));
				}
				switch (solutionFileTypeForDeployment)
				{
				case SPSolutionPackage.SolutionFileType.GlobalAssembly:
					if (!this._globalFilesInstalled && (install || this.ShouldRemoveFile(solutionFile)))
					{
						this.UpdateGacFile(solutionFile, text, install);
					}
					break;
				case SPSolutionPackage.SolutionFileType.ApplicationAssembly:
					if (vrPath.Length <= 0)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
					}
					this.UpdateFile(text, solutionFile.FileName, vrPath + "\\bin", solutionFile.FileName, install, force);
					break;
				case SPSolutionPackage.SolutionFileType.ApplicationResource:
				case SPSolutionPackage.SolutionFileType.ApplicationGlobalResource:
					if (vrPath.Length <= 0)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
					}
					this.UpdateFile(text, solutionFile.FileName, vrPath + "\\" + SPFarmSolutionPackage.GetAppResourceDir(solutionFileTypeForDeployment), solutionFile.FileName, install, force);
					break;
				case SPSolutionPackage.SolutionFileType.ClassResource:
					if (install || this.ShouldRemoveFile(solutionFile))
					{
						this.UpdateFile(text, solutionFile.FileName, this.GetClassResourcesRoot(vrPath, solutionFile.ParentFile), solutionFile.FileName, install, force);
					}
					break;
				case SPSolutionPackage.SolutionFileType.DwpFile:
					if (install || this.ShouldRemoveFile(solutionFile))
					{
						string extension = Path.GetExtension(solutionFile.FileName);
						if (extension != null && base.IsDwpExtension(extension))
						{
							if (vrPath.Length <= 0)
							{
								throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
							}
							string text2 = vrPath + "\\wpcatalog";
							string text3 = base.GetDwpPrefix(text, solutionFile.FileName) + "_";
							int num = solutionFile.FileName.LastIndexOf('\\');
							if (num >= 0)
							{
								text2 = text2 + "\\" + solutionFile.FileName.Substring(0, num);
								text3 += solutionFile.FileName.Substring(num + 1);
							}
							else
							{
								text3 += solutionFile.FileName;
							}
							this.UpdateFile(text, solutionFile.FileName, text2, text3, install, force);
						}
						else
						{
							this.LogWarning(SPResource.GetString(CultureInfo.InvariantCulture, "SkipNonDwpFile", new object[] { solutionFile.FileName }));
						}
					}
					break;
				case SPSolutionPackage.SolutionFileType.FeatureElement:
				case SPSolutionPackage.SolutionFileType.FeatureFile:
					if (install || this.ShouldRemoveFile(solutionFile))
					{
						string text4 = SPFeatureDefinition.GetFarmFeaturesRoot(compatibilityLevel) + "\\" + solutionFile.FileDir;
						this.UpdateFile(text, solutionFile.FileName, text4, solutionFile.FileName, install, force);
					}
					break;
				case SPSolutionPackage.SolutionFileType.SiteDefinitionTemplate:
					if (install)
					{
						string text5 = SPUtility.GetTemplatesSetupPath(compatibilityLevel) + "\\SiteTemplates\\" + solutionFile.FileDir;
						this.CopyDirectory(text, text5, install, force);
					}
					break;
				case SPSolutionPackage.SolutionFileType.TemplateFile:
				case SPSolutionPackage.SolutionFileType.RootFile:
				{
					string text2;
					if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.TemplateFile)
					{
						if (solutionFile.FileName.StartsWith("admin\\", StringComparison.OrdinalIgnoreCase))
						{
							text2 = SPUtility.GetTemplatesSetupPath();
						}
						else
						{
							text2 = SPUtility.GetTemplatesSetupPath(compatibilityLevel);
						}
					}
					else if (SPUtility.IsSetupPathVersioned(solutionFile.FileName))
					{
						text2 = SPUtility.GetVersionedGenericSetupPath(string.Empty, compatibilityLevel);
					}
					else
					{
						text2 = SPUtility.GetCurrentGenericSetupPath(string.Empty);
					}
					if (install || this.ShouldRemoveFile(solutionFile))
					{
						this.UpdateFile(text, solutionFile.FileName, text2, solutionFile.FileName, install, force);
					}
					break;
				}
				}
			}
			if (!install)
			{
				this.RemoveDirectories(vrPath, compatibilityLevel);
			}
		}

		// Token: 0x06005C30 RID: 23600 RVA: 0x002C0F84 File Offset: 0x002BF184
		private bool ShouldRemoveFile(SPSolutionPackage.SolutionFile file)
		{
			SPSolutionPackage.SolutionFileType solutionFileTypeForDeployment = this.GetSolutionFileTypeForDeployment(file);
			ULS.SendTraceTag(896362545U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking to remove file {0} of Type {1}", new object[]
			{
				file.FileName,
				solutionFileTypeForDeployment.ToString()
			});
			if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.ClassResource)
			{
				if (this.IsLangSpecific(file))
				{
					return this._removeLangSpecGlobalFiles;
				}
				ULS.SendTraceTag(896362546U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : ClassResource {0} is not lang specific. Checking the parent assembly file.", new object[] { file.FileName });
				file = file.ParentFile;
			}
			switch (solutionFileTypeForDeployment)
			{
			case SPSolutionPackage.SolutionFileType.GlobalAssembly:
				return (this.IsLangSpecific(file) && this._removeLangSpecGlobalFiles) || (!this.IsLangSpecific(file) && this._removeLangNeutralGlobalFiles);
			case SPSolutionPackage.SolutionFileType.DwpFile:
				return this.IsLangSpecific(file) || this._removeLangNeutralVserverFiles;
			case SPSolutionPackage.SolutionFileType.FeatureElement:
			case SPSolutionPackage.SolutionFileType.FeatureFile:
			case SPSolutionPackage.SolutionFileType.SiteDefinitionTemplate:
			case SPSolutionPackage.SolutionFileType.TemplateFile:
			case SPSolutionPackage.SolutionFileType.RootFile:
				return this._removeLangNeutralGlobalFiles;
			}
			return true;
		}

		// Token: 0x06005C31 RID: 23601 RVA: 0x002C1084 File Offset: 0x002BF284
		private void UpdateFile(string sourcePath, string sourceFileName, string targetPath, string targetFileName, bool install, bool force)
		{
			ULS.SendTraceTag(896362547U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Entering UpdateFile. sourcePath {0}, sourceFile {1}, targetPath {2}, targetFile {3}, install {4}", new object[]
			{
				sourcePath,
				sourceFileName,
				targetPath,
				targetFileName,
				install ? 1 : 0
			});
			string text = Path.Combine(targetPath, targetFileName);
			if (SPSolutionPackage.PathIsUnderDirectory(targetPath, text))
			{
				if (install)
				{
					string directoryName = Path.GetDirectoryName(text);
					try
					{
						this.DirectoryCreate(directoryName);
					}
					catch
					{
						this.LogError(SPResource.GetString("CouldNotCreateDir", new object[] { directoryName }));
						throw;
					}
					string text2 = sourcePath + "\\" + sourceFileName;
					if (this.ShouldUpdateFile(text2, text, force))
					{
						this.DoPageFixup(sourcePath, sourceFileName);
						try
						{
							this.FileCopy(text2, text, true);
							return;
						}
						catch
						{
							this.LogError(SPResource.GetString("FailedToCopyPackageFile", new object[] { sourceFileName }));
							throw;
						}
					}
					ULS.SendTraceTag(896362549U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : ShouldUpdateFile returned FALSE. Source - {0}. Target - {1}", new object[] { sourceFileName, text });
					return;
				}
				try
				{
					this.FileDelete(text);
				}
				catch
				{
					this.LogError(SPResource.GetString("FailedToRemovePackageFile", new object[] { text }));
					throw;
				}
				return;
			}
			if (install)
			{
				this.LogError(SPResource.GetString("FailedToCopyPackageFile", new object[] { sourceFileName }));
				return;
			}
			this.LogError(SPResource.GetString("FailedToRemovePackageFile", new object[] { text }));
		}

		// Token: 0x06005C32 RID: 23602 RVA: 0x002C122C File Offset: 0x002BF42C
		private void DoPageFixup(string sourcePath, string sourceFileName)
		{
			if (base.SharePointProductVersion == null || base.SharePointProductVersion.Major == 12)
			{
				this.EnsureScriptManager(sourcePath, sourceFileName);
			}
		}

		// Token: 0x06005C33 RID: 23603 RVA: 0x002C1254 File Offset: 0x002BF454
		private void EnsureScriptManager(string sourcePath, string sourceFileName)
		{
			Stream stream = null;
			try
			{
				ULS.SendTraceTag(1718444595U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : executing compatibility parser on {0}\\{1}.", new object[] { sourcePath, sourceFileName });
				if (sourceFileName.EndsWith(".master", StringComparison.OrdinalIgnoreCase))
				{
					FileInfo fileInfo = new FileInfo(Path.Combine(sourcePath, sourceFileName));
					stream = fileInfo.OpenRead();
					StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, true);
					string text = streamReader.ReadToEnd();
					stream.Close();
					ULS.SendTraceTag(1718444596U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx, "Original content : {0}", new object[] { text });
					CompatibilityParser compatibilityParser = new MasterPageCompatibilityParser("71e9bce111e9429c", true, text);
					string text2;
					ArrayList arrayList;
					string text3;
					if (compatibilityParser.RenderForCompat(out text2, out arrayList, out text3, false, false))
					{
						ULS.SendTraceTag(1718444597U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx, "Upgraded content : {0}", new object[] { text2 });
						byte[] bytes = Encoding.UTF8.GetBytes(text2);
						stream = fileInfo.OpenWrite();
						stream.Write(bytes, 0, bytes.Length);
					}
				}
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
			}
		}

		// Token: 0x06005C34 RID: 23604 RVA: 0x002C1390 File Offset: 0x002BF590
		private void DirectoryDelete(string dirPath, bool recursive)
		{
			ULS.SendTraceTag(896362550U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deleting directory {0}. Delete {1}", new object[]
			{
				dirPath,
				recursive ? "always." : "if not empty."
			});
			if (Directory.Exists(dirPath))
			{
				string[] directories = Directory.GetDirectories(dirPath);
				if (!recursive && directories.Length != 0)
				{
					foreach (string text in directories)
					{
						this.DirectoryDelete(text, recursive);
					}
				}
				if (!recursive && Directory.GetFileSystemEntries(dirPath).Length != 0)
				{
					return;
				}
				if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					try
					{
						if (!administrationOperation.DoDirectoryDelete(dirPath, recursive))
						{
							throw new IOException();
						}
						return;
					}
					catch (RemotingException)
					{
						throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
					}
				}
				Directory.Delete(dirPath, recursive);
			}
		}

		// Token: 0x06005C35 RID: 23605 RVA: 0x002C1468 File Offset: 0x002BF668
		private void DirectoryCreate(string dirPath)
		{
			ULS.SendTraceTag(896362551U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Creating directory {0}", new object[] { dirPath });
			if (!Directory.Exists(dirPath))
			{
				if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					try
					{
						if (!administrationOperation.DoDirectoryCreate(dirPath, true, 1))
						{
							throw new IOException();
						}
						return;
					}
					catch (RemotingException)
					{
						throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
					}
				}
				Directory.CreateDirectory(dirPath);
			}
		}

		// Token: 0x06005C36 RID: 23606 RVA: 0x002C14F0 File Offset: 0x002BF6F0
		protected void FileCopy(string source, string target, bool overwrite)
		{
			ULS.SendTraceTag(896362552U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Copying file {0} to {1}. Overwrite is {2}", new object[]
			{
				source,
				target,
				overwrite ? "true" : "false"
			});
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				try
				{
					if (!administrationOperation.DoFileCopy(source, target, overwrite))
					{
						throw new IOException();
					}
					return;
				}
				catch (RemotingException)
				{
					throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
				}
			}
			File.Copy(source, target, overwrite);
			try
			{
				FileInfo fileInfo = new FileInfo(target);
				fileInfo.CreationTime = fileInfo.LastWriteTime;
			}
			catch
			{
			}
		}

		// Token: 0x06005C37 RID: 23607 RVA: 0x002C15A8 File Offset: 0x002BF7A8
		private void FileDelete(string filepath)
		{
			ULS.SendTraceTag(896362553U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deleting file {0}", new object[] { filepath });
			if (File.Exists(filepath))
			{
				if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					try
					{
						if (!administrationOperation.DoFileDelete(filepath))
						{
							throw new IOException();
						}
						return;
					}
					catch (RemotingException)
					{
						throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
					}
				}
				File.Delete(filepath);
			}
		}

		// Token: 0x06005C38 RID: 23608 RVA: 0x002C162C File Offset: 0x002BF82C
		private bool ShouldUpdateFile(string source, string target, bool force)
		{
			if (force)
			{
				return true;
			}
			if (!File.Exists(target))
			{
				return true;
			}
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(source);
			bool flag = versionInfo.FileVersion != null && versionInfo.FileVersion.Length > 0;
			FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo(target);
			bool flag2 = versionInfo2.FileVersion != null && versionInfo2.FileVersion.Length > 0;
			if (flag != flag2)
			{
				return flag;
			}
			if (flag)
			{
				return this.ShouldUpdateVersionedFile(versionInfo, versionInfo2);
			}
			return this.ShouldUpdateNonVersionedFile(target);
		}

		// Token: 0x06005C39 RID: 23609 RVA: 0x002C16A4 File Offset: 0x002BF8A4
		private bool ShouldUpdateVersionedFile(FileVersionInfo sourceVer, FileVersionInfo targetVer)
		{
			ulong num = (ulong)(((long)sourceVer.FileMajorPart << 48) | ((long)sourceVer.FileMinorPart << 32) | (long)((ulong)((ulong)sourceVer.FileBuildPart << 16)) | (long)((ulong)sourceVer.FilePrivatePart));
			ulong num2 = (ulong)(((long)targetVer.FileMajorPart << 48) | ((long)targetVer.FileMinorPart << 32) | (long)((ulong)((ulong)targetVer.FileBuildPart << 16)) | (long)((ulong)targetVer.FilePrivatePart));
			if (num != num2)
			{
				return num > num2;
			}
			if (sourceVer.Language != targetVer.Language)
			{
				return true;
			}
			if (sourceVer.IsDebug != targetVer.IsDebug)
			{
				return true;
			}
			FileInfo fileInfo = new FileInfo(sourceVer.FileName);
			FileInfo fileInfo2 = new FileInfo(targetVer.FileName);
			return fileInfo.CreationTime >= fileInfo2.CreationTime;
		}

		// Token: 0x06005C3A RID: 23610 RVA: 0x002C1760 File Offset: 0x002BF960
		private bool ShouldUpdateNonVersionedFile(string target)
		{
			FileInfo fileInfo = new FileInfo(target);
			return fileInfo.LastWriteTime == fileInfo.CreationTime;
		}

		// Token: 0x06005C3B RID: 23611 RVA: 0x002C1788 File Offset: 0x002BF988
		private void UpdateGacFile(SPSolutionPackage.SolutionFile file, string sourcePath, bool install)
		{
			if (install)
			{
				ULS.SendTraceTag(896362595U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Installing to GAC - {0}", new object[] { file.FileName });
				string text = sourcePath + "\\" + file.FileName;
				int num;
				if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPAdministrationOperation spadministrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					try
					{
						num = spadministrationOperation.DoGacInstall(text, install);
						goto IL_0078;
					}
					catch (RemotingException)
					{
						throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
					}
				}
				num = FusionInstall.AddAssemblyToCache(text);
				IL_0078:
				if (num != 0)
				{
					if (!SPFarmSolutionPackage.GACAlreadyContainsNewBuild(text))
					{
						throw new SPException(SPResource.GetString("CannotAddToGac", new object[] { file.FileName }));
					}
					ULS.SendTraceTag(3409499U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Finding a new version in GAC. Ignore the current one - {0}", new object[] { text });
					return;
				}
			}
			else
			{
				string text2 = file.AssemblyName.FullName;
				string processorArchitecture = this.GetProcessorArchitecture(file.AssemblyName);
				if (processorArchitecture.Length > 0)
				{
					text2 = text2 + ", ProcessorArchitecture=" + processorArchitecture;
				}
				ULS.SendTraceTag(896362596U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Uninstalling from GAC - {0}", new object[] { text2 });
				int num;
				if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPAdministrationOperation spadministrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					try
					{
						num = spadministrationOperation.DoGacInstall(text2, install);
						goto IL_015D;
					}
					catch (RemotingException)
					{
						throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
					}
				}
				num = FusionInstall.RemoveAssemblyFromCache(text2);
				IL_015D:
				if (num != 0 && num != 1)
				{
					this.LogError(SPResource.GetString("CannotRemoveFromGac", new object[] { file.FileName }));
				}
			}
		}

		// Token: 0x06005C3C RID: 23612 RVA: 0x002C193C File Offset: 0x002BFB3C
		private static bool GACAlreadyContainsNewBuild(string file)
		{
			bool flag = false;
			try
			{
				AssemblyName assemblyName = AssemblyName.GetAssemblyName(file);
				Assembly assembly = Assembly.Load(assemblyName.FullName);
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(file);
				Uri uri = new Uri(assembly.CodeBase);
				FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo(uri.LocalPath);
				flag = versionInfo.FileBuildPart <= versionInfo2.FileBuildPart;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3409500U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Warning - {0} Exception : {1}", new object[] { "The check for file in GAC failed", ex.Message });
			}
			return flag;
		}

		// Token: 0x06005C3D RID: 23613 RVA: 0x002C19E0 File Offset: 0x002BFBE0
		private string GetProcessorArchitecture(AssemblyName assemblyName)
		{
			switch (assemblyName.ProcessorArchitecture)
			{
			case ProcessorArchitecture.None:
				return string.Empty;
			case ProcessorArchitecture.MSIL:
				return "MSIL";
			case ProcessorArchitecture.X86:
				return "x86";
			case ProcessorArchitecture.IA64:
				return "IA64";
			case ProcessorArchitecture.Amd64:
				return "Amd64";
			default:
				return string.Empty;
			}
		}

		// Token: 0x06005C3E RID: 23614 RVA: 0x002C1A34 File Offset: 0x002BFC34
		private void RemoveDirectory(string pathEnsureUnder, string targetDir, bool recursive)
		{
			if (pathEnsureUnder.Length > 0 && !SPSolutionPackage.PathIsUnderDirectory(pathEnsureUnder, targetDir))
			{
				this.LogWarning(SPResource.GetString("CouldNotRemoveDir", new object[] { targetDir }));
				ULS.SendTraceTag(896362597U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Could not remove dir. Target dir {0} not under {1}", new object[] { targetDir, pathEnsureUnder });
				return;
			}
			try
			{
				this.DirectoryDelete(targetDir, recursive);
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("CouldNotRemoveDir", new object[] { targetDir });
				this.LogWarning(@string);
				ULS.SendTraceTag(896362599U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Warning - {0} Exception : {1}", new object[] { @string, ex.Message });
			}
		}

		// Token: 0x06005C3F RID: 23615 RVA: 0x002C1B04 File Offset: 0x002BFD04
		private void CreateDirectories(string vrPath, int compatibilityLevel)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			foreach (SPSolutionPackage.SolutionFile solutionFile in base.SolutionPackageFiles)
			{
				SPSolutionPackage.SolutionFileType solutionFileTypeForDeployment = this.GetSolutionFileTypeForDeployment(solutionFile);
				string text = null;
				try
				{
					switch (solutionFileTypeForDeployment)
					{
					case SPSolutionPackage.SolutionFileType.ApplicationAssembly:
						if (!flag)
						{
							if (vrPath.Length <= 0)
							{
								throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
							}
							text = vrPath + "\\bin";
							this.DirectoryCreate(text);
							flag = true;
						}
						break;
					case SPSolutionPackage.SolutionFileType.ApplicationResource:
						if (!flag2)
						{
							if (vrPath.Length <= 0)
							{
								throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
							}
							text = vrPath + "\\resources";
							this.DirectoryCreate(text);
							flag2 = true;
						}
						break;
					case SPSolutionPackage.SolutionFileType.ClassResource:
						text = this.GetClassResourcesRoot(vrPath, solutionFile.ParentFile);
						this.DirectoryCreate(text);
						break;
					case SPSolutionPackage.SolutionFileType.DwpFile:
						if (!flag3)
						{
							if (vrPath.Length <= 0)
							{
								throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
							}
							text = vrPath + "\\wpcatalog";
							this.DirectoryCreate(text);
							flag3 = true;
						}
						break;
					case SPSolutionPackage.SolutionFileType.FeatureElement:
					case SPSolutionPackage.SolutionFileType.FeatureFile:
					{
						string farmFeaturesRoot = SPFeatureDefinition.GetFarmFeaturesRoot(compatibilityLevel);
						text = farmFeaturesRoot + "\\" + solutionFile.FileDir;
						if (!SPSolutionPackage.PathIsUnderDirectory(farmFeaturesRoot, text))
						{
							throw new SPException(SPResource.GetString("FeatureElementNotUnderFeaturesPath", new object[0]));
						}
						this.DirectoryCreate(text);
						break;
					}
					case SPSolutionPackage.SolutionFileType.SiteDefinitionTemplate:
					{
						string text2 = SPUtility.GetTemplatesSetupPath(compatibilityLevel) + "\\SiteTemplates";
						text = text2 + "\\" + solutionFile.FileDir;
						if (!SPSolutionPackage.PathIsUnderDirectory(text2, text))
						{
							throw new SPException(SPResource.GetString("FeatureElementNotUnderTemplatesPath", new object[0]));
						}
						this.DirectoryCreate(text);
						break;
					}
					case SPSolutionPackage.SolutionFileType.ApplicationGlobalResource:
						if (!flag4)
						{
							if (vrPath.Length <= 0)
							{
								throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
							}
							text = vrPath + "\\App_GlobalResources";
							this.DirectoryCreate(text);
							flag4 = true;
						}
						break;
					}
				}
				catch
				{
					if (text != null)
					{
						this.LogError(SPResource.GetString("CouldNotCreateDir", new object[] { text }));
					}
					throw;
				}
			}
		}

		// Token: 0x06005C40 RID: 23616 RVA: 0x002C1DB0 File Offset: 0x002BFFB0
		private void RemoveDirectories(string vrPath, int compatibilityLevel)
		{
			foreach (SPSolutionPackage.SolutionFile solutionFile in base.SolutionPackageFiles)
			{
				SPSolutionPackage.SolutionFileType solutionFileTypeForDeployment = this.GetSolutionFileTypeForDeployment(solutionFile);
				if (this.ShouldRemoveFile(solutionFile))
				{
					if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.ApplicationAssembly)
					{
						if (vrPath.Length <= 0)
						{
							throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
						}
						string text = vrPath + "\\bin";
						this.RemoveDirectory(vrPath, text, false);
					}
					else if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.ApplicationResource || solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.ApplicationGlobalResource)
					{
						if (vrPath.Length <= 0)
						{
							throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
						}
						string text2 = vrPath + "\\" + SPFarmSolutionPackage.GetAppResourceDir(solutionFileTypeForDeployment);
						this.RemoveDirectory(vrPath, text2, false);
					}
					else if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.ClassResource)
					{
						string text3 = this.GetClassResourcesRoot(vrPath, solutionFile.ParentFile);
						if (solutionFile.FileName.IndexOf('\\') >= 0)
						{
							string directoryName = Path.GetDirectoryName(text3 + "\\" + solutionFile.FileName);
							this.RemoveDirectory(text3, directoryName, false);
						}
						this.RemoveDirectory(string.Empty, text3, false);
						if (this.GetSolutionFileTypeForDeployment(solutionFile.ParentFile) == SPSolutionPackage.SolutionFileType.GlobalAssembly)
						{
							text3 = Directory.GetParent(text3).ToString();
							this.RemoveDirectory(string.Empty, text3, false);
						}
					}
					else if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.DwpFile)
					{
						if (vrPath.Length <= 0)
						{
							throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
						}
						string text4 = vrPath + "\\wpcatalog";
						this.RemoveDirectory(vrPath, text4, false);
					}
					else if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.FeatureElement || solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.FeatureFile || solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.SiteDefinitionTemplate)
					{
						string text5;
						if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.FeatureElement || solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.FeatureFile)
						{
							text5 = SPFeatureDefinition.GetFarmFeaturesRoot(compatibilityLevel);
						}
						else
						{
							text5 = SPUtility.GetTemplatesSetupPath(compatibilityLevel) + "\\SiteTemplates";
						}
						string text6 = text5 + "\\" + solutionFile.FileDir;
						bool flag = solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.SiteDefinitionTemplate;
						this.RemoveDirectory(text5, text6, flag);
					}
					else if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.TemplateFile || solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.RootFile)
					{
						string text7;
						if (solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.TemplateFile)
						{
							if (solutionFile.FileDir != null && solutionFile.FileDir.StartsWith("admin\\", StringComparison.OrdinalIgnoreCase))
							{
								text7 = SPUtility.GetTemplatesSetupPath();
							}
							else
							{
								text7 = SPUtility.GetTemplatesSetupPath(compatibilityLevel);
							}
						}
						else
						{
							string fileDir = solutionFile.FileDir;
							if (!string.IsNullOrEmpty(fileDir) && SPUtility.IsSetupPathVersioned(fileDir))
							{
								text7 = SPUtility.GetVersionedGenericSetupPath(string.Empty, compatibilityLevel);
							}
							else
							{
								text7 = SPUtility.GetCurrentGenericSetupPath(string.Empty);
							}
						}
						if (solutionFile.FileName.IndexOf('\\') >= 0)
						{
							string directoryName2 = Path.GetDirectoryName(Path.Combine(text7, solutionFile.FileName));
							this.RemoveDirectory(text7, directoryName2, false);
						}
					}
				}
			}
		}

		// Token: 0x06005C41 RID: 23617 RVA: 0x002C2074 File Offset: 0x002C0274
		private bool IsLangSpecific(SPSolutionPackage.SolutionFile file)
		{
			if (this.GetSolutionFileTypeForDeployment(file) == SPSolutionPackage.SolutionFileType.GlobalAssembly)
			{
				return file.AssemblyName.CultureInfo.LCID != CultureInfo.InvariantCulture.LCID;
			}
			int num = file.FileName.IndexOf('\\');
			if (num <= 0)
			{
				return false;
			}
			string text = file.FileName.Substring(0, num);
			bool flag;
			try
			{
				new CultureInfo(text);
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06005C42 RID: 23618 RVA: 0x002C20F0 File Offset: 0x002C02F0
		protected override void LogError(string error)
		{
			this._errorsOccurred = true;
			if (this.ErrorMessage.Length != 0)
			{
				this.ErrorMessage += Environment.NewLine;
			}
			this.ErrorMessage += error;
			if (this._logWriter != null)
			{
				this._logWriter.WriteLine(error);
			}
			ULS.SendTraceTag(896362602U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error occurred for solution {0} - {1}", new object[] { base.Name, error });
		}

		// Token: 0x06005C43 RID: 23619 RVA: 0x002C2178 File Offset: 0x002C0378
		private void LogWarning(string warning)
		{
			this._warningsOccurred = true;
			if (this.WarningMessage.Length != 0)
			{
				this.WarningMessage += Environment.NewLine;
			}
			this.WarningMessage += warning;
			if (this._logWriter != null)
			{
				this._logWriter.WriteLine(warning);
			}
			ULS.SendTraceTag(896362603U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings occurred for solution {0} - {1}", new object[] { base.Name, warning });
		}

		// Token: 0x06005C44 RID: 23620 RVA: 0x002C2200 File Offset: 0x002C0400
		private string GetClassResourcesRoot(string vrPath, SPSolutionPackage.SolutionFile file)
		{
			string text;
			if (this.GetSolutionFileTypeForDeployment(file) == SPSolutionPackage.SolutionFileType.GlobalAssembly)
			{
				text = SPUtility.GetGenericSetupPathBase() + "\\wpresources\\" + this.GetClassResourceSubDir(file);
			}
			else
			{
				if (vrPath.Length <= 0)
				{
					throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
				}
				text = vrPath + "\\wpresources\\" + this.GetClassResourceSubDir(file);
			}
			return text;
		}

		// Token: 0x06005C45 RID: 23621 RVA: 0x002C2264 File Offset: 0x002C0464
		private string GetClassResourceSubDir(SPSolutionPackage.SolutionFile file)
		{
			SPSolutionPackage.SolutionFileType solutionFileTypeForDeployment = this.GetSolutionFileTypeForDeployment(file);
			return WebPart.GetClassResourceSubDir(file.AssemblyName, solutionFileTypeForDeployment == SPSolutionPackage.SolutionFileType.GlobalAssembly, true);
		}

		// Token: 0x06005C46 RID: 23622 RVA: 0x002C228B File Offset: 0x002C048B
		private SPSolutionPackage.SolutionFileType GetSolutionFileTypeForDeployment(SPSolutionPackage.SolutionFile file)
		{
			if (file.FileType == SPSolutionPackage.SolutionFileType.GlobalAssembly && !this.GlobalInstall)
			{
				return SPSolutionPackage.SolutionFileType.ApplicationAssembly;
			}
			return file.FileType;
		}

		// Token: 0x0400378D RID: 14221
		private const string WebConfigFileName = "web.config";

		// Token: 0x0400378E RID: 14222
		private const string BinSubDir = "bin";

		// Token: 0x0400378F RID: 14223
		private const string ApplicationResourceSubDir = "resources";

		// Token: 0x04003790 RID: 14224
		private const string ApplicationGlobalResourceSubDir = "App_GlobalResources";

		// Token: 0x04003791 RID: 14225
		private const string GlobalResourcesSubDir = "_wpresources";

		// Token: 0x04003792 RID: 14226
		private const string CatalogSubDir = "wpcatalog";

		// Token: 0x04003793 RID: 14227
		private const string PolicyFileNamedPermSetXPath = "//configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets";

		// Token: 0x04003794 RID: 14228
		private const string PolicyFileFirstMatchCodeGroupXPath = "//configuration/mscorlib/security/policy/PolicyLevel/CodeGroup[@class=\"FirstMatchCodeGroup\"]";

		// Token: 0x04003795 RID: 14229
		private const string WssCustomPolicyName = "WSS_Custom";

		// Token: 0x04003796 RID: 14230
		private const string WssCustomPolicyFilePrefix = "wss_custom_";

		// Token: 0x04003797 RID: 14231
		private const string attrSecurityNodePolicyFile = "policyFile";

		// Token: 0x04003798 RID: 14232
		private const string WebConfigTrustNodeXPath = "//configuration/system.web/trust";

		// Token: 0x04003799 RID: 14233
		private const string WebConfigTrustLevelXPath = "//configuration/system.web/securityPolicy/trustLevel";

		// Token: 0x0400379A RID: 14234
		private const string WebConfigSecurityPolicyXPath = "//configuration/system.web/securityPolicy";

		// Token: 0x0400379B RID: 14235
		private const string LocalResourcesSubDir = "wpresources";

		// Token: 0x0400379C RID: 14236
		private bool _errorsOccurred;

		// Token: 0x0400379D RID: 14237
		private bool _warningsOccurred;

		// Token: 0x0400379E RID: 14238
		private TextWriter _logWriter;

		// Token: 0x0400379F RID: 14239
		private string _cabDir;

		// Token: 0x040037A0 RID: 14240
		private bool _globalFilesInstalled;

		// Token: 0x040037A1 RID: 14241
		private bool _globallyInstalled;

		// Token: 0x040037A2 RID: 14242
		private bool _removeLangNeutralGlobalFiles;

		// Token: 0x040037A3 RID: 14243
		private bool _removeLangSpecGlobalFiles;

		// Token: 0x040037A4 RID: 14244
		private bool _removeLangNeutralVserverFiles;
	}
}
