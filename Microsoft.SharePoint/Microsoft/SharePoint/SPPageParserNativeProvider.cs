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
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x020015A9 RID: 5545
	internal class SPPageParserNativeProvider : MarshalByRefObject, ISPPageParserNativeProvider
	{
		// Token: 0x0600E23A RID: 57914 RVA: 0x00592F9C File Offset: 0x0059119C
		void ISPPageParserNativeProvider.Upgrade20PageContent(byte[] wss20Content, int charSet, byte ghostedPage, bool masterPage, out byte contentUpdated, out byte[] updatedContent, out ushort numZonesRenamed, out string[] wss20ZoneIds, out string[] updatedZoneId)
		{
			CompatibilityParser.Upgrade20PageContent(wss20Content, charSet, ghostedPage, masterPage, out contentUpdated, out updatedContent, out numZonesRenamed, out wss20ZoneIds, out updatedZoneId);
		}

		// Token: 0x0600E23B RID: 57915 RVA: 0x005930E8 File Offset: 0x005912E8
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
				SPSite spsite = null;
				bool flag = false;
				IServerDocumentDesigner serverDocumentDesigner = null;
				try
				{
					bool joined = SPFarm.Joined;
					spsite = SPThreadContext.Items[SPConstants.CachedProvisioningSPSite] as SPSite;
					if (spsite == null)
					{
						spsite = new SPSite(siteId, (SPUrlZone)zone);
						spsite.OriginalUri = new Uri(webUrl);
						flag = true;
					}
					spsite.AdministratorOperationMode = true;
					using (SPWeb spweb = spsite.OpenWeb())
					{
						spweb.AllowUnsafeUpdates = true;
						if (joined)
						{
							ServerWebApplication serverWebApplication = new ServerWebApplication(spweb);
							serverDocumentDesigner = PageParser.CreateAndInitializeDocumentDesigner(documentUrl, spweb, null, null, MarkupOption.PropertiesOnly, serverWebApplication);
							this.RegisterPrefixes(ref registerDirectivesDataIn, serverDocumentDesigner);
						}
						Uri fullUrlFromUrl = spweb.GetFullUrlFromUrl(documentUrl, true, false);
						SPLimitedWebPartManager limitedWebPartManagerInternal = spweb.GetLimitedWebPartManagerInternal(fullUrlFromUrl, PersonalizationScope.Shared, (object[,])webPartInformationIn, (object[,])connectionInformationIn, serverDocumentDesigner, pWebPartUpdater);
						if (limitedWebPartManagerInternal != null)
						{
							limitedWebPartManagerInternal.Dispose();
						}
					}
				}
				finally
				{
					if (flag && spsite != null)
					{
						spsite.Dispose();
					}
				}
			});
		}

		// Token: 0x0600E23C RID: 57916 RVA: 0x00593178 File Offset: 0x00591378
		internal static void AddAssemblyReferences(SPWeb web, IServerDocumentDesigner documentDesigner)
		{
			string[] array = null;
			try
			{
				DirectoryInfo path = web.Site.WebApplication.IisSettings[SPUrlZone.Default].Path;
				new FileIOPermission(FileIOPermissionAccess.PathDiscovery, path.ToString()).Assert();
				string text;
				try
				{
					text = path.FullName + "\\bin";
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery, text).Assert();
				try
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(text);
					if (directoryInfo.Exists)
					{
						FileInfo[] files = directoryInfo.GetFiles("*.dll");
						array = new string[files.Length];
						int num = 0;
						foreach (FileInfo fileInfo in files)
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
				new FileIOPermission(PermissionState.None)
				{
					AllFiles = FileIOPermissionAccess.PathDiscovery
				}.Assert();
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

		// Token: 0x0600E23D RID: 57917 RVA: 0x005932A4 File Offset: 0x005914A4
		private void RegisterPrefixes(ref object registerDirectivesData, IServerDocumentDesigner documentDesigner)
		{
			object[,] array = (object[,])registerDirectivesData;
			int num = 1 + array.GetUpperBound(1);
			if (num == 0)
			{
				return;
			}
			ListDictionary listDictionary = new ListDictionary(CaseInsensitiveComparer.Default);
			for (int i = 0; i < num; i++)
			{
				string text = (string)array[0, i];
				string text2 = (string)array[1, i];
				string text3 = (string)array[2, i];
				listDictionary.Add(text, new AssemblyNamespace(text2, text3, false));
			}
			int num2 = 0;
			PageParser.RegisterTagPrefixes(listDictionary, documentDesigner, ref num2);
		}
	}
}
