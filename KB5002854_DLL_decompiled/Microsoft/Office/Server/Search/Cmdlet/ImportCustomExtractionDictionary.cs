using System;
using System.Collections.Generic;
using System.IO;
using System.Management.Automation;
using System.Runtime.InteropServices;
using Microsoft.Ceres.ContentEngine.ComponentClient;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Import", "SPEnterpriseSearchCustomExtractionDictionary", SupportsShouldProcess = true)]
internal sealed class ImportCustomExtractionDictionary : SPCmdlet
{
	[Guid("822E607E-A06E-450A-9855-09168A0A9391")]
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

	private const string CaseSensitiveDeploymentFlow = "Microsoft.CXDDeploymentCaseSensitive";

	private const string CaseInSensitiveDeploymentFlow = "Microsoft.CXDDeploymentCaseInSensitive";

	private DictionaryImportCmdletsSettings settings;

	private static readonly List<string> CaseSensitiveCustomExtractionDictionaries = new List<string> { "Microsoft.UserDictionaries.EntityExtraction.Custom.ExactWord.1", "Microsoft.UserDictionaries.EntityExtraction.Custom.ExactWordPart.1" };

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

	[Parameter(Mandatory = true, HelpMessage = "Specify the fully qualified name of the target dictionary to be deployed.")]
	[ValidateSet(new string[]
	{
		"Microsoft.UserDictionaries.EntityExtraction.Custom.Word.1", "Microsoft.UserDictionaries.EntityExtraction.Custom.Word.2", "Microsoft.UserDictionaries.EntityExtraction.Custom.Word.3", "Microsoft.UserDictionaries.EntityExtraction.Custom.Word.4", "Microsoft.UserDictionaries.EntityExtraction.Custom.Word.5", "Microsoft.UserDictionaries.EntityExtraction.Custom.ExactWord.1", "Microsoft.UserDictionaries.EntityExtraction.Custom.WordPart.1", "Microsoft.UserDictionaries.EntityExtraction.Custom.WordPart.2", "Microsoft.UserDictionaries.EntityExtraction.Custom.WordPart.3", "Microsoft.UserDictionaries.EntityExtraction.Custom.WordPart.4",
		"Microsoft.UserDictionaries.EntityExtraction.Custom.WordPart.5", "Microsoft.UserDictionaries.EntityExtraction.Custom.ExactWordPart.1"
	}, IgnoreCase = true)]
	public string DictionaryName
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DictionaryName"];
		}
		set
		{
			((SPCmdlet)this).Fields["DictionaryName"] = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Invalid comparison between Unknown and I4
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (!SearchAdminUtils.IsMOSSEnterpriseSKU() && !SearchAdminUtils.IsSharePointServerFISEnterpriseSKU())
		{
			throw new LicensingException(StringResourceManager.GetString((LocStringId)6825));
		}
		SearchServiceApplication val = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		settings = GetSettings(val);
		LinguisticComponentsStatusProperties val2 = new LinguisticComponentsStatusProperties(val);
		if (val2.FailedToRetrieve)
		{
			((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)2002));
		}
		else if (!val2.EntityExtractionEnabled)
		{
			((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)2059));
		}
		SystemClient systemClient = val.GetSystemClient((IList<Uri>)null);
		try
		{
			CtsConnection val3 = new CtsConnection(systemClient);
			try
			{
				FlowExecutionInfo flowStatus = val3.GetFlowStatus(settings.LastRunningFlowId);
				if (flowStatus != null && (flowStatus.Name == "Microsoft.CXDDeploymentCaseSensitive" || flowStatus.Name == "Microsoft.CXDDeploymentCaseInSensitive") && (int)flowStatus.State != 8 && (int)flowStatus.State != 6 && (int)flowStatus.State != 10)
				{
					((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)2062));
					ULS.SendTraceTag(2168339u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Another instance of the Import.SPEnterpriseSearchCustomExtractionDictionary cmdlet is already running for flow {0} with status:{1}.", flowStatus.FlowIdentifier, flowStatus.State);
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
				dictionary["DictionaryName"] = DictionaryName;
				dictionary["FileName"] = FileName;
				dictionary["Transformation"] = (CaseSensitiveCustomExtractionDictionaries.Contains(DictionaryName) ? "None" : "Lowercase");
				dictionary["InjectSystemInfoOperators"] = "false";
				dictionary["SearchServiceApplicationId"] = ((SPPersistedObject)val).Id.ToString();
				dictionary["Correlation"] = value;
				string deploymentFlow = (CaseSensitiveCustomExtractionDictionaries.Contains(DictionaryName) ? "Microsoft.CXDDeploymentCaseSensitive" : "Microsoft.CXDDeploymentCaseInSensitive");
				DictionaryImport dictionaryImport = new DictionaryImport();
				dictionaryImport.Deploy(val3, FileName, deploymentFlow, dictionary, WriteMessage);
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
				ULS.SendTraceTag(2168340u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Could not retrieve settings for Custom Dictionary Deployment cmdlets, trying to create...");
				dictionaryImportCmdletsSettings = new DictionaryImportCmdletsSettings(string.Empty, (SPPersistedObject)(object)ssa, Guid.NewGuid());
			}
			return dictionaryImportCmdletsSettings;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2168341u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to create persisted custom dictionary deployment cmdlet settings: {0}", ex.Message);
			((Cmdlet)this).WriteWarning(ex.Message);
			throw;
		}
	}
}
