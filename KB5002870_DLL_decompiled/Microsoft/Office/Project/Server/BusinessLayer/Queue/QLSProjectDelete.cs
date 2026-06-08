using System;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QLSProjectDelete : QLSWithLazyBlob<QLSProjectDeleteBlob>
{
	public Guid ProjectUID
	{
		get
		{
			return base.QLSBlob.ProjectUID;
		}
		set
		{
			base.QLSBlob.ProjectUID = value;
		}
	}

	public string ProjectName
	{
		get
		{
			return base.QLSBlob.ProjectName;
		}
		set
		{
			base.QLSBlob.ProjectName = value;
		}
	}

	public Guid ProjectVersionUID
	{
		get
		{
			return base.QLSBlob.ProjectVersionUID;
		}
		set
		{
			base.QLSBlob.ProjectVersionUID = value;
		}
	}

	public Guid WSTSServerUID
	{
		get
		{
			return base.QLSBlob.WSTSServerUID;
		}
		set
		{
			base.QLSBlob.WSTSServerUID = value;
		}
	}

	public string WSTSSubwebName
	{
		get
		{
			return base.QLSBlob.WSTSSubwebName;
		}
		set
		{
			base.QLSBlob.WSTSSubwebName = value;
		}
	}

	public QLSProjectDelete(object blob)
		: base(blob)
	{
	}
}
