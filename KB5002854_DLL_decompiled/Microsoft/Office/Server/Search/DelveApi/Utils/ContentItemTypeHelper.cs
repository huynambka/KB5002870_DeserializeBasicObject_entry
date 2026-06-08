using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

namespace Microsoft.Office.Server.Search.DelveApi.Utils;

internal sealed class ContentItemTypeHelper
{
	public static Dictionary<ContentItemType, List<string>> ItemTypeToFileExtensionsDictionary { get; private set; }

	public static Dictionary<ContentItemType, List<string>> ItemTypeToContentClassesDictionary { get; private set; }

	public static Dictionary<string, ContentItemType> FileExtensionToItemTypeDictionary { get; private set; }

	public static Dictionary<string, ContentItemType> ContentClassToItemTypeDictionary { get; private set; }

	public static ContentItemType[] GraphSupportedFileTypes { get; private set; }

	static ContentItemTypeHelper()
	{
		ItemTypeToFileExtensionsDictionary = new Dictionary<ContentItemType, List<string>>
		{
			{
				ContentItemType.PowerPoint,
				new List<string> { "ppt", "pptx", "pot", "ppa", "pps", "pptm", "odp" }
			},
			{
				ContentItemType.Word,
				new List<string> { "doc", "docx", "docm", "dot", "dotx", "odt" }
			},
			{
				ContentItemType.Excel,
				new List<string> { "xls", "xlsx", "xlb", "xlc", "xlsb", "xlsm", "xlt", "odc", "ods" }
			},
			{
				ContentItemType.Pdf,
				new List<string> { "pdf" }
			},
			{
				ContentItemType.OneNote,
				new List<string> { "one", "onepkg" }
			},
			{
				ContentItemType.InfoPath,
				new List<string> { "xsf", "xsn" }
			},
			{
				ContentItemType.Visio,
				new List<string>
				{
					"vsd", "vsdx", "vss", "vst", "vdx", "vtx", "vsx", "vstx", "vssm", "vdw",
					"vsdm", "vssx", "vstm", "vsw"
				}
			},
			{
				ContentItemType.Publisher,
				new List<string> { "pub", "puz" }
			},
			{
				ContentItemType.Project,
				new List<string> { "mpp", "mpt", "mpd" }
			},
			{
				ContentItemType.Access,
				new List<string>
				{
					"accdb", "mdb", "laccdb", "snp", "accdr", "mde", "accde", "accdt", "adp", "mdt",
					"mdw", "mat", "accda", "mar", "accdc", "ade", "mda", "accdp", "maf", "mam",
					"accdu", "maq"
				}
			},
			{
				ContentItemType.Mail,
				new List<string> { "eml", "msg" }
			},
			{
				ContentItemType.Csv,
				new List<string> { "csv" }
			},
			{
				ContentItemType.Archive,
				new List<string> { "zip", "tar", "rar", "tar.gz" }
			},
			{
				ContentItemType.Xps,
				new List<string> { "xps" }
			},
			{
				ContentItemType.Audio,
				new List<string> { "mp3", "flac", "aif", "m3u", "m4a", "wav", "wma", "ogg", "oga", "alac" }
			},
			{
				ContentItemType.Video,
				new List<string> { "avi", "asf", "mp4", "mov", "mpg", "3g2", "3gp", "asx", "wmv", "mpeg" }
			},
			{
				ContentItemType.Image,
				new List<string> { "tiff", "tif", "png", "bmp", "gif", "jpg", "jpeg" }
			},
			{
				ContentItemType.Web,
				new List<string> { "aspx", "html", "htm" }
			},
			{
				ContentItemType.Text,
				new List<string> { "txt", "rtf" }
			},
			{
				ContentItemType.Xml,
				new List<string> { "xml" }
			}
		};
		ItemTypeToContentClassesDictionary = new Dictionary<ContentItemType, List<string>>
		{
			{
				ContentItemType.SPSite,
				new List<string> { "STS_Web" }
			},
			{
				ContentItemType.SPPage,
				new List<string> { "STS_ListItem_850", "STS_ListItem_WebPageLibrary" }
			},
			{
				ContentItemType.SPLink,
				new List<string> { "STS_ListItem_Links" }
			},
			{
				ContentItemType.SPTask,
				new List<string> { "STS_ListItem_Tasks", "STS_ListItem_TasksWithTimelineAndHierarchy", "STS_ListItem_GanttTasks" }
			},
			{
				ContentItemType.SPEvent,
				new List<string> { "STS_ListItem_Events" }
			},
			{
				ContentItemType.SPAnnouncement,
				new List<string> { "STS_ListItem_Announcements" }
			},
			{
				ContentItemType.SPContact,
				new List<string> { "STS_ListItem_Contacts" }
			},
			{
				ContentItemType.SPSurvey,
				new List<string> { "STS_ListItem_Survey" }
			},
			{
				ContentItemType.SPDiscussion,
				new List<string> { "STS_ListItem_DiscussionBoard" }
			},
			{
				ContentItemType.SPIssue,
				new List<string> { "STS_ListItem_IssueTracking" }
			},
			{
				ContentItemType.SPForm,
				new List<string> { "STS_ListItem_XMLForm" }
			},
			{
				ContentItemType.SPBlogPost,
				new List<string> { "STS_ListItem_Posts" }
			},
			{
				ContentItemType.SPComment,
				new List<string> { "STS_ListItem_Comments" }
			}
		};
		FileExtensionToItemTypeDictionary = new Dictionary<string, ContentItemType>();
		foreach (KeyValuePair<ContentItemType, List<string>> item in ItemTypeToFileExtensionsDictionary)
		{
			ContentItemType key = item.Key;
			List<string> value = item.Value;
			foreach (string item2 in value)
			{
				FileExtensionToItemTypeDictionary.Add(item2, key);
			}
		}
		ContentClassToItemTypeDictionary = new Dictionary<string, ContentItemType>();
		foreach (KeyValuePair<ContentItemType, List<string>> item3 in ItemTypeToContentClassesDictionary)
		{
			ContentItemType key2 = item3.Key;
			List<string> value2 = item3.Value;
			foreach (string item4 in value2)
			{
				ContentClassToItemTypeDictionary.Add(item4, key2);
			}
		}
		GraphSupportedFileTypes = new ContentItemType[9]
		{
			ContentItemType.Excel,
			ContentItemType.OneNote,
			ContentItemType.PowerPoint,
			ContentItemType.Word,
			ContentItemType.ExternalContent,
			ContentItemType.Video,
			ContentItemType.Story,
			ContentItemType.Pdf,
			ContentItemType.Visio
		};
	}

	public static IList<string> GetFileExtensionsForItemType(ContentItemType itemType)
	{
		if (ItemTypeToFileExtensionsDictionary.TryGetValue(itemType, out var value))
		{
			return value;
		}
		return new List<string>();
	}

	public static IList<string> GetContentClassesForItemType(ContentItemType itemType)
	{
		if (ItemTypeToContentClassesDictionary.TryGetValue(itemType, out var value))
		{
			return value;
		}
		return new List<string>();
	}

	public static IEnumerable<ContentItemType> GetAllItemTypes()
	{
		return Enum.GetValues(typeof(ContentItemType)).Cast<ContentItemType>();
	}

	public static ContentItemType GetTypeFromFileExtension(string value)
	{
		if (value == null)
		{
			return ContentItemType.Other;
		}
		if (FileExtensionToItemTypeDictionary.TryGetValue(value, out var value2))
		{
			return value2;
		}
		return ContentItemType.Other;
	}

	public static ContentItemType GetTypeFromContentClass(string value)
	{
		if (value == null)
		{
			return ContentItemType.Other;
		}
		if (ContentClassToItemTypeDictionary.TryGetValue(value, out var value2))
		{
			return value2;
		}
		return ContentItemType.Other;
	}
}
