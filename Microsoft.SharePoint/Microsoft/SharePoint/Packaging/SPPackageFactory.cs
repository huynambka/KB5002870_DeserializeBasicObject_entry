using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D5C RID: 7516
	internal static class SPPackageFactory
	{
		// Token: 0x06012969 RID: 76137 RVA: 0x00721FB7 File Offset: 0x007201B7
		internal static SPPackage CreatePackage(Stream stream)
		{
			return SPPackageFactory.CreatePackage(stream, true);
		}

		// Token: 0x0601296A RID: 76138 RVA: 0x00721FC0 File Offset: 0x007201C0
		internal static SPPackage CreatePackage(Stream stream, bool extract)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			ULS.SendTraceTag(1832285542U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: CreatePackage : creating a SPPackage.");
			SPPackage sppackage;
			using (new SPMonitoredScope("Creating an App Package"))
			{
				TemporaryDirectory temporaryDirectory = null;
				Package package = null;
				try
				{
					SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPPackageFactory), "AppLifecycleError_Common_FileSystem");
					temporaryDirectory = SPAppFileSystemUtility.ElevateToCreateAndEnsureTemporaryDirectory();
					ULS.SendTraceTag(1832285543U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: CreatePackage : temp directory for exploding the package is {0}.", new object[] { temporaryDirectory.FullPath });
					string text = Path.Combine(temporaryDirectory.FullPath, "package.app");
					using (FileStream fileStream = SPAppFileSystemUtility.ElevateToCreateFile(text))
					{
						stream.CopyTo(fileStream);
					}
					package = SPAppFileSystemUtility.ElevateToReadPackage(text);
					SPAppInstanceErrorTracker.PopErrorContext();
					int num = package.GetParts().Count<PackagePart>();
					int num2 = package.GetRelationships().Count<PackageRelationship>();
					SPUserEngagement.WriteLog("AppLifeCycleCreatePackage", null);
					ULS.SendTraceTag(316416U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Packaging: CreatePackage: There are {0} parts in the package.  There are {1} package-part relationships in the package.", new object[] { num, num2 });
					if (num > 1000)
					{
						SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPPackageFactory), "AppLifecycleError_AppPackageValidation");
						throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageTooManyParts", new object[] { 1000, num }));
					}
					PackageRelationshipCollection relationshipsByType = package.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/package-manifest");
					int num3 = relationshipsByType.Count<PackageRelationship>();
					if (num3 != 1)
					{
						ULS.SendTraceTag(1836136309U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App Packaging: CreatePackage: There was not exactly one app manifest defined in the package. Expected: {0}, Actual: {1}", new object[] { 1, num3 });
						SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPPackageFactory), "AppLifecycleError_AppPackageValidation");
						throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentCulture, "WrongNumberofRelationshipType", new object[] { "http://schemas.microsoft.com/sharepoint/2012/app/relationships/package-manifest", 1, num3 }));
					}
					sppackage = SPPackageFactory.CreateAppPackage(package, temporaryDirectory, extract);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1832285545U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App Packaging: CreatePackage: Unexpected exception: {0}", new object[] { ex });
					if (package != null)
					{
						package.Close();
					}
					if (temporaryDirectory != null)
					{
						SPAppFileSystemUtility.ElevateToDisposeTempDir(temporaryDirectory);
					}
					throw;
				}
			}
			return sppackage;
		}

		// Token: 0x0601296B RID: 76139 RVA: 0x00722278 File Offset: 0x00720478
		private static SPAppPackage CreateAppPackage(Package opcPackage, TemporaryDirectory tempDir, bool extract)
		{
			string text = Path.Combine(tempDir.FullPath, "extract");
			PackageRelationship packageToManifestRelationship = SPPackageFactory.GetPackageToManifestRelationship(opcPackage);
			if (packageToManifestRelationship.TargetMode != TargetMode.Internal)
			{
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPPackageFactory), "AppLifecycleError_AppPackageValidation");
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "WrongAppRelationshipTargetMode", new object[] { packageToManifestRelationship.TargetMode, packageToManifestRelationship.RelationshipType }));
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
				ULS.SendTraceTag(1053068U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPPackageFactory: Caught exception '{0}'. Rethrowing AppPackageValidationException", new object[] { ex.ToString() });
				AppPackageValidationException ex2 = new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageValidationFailed", new object[0]), ex);
				throw ex2;
			}
			catch (InvalidOperationException ex3)
			{
				ULS.SendTraceTag(1053069U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPPackageFactory: Caught exception '{0}'. Rethrowing AppPackageValidationException", new object[] { ex3.ToString() });
				AppPackageValidationException ex4 = new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageValidationFailed", new object[0]), ex3);
				throw ex4;
			}
			SPAppManifest spappManifest = SPAppManifest.Create(packagePart);
			if (extract)
			{
				spappManifest.Extract(text);
			}
			List<SPAppPart> list = SPAppPartFactory.CreateAppParts(opcPackage, spappManifest, packagePart, text, extract);
			return new SPAppPackage(opcPackage, spappManifest, list, tempDir, "package.app", true);
		}

		// Token: 0x0601296C RID: 76140 RVA: 0x00722408 File Offset: 0x00720608
		private static PackageRelationship GetPackageToManifestRelationship(Package package)
		{
			PackageRelationshipCollection relationshipsByType = package.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/package-manifest");
			return relationshipsByType.First<PackageRelationship>();
		}
	}
}
