using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class Stop : Property
{
	public Stop(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_STOP_DATE", 251658254u, 3, ConversionType.FinishDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).dtStop;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).dtStop = (DateTime)value;
	}
}
