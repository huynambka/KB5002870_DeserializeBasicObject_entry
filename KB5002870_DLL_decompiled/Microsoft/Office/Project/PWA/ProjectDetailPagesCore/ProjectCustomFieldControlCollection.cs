using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class ProjectCustomFieldControlCollection
{
	private Dictionary<Guid, ProjectCustomFieldControl> projectFieldCollection;

	internal static ProjectCustomFieldControlCollection GetInstance(IEnumerable<Control> allWebControls)
	{
		Dictionary<Guid, ProjectCustomFieldControl> projectFields = new Dictionary<Guid, ProjectCustomFieldControl>();
		AddProjectFieldPartControls(projectFields, allWebControls);
		return new ProjectCustomFieldControlCollection(projectFields);
	}

	private static void AddProjectFieldPartControls(Dictionary<Guid, ProjectCustomFieldControl> projectFields, IEnumerable<Control> controlCollection)
	{
		new Dictionary<string, Control>();
		foreach (Control item in controlCollection)
		{
			if (ProjectCustomFieldControl.IsProjectFieldPartControl(item))
			{
				ProjectCustomFieldControl.AddControlToCollection(projectFields, item);
			}
		}
	}

	protected ProjectCustomFieldControlCollection(Dictionary<Guid, ProjectCustomFieldControl> projectFields)
	{
		projectFieldCollection = projectFields;
	}

	public ProjectCustomFieldControl ControlForCustomField(Guid customFieldId)
	{
		if (projectFieldCollection.TryGetValue(customFieldId, out var value) && value.ValuePlaceHolder != null)
		{
			return value;
		}
		return null;
	}
}
