using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class Resume : Property
{
	public Resume(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_RESUME_DATE", 251658255u, 3, ConversionType.StartDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).dtResume;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).dtResume = (DateTime)value;
	}
}
