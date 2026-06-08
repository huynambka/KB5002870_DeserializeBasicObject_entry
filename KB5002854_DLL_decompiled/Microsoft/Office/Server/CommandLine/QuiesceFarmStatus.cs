using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.CommandLine;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class QuiesceFarmStatus : CommandBase
{
	public override string HelpMessage => string.Empty;

	public override void MakeDefaultParameters()
	{
	}

	public override void Execute()
	{
		QuiesceFarmStatusExecute(m_OutputBuilder);
		m_Outcome = Result.Success;
	}

	internal static void QuiesceFarmStatusExecute(StringBuilder outputBuilder)
	{
		SessionStateService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SessionStateService>(string.Empty);
		switch (value.QuiesceState)
		{
		case SessionStateService.QuiesceMode.Normal:
			outputBuilder.Append(StringResourceManager.GetString("QuiescingCommandNotQuiescing"));
			break;
		case SessionStateService.QuiesceMode.Quiescing:
		{
			DateTime dateTime = value.QuiesceEndTime();
			outputBuilder.Append(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("QuiescingCommandFarmIsQuiescing"), new object[1] { dateTime.ToString(CultureInfo.CurrentCulture) }));
			break;
		}
		case SessionStateService.QuiesceMode.Quiesced:
			outputBuilder.Append(StringResourceManager.GetString("QuiescingCommandFarmIsQuiesced"));
			break;
		}
	}
}
