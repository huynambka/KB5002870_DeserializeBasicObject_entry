using System;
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

namespace Microsoft.SharePoint.Administration;

internal class SPFarmSolutionPackage : SPSolutionPackage
{
	private const string WebConfigFileName = "web.config";

	private const string BinSubDir = "bin";

	private const string ApplicationResourceSubDir = "resources";

	private const string ApplicationGlobalResourceSubDir = "App_GlobalResources";

	private const string GlobalResourcesSubDir = "_wpresources";

	private const string CatalogSubDir = "wpcatalog";

	private const string PolicyFileNamedPermSetXPath = "//configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets";

	private const string PolicyFileFirstMatchCodeGroupXPath = "//configuration/mscorlib/security/policy/PolicyLevel/CodeGroup[@class=\"FirstMatchCodeGroup\"]";

	private const string WssCustomPolicyName = "WSS_Custom";

	private const string WssCustomPolicyFilePrefix = "wss_custom_";

	private const string attrSecurityNodePolicyFile = "policyFile";

	private const string WebConfigTrustNodeXPath = "//configuration/system.web/trust";

	private const string WebConfigTrustLevelXPath = "//configuration/system.web/securityPolicy/trustLevel";

	private const string WebConfigSecurityPolicyXPath = "//configuration/system.web/securityPolicy";

	private const string LocalResourcesSubDir = "wpresources";

	private bool _errorsOccurred;

	private bool _warningsOccurred;

	private TextWriter _logWriter;

	private string _cabDir;

	private bool _globalFilesInstalled;

	private bool _globallyInstalled;

	private bool _removeLangNeutralGlobalFiles;

	private bool _removeLangSpecGlobalFiles;

	private bool _removeLangNeutralVserverFiles;

	internal string CabFileLocation => _cabDir;

	internal override string DefaultFeatureAndElementsManifestXsd => SPUtility.GetVersionedGenericSetupPath("template\\xml\\wss.xsd", 15);

	private bool GlobalInstall => _globallyInstalled;

	internal SPFarmSolutionPackage(string name, string cabDir)
		: base(name)
	{
		_cabDir = cabDir;
	}

