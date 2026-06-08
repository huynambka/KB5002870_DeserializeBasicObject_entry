using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class DurDelay : Property
{
	public DurDelay(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_DELAY", 251658258u, 3, ConversionType.Duration, Security.FieldGroupID.NormalField, typeof(int)))
	{
	}

	public override object GetValue(object component)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((IAssnData)component).durDelay.Units;
	}

	public override void SetValue(object component, object value)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((IAssnData)component).durDelay = RelTime.FromWork((long)value);
	}
}
