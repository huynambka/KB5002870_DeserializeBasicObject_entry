using System;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPUserCodeAppSolutionPackage : SPUserCodeSolutionPackage
{
	private string validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\appsolution.xsd", 15);

	internal override string DefaultFeatureAndElementsManifestXsd => validationXsdPath;

	internal override bool ValidAtWebScope => true;

	internal override bool ValidAtSiteScope => false;

	internal SPUserCodeAppSolutionPackage(string name, string solutionHash, string cabDir, string tempDir)
		: base(null, name, solutionHash, cabDir, tempDir, null)
	{
	}

	protected override void ValidateSolutionManifest()
	{
		XmlTextReader xmlStreamReader = LoadFileAsXmlTextReader("manifest.xml");
		SPUtility.XsdValidateXml(xmlStreamReader, "manifest.xml", validationXsdPath, "Solution", SPUserCodeAppSolutionCallBack);
	}

	private void SPUserCodeAppSolutionCallBack(object sender, ValidationEventArgs evtargs)
	{
		XmlSchemaException exception = evtargs.Exception;
		string failureMessageFromException = GetFailureMessageFromException(exception, SolutionId, evtargs);
		throw new AppPackageValidationException(failureMessageFromException, exception);
	}

	internal static string GetFailureMessageFromException(XmlSchemaException schmex, Guid solutionId, ValidationEventArgs evtargs)
	{
		if (schmex != null)
		{
			return SPResource.GetString(CultureInfo.CurrentCulture, "SandBoxedSolutionManifestFailedValidationWithDetails", solutionId, "manifest.xml", schmex.LineNumber, schmex.LinePosition) + ": " + evtargs.Message;
		}
		return SPResource.GetString(CultureInfo.CurrentCulture, "SolutionManifestFailedValidation", solutionId, "manifest.xml") + ": " + evtargs.Message;
	}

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
		SPUserCodeAppSolutionPackage sPUserCodeAppSolutionPackage = null;
		try
		{
			string cabDir = SPSolutionLanguagePack.ExtractCab(request, cabFilePath, tempPath);
			sPUserCodeAppSolutionPackage = new SPUserCodeAppSolutionPackage(name, signature, cabDir, tempPath);
			sPUserCodeAppSolutionPackage.Load();
			return sPUserCodeAppSolutionPackage;
		}
		catch
		{
			sPUserCodeAppSolutionPackage?.CloseTempDirectory(delete: false);
			SPSolutionLanguagePack.DeleteTempDir(tempPath);
			throw;
		}
	}
}
