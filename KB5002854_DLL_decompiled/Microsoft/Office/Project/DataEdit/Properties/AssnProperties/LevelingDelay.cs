using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class LevelingDelay : Property
{
	public LevelingDelay(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_LEVELING_DELAY", 251658284u, 3, ConversionType.Duration, Security.FieldGroupID.NormalField, typeof(RelTime)))
	{
	}

	public override object GetValue(object component)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((IAssnData)component).levelingDelay;
	}

	public override void SetValue(object component, object value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((IAssnData)component).levelingDelay = (RelTime)value;
	}
}
