using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CheckedOutFile", ServerTypeId = "{f1ab6895-066d-4b51-86bc-afdda92e5a8c}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPCheckedOutFile
{
	private readonly SPWeb m_web;

	private readonly SPDocumentLibrary m_list;

	private readonly string m_dirName;

	private readonly string m_leafName;

	private readonly int m_listItemId;

	private readonly int m_checkedOutById;

	private readonly string m_checkedOutByName;

	private readonly string m_checkedOutByEmail;

	private readonly DateTime m_timeLastModified;

	private readonly long m_length;

	private SPUser m_checkedOutBy;

	private string m_imageUrl;

	private static readonly Guid s_supportPoundPercent = new Guid("F44D352C-EBF4-4F45-9358-B4676831D396");

	public string Url
	{
		get
		{
			if (m_dirName.Length == 0)
			{
				return m_leafName;
			}
			return m_dirName + "/" + m_leafName;
		}
	}

	public SPResourcePath Path => SPResourcePath.FromDecodedUrl(Url);

	[ClientCallable(IsBeta = true)]
	public SPResourcePath ServerRelativePath
	{
		get
		{
			if (m_web.ServerRelativeUrl == "/")
			{
				return SPResourcePath.Concat(m_web.ServerRelativePath, Path);
			}
			return SPResourcePath.Concat(m_web.ServerRelativePath, SPResourcePath.DirectorySeparator, Path);
		}
	}

	public string DirName => m_dirName;

	public string LeafName => m_leafName;

	public int ListItemId => m_listItemId;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public SPUser CheckedOutBy
	{
		get
		{
			if (m_checkedOutBy != null)
			{
				return m_checkedOutBy;
			}
			m_checkedOutBy = m_web.SiteUsers.GetByID(m_checkedOutById);
			return m_checkedOutBy;
		}
	}

	[ClientCallable(IsBeta = true)]
	public int CheckedOutById => m_checkedOutById;

	private static bool UsePath => SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_supportPoundPercent, "11/30/2016", "Support PoundPercent for Theming");

	public string CheckedOutByName => m_checkedOutByName;

	public string CheckedOutByEmail => m_checkedOutByEmail;

	public DateTime TimeLastModified => m_timeLastModified;

	public long Length => m_length;

	public string ImageUrl
	{
		get
		{
			if (m_imageUrl != null)
			{
				return m_imageUrl;
			}
			m_imageUrl = SPUtility.GetImagesRoot(m_web.Site) + SPUtility.MapToIcon(m_web, LeafName, string.Empty);
			return m_imageUrl;
		}
	}

	internal string CanonicalId => SPObjectFactory.GetCheckedOutFileCanonicalId(this);

	internal SPDocumentLibrary DocumentLibrary => m_list;

	private SPFile File
	{
		get
		{
			if (UsePath)
			{
				return new SPFile(m_web, Path);
			}
			return new SPFile(m_web, Url);
		}
	}

	internal SPCheckedOutFile(SPWeb web, SPDocumentLibrary list, string dirName, string leafName, int listItemId, int checkedOutById, string checkedOutByName, string checkedOutByEmail, DateTime timeLastModified, long length)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (string.IsNullOrEmpty(dirName))
		{
			throw new ArgumentException(SPUtility.GetStringNullOrEmptyMessage("dirName"));
		}
		if (leafName == null || leafName.Length == 0)
		{
			throw new ArgumentException(SPUtility.GetStringNullOrEmptyMessage("leafName"));
		}
		if (listItemId <= 0)
		{
			throw new ArgumentOutOfRangeException("listItemId");
		}
		if (string.IsNullOrEmpty(checkedOutByName))
		{
			throw new ArgumentException(SPUtility.GetStringNullOrEmptyMessage("checkedOutByName"));
		}
		if (checkedOutByEmail == null)
		{
			checkedOutByEmail = string.Empty;
		}
		m_web = web;
		m_list = list;
		m_dirName = dirName;
		m_leafName = leafName;
		m_listItemId = listItemId;
		m_checkedOutById = checkedOutById;
		m_checkedOutByName = checkedOutByName;
		m_checkedOutByEmail = checkedOutByEmail;
		m_timeLastModified = timeLastModified;
		m_length = length;
	}

	public void Delete()
	{
		File.Delete();
		m_list.m_checkedOutFiles = null;
	}

	[ClientCallableMethod(IsBeta = true)]
	public void TakeOverCheckOut()
	{
		if (m_web.DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			m_list.TakeOverCheckedOutFile(Url);
			return;
		}
		throw new UnauthorizedAccessException("Needs ManageLists Permission");
	}
}
