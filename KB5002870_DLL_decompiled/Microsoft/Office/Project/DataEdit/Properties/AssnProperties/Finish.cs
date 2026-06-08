using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class Finish : Property
{
	public Finish(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_FINISH_DATE", 251658253u, 3, ConversionType.FinishDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).dtFinish;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).dtFinish = (DateTime)value;
	}
}
