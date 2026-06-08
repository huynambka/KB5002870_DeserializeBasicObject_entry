using Microsoft.Office.Access.Services.Administration;

namespace Microsoft.Office.Access.Services;

internal sealed class ExcelServerEncryptedConnectionSetting : EnumSetting<EncryptedConnectionMode>
{
	internal ExcelServerEncryptedConnectionSetting()
	{
	}

	internal override void SetDefaultValue()
	{
		SetValueDirect(EncryptedConnectionMode.None);
	}
}
