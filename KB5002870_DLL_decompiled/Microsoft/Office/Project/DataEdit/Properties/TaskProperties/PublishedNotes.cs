using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class PublishedNotes : Property
{
	public PublishedNotes(string displayname)
		: base(displayname, new PropertyAttribute("TASK_RTF_NOTES", 184549418u, 1, ConversionType.Invalid, Security.FieldGroupID.NormalField, typeof(ByteArray)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).publishedNotes;
	}

	public override void SetValue(object component, object value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		((ITaskData)component).publishedNotes = (ByteArray)value;
	}
}
