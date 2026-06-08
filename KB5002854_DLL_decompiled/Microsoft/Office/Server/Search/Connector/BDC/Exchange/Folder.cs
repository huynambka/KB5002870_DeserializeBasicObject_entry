using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

public class Folder
{
	private string owaUriFormat = "/OWA/?ae=Folder&id={0}&t={1}";

	private string tValue = "IPF.Note";

	private long deletedCount;

	private DateTime lastModifiedTime = DateTime.Now;

	private string id;

	private string folderClass;

	private string displayName;

	private string owaUri;

	public long DeletedCount
	{
		get
		{
			return deletedCount;
		}
		set
		{
			deletedCount = value;
		}
	}

	public DateTime LastModifiedTime
	{
		get
		{
			return lastModifiedTime;
		}
		set
		{
			lastModifiedTime = value;
		}
	}

	public string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public string FolderClass
	{
		get
		{
			return folderClass;
		}
		set
		{
			folderClass = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return displayName;
		}
		set
		{
			displayName = value;
		}
	}

	public string OwaUri
	{
		get
		{
			return owaUri;
		}
		set
		{
			owaUri = value;
		}
	}

	public Folder()
	{
	}

	public Folder(BaseFolderType folder)
	{
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		id = folder.FolderId.Id;
		folderClass = folder.FolderClass;
		displayName = folder.DisplayName;
		if (folder is CalendarFolderType)
		{
			tValue = "IPF.Appointment";
		}
		if (folder.ExtendedProperty == null)
		{
			return;
		}
		ExtendedPropertyType[] extendedProperty = folder.ExtendedProperty;
		foreach (ExtendedPropertyType extendedPropertyType in extendedProperty)
		{
			if (string.Equals(extendedPropertyType.ExtendedFieldURI.PropertyTag, "0x6709", StringComparison.OrdinalIgnoreCase))
			{
				if (extendedPropertyType.Item is DateTime)
				{
					lastModifiedTime = (DateTime)extendedPropertyType.Item;
				}
				else if (extendedPropertyType.Item is string)
				{
					lastModifiedTime = DateTime.Parse((string)extendedPropertyType.Item);
				}
			}
			else if (string.Equals(extendedPropertyType.ExtendedFieldURI.PropertyTag, "0x670B", StringComparison.OrdinalIgnoreCase))
			{
				if (extendedPropertyType.Item is long || extendedPropertyType.Item is int)
				{
					deletedCount = (long)extendedPropertyType.Item;
				}
				else if (extendedPropertyType.Item is string)
				{
					deletedCount = long.Parse((string)extendedPropertyType.Item);
				}
			}
		}
	}

	internal void SetOwaUriFromOwaId(string owaId)
	{
		Util.EnsureNotNullOrEmpty("owaId", owaId);
		owaUri = string.Format(CultureInfo.InvariantCulture, owaUriFormat, new object[2]
		{
			SPHttpUtility.UrlKeyValueEncode(owaId),
			tValue
		});
	}
}
