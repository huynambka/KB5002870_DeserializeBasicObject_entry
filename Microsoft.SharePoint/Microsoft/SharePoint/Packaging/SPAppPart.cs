using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging.Validators;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D8C RID: 7564
	internal abstract class SPAppPart
	{
		// Token: 0x06012ABC RID: 76476 RVA: 0x00726318 File Offset: 0x00724518
		internal SPAppPart(PackagePart part)
		{
			if (part == null)
			{
				throw new ArgumentNullException("part");
			}
			this.basePart = part;
			this.pathUri = part.Uri;
			this.isExternal = false;
			this.isExtracted = false;
			this.extractedBasePartFilePath = null;
			this.ParseConfiguration();
			this.PopulateDependencies(part);
		}

		// Token: 0x06012ABD RID: 76477 RVA: 0x0072637A File Offset: 0x0072457A
		internal byte[] GetPartFingerprint()
		{
			if (this.partFingerprint == null)
			{
				this.partFingerprint = this.CalculatePartFingerprint();
			}
			return (byte[])this.partFingerprint.Clone();
		}

		// Token: 0x06012ABE RID: 76478 RVA: 0x007263A0 File Offset: 0x007245A0
		protected virtual byte[] CalculatePartFingerprint()
		{
			return SPAppPart.ComputeHash(this.basePart);
		}

		// Token: 0x06012ABF RID: 76479 RVA: 0x007263B0 File Offset: 0x007245B0
		protected static byte[] ComputeHash(PackagePart part)
		{
			byte[] array;
			using (HashAlgorithm hashAlgorithm = new SHA512Managed())
			{
				array = hashAlgorithm.ComputeHash(part.GetStream());
			}
			return array;
		}

		// Token: 0x17005A8D RID: 23181
		// (get) Token: 0x06012AC0 RID: 76480 RVA: 0x007263F0 File Offset: 0x007245F0
		// (set) Token: 0x06012AC1 RID: 76481 RVA: 0x007263F8 File Offset: 0x007245F8
		internal Guid AppPartId { get; private set; }

		// Token: 0x17005A8E RID: 23182
		// (get) Token: 0x06012AC2 RID: 76482 RVA: 0x00726401 File Offset: 0x00724601
		// (set) Token: 0x06012AC3 RID: 76483 RVA: 0x00726409 File Offset: 0x00724609
		internal SPAppDeploymentGroup DeploymentGroup { get; set; }

		// Token: 0x17005A8F RID: 23183
		// (get) Token: 0x06012AC4 RID: 76484 RVA: 0x00726412 File Offset: 0x00724612
		// (set) Token: 0x06012AC5 RID: 76485 RVA: 0x0072641A File Offset: 0x0072461A
		internal SPAppPackage AppPackage { get; set; }

		// Token: 0x17005A90 RID: 23184
		// (get) Token: 0x06012AC6 RID: 76486 RVA: 0x00726423 File Offset: 0x00724623
		internal ValidationErrorContext ErrorContext
		{
			get
			{
				return this.errorContext;
			}
		}

		// Token: 0x17005A91 RID: 23185
		// (get) Token: 0x06012AC7 RID: 76487 RVA: 0x0072642B File Offset: 0x0072462B
		internal XElement ConfigSettings
		{
			get
			{
				return this.configSettings;
			}
		}

		// Token: 0x17005A92 RID: 23186
		// (get) Token: 0x06012AC8 RID: 76488 RVA: 0x00726433 File Offset: 0x00724633
		internal PackagePart BasePart
		{
			get
			{
				return this.basePart;
			}
		}

		// Token: 0x06012AC9 RID: 76489 RVA: 0x0072643C File Offset: 0x0072463C
		internal virtual void Extract(string baseExtractDir)
		{
			if (string.IsNullOrEmpty(baseExtractDir))
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "baseExtractDir" }));
			}
			if (!this.IsExtracted)
			{
				this.Extract(this.basePart, baseExtractDir);
			}
		}

		// Token: 0x06012ACA RID: 76490 RVA: 0x0072648B File Offset: 0x0072468B
		internal Stream GetStream()
		{
			return this.basePart.GetStream();
		}

		// Token: 0x17005A93 RID: 23187
		// (get) Token: 0x06012ACB RID: 76491 RVA: 0x00726498 File Offset: 0x00724698
		internal bool HasValidationErrors
		{
			get
			{
				return this.ErrorContext != null && this.ErrorContext.ErrorMessageCount > 0;
			}
		}

		// Token: 0x17005A94 RID: 23188
		// (get) Token: 0x06012ACC RID: 76492 RVA: 0x007264B5 File Offset: 0x007246B5
		internal IEnumerable<Tuple<Uri, string>> IncomingDependencies
		{
			get
			{
				return this.incomingDependencies;
			}
		}

		// Token: 0x17005A95 RID: 23189
		// (get) Token: 0x06012ACD RID: 76493 RVA: 0x007264BD File Offset: 0x007246BD
		internal bool IsExternal
		{
			get
			{
				return this.isExternal;
			}
		}

		// Token: 0x17005A96 RID: 23190
		// (get) Token: 0x06012ACE RID: 76494 RVA: 0x007264C5 File Offset: 0x007246C5
		internal bool IsExtracted
		{
			get
			{
				return this.isExtracted;
			}
		}

		// Token: 0x17005A97 RID: 23191
		// (get) Token: 0x06012ACF RID: 76495
		internal abstract string ManifestRelationshipType { get; }

		// Token: 0x17005A98 RID: 23192
		// (get) Token: 0x06012AD0 RID: 76496 RVA: 0x007264CD File Offset: 0x007246CD
		internal Uri PathUri
		{
			get
			{
				return this.pathUri;
			}
		}

		// Token: 0x17005A99 RID: 23193
		// (get) Token: 0x06012AD1 RID: 76497
		protected abstract IEnumerable<IAppPartValidator> Validators { get; }

		// Token: 0x06012AD2 RID: 76498 RVA: 0x007264D8 File Offset: 0x007246D8
		internal void Validate()
		{
			bool flag = true;
			foreach (IAppPartValidator appPartValidator in SPAppPart.GenericAppPartValidators)
			{
				string[] array = null;
				flag &= appPartValidator.IsValid(this, out array);
				if (!flag && array != null)
				{
					this.AddMessagesToErrorContext(array);
				}
			}
			foreach (IAppPartValidator appPartValidator2 in this.Validators)
			{
				string[] array2 = null;
				flag &= appPartValidator2.IsValid(this, out array2);
				if (!flag && array2 != null)
				{
					this.AddMessagesToErrorContext(array2);
				}
			}
			if (this.HasValidationErrors)
			{
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageValidationFailed", new object[] { this.configPart.Uri }), null, this.ErrorContext);
			}
		}

		// Token: 0x06012AD3 RID: 76499 RVA: 0x007265D4 File Offset: 0x007247D4
		private void Extract(PackagePart part, string extractDir)
		{
			this.extractedBasePartFilePath = SPPackageUtility.ExtractPart(part, extractDir);
			this.isExtracted = true;
		}

		// Token: 0x06012AD4 RID: 76500 RVA: 0x00726720 File Offset: 0x00724920
		private void ParseConfiguration()
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				this.configPart = SPPackageUtility.GetTargetPartOfRelationship(this.basePart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration", true);
				ULS.SendTraceTag(787400U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Parsing app part config file '{0}'.", new object[] { this.configPart.Uri });
				XmlReaderSettings xmlReaderSettings = this.CreateXmlReaderSettings(SPUtility.GetVersionedGenericSetupPath("template\\xml\\apppartconfig.xsd", 15));
				using (XmlReader xmlReader = XmlReader.Create(this.configPart.GetStream(), xmlReaderSettings))
				{
					XDocument xdocument = this.LoadConfigXml(xmlReader);
					if (this.HasValidationErrors)
					{
						throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPartConfigValidationErrors", new object[] { this.configPart.Uri }), null, this.ErrorContext);
					}
					XElement xelement = xdocument.Element("{http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration}AppPartConfig");
					XElement xelement2 = xelement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration}Id");
					string value = xelement2.Value;
					Guid empty = Guid.Empty;
					Guid.TryParse(value, out empty);
					this.AppPartId = empty;
					this.configSettings = xelement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration}Settings");
				}
			});
		}

		// Token: 0x06012AD5 RID: 76501 RVA: 0x00726734 File Offset: 0x00724934
		private XDocument LoadConfigXml(XmlReader reader)
		{
			XDocument xdocument = null;
			try
			{
				xdocument = XDocument.Load(reader);
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(787406U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "App Packaging: XMLException was thrown during App Part config validation: {0}", new object[] { ex.ToString() });
				this.AddMessageToErrorContext(ex.Message);
			}
			if (xdocument != null)
			{
				if (!string.Equals(xdocument.Root.Name.NamespaceName, "http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(787407U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The Part configuration file '{0}' does not contain the proper namespace. Expected: '{1}'. Actual: '{2}'.", new object[]
					{
						this.PathUri,
						"http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration",
						xdocument.Root.Name.NamespaceName
					});
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPartConfigWrongNamespace", new object[]
					{
						this.PathUri,
						"http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration",
						xdocument.Root.Name.NamespaceName
					});
					this.AddMessageToErrorContext(@string);
				}
				if (!string.Equals(xdocument.Root.Name.LocalName, "AppPartConfig", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(787408U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The Part configuration file '{0}' does not contain the proper root node name. Expected: '{1}'. Actual: '{2}'.", new object[]
					{
						this.PathUri,
						"AppPartConfig",
						xdocument.Root.Name.LocalName
					});
					string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPartConfigWrongRootNodeName", new object[]
					{
						this.PathUri,
						"AppPartConfig",
						xdocument.Root.Name.LocalName
					});
					this.AddMessageToErrorContext(string2);
				}
			}
			return xdocument;
		}

		// Token: 0x06012AD6 RID: 76502 RVA: 0x007268FC File Offset: 0x00724AFC
		private void PopulateDependencies(PackagePart part)
		{
			this.PopulateDependencies(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/connectionstring");
			this.PopulateDependencies(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/searchconfigdependency");
		}

		// Token: 0x06012AD7 RID: 76503 RVA: 0x00726918 File Offset: 0x00724B18
		private void PopulateDependencies(PackagePart part, string relationshipType)
		{
			PackageRelationshipCollection relationshipsByType = part.GetRelationshipsByType(relationshipType);
			foreach (PackageRelationship packageRelationship in relationshipsByType)
			{
				if (packageRelationship.TargetMode != TargetMode.External)
				{
					this.incomingDependencies.Add(new Tuple<Uri, string>(packageRelationship.TargetUri, relationshipType));
				}
			}
		}

		// Token: 0x06012AD8 RID: 76504 RVA: 0x00726984 File Offset: 0x00724B84
		private XmlReaderSettings CreateXmlReaderSettings(string xsdFilePath)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration", xsdFilePath);
			xmlReaderSettings.ValidationEventHandler += this.ValidationHandler;
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			return xmlReaderSettings;
		}

		// Token: 0x06012AD9 RID: 76505 RVA: 0x007269D8 File Offset: 0x00724BD8
		private void ValidationHandler(object sender, ValidationEventArgs e)
		{
			XmlSchemaException exception = e.Exception;
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppXmlValidationError", new object[] { exception.Message, exception.LineNumber, exception.LinePosition });
			ULS.SendTraceTag(787411U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: App Part Config XML: Validation error thrown: {0}", new object[] { @string });
			this.AddMessageToErrorContext(@string);
		}

		// Token: 0x06012ADA RID: 76506 RVA: 0x00726A52 File Offset: 0x00724C52
		private void AddMessageToErrorContext(string message)
		{
			if (this.errorContext == null)
			{
				this.errorContext = new ValidationErrorContext();
			}
			this.errorContext.AddErrorMessage(message);
		}

		// Token: 0x06012ADB RID: 76507 RVA: 0x00726A73 File Offset: 0x00724C73
		private void AddMessagesToErrorContext(string[] messages)
		{
			if (this.errorContext == null)
			{
				this.errorContext = new ValidationErrorContext();
			}
			this.errorContext.AddErrorMessages(messages);
		}

		// Token: 0x0400C523 RID: 50467
		protected PackagePart basePart;

		// Token: 0x0400C524 RID: 50468
		private PackagePart configPart;

		// Token: 0x0400C525 RID: 50469
		private Uri pathUri;

		// Token: 0x0400C526 RID: 50470
		private bool isExternal;

		// Token: 0x0400C527 RID: 50471
		private ValidationErrorContext errorContext;

		// Token: 0x0400C528 RID: 50472
		private byte[] partFingerprint;

		// Token: 0x0400C529 RID: 50473
		private XElement configSettings;

		// Token: 0x0400C52A RID: 50474
		protected string extractedBasePartFilePath;

		// Token: 0x0400C52B RID: 50475
		protected bool isExtracted;

		// Token: 0x0400C52C RID: 50476
		private List<Tuple<Uri, string>> incomingDependencies = new List<Tuple<Uri, string>>(4);

		// Token: 0x0400C52D RID: 50477
		private static IEnumerable<IAppPartValidator> GenericAppPartValidators = new IAppPartValidator[]
		{
			new SPGenericAppPartValidator()
		};
	}
}