	internal SPDeployStatus EnableWebApplication(string vrPath, bool globalInstall, TextWriter logWriter, bool force, int compatibilityLevel)
	{
		_errorsOccurred = false;
		_warningsOccurred = false;
		_logWriter = logWriter;
		ULS.SendTraceTag(896361846u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : EnableWebApplication. Name : '{0}' VrPath : '{1}' Install : '{2}'. Force : '{3}'", base.Name, (vrPath.Length > 0) ? vrPath : "global install", globalInstall ? "Global" : "Bin", force ? "True" : "False");
		string newCasPolicyFile = string.Empty;
		string currentCasPolicyFile = string.Empty;
		string newPolicyName = string.Empty;
		string currentPolicyName = string.Empty;
		ErrorMessage = string.Empty;
		WarningMessage = string.Empty;
		_globallyInstalled = globalInstall;
		UpdateFiles(vrPath, install: true, force, compatibilityLevel);
		if (base.ContainsCasPolicy)
		{
			GetCasPolicyInformationWebConfig(vrPath, install: true, out currentPolicyName, out newPolicyName, out currentCasPolicyFile, out newCasPolicyFile);
			if (currentCasPolicyFile.Length > 0 && newCasPolicyFile.Length > 0)
			{
				string tempFileName = Path.GetTempFileName();
				try
				{
					FileCopy(currentCasPolicyFile, tempFileName, overwrite: true);
					if (UpdatePolicyFile(tempFileName, install: true))
					{
						BackupFile(currentCasPolicyFile);
						FileCopy(tempFileName, newCasPolicyFile, overwrite: true);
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
						ULS.SendTraceTag(896361847u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Cannot delete temp file {0} ", tempFileName);
					}
				}
			}
		}
		if (base.ContainsWebConfigEntities || base.ContainsCasPolicy)
		{
			if (vrPath.Length <= 0)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "SolutionDeploymentNoUrlForVServerAssembly"));
			}
			UpdateWebConfig(vrPath, currentPolicyName, newPolicyName, currentCasPolicyFile, newCasPolicyFile, install: true);
		}
		_globalFilesInstalled = true;
		if (!_errorsOccurred)
		{
			if (!_warningsOccurred)
			{
				return SPDeployStatus.Success;
			}
			return SPDeployStatus.Warning;
		}
		return SPDeployStatus.Error;
	}

	internal SPDeployStatus DisableWebApplication(string vrPath, bool globallyInstalled, int globalPkgRefs, int globalGrpRefs, int vserverGrpRefs, TextWriter logWriter, int compatibilityLevel, int globalCompatibilityLevelRefs)
	{
		_errorsOccurred = false;
		_logWriter = logWriter;
		_warningsOccurred = false;
		ErrorMessage = string.Empty;
		WarningMessage = string.Empty;
		string newCasPolicyFile = string.Empty;
		string currentCasPolicyFile = string.Empty;
		string newPolicyName = string.Empty;
		string currentPolicyName = string.Empty;
		_globallyInstalled = globallyInstalled;
		ULS.SendTraceTag(896361848u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : DisableWebApplication. Name : '{0}' Langpack globally Installed : {1}", base.Name, globallyInstalled ? "True" : "False");
		ULS.SendTraceTag(896361849u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : WebApps this langpack is globally installed: {0}. This is used to decide Lang neutral and langspecific global files", globalPkgRefs);
		ULS.SendTraceTag(896361850u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : WebApps all langpacks globally installed: {0}. This is used to decide Lang neutral global files", globalGrpRefs);
		ULS.SendTraceTag(896362032u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Number of global installs in this web app: {0}. This is used to decide Lang neutral web app specific file like dwp files.", vserverGrpRefs);
		_removeLangNeutralGlobalFiles = true;
		_removeLangSpecGlobalFiles = true;
		_removeLangNeutralVserverFiles = true;
		_ = GlobalInstall;
		if (globalPkgRefs > 1)
		{
			_removeLangNeutralGlobalFiles = false;
			_removeLangSpecGlobalFiles = false;
		}
		else if (globalGrpRefs > 1)
		{
			_removeLangNeutralGlobalFiles = false;
		}
		if (vserverGrpRefs > 1)
		{
			_removeLangNeutralVserverFiles = false;
		}
		if (globalCompatibilityLevelRefs > 1)
		{
			_removeLangSpecGlobalFiles = false;
		}
		ULS.SendTraceTag(896362041u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Remove lang neutral global files : {0}", _removeLangNeutralGlobalFiles ? "True" : "False");
		ULS.SendTraceTag(896362081u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Remove lang specific global files : {0}", _removeLangSpecGlobalFiles ? "True" : "False");
		ULS.SendTraceTag(896362082u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Remove lang neutral web application files : {0}", _removeLangNeutralVserverFiles ? "True" : "False");
		if (base.ContainsCasPolicy)
		{
			GetCasPolicyInformationWebConfig(vrPath, install: false, out currentPolicyName, out newPolicyName, out currentCasPolicyFile, out newCasPolicyFile);
			if (currentCasPolicyFile.Length > 0)
			{
				string tempFileName = Path.GetTempFileName();
				try
				{
					FileCopy(currentCasPolicyFile, tempFileName, overwrite: true);
					if (UpdatePolicyFile(tempFileName, install: false))
					{
						BackupFile(currentCasPolicyFile);
						FileCopy(tempFileName, currentCasPolicyFile, overwrite: true);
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
						ULS.SendTraceTag(896362083u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Cannot delete temp file {0} ", tempFileName);
					}
				}
			}
		}
		if (base.ContainsWebConfigEntities)
		{
			if (vrPath.Length <= 0)
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
			}
			UpdateWebConfig(vrPath, string.Empty, string.Empty, string.Empty, string.Empty, install: false);
		}
		UpdateFiles(vrPath, install: false, force: false, compatibilityLevel);
		if (!_errorsOccurred)
		{
			if (!_warningsOccurred)
			{
				return SPDeployStatus.Success;
			}
			return SPDeployStatus.Warning;
		}
		return SPDeployStatus.Error;
	}

	internal void AddFeatureDefinitions(bool force, int compatibilityLevel)
	{
		SPFeatureDefinitionCollection featureDefinitions = SPFarm.Local.FeatureDefinitions;
		SPFeatureDefinitionContext context = new SPFarmFeatureDefinitionContext();
		AddFeatureDefinitions(featureDefinitions, context, force, null, null, compatibilityLevel);
	}

	internal void RemoveFeatureDefinitions(int compatibilityLevel)
	{
		if (base.PackageSolutionType != SolutionType.WspSolution)
		{
			return;
		}
		SPFeatureDefinitionCollection featureDefinitions = SPFarm.Local.FeatureDefinitions;
		if (compatibilityLevel == 0)
		{
			compatibilityLevel = base.CompatibilityLevel;
		}
		foreach (WspSolutionFeature wspFeature in base.WspFeatures)
		{
			try
			{
				featureDefinitions.Remove(wspFeature.FeatureId, compatibilityLevel, force: true);
			}
			catch (ArgumentException)
			{
			}
		}
	}

	internal void DeploymentCallout(SPSolution solution, SPWebApplication webApp)
	{
		if (base.HasCallout)
		{
			ULS.SendTraceTag(896362084u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Getting solution receiver instance from assembly '{0}' and type '{1}' for solution '{2}'.", base.CalloutAssemblyString, base.CalloutTypeName, base.Name);
			SPSolutionReceiver receiverInstance = SPUtilityInternal.GetReceiverInstance<SPSolutionReceiver>(base.CalloutAssemblyString, base.CalloutTypeName);
			try
			{
				ULS.SendTraceTag(896362085u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Creating SPSolutionReceiverProperties object...");
				SPSolutionReceiverProperties sPSolutionReceiverProperties = new SPSolutionReceiverProperties();
				sPSolutionReceiverProperties.Solution = solution;
				sPSolutionReceiverProperties.WebApplication = webApp;
				ULS.SendTraceTag(896362086u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Calling 'SolutionDeploying' method of solution receiver for solution '{0}'.", base.Name);
				receiverInstance.SolutionDeploying(sPSolutionReceiverProperties);
			}
			catch (Exception ex)
			{
				if (ex is TargetInvocationException)
				{
					ULS.SendTraceTag(896362087u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Solution Deployment : Call out target method 'SolutionDeploying' threw the an exception for solution '{0}': {1}", base.Name, ex);
					Exception innerException = ex.InnerException;
					if (innerException != null)
					{
						throw innerException;
					}
				}
				throw;
			}
			ULS.SendTraceTag(896362088u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Call out method 'SolutionDeploying' completed successfully for solution '{0}'.", base.Name);
		}
		else
		{
			ULS.SendTraceTag(896362089u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : No deployment call out defined for solution '{0}'.", base.Name);
		}
	}

	protected override void ValidateSolutionManifest()
	{
		XmlTextReader xmlStreamReader = LoadFileAsXmlTextReader("manifest.xml");
		SPUtility.XsdValidateXml(xmlStreamReader, "manifest.xml", DefaultFeatureAndElementsManifestXsd, "Solution", SPFarmSolutionManifestValidationCallBack);
	}

	private void SPFarmSolutionManifestValidationCallBack(object sender, ValidationEventArgs evtargs)
	{
		XmlSchemaException exception = evtargs.Exception;
		string strMessage = ((exception == null) ? (SPResource.GetString("SolutionManifestFailedValidation", SolutionId, "manifest.xml") + ": " + evtargs.Message) : (SPResource.GetString("SolutionManifestFailedValidationWithDetails", SolutionId, "manifest.xml", exception.LineNumber, exception.LinePosition) + ": " + evtargs.Message));
		throw new SPException(strMessage);
	}

	protected override bool FileExists(string solutionRelativePath)
	{
		return File.Exists(SolutionRelativeToFullPath(solutionRelativePath));
	}

	protected override bool DirectoryExists(string solutionRelativePath)
	{
		return Directory.Exists(SolutionRelativeToFullPath(solutionRelativePath));
	}

	protected override XmlDocument LoadFileAsXmlDocument(string solutionRelativePath)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using XmlTextReader xmlTextReader = new XmlTextReader(SolutionRelativeToFullPath(solutionRelativePath));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDocument.Load(xmlTextReader);
		return xmlDocument;
	}

	protected override XmlTextReader LoadFileAsXmlTextReader(string solutionRelativePath)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(SolutionRelativeToFullPath(solutionRelativePath));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return xmlTextReader;
	}

	protected override Stream LoadFileAsStream(string solutionRelativePath)
	{
		return File.OpenRead(SolutionRelativeToFullPath(solutionRelativePath));
	}

	protected override AssemblyName GetAssemblyName(string solutionRelativePath)
	{
		return AssemblyName.GetAssemblyName(SolutionRelativeToFullPath(solutionRelativePath));
	}

	protected override bool ShouldRemoveFileWebConfigEntries(SolutionFile file)
	{
		if (!_removeLangNeutralVserverFiles)
		{
			return IsLangSpecific(file);
		}
		return true;
	}

	private string SolutionRelativeToFullPath(string solutionRelativePath)
	{
		return CabFileLocation + "\\" + solutionRelativePath;
	}

	private bool GetCasPolicyInformationWebConfig(string vrPath, bool install, out string currentPolicyName, out string newPolicyName, out string currentCasPolicyFile, out string newCasPolicyFile)
	{
		currentPolicyName = string.Empty;
		newPolicyName = string.Empty;
		currentCasPolicyFile = string.Empty;
		newCasPolicyFile = string.Empty;
		XmlDocument xmlDocument = LoadWebConfig(vrPath);
		if (xmlDocument == null)
		{
			ULS.SendTraceTag(896362090u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Web.config MISSING at {0} ", vrPath);
			return false;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("//configuration/system.web/trust");
		if (xmlNode == null)
		{
			ULS.SendTraceTag(896362091u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : No trust node in Web.config at {0}. Xpath : {1} ", vrPath, "//configuration/system.web/trust");
			throw new SPException(SPResource.GetString("CasDeployNoTrustNode", base.Name, GetWebConfigPath(vrPath)));
		}
		string text = SPUtility.XmlGetAttrVal(xmlNode, "level");
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(896362092u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing level attr in trust node in Web.config at {0}. Xpath : {1} ", vrPath, "//configuration/system.web/trust");
			return false;
		}
		if (string.Compare(text, "full", StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			ULS.SendTraceTag(896362093u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Full trust in trust node in Web.config at {0}. Xpath : {1} ", vrPath, "//configuration/system.web/trust");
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
		if (xmlNode2 != null)
		{
			string text3 = SPUtility.XmlGetAttrVal(xmlNode2, "policyFile");
			if (string.IsNullOrEmpty(text3))
			{
				ULS.SendTraceTag(896362094u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : No policy file attribute for policy {0} in web.config at {1}. Xpath : {2} ", currentPolicyName, vrPath, text2);
				return false;
			}
			if (!File.Exists(text3))
			{
				ULS.SendTraceTag(896362095u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : MISSING Policy File {0} for policy {1} in web.config at {2}.", text3, currentPolicyName, vrPath);
				return false;
			}
			currentCasPolicyFile = text3;
			if (install)
			{
				if (string.Compare(text, "WSS_Custom", StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					ULS.SendTraceTag(896362096u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "CAS Deployment : Current trust policy is wss_custom in trust node in Web.config at {0}. Xpath : {1} ", vrPath, "//configuration/system.web/trust");
					newCasPolicyFile = currentCasPolicyFile;
				}
				else
				{
					newCasPolicyFile = CreateCustomPolicyFileName(currentCasPolicyFile);
				}
				ULS.SendTraceTag(896362097u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : New policy file is  {0} ", newCasPolicyFile);
			}
			return true;
		}
		ULS.SendTraceTag(896362098u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : No policy file for policy {0} in web.config at {1}. Xpath : {2} ", currentPolicyName, vrPath, text2);
		return false;
	}

	private string CreateCustomPolicyFileName(string file)
	{
		string fullPath = Path.GetFullPath(file);
		string directoryName = Path.GetDirectoryName(fullPath);
		string fileName = Path.GetFileName(fullPath);
		string path = "wss_custom_" + fileName;
		string text = Path.Combine(directoryName, path);
		if (text.Length > 259)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fullPath);
			string extension = Path.GetExtension(fullPath);
			int num = 259 - directoryName.Length - 1 - extension.Length;
			if (num >= "wss_custom_".Length)
			{
				int length = num - "wss_custom_".Length;
				text = Path.Combine(directoryName, "wss_custom_" + fileNameWithoutExtension.Substring(0, length) + extension);
			}
			else
			{
				text = Path.Combine(directoryName, "wss_custom_".Substring(0, num) + extension);
			}
		}
		ULS.SendTraceTag(896362099u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : New policy file is {0}", text);
		if (File.Exists(text))
		{
			int num2 = 259 - text.Length;
			if (num2 >= Guid.NewGuid().ToString().Length)
			{
				ULS.SendTraceTag(896362100u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : File Exists. Appending guid to the policy filename");
				return AppendGuid(text);
			}
			ULS.SendTraceTag(896362101u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : File Exists. No space to append Guid for unique name. New policy file is {0}", text);
			return text;
		}
		return text;
	}

	private string AppendDateTime(string file)
	{
		DateTime now = DateTime.Now;
		string text = string.Format(CultureInfo.InvariantCulture, "_{0}_{1}_{2}_{3}_{4}_{5}", now.Year.ToString("0000", CultureInfo.InvariantCulture), now.Month.ToString("00", CultureInfo.InvariantCulture), now.Day.ToString("00", CultureInfo.InvariantCulture), now.Hour.ToString("00", CultureInfo.InvariantCulture), now.Minute.ToString("00", CultureInfo.InvariantCulture), now.Second.ToString("00", CultureInfo.InvariantCulture));
		string path = Path.GetFileNameWithoutExtension(file) + text + Path.GetExtension(file);
		return Path.Combine(Path.GetDirectoryName(file), path);
	}

	private string AppendGuid(string file)
	{
		string path = string.Concat(Path.GetFileNameWithoutExtension(file), "_", Guid.NewGuid(), Path.GetExtension(file));
		return Path.Combine(Path.GetDirectoryName(file), path);
	}

	private void BackupFile(string file)
	{
		try
		{
			string text = Path.ChangeExtension(file, ".bak");
			if (File.Exists(text))
			{
				text = AppendDateTime(text);
			}
			FileCopy(file, text, overwrite: true);
			ULS.SendTraceTag(896362102u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Created a backup of file {0}. Backup file is {1}", file, text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(896362103u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Error while backing current policy file {0}. Exception : {1}", file, ex.Message);
		}
	}

	private bool UpdatePolicyFile(string file, bool install)
	{
		bool flag = false;
		ULS.SendTraceTag(896362104u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Processing policy file {0}. {1} policies", file, install ? "Adding" : "Removing");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(file))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		flag = ((!install) ? RemoveCasPoliciesXml(xmlDocument, ignoreError: false) : AddCasPoliciesXml(xmlDocument, file));
		if (flag)
		{
			xmlDocument.Save(file);
		}
		else
		{
			ULS.SendTraceTag(896362105u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Policy file {0} NOT changed and so not saving.");
		}
		return flag;
	}

	private bool AddCasPoliciesXml(XmlDocument xmlPolicy, string pathPolicyFile)
	{
		bool result = false;
		ULS.SendTraceTag(896362106u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Adding CAS policy nodes to the policy file {0}.", pathPolicyFile);
		try
		{
			RemoveCasPoliciesXml(xmlPolicy, ignoreError: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(896362288u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Error while removing nodes while adding CAS policy. Exception : {0}", ex.Message);
		}
		XmlNode xmlNode = xmlPolicy.SelectSingleNode("//configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets");
		if (xmlNode == null)
		{
			ULS.SendTraceTag(896362289u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing NamedPermissionSets node in policy file {0}.", pathPolicyFile);
			return result;
		}
		XmlNode xmlNode2 = xmlPolicy.SelectSingleNode("//configuration/mscorlib/security/policy/PolicyLevel/CodeGroup[@class=\"FirstMatchCodeGroup\"]");
		if (xmlNode2 == null)
		{
			ULS.SendTraceTag(896362290u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing FirstMatch CodeGroup node in policy file {0}.", pathPolicyFile);
			throw new SPException(SPResource.GetString("CasDeployNoFirstMatchCodeGroup", base.Name, pathPolicyFile));
		}
		XmlNode refChild = xmlNode2.SelectSingleNode("IMembershipCondition");
		foreach (CasPolicy wspCasPolicy in base.WspCasPolicies)
		{
			XmlNode xmlNode3 = xmlPolicy.ImportNode(wspCasPolicy.PermissionSet, deep: true);
			xmlNode.PrependChild(xmlNode3);
			ULS.SendTraceTag(896362291u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Added CAS Permission Set. Xml : {0}", xmlNode3.OuterXml);
			foreach (XmlElement codeGroup in wspCasPolicy.CodeGroups)
			{
				XmlNode xmlNode4 = xmlPolicy.ImportNode(codeGroup, deep: true);
				xmlNode2.InsertAfter(xmlNode4, refChild);
				ULS.SendTraceTag(896362292u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Added CAS CodeGroup. Xml : {0}", xmlNode4.OuterXml);
			}
			result = true;
		}
		ULS.SendTraceTag(896362293u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Finished adding CAS policy nodes to the policy file {0}.", pathPolicyFile);
		return result;
	}

	private bool RemoveCasPoliciesXml(XmlDocument xmlPolicy, bool ignoreError)
	{
		bool result = false;
		ULS.SendTraceTag(896362294u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Removing CAS policy nodes from the policy file.");
		XmlNode xmlNode = xmlPolicy.SelectSingleNode("//configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets");
		if (xmlNode == null && !ignoreError)
		{
			ULS.SendTraceTag(896362295u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Missing NamedPermissionSets node in policy file.");
		}
		foreach (CasPolicy wspCasPolicy in base.WspCasPolicies)
		{
			string text = SPUtility.XmlGetAttrVal(wspCasPolicy.PermissionSet, "Name");
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(896362296u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing Name attribute in CasPolicy structure.");
				continue;
			}
			XmlNode xmlNode2 = xmlPolicy.SelectSingleNode("//configuration/mscorlib/security/policy/PolicyLevel/CodeGroup[@class=\"FirstMatchCodeGroup\"]");
			if (xmlNode2 != null)
			{
				XmlNodeList xmlNodeList = xmlNode2.SelectNodes("CodeGroup[@PermissionSetName=\"" + text + "\"]");
				if ((xmlNodeList == null || xmlNodeList.Count == 0) && !ignoreError)
				{
					ULS.SendTraceTag(896362297u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing CodeGroup node for Permission Set {0} in policy file.", text);
				}
				else
				{
					if (xmlNodeList.Count != wspCasPolicy.CodeGroups.Count)
					{
						ULS.SendTraceTag(896362337u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Count of CodeGroup nodes in CasPolicy structure : {0}. in policyFile : {1}", wspCasPolicy.CodeGroups.Count, xmlNodeList.Count);
					}
					foreach (XmlNode item in xmlNodeList)
					{
						xmlNode2.RemoveChild(item);
						ULS.SendTraceTag(896362338u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Removed CAS CodeGroup. Xml : {0}", item.OuterXml);
						result = true;
					}
				}
			}
			else if (!ignoreError)
			{
				ULS.SendTraceTag(896362339u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Missing FirstMatch CodeGroup node in policy file.");
			}
			ULS.SendTraceTag(896362340u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Removing node for PermissionSet {0}", text);
			if (xmlNode != null)
			{
				XmlNode xmlNode4 = xmlNode.SelectSingleNode("PermissionSet[@Name=\"" + text + "\"]");
				if (xmlNode4 != null)
				{
					xmlNode.RemoveChild(xmlNode4);
					ULS.SendTraceTag(896362341u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Removed CAS Permission Set. Xml : {0}", xmlNode4.OuterXml);
					result = true;
				}
				else if (!ignoreError)
				{
					ULS.SendTraceTag(896362342u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Missing PermissionSet node with Name {0} in policy file", text);
				}
			}
		}
		ULS.SendTraceTag(896362343u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Finished removing CAS policy nodes to the policy file.");
		return result;
	}

	private void UpdateWebConfig(string vrPath, string currentPolicyName, string newPolicyName, string currentCasPolicyFile, string newCasPolicyFile, bool install)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (!install && !File.Exists(GetWebConfigPath(vrPath)))
		{
			return;
		}
		XmlDocument xmlDocument = LoadWebConfig(vrPath);
		if (xmlDocument != null)
		{
			ULS.SendTraceTag(896362344u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Updating web.config Path - {0}", GetWebConfigPath(vrPath));
			flag = UpdateSafeControlEntries(xmlDocument, install);
			flag2 = UpdateTrustLevel(xmlDocument, GetWebConfigPath(vrPath), currentPolicyName, newPolicyName, currentCasPolicyFile, newCasPolicyFile, install);
			flag3 = UpdateBindingRedirectEntries(xmlDocument, install);
			if (flag || flag2 || flag3)
			{
				BackupFile(GetWebConfigPath(vrPath));
				ULS.SendTraceTag(896362345u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Saving web.config Path - {0}", GetWebConfigPath(vrPath));
				SaveWebConfig(vrPath, xmlDocument);
			}
			else
			{
				ULS.SendTraceTag(896362346u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : NO changes to web.config. NOT Saving Path - {0}", GetWebConfigPath(vrPath));
			}
		}
	}

	private bool UpdateTrustLevel(XmlDocument xmlWebConfig, string pathWebConfig, string currentPolicyName, string newPolicyName, string currentCasPolicyFile, string newCasPolicyFile, bool install)
	{
		bool result = false;
		if (install)
		{
			ULS.SendTraceTag(896362347u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Updating Cas Policy in Web.config. CurrentPolicy {0}, New Policy {1}, CurrentPolicyFile {2}, NewPolicyFile {3} ", currentPolicyName, newPolicyName, currentCasPolicyFile, newCasPolicyFile);
			if (newPolicyName.Length == 0 || newCasPolicyFile.Length == 0)
			{
				ULS.SendTraceTag(896362348u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : New policy name or file is empty. Not updating Cas policy");
				return result;
			}
			if (string.Equals(currentPolicyName, newPolicyName) && string.Compare(currentCasPolicyFile, newCasPolicyFile, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				ULS.SendTraceTag(896362349u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : All attributes are the same. Not updating CAS in web.config");
				return result;
			}
			if (currentPolicyName != newPolicyName)
			{
				XmlNode xmlNode = xmlWebConfig.SelectSingleNode("//configuration/system.web/trust");
				if (xmlNode == null)
				{
					ULS.SendTraceTag(896362354u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Trust level node for policy {0} not found. XPath : {1}", currentPolicyName, "//configuration/system.web/trust");
					throw new SPException(SPResource.GetString("CasDeployNoTrustNode", base.Name, pathWebConfig));
				}
				ULS.SendTraceTag(896362351u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Trust node found. XPath : {0}. Current level : {1} Setting level to {2}", "//configuration/system.web/trust", (xmlNode.Attributes["level"] == null) ? "attribute not found" : xmlNode.Attributes["level"].Value, currentPolicyName);
				XmlElement xmlElement = (XmlElement)xmlNode;
				xmlElement.SetAttribute("level", newPolicyName);
				result = true;
			}
			else
			{
				ULS.SendTraceTag(896362355u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Current Policy name {0} is the same as new policy. Not updating trust node.", currentPolicyName);
			}
			string text = "//configuration/system.web/securityPolicy/trustLevel[@name=\"" + newPolicyName + "\"]";
			XmlNode xmlNode2 = xmlWebConfig.SelectSingleNode(text);
			if (xmlNode2 != null)
			{
				XmlElement xmlElement2 = (XmlElement)xmlNode2;
				xmlElement2.SetAttribute("policyFile", newCasPolicyFile);
				ULS.SendTraceTag(896362356u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Setting attribute {0} for trust level node. XPath : {1}. Value - {2}", "policyFile", text, newCasPolicyFile);
			}
			else
			{
				ULS.SendTraceTag(896362357u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CAS Deployment : Trust level node for policy {0} not found. XPath : {1}. Creating new node.", newPolicyName, text);
				XmlNode xmlNode3 = xmlWebConfig.SelectSingleNode("//configuration/system.web/securityPolicy");
				XmlElement xmlElement3 = xmlWebConfig.CreateElement("trustLevel", null);
				xmlElement3.SetAttribute("name", newPolicyName);
				xmlElement3.SetAttribute("policyFile", newCasPolicyFile);
				xmlNode3.AppendChild(xmlElement3);
			}
			result = true;
		}
		return result;
	}

	private XmlDocument LoadWebConfig(string vrPath)
	{
		string webConfigPath = GetWebConfigPath(vrPath);
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(webConfigPath))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument;
		}
		catch (Exception ex)
		{
			bool flag = ex is FileNotFoundException;
			LogError(SPResource.GetString(flag ? "WebConfigNotFound" : "WebConfigInvalid", webConfigPath));
			return null;
		}
	}

	private string GetWebConfigPath(string vrPath)
	{
		return vrPath + "\\web.config";
	}

	private void SaveWebConfig(string vrPath, XmlDocument webConfig)
	{
		string webConfigPath = GetWebConfigPath(vrPath);
		try
		{
			webConfig.Save(webConfigPath);
		}
		catch
		{
			LogError(SPResource.GetString("FailedToSaveWebConfig", webConfigPath));
			throw;
		}
	}

	private void CopyDirectory(string srcDir, string destDir, bool install, bool force)
	{
		string[] fileSystemEntries = Directory.GetFileSystemEntries(srcDir);
		string[] array = fileSystemEntries;
		foreach (string text in array)
		{
			string fileName = Path.GetFileName(text);
			if (Directory.Exists(text))
			{
				CopyDirectory(text, destDir + "\\" + fileName, install, force);
			}
			else
			{
				UpdateFile(srcDir, fileName, destDir, fileName, install, force);
			}
		}
	}

	private static string GetAppResourceDir(SolutionFileType fileType)
	{
		switch (fileType)
		{
		case SolutionFileType.ApplicationResource:
			return "resources";
		case SolutionFileType.ApplicationGlobalResource:
			return "App_GlobalResources";
		default:
			ULS.SendTraceTag(1667839538u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : GetAppResourceDir - Unknown file type {0}", fileType.ToString());
			return string.Empty;
		}
	}

	private void UpdateFiles(string vrPath, bool install, bool force, int compatibilityLevel)
	{
		if (compatibilityLevel == 0)
		{
			compatibilityLevel = base.CompatibilityLevel;
		}
		if (install)
		{
			CreateDirectories(vrPath, compatibilityLevel);
		}
		foreach (SolutionFile solutionPackageFile in base.SolutionPackageFiles)
		{
			SolutionFileType solutionFileTypeForDeployment = GetSolutionFileTypeForDeployment(solutionPackageFile);
			ULS.SendTraceTag(896362362u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : UpdateFiles - Processing file {0} of Type {1} FileDir {2}", solutionPackageFile.FileName, solutionFileTypeForDeployment.ToString(), solutionPackageFile.FileDir);
			string text = CabFileLocation;
			if (solutionPackageFile.FileDir.Length != 0)
			{
				text = text + "\\" + solutionPackageFile.FileDir;
			}
			if (solutionPackageFile.FileName.Length != 0)
			{
				if (!File.Exists(text + "\\" + solutionPackageFile.FileName))
				{
					throw new FileNotFoundException(SPResource.GetString(CultureInfo.InvariantCulture, "FileNotFoundInPackage", solutionPackageFile.FileDir + "\\" + solutionPackageFile.FileName));
				}
			}
			else if (!Directory.Exists(text))
			{
				throw new FileNotFoundException(SPResource.GetString(CultureInfo.InvariantCulture, "FileNotFoundInPackage", solutionPackageFile.FileDir));
			}
			string text2;
			switch (solutionFileTypeForDeployment)
			{
			case SolutionFileType.ApplicationAssembly:
				if (vrPath.Length <= 0)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "SolutionDeploymentNoUrlForVServerAssembly"));
				}
				UpdateFile(text, solutionPackageFile.FileName, vrPath + "\\bin", solutionPackageFile.FileName, install, force);
				break;
			case SolutionFileType.ApplicationResource:
			case SolutionFileType.ApplicationGlobalResource:
				if (vrPath.Length <= 0)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "SolutionDeploymentNoUrlForVServerAssembly"));
				}
				UpdateFile(text, solutionPackageFile.FileName, vrPath + "\\" + GetAppResourceDir(solutionFileTypeForDeployment), solutionPackageFile.FileName, install, force);
				break;
			case SolutionFileType.GlobalAssembly:
				if (!_globalFilesInstalled && (install || ShouldRemoveFile(solutionPackageFile)))
				{
					UpdateGacFile(solutionPackageFile, text, install);
				}
				break;
			case SolutionFileType.ClassResource:
				if (install || ShouldRemoveFile(solutionPackageFile))
				{
					UpdateFile(text, solutionPackageFile.FileName, GetClassResourcesRoot(vrPath, solutionPackageFile.ParentFile), solutionPackageFile.FileName, install, force);
				}
				break;
			case SolutionFileType.FeatureElement:
			case SolutionFileType.FeatureFile:
				if (install || ShouldRemoveFile(solutionPackageFile))
				{
					string targetPath = SPFeatureDefinition.GetFarmFeaturesRoot(compatibilityLevel) + "\\" + solutionPackageFile.FileDir;
					UpdateFile(text, solutionPackageFile.FileName, targetPath, solutionPackageFile.FileName, install, force);
				}
				break;
			case SolutionFileType.SiteDefinitionTemplate:
				if (install)
				{
					string destDir = SPUtility.GetTemplatesSetupPath(compatibilityLevel) + "\\SiteTemplates\\" + solutionPackageFile.FileDir;
					CopyDirectory(text, destDir, install, force);
				}
				break;
			case SolutionFileType.TemplateFile:
				text2 = ((!solutionPackageFile.FileName.StartsWith("admin\\", StringComparison.OrdinalIgnoreCase)) ? SPUtility.GetTemplatesSetupPath(compatibilityLevel) : SPUtility.GetTemplatesSetupPath());
				goto IL_0326;
			case SolutionFileType.RootFile:
				text2 = ((!SPUtility.IsSetupPathVersioned(solutionPackageFile.FileName)) ? SPUtility.GetCurrentGenericSetupPath(string.Empty) : SPUtility.GetVersionedGenericSetupPath(string.Empty, compatibilityLevel));
				goto IL_0326;
			case SolutionFileType.DwpFile:
				{
					if (!install && !ShouldRemoveFile(solutionPackageFile))
					{
						break;
					}
					string extension = Path.GetExtension(solutionPackageFile.FileName);
					if (extension != null && IsDwpExtension(extension))
					{
						if (vrPath.Length <= 0)
						{
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "SolutionDeploymentNoUrlForVServerAssembly"));
						}
						text2 = vrPath + "\\wpcatalog";
						string text3 = GetDwpPrefix(text, solutionPackageFile.FileName) + "_";
						int num = solutionPackageFile.FileName.LastIndexOf('\\');
						if (num >= 0)
						{
							text2 = text2 + "\\" + solutionPackageFile.FileName.Substring(0, num);
							text3 += solutionPackageFile.FileName.Substring(num + 1);
						}
						else
						{
							text3 += solutionPackageFile.FileName;
						}
						UpdateFile(text, solutionPackageFile.FileName, text2, text3, install, force);
					}
					else
					{
						LogWarning(SPResource.GetString(CultureInfo.InvariantCulture, "SkipNonDwpFile", solutionPackageFile.FileName));
					}
					break;
				}
				IL_0326:
				if (install || ShouldRemoveFile(solutionPackageFile))
				{
					UpdateFile(text, solutionPackageFile.FileName, text2, solutionPackageFile.FileName, install, force);
				}
				break;
			}
		}
		if (!install)
		{
			RemoveDirectories(vrPath, compatibilityLevel);
		}
	}

	private bool ShouldRemoveFile(SolutionFile file)
	{
		SolutionFileType solutionFileTypeForDeployment = GetSolutionFileTypeForDeployment(file);
		ULS.SendTraceTag(896362545u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking to remove file {0} of Type {1}", file.FileName, solutionFileTypeForDeployment.ToString());
		if (solutionFileTypeForDeployment == SolutionFileType.ClassResource)
		{
			if (IsLangSpecific(file))
			{
				return _removeLangSpecGlobalFiles;
			}
			ULS.SendTraceTag(896362546u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : ClassResource {0} is not lang specific. Checking the parent assembly file.", file.FileName);
			file = file.ParentFile;
		}
		switch (solutionFileTypeForDeployment)
		{
		case SolutionFileType.GlobalAssembly:
			if (!IsLangSpecific(file) || !_removeLangSpecGlobalFiles)
			{
				if (!IsLangSpecific(file))
				{
					return _removeLangNeutralGlobalFiles;
				}
				return false;
			}
			return true;
		case SolutionFileType.DwpFile:
			if (!IsLangSpecific(file))
			{
				return _removeLangNeutralVserverFiles;
			}
			return true;
		case SolutionFileType.FeatureElement:
		case SolutionFileType.FeatureFile:
		case SolutionFileType.SiteDefinitionTemplate:
		case SolutionFileType.TemplateFile:
		case SolutionFileType.RootFile:
			return _removeLangNeutralGlobalFiles;
		default:
			return true;
		}
	}

	private void UpdateFile(string sourcePath, string sourceFileName, string targetPath, string targetFileName, bool install, bool force)
	{
		ULS.SendTraceTag(896362547u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Entering UpdateFile. sourcePath {0}, sourceFile {1}, targetPath {2}, targetFile {3}, install {4}", sourcePath, sourceFileName, targetPath, targetFileName, install ? 1 : 0);
		string text = Path.Combine(targetPath, targetFileName);
		if (!SPSolutionPackage.PathIsUnderDirectory(targetPath, text))
		{
			if (install)
			{
				LogError(SPResource.GetString("FailedToCopyPackageFile", sourceFileName));
			}
			else
			{
				LogError(SPResource.GetString("FailedToRemovePackageFile", text));
			}
			return;
		}
		if (install)
		{
			string directoryName = Path.GetDirectoryName(text);
			try
			{
				DirectoryCreate(directoryName);
			}
			catch
			{
				LogError(SPResource.GetString("CouldNotCreateDir", directoryName));
				throw;
			}
			string source = sourcePath + "\\" + sourceFileName;
			if (ShouldUpdateFile(source, text, force))
			{
				DoPageFixup(sourcePath, sourceFileName);
				try
				{
					FileCopy(source, text, overwrite: true);
					return;
				}
				catch
				{
					LogError(SPResource.GetString("FailedToCopyPackageFile", sourceFileName));
					throw;
				}
			}
			ULS.SendTraceTag(896362549u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : ShouldUpdateFile returned FALSE. Source - {0}. Target - {1}", sourceFileName, text);
			return;
		}
		try
		{
			FileDelete(text);
		}
		catch
		{
			LogError(SPResource.GetString("FailedToRemovePackageFile", text));
			throw;
		}
	}

	private void DoPageFixup(string sourcePath, string sourceFileName)
	{
		if (base.SharePointProductVersion == null || base.SharePointProductVersion.Major == 12)
		{
			EnsureScriptManager(sourcePath, sourceFileName);
		}
	}

	private void EnsureScriptManager(string sourcePath, string sourceFileName)
	{
		Stream stream = null;
		CompatibilityParser compatibilityParser = null;
		try
		{
			ULS.SendTraceTag(1718444595u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : executing compatibility parser on {0}\\{1}.", sourcePath, sourceFileName);
			if (sourceFileName.EndsWith(".master", StringComparison.OrdinalIgnoreCase))
			{
				FileInfo fileInfo = new FileInfo(Path.Combine(sourcePath, sourceFileName));
				stream = fileInfo.OpenRead();
				StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
				string text = streamReader.ReadToEnd();
				stream.Close();
				ULS.SendTraceTag(1718444596u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx, "Original content : {0}", text);
				compatibilityParser = new MasterPageCompatibilityParser("71e9bce111e9429c", ghostedPage: true, text);
				if (compatibilityParser.RenderForCompat(out var updatedContent, out var _, out var _, showServerSideMarkup: false, showDiff: false))
				{
					ULS.SendTraceTag(1718444597u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx, "Upgraded content : {0}", updatedContent);
					byte[] bytes = Encoding.UTF8.GetBytes(updatedContent);
					stream = fileInfo.OpenWrite();
					stream.Write(bytes, 0, bytes.Length);
				}
			}
		}
		finally
		{
			stream?.Close();
		}
	}

	private void DirectoryDelete(string dirPath, bool recursive)
	{
		ULS.SendTraceTag(896362550u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deleting directory {0}. Delete {1}", dirPath, recursive ? "always." : "if not empty.");
		if (!Directory.Exists(dirPath))
		{
			return;
		}
		string[] directories = Directory.GetDirectories(dirPath);
		if (!recursive && directories.Length != 0)
		{
			string[] array = directories;
			foreach (string dirPath2 in array)
			{
				DirectoryDelete(dirPath2, recursive);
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
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
		}
		Directory.Delete(dirPath, recursive);
	}

	private void DirectoryCreate(string dirPath)
	{
		ULS.SendTraceTag(896362551u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Creating directory {0}", dirPath);
		if (Directory.Exists(dirPath))
		{
			return;
		}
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
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
		}
		Directory.CreateDirectory(dirPath);
	}

	protected void FileCopy(string source, string target, bool overwrite)
	{
		ULS.SendTraceTag(896362552u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Copying file {0} to {1}. Overwrite is {2}", source, target, overwrite ? "true" : "false");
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
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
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

	private void FileDelete(string filepath)
	{
		ULS.SendTraceTag(896362553u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deleting file {0}", filepath);
		if (!File.Exists(filepath))
		{
			return;
		}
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
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
		}
		File.Delete(filepath);
	}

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
			return ShouldUpdateVersionedFile(versionInfo, versionInfo2);
		}
		return ShouldUpdateNonVersionedFile(target);
	}

	private bool ShouldUpdateVersionedFile(FileVersionInfo sourceVer, FileVersionInfo targetVer)
	{
		ulong num = (ulong)(((long)sourceVer.FileMajorPart << 48) | ((long)sourceVer.FileMinorPart << 32) | (uint)(sourceVer.FileBuildPart << 16) | (uint)sourceVer.FilePrivatePart);
		ulong num2 = (ulong)(((long)targetVer.FileMajorPart << 48) | ((long)targetVer.FileMinorPart << 32) | (uint)(targetVer.FileBuildPart << 16) | (uint)targetVer.FilePrivatePart);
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
		if (fileInfo.CreationTime >= fileInfo2.CreationTime)
		{
			return true;
		}
		return false;
	}

	private bool ShouldUpdateNonVersionedFile(string target)
	{
		FileInfo fileInfo = new FileInfo(target);
		return fileInfo.LastWriteTime == fileInfo.CreationTime;
	}

	private void UpdateGacFile(SolutionFile file, string sourcePath, bool install)
	{
		int num;
		if (install)
		{
			ULS.SendTraceTag(896362595u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Installing to GAC - {0}", file.FileName);
			string text = sourcePath + "\\" + file.FileName;
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				try
				{
					num = administrationOperation.DoGacInstall(text, install);
				}
				catch (RemotingException)
				{
					throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
				}
			}
			else
			{
				num = FusionInstall.AddAssemblyToCache(text);
			}
			if (num != 0)
			{
				if (!GACAlreadyContainsNewBuild(text))
				{
					throw new SPException(SPResource.GetString("CannotAddToGac", file.FileName));
				}
				ULS.SendTraceTag(3409499u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Finding a new version in GAC. Ignore the current one - {0}", text);
			}
			return;
		}
		string text2 = file.AssemblyName.FullName;
		string processorArchitecture = GetProcessorArchitecture(file.AssemblyName);
		if (processorArchitecture.Length > 0)
		{
			text2 = text2 + ", ProcessorArchitecture=" + processorArchitecture;
		}
		ULS.SendTraceTag(896362596u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Uninstalling from GAC - {0}", text2);
		if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			try
			{
				num = administrationOperation.DoGacInstall(text2, install);
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
		}
		else
		{
			num = FusionInstall.RemoveAssemblyFromCache(text2);
		}
		if (num != 0 && num != 1)
		{
			LogError(SPResource.GetString("CannotRemoveFromGac", file.FileName));
		}
	}

	private static bool GACAlreadyContainsNewBuild(string file)
	{
		bool result = false;
		try
		{
			AssemblyName assemblyName = AssemblyName.GetAssemblyName(file);
			Assembly assembly = Assembly.Load(assemblyName.FullName);
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(file);
			Uri uri = new Uri(assembly.CodeBase);
			FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo(uri.LocalPath);
			result = versionInfo.FileBuildPart <= versionInfo2.FileBuildPart;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3409500u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Warning - {0} Exception : {1}", "The check for file in GAC failed", ex.Message);
		}
		return result;
	}

	private string GetProcessorArchitecture(AssemblyName assemblyName)
	{
		return assemblyName.ProcessorArchitecture switch
		{
			ProcessorArchitecture.Amd64 => "Amd64", 
			ProcessorArchitecture.IA64 => "IA64", 
			ProcessorArchitecture.MSIL => "MSIL", 
			ProcessorArchitecture.None => string.Empty, 
			ProcessorArchitecture.X86 => "x86", 
			_ => string.Empty, 
		};
	}

	private void RemoveDirectory(string pathEnsureUnder, string targetDir, bool recursive)
	{
		if (pathEnsureUnder.Length > 0 && !SPSolutionPackage.PathIsUnderDirectory(pathEnsureUnder, targetDir))
		{
			LogWarning(SPResource.GetString("CouldNotRemoveDir", targetDir));
			ULS.SendTraceTag(896362597u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Could not remove dir. Target dir {0} not under {1}", targetDir, pathEnsureUnder);
			return;
		}
		try
		{
			DirectoryDelete(targetDir, recursive);
		}
		catch (Exception ex)
		{
			string text = SPResource.GetString("CouldNotRemoveDir", targetDir);
			LogWarning(text);
			ULS.SendTraceTag(896362599u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Warning - {0} Exception : {1}", text, ex.Message);
		}
	}

	private void CreateDirectories(string vrPath, int compatibilityLevel)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		foreach (SolutionFile solutionPackageFile in base.SolutionPackageFiles)
		{
			SolutionFileType solutionFileTypeForDeployment = GetSolutionFileTypeForDeployment(solutionPackageFile);
			string text = null;
			try
			{
				switch (solutionFileTypeForDeployment)
				{
				case SolutionFileType.ApplicationAssembly:
					if (!flag)
					{
						if (vrPath.Length <= 0)
						{
							throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
						}
						text = vrPath + "\\bin";
						DirectoryCreate(text);
						flag = true;
					}
					break;
				case SolutionFileType.ApplicationResource:
					if (!flag2)
					{
						if (vrPath.Length <= 0)
						{
							throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
						}
						text = vrPath + "\\resources";
						DirectoryCreate(text);
						flag2 = true;
					}
					break;
				case SolutionFileType.ApplicationGlobalResource:
					if (!flag4)
					{
						if (vrPath.Length <= 0)
						{
							throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
						}
						text = vrPath + "\\App_GlobalResources";
						DirectoryCreate(text);
						flag4 = true;
					}
					break;
				case SolutionFileType.ClassResource:
					text = GetClassResourcesRoot(vrPath, solutionPackageFile.ParentFile);
					DirectoryCreate(text);
					break;
				case SolutionFileType.DwpFile:
					if (!flag3)
					{
						if (vrPath.Length <= 0)
						{
							throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
						}
						text = vrPath + "\\wpcatalog";
						DirectoryCreate(text);
						flag3 = true;
					}
					break;
				case SolutionFileType.FeatureElement:
				case SolutionFileType.FeatureFile:
				{
					string farmFeaturesRoot = SPFeatureDefinition.GetFarmFeaturesRoot(compatibilityLevel);
					text = farmFeaturesRoot + "\\" + solutionPackageFile.FileDir;
					if (!SPSolutionPackage.PathIsUnderDirectory(farmFeaturesRoot, text))
					{
						throw new SPException(SPResource.GetString("FeatureElementNotUnderFeaturesPath"));
					}
					DirectoryCreate(text);
					break;
				}
				case SolutionFileType.SiteDefinitionTemplate:
				{
					string text2 = SPUtility.GetTemplatesSetupPath(compatibilityLevel) + "\\SiteTemplates";
					text = text2 + "\\" + solutionPackageFile.FileDir;
					if (!SPSolutionPackage.PathIsUnderDirectory(text2, text))
					{
						throw new SPException(SPResource.GetString("FeatureElementNotUnderTemplatesPath"));
					}
					DirectoryCreate(text);
					break;
				}
				case SolutionFileType.TemplateFile:
				case SolutionFileType.RootFile:
					break;
				}
			}
			catch
			{
				if (text != null)
				{
					LogError(SPResource.GetString("CouldNotCreateDir", text));
				}
				throw;
			}
		}
	}

	private void RemoveDirectories(string vrPath, int compatibilityLevel)
	{
		foreach (SolutionFile solutionPackageFile in base.SolutionPackageFiles)
		{
			SolutionFileType solutionFileTypeForDeployment = GetSolutionFileTypeForDeployment(solutionPackageFile);
			if (!ShouldRemoveFile(solutionPackageFile))
			{
				continue;
			}
			switch (solutionFileTypeForDeployment)
			{
			case SolutionFileType.ApplicationAssembly:
			{
				if (vrPath.Length <= 0)
				{
					throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
				}
				string targetDir4 = vrPath + "\\bin";
				RemoveDirectory(vrPath, targetDir4, recursive: false);
				break;
			}
			case SolutionFileType.ApplicationResource:
			case SolutionFileType.ApplicationGlobalResource:
			{
				if (vrPath.Length <= 0)
				{
					throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
				}
				string targetDir = vrPath + "\\" + GetAppResourceDir(solutionFileTypeForDeployment);
				RemoveDirectory(vrPath, targetDir, recursive: false);
				break;
			}
			case SolutionFileType.ClassResource:
			{
				string text3 = null;
				text3 = GetClassResourcesRoot(vrPath, solutionPackageFile.ParentFile);
				if (solutionPackageFile.FileName.IndexOf('\\') >= 0)
				{
					string directoryName2 = Path.GetDirectoryName(text3 + "\\" + solutionPackageFile.FileName);
					RemoveDirectory(text3, directoryName2, recursive: false);
				}
				RemoveDirectory(string.Empty, text3, recursive: false);
				if (GetSolutionFileTypeForDeployment(solutionPackageFile.ParentFile) == SolutionFileType.GlobalAssembly)
				{
					text3 = Directory.GetParent(text3).ToString();
					RemoveDirectory(string.Empty, text3, recursive: false);
				}
				break;
			}
			case SolutionFileType.DwpFile:
			{
				if (vrPath.Length <= 0)
				{
					throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
				}
				string targetDir2 = vrPath + "\\wpcatalog";
				RemoveDirectory(vrPath, targetDir2, recursive: false);
				break;
			}
			case SolutionFileType.FeatureElement:
			case SolutionFileType.FeatureFile:
			case SolutionFileType.SiteDefinitionTemplate:
			{
				string text2 = ((solutionFileTypeForDeployment != SolutionFileType.FeatureElement && solutionFileTypeForDeployment != SolutionFileType.FeatureFile) ? (SPUtility.GetTemplatesSetupPath(compatibilityLevel) + "\\SiteTemplates") : SPFeatureDefinition.GetFarmFeaturesRoot(compatibilityLevel));
				string targetDir3 = text2 + "\\" + solutionPackageFile.FileDir;
				bool recursive = solutionFileTypeForDeployment == SolutionFileType.SiteDefinitionTemplate;
				RemoveDirectory(text2, targetDir3, recursive);
				break;
			}
			case SolutionFileType.TemplateFile:
			case SolutionFileType.RootFile:
			{
				string text;
				if (solutionFileTypeForDeployment == SolutionFileType.TemplateFile)
				{
					text = ((solutionPackageFile.FileDir == null || !solutionPackageFile.FileDir.StartsWith("admin\\", StringComparison.OrdinalIgnoreCase)) ? SPUtility.GetTemplatesSetupPath(compatibilityLevel) : SPUtility.GetTemplatesSetupPath());
				}
				else
				{
					string fileDir = solutionPackageFile.FileDir;
					text = ((string.IsNullOrEmpty(fileDir) || !SPUtility.IsSetupPathVersioned(fileDir)) ? SPUtility.GetCurrentGenericSetupPath(string.Empty) : SPUtility.GetVersionedGenericSetupPath(string.Empty, compatibilityLevel));
				}
				if (solutionPackageFile.FileName.IndexOf('\\') >= 0)
				{
					string directoryName = Path.GetDirectoryName(Path.Combine(text, solutionPackageFile.FileName));
					RemoveDirectory(text, directoryName, recursive: false);
				}
				break;
			}
			}
		}
	}

	private bool IsLangSpecific(SolutionFile file)
	{
		if (GetSolutionFileTypeForDeployment(file) == SolutionFileType.GlobalAssembly)
		{
			return file.AssemblyName.CultureInfo.LCID != CultureInfo.InvariantCulture.LCID;
		}
		int num = file.FileName.IndexOf('\\');
		if (num <= 0)
		{
			return false;
		}
		string name = file.FileName.Substring(0, num);
		try
		{
			new CultureInfo(name);
			return true;
		}
		catch
		{
			return false;
		}
	}

	protected override void LogError(string error)
	{
		_errorsOccurred = true;
		if (ErrorMessage.Length != 0)
		{
			ErrorMessage += Environment.NewLine;
		}
		ErrorMessage += error;
		if (_logWriter != null)
		{
			_logWriter.WriteLine(error);
		}
		ULS.SendTraceTag(896362602u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error occurred for solution {0} - {1}", base.Name, error);
	}

	private void LogWarning(string warning)
	{
		_warningsOccurred = true;
		if (WarningMessage.Length != 0)
		{
			WarningMessage += Environment.NewLine;
		}
		WarningMessage += warning;
		if (_logWriter != null)
		{
			_logWriter.WriteLine(warning);
		}
		ULS.SendTraceTag(896362603u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings occurred for solution {0} - {1}", base.Name, warning);
	}

	private string GetClassResourcesRoot(string vrPath, SolutionFile file)
	{
		if (GetSolutionFileTypeForDeployment(file) == SolutionFileType.GlobalAssembly)
		{
			return SPUtility.GetGenericSetupPathBase() + "\\wpresources\\" + GetClassResourceSubDir(file);
		}
		if (vrPath.Length <= 0)
		{
			throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
		}
		return vrPath + "\\wpresources\\" + GetClassResourceSubDir(file);
	}

	private string GetClassResourceSubDir(SolutionFile file)
	{
		SolutionFileType solutionFileTypeForDeployment = GetSolutionFileTypeForDeployment(file);
		return WebPart.GetClassResourceSubDir(file.AssemblyName, solutionFileTypeForDeployment == SolutionFileType.GlobalAssembly, localPath: true);
	}

	private SolutionFileType GetSolutionFileTypeForDeployment(SolutionFile file)
	{
		if (file.FileType == SolutionFileType.GlobalAssembly && !GlobalInstall)
		{
			return SolutionFileType.ApplicationAssembly;
		}
		return file.FileType;
	}
}
