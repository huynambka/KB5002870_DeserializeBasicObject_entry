using System;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[Serializable]
internal sealed class ManageSocialData
{
	private bool _deleteChecked;

	private string _displayName;

	private long _recordId;

	private DateTime _lastModified;

	private string _title;

	private string _URL;

	private string _note;

	private long _commentID;

	private string _tag;

	private string _tagID;

	private bool _isPrivate;

	public bool DeleteChecked
	{
		get
		{
			return _deleteChecked;
		}
		set
		{
			_deleteChecked = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			_displayName = value;
		}
	}

	public long RecordId
	{
		get
		{
			return _recordId;
		}
		set
		{
			_recordId = value;
		}
	}

	public DateTime LastModified
	{
		get
		{
			return _lastModified;
		}
		set
		{
			_lastModified = value;
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	public string URL
	{
		get
		{
			return _URL;
		}
		set
		{
			_URL = value;
		}
	}

	public SocialItemKind Kind { get; set; }

	public string Note
	{
		get
		{
			return _note;
		}
		set
		{
			_note = value;
		}
	}

	public long CommentID
	{
		get
		{
			return _commentID;
		}
		set
		{
			_commentID = value;
		}
	}

	public string Tag
	{
		get
		{
			return _tag;
		}
		set
		{
			_tag = value;
		}
	}

	public string TagID
	{
		get
		{
			return _tagID;
		}
		set
		{
			_tagID = value;
		}
	}

	public bool IsPrivate
	{
		get
		{
			return _isPrivate;
		}
		set
		{
			_isPrivate = value;
		}
	}
}
