using System;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript;

internal interface IPartToPartScriptEntry
{
	void Execute(Document document);

	bool TryExecute(Document document, out Exception exception);
}
