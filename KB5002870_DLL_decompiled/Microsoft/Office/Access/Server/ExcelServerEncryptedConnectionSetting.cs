using Microsoft.Office.Access.Server.Administration;

namespace Microsoft.Office.Access.Server;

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
