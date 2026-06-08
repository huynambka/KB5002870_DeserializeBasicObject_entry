using System;
using System.Collections;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.FileSync;

namespace Microsoft.FileServices.StsomWrappers;

internal class SyncRecordListItemWrapper : ISPListItemWrapper, ISPFieldWrapperValueSource
{
	private readonly SyncRecordBase m_syncRecord;

	private MediaServiceMetadata m_mediaServiceFastMetadata;

	public string ContentType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string ContentTypeId
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public DateTime Created
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public ISPUserWrapper Creator
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string ETag
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public int Id
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public SPFileLevel Level
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public ISPListWrapper List
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public MediaServiceMetadata MediaServiceFastMetadata
	{
		get
		{
			if (m_mediaServiceFastMetadata == null)
			{
				string mediaServiceFastMetadata = m_syncRecord.MediaServiceFastMetadata;
				if (mediaServiceFastMetadata != null)
				{
					m_mediaServiceFastMetadata = MediaServiceMetadata.DeserializeMetadata(mediaServiceFastMetadata);
				}
			}
			return m_mediaServiceFastMetadata;
		}
	}

	public DateTime Modified
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public ISPUserWrapper Modifier
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string Name
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public Guid ParentUniqueId
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public Hashtable Properties { get; private set; }

	public Guid UniqueId
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string Url
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public int VersionId
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public ISPListItemVersionsWrapper Versions
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public SyncRecordListItemWrapper(SyncRecordBase syncRecord)
	{
		if (syncRecord == null)
		{
			throw new ArgumentNullException("syncRecord");
		}
		m_syncRecord = syncRecord;
		Properties = new Hashtable();
		if (m_syncRecord.DatePictureTaken.Year > 1 || m_syncRecord.DatePictureTaken.Month > 1 || m_syncRecord.DatePictureTaken.Day > 1)
		{
			Properties["vti_exif_DatePictureTaken"] = m_syncRecord.DatePictureTaken;
		}
	}

	public void Delete()
	{
		throw new NotImplementedException();
	}

	public object GetFieldValue(string fieldName)
	{
		throw new NotImplementedException();
	}

	public object GetFieldValue(ISPFieldWrapper spFieldWrapper)
	{
		throw new NotImplementedException();
	}

	public void Update(NamedClientValueCollection fieldValues = null)
	{
		throw new NotImplementedException();
	}
}
