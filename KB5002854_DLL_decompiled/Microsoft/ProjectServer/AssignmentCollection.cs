using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

public abstract class AssignmentCollection : PJClientCallable
{
	internal const string UrlSegment = "Assignments";

	private Guid? _resId;

	private Guid? _taskId;

	private Lazy<Uri> _urlPath;

	internal Project ProjectEntity { get; set; }

	internal ProjectDataSet ProjectData { get; set; }

	protected Guid? ResId
	{
		get
		{
			return _resId;
		}
		set
		{
			_resId = value;
		}
	}

	protected Guid? TaskId
	{
		get
		{
			return _taskId;
		}
		set
		{
			_taskId = value;
		}
	}

	internal Uri UrlPath => _urlPath.Value;

	protected AssignmentCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[3] { ProjectEntity.UrlPath, "Assignments", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	protected bool IncludeInFilter(Guid resId, Guid taskId)
	{
		if (!_resId.HasValue || resId == _resId.Value)
		{
			if (_taskId.HasValue)
			{
				return taskId == _taskId.Value;
			}
			return true;
		}
		return false;
	}

	protected bool IncludeInFilter(ProjectResource resource, Task task)
	{
		if (resource != null && task != null)
		{
			return IncludeInFilter(resource.Id, task.Id);
		}
		return false;
	}
}
