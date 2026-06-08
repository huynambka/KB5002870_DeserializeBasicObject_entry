using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Properties;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.PWA.StatusingLib.NodeConsistencyMapping;

internal class ResName : Microsoft.Office.Project.DataEdit.Properties.Property
{
	public ResName()
		: base(PJUtility.GetLocalizedString("CORE_STATUSING_RESNAME_FIELD_LBL"), new PropertyAttribute("RES_NAME", 201326623u, 2, ConversionType.String, Security.FieldGroupID.NormalField, typeof(string)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IRscData)component).name;
	}

	public override void SetValue(object component, object value)
	{
		((IRscData)component).name = (string)value;
	}
}
