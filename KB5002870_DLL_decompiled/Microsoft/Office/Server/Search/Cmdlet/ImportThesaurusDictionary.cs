using System;
using System.Collections.Generic;
using System.IO;
using System.Management.Automation;
using System.Runtime.InteropServices;
using Microsoft.Ceres.ContentEngine.ComponentClient;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Import", "SPEnterpriseSearchThesaurus", SupportsShouldProcess = true)]
internal sealed class ImportThesaurusDictionary : SPCmdlet
{
	[Guid("8F97F311-4698-4433-9231-00825456DD4D")]
	internal class DictionaryImportCmdletsSettings : SPPersistedObject
	{
		[Persisted]
		private Guid lastRunningFlowId;

		public Guid LastRunningFlowId
		{
			get
			{
				return lastRunningFlowId;
			}
			set
			{
				lastRunningFlowId = value;
				((SPPersistedObject)this).Update(true);
			}
		}

		public DictionaryImportCmdletsSettings()
		{
		}

		public DictionaryImportCmdletsSettings(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}
	}

	private const string ThesaurusDeploymentFlow = "Microsoft.ThesaurusDeployment";

	private DictionaryImportCmdletsSettings settings;

	[Parameter(Mandatory = true)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Parameter(Mandatory = true, HelpMessage = "Specify the UNC path to the CSV file.")]
	public string FileName
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["FileName"];
		}
		set
		{
			((SPCmdlet)this).Fields["FileName"] = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		SearchServiceApplication val = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		settings = GetSettings(val);
		LinguisticComponentsStatusProperties val2 = new LinguisticComponentsStatusProperties(val);
		if (val2.FailedToRetrieve)
		{
			((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)2002));
		}
		else if (!val2.ThesaurusEnabled)
		{
			((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)2060));
		}
		SystemClient systemClient = val.GetSystemClient((IList<Uri>)null);
		try
		{
			CtsConnection val3 = new CtsConnection(systemClient);
			try
			{
				FlowExecutionInfo flowStatus = val3.GetFlowStatus(settings.LastRunningFlowId);
				if (flowStatus != null && flowStatus.Name == "Microsoft.ThesaurusDeployment" && (int)flowStatus.State != 8 && (int)flowStatus.State != 6 && (int)flowStatus.State != 10)
				{
					((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)2062));
					ULS.SendTraceTag(1603672u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Another instance of the Import.SPEnterpriseSearchThesaurus cmdlet is already running for flow {0} with status:{1}.", flowStatus.FlowIdentifier, flowStatus.State);
					return;
				}
				Uri uri = null;
				try
				{
					uri = new Uri(FileName);
				}
				catch (UriFormatException)
				{
					((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(StringResourceManager.GetString((LocStringId)2064)), (ErrorCategory)21, (object)this);
				}
				if (!uri.IsUnc)
				{
					((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(StringResourceManager.GetString((LocStringId)2064)), (ErrorCategory)21, (object)this);
				}
				if (!File.Exists(FileName))
				{
					((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(StringResourceManager.GetString((LocStringId)2063)), (ErrorCategory)21, (object)this);
				}
				string value = Guid.NewGuid().ToString();
				IDictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary["FileName"] = FileName;
				dictionary["InjectSystemInfoOperators"] = "false";
				dictionary["SearchServiceApplicationId"] = ((SPPersistedObject)val).Id.ToString();
				dictionary["Correlation"] = value;
				dictionary["DictionaryName"] = "Microsoft.UserDictionaries.Thesaurus";
				DictionaryImport dictionaryImport = new DictionaryImport();
				dictionaryImport.Deploy(val3, FileName, "Microsoft.ThesaurusDeployment", dictionary, WriteMessage);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}

	private void WriteMessage(string message, bool exception, Guid flowId)
	{
		if (exception)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(message), (ErrorCategory)14, (object)this);
			return;
		}
		if (flowId != Guid.Empty)
		{
			settings.LastRunningFlowId = flowId;
		}
		((Cmdlet)this).WriteObject((object)message);
	}

	private DictionaryImportCmdletsSettings GetSettings(SearchServiceApplication ssa)
	{
		try
		{
			DictionaryImportCmdletsSettings dictionaryImportCmdletsSettings = ((SPPersistedObject)ssa).GetChild<DictionaryImportCmdletsSettings>();
			if ((SPPersistedObject)(object)dictionaryImportCmdletsSettings == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1603673u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Could not retrieve settings for Thesaurus Dictionary Deployment cmdlets, trying to create...");
				dictionaryImportCmdletsSettings = new DictionaryImportCmdletsSettings(string.Empty, (SPPersistedObject)(object)ssa, Guid.NewGuid());
			}
			return dictionaryImportCmdletsSettings;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1603674u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to create persisted dictionary deployment cmdlet settings: {0}", ex.Message);
			((Cmdlet)this).WriteWarning(ex.Message);
			throw;
		}
	}
}
