using System;
using System.Xml;

namespace Microsoft.SharePoint.WebControls;

internal class CachedXmlDocument : ICacheableErrorObject
{
	private DateTime _timeOfLastCachecheck;

	private DateTime _timeOfLastModified;

	private XmlDocument _dataDocument;

	private Exception _exceptionObject;

	public DateTime LastCacheCheck
	{
		get
		{
			return _timeOfLastCachecheck;
		}
		set
		{
			_timeOfLastCachecheck = value;
		}
	}

	public DateTime LastModifiedOfDoc
	{
		get
		{
			return _timeOfLastModified;
		}
		set
		{
			_timeOfLastModified = value;
		}
	}

	public XmlDocument DataDocument
	{
		get
		{
			return _dataDocument;
		}
		set
		{
			_dataDocument = value;
		}
	}

	public Exception ExceptionObject
	{
		get
		{
			return _exceptionObject;
		}
		set
		{
			_exceptionObject = value;
		}
	}

	public bool IsObjectInErrorState
	{
		get
		{
			if (ExceptionObject != null)
			{
				return true;
			}
			return false;
		}
	}
}
