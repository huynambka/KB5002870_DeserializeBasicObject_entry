using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal abstract class ProjectCustomFieldValueBase : CustomFieldValueBase
{
	private Guid _projectUid;

	private bool _isDraftProject;

	private ProjectDataSet _projectData;

	protected Guid ProjectUid => _projectUid;

	protected bool IsDraftProject => _isDraftProject;

	protected ProjectDataSet ProjectData => _projectData;

	protected override LookupTableCollection _lookupTables
	{
		get
		{
			if (_projectUid == Guid.Empty)
			{
				return LookupTableCollection.Instance;
			}
			return new LookupTableCollection(_projectUid, _isDraftProject);
		}
	}

	protected ProjectCustomFieldValueBase(Guid projectUid, bool isDraftProject, ProjectDataSet projectData, CustomFieldDataSet.CustomFieldsRow customField)
		: base(customField)
	{
		_isDraftProject = isDraftProject;
		_projectUid = projectUid;
		_projectData = projectData;
	}
}
