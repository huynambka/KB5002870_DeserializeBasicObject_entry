using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class CmsVersionToVersionUpgradeBlobCache
{
	private SPLog log;

	private XmlDocument webConfigDoc;

	public CmsVersionToVersionUpgradeBlobCache(XmlDocument webConfigDoc, SPLog log)
	{
		CommonUtilities.ConfirmNotNull(webConfigDoc, "webConfigDoc");
		CommonUtilities.ConfirmNotNull(log, "log");
		this.webConfigDoc = webConfigDoc;
		this.log = log;
	}

	public bool Upgrade()
	{
		log.Info("Begin CmsVersionToVersionUpgradeBlobCache.Upgrade.");
		bool result = false;
		XmlNode blobCacheNodeFromWebConfig = BlobCache.GetBlobCacheNodeFromWebConfig(webConfigDoc);
		if (blobCacheNodeFromWebConfig != null)
		{
			XmlAttribute xmlAttribute = blobCacheNodeFromWebConfig.Attributes["enabled"];
			bool result2 = false;
			if (xmlAttribute != null && bool.TryParse(xmlAttribute.Value, out result2))
			{
				log.Info("Blob cache was {0} in O12.", new object[1] { result2 ? "enabled" : "disabled" });
				XmlAttribute xmlAttribute2 = blobCacheNodeFromWebConfig.Attributes["location"];
				XmlAttribute xmlAttribute3 = blobCacheNodeFromWebConfig.Attributes["path"];
				bool flag = true;
				if (xmlAttribute2 != null && Directory.Exists(xmlAttribute2.Value) && result2)
				{
					try
					{
						log.Info("Deleting O12 blob cache folder: '{0}'", new object[1] { xmlAttribute2.Value });
						if (!CheckIfPathIsRoot(xmlAttribute2.Value))
						{
							Directory.Delete(xmlAttribute2.Value, recursive: true);
						}
						else
						{
							log.Warning("Unable to delete O12 blob cache folder '{0}' because it was the root folder.  Delete manually.");
						}
					}
					catch (Exception ex)
					{
						flag = false;
						log.Warning("Unable to delete O12 blob cache folder '{0}'.  Delete manually.  Error: '{1}'.", new object[2] { xmlAttribute2.Value, ex.Message });
					}
				}
				if (!flag)
				{
					string newCacheFolder = GetNewCacheFolder(xmlAttribute2.Value, log);
					xmlAttribute2.Value = newCacheFolder;
					result = true;
				}
				if (!result2)
				{
					log.Info("Blob cache was disabled in O12, updating the path to: '{0}'", new object[1] { "\\.(gif|jpg|jpeg|jpe|jfif|bmp|dib|tif|tiff|themedbmp|themedcss|themedgif|themedjpg|themedpng|ico|png|wdp|hdp|css|js|asf|avi|flv|m4v|mov|mp3|mp4|mpeg|mpg|rm|rmvb|wma|wmv)$" });
					xmlAttribute3.Value = "\\.(gif|jpg|jpeg|jpe|jfif|bmp|dib|tif|tiff|themedbmp|themedcss|themedgif|themedjpg|themedpng|ico|png|wdp|hdp|css|js|asf|avi|flv|m4v|mov|mp3|mp4|mpeg|mpg|rm|rmvb|wma|wmv)$";
					result = true;
				}
			}
		}
		else
		{
			log.Warning("Failed to get BlobCache node.  Not necessarily an error.  Just means someone deleted it from the O12 web.config: {0}", new object[1] { webConfigDoc.OuterXml });
		}
		log.Info("End CmsVersionToVersionUpgradeBlobCache.Upgrade. returning {0}", new object[1] { result.ToString() });
		return result;
	}

	private bool CheckIfPathIsRoot(string path)
	{
		bool result = true;
		try
		{
			if (Directory.GetParent(path) != null)
			{
				result = false;
			}
		}
		catch (Exception ex)
		{
			log.Warning("Failure in CheckIfPathIsRoot. Failed to get the parent of the given path. ", ex);
		}
		return result;
	}

	internal static string GetNewCacheFolder(string oldCacheFolder, SPLog log)
	{
		string text = null;
		DirectoryInfo parent = Directory.GetParent(oldCacheFolder);
		if (parent != null)
		{
			text = Path.Combine(parent.FullName, "BlobCache.14");
			log.Info("Creating a new cache folder: '{0}'", new object[1] { text });
		}
		else
		{
			text = Path.Combine(oldCacheFolder, "BlobCache.14");
			log.Warning("O12 blob cache folder '{0}' is a root folder which is not valid.  Creating new O14 cache folder '{1}'. Ensure files/folders from O12 location are deleted.", new object[2] { oldCacheFolder, text });
		}
		return text;
	}
}
