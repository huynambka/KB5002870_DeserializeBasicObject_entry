using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class AssnGuid : Property
{
	public AssnGuid(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_UID", 251658241u, 3, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).assnGuid;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).assnGuid = (Guid)value;
	}
}
