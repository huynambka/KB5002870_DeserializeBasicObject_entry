using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02003317 RID: 13079
	internal sealed class AdminLinksFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0601EB69 RID: 125801 RVA: 0x00A8CEA4 File Offset: 0x00A8B0A4
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb != null)
			{
				if (spweb.WebTemplateId != 3)
				{
					return;
				}
				ULS.SendTraceTag(7153228U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Found Central Admin Site.  Starting upgrade.");
				try
				{
					if (upgradeActionName.Equals("AddAdminLinkFiles", StringComparison.Ordinal))
					{
						SPFolder rootFolder = spweb.RootFolder;
						foreach (string text in this.filesToAdd)
						{
							this.AddRootFolderFile(rootFolder, text);
						}
					}
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7153229U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Exception encountered when running AdminLinks upgrader: {0}", new object[] { ex.Message }));
					return;
				}
			}
			ULS.SendTraceTag(7153230U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "SPWeb is null so not upgrading adminlinks features.");
		}

		// Token: 0x17009EB3 RID: 40627
		// (get) Token: 0x0601EB6A RID: 125802 RVA: 0x00A8CF88 File Offset: 0x00A8B188
		private string CentralAdminTemplatePath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath("Template\\SiteTemplates\\CENTRALADMIN\\");
			}
		}

		// Token: 0x0601EB6B RID: 125803 RVA: 0x00A8CF94 File Offset: 0x00A8B194
		private SPFile AddFile(SPFolder folder, string srcPath, string destFileName)
		{
			SPFile spfile = null;
			if (folder != null && !string.IsNullOrEmpty(srcPath) && !string.IsNullOrEmpty(destFileName))
			{
				string text = folder.Url + "/" + destFileName;
				spfile = folder.Files.AddGhosted(srcPath, text, true);
				ULS.SendTraceTag(7153231U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0} is added to central admin links", new object[] { destFileName }));
			}
			return spfile;
		}

		// Token: 0x0601EB6C RID: 125804 RVA: 0x00A8D004 File Offset: 0x00A8B204
		private void AddRootFolderFile(SPFolder folder, string filename)
		{
			if (folder != null && !string.IsNullOrEmpty(filename))
			{
				if (folder.Files.GetFileByUrlNoThrow(filename) == null)
				{
					string text = this.CentralAdminTemplatePath + filename;
					this.AddFile(folder, text, filename);
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(7153232U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Destination folder or file is null.  Unable to copy file.");
			}
		}

		// Token: 0x04019398 RID: 103320
		private string[] filesToAdd = new string[] { "office365configuration.aspx" };
	}
}
