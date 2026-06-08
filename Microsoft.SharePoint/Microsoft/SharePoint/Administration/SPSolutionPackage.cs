using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008AD RID: 2221
	internal abstract class SPSolutionPackage
	{
		// Token: 0x170019A8 RID: 6568
		// (get) Token: 0x06005BAF RID: 23471
		internal abstract string DefaultFeatureAndElementsManifestXsd { get; }

		// Token: 0x170019A9 RID: 6569
		// (get) Token: 0x06005BB0 RID: 23472 RVA: 0x002BBD42 File Offset: 0x002B9F42
		protected string SiteDefinitionDir
		{
			get
			{
				return SPUtility.GetTemplatesSetupPath() + "\\SiteTemplates";
			}
		}

		// Token: 0x170019AA RID: 6570
		// (get) Token: 0x06005BB1 RID: 23473 RVA: 0x002BBD53 File Offset: 0x002B9F53
		protected Version SharePointProductVersion
		{
			get
			{
				return this._SharePointProductVersion;
			}
		}

		// Token: 0x170019AB RID: 6571
		// (get) Token: 0x06005BB2 RID: 23474 RVA: 0x002BBD5B File Offset: 0x002B9F5B
		internal int CompatibilityLevel
		{
			get
			{
				if (null == this.SharePointProductVersion)
				{
					return 14;
				}
				if (this.SharePointProductVersion.Major > 14)
				{
					return 15;
				}
				return 14;
			}
		}

		// Token: 0x170019AC RID: 6572
		// (get) Token: 0x06005BB3 RID: 23475 RVA: 0x002BBD82 File Offset: 0x002B9F82
		protected SPSolutionPackage.SolutionType PackageSolutionType
		{
			get
			{
				return this._solutionType;
			}
		}

		// Token: 0x170019AD RID: 6573
		// (get) Token: 0x06005BB4 RID: 23476 RVA: 0x002BBD8A File Offset: 0x002B9F8A
		internal List<SPSolutionPackage.SolutionFile> SolutionPackageFiles
		{
			get
			{
				return this._solutionPackageFiles;
			}
		}

		// Token: 0x170019AE RID: 6574
		// (get) Token: 0x06005BB5 RID: 23477 RVA: 0x002BBD92 File Offset: 0x002B9F92
		internal List<SPSolutionPackage.SolutionDependencies> WspSolutionDependencies
		{
			get
			{
				return this.solutionDependencies;
			}
		}

		// Token: 0x170019AF RID: 6575
		// (get) Token: 0x06005BB6 RID: 23478 RVA: 0x002BBD9A File Offset: 0x002B9F9A
		protected List<SPSolutionPackage.WspSolutionFeature> WspFeatures
		{
			get
			{
				return this._wspFeatures;
			}
		}

		// Token: 0x170019B0 RID: 6576
		// (get) Token: 0x06005BB7 RID: 23479 RVA: 0x002BBDA2 File Offset: 0x002B9FA2
		protected List<SPSolutionPackage.CasPolicy> WspCasPolicies
		{
			get
			{
				return this._wspCasPolicies;
			}
		}

		// Token: 0x170019B1 RID: 6577
		// (get) Token: 0x06005BB8 RID: 23480 RVA: 0x002BBDAA File Offset: 0x002B9FAA
		protected string CalloutAssemblyString
		{
			get
			{
				return this._calloutAssemblyString;
			}
		}

		// Token: 0x170019B2 RID: 6578
		// (get) Token: 0x06005BB9 RID: 23481 RVA: 0x002BBDB2 File Offset: 0x002B9FB2
		protected string CalloutTypeName
		{
			get
			{
				return this._calloutTypeName;
			}
		}

		// Token: 0x170019B3 RID: 6579
		// (get) Token: 0x06005BBA RID: 23482 RVA: 0x002BBDBA File Offset: 0x002B9FBA
		protected bool HasCallout
		{
			get
			{
				return this._hasCallout;
			}
		}

		// Token: 0x170019B4 RID: 6580
		// (get) Token: 0x06005BBB RID: 23483 RVA: 0x002BBDC2 File Offset: 0x002B9FC2
		protected XmlNamespaceManager NamespaceManager
		{
			get
			{
				if (this._nsMgr == null)
				{
					this.InitNamespaceMgr();
				}
				return this._nsMgr;
			}
		}

		// Token: 0x170019B5 RID: 6581
		// (get) Token: 0x06005BBC RID: 23484 RVA: 0x002BBDD8 File Offset: 0x002B9FD8
		public bool ContainsTemplateFiles
		{
			get
			{
				return this._bTemplateFiles;
			}
		}

		// Token: 0x170019B6 RID: 6582
		// (get) Token: 0x06005BBD RID: 23485 RVA: 0x002BBDE0 File Offset: 0x002B9FE0
		public bool ContainsGlobalAssembly
		{
			get
			{
				return this._bGlobalAssembly;
			}
		}

		// Token: 0x170019B7 RID: 6583
		// (get) Token: 0x06005BBE RID: 23486 RVA: 0x002BBDE8 File Offset: 0x002B9FE8
		public bool ContainsBinAssembly
		{
			get
			{
				return this._bBinAssembly;
			}
		}

		// Token: 0x170019B8 RID: 6584
		// (get) Token: 0x06005BBF RID: 23487 RVA: 0x002BBDF0 File Offset: 0x002B9FF0
		internal bool ContainsAssemblies
		{
			get
			{
				return this._bContainsAssemblies;
			}
		}

		// Token: 0x170019B9 RID: 6585
		// (get) Token: 0x06005BC0 RID: 23488 RVA: 0x002BBDF8 File Offset: 0x002B9FF8
		public bool ContainsWebApplicationResource
		{
			get
			{
				return this._bWebAppResource;
			}
		}

		// Token: 0x170019BA RID: 6586
		// (get) Token: 0x06005BC1 RID: 23489 RVA: 0x002BBE00 File Offset: 0x002BA000
		public bool ContainsWebConfigEntities
		{
			get
			{
				return this._bWebConfigEntities;
			}
		}

		// Token: 0x170019BB RID: 6587
		// (get) Token: 0x06005BC2 RID: 23490 RVA: 0x002BBE08 File Offset: 0x002BA008
		public bool ContainsCasPolicy
		{
			get
			{
				return this._bCasPolicies;
			}
		}

		// Token: 0x170019BC RID: 6588
		// (get) Token: 0x06005BC3 RID: 23491 RVA: 0x002BBE10 File Offset: 0x002BA010
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170019BD RID: 6589
		// (get) Token: 0x06005BC4 RID: 23492 RVA: 0x002BBE18 File Offset: 0x002BA018
		public SPServerRole DeploymentServerType
		{
			get
			{
				return this._DeployedServerType;
			}
		}

		// Token: 0x170019BE RID: 6590
		// (get) Token: 0x06005BC5 RID: 23493 RVA: 0x002BBE20 File Offset: 0x002BA020
		public bool ResetWebServer
		{
			get
			{
				return this._bResetWebServer;
			}
		}

		// Token: 0x170019BF RID: 6591
		// (get) Token: 0x06005BC6 RID: 23494 RVA: 0x002BBE28 File Offset: 0x002BA028
		internal SPSolutionPackage.SPResetOnUpgrade ResetModeOnUpgrade
		{
			get
			{
				return this._ResetModeOnUpgrade;
			}
		}

		// Token: 0x170019C0 RID: 6592
		// (get) Token: 0x06005BC7 RID: 23495 RVA: 0x002BBE30 File Offset: 0x002BA030
		public bool WebPartPackage
		{
			get
			{
				return this.PackageSolutionType == SPSolutionPackage.SolutionType.WebPartPackage;
			}
		}

		// Token: 0x06005BC8 RID: 23496 RVA: 0x002BBE3C File Offset: 0x002BA03C
		protected SPSolutionPackage(string name)
		{
			this._name = name;
		}

		// Token: 0x06005BC9 RID: 23497 RVA: 0x002BBEAD File Offset: 0x002BA0AD
		internal void Load()
		{
			this.LoadManifest();
			this.InitNamespaceMgr();
			this.InitSolutionPackageFiles();
			if (this.DeploymentServerType == SPServerRole.Application && this.ContainsWebApplicationResource)
			{
				throw new SPException(SPResource.GetString("SolutionAppServerWebAppResource", new object[0]));
			}
		}

		// Token: 0x06005BCA RID: 23498
		protected abstract bool FileExists(string solutionRelativePath);

		// Token: 0x06005BCB RID: 23499
		protected abstract bool DirectoryExists(string solutionRelativePath);

		// Token: 0x06005BCC RID: 23500
		protected abstract XmlDocument LoadFileAsXmlDocument(string solutionRelativePath);

		// Token: 0x06005BCD RID: 23501
		protected abstract XmlTextReader LoadFileAsXmlTextReader(string solutionRelativePath);

		// Token: 0x06005BCE RID: 23502
		protected abstract Stream LoadFileAsStream(string solutionRelativePath);

		// Token: 0x06005BCF RID: 23503
		protected abstract AssemblyName GetAssemblyName(string solutionRelativePath);

		// Token: 0x06005BD0 RID: 23504
		protected abstract bool ShouldRemoveFileWebConfigEntries(SPSolutionPackage.SolutionFile file);

		// Token: 0x06005BD1 RID: 23505
		protected abstract void LogError(string error);

		// Token: 0x06005BD2 RID: 23506
		protected abstract void ValidateSolutionManifest();

		// Token: 0x170019C1 RID: 6593
		// (get) Token: 0x06005BD3 RID: 23507 RVA: 0x002BBEE8 File Offset: 0x002BA0E8
		internal virtual string SolutionHash
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06005BD4 RID: 23508 RVA: 0x002BBEEC File Offset: 0x002BA0EC
		private void LoadManifest()
		{
			try
			{
				this._xdManifest = this.LoadFileAsXmlDocument("manifest.xml");
			}
			catch (Exception ex)
			{
				if (ex is FileNotFoundException)
				{
					throw new SPException(SPResource.GetString("ManifestFileNotFound", new object[] { this.Name }));
				}
				throw new SPException(SPResource.GetString("BadManifestFile", new object[] { this.Name }));
			}
		}

		// Token: 0x06005BD5 RID: 23509 RVA: 0x002BBF68 File Offset: 0x002BA168
		private void AddSafeControlEntries(XmlNode parentNode, SPSolutionPackage.SolutionFile solutionFile)
		{
			string text = ((this.PackageSolutionType == SPSolutionPackage.SolutionType.WebPartPackage) ? "wpm:SafeControls/wpm:SafeControl" : "sln:SafeControls/sln:SafeControl");
			XmlNodeList xmlNodeList = parentNode.SelectNodes(text, this._nsMgr);
			if (xmlNodeList != null && 0 < xmlNodeList.Count)
			{
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					AssemblyName assemblyName = new AssemblyName(solutionFile.AssemblyName.FullName);
					string text2 = SPUtility.XmlGetAttrVal(xmlNode, "Assembly");
					if (!string.IsNullOrEmpty(text2))
					{
						AssemblyName assemblyName2 = null;
						try
						{
							assemblyName2 = new AssemblyName(text2);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1668231290U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error parsing manifest.xml SafeControl entry's Assembly attribute in solution {0}. SafeControlEntry: {1}. Exception: {2}", new object[]
							{
								this.Name,
								xmlNode.OuterXml,
								ex.ToString()
							});
							if (!(ex is ArgumentException) && !(ex is FileLoadException))
							{
								throw;
							}
						}
						if (assemblyName2 != null)
						{
							if (null != assemblyName2.Version)
							{
								assemblyName.Version = assemblyName2.Version;
							}
							if (string.Compare(assemblyName2.Name, assemblyName.Name, StringComparison.OrdinalIgnoreCase) != 0 || (solutionFile.HasStrongName && string.Compare(assemblyName2.ToString(), assemblyName.ToString(), StringComparison.OrdinalIgnoreCase) != 0))
							{
								ULS.SendTraceTag(1668231472U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error parsing manifest.xml SafeControl entry's Assembly attribute in solution {0}. The Assembly name doesn't match the the parent Assembly tag. SafeControlEntry: {1}.", new object[] { this.Name, xmlNode.OuterXml });
								assemblyName = new AssemblyName(solutionFile.AssemblyName.FullName);
							}
						}
					}
					SPSolutionPackage.SafeControlEntry safeControlEntry;
					safeControlEntry.AssemblyFullName = assemblyName.ToString();
					safeControlEntry.ControlNamespace = xmlNode.Attributes["Namespace"].Value;
					safeControlEntry.TypeName = xmlNode.Attributes["TypeName"].Value;
					safeControlEntry.Safe = this.GetValueForSafeControlBoolAttribute("Safe", xmlNode, new bool?(true), new bool?(true)).Value;
					safeControlEntry.SafeForAppWeb = this.GetValueForSafeControlBoolAttribute("SafeForAppWeb", xmlNode, null, null);
					safeControlEntry.SafeAgainstScript = this.GetValueForSafeControlBoolAttribute("SafeAgainstScript", xmlNode, null, null);
					if (solutionFile.SafeControlEntries == null)
					{
						solutionFile.SafeControlEntries = new List<SPSolutionPackage.SafeControlEntry>();
					}
					solutionFile.SafeControlEntries.Add(safeControlEntry);
					this._bWebConfigEntities = true;
					this._bWebAppResource = true;
				}
			}
		}

		// Token: 0x06005BD6 RID: 23510 RVA: 0x002BC234 File Offset: 0x002BA434
		private bool? GetValueForSafeControlBoolAttribute(string attribName, XmlNode node, bool? defaultValue, bool? defaultOnError)
		{
			bool? flag = defaultValue;
			XmlAttribute xmlAttribute = node.Attributes[attribName];
			if (xmlAttribute != null)
			{
				bool flag2;
				if (!bool.TryParse(xmlAttribute.Value, out flag2))
				{
					ULS.SendTraceTag(1410951U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error parsing manifest.xml SafeControl entry's " + attribName + " attribute in solution {0}. SafeControlEntry: {1}.", new object[] { this.Name, node.OuterXml });
					flag = defaultOnError;
				}
				else
				{
					flag = new bool?(flag2);
				}
			}
			return flag;
		}

		// Token: 0x06005BD7 RID: 23511 RVA: 0x002BC2AC File Offset: 0x002BA4AC
		private void AddBindingRedirectEntries(XmlNode parentNode, SPSolutionPackage.SolutionFile solutionFile)
		{
			if (SPSolutionPackage.SolutionType.WspSolution != this.PackageSolutionType)
			{
				return;
			}
			XmlNodeList xmlNodeList = parentNode.SelectNodes("sln:BindingRedirects/sln:BindingRedirect", this._nsMgr);
			if (xmlNodeList != null && 0 < xmlNodeList.Count)
			{
				if (!solutionFile.HasStrongName)
				{
					return;
				}
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (solutionFile.BindingRedirectOldVersions == null)
					{
						solutionFile.BindingRedirectOldVersions = new List<string>();
					}
					solutionFile.BindingRedirectOldVersions.Add(xmlNode.Attributes["OldVersion"].Value);
					this._bWebConfigEntities = true;
					this._bWebAppResource = true;
				}
			}
		}

		// Token: 0x06005BD8 RID: 23512 RVA: 0x002BC370 File Offset: 0x002BA570
		private void AddClassResources(XmlNode parentNode, SPSolutionPackage.SolutionFile parentFile, string strFileDirRelativeToCabFile)
		{
			string text = ((this.PackageSolutionType == SPSolutionPackage.SolutionType.WebPartPackage) ? "wpm:ClassResources/wpm:ClassResource" : "sln:ClassResources/sln:ClassResource");
			string text2 = ((this.PackageSolutionType == SPSolutionPackage.SolutionType.WebPartPackage) ? "FileName" : "Location");
			XmlNodeList xmlNodeList = parentNode.SelectNodes(text, this._nsMgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text3 = SPUtility.XmlGetAttrVal(xmlNode, text2);
				if (string.IsNullOrEmpty(text3))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { text2, xmlNode.Name, "manifest.xml" }));
				}
				SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(text3, strFileDirRelativeToCabFile, this, SPSolutionPackage.SolutionFileType.ClassResource);
				solutionFile.ParentFile = parentFile;
				this._solutionPackageFiles.Add(solutionFile);
			}
		}

		// Token: 0x06005BD9 RID: 23513 RVA: 0x002BC464 File Offset: 0x002BA664
		private void AddDwpFiles(XmlNode root, string strFileDirRelativeToCabFile)
		{
			string text = ((this.PackageSolutionType == SPSolutionPackage.SolutionType.WebPartPackage) ? "wpm:DwpFiles/wpm:DwpFile" : "sln:DwpFiles/sln:DwpFile");
			string text2 = ((this.PackageSolutionType == SPSolutionPackage.SolutionType.WebPartPackage) ? "FileName" : "Location");
			XmlNodeList xmlNodeList = root.SelectNodes(text, this._nsMgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text3 = SPUtility.XmlGetAttrVal(xmlNode, text2);
				if (string.IsNullOrEmpty(text3))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { text2, xmlNode.Name, "manifest.xml" }));
				}
				this.ValidateDwpXmlFile(text3);
				SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(text3, strFileDirRelativeToCabFile, this, SPSolutionPackage.SolutionFileType.DwpFile);
				this._solutionPackageFiles.Add(solutionFile);
				this._bWebAppResource = true;
			}
		}

		// Token: 0x06005BDA RID: 23514 RVA: 0x002BC560 File Offset: 0x002BA760
		private void ValidateDwpXmlFile(string filename)
		{
			if (!this.FileExists(filename))
			{
				throw new SPException(SPResource.GetString("FileNotFoundInPackage", new object[] { filename }));
			}
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				xmlDocument = this.LoadFileAsXmlDocument(filename);
			}
			catch (XmlException ex)
			{
				throw new SPException(SPResource.GetString("XmlExceptionLoadingXMLFile", new object[] { filename }) + ": " + ex.Message);
			}
			XmlNode documentElement = xmlDocument.DocumentElement;
			if (documentElement.Name.Equals("WebPart"))
			{
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v2");
				if (xmlDocument.SelectSingleNode("wp:WebPart/wp:Assembly", xmlNamespaceManager) == null)
				{
					throw new SPException(SPResource.GetString("UseDwpNamespace", new object[] { "WebPart/Assembly", filename, "http://schemas.microsoft.com/WebPart/v2" }));
				}
			}
			else
			{
				if (!documentElement.Name.Equals("webParts"))
				{
					throw new SPException(SPResource.GetString("DwpFileRootTagMismatch", new object[] { "WebPart", "webParts", filename, documentElement.Name }));
				}
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v3");
				XmlNodeList xmlNodeList = documentElement.SelectNodes("wp:webPart", xmlNamespaceManager);
				if (xmlNodeList.Count == 0)
				{
					throw new SPException(SPResource.GetString("UseDwpNamespace", new object[] { "webParts/webPart", filename, "http://schemas.microsoft.com/WebPart/v3" }));
				}
			}
		}

		// Token: 0x06005BDB RID: 23515 RVA: 0x002BC714 File Offset: 0x002BA914
		public void AddTemplateFiles(XmlNode root, string strFileDirRelativeToCabFile)
		{
			XmlNodeList xmlNodeList = root.SelectNodes("sln:TemplateFiles/sln:TemplateFile", this._nsMgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { "Location", xmlNode.Name, "manifest.xml" }));
				}
				SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(text, strFileDirRelativeToCabFile, this, SPSolutionPackage.SolutionFileType.TemplateFile);
				this._solutionPackageFiles.Add(solutionFile);
				this._bTemplateFiles = true;
			}
		}

		// Token: 0x06005BDC RID: 23516 RVA: 0x002BC7E4 File Offset: 0x002BA9E4
		public void AddRootFiles(XmlNode root, string strFileDirRelativeToCabFile)
		{
			XmlNodeList xmlNodeList = root.SelectNodes("sln:RootFiles/sln:RootFile", this._nsMgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { "Location", xmlNode.Name, "manifest.xml" }));
				}
				SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(text, strFileDirRelativeToCabFile, this, SPSolutionPackage.SolutionFileType.RootFile);
				this._solutionPackageFiles.Add(solutionFile);
				this._bTemplateFiles = true;
			}
		}

		// Token: 0x06005BDD RID: 23517 RVA: 0x002BC8B4 File Offset: 0x002BAAB4
		private void AddCasPolicySettings(XmlNode xnParent)
		{
			XmlNodeList xmlNodeList = xnParent.SelectNodes("sln:CodeAccessSecurity/sln:PolicyItem", this._nsMgr);
			if (xmlNodeList != null && xmlNodeList.Count >= 1)
			{
				ULS.SendTraceTag(1417946U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Code Access Security (CAS) policy detected in the solution manifest and skipped, solutions no longer support deploying CAS policy.");
				return;
			}
			int num = 0;
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				num++;
				XmlNode xmlNode2 = xmlNode.SelectSingleNode("sln:PermissionSet", this._nsMgr);
				if (xmlNode2 == null)
				{
					ULS.SendTraceTag(947154551U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : PolicyItem Node ({0}) does not have PermissionSet ", new object[] { num });
				}
				else
				{
					XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("sln:Assemblies/sln:Assembly", this._nsMgr);
					if (xmlNodeList2.Count == 0)
					{
						ULS.SendTraceTag(947154552U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : PolicyItem Node ({0}) does not have Assemblies ", new object[] { num });
					}
					else
					{
						XmlElement xmlElement = this.CreateCasPermSetElement(xmlNode2, num);
						if (xmlElement == null)
						{
							ULS.SendTraceTag(947154553U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Null permissionSet node for PolicyItem Node ({0})", new object[] { num });
						}
						else
						{
							List<XmlElement> list = this.CreateCodeGroupElements(xmlNodeList2, num);
							if (list == null || list.Count == 0)
							{
								ULS.SendTraceTag(947154554U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Null CodeGroup node for PolicyItem Node ({0})", new object[] { num });
							}
							else
							{
								SPSolutionPackage.CasPolicy casPolicy = new SPSolutionPackage.CasPolicy(xmlElement);
								foreach (XmlElement xmlElement2 in list)
								{
									casPolicy.CodeGroups.Add(xmlElement2);
								}
								this._wspCasPolicies.Add(casPolicy);
								this._bCasPolicies = true;
								this._bWebAppResource = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x06005BDE RID: 23518 RVA: 0x002BCADC File Offset: 0x002BACDC
		private List<XmlElement> CreateCodeGroupElements(XmlNodeList xnAssemblies, int i)
		{
			List<XmlElement> list = new List<XmlElement>();
			string text = string.Concat(new object[]
			{
				this.Name,
				"-",
				this.SolutionId,
				"-",
				i.ToString(NumberFormatInfo.InvariantInfo)
			});
			foreach (object obj in xnAssemblies)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = xmlNode.OwnerDocument.CreateElement("CodeGroup");
				xmlElement.SetAttribute("class", "UnionCodeGroup");
				xmlElement.SetAttribute("version", "1");
				xmlElement.SetAttribute("PermissionSetName", text);
				XmlElement xmlElement2 = xmlNode.OwnerDocument.CreateElement("IMembershipCondition");
				xmlElement2.SetAttribute("version", "1");
				string text2 = SPUtility.XmlGetAttrVal(xmlNode, "Name");
				string text3 = SPUtility.XmlGetAttrVal(xmlNode, "PublicKeyBlob");
				if (string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text3))
				{
					ULS.SendTraceTag(947154736U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Assembly in PolicyItem node {0} does not have a name or keyblob", new object[] { i });
				}
				else
				{
					if (!string.IsNullOrEmpty(text2))
					{
						xmlElement2.SetAttribute("Name", text2);
					}
					if (!string.IsNullOrEmpty(text3))
					{
						xmlElement2.SetAttribute("class", "StrongNameMembershipCondition");
						xmlElement2.SetAttribute("PublicKeyBlob", text3);
						string text4 = SPUtility.XmlGetAttrVal(xmlNode, "Version");
						if (!string.IsNullOrEmpty(text4))
						{
							xmlElement2.SetAttribute("AssemblyVersion", text4);
						}
					}
					else
					{
						xmlElement2.SetAttribute("class", "UrlMembershipCondition");
						xmlElement2.SetAttribute("Url", "$AppDirUrl$/bin/" + text2 + ".dll");
					}
					ULS.SendTraceTag(947154737U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "CAS Deployment : Created IMembershipCondition node. Xml : {0} ", new object[] { xmlElement2.OuterXml });
					xmlElement.AppendChild(xmlElement2);
					list.Add(xmlElement);
				}
			}
			return list;
		}

		// Token: 0x06005BDF RID: 23519 RVA: 0x002BCD20 File Offset: 0x002BAF20
		private XmlElement CreateCasPermSetElement(XmlNode xnManifest, int i)
		{
			string text = string.Concat(new object[]
			{
				this.Name,
				"-",
				this.SolutionId,
				"-",
				i.ToString(NumberFormatInfo.InvariantInfo)
			});
			XmlElement xmlElement = this.CloneRemoveNamespace(xnManifest);
			xmlElement.SetAttribute("Name", text);
			return xmlElement;
		}

		// Token: 0x06005BE0 RID: 23520 RVA: 0x002BCD88 File Offset: 0x002BAF88
		private XmlElement CloneRemoveNamespace(XmlNode xnSrc)
		{
			XmlElement xmlElement = xnSrc.OwnerDocument.CreateElement(xnSrc.Name);
			foreach (object obj in xnSrc.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				xmlElement.SetAttribute(xmlAttribute.Name, xmlAttribute.Value);
			}
			foreach (object obj2 in xnSrc.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj2;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					xmlElement.AppendChild(this.CloneRemoveNamespace(xmlNode));
				}
				else
				{
					xmlElement.AppendChild(xmlNode);
				}
			}
			return xmlElement;
		}

		// Token: 0x06005BE1 RID: 23521 RVA: 0x002BCE6C File Offset: 0x002BB06C
		public void AddFeatureElements(XmlNode root, string strFeatureDirRelativeToCabFile, string strFeatureXmlFilename, Guid featureId)
		{
			SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(strFeatureXmlFilename, strFeatureDirRelativeToCabFile, this, SPSolutionPackage.SolutionFileType.FeatureElement);
			solutionFile.FeatureId = featureId;
			solutionFile.ValidateFeatureXmlFile("Feature");
			this._solutionPackageFiles.Add(solutionFile);
			XmlNodeList xmlNodeList = root.SelectNodes("sln:ElementManifests/sln:ElementManifest| sln:ElementManifests/sln:ElementFile", this._nsMgr);
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			this.AddFeatureElementsCore(xmlNodeList, strFeatureDirRelativeToCabFile, featureId, dictionary);
			List<XmlNodeList> list = SPFeatureUpgradeActionsDefinition.BuildUpgradeManifestList(root);
			foreach (XmlNodeList xmlNodeList2 in list)
			{
				this.AddFeatureElementsCore(xmlNodeList2, strFeatureDirRelativeToCabFile, featureId, dictionary);
			}
		}

		// Token: 0x06005BE2 RID: 23522 RVA: 0x002BCF14 File Offset: 0x002BB114
		private void AddFeatureElementsCore(XmlNodeList nodeList, string strFeatureDirRelativeToCabFile, Guid featureId, Dictionary<string, bool> filesAdded)
		{
			foreach (object obj in nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text))
				{
					throw new SPException(SPResource.GetString("RequiredFeatureAttribute", new object[]
					{
						"Location",
						xmlNode.Name,
						featureId.ToString()
					}));
				}
				if (!filesAdded.ContainsKey(text + strFeatureDirRelativeToCabFile))
				{
					SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(text, strFeatureDirRelativeToCabFile, this, (xmlNode.LocalName == "ElementFile") ? SPSolutionPackage.SolutionFileType.FeatureFile : SPSolutionPackage.SolutionFileType.FeatureElement);
					solutionFile.FeatureId = featureId;
					if (solutionFile.FileType == SPSolutionPackage.SolutionFileType.FeatureElement)
					{
						try
						{
							solutionFile.ValidateFeatureXmlFile("Elements");
						}
						catch (XmlException ex)
						{
							string @string = SPResource.GetString("XmlExceptionForFeatureElementManifest", new object[] { text, strFeatureDirRelativeToCabFile, featureId, ex.Message });
							throw new SPException(@string, ex);
						}
					}
					this._solutionPackageFiles.Add(solutionFile);
					filesAdded[text + strFeatureDirRelativeToCabFile] = true;
				}
			}
		}

		// Token: 0x06005BE3 RID: 23523 RVA: 0x002BD08C File Offset: 0x002BB28C
		private void AddSiteDefinitionWebTempFiles(XmlNode node, string siteDefn)
		{
			XmlNodeList xmlNodeList = node.SelectNodes("sln:WebTempFile", this._nsMgr);
			if (xmlNodeList.Count == 0)
			{
				throw new SPException(SPResource.GetString("SolutionSiteDefnNeedsWebTemp", new object[] { siteDefn }));
			}
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { "Location", xmlNode.Name, "manifest.xml" }));
				}
				int num = text.IndexOf("\\");
				if (num < 0 || num == 0)
				{
					throw new SPException(SPResource.GetString("SolutionWebTempFileInRoot", new object[] { text, siteDefn }));
				}
				SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(text, string.Empty, this, SPSolutionPackage.SolutionFileType.TemplateFile);
				this._solutionPackageFiles.Add(solutionFile);
			}
		}

		// Token: 0x06005BE4 RID: 23524 RVA: 0x002BD1BC File Offset: 0x002BB3BC
		private void AddApplicationResourceFiles(XmlNode root, bool bAppGlobalResource)
		{
			XmlNodeList xmlNodeList = root.SelectNodes(bAppGlobalResource ? "sln:ApplicationResourceFiles/sln:App_GlobalResourceFile" : "sln:ApplicationResourceFiles/sln:ApplicationResourceFile", this._nsMgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { "Location", xmlNode.Name, "manifest.xml" }));
				}
				SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(text, string.Empty, this, bAppGlobalResource ? SPSolutionPackage.SolutionFileType.ApplicationGlobalResource : SPSolutionPackage.SolutionFileType.ApplicationResource);
				this._solutionPackageFiles.Add(solutionFile);
				this._bWebAppResource = true;
			}
		}

		// Token: 0x06005BE5 RID: 23525 RVA: 0x002BD2A4 File Offset: 0x002BB4A4
		private void AddFeatureResourceFiles(XmlNode root)
		{
			XmlNodeList xmlNodeList = root.SelectNodes("sln:Resources/sln:Resource", this._nsMgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { "Location", xmlNode.Name, "manifest.xml" }));
				}
				int num = text.IndexOf("\\");
				if (num < 0 || num == 0)
				{
					throw new SPException(SPResource.GetString("SolutionFeatureResourceInRoot", new object[] { text }));
				}
				string text2 = text.Substring(0, num);
				string text3 = text.Substring(num + 1);
				SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(text3, text2, this, SPSolutionPackage.SolutionFileType.FeatureElement);
				this._solutionPackageFiles.Add(solutionFile);
			}
		}

		// Token: 0x06005BE6 RID: 23526 RVA: 0x002BD3C4 File Offset: 0x002BB5C4
		private void AddSiteDefinitions(XmlNode root)
		{
			XmlNodeList xmlNodeList = root.SelectNodes("sln:SiteDefinitionManifests/sln:SiteDefinitionManifest", this._nsMgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { "Location", xmlNode.Name, "manifest.xml" }));
				}
				SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(string.Empty, text, this, SPSolutionPackage.SolutionFileType.SiteDefinitionTemplate);
				this._solutionPackageFiles.Add(solutionFile);
				this.AddSiteDefinitionWebTempFiles(xmlNode, text);
			}
		}

		// Token: 0x06005BE7 RID: 23527 RVA: 0x002BD49C File Offset: 0x002BB69C
		protected bool IsDwpExtension(string extension)
		{
			return this.IsDwpFileExtension(extension) || this.IsWebpartFileExtension(extension);
		}

		// Token: 0x06005BE8 RID: 23528 RVA: 0x002BD4B0 File Offset: 0x002BB6B0
		protected bool IsWebpartFileExtension(string extension)
		{
			return string.Compare(extension, ".webpart", StringComparison.InvariantCultureIgnoreCase) == 0;
		}

		// Token: 0x06005BE9 RID: 23529 RVA: 0x002BD4C1 File Offset: 0x002BB6C1
		protected bool IsDwpFileExtension(string extension)
		{
			return string.Compare(extension, ".dwp", StringComparison.InvariantCultureIgnoreCase) == 0;
		}

		// Token: 0x06005BEA RID: 23530 RVA: 0x002BD4D4 File Offset: 0x002BB6D4
		protected string GetDwpPrefix(string sourcePath, string sourceFileName)
		{
			string text = sourcePath + "\\" + sourceFileName;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(text))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v2");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("wp:WebPart/wp:Assembly", xmlNamespaceManager);
			if (xmlNode != null)
			{
				return this.GetDwpFilePrefix(xmlNode);
			}
			return this.GetWebpartFilePrefix();
		}

		// Token: 0x06005BEB RID: 23531 RVA: 0x002BD564 File Offset: 0x002BB764
		private string GetDwpFilePrefix(XmlNode assemblyNode)
		{
			AssemblyName assemblyName = SPAssemblyLoader.AssemblyNameFromString(assemblyNode.InnerText);
			byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
			string classResourceSubDir = WebPart.GetClassResourceSubDir(assemblyName, publicKeyToken != null && publicKeyToken.Length != 0, true);
			return classResourceSubDir.Replace('\\', '_');
		}

		// Token: 0x06005BEC RID: 23532 RVA: 0x002BD5A7 File Offset: 0x002BB7A7
		private string GetWebpartFilePrefix()
		{
			if (this.WebPartPackage)
			{
				return this.WppackId.ToString();
			}
			return this.SolutionId.ToString();
		}

		// Token: 0x06005BED RID: 23533 RVA: 0x002BD5D4 File Offset: 0x002BB7D4
		private bool IsWspSolutionCab()
		{
			XmlNode documentElement = this._xdManifest.DocumentElement;
			if (string.Compare(documentElement.Name, "Solution", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				this._solutionType = SPSolutionPackage.SolutionType.WspSolution;
				return true;
			}
			this._solutionType = SPSolutionPackage.SolutionType.WebPartPackage;
			return false;
		}

		// Token: 0x06005BEE RID: 23534 RVA: 0x002BD611 File Offset: 0x002BB811
		private void InitNamespaceMgr()
		{
			this._nsMgr = SPSolutionPackage.GetSolutionPackageNamespaceMgr(this._xdManifest);
		}

		// Token: 0x06005BEF RID: 23535 RVA: 0x002BD624 File Offset: 0x002BB824
		internal static XmlNamespaceManager GetSolutionPackageNamespaceMgr(XmlDocument xmlDoc)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("wpm", "http://schemas.microsoft.com/WebPart/v2/Manifest");
			xmlNamespaceManager.AddNamespace("sln", "http://schemas.microsoft.com/sharepoint/");
			return xmlNamespaceManager;
		}

		// Token: 0x06005BF0 RID: 23536 RVA: 0x002BD660 File Offset: 0x002BB860
		private void AddAssemblies(XmlNode root, string strFileDirRelativeToCabFile)
		{
			string text = ((this.PackageSolutionType == SPSolutionPackage.SolutionType.WebPartPackage) ? "wpm:Assemblies/wpm:Assembly" : "sln:Assemblies/sln:Assembly");
			string text2 = ((this.PackageSolutionType == SPSolutionPackage.SolutionType.WebPartPackage) ? "FileName" : "Location");
			XmlNodeList xmlNodeList = root.SelectNodes(text, this._nsMgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text3 = SPUtility.XmlGetAttrVal(xmlNode, text2);
				if (string.IsNullOrEmpty(text3))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { text2, xmlNode.Name, "manifest.xml" }));
				}
				SPSolutionPackage.SolutionFile solutionFile = new SPSolutionPackage.SolutionFile(text3, strFileDirRelativeToCabFile, this, SPSolutionPackage.SolutionFileType.ApplicationAssembly);
				this._bContainsAssemblies = true;
				XmlAttribute xmlAttribute = xmlNode.Attributes["DeploymentTarget"];
				if (xmlAttribute != null && string.Compare(xmlAttribute.Value, "WebApplication", StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					solutionFile.FileType = SPSolutionPackage.SolutionFileType.ApplicationAssembly;
					this._bWebAppResource = true;
					this._bBinAssembly = true;
				}
				else if (xmlAttribute != null && string.Compare(xmlAttribute.Value, "GlobalAssemblyCache", StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					if (!solutionFile.HasStrongName)
					{
						throw new SPException(SPResource.GetString("SolutionFarmFeatureNoStrongNameAssembly", new object[0]));
					}
					solutionFile.FileType = SPSolutionPackage.SolutionFileType.GlobalAssembly;
					this._bGlobalAssembly = true;
				}
				else if (this.PackageSolutionType == SPSolutionPackage.SolutionType.WebPartPackage && solutionFile.HasStrongName)
				{
					solutionFile.FileType = SPSolutionPackage.SolutionFileType.GlobalAssembly;
					this._bGlobalAssembly = true;
				}
				else
				{
					solutionFile.FileType = SPSolutionPackage.SolutionFileType.ApplicationAssembly;
					this._bWebAppResource = true;
					this._bBinAssembly = true;
				}
				this._solutionPackageFiles.Add(solutionFile);
				this.AddSafeControlEntries(xmlNode, solutionFile);
				this.AddBindingRedirectEntries(xmlNode, solutionFile);
				this.AddClassResources(xmlNode, solutionFile, strFileDirRelativeToCabFile);
			}
		}

		// Token: 0x06005BF1 RID: 23537 RVA: 0x002BD844 File Offset: 0x002BBA44
		private void InitWebPartPackageFiles()
		{
			XmlNode documentElement = this._xdManifest.DocumentElement;
			if (string.Compare(documentElement.Name, "WebPartManifest", StringComparison.InvariantCultureIgnoreCase) != 0)
			{
				throw new SPException(SPResource.GetString("RequiredXmlRootTagMismatch", new object[] { "WebPartManifest", this.Name, documentElement.Name }));
			}
			if (this._xdManifest.SelectSingleNode("wpm:WebPartManifest", this._nsMgr) == null)
			{
				throw new SPException(SPResource.GetString("UseWebPartManifestNamespace", new object[] { "http://schemas.microsoft.com/WebPart/v2/Manifest" }));
			}
			this.AddAssemblies(documentElement, string.Empty);
			this.AddDwpFiles(documentElement, string.Empty);
		}

		// Token: 0x06005BF2 RID: 23538 RVA: 0x002BD8F4 File Offset: 0x002BBAF4
		private void ProcessSolutionManifest()
		{
			XmlNode documentElement = this._xdManifest.DocumentElement;
			if (string.Compare(documentElement.Name, "Solution", StringComparison.InvariantCultureIgnoreCase) != 0)
			{
				throw new SPException(SPResource.GetString("RequiredXmlRootTagMismatch", new object[] { "Solution", this.Name, documentElement.Name }));
			}
			if (this._xdManifest.SelectSingleNode("sln:Solution", this._nsMgr) == null)
			{
				throw new SPException(SPResource.GetString("UseSolutionManifestNamespace", new object[] { "http://schemas.microsoft.com/sharepoint/" }));
			}
			string text = SPUtility.XmlGetAttrVal(documentElement, "SolutionId");
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { "SolutionId", documentElement.Name, "manifest.xml" }));
			}
			string text2 = SPUtility.XmlGetAttrVal(documentElement, "SharePointProductVersion");
			if (!string.IsNullOrEmpty(text2))
			{
				this._SharePointProductVersion = new Version(text2);
			}
			try
			{
				this.SolutionId = new Guid(text);
				ULS.SendTraceTag(943220536U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Id : {0} ", new object[] { text });
			}
			catch (Exception ex)
			{
				throw new SPException(SPResource.GetString("SolutionInvalidId", new object[0]), ex);
			}
			if (this.SolutionId == Guid.Empty)
			{
				throw new SPException(SPResource.GetString("SolutionInvalidId", new object[0]));
			}
			XmlAttribute xmlAttribute = documentElement.Attributes["DeploymentServerType"];
			if (xmlAttribute != null && string.Compare(xmlAttribute.Value, "ApplicationServer", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				ULS.SendTraceTag(943220537U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "ServerType is ApplicationServer" });
				this._DeployedServerType = SPServerRole.Application;
			}
			this._bResetWebServer = !SPUtility.XmlIsAttrFalse(documentElement, "ResetWebServer");
			XmlAttribute xmlAttribute2 = documentElement.Attributes["ResetWebServerModeOnUpgrade"];
			if (xmlAttribute2 != null && string.Equals(xmlAttribute2.Value, "Recycle", StringComparison.Ordinal))
			{
				this._ResetModeOnUpgrade = SPSolutionPackage.SPResetOnUpgrade.Recycle;
			}
			else
			{
				this._ResetModeOnUpgrade = SPSolutionPackage.SPResetOnUpgrade.StartStop;
			}
			this.ValidateSolutionManifest();
			this.BuildSolutionDependencies(documentElement);
			this.DetectCallout(documentElement);
			this.InitSolutionFeatures(documentElement);
			this.AddSiteDefinitions(documentElement);
			this.AddFeatureResourceFiles(documentElement);
			this.AddApplicationResourceFiles(documentElement, false);
			this.AddApplicationResourceFiles(documentElement, true);
			this.AddAssemblies(documentElement, string.Empty);
			this.AddDwpFiles(documentElement, string.Empty);
			this.AddTemplateFiles(documentElement, string.Empty);
			this.AddRootFiles(documentElement, string.Empty);
			this.AddCasPolicySettings(documentElement);
		}

		// Token: 0x06005BF3 RID: 23539 RVA: 0x002BDB9C File Offset: 0x002BBD9C
		private void BuildSolutionDependencies(XmlNode root)
		{
			XmlNodeList xmlNodeList = root.SelectNodes("sln:ActivationDependencies/sln:ActivationDependency", this._nsMgr);
			if (xmlNodeList == null || xmlNodeList.Count <= 0)
			{
				return;
			}
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "SolutionId");
				string text2 = SPUtility.XmlGetAttrVal(xmlNode, "SolutionTitle");
				string text3 = SPUtility.XmlGetAttrVal(xmlNode, "SolutionName");
				string text4 = SPUtility.XmlGetAttrVal(xmlNode, "SolutionUrl");
				if (string.IsNullOrEmpty(text))
				{
					SPSolutionPackage.SolutionDependencies solutionDependencies = new SPSolutionPackage.SolutionDependencies(Guid.Empty, text2, text3, text4);
					this.solutionDependencies.Add(solutionDependencies);
				}
				else
				{
					this.solutionDependencies.Add(new SPSolutionPackage.SolutionDependencies(new Guid(text), text2, text3, text4));
				}
			}
		}

		// Token: 0x06005BF4 RID: 23540 RVA: 0x002BDC8C File Offset: 0x002BBE8C
		private void DetectCallout(XmlNode root)
		{
			if (root == null)
			{
				return;
			}
			ULS.SendTraceTag(1970102628U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Looking for '{0}' attribute in manifest root node for solution '{1}'.", new object[] { "ReceiverAssembly", this.Name });
			this._calloutAssemblyString = SPUtility.XmlGetAttrVal(root, "ReceiverAssembly");
			ULS.SendTraceTag(1970102629U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Looking for '{0}' attribute in manifest root node for solution '{1}'.", new object[] { "ReceiverClass", this.Name });
			this._calloutTypeName = SPUtility.XmlGetAttrVal(root, "ReceiverClass");
			if (!string.IsNullOrEmpty(this._calloutAssemblyString) && !string.IsNullOrEmpty(this._calloutTypeName))
			{
				this._hasCallout = true;
				ULS.SendTraceTag(1970102635U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Found solution receiver in solution {0}: assembly '{1}', type '{2}'.", new object[] { this.Name, this._calloutAssemblyString, this._calloutTypeName });
				return;
			}
			ULS.SendTraceTag(1970102636U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Missing one or more of the following attributes from the root node in solution {0}: assembly '{1}', type '{2}'.", new object[] { this.Name, this._calloutAssemblyString, this._calloutTypeName });
		}

		// Token: 0x06005BF5 RID: 23541 RVA: 0x002BDDB4 File Offset: 0x002BBFB4
		private void InitSolutionFeatures(XmlNode root)
		{
			XmlNodeList xmlNodeList = root.SelectNodes("sln:FeatureManifests/sln:FeatureManifest", this._nsMgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text))
				{
					throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", new object[] { "Location", xmlNode.Name, "manifest.xml" }));
				}
				SPSolutionPackage.WspSolutionFeature wspSolutionFeature = new SPSolutionPackage.WspSolutionFeature(this, text);
				wspSolutionFeature.ProcessFeatureXml();
				foreach (SPSolutionPackage.WspSolutionFeature wspSolutionFeature2 in this._wspFeatures)
				{
					if (wspSolutionFeature2.FeatureId.Equals(wspSolutionFeature.FeatureId))
					{
						throw new SPException(SPResource.GetString("SolutionFeatureIdsNotUnique", new object[] { wspSolutionFeature.FeatureId, wspSolutionFeature.FeatureXmlPath, wspSolutionFeature2.FeatureXmlPath }));
					}
					if (wspSolutionFeature2.FeatureDir.Equals(wspSolutionFeature.FeatureDir, StringComparison.CurrentCultureIgnoreCase))
					{
						throw new SPException(SPResource.GetString("SolutionFeatureDirNotUnique", new object[] { wspSolutionFeature.FeatureDir, wspSolutionFeature.FeatureId, wspSolutionFeature2.FeatureId }));
					}
				}
				foreach (SPFeatureDefinition spfeatureDefinition in SPFarm.Local.FeatureDefinitions)
				{
					if (wspSolutionFeature.FeatureId != spfeatureDefinition.Id)
					{
						if (wspSolutionFeature.FeatureDir.Equals(spfeatureDefinition.DisplayName, StringComparison.CurrentCultureIgnoreCase))
						{
							throw new SPException(SPResource.GetString("SolutionFeatureDirAlreadyInstalled", new object[] { wspSolutionFeature.FeatureDir, wspSolutionFeature.FeatureId, spfeatureDefinition.Id }));
						}
					}
					else if (!wspSolutionFeature.FeatureDir.Equals(spfeatureDefinition.DisplayName, StringComparison.CurrentCultureIgnoreCase))
					{
						throw new SPException(SPResource.GetString("SolutionFeatureInstalledDirNotSame", new object[] { wspSolutionFeature.FeatureId, wspSolutionFeature.FeatureDir, spfeatureDefinition.DisplayName }));
					}
				}
				this._wspFeatures.Add(wspSolutionFeature);
			}
		}

		// Token: 0x06005BF6 RID: 23542 RVA: 0x002BE09C File Offset: 0x002BC29C
		private void InitSolutionPackageFiles()
		{
			this._solutionPackageFiles = new List<SPSolutionPackage.SolutionFile>();
			if (this.IsWspSolutionCab())
			{
				this.ProcessSolutionManifest();
				return;
			}
			this.InitWebPartPackageFiles();
		}

		// Token: 0x06005BF7 RID: 23543 RVA: 0x002BE0C0 File Offset: 0x002BC2C0
		protected internal void AddFeatureDefinitions(SPFeatureDefinitionCollection featdefCollection, SPFeatureDefinitionContext context, bool force, SPSite site, SPWeb web, int compatibilityLevel = 0)
		{
			if (this.PackageSolutionType != SPSolutionPackage.SolutionType.WspSolution)
			{
				return;
			}
			if (compatibilityLevel == 0)
			{
				if (site != null)
				{
					compatibilityLevel = site.CompatibilityLevel;
				}
				else if (web != null)
				{
					compatibilityLevel = web.Site.CompatibilityLevel;
				}
				else
				{
					compatibilityLevel = this.CompatibilityLevel;
				}
			}
			foreach (SPSolutionPackage.WspSolutionFeature wspSolutionFeature in this._wspFeatures)
			{
				featdefCollection.AddInternal(wspSolutionFeature.FeatureXmlPath, compatibilityLevel, this.DefaultFeatureAndElementsManifestXsd, this.SolutionId, this.SolutionHash, site, force, true, context);
			}
		}

		// Token: 0x06005BF8 RID: 23544 RVA: 0x002BE16C File Offset: 0x002BC36C
		public static bool PathIsUnderDirectory(string dirPath, string path)
		{
			string text = dirPath;
			if (text[text.Length - 1] == '\\')
			{
				text = text.Substring(0, text.Length - 1);
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.GetFullPath(text));
			DirectoryInfo directoryInfo2 = new DirectoryInfo(Path.GetDirectoryName(Path.GetFullPath(path)));
			while (directoryInfo2 != null && string.Compare(directoryInfo2.FullName, directoryInfo.FullName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				directoryInfo2 = directoryInfo2.Parent;
			}
			return directoryInfo2 != null;
		}

		// Token: 0x06005BF9 RID: 23545 RVA: 0x002BE1E4 File Offset: 0x002BC3E4
		protected bool UpdateSafeControlEntries(XmlDocument webConfig, bool install)
		{
			bool flag = false;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration/SharePoint/SafeControls", xmlNamespaceManager);
			if (xmlNode != null)
			{
				foreach (SPSolutionPackage.SolutionFile solutionFile in this.SolutionPackageFiles)
				{
					if (solutionFile.SafeControlEntries != null)
					{
						foreach (SPSolutionPackage.SafeControlEntry safeControlEntry in solutionFile.SafeControlEntries)
						{
							List<XmlNode> list = this.FindMatchingSafeControlEntries(xmlNode, safeControlEntry);
							bool flag2 = list != null && list.Count > 0;
							if ((!flag2 || !install) && (flag2 || install))
							{
								if (install)
								{
									XmlNode xmlNode2 = webConfig.CreateNode(XmlNodeType.Element, "SafeControl", null);
									XmlAttribute xmlAttribute = webConfig.CreateAttribute(null, "Assembly", null);
									xmlAttribute.Value = safeControlEntry.AssemblyFullName;
									xmlNode2.Attributes.Append(xmlAttribute);
									xmlAttribute = webConfig.CreateAttribute(null, "Namespace", null);
									xmlAttribute.Value = safeControlEntry.ControlNamespace;
									xmlNode2.Attributes.Append(xmlAttribute);
									xmlAttribute = webConfig.CreateAttribute(null, "TypeName", null);
									xmlAttribute.Value = safeControlEntry.TypeName;
									xmlNode2.Attributes.Append(xmlAttribute);
									xmlAttribute = webConfig.CreateAttribute(null, "Safe", null);
									XmlNode xmlNode3 = xmlAttribute;
									bool safe = safeControlEntry.Safe;
									xmlNode3.Value = safe.ToString();
									xmlNode2.Attributes.Append(xmlAttribute);
									bool? safeForAppWeb = safeControlEntry.SafeForAppWeb;
									if (safeForAppWeb != null)
									{
										xmlAttribute = webConfig.CreateAttribute(null, "SafeForAppWeb", null);
										XmlNode xmlNode4 = xmlAttribute;
										bool? safeForAppWeb2 = safeControlEntry.SafeForAppWeb;
										xmlNode4.Value = safeForAppWeb2.ToString();
										xmlNode2.Attributes.Append(xmlAttribute);
									}
									bool? safeAgainstScript = safeControlEntry.SafeAgainstScript;
									if (safeAgainstScript != null)
									{
										xmlAttribute = webConfig.CreateAttribute(null, "SafeAgainstScript", null);
										XmlNode xmlNode5 = xmlAttribute;
										bool? safeAgainstScript2 = safeControlEntry.SafeAgainstScript;
										xmlNode5.Value = safeAgainstScript2.ToString();
										xmlNode2.Attributes.Append(xmlAttribute);
									}
									xmlNode.AppendChild(xmlNode2);
									ULS.SendTraceTag(1667707494U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Added safe control entry {0}", new object[] { xmlNode2.OuterXml });
									flag = true;
								}
								else if (this.ShouldRemoveFileWebConfigEntries(solutionFile))
								{
									foreach (XmlNode xmlNode6 in list)
									{
										xmlNode.RemoveChild(xmlNode6);
										ULS.SendTraceTag(1667707495U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Removed safe control entry {0}", new object[] { xmlNode6.OuterXml });
									}
									flag = true;
								}
							}
						}
					}
				}
				return flag;
			}
			if (install)
			{
				this.LogError(SPResource.GetString("NoSafeControlsSection", new object[0]));
				return false;
			}
			return false;
		}

		// Token: 0x06005BFA RID: 23546 RVA: 0x002BE540 File Offset: 0x002BC740
		private List<XmlNode> FindMatchingSafeControlEntries(XmlNode safeControlsNode, SPSolutionPackage.SafeControlEntry entry)
		{
			List<XmlNode> list = new List<XmlNode>();
			XmlNodeList xmlNodeList = safeControlsNode.SelectNodes("SafeControl");
			if (xmlNodeList != null)
			{
				string text = entry.ControlNamespace.Trim();
				string text2 = entry.TypeName.Trim();
				string text3 = new AssemblyName(entry.AssemblyFullName).ToString();
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string text4 = SPUtility.XmlGetAttrVal(xmlNode, "Assembly");
					string text5 = SPUtility.XmlGetAttrVal(xmlNode, "Namespace");
					string text6 = SPUtility.XmlGetAttrVal(xmlNode, "TypeName");
					if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5) && !string.IsNullOrEmpty(text6) && string.Compare(text5.Trim(), text, StringComparison.Ordinal) == 0 && string.Compare(text6.Trim(), text2, StringComparison.Ordinal) == 0)
					{
						string text7 = null;
						try
						{
							text7 = new AssemblyName(text4).ToString();
						}
						catch (Exception ex)
						{
							if (!(ex is ArgumentException) && !(ex is FileLoadException))
							{
								throw;
							}
							ULS.SendTraceTag(1668231474U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error parsing existing web.config SafeControl Entry {0}. Exception - {1}.", new object[]
							{
								text4,
								ex.ToString()
							});
						}
						if (!string.IsNullOrEmpty(text7) && string.Compare(text7, text3, StringComparison.OrdinalIgnoreCase) == 0)
						{
							list.Add(xmlNode);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06005BFB RID: 23547 RVA: 0x002BE6F4 File Offset: 0x002BC8F4
		protected bool UpdateBindingRedirectEntries(XmlDocument webConfig, bool install)
		{
			bool flag = false;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration/runtime/msasm:assemblyBinding", xmlNamespaceManager);
			if (xmlNode != null)
			{
				foreach (SPSolutionPackage.SolutionFile solutionFile in this.SolutionPackageFiles)
				{
					if ((solutionFile.FileType == SPSolutionPackage.SolutionFileType.ApplicationAssembly || solutionFile.FileType == SPSolutionPackage.SolutionFileType.GlobalAssembly) && solutionFile.BindingRedirectOldVersions != null && solutionFile.BindingRedirectOldVersions.Count != 0)
					{
						AssemblyName assemblyName = solutionFile.AssemblyName;
						byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
						if (publicKeyToken != null && assemblyName.CultureInfo != null)
						{
							AssemblyName assemblyName2 = new AssemblyName(assemblyName.FullName);
							Version version = assemblyName2.Version;
							if (install || this.ShouldRemoveFileWebConfigEntries(solutionFile))
							{
								XmlNodeList xmlNodeList = xmlNode.SelectNodes("msasm:dependentAssembly/msasm:assemblyIdentity", xmlNamespaceManager);
								if (xmlNodeList != null)
								{
									assemblyName2.Version = null;
									string text = assemblyName2.ToString();
									int count = xmlNodeList.Count;
									while (0 < count--)
									{
										XmlNode xmlNode2 = xmlNodeList[count];
										string text2 = SPUtility.XmlGetAttrVal(xmlNode2, "name");
										string text3 = SPUtility.XmlGetAttrVal(xmlNode2, "publicKeyToken");
										string text4 = SPUtility.XmlGetAttrVal(xmlNode2, "culture");
										if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
										{
											string text5 = string.Format(CultureInfo.InvariantCulture, "{0}, publicKeyToken={1}, culture={2}", new object[] { text2, text3, text4 });
											try
											{
												if (string.Compare(new AssemblyName(text5).ToString(), text, StringComparison.OrdinalIgnoreCase) == 0)
												{
													XmlNode parentNode = xmlNode2.ParentNode;
													parentNode.ParentNode.RemoveChild(parentNode);
													flag = true;
												}
											}
											catch (Exception ex)
											{
												if (!(ex is ArgumentException) && !(ex is FileLoadException))
												{
													throw;
												}
												ULS.SendTraceTag(1668231475U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error parsing existing web.config BindingRedirect assemblyIdentity element {0}. Exception - {1}.", new object[]
												{
													xmlNode2.OuterXml,
													ex.ToString()
												});
											}
										}
									}
								}
							}
							if (install && solutionFile.BindingRedirectOldVersions != null)
							{
								XmlElement xmlElement = webConfig.CreateElement("dependentAssembly", "urn:schemas-microsoft-com:asm.v1");
								XmlElement xmlElement2 = webConfig.CreateElement("assemblyIdentity", "urn:schemas-microsoft-com:asm.v1");
								SPGlobal.SetNamedStringItem(webConfig, xmlElement2, "name", assemblyName2.Name);
								StringBuilder stringBuilder = new StringBuilder(16);
								foreach (byte b in publicKeyToken)
								{
									stringBuilder.Append(b.ToString("x2", CultureInfo.InvariantCulture));
								}
								SPGlobal.SetNamedStringItem(webConfig, xmlElement2, "publicKeyToken", stringBuilder.ToString());
								SPGlobal.SetNamedStringItem(webConfig, xmlElement2, "culture", (!string.IsNullOrEmpty(assemblyName2.CultureInfo.Name)) ? assemblyName2.CultureInfo.Name : "neutral");
								xmlElement.AppendChild(xmlElement2);
								foreach (string text6 in solutionFile.BindingRedirectOldVersions)
								{
									XmlElement xmlElement3 = webConfig.CreateElement("bindingRedirect", "urn:schemas-microsoft-com:asm.v1");
									SPGlobal.SetNamedStringItem(webConfig, xmlElement3, "oldVersion", text6);
									SPGlobal.SetNamedStringItem(webConfig, xmlElement3, "newVersion", version.ToString());
									xmlElement.AppendChild(xmlElement3);
								}
								xmlNode.AppendChild(xmlElement);
								flag = true;
							}
						}
					}
				}
				return flag;
			}
			if (install)
			{
				this.LogError(SPResource.GetString("NoAssemblyBindingSection", new object[0]));
				return false;
			}
			return false;
		}

		// Token: 0x0400370F RID: 14095
		internal const string ManifestFileName = "manifest.xml";

		// Token: 0x04003710 RID: 14096
		private const string ManifestNsPrefix = "wpm";

		// Token: 0x04003711 RID: 14097
		private const string WebPartManifestRootName = "WebPartManifest";

		// Token: 0x04003712 RID: 14098
		private const string DwpFileRootName = "WebPart";

		// Token: 0x04003713 RID: 14099
		private const string WebpartFileRootName = "webParts";

		// Token: 0x04003714 RID: 14100
		internal const string strSolutionLocationAttribute = "Location";

		// Token: 0x04003715 RID: 14101
		private const string strWppLocationAttribute = "FileName";

		// Token: 0x04003716 RID: 14102
		private const string strAssemblyStringAttribute = "ReceiverAssembly";

		// Token: 0x04003717 RID: 14103
		private const string strTypeNameAttribute = "ReceiverClass";

		// Token: 0x04003718 RID: 14104
		private const string strSolutionIdAttribute = "SolutionId";

		// Token: 0x04003719 RID: 14105
		private const string strSharePointProductVersion = "SharePointProductVersion";

		// Token: 0x0400371A RID: 14106
		private const string strServerTypeAttribute = "DeploymentServerType";

		// Token: 0x0400371B RID: 14107
		private const string strApplicationServerTypeValue = "ApplicationServer";

		// Token: 0x0400371C RID: 14108
		private const string strResetWebServerAttribute = "ResetWebServer";

		// Token: 0x0400371D RID: 14109
		private const string strResetWebServerModeOnUpgradeAttribute = "ResetWebServerModeOnUpgrade";

		// Token: 0x0400371E RID: 14110
		private const string strResetWebServerModeOnUpgradeValueRecycle = "Recycle";

		// Token: 0x0400371F RID: 14111
		private const string strTargetAttribute = "DeploymentTarget";

		// Token: 0x04003720 RID: 14112
		private const string strTargetLocationGAC = "GlobalAssemblyCache";

		// Token: 0x04003721 RID: 14113
		private const string strTargetLocationBin = "WebApplication";

		// Token: 0x04003722 RID: 14114
		private const string strSolutionIdAttr = "SolutionId";

		// Token: 0x04003723 RID: 14115
		private const string strSolutionTitleAttr = "SolutionTitle";

		// Token: 0x04003724 RID: 14116
		private const string strSolutionNameAttr = "SolutionName";

		// Token: 0x04003725 RID: 14117
		private const string strSolutionUrlAttr = "SolutionUrl";

		// Token: 0x04003726 RID: 14118
		private const string WebPartManifestRootXPath = "wpm:WebPartManifest";

		// Token: 0x04003727 RID: 14119
		private const string WebPartAssemblyXPath = "wpm:Assemblies/wpm:Assembly";

		// Token: 0x04003728 RID: 14120
		private const string WspSolutionAssemblyXPath = "sln:Assemblies/sln:Assembly";

		// Token: 0x04003729 RID: 14121
		private const string WebPartDwpFilesXPath = "wpm:DwpFiles/wpm:DwpFile";

		// Token: 0x0400372A RID: 14122
		private const string WspSolutionManifestRootXPath = "sln:Solution";

		// Token: 0x0400372B RID: 14123
		private const string WspSolutionDwpFilesXPath = "sln:DwpFiles/sln:DwpFile";

		// Token: 0x0400372C RID: 14124
		private const string WebPartSafeControlsXPath = "wpm:SafeControls/wpm:SafeControl";

		// Token: 0x0400372D RID: 14125
		private const string WspSolutionSafeControlsXPath = "sln:SafeControls/sln:SafeControl";

		// Token: 0x0400372E RID: 14126
		private const string WspSolutionBindingRedirectXPath = "sln:BindingRedirects/sln:BindingRedirect";

		// Token: 0x0400372F RID: 14127
		private const string WebPartClassResourcesXPath = "wpm:ClassResources/wpm:ClassResource";

		// Token: 0x04003730 RID: 14128
		private const string WspSolutionClassResourcesXPath = "sln:ClassResources/sln:ClassResource";

		// Token: 0x04003731 RID: 14129
		private const string WspSolutionTemplateFileXPath = "sln:TemplateFiles/sln:TemplateFile";

		// Token: 0x04003732 RID: 14130
		private const string WspSolutionRootFileXPath = "sln:RootFiles/sln:RootFile";

		// Token: 0x04003733 RID: 14131
		private const string WspSolutionFeatureElementXPath = "sln:ElementManifests/sln:ElementManifest| sln:ElementManifests/sln:ElementFile";

		// Token: 0x04003734 RID: 14132
		private const string WspSolutionCasXPath = "sln:CodeAccessSecurity/sln:PolicyItem";

		// Token: 0x04003735 RID: 14133
		private const string WspSolutionCasPermSetXPath = "sln:PermissionSet";

		// Token: 0x04003736 RID: 14134
		private const string WspSolutionCasPermSetAssembliesXPath = "sln:Assemblies/sln:Assembly";

		// Token: 0x04003737 RID: 14135
		private const string WspSolutionManifestNsPrefix = "sln";

		// Token: 0x04003738 RID: 14136
		internal const string WspSolutionRootName = "Solution";

		// Token: 0x04003739 RID: 14137
		private const string FeatureXmlRootName = "Feature";

		// Token: 0x0400373A RID: 14138
		private const string ElementXmlRootName = "Elements";

		// Token: 0x0400373B RID: 14139
		protected const string attrPermissionSet = "PermissionSetName";

		// Token: 0x0400373C RID: 14140
		internal const string WspSolutionFeatureManifestXPath = "sln:FeatureManifests/sln:FeatureManifest";

		// Token: 0x0400373D RID: 14141
		internal const string WspSolutionActivationDependencies = "sln:ActivationDependencies/sln:ActivationDependency";

		// Token: 0x0400373E RID: 14142
		private const string WspSolutionSiteDefnManifestXPath = "sln:SiteDefinitionManifests/sln:SiteDefinitionManifest";

		// Token: 0x0400373F RID: 14143
		private const string WspSolutionFeatureResourceXPath = "sln:Resources/sln:Resource";

		// Token: 0x04003740 RID: 14144
		private const string WspSolutionApplicationResourceXPath = "sln:ApplicationResourceFiles/sln:ApplicationResourceFile";

		// Token: 0x04003741 RID: 14145
		private const string WspSolutionAppGlobalResourceXPath = "sln:ApplicationResourceFiles/sln:App_GlobalResourceFile";

		// Token: 0x04003742 RID: 14146
		private const string WspWebTempXPath = "sln:WebTempFile";

		// Token: 0x04003743 RID: 14147
		private string _name;

		// Token: 0x04003744 RID: 14148
		private XmlDocument _xdManifest;

		// Token: 0x04003745 RID: 14149
		private XmlNamespaceManager _nsMgr;

		// Token: 0x04003746 RID: 14150
		private SPSolutionPackage.SolutionType _solutionType;

		// Token: 0x04003747 RID: 14151
		private List<SPSolutionPackage.SolutionFile> _solutionPackageFiles;

		// Token: 0x04003748 RID: 14152
		private List<SPSolutionPackage.WspSolutionFeature> _wspFeatures = new List<SPSolutionPackage.WspSolutionFeature>();

		// Token: 0x04003749 RID: 14153
		private List<SPSolutionPackage.SolutionDependencies> solutionDependencies = new List<SPSolutionPackage.SolutionDependencies>();

		// Token: 0x0400374A RID: 14154
		private List<SPSolutionPackage.CasPolicy> _wspCasPolicies = new List<SPSolutionPackage.CasPolicy>();

		// Token: 0x0400374B RID: 14155
		private string _calloutAssemblyString = string.Empty;

		// Token: 0x0400374C RID: 14156
		private string _calloutTypeName = string.Empty;

		// Token: 0x0400374D RID: 14157
		private bool _hasCallout;

		// Token: 0x0400374E RID: 14158
		public string ErrorMessage;

		// Token: 0x0400374F RID: 14159
		public string WarningMessage;

		// Token: 0x04003750 RID: 14160
		public Guid SolutionId;

		// Token: 0x04003751 RID: 14161
		internal Guid WppackId = Guid.Empty;

		// Token: 0x04003752 RID: 14162
		private bool _bTemplateFiles;

		// Token: 0x04003753 RID: 14163
		private bool _bGlobalAssembly;

		// Token: 0x04003754 RID: 14164
		private bool _bBinAssembly;

		// Token: 0x04003755 RID: 14165
		private bool _bContainsAssemblies;

		// Token: 0x04003756 RID: 14166
		private bool _bWebAppResource;

		// Token: 0x04003757 RID: 14167
		private bool _bWebConfigEntities;

		// Token: 0x04003758 RID: 14168
		private bool _bCasPolicies;

		// Token: 0x04003759 RID: 14169
		private SPServerRole _DeployedServerType = SPServerRole.WebFrontEnd;

		// Token: 0x0400375A RID: 14170
		private bool _bResetWebServer = true;

		// Token: 0x0400375B RID: 14171
		private Version _SharePointProductVersion;

		// Token: 0x0400375C RID: 14172
		private SPSolutionPackage.SPResetOnUpgrade _ResetModeOnUpgrade = SPSolutionPackage.SPResetOnUpgrade.StartStop;

		// Token: 0x020008AE RID: 2222
		internal struct SafeControlEntry
		{
			// Token: 0x0400375D RID: 14173
			public string AssemblyFullName;

			// Token: 0x0400375E RID: 14174
			public string ControlNamespace;

			// Token: 0x0400375F RID: 14175
			public string TypeName;

			// Token: 0x04003760 RID: 14176
			public bool Safe;

			// Token: 0x04003761 RID: 14177
			public bool? SafeForAppWeb;

			// Token: 0x04003762 RID: 14178
			public bool? SafeAgainstScript;
		}

		// Token: 0x020008AF RID: 2223
		internal enum SolutionFileType
		{
			// Token: 0x04003764 RID: 14180
			GlobalAssembly,
			// Token: 0x04003765 RID: 14181
			ApplicationAssembly,
			// Token: 0x04003766 RID: 14182
			ApplicationResource,
			// Token: 0x04003767 RID: 14183
			ClassResource,
			// Token: 0x04003768 RID: 14184
			DwpFile,
			// Token: 0x04003769 RID: 14185
			FeatureElement,
			// Token: 0x0400376A RID: 14186
			FeatureFile,
			// Token: 0x0400376B RID: 14187
			SiteDefinitionTemplate,
			// Token: 0x0400376C RID: 14188
			TemplateFile,
			// Token: 0x0400376D RID: 14189
			RootFile,
			// Token: 0x0400376E RID: 14190
			ApplicationGlobalResource
		}

		// Token: 0x020008B0 RID: 2224
		internal enum SPResetOnUpgrade
		{
			// Token: 0x04003770 RID: 14192
			Recycle,
			// Token: 0x04003771 RID: 14193
			StartStop
		}

		// Token: 0x020008B1 RID: 2225
		protected enum SolutionType
		{
			// Token: 0x04003773 RID: 14195
			WebPartPackage,
			// Token: 0x04003774 RID: 14196
			WspSolution
		}

		// Token: 0x020008B2 RID: 2226
		protected class CasPolicy
		{
			// Token: 0x06005BFC RID: 23548 RVA: 0x002BEAEC File Offset: 0x002BCCEC
			public CasPolicy(XmlElement permSet)
			{
				this.m_xePermSet = permSet;
				this.m_lstXeCodeGroups = new List<XmlElement>();
			}

			// Token: 0x170019C2 RID: 6594
			// (get) Token: 0x06005BFD RID: 23549 RVA: 0x002BEB06 File Offset: 0x002BCD06
			public List<XmlElement> CodeGroups
			{
				get
				{
					return this.m_lstXeCodeGroups;
				}
			}

			// Token: 0x170019C3 RID: 6595
			// (get) Token: 0x06005BFE RID: 23550 RVA: 0x002BEB0E File Offset: 0x002BCD0E
			public XmlElement PermissionSet
			{
				get
				{
					return this.m_xePermSet;
				}
			}

			// Token: 0x04003775 RID: 14197
			private XmlElement m_xePermSet;

			// Token: 0x04003776 RID: 14198
			private List<XmlElement> m_lstXeCodeGroups;
		}

		// Token: 0x020008B3 RID: 2227
		protected class WspSolutionFeature
		{
			// Token: 0x06005BFF RID: 23551 RVA: 0x002BEB18 File Offset: 0x002BCD18
			public WspSolutionFeature(SPSolutionPackage package, string location)
			{
				this._parentPackage = package;
				this.FeatureXmlPath = location;
				SPFeatureDefinition.ValidatePath(this.FeatureXmlPath);
				int num = this.FeatureXmlPath.IndexOf("\\");
				if (num < 0 || num == 0)
				{
					throw new SPException(SPResource.GetString("SolutionFeatureManifestNeedsFeatureDir", new object[] { this.FeatureXmlPath }));
				}
				this.FeatureDir = this.FeatureXmlPath.Substring(0, num);
				this.FeatureXmlFilename = this.FeatureXmlPath.Substring(num + 1);
				this.Scope = SPFeatureScope.WebApplication;
				this.FeatureId = Guid.Empty;
			}

			// Token: 0x06005C00 RID: 23552 RVA: 0x002BEBB8 File Offset: 0x002BCDB8
			public void ProcessFeatureXml()
			{
				if (!this._parentPackage.FileExists(this.FeatureXmlPath))
				{
					throw new SPException(SPResource.GetString("FileNotFoundInPackage", new object[] { this.FeatureXmlPath }));
				}
				try
				{
					this._xdFeature = this._parentPackage.LoadFileAsXmlDocument(this.FeatureXmlPath);
				}
				catch (Exception ex)
				{
					throw new SPException(SPResource.GetString("FeatureManifestLoadError", new object[] { this.FeatureXmlPath }), ex);
				}
				XmlNode documentElement = this._xdFeature.DocumentElement;
				SPFeatureDefinition.GetFeatureIdAndScope(this.FeatureXmlPath, documentElement, out this.FeatureId, out this.Scope);
				if (this.FeatureId.Equals(this._parentPackage.SolutionId))
				{
					throw new SPException(SPResource.GetString("SolutionIdFeatureIdSame", new object[] { this.FeatureId, this.FeatureXmlPath }));
				}
				this._parentPackage.AddFeatureElements(documentElement, this.FeatureDir, this.FeatureXmlFilename, this.FeatureId);
			}

			// Token: 0x04003777 RID: 14199
			private SPSolutionPackage _parentPackage;

			// Token: 0x04003778 RID: 14200
			public string FeatureXmlPath;

			// Token: 0x04003779 RID: 14201
			public string FeatureXmlFilename;

			// Token: 0x0400377A RID: 14202
			public string FeatureDir;

			// Token: 0x0400377B RID: 14203
			public Guid FeatureId;

			// Token: 0x0400377C RID: 14204
			public SPFeatureScope Scope;

			// Token: 0x0400377D RID: 14205
			private XmlDocument _xdFeature;
		}

		// Token: 0x020008B4 RID: 2228
		internal class SolutionDependencies
		{
			// Token: 0x06005C01 RID: 23553 RVA: 0x002BECD4 File Offset: 0x002BCED4
			internal SolutionDependencies(Guid id, string title, string name, string url)
			{
				this.SolutionId = id;
				this.SolutionTitle = title;
				this.SolutionName = name;
				this.SolutionUrl = url;
			}

			// Token: 0x0400377E RID: 14206
			public Guid SolutionId;

			// Token: 0x0400377F RID: 14207
			public string SolutionTitle;

			// Token: 0x04003780 RID: 14208
			public string SolutionName;

			// Token: 0x04003781 RID: 14209
			public string SolutionUrl;
		}

		// Token: 0x020008B5 RID: 2229
		internal class SolutionFile
		{
			// Token: 0x170019C4 RID: 6596
			// (get) Token: 0x06005C02 RID: 23554 RVA: 0x002BECF9 File Offset: 0x002BCEF9
			// (set) Token: 0x06005C03 RID: 23555 RVA: 0x002BED01 File Offset: 0x002BCF01
			public SPSolutionPackage.SolutionFileType FileType
			{
				get
				{
					return this._fileType;
				}
				set
				{
					this._fileType = value;
				}
			}

			// Token: 0x170019C5 RID: 6597
			// (get) Token: 0x06005C04 RID: 23556 RVA: 0x002BED0A File Offset: 0x002BCF0A
			internal string FileName
			{
				get
				{
					return this.m_filename;
				}
			}

			// Token: 0x170019C6 RID: 6598
			// (get) Token: 0x06005C05 RID: 23557 RVA: 0x002BED12 File Offset: 0x002BCF12
			internal string FileDir
			{
				get
				{
					return this.m_filedir;
				}
			}

			// Token: 0x170019C7 RID: 6599
			// (get) Token: 0x06005C06 RID: 23558 RVA: 0x002BED1A File Offset: 0x002BCF1A
			internal SPSolutionPackage ParentPackage
			{
				get
				{
					return this._parentPackage;
				}
			}

			// Token: 0x170019C8 RID: 6600
			// (get) Token: 0x06005C07 RID: 23559 RVA: 0x002BED24 File Offset: 0x002BCF24
			public AssemblyName AssemblyName
			{
				get
				{
					if (this._assemblyName == null)
					{
						string text;
						if (string.IsNullOrEmpty(this.FileDir))
						{
							text = this.FileName;
						}
						else
						{
							text = Path.Combine(this.FileDir, this.FileName);
						}
						this._assemblyName = this._parentPackage.GetAssemblyName(text);
					}
					return this._assemblyName;
				}
			}

			// Token: 0x170019C9 RID: 6601
			// (get) Token: 0x06005C08 RID: 23560 RVA: 0x002BED7C File Offset: 0x002BCF7C
			public bool HasStrongName
			{
				get
				{
					AssemblyName assemblyName = this.AssemblyName;
					byte[] array;
					if ((assemblyName.Flags & AssemblyNameFlags.PublicKey) != AssemblyNameFlags.None)
					{
						array = assemblyName.GetPublicKey();
					}
					else
					{
						array = assemblyName.GetPublicKeyToken();
					}
					return array != null && array.Length > 0;
				}
			}

			// Token: 0x06005C09 RID: 23561 RVA: 0x002BEDB8 File Offset: 0x002BCFB8
			public SolutionFile(string name, string filedir, SPSolutionPackage package, SPSolutionPackage.SolutionFileType fileType)
			{
				this.m_filename = name;
				this.m_filedir = filedir;
				this._fileType = fileType;
				this._parentPackage = package;
				if (name.Length > 0 && fileType != SPSolutionPackage.SolutionFileType.SiteDefinitionTemplate)
				{
					if (!package.FileExists(filedir + "\\" + name))
					{
						string text;
						if (filedir.Length != 0)
						{
							text = filedir + "\\" + name;
						}
						else
						{
							text = name;
						}
						throw new SPException(SPResource.GetString("FileNotFoundInPackage", new object[] { text }));
					}
				}
				else
				{
					if (fileType != SPSolutionPackage.SolutionFileType.SiteDefinitionTemplate)
					{
						throw new SPException(SPResource.GetString("FileNotFoundInPackage", new object[] { filedir }));
					}
					if (!package.DirectoryExists(filedir))
					{
						throw new SPException(SPResource.GetString("DirectoryNotFoundInPackage", new object[] { filedir }));
					}
				}
			}

			// Token: 0x06005C0A RID: 23562 RVA: 0x002BEEA8 File Offset: 0x002BD0A8
			public void ValidateFeatureXmlFile(string rootTagElement)
			{
				string text = Path.Combine(this.FileDir, this.FileName);
				XmlTextReader xmlTextReader = this._parentPackage.LoadFileAsXmlTextReader(text);
				SPSolutionPackage.FeatureXmlValidationCallback featureXmlValidationCallback = new SPSolutionPackage.FeatureXmlValidationCallback(this.FileDir + "\\" + this.FileName, this.FeatureId);
				SPUtility.XsdValidateXml(xmlTextReader, this.FileName, this._parentPackage.DefaultFeatureAndElementsManifestXsd, rootTagElement, new ValidationEventHandler(featureXmlValidationCallback.XmlValidationCallBack));
			}

			// Token: 0x04003782 RID: 14210
			private SPSolutionPackage _parentPackage;

			// Token: 0x04003783 RID: 14211
			private AssemblyName _assemblyName;

			// Token: 0x04003784 RID: 14212
			private SPSolutionPackage.SolutionFileType _fileType;

			// Token: 0x04003785 RID: 14213
			public Guid FeatureId = Guid.Empty;

			// Token: 0x04003786 RID: 14214
			private string m_filedir = string.Empty;

			// Token: 0x04003787 RID: 14215
			private string m_filename = string.Empty;

			// Token: 0x04003788 RID: 14216
			public SPSolutionPackage.SolutionFile ParentFile;

			// Token: 0x04003789 RID: 14217
			public List<SPSolutionPackage.SafeControlEntry> SafeControlEntries;

			// Token: 0x0400378A RID: 14218
			public List<string> BindingRedirectOldVersions;
		}

		// Token: 0x020008B6 RID: 2230
		internal class FeatureXmlValidationCallback
		{
			// Token: 0x06005C0B RID: 23563 RVA: 0x002BEF1A File Offset: 0x002BD11A
			internal FeatureXmlValidationCallback(string filePathForErrorMessage, Guid featureId)
			{
				this.m_filePathForErrorMessage = filePathForErrorMessage;
				this.m_featureId = featureId;
			}

			// Token: 0x06005C0C RID: 23564 RVA: 0x002BEF30 File Offset: 0x002BD130
			internal void XmlValidationCallBack(object sender, ValidationEventArgs evtargs)
			{
				XmlSchemaException exception = evtargs.Exception;
				string text;
				if (exception != null)
				{
					if (Guid.Empty == this.m_featureId)
					{
						text = SPResource.GetString("FeatureFailedValidationWithDetailsNoId", new object[] { this.m_filePathForErrorMessage, exception.LineNumber, exception.LinePosition }) + ": " + evtargs.Message;
					}
					else
					{
						text = SPResource.GetString("FeatureFailedValidationWithDetails", new object[] { this.m_featureId, this.m_filePathForErrorMessage, exception.LineNumber, exception.LinePosition }) + ": " + evtargs.Message;
					}
				}
				else if (Guid.Empty == this.m_featureId)
				{
					text = SPResource.GetString("FeatureFailedValidationNoId", new object[] { this.m_filePathForErrorMessage }) + ": " + evtargs.Message;
				}
				else
				{
					text = SPResource.GetString("FeatureFailedValidation", new object[] { this.m_featureId, this.m_filePathForErrorMessage }) + ": " + evtargs.Message;
				}
				throw new SPException(text);
			}

			// Token: 0x0400378B RID: 14219
			private string m_filePathForErrorMessage;

			// Token: 0x0400378C RID: 14220
			private Guid m_featureId;
		}
	}
}
