using System;
using Microsoft.Search.Administration.CommandLine;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.CommandLine;

internal class SearchDiacriticsSensitiveCommand : CommandBase
{
	internal override string HelpMessage => "    -searchapp <search application name>\r\n            [-setstatus <True|False>] \r\n            [-noreset]\r\n            [-force]";

	internal override void MakeDefaultParameters()
	{
		base.Parameters.Add("ssp", new Parameter("ssp", new Field(null, required: true), new ExistingSearchAppValidator()));
		base.Parameters.Add("setstatus", new Parameter("setstatus", new Field(null, required: false), new BooleanValidator()));
		base.Parameters.Add("noreset", new Parameter("noreset", new Field(null, required: false), null));
		base.Parameters.Add("force", new Parameter("force", new Field(null, required: false), null));
	}

	internal override void Execute()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		m_Outcome = Result.Success;
		try
		{
			if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoFarm));
			}
			Parameter parameter = base.Parameters["ssp"];
			string value = parameter.GetValue();
			SearchServiceApplication applicationByName = SearchServiceApplication.GetApplicationByName(value);
			if ((SPPersistedObject)(object)applicationByName == (SPPersistedObject)null || (int)((SPPersistedObject)applicationByName).Status != 0)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
			}
			if (applicationByName.DiacriticSensitive)
			{
				Console.WriteLine(StringResourceManager.GetString(LocStringId.stsadm_DiacriticSensitiveOn));
			}
			else
			{
				Console.WriteLine(StringResourceManager.GetString(LocStringId.stsadm_DiacriticSensitiveOff));
			}
			parameter = base.Parameters["setstatus"];
			if (!parameter.IsSpecified)
			{
				return;
			}
			string value2 = parameter.GetValue();
			bool flag = bool.Parse(value2);
			if (applicationByName.DiacriticSensitive == flag)
			{
				Console.WriteLine(StringResourceManager.GetString(LocStringId.stsadm_NochangeRequired));
				return;
			}
			parameter = base.Parameters["noreset"];
			bool flag2 = !parameter.IsSpecified;
			parameter = base.Parameters["force"];
			if (!flag2 || parameter.IsSpecified || Continue(StringResourceManager.GetString(LocStringId.stsadm_ResetPrompt), StringResourceManager.GetString(LocStringId.stsadm_OperationCanceled)))
			{
				applicationByName.DiacriticSensitive = flag;
				((SPPersistedObject)applicationByName).Update();
				if (flag)
				{
					Console.WriteLine(StringResourceManager.GetString(LocStringId.stsadm_DiacriticSensitiveOn));
				}
				else
				{
					Console.WriteLine(StringResourceManager.GetString(LocStringId.stsadm_DiacriticSensitiveOff));
				}
				if (flag2)
				{
					Console.WriteLine(StringResourceManager.GetString(LocStringId.stsadm_ResettingIndex));
					applicationByName.Reset(disableAlerts: true);
				}
			}
		}
		catch (Exception ex)
		{
			m_OutputBuilder.Append(ex.Message);
			m_Outcome = Result.Error;
		}
	}
}
