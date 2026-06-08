using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class ProjGuid : Property
{
	public ProjGuid(string displayname)
		: base(displayname, new PropertyAttribute("PROJ_UID", 251658244u, 3, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).projGuid;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).projGuid = (Guid)value;
	}
}
