using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class AdminLinksFeatureReceiver : SPFeatureReceiver
{
	private string[] filesToAdd = new string[1] { "office365configuration.aspx" };

	private string CentralAdminTemplatePath => SPUtility.GetCurrentGenericSetupPath("Template\\SiteTemplates\\CENTRALADMIN\\");

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (properties.Feature.Parent is SPWeb sPWeb)
		{
			if (sPWeb.WebTemplateId != 3)
			{
				return;
			}
			ULS.SendTraceTag(7153228u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Found Central Admin Site.  Starting upgrade.");
			try
			{
				if (upgradeActionName.Equals("AddAdminLinkFiles", StringComparison.Ordinal))
				{
					SPFolder rootFolder = sPWeb.RootFolder;
					string[] array = filesToAdd;
					foreach (string filename in array)
					{
						AddRootFolderFile(rootFolder, filename);
					}
				}
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7153229u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Exception encountered when running AdminLinks upgrader: {0}", new object[1] { ex.Message }));
				return;
			}
		}
		ULS.SendTraceTag(7153230u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "SPWeb is null so not upgrading adminlinks features.");
	}

	private SPFile AddFile(SPFolder folder, string srcPath, string destFileName)
	{
		SPFile result = null;
		if (folder != null && !string.IsNullOrEmpty(srcPath) && !string.IsNullOrEmpty(destFileName))
		{
			string targetFilePath = folder.Url + "/" + destFileName;
			result = folder.Files.AddGhosted(srcPath, targetFilePath, bIsPublishing: true);
			ULS.SendTraceTag(7153231u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0} is added to central admin links", new object[1] { destFileName }));
		}
		return result;
	}

	private void AddRootFolderFile(SPFolder folder, string filename)
	{
		if (folder != null && !string.IsNullOrEmpty(filename))
		{
			SPFile fileByUrlNoThrow = folder.Files.GetFileByUrlNoThrow(filename);
			if (fileByUrlNoThrow == null)
			{
				string srcPath = CentralAdminTemplatePath + filename;
				AddFile(folder, srcPath, filename);
			}
		}
		else
		{
			ULS.SendTraceTag(7153232u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Destination folder or file is null.  Unable to copy file.");
		}
	}
}
