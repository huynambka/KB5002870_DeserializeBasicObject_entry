using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPAttachmentCollection : ICollection, IEnumerable
{
	private SPListItem m_spItem;

	private SPResourcePath m_strServerRelativeUrlPrefix;

	private SPResourcePath m_strFullUrlPrefix;

	private ArrayList m_Attachments;

	private ArrayList m_AttachmentsToBeDeleted;

	private ArrayList m_AttachmentsToBeRecycled;

	private ArrayList m_AttachmentNamesToBeDeleted;

	private ArrayList m_AttachmentNamesToBeRecycled;

	private ArrayList m_AttachmentsToBeAdded;

	[PoundPercentUnsafe(ID = "8570b726-b891-40d8-a7fd-212f246dcad9", AlternateNotImplemented = false)]
	public string UrlPrefix => SPResourcePath.GetDecodedUrlOrDefault(PathPrefix);

	public SPResourcePath PathPrefix
	{
		get
		{
			if (null == m_strFullUrlPrefix)
			{
				m_strFullUrlPrefix = m_spItem.ListItems.List.Lists.Web.Site.MakeFullUrl(m_strServerRelativeUrlPrefix);
				m_strFullUrlPrefix = SPResourcePath.Concat(m_strFullUrlPrefix, SPResourcePath.FromDecodedUrl("/"));
			}
			return m_strFullUrlPrefix;
		}
	}

	public int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Attachments.Count;
		}
	}

	internal string ServerRelativeUrlPrefix => SPResourcePath.GetDecodedUrlOrDefault(m_strServerRelativeUrlPrefix);

	internal SPResourcePath ServerRelativePathPrefix => m_strServerRelativeUrlPrefix;

	internal string FilesToBeDeleted => GetIDListString(m_AttachmentsToBeDeleted);

	internal string FilesToBeRecycled => GetIDListString(m_AttachmentsToBeRecycled);

	internal string FileNamesToBeDeleted => GetNameListString(m_AttachmentNamesToBeDeleted);

	internal string FileNamesToBeRecycled => GetNameListString(m_AttachmentNamesToBeRecycled);

	internal string[] FileNamesToBeAdded
	{
		get
		{
			string[] array = new string[m_AttachmentsToBeAdded.Count];
			for (int i = 0; i < m_AttachmentsToBeAdded.Count; i++)
			{
				array[i] = SPResourcePath.GetDecodedUrlOrDefault(((SPAttachment)m_AttachmentsToBeAdded[i]).FileName);
			}
			return array;
		}
	}

	internal object[] FileContentsToBeAdded
	{
		get
		{
			object[] array = new object[m_AttachmentsToBeAdded.Count];
			for (int i = 0; i < m_AttachmentsToBeAdded.Count; i++)
			{
				array[i] = ((SPAttachment)m_AttachmentsToBeAdded[i]).Data;
			}
			return array;
		}
	}

	public string this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return SPResourcePath.GetDecodedUrlOrDefault(GetAttachmentByIndex(iIndex).FileName);
		}
	}

	public object SyncRoot
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Attachments.SyncRoot;
		}
	}

	public bool IsSynchronized
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Attachments.IsSynchronized;
		}
	}

	internal SPAttachmentCollection(SPListItem spItem, SPResourcePath strServerRelativeUrlPrefix, uint uiRowCount, object[,] objArrAttachments)
	{
		m_spItem = spItem;
		m_strServerRelativeUrlPrefix = strServerRelativeUrlPrefix;
		m_Attachments = new ArrayList();
		m_AttachmentsToBeAdded = new ArrayList();
		m_AttachmentsToBeDeleted = new ArrayList();
		m_AttachmentsToBeRecycled = new ArrayList();
		m_AttachmentNamesToBeDeleted = new ArrayList();
		m_AttachmentNamesToBeRecycled = new ArrayList();
		if (m_strServerRelativeUrlPrefix != null)
		{
			for (int i = 0; i < uiRowCount; i++)
			{
				SPAttachment value = new SPAttachment((byte[])objArrAttachments[0, i], SPResourcePath.FromDecodedUrl((string)objArrAttachments[1, i]), null);
				m_Attachments.Add(value);
			}
		}
	}

	private static string GetIDListString(ArrayList list)
	{
		string text = null;
		foreach (Guid item in list)
		{
			text = text + item.ToString("D", CultureInfo.InvariantCulture) + ";";
		}
		return text;
	}

	private static string GetNameListString(ArrayList list)
	{
		string text = null;
		foreach (string item in list)
		{
			text = text + item + ";";
		}
		return text;
	}

	private int FindIndexByFileName(SPResourcePath FileName)
	{
		int num = 0;
		for (num = 0; num < Count && !SPUtility.StsCompareStrings(SPResourcePath.GetDecodedUrlOrDefault(((SPAttachment)m_Attachments[num]).FileName), SPResourcePath.GetDecodedUrlOrDefault(FileName)); num++)
		{
		}
		return num;
	}

	private int FindIndexById(Guid rowId)
	{
		int num = 0;
		for (num = 0; num < Count && !(((SPAttachment)m_Attachments[num]).ROWID == rowId); num++)
		{
		}
		return num;
	}

	internal SPAttachment GetAttachmentByIndex(int iIndex)
	{
		if (iIndex < 0 || iIndex >= Count)
		{
			throw new ArgumentOutOfRangeException("iIndex");
		}
		return (SPAttachment)m_Attachments[iIndex];
	}

	internal void AddAttachment(SPResourcePath leafName, byte[] data)
	{
		SPAttachment value = new SPAttachment(null, leafName, data);
		m_Attachments.Add(value);
		m_AttachmentsToBeAdded.Add(value);
	}

	public string AddNow(string leafName, byte[] data)
	{
		SPResourcePath leafName2 = CanonicalizeFileName(leafName);
		return SPResourcePath.GetDecodedUrlOrDefault(AddNow(leafName2, data));
	}

	public SPResourcePath AddNow(SPResourcePath leafName, byte[] data)
	{
		if (null == m_strServerRelativeUrlPrefix)
		{
			throw new SPException(SPResource.GetString("AttachToNewItemError"));
		}
		if (data == null)
		{
			throw new ArgumentNullException();
		}
		SPResourcePath url = SPResourcePath.Concat(m_strServerRelativeUrlPrefix, leafName);
		AddAttachment(leafName, data);
		SPModerationInformation moderationInformation = m_spItem.ModerationInformation;
		if (moderationInformation != null && moderationInformation.Status == SPModerationStatusType.Approved && m_spItem.ParentList.DoesUserHavePermissions(SPBasePermissions.ApproveItems))
		{
			moderationInformation.Status = SPModerationStatusType.Approved;
		}
		m_spItem.Update();
		return m_spItem.ListItems.List.Lists.Web.GetWebRelativeUrlFromUrl(url, includeQueryString: true, canonicalizeUrl: false);
	}

	public void DeleteNow(string leafName)
	{
		SPResourcePath leafName2 = CanonicalizeFileName(leafName);
		DeleteNow(leafName2);
	}

	public void DeleteNow(SPResourcePath leafName)
	{
		Delete(leafName);
		SPModerationInformation moderationInformation = m_spItem.ModerationInformation;
		if (moderationInformation != null && moderationInformation.Status == SPModerationStatusType.Approved && m_spItem.ParentList.DoesUserHavePermissions(SPBasePermissions.ApproveItems))
		{
			moderationInformation.Status = SPModerationStatusType.Approved;
		}
		m_spItem.Update();
	}

	public void RecycleNow(string leafName)
	{
		SPResourcePath leafName2 = CanonicalizeFileName(leafName);
		RecycleNow(leafName2);
	}

	public void RecycleNow(SPResourcePath leafName)
	{
		Recycle(leafName);
		SPModerationInformation moderationInformation = m_spItem.ModerationInformation;
		if (moderationInformation != null && moderationInformation.Status == SPModerationStatusType.Approved && m_spItem.ParentList.DoesUserHavePermissions(SPBasePermissions.ApproveItems))
		{
			moderationInformation.Status = SPModerationStatusType.Approved;
		}
		m_spItem.Update();
	}

	public void Add(string leafName, byte[] data)
	{
		SPResourcePath leafName2 = CanonicalizeFileName(leafName);
		Add(leafName2, data);
	}

	public void Add(SPResourcePath leafName, byte[] data)
	{
		if (data == null)
		{
			throw new ArgumentNullException();
		}
		int num = FindIndexByFileName(leafName);
		if (num < Count)
		{
			SPException ex = new SPException(SPResource.GetString("FileNameExists"));
			ex.ErrorCode = -2130245374;
			throw ex;
		}
		AddAttachment(leafName, data);
	}

	private void DeleteCore(SPResourcePath leafName, Guid attachmentRowId, ArrayList listDeleted, ArrayList listNamesDeleted)
	{
		int num = ((!(leafName != null)) ? FindIndexById(attachmentRowId) : FindIndexByFileName(leafName));
		if (num >= Count)
		{
			throw new ArgumentOutOfRangeException((leafName != null) ? "leafName" : "attachmentRowId");
		}
		SPAttachment sPAttachment = (SPAttachment)m_Attachments[num];
		if (sPAttachment.ROWID != Guid.Empty)
		{
			listDeleted.Add(sPAttachment.ROWID);
			listNamesDeleted.Add(sPAttachment.FileName.DecodedUrl);
		}
		else
		{
			m_AttachmentsToBeAdded.Remove(sPAttachment);
		}
		m_Attachments.RemoveAt(num);
	}

	public void Delete(string leafName)
	{
		SPResourcePath leafName2 = CanonicalizeFileName(leafName);
		Delete(leafName2);
	}

	public void Delete(SPResourcePath leafName)
	{
		DeleteCore(leafName, Guid.Empty, m_AttachmentsToBeDeleted, m_AttachmentNamesToBeDeleted);
	}

	internal void Delete(Guid attachmentRowId)
	{
		DeleteCore(null, attachmentRowId, m_AttachmentsToBeDeleted, m_AttachmentNamesToBeDeleted);
	}

	public void Recycle(string leafName)
	{
		SPResourcePath leafName2 = CanonicalizeFileName(leafName);
		Recycle(leafName2);
	}

	public void Recycle(SPResourcePath leafName)
	{
		DeleteCore(leafName, Guid.Empty, m_AttachmentsToBeRecycled, m_AttachmentNamesToBeRecycled);
	}

	internal void Recycle(Guid attachmentRowId)
	{
		DeleteCore(null, attachmentRowId, m_AttachmentsToBeRecycled, m_AttachmentNamesToBeRecycled);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableIncludeAsNotImplemented]
	void ICollection.CopyTo(Array array, int index)
	{
		m_Attachments.CopyTo(array, index);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator GetEnumerator()
	{
		return new SPAttachmentsEnumerator(m_Attachments.GetEnumerator());
	}

	internal static SPResourcePath CanonicalizeFileName(string fileName)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			return SPResourcePath.FromDecodedUrl(fileName);
		}
		fileName = fileName.Replace('\\', '/');
		fileName = SPUtility.GetUrlFileName(fileName);
		return SPResourcePath.FromDecodedUrl(fileName);
	}
}
