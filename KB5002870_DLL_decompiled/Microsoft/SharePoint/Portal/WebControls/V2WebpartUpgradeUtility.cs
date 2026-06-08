using System;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint.Portal.Topology;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class V2WebpartUpgradeUtility
{
	public static XmlDocument GetDWPFileFromFrontEnd(string dwpFileName)
	{
		string templatePath = TopologyManager.TemplatePath;
		if (templatePath == null || templatePath.Length < 1)
		{
			throw new ArgumentNullException(StringResourceManager.GetString((LocStringId)7210));
		}
		return GetFileFromWebFrontEnd(Path.Combine(templatePath, "FEATURES\\PublishingResources\\DWP\\"), dwpFileName);
	}

	public static XmlDocument GetSiteUpgraderConfigFileFromFrontEnd()
	{
		string webSrvEx12Path = TopologyManager.WebSrvEx12Path;
		if (webSrvEx12Path == null || webSrvEx12Path.Length < 1)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7211));
		}
		return GetFileFromWebFrontEnd(Path.Combine(webSrvEx12Path, "CONFIG\\UPGRADE\\"), "siteupgraderconfigsps.xml");
	}

	private static XmlDocument GetFileFromWebFrontEnd(string dirPath, string fileName)
	{
		XmlDocument xmlDocument = new XmlDocument();
		Microsoft.Office.Server.Security.SecurityContext securityContext = null;
		try
		{
			CASUtil.FullTrustPermissionSet.Assert();
			try
			{
				securityContext = ServerApplication.BeginSecurityContext();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			string path = Path.Combine(dirPath, fileName);
			FileStream fileStream = null;
			string webSrvEx12Path = TopologyManager.WebSrvEx12Path;
			FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.Read, webSrvEx12Path);
			fileIOPermission.Assert();
			try
			{
				fileStream = File.OpenRead(path);
				xmlDocument.Load(fileStream);
				return xmlDocument;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
				if (fileStream != null)
				{
					fileStream.Close();
					fileStream = null;
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			securityContext?.Dispose();
		}
	}
}
