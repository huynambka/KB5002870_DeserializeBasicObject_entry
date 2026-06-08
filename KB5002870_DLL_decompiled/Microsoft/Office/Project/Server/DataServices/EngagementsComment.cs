using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("CommentId")]
[EntitySet("EngagementsComments")]
public class EngagementsComment : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid _EngagementId;

	private string _EngagementName;

	private Guid _CommentId;

	private string _CommentMessage;

	private DateTime? _CommentCreatedDate;

	private Guid? _AuthorId;

	private string _AuthorName;

	private Engagement _Engagement;

	public Guid EngagementId
	{
		get
		{
			return _EngagementId;
		}
		set
		{
			_EngagementId = value;
			OnPropertyChanged("EngagementId");
		}
	}

	public string EngagementName
	{
		get
		{
			return _EngagementName;
		}
		set
		{
			_EngagementName = value;
			OnPropertyChanged("EngagementName");
		}
	}

	public Guid CommentId
	{
		get
		{
			return _CommentId;
		}
		set
		{
			_CommentId = value;
			OnPropertyChanged("CommentId");
		}
	}

	public string CommentMessage
	{
		get
		{
			return _CommentMessage;
		}
		set
		{
			_CommentMessage = value;
			OnPropertyChanged("CommentMessage");
		}
	}

	public DateTime? CommentCreatedDate
	{
		get
		{
			return _CommentCreatedDate;
		}
		set
		{
			_CommentCreatedDate = value;
			OnPropertyChanged("CommentCreatedDate");
		}
	}

	public Guid? AuthorId
	{
		get
		{
			return _AuthorId;
		}
		set
		{
			_AuthorId = value;
			OnPropertyChanged("AuthorId");
		}
	}

	public string AuthorName
	{
		get
		{
			return _AuthorName;
		}
		set
		{
			_AuthorName = value;
			OnPropertyChanged("AuthorName");
		}
	}

	public Engagement Engagement
	{
		get
		{
			return _Engagement;
		}
		set
		{
			_Engagement = value;
			OnPropertyChanged("Engagement");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}
