using System.Reflection;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.CommandLine;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class UnQuiesceFarm : CommandBase
{
	public override string HelpMessage => string.Empty;

	public override void MakeDefaultParameters()
	{
	}

	public override void Execute()
	{
		SessionStateService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SessionStateService>(string.Empty);
		if (value.QuiesceState == SessionStateService.QuiesceMode.Normal)
		{
			QuiesceFarmStatus.QuiesceFarmStatusExecute(m_OutputBuilder);
		}
		else
		{
			value.Unquiesce();
			((SPPersistedObject)value).Update();
		}
		m_Outcome = Result.Success;
	}
}
