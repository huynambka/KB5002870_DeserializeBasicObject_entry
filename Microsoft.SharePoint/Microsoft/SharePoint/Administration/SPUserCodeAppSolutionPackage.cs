using System;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A45 RID: 2629
	internal class SPUserCodeAppSolutionPackage : SPUserCodeSolutionPackage
	{
		// Token: 0x06006DD1 RID: 28113 RVA: 0x00337054 File Offset: 0x00335254
		internal SPUserCodeAppSolutionPackage(string name, string solutionHash, string cabDir, string tempDir)
			: base(null, name, solutionHash, cabDir, tempDir, null)
		{
		}

		// Token: 0x17001F1B RID: 7963
		// (get) Token: 0x06006DD2 RID: 28114 RVA: 0x00337088 File Offset: 0x00335288
		internal override string DefaultFeatureAndElementsManifestXsd
		{
			get
			{
				return this.validationXsdPath;
			}
		}

		// Token: 0x06006DD3 RID: 28115 RVA: 0x00337090 File Offset: 0x00335290
		protected override void ValidateSolutionManifest()
		{
			XmlTextReader xmlTextReader = this.LoadFileAsXmlTextReader("manifest.xml");
			SPUtility.XsdValidateXml(xmlTextReader, "manifest.xml", this.validationXsdPath, "Solution", new ValidationEventHandler(this.SPUserCodeAppSolutionCallBack));
		}

		// Token: 0x06006DD4 RID: 28116 RVA: 0x003370CC File Offset: 0x003352CC
		private void SPUserCodeAppSolutionCallBack(object sender, ValidationEventArgs evtargs)
		{
			XmlSchemaException exception = evtargs.Exception;
			string failureMessageFromException = SPUserCodeAppSolutionPackage.GetFailureMessageFromException(exception, this.SolutionId, evtargs);
			throw new AppPackageValidationException(failureMessageFromException, exception);
		}

		// Token: 0x06006DD5 RID: 28117 RVA: 0x003370F8 File Offset: 0x003352F8
		internal static string GetFailureMessageFromException(XmlSchemaException schmex, Guid solutionId, ValidationEventArgs evtargs)
		{
			if (schmex != null)
			{
				return SPResource.GetString(CultureInfo.CurrentCulture, "SandBoxedSolutionManifestFailedValidationWithDetails", new object[] { solutionId, "manifest.xml", schmex.LineNumber, schmex.LinePosition }) + ": " + evtargs.Message;
			}
			return SPResource.GetString(CultureInfo.CurrentCulture, "SolutionManifestFailedValidation", new object[] { solutionId, "manifest.xml" }) + ": " + evtargs.Message;
		}

		// Token: 0x06006DD6 RID: 28118 RVA: 0x00337198 File Offset: 0x00335398
		internal static SPUserCodeAppSolutionPackage Create(SPRequest request, string name, string signature, string cabFilePath, string tempPath)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (string.IsNullOrEmpty(signature))
			{
				throw new ArgumentNullException("signature");
			}
			if (string.IsNullOrEmpty(cabFilePath))
			{
				throw new ArgumentNullException("cabFilePath");
			}
			if (string.IsNullOrEmpty(tempPath))
			{
				throw new ArgumentNullException("tempPath");
			}
			SPUserCodeAppSolutionPackage spuserCodeAppSolutionPackage = null;
			try
			{
				string text = SPSolutionLanguagePack.ExtractCab(request, cabFilePath, tempPath);
				spuserCodeAppSolutionPackage = new SPUserCodeAppSolutionPackage(name, signature, text, tempPath);
				spuserCodeAppSolutionPackage.Load();
			}
			catch
			{
				if (spuserCodeAppSolutionPackage != null)
				{
					spuserCodeAppSolutionPackage.CloseTempDirectory(false);
				}
				SPSolutionLanguagePack.DeleteTempDir(tempPath);
				throw;
			}
			return spuserCodeAppSolutionPackage;
		}

		// Token: 0x17001F1C RID: 7964
		// (get) Token: 0x06006DD7 RID: 28119 RVA: 0x00337238 File Offset: 0x00335438
		internal override bool ValidAtWebScope
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001F1D RID: 7965
		// (get) Token: 0x06006DD8 RID: 28120 RVA: 0x0033723B File Offset: 0x0033543B
		internal override bool ValidAtSiteScope
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400404B RID: 16459
		private string validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\appsolution.xsd", 15);
	}
}
