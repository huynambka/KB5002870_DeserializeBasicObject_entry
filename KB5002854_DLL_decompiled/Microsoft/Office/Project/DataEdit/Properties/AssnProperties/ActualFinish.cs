using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class ActualFinish : Property
{
	public ActualFinish(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_ACT_FINISH", 251658257u, 3, ConversionType.FinishDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).dtActualFinish;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).dtActualFinish = (DateTime)value;
	}
}
