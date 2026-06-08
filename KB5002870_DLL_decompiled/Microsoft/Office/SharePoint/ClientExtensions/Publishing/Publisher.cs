using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class Publisher
{
	private SPDocumentLibrary publishDocLib;

	private SPDocumentLibrary srcDocLib;

	private string slnName;

	private string slnId;

	private Version slnVersion;

	private Version clientVersion;

	private SolutionUpdateConfiguration solutuionUpdateConfiguration;

	private string publishSrcDocLibUrl;

	private string publishSiteUrl;

	private Dictionary<string, EntryPoints> epsDictionary = new Dictionary<string, EntryPoints>();

	private Dictionary<string, OfficeAddIn> addinDictionary = new Dictionary<string, OfficeAddIn>();

	private LogPublishingProgress logPublishingProgress;

	internal int AddinCount => addinDictionary.Count;

	internal SolutionUpdateConfiguration UpdateConfiguration
	{
		get
		{
			return solutuionUpdateConfiguration;
		}
		set
		{
			solutuionUpdateConfiguration = value;
		}
	}

	internal Publisher()
	{
	}

	internal Publisher(Version clientVersion)
	{
		this.clientVersion = clientVersion;
	}

	internal Publisher(string webUrl, string srcDocLibRelativeUrl, string solutionName, string solutionId, Version version, Version clientVersion)
	{
		if (string.IsNullOrEmpty(webUrl))
		{
			throw new ArgumentException("webUrl");
		}
		if (string.IsNullOrEmpty(srcDocLibRelativeUrl))
		{
			throw new ArgumentException("srcDocLibRelativeUrl");
		}
		if (string.IsNullOrEmpty(solutionName))
		{
			throw new ArgumentException("solutionName");
		}
		if (string.IsNullOrEmpty(solutionId))
		{
			throw new ArgumentException("solutionId");
		}
		slnName = solutionName;
		slnId = solutionId;
		slnVersion = version;
		solutuionUpdateConfiguration = new SolutionUpdateConfiguration(enabled: true, 7, IntervalUnit.days);
		publishSrcDocLibUrl = srcDocLibRelativeUrl;
		publishSiteUrl = webUrl;
		this.clientVersion = clientVersion;
	}

	private void RetrieveSrcAndPublishDocLibs(SPWeb web, string srcDocLibUrl, string publishDocLibUrl)
	{
		try
		{
			ref SPDocumentLibrary reference = ref srcDocLib;
			SPList list = web.GetList(SPUrlUtility.CombineUrl(web.RootFolder.ServerRelativeUrl, srcDocLibUrl));
			reference = (SPDocumentLibrary)(object)((list is SPDocumentLibrary) ? list : null);
		}
		catch (Exception innerException)
		{
			throw new PublishException(Resources.ResourceManager.GetString("PublishingSrcLibraryMissing"), innerException);
		}
		if (srcDocLib == null)
		{
			throw new PublishException(Resources.ResourceManager.GetString("PublishingSrcLibraryMissing"));
		}
		try
		{
			ref SPDocumentLibrary reference2 = ref publishDocLib;
			SPList list2 = web.GetList(SPUrlUtility.CombineUrl(web.RootFolder.ServerRelativeUrl, publishDocLibUrl));
			reference2 = (SPDocumentLibrary)(object)((list2 is SPDocumentLibrary) ? list2 : null);
		}
		catch (Exception innerException2)
		{
			throw new PublishException(Resources.ResourceManager.GetString("PublishingPublishedClientExtensionsLibraryMissing"), innerException2);
		}
		if (publishDocLib == null)
		{
			throw new PublishException(Resources.ResourceManager.GetString("PublishingTargetLibraryMissing"));
		}
		if (((SPList)publishDocLib).ID == ((SPList)srcDocLib).ID)
		{
			throw new PublishException(Resources.ResourceManager.GetString("PublishingTargetLibSameAsSrcLib"));
		}
	}

	internal string PublishSolution(X509Certificate2 certificate, string targetDocLibRelativeUrl, LogPublishingProgress logPublishing)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		string empty = string.Empty;
		logPublishingProgress = logPublishing;
		try
		{
			if (string.IsNullOrEmpty(targetDocLibRelativeUrl))
			{
				throw new ArgumentNullException("targetDocLibUrl");
			}
			if (string.IsNullOrEmpty(publishSrcDocLibUrl))
			{
				throw new ArgumentNullException("srcDocLibRelativeUrl");
			}
			SPSite val = new SPSite(publishSiteUrl);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					if (!LobiServerUtils.CheckMossInstallation() || !LobiServerUtils.IsFeatureEnabled(val2, Constants.SimpleSolutionFeatureGuid))
					{
						throw new PublishException(Resources.GetVersionedString15("PublishingPublishSupportedOnlyOnMOSSEnterprise"));
					}
					RetrieveSrcAndPublishDocLibs(val2, publishSrcDocLibUrl, targetDocLibRelativeUrl);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			LobiServerUtils.CheckTimeBomb();
			if (!CheckIsCustomSolution())
			{
				string message = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("PublishingNonCustomSolution"), new object[1] { ((SPList)srcDocLib).Title });
				if (logPublishingProgress != null)
				{
					logPublishingProgress(LoggingCategory.Informational, message);
				}
				throw new PublishException(message);
			}
			if (slnVersion == null)
			{
				slnVersion = GetVersion(publishDocLib);
			}
			Version version = new Version(slnVersion.Major, slnVersion.Minor, slnVersion.Build, slnVersion.Revision + 1);
			UpdateVersion(publishDocLib, version);
			if (logPublishingProgress != null)
			{
				logPublishingProgress(LoggingCategory.Informational, Resources.ResourceManager.GetString("PublishingGettingSoulutionArtifacts"));
			}
			SPFolder solutionFolder = null;
			SPFolder solutionVersionFolder = null;
			CreateSolutionFoldersCopySolutionData(slnName, slnVersion.ToString(), out solutionFolder, out solutionVersionFolder);
			Mage mage = new Mage(solutionFolder, solutionVersionFolder, clientVersion);
			mage.ApplicationName = slnName;
			mage.Version = slnVersion;
			PostActionData postActionData = new PostActionData(slnId);
			postActionData.IsSolution = true;
			if (solutuionUpdateConfiguration != null)
			{
				postActionData.UpdateConfiguration = solutuionUpdateConfiguration;
			}
			PostAction postAction = new PostAction(GetEntryPointForPostAction(PostActionType.Soltuion, clientVersion), postActionData.ToXml());
			mage.VstaManifest.PostActions.Add(postAction);
			if (epsDictionary.Count == 0)
			{
				mage.VstaManifest.EntryPointsCollection.Add(GetDummyAddInEntryPoints(clientVersion));
				OfficeAddIn addIn = new OfficeAddIn(Constants.OfficeApplicationNames[0], "OutlookAddIn1", "OutlookAddIn1", "OutlookAddIn1", 2);
				mage.VstaManifest.Customizations.Add(new OfficeApplicationManifest(addIn));
			}
			else
			{
				foreach (EntryPoints value in epsDictionary.Values)
				{
					mage.VstaManifest.EntryPointsCollection.Add(value);
				}
				foreach (OfficeAddIn value2 in addinDictionary.Values)
				{
					mage.VstaManifest.Customizations.Add(new OfficeApplicationManifest(value2));
				}
			}
			if (logPublishingProgress != null)
			{
				logPublishingProgress(LoggingCategory.Informational, Resources.ResourceManager.GetString("PublishingRegularProgress"));
			}
			empty = mage.GenerateManifests(certificate);
			if (logPublishingProgress != null)
			{
				logPublishingProgress(LoggingCategory.Informational, string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("PublishingManifestAndPackageGenerated"), new object[1] { slnName }));
			}
			return empty;
		}
		catch (Exception ex)
		{
			if (logPublishingProgress != null)
			{
				logPublishingProgress(LoggingCategory.FatalError, string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("PublishingPublishFailedWithReason"), new object[2] { slnName, ex.Message }));
			}
			if (ex is PublishException)
			{
				throw;
			}
			throw new PublishException(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("PublishingPublishFailedWithReason"), new object[2] { slnName, ex.Message }), ex);
		}
	}

	internal PackageInfo PublishSimpleSolution(string webUrl, Guid listId, LogPublishingProgress logPublishing)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPList theList = null;
		PackageInfo packageInfo = null;
		logPublishingProgress = logPublishing;
		if (webUrl == null)
		{
			throw new ArgumentNullException("webUrl");
		}
		if (string.IsNullOrEmpty(webUrl))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("PublishingInvalidWebUrl"), "webUrl");
		}
		SPMonitoredScope val2 = new SPMonitoredScope("Microsoft.Office.SharePoint.ClientExtensions.Publishing.Publisher");
		try
		{
			if (!LobiServerUtils.CheckMossInstallation() || !LobiServerUtils.IsFeatureEnabled(SPContext.Current.Web, Constants.SimpleSolutionFeatureGuid))
			{
				string empty = string.Empty;
				empty = ((SPUtility.ContextCompatibilityLevel < 15) ? Resources.ResourceManager.GetString("InstallMossEnterprise") : Resources.ResourceManager.GetString("PublishingPublishSupportedOnlyOnMOSSEnterprise_15"));
				throw new PublishException(empty);
			}
			LobiServerUtils.CheckTimeBomb();
			ValidateFormDigest();
			CheckAnonymousAccess();
			CheckPermssionToList(listId);
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					//IL_0060: Expected O, but got Unknown
					SPSite val3 = new SPSite(webUrl);
					try
					{
						SPWeb val4 = val3.OpenWeb();
						try
						{
							try
							{
								theList = val4.Lists[listId];
								CheckExternalListOfflineable(theList);
								ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Publish Process started. Publishing solution for the List {0}.", theList.Title);
							}
							catch (SPException ex2)
							{
								SPException innerException = ex2;
								throw new PublishException(Resources.ResourceManager.GetString("PublishingInvalidVirtualList"), (Exception)(object)innerException);
							}
							if (theList.DataSource == null || string.IsNullOrEmpty(theList.DataSource.GetProperty("Entity")))
							{
								throw new PublishException(Resources.ResourceManager.GetString("PublishingInvalidVirtualList"));
							}
							if (logPublishingProgress != null)
							{
								logPublishingProgress(LoggingCategory.Informational, Resources.ResourceManager.GetString("PublishingGettingSoulutionArtifacts"));
							}
							packageInfo = ChangeDetector.GetChanges(val4, theList, clientVersion, logPublishing);
							ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Publish Process completed successfully. Published solution for the List {0}.", theList.Title);
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			return packageInfo;
		}
		catch (Exception ex)
		{
			string text = ((theList == null) ? listId.ToString() : theList.Title);
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Publish Process failed to publish solution for the List {0}. {1}.", text, ex.Message);
			if (ex is PublishException)
			{
				throw;
			}
			throw new PublishException(string.Format(CultureInfo.CurrentUICulture, string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("PublishingPublishFailedWithReason"), new object[2] { text, ex.Message }), new object[1] { ex }));
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal void AddAddInConfig(OfficeAddIn addIn, EntryPoint entryPoint)
	{
		string key = addIn.OfficeApplication + "." + addIn.KeyName;
		if (!addinDictionary.ContainsKey(key))
		{
			addinDictionary.Add(key, addIn);
		}
		if (!epsDictionary.ContainsKey(key))
		{
			epsDictionary.Add(key, new EntryPoints());
		}
		EntryPoints entryPoints = epsDictionary[key];
		entryPoints.Add(entryPoint);
	}

	public static bool IsEntitySetWithOutlookItemType(SPList entityList)
	{
		bool result = false;
		if (entityList == null)
		{
			return result;
		}
		if (entityList.HasExternalDataSource)
		{
			SPSite site = entityList.ParentWeb.Site;
			SPServiceContext context = SPServiceContext.GetContext(site);
			AdministrationMetadataCatalog administrationMetadataCatalog = BdcServiceApplicationHelper.GetAdministrationMetadataCatalog(context);
			Entity entity = administrationMetadataCatalog.GetEntity(entityList.DataSource.GetProperty("EntityNamespace"), entityList.DataSource.GetProperty("Entity"));
			foreach (Property property in ((MetadataObject)entity).Properties)
			{
				if (!(property.Name == "OutlookItemType"))
				{
					continue;
				}
				if (!property.Value.GetType().Equals(typeof(string)))
				{
					break;
				}
				try
				{
					switch (property.Value.ToString())
					{
					case "Appointment":
					case "Contact":
					case "Task":
					case "Post":
						result = true;
						break;
					default:
						result = false;
						break;
					}
				}
				catch (ArgumentException)
				{
					result = false;
				}
				break;
			}
		}
		return result;
	}

	internal static SPFolder GetFolderByName(SPFolderCollection folders, string folderName)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPFolder result = null;
		if (folders == null)
		{
			return result;
		}
		foreach (SPFolder item in (SPBaseCollection)folders)
		{
			SPFolder val = item;
			if (val.Name == folderName)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	private static void CopyFilesForFolder(SPFolder srcFolder, SPFolder destFolder, Collection<string> excludedFileNames, int depth)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (srcFolder == null || destFolder == null)
		{
			return;
		}
		CopyFiles(srcFolder, destFolder, excludedFileNames);
		SPFolderCollection subFolders = srcFolder.SubFolders;
		if (subFolders == null)
		{
			return;
		}
		foreach (SPFolder item in (SPBaseCollection)subFolders)
		{
			SPFolder val = item;
			if (depth != 0 || !val.Name.Equals("Forms", StringComparison.CurrentCultureIgnoreCase))
			{
				SPFolder val2 = GetFolderByName(destFolder.SubFolders, val.Name);
				if (val2 == null)
				{
					val2 = destFolder.SubFolders.Add(val.Name);
				}
				CopyFilesForFolder(val, val2, excludedFileNames, depth + 1);
			}
		}
	}

	internal static void CopyFiles(SPFolder srcFolder, SPFolder destFolder, Collection<string> excludedFileNames)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPFile item in (SPBaseCollection)srcFolder.Files)
		{
			SPFile val = item;
			if (excludedFileNames == null || excludedFileNames.Count == 0 || !IsExcluded(val.Name, excludedFileNames))
			{
				string destinationFileUrl = GetDestinationFileUrl(val.Name, destFolder.Url);
				val.CopyTo(destinationFileUrl, true);
			}
		}
	}

	private static bool IsExcluded(string fileName, Collection<string> excludedFileNames)
	{
		bool result = false;
		fileName = fileName.ToLower(CultureInfo.InvariantCulture);
		if (excludedFileNames.Contains(Path.GetExtension(fileName).Substring(1)) || excludedFileNames.Contains(fileName))
		{
			result = true;
		}
		else if (Path.GetExtension(fileName).EndsWith(".deploy", StringComparison.OrdinalIgnoreCase))
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
			if (excludedFileNames.Contains(Path.GetExtension(fileNameWithoutExtension).Substring(1)))
			{
				result = true;
			}
		}
		return result;
	}

	internal static Version GetVersion(SPDocumentLibrary library)
	{
		if (((SPList)library).RootFolder.Properties.Contains("Client_PublishedVersion"))
		{
			if (((SPList)library).RootFolder.Properties["Client_PublishedVersion"] is string version)
			{
				return new Version(version);
			}
			return new Version("1.0.0.0");
		}
		return new Version("1.0.0.0");
	}

	internal static void UpdateVersion(SPDocumentLibrary library, Version version)
	{
		if (((SPList)library).RootFolder.Properties.Contains("Client_PublishedVersion"))
		{
			((SPList)library).RootFolder.Properties["Client_PublishedVersion"] = version.ToString();
		}
		else
		{
			((SPList)library).RootFolder.Properties.Add("Client_PublishedVersion", version.ToString());
		}
		((SPList)library).RootFolder.Update();
	}

	internal static EntryPoints GetDummyAddInEntryPoints(Version clientVersion)
	{
		EntryPoints entryPoints = new EntryPoints();
		entryPoints.Add(new EntryPoint("Microsoft.Office.BusinessApplications.Runtime.OutlookAddIn", new AssemblyIdentity("Microsoft.Office.BusinessApplications.Runtime", LobiClientUtility.GetOfficeClientInfo(clientVersion).OfficeAssemblyVersion, "71e9bce111e9429c", "neutral", "msil")));
		return entryPoints;
	}

	internal static EntryPoints GetOobAddInEntryPoints(string officeApplication, Version clientVersion)
	{
		EntryPoints entryPoints = new EntryPoints();
		if (officeApplication.Equals(Constants.OfficeApplicationNames[0], StringComparison.OrdinalIgnoreCase))
		{
			entryPoints.Add(new EntryPoint("Microsoft.Office.BusinessApplications.Runtime.OutlookAddIn", new AssemblyIdentity("Microsoft.Office.BusinessApplications.RuntimeUi", LobiClientUtility.GetOfficeClientInfo(clientVersion).OfficeAssemblyVersion, "71e9bce111e9429c", "neutral", "msil")));
		}
		if (officeApplication.Equals(Constants.OfficeApplicationNames[1], StringComparison.OrdinalIgnoreCase))
		{
			entryPoints.Add(new EntryPoint("Microsoft.Office.BusinessApplications.Runtime.WordDocument", new AssemblyIdentity("Microsoft.Office.BusinessApplications.WordDocument", LobiClientUtility.GetOfficeClientInfo(clientVersion).OfficeAssemblyVersion, "71e9bce111e9429c", "neutral", "msil")));
		}
		return entryPoints;
	}

	internal static EntryPoint GetEntryPointForPostAction(PostActionType paType, Version clientVersion)
	{
		string empty = string.Empty;
		empty = ((paType != PostActionType.AddIn) ? "Microsoft.Office.BusinessApplications.Runtime.DeploymentAction.SolutionDeploymentAction" : "Microsoft.Office.BusinessApplications.Runtime.DeploymentAction.AddInsDeploymentAction");
		return new EntryPoint(empty, new AssemblyIdentity("Microsoft.Office.BusinessApplications.Runtime", LobiClientUtility.GetOfficeClientInfo(clientVersion).OfficeAssemblyVersion, "71e9bce111e9429c", "neutral", "msil"));
	}

	private bool CheckIsCustomSolution()
	{
		return ((SPList)srcDocLib).ParentWeb.GetFile(SPUrlUtility.CombineUrl(((SPList)srcDocLib).RootFolder.ServerRelativeUrl, "OIR.config.deploy")).Exists;
	}

	private void CreateSolutionFoldersCopySolutionData(string solutionName, string version, out SPFolder solutionFolder, out SPFolder solutionVersionFolder)
	{
		solutionFolder = ((SPList)publishDocLib).RootFolder;
		string text = solutionName + "_" + version.Replace('.', '_');
		solutionVersionFolder = GetFolderByName(solutionFolder.SubFolders, text);
		if (solutionVersionFolder == null)
		{
			solutionVersionFolder = solutionFolder.SubFolders.Add(text);
		}
		SPFolder rootFolder = ((SPList)srcDocLib).RootFolder;
		CopyFilesForFolder(rootFolder, solutionVersionFolder, null, 0);
	}

	private static string GetDestinationFileUrl(string fileName, string destFolderUrl)
	{
		string[] array = fileName.Split('.');
		if (array[array.Length - 1] == "deploy")
		{
			return destFolderUrl + "/" + fileName;
		}
		return destFolderUrl + "/" + fileName + ".deploy";
	}

	internal static void ValidateFormDigest()
	{
		HttpContext current = HttpContext.Current;
		if ((current != null && current.Request.HttpMethod.Equals("get", StringComparison.OrdinalIgnoreCase)) || !SPUtility.ValidateFormDigest())
		{
			throw new PublishException(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("PublishingSecurityValidationFailed")));
		}
	}

	private static void CheckPermssionToList(Guid listId)
	{
		if (SPContext.Current != null)
		{
			SPList val = SPContext.Current.Web.Lists[listId];
			if (val != null)
			{
				((SPSecurableObject)val).CheckPermissions((SPBasePermissions)1);
				return;
			}
			throw new UnauthorizedAccessException();
		}
		throw new UnauthorizedAccessException();
	}

	private static void CheckExternalListOfflineable(SPList list)
	{
		if (list != null && list.ExcludeFromOfflineClient)
		{
			throw new PublishException(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("ExternalListNotOfflineableErrorText"), new object[1] { list.Title }));
		}
	}

	private static void CheckAnonymousAccess()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between I8 and Unknown
		if (SPContext.Current != null && 0 != (long)SPContext.Current.Web.AnonymousPermMask64)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Publishing is not supported on the site that allows anonymous access.");
			throw new PublishException(Resources.ResourceManager.GetString("PublishingNotSupportedOnSiteWithAnonymousAccessEnabled"));
		}
	}

	internal static void CopyAddInComponentToAddInVersionSubFolder(SPWeb web, SPFolder addInVersionSubFolder, string fileUrl)
	{
		SPFile val = null;
		try
		{
			val = web.GetFile(fileUrl);
			if (val != null && val.Exists)
			{
				string destinationFileUrl = GetDestinationFileUrl(val.Name, addInVersionSubFolder.Url);
				val.CopyTo(destinationFileUrl, true);
			}
		}
		catch (FileNotFoundException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (SPException)
		{
		}
	}

	internal static void CopyFileToVersionSubFolder(SPWeb web, SPFolder addInVersionSubFolder, string fileUrl, Collection<string> excludedFileNames)
	{
		SPFile val = null;
		try
		{
			val = web.GetFile(fileUrl);
			if (val != null && val.Exists && !IsExcluded(fileUrl, excludedFileNames))
			{
				string destinationFileUrl = GetDestinationFileUrl(val.Name, addInVersionSubFolder.Url);
				val.CopyTo(destinationFileUrl, true);
			}
		}
		catch (FileNotFoundException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (SPException)
		{
		}
	}

	internal static void AddComponentToAddInVersionSubFolder(SPFolder addInVersionSubFolder, string fileName, byte[] fileContent)
	{
		addInVersionSubFolder.Files.Add(GetFileNameOnly(fileName), fileContent, true);
	}

	internal static void AddComponentToAddInVersionSubFolder(SPFolder addInVersionSubFolder, string fileName, Stream fileContent)
	{
		addInVersionSubFolder.Files.Add(GetFileNameOnly(fileName), fileContent, true);
	}

	private static string GetFileNameOnly(string s)
	{
		int num = s.LastIndexOf('/');
		if (num >= 0)
		{
			return s.Substring(num + 1);
		}
		return s;
	}
}
