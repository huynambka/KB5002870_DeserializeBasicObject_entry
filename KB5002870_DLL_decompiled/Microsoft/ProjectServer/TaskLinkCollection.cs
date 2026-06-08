using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

public abstract class TaskLinkCollection : PJClientCallable
{
	internal const string UrlSegment = "TaskLinks";

	private Guid? _startId;

	private Guid? _endId;

	private Lazy<Uri> _urlPath;

	internal Project ProjectEntity { get; set; }

	internal ProjectDataSet ProjectData { get; set; }

	protected Guid? StartId
	{
		get
		{
			return _startId;
		}
		set
		{
			_startId = value;
		}
	}

	protected Guid? EndId
	{
		get
		{
			return _endId;
		}
		set
		{
			_endId = value;
		}
	}

	internal Uri UrlPath => _urlPath.Value;

	protected TaskLinkCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[3] { ProjectEntity.UrlPath, "TaskLinks", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	protected bool IncludeInFilter(Guid startId, Guid endId)
	{
		if (!_startId.HasValue || startId == _startId.Value)
		{
			if (_endId.HasValue)
			{
				return endId == _endId.Value;
			}
			return true;
		}
		return false;
	}

	protected bool IncludeInFilter(Task start, Task end)
	{
		if (start != null && end != null)
		{
			return IncludeInFilter(start.Id, end.Id);
		}
		return false;
	}
}
