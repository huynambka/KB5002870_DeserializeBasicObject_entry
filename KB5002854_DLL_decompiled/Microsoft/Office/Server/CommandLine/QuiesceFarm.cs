using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.CommandLine;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class QuiesceFarm : CommandBase
{
	public override string HelpMessage => string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("QuiesceFarmCommandHelp"), new object[1] { "maxduration" });

	public override void MakeDefaultParameters()
	{
		base.Parameters.Add("maxduration", new Parameter("maxduration", new Field(null, required: true), new QuiesceFarmDurationValidator()));
	}

	public override void Execute()
	{
		string value = base.Parameters["maxduration"].GetValue(0);
		uint num = uint.Parse(value, CultureInfo.InvariantCulture);
		SessionStateService value2 = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SessionStateService>(string.Empty);
		if (value2.QuiesceState != SessionStateService.QuiesceMode.Normal)
		{
			QuiesceFarmStatus.QuiesceFarmStatusExecute(m_OutputBuilder);
		}
		else
		{
			value2.Quiesce(TimeSpan.FromMinutes(num));
			((SPPersistedObject)value2).Update();
			DateTime dateTime = value2.QuiesceEndTime();
			m_OutputBuilder.Append(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("QuiescingCommandQuiescingEndTime"), new object[1] { dateTime.ToString(CultureInfo.CurrentCulture) }));
		}
		m_Outcome = Result.Success;
	}
}
