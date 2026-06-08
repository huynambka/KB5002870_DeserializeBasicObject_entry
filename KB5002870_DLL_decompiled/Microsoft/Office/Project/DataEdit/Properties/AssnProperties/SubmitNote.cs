using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class SubmitNote : Property
{
	public SubmitNote(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_COMMENTS", 251658287u, 3, ConversionType.String, Security.FieldGroupID.NormalField, typeof(string)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).submitNote;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).submitNote = (string)value;
	}
}
