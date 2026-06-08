using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class RscGuid : Property
{
	public RscGuid(string displayname)
		: base(displayname, new PropertyAttribute("RES_UID", 251658243u, 3, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).rscGuid;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).rscGuid = (Guid)value;
	}
}
