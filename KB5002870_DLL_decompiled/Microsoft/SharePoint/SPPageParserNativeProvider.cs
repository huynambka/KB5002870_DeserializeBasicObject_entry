using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class SPPageParserNativeProvider : MarshalByRefObject, ISPPageParserNativeProvider
{
	void ISPPageParserNativeProvider.Upgrade20PageContent(byte[] wss20Content, int charSet, byte ghostedPage, bool masterPage, out byte contentUpdated, out byte[] updatedContent, out ushort numZonesRenamed, out string[] wss20ZoneIds, out string[] updatedZoneId)
	{
		CompatibilityParser.Upgrade20PageContent(wss20Content, charSet, ghostedPage, masterPage, out contentUpdated, out updatedContent, out numZonesRenamed, out wss20ZoneIds, out updatedZoneId);
	}

	public void UpdateBinaryPropertiesForWebParts(ref byte[] userToken, ref Guid tranLockerId, Guid siteId, int zone, string webUrl, string documentUrl, ref object registerDirectivesData, ref object connectionInformation, ref object webPartInformation, IntPtr pWebPartUpdater)
	{
		if (userToken == null)
		{
			throw new ArgumentNullException("userToken");
		}
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		object registerDirectivesDataIn = registerDirectivesData;
		object connectionInformationIn = connectionInformation;
		object webPartInformationIn = webPartInformation;
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPSite sPSite = null;
			bool flag = false;
			IServerDocumentDesigner documentDesigner = null;
			try
			{
				bool joined = SPFarm.Joined;
				sPSite = SPThreadContext.Items[SPConstants.CachedProvisioningSPSite] as SPSite;
				if (sPSite == null)
				{
					sPSite = new SPSite(siteId, (SPUrlZone)zone)
					{
						OriginalUri = new Uri(webUrl)
					};
					flag = true;
				}
				sPSite.AdministratorOperationMode = true;
				using SPWeb sPWeb = sPSite.OpenWeb();
				sPWeb.AllowUnsafeUpdates = true;
				if (joined)
				{
					ServerWebApplication webApplication = new ServerWebApplication(sPWeb);
					documentDesigner = PageParser.CreateAndInitializeDocumentDesigner(documentUrl, sPWeb, null, null, MarkupOption.PropertiesOnly, (IServerWebApplication)(object)webApplication);
					RegisterPrefixes(ref registerDirectivesDataIn, documentDesigner);
				}
				Uri fullUrlFromUrl = sPWeb.GetFullUrlFromUrl(documentUrl, includeQueryString: true, canonicalizeUrl: false);
				sPWeb.GetLimitedWebPartManagerInternal(fullUrlFromUrl, PersonalizationScope.Shared, (object[,])webPartInformationIn, (object[,])connectionInformationIn, documentDesigner, pWebPartUpdater)?.Dispose();
			}
			finally
			{
				if (flag)
				{
					sPSite?.Dispose();
				}
			}
		});
	}

	internal static void AddAssemblyReferences(SPWeb web, IServerDocumentDesigner documentDesigner)
	{
		string[] array = null;
		try
		{
			DirectoryInfo path = web.Site.WebApplication.IisSettings[SPUrlZone.Default].Path;
			new FileIOPermission(FileIOPermissionAccess.PathDiscovery, path.ToString()).Assert();
			string path2;
			try
			{
				path2 = path.FullName + "\\bin";
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery, path2).Assert();
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(path2);
				if (directoryInfo.Exists)
				{
					FileInfo[] files = directoryInfo.GetFiles("*.dll");
					array = new string[files.Length];
					int num = 0;
					FileInfo[] array2 = files;
					foreach (FileInfo fileInfo in array2)
					{
						array[num++] = fileInfo.FullName;
					}
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
		catch (Exception)
		{
		}
		if (array != null && array.Length > 0)
		{
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.None);
			fileIOPermission.AllFiles = FileIOPermissionAccess.PathDiscovery;
			fileIOPermission.Assert();
			try
			{
				documentDesigner.AddAssemblyReferences(array);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
	}

	private void RegisterPrefixes(ref object registerDirectivesData, IServerDocumentDesigner documentDesigner)
	{
		ListDictionary listDictionary = null;
		object[,] array = (object[,])registerDirectivesData;
		int num = 1 + array.GetUpperBound(1);
		if (num != 0)
		{
			listDictionary = new ListDictionary(CaseInsensitiveComparer.Default);
			for (int i = 0; i < num; i++)
			{
				string key = (string)array[0, i];
				string assemblyName = (string)array[1, i];
				string nameSpace = (string)array[2, i];
				listDictionary.Add(key, new AssemblyNamespace(assemblyName, nameSpace, loadAssembly: false));
			}
			int lastRegisteredPos = 0;
			PageParser.RegisterTagPrefixes(listDictionary, documentDesigner, ref lastRegisteredPos);
		}
	}
}
