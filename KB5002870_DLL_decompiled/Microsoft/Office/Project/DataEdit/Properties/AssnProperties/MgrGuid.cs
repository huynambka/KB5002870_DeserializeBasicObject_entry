using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class MgrGuid : Property
{
	public MgrGuid(string displayname)
		: base(displayname, new PropertyAttribute("WRES_UID_MANAGER", 251658245u, 3, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).mgrGuid;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).mgrGuid = (Guid)value;
	}
}
