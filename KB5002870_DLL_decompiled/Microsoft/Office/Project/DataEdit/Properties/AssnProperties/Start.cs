using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class Start : Property
{
	public Start(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_START_DATE", 251658252u, 3, ConversionType.StartDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).dtStart;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).dtStart = (DateTime)value;
	}
}
