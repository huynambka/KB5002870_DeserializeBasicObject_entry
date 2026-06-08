using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management.Automation;
using System.Management.Automation.Runspaces;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class PowerShellInvoker
{
	public List<string> Modules { get; private set; }

	public List<string> Commands { get; private set; }

	public Dictionary<string, object> InputVariables { get; private set; }

	public List<string> OutputVariableNames { get; private set; }

	public List<string> LoggedVariableNames { get; private set; }

	public PowerShellInvoker()
	{
		Modules = new List<string>();
		Commands = new List<string>();
		InputVariables = new Dictionary<string, object>();
		OutputVariableNames = new List<string>();
		LoggedVariableNames = new List<string>();
	}

	public IDictionary<string, object> Execute()
	{
		InitialSessionState val = InitialSessionState.CreateDefault();
		if (Modules.Any())
		{
			val.ImportPSModule(Modules.ToArray());
		}
		Runspace val2 = RunspaceFactory.CreateRunspace(val);
		try
		{
			val2.Open();
			foreach (KeyValuePair<string, object> inputVariable in InputVariables)
			{
				val2.SessionStateProxy.SetVariable(inputVariable.Key, inputVariable.Value);
			}
			Pipeline val3 = val2.CreatePipeline();
			try
			{
				foreach (string command in Commands)
				{
					val3.Commands.AddScript(command);
				}
				ULS.SendTraceTag(2487899u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Executing script: '{0}' with the following variables: '{1}'.", string.Join("; ", Commands), string.Join(";", InputVariables.Select((KeyValuePair<string, object> inputVariable) => string.Format(CultureInfo.InvariantCulture, "[{0} = {1}]", new object[2]
				{
					inputVariable.Key,
					(inputVariable.Value ?? "{null}").ToString()
				}))));
				val3.Invoke();
				LogRequestedVariables(val2);
				if (val3.Error.Count > 0)
				{
					List<string> list = new List<string>();
					while (!val3.Error.EndOfPipeline)
					{
						object obj = val3.Error.Read();
						PSObject val4 = (PSObject)((obj is PSObject) ? obj : null);
						if (val4 != null)
						{
							object baseObject = val4.BaseObject;
							ErrorRecord val5 = (ErrorRecord)((baseObject is ErrorRecord) ? baseObject : null);
							if (val5 != null)
							{
								list.Add(string.Format(CultureInfo.InvariantCulture, "Error in call to PowerShell function {0}\nMessage: {1}\nCategoryInfo: {2}\nFullyQualifiedErrorId: {3}", val5.InvocationInfo.MyCommand.Name, val5.Exception.Message, val5.CategoryInfo, val5.FullyQualifiedErrorId));
							}
						}
					}
					string text = "Errors reported:\n" + string.Join("\n\n", list);
					ULS.SendTraceTag(2487900u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Monitorable, "PowerShellInvoker.Execute: {0}", text);
					throw new ProvisioningException("PowerShell script failed." + text);
				}
				ULS.SendTraceTag(2487901u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "PowerShell script completed successfully.");
				Dictionary<string, object> dictionary = new Dictionary<string, object>(OutputVariableNames.Count);
				foreach (string outputVariableName in OutputVariableNames)
				{
					dictionary[outputVariableName] = val2.SessionStateProxy.GetVariable(outputVariableName);
				}
				return dictionary;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private void LogRequestedVariables(Runspace runspace)
	{
		ULS.SendTraceTag(2883679u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The following values were set as a result of running the script: " + string.Join("; ", LoggedVariableNames.Select((string name) => string.Format(CultureInfo.InvariantCulture, "[{0} = {1}]", new object[2]
		{
			name,
			runspace.SessionStateProxy.GetVariable(name)
		}))));
	}
}
