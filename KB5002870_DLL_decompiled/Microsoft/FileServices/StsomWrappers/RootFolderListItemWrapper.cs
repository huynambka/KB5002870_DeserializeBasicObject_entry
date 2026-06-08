using System;
using System.Collections;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.StsomWrappers;

internal class RootFolderListItemWrapper : ISPListItemWrapper, ISPFieldWrapperValueSource
{
	private readonly ISPListWrapper m_listWrapper;

	private readonly SPFolder m_rootFolder;

	public string ContentType => null;

	public string ContentTypeId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DateTime Created => m_listWrapper.Created;

	public ISPUserWrapper Creator => m_listWrapper.Creator;

	public string ETag => null;

	public int Id => 0;

	public SPFileLevel Level
	{
		get
		{
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Operation not allowed against the root folder");
		}
	}

	public ISPListWrapper List => m_listWrapper;

	public MediaServiceMetadata MediaServiceFastMetadata => null;

	public DateTime Modified => m_listWrapper.Modified;

	public ISPUserWrapper Modifier => m_listWrapper.Modifier;

	public string Name => "root";

	public Guid ParentUniqueId => Guid.Empty;

	public Hashtable Properties => m_rootFolder.Properties;

	public Guid UniqueId => m_rootFolder.UniqueId;

	public string Url => m_listWrapper.Url;

	public ISPListItemVersionsWrapper Versions
	{
		get
		{
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Operation not allowed against the root folder");
		}
	}

	public int VersionId
	{
		get
		{
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Operation not allowed against the root folder");
		}
	}

	public RootFolderListItemWrapper(SPFolder rootFolder)
	{
		if (rootFolder.ParentList.RootFolderUniqueId != rootFolder.UniqueId)
		{
			throw new ArgumentException("Provided argument is not a root folder", "rootFolder");
		}
		m_listWrapper = new SPListWrapper(rootFolder.ParentList);
		m_rootFolder = rootFolder;
	}

	public void Delete()
	{
		throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Operation not allowed against the root folder");
	}

	public object GetFieldValue(string fieldName)
	{
		throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Operation not allowed against the root folder");
	}

	public object GetFieldValue(ISPFieldWrapper spFieldWrapper)
	{
		throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Operation not allowed against the root folder");
	}

	public void Update(NamedClientValueCollection fieldValues = null)
	{
		throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Operation not allowed against the root folder");
	}
}
