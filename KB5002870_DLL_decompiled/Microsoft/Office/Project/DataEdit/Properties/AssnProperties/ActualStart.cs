using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class ActualStart : Property
{
	public ActualStart(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_ACT_START", 251658256u, 3, ConversionType.StartDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).dtActualStart;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).dtActualStart = (DateTime)value;
	}
}
