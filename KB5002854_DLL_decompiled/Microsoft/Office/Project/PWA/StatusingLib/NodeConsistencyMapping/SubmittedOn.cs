using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Properties;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.PWA.StatusingLib.NodeConsistencyMapping;

internal class SubmittedOn : Microsoft.Office.Project.DataEdit.Properties.Property
{
	public SubmittedOn()
		: base(PJUtility.GetLocalizedString("CORE_STATUSING_SUBMITTEDON_FIELD_LBL"), new PropertyAttribute("WASSN_SEND_UPDATE_DATE", 0u, 3, ConversionType.Date, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).submittedOn;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).submittedOn = (DateTime)value;
	}
}
