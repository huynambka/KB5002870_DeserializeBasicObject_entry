using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal static class SPPackageFactory
{
	internal static SPPackage CreatePackage(Stream stream)
	{
		return CreatePackage(stream, extract: true);
	}

	internal static SPPackage CreatePackage(Stream stream, bool extract)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		ULS.SendTraceTag(1832285542u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: CreatePackage : creating a SPPackage.");
		using (new SPMonitoredScope("Creating an App Package"))
		{
			TemporaryDirectory temporaryDirectory = null;
			Package package = null;
			try
			{
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPPackageFactory), "AppLifecycleError_Common_FileSystem");
				temporaryDirectory = SPAppFileSystemUtility.ElevateToCreateAndEnsureTemporaryDirectory();
				ULS.SendTraceTag(1832285543u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: CreatePackage : temp directory for exploding the package is {0}.", temporaryDirectory.FullPath);
				string filePath = Path.Combine(temporaryDirectory.FullPath, "package.app");
				using (FileStream destination = SPAppFileSystemUtility.ElevateToCreateFile(filePath))
				{
					stream.CopyTo(destination);
				}
				int num = 0;
				package = SPAppFileSystemUtility.ElevateToReadPackage(filePath);
				SPAppInstanceErrorTracker.PopErrorContext();
				int num2 = package.GetParts().Count();
				int num3 = package.GetRelationships().Count();
				SPUserEngagement.WriteLog("AppLifeCycleCreatePackage");
				ULS.SendTraceTag(316416u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Packaging: CreatePackage: There are {0} parts in the package.  There are {1} package-part relationships in the package.", num2, num3);
				if (num2 > 1000)
				{
					SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPPackageFactory), "AppLifecycleError_AppPackageValidation");
					throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageTooManyParts", 1000, num2));
				}
				PackageRelationshipCollection relationshipsByType = package.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/package-manifest");
				num = relationshipsByType.Count();
				if (num == 1)
				{
					return CreateAppPackage(package, temporaryDirectory, extract);
				}
				ULS.SendTraceTag(1836136309u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App Packaging: CreatePackage: There was not exactly one app manifest defined in the package. Expected: {0}, Actual: {1}", 1, num);
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPPackageFactory), "AppLifecycleError_AppPackageValidation");
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentCulture, "WrongNumberofRelationshipType", "http://schemas.microsoft.com/sharepoint/2012/app/relationships/package-manifest", 1, num));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1832285545u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App Packaging: CreatePackage: Unexpected exception: {0}", ex);
				package?.Close();
				if (temporaryDirectory != null)
				{
					SPAppFileSystemUtility.ElevateToDisposeTempDir(temporaryDirectory);
				}
				throw;
			}
		}
	}

	private static SPAppPackage CreateAppPackage(Package opcPackage, TemporaryDirectory tempDir, bool extract)
	{
		string text = Path.Combine(tempDir.FullPath, "extract");
		PackageRelationship packageToManifestRelationship = GetPackageToManifestRelationship(opcPackage);
		if (packageToManifestRelationship.TargetMode != TargetMode.Internal)
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPPackageFactory), "AppLifecycleError_AppPackageValidation");
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "WrongAppRelationshipTargetMode", packageToManifestRelationship.TargetMode, packageToManifestRelationship.RelationshipType));
		}
		PackagePart packagePart = null;
		try
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPPackageFactory), "AppLifecycleError_AppPackageValidation");
			packagePart = opcPackage.GetPart(packageToManifestRelationship.TargetUri);
			SPAppInstanceErrorTracker.PopErrorContext();
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1053068u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPPackageFactory: Caught exception '{0}'. Rethrowing AppPackageValidationException", ex.ToString());
			AppPackageValidationException ex2 = new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageValidationFailed"), ex);
			throw ex2;
		}
		catch (InvalidOperationException ex3)
		{
			ULS.SendTraceTag(1053069u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPPackageFactory: Caught exception '{0}'. Rethrowing AppPackageValidationException", ex3.ToString());
			AppPackageValidationException ex4 = new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageValidationFailed"), ex3);
			throw ex4;
		}
		SPAppManifest sPAppManifest = SPAppManifest.Create(packagePart);
		if (extract)
		{
			sPAppManifest.Extract(text);
		}
		List<SPAppPart> appParts = SPAppPartFactory.CreateAppParts(opcPackage, sPAppManifest, packagePart, text, extract);
		return new SPAppPackage(opcPackage, sPAppManifest, appParts, tempDir, "package.app", validate: true);
	}

	private static PackageRelationship GetPackageToManifestRelationship(Package package)
	{
		PackageRelationshipCollection relationshipsByType = package.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/package-manifest");
		return relationshipsByType.First();
	}
}
