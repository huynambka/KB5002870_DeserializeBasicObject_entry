using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics;

internal class PurgeArdbStateMachine
{
	private const string Key = "Step";

	internal static void SetInitialStep(Dictionary<string, string> analysisConfig)
	{
		if (InitialStepNotSet(analysisConfig))
		{
			analysisConfig["Step"] = PurgeArdbStep.FullDump.ToString();
		}
	}

	internal static bool InitialStepNotSet(Dictionary<string, string> analysisConfig)
	{
		if (!analysisConfig.ContainsKey("Step"))
		{
			return true;
		}
		PurgeArdbStep purgeArdbStep = Parse(analysisConfig["Step"]);
		return purgeArdbStep == PurgeArdbStep.NoValue;
	}

	internal static PurgeArdbStepChange SetNextStep(Dictionary<string, string> analysisConfig)
	{
		if (analysisConfig.ContainsKey("Step"))
		{
			PurgeArdbStep purgeArdbStep = Parse(analysisConfig["Step"]);
			PurgeArdbStep purgeArdbStep2 = NextStep(purgeArdbStep);
			analysisConfig["Step"] = purgeArdbStep2.ToString();
			return new PurgeArdbStepChange(purgeArdbStep, purgeArdbStep2);
		}
		SetInitialStep(analysisConfig);
		return new PurgeArdbStepChange(PurgeArdbStep.FullDump, PurgeArdbStep.FullDump);
	}

	internal static PurgeArdbStepChange Reset(Dictionary<string, string> analysisConfig)
	{
		PurgeArdbStep previous = PurgeArdbStep.NoValue;
		if (analysisConfig.ContainsKey("Step"))
		{
			previous = Parse(analysisConfig["Step"]);
		}
		PurgeArdbStep purgeArdbStep = PurgeArdbStep.NoValue;
		analysisConfig["Step"] = purgeArdbStep.ToString();
		return new PurgeArdbStepChange(previous, purgeArdbStep);
	}

	internal static bool Done(Dictionary<string, string> analysisConfig)
	{
		if (analysisConfig.ContainsKey("Step"))
		{
			return PurgeArdbStep.Done == Parse(analysisConfig["Step"]);
		}
		return false;
	}

	internal static string CurrentStep(Dictionary<string, string> analysisConfig)
	{
		if (analysisConfig.ContainsKey("Step"))
		{
			return Parse(analysisConfig["Step"]).ToString();
		}
		return PurgeArdbStep.NoValue.ToString();
	}

	internal static PurgeArdbStep Parse(string step)
	{
		return (PurgeArdbStep)Enum.Parse(typeof(PurgeArdbStep), step);
	}

	internal static string NextStep(string step)
	{
		return NextStep(Parse(step)).ToString();
	}

	internal static PurgeArdbStep NextStep(PurgeArdbStep step)
	{
		return step switch
		{
			PurgeArdbStep.NoValue => PurgeArdbStep.FullDump, 
			PurgeArdbStep.FullDump => PurgeArdbStep.FindUnmatched, 
			PurgeArdbStep.FindUnmatched => PurgeArdbStep.Delete, 
			PurgeArdbStep.Delete => PurgeArdbStep.Done, 
			_ => PurgeArdbStep.Done, 
		};
	}
}
