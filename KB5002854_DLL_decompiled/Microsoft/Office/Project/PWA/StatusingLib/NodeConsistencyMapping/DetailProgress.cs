using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Properties;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.StatusingLib.NodeConsistencyMapping;

internal class DetailProgress : Microsoft.Office.Project.DataEdit.Properties.Property
{
	public DetailProgress()
		: base(PJUtility.GetLocalizedString("CORE_STATUSING_PROGRESS_FIELD_LBL"), new PropertyAttribute("DetailProgress", 0u, 3, ConversionType.Invalid, Security.FieldGroupID.NormalField, null))
	{
	}

	public override object GetValue(object component)
	{
		return null;
	}

	public override void SetValue(object component, object value)
	{
	}
}
