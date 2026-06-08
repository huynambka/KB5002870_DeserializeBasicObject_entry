using System;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

[DataContract]
internal class TaskLink : ITaskLink, ILink
{
	private IDuration _lagDuration;

	[DataMember]
	public Guid Key { get; set; }

	[DataMember]
	public LinkType Type { get; set; }

	[DataMember]
	[JsonIgnore]
	public double OptIdx { get; set; }

	[DataMember]
	[JsonIgnore]
	public GridDuration GridDuration { get; set; }

	public IDuration LagDuration
	{
		get
		{
			if (_lagDuration != null)
			{
				return _lagDuration;
			}
			return GridDuration;
		}
		set
		{
			_lagDuration = value;
		}
	}

	[DataMember]
	public string ProjectName { get; set; }

	[JsonIgnore]
	public int? TaskId { get; set; }

	[JsonIgnore]
	TaskLinkType ITaskLink.Type => (TaskLinkType)Enum.ToObject(typeof(TaskLinkType), (int)Type);

	[JsonIgnore]
	object ILink.Key => Key;

	public static int CompareTaskLinks(object x, object y, bool strict)
	{
		TaskLink taskLink = x as TaskLink;
		TaskLink taskLink2 = y as TaskLink;
		if (taskLink == null || taskLink2 == null)
		{
			if (taskLink != null || taskLink2 == null)
			{
				if (taskLink == null || taskLink2 != null)
				{
					return 0;
				}
				return 1;
			}
			return -1;
		}
		return Convert.ToInt32(Math.Ceiling(taskLink.OptIdx - taskLink2.OptIdx));
	}
}
