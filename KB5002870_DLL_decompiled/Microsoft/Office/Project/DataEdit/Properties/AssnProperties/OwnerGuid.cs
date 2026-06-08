using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class OwnerGuid : Property
{
	public OwnerGuid(string displayname)
		: base(displayname, new PropertyAttribute("RES_UID_OWNER", 251658296u, 3, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).ownerGuid;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).ownerGuid = (Guid)value;
	}
}
