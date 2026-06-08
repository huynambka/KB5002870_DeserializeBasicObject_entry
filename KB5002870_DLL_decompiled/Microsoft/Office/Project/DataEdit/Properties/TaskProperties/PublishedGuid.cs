using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class PublishedGuid : Property
{
	public PublishedGuid(string displayname)
		: base(displayname, new PropertyAttribute("TASK_PUBLISHED_UID", 184549419u, 1, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).publishedGuid;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).publishedGuid = (Guid)value;
	}
}
