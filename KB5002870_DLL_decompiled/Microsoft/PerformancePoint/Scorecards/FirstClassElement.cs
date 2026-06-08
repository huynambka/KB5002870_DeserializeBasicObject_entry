using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public abstract class FirstClassElement : Element, IDiffable, IEquatable<FirstClassElement>
{
	private ElementVersion version = new ElementVersion();

	private string folder = string.Empty;

	private string createdBy = string.Empty;

	private DateTime createdDate;

	private FCOContentType contentType;

	private DateTime lastModified;

	private string modifiedBy = string.Empty;

	private string checkedOutTo = string.Empty;

	private RepositoryLocation location = new RepositoryLocation();

	[XmlIgnore]
	public override Guid Guid
	{
		get
		{
			return Location.HashGuid;
		}
		set
		{
		}
	}

	[XmlAttribute]
	public virtual string Folder
	{
		get
		{
			return folder;
		}
		set
		{
			folder = value;
		}
	}

	[XmlAttribute]
	public virtual string CreatedBy
	{
		get
		{
			return createdBy;
		}
		set
		{
			createdBy = value;
		}
	}

	[XmlAttribute]
	public virtual DateTime CreatedDate
	{
		get
		{
			return createdDate;
		}
		set
		{
			createdDate = value;
		}
	}

	[XmlElement]
	public virtual ElementVersion Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	[XmlAttribute]
	public FCOContentType ContentType
	{
		get
		{
			return contentType;
		}
		set
		{
			contentType = value;
		}
	}

	[XmlAttribute]
	public virtual DateTime LastModified
	{
		get
		{
			return lastModified;
		}
		set
		{
			lastModified = value;
		}
	}

	[XmlAttribute]
	public virtual string ModifiedBy
	{
		get
		{
			return modifiedBy;
		}
		set
		{
			modifiedBy = value;
		}
	}

	[XmlAttribute]
	public virtual string CheckedOutTo
	{
		get
		{
			return checkedOutTo;
		}
		set
		{
			checkedOutTo = value;
		}
	}

	[XmlElement]
	public virtual RepositoryLocation Location
	{
		get
		{
			return location;
		}
		set
		{
			location = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	public abstract List<RepositoryLocation> GetChildFCOLocations();

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is FirstClassElement firstClassElement)
		{
			version = firstClassElement.Version.Clone() as ElementVersion;
			Folder = firstClassElement.Folder;
			CreatedBy = firstClassElement.CreatedBy;
			CreatedDate = firstClassElement.CreatedDate;
			LastModified = firstClassElement.LastModified;
			ModifiedBy = firstClassElement.ModifiedBy;
			CheckedOutTo = firstClassElement.CheckedOutTo;
			location = firstClassElement.location.Clone();
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is FirstClassElement firstClassElement))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Helper.CheckDiff(diffCollection, Helper.GetString("FirstClassElement_CreatedBy_Name", Helper.GetCurrentUICulture()), CreatedBy, firstClassElement.CreatedBy);
		Helper.CheckDiff(diffCollection, Helper.GetString("FirstClassElement_Folder_Name", Helper.GetCurrentUICulture()), Folder, firstClassElement.Folder);
		Helper.CheckDiff(diffCollection, Helper.GetString("FirstClassElement_LastModified_Name", Helper.GetCurrentUICulture()), LastModified, firstClassElement.LastModified);
		Helper.CheckDiff(diffCollection, Helper.GetString("FirstClassElement_ModifiedBy_Name", Helper.GetCurrentUICulture()), ModifiedBy, firstClassElement.ModifiedBy);
		Helper.CheckDiff(diffCollection, Helper.GetString("FirstClassElement_RepositoryVersion_Name", Helper.GetCurrentUICulture()), Version, firstClassElement.Version);
		Helper.CheckDiff(diffCollection, Helper.GetString("FirstClassElement_CheckedOutTo_Name", Helper.GetCurrentUICulture()), CheckedOutTo, firstClassElement.CheckedOutTo);
		return diffCollection;
	}

	public override void Validate()
	{
		base.Validate();
		if (Folder != null && Folder != null && Folder.Length > 0 && (Folder.Trim().Length == 0 || !ValidateFolder(Folder.Trim())))
		{
			string msg = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidCategoryName", Helper.GetCurrentUICulture()));
			throw new BpmException(msg, ErrorCode.InvalidCategoryName);
		}
		if (CreatedBy != null && CreatedBy.Length > Constants.TextLength)
		{
			string msg2 = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidFirstClassElementField", Helper.GetCurrentUICulture()), new object[3]
			{
				"CreatedBy",
				GetType(),
				Guid
			});
			throw new BpmException(msg2, ErrorCode.InvalidFirstClassElementField);
		}
		Helper.ValidateIntField(version.Major, 0, int.MinValue, int.MaxValue, "version.Major", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidFirstClassElementField", Helper.GetCurrentUICulture()), ErrorCode.InvalidFirstClassElementField);
		Helper.ValidateIntField(version.Minor, 0, int.MinValue, int.MaxValue, "version.Minor", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidFirstClassElementField", Helper.GetCurrentUICulture()), ErrorCode.InvalidFirstClassElementField);
		if (ModifiedBy != null && ModifiedBy.Length > Constants.TextLength)
		{
			string msg3 = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidFirstClassElementField", Helper.GetCurrentUICulture()), new object[3]
			{
				"ModifiedBy",
				GetType(),
				Guid
			});
			throw new BpmException(msg3, ErrorCode.InvalidFirstClassElementField);
		}
		if (CheckedOutTo != null && CheckedOutTo.Length > Constants.TextLength)
		{
			string msg4 = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidFirstClassElementField", Helper.GetCurrentUICulture()), new object[3]
			{
				"CheckedOutTo",
				GetType(),
				Guid
			});
			throw new BpmException(msg4, ErrorCode.InvalidFirstClassElementField);
		}
	}

	public static bool ValidateFolder(string folderName)
	{
		if (folderName == null || folderName.EndsWith("\\", StringComparison.Ordinal) || folderName.StartsWith("\\", StringComparison.Ordinal) || folderName.Length > Constants.DisplayFolderNameLength)
		{
			return false;
		}
		string[] array = folderName.Split('\\');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Trim().Length == 0 || array[i].Trim().Length != array[i].Length || -1 != array[i].Trim().IndexOfAny(new char[9] { '\\', '/', ':', '*', '?', '<', '>', '|', '"' }))
			{
				return false;
			}
		}
		return true;
	}

	public bool Equals(FirstClassElement other)
	{
		if (other != null && Equals((Element)other))
		{
			return location.Equals(other.location);
		}
		return false;
	}
}
