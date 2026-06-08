using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Get", "SPDataConnectionFileDependent")]
internal sealed class GetDataConnectionFileDependentCmdlet : SPGetCmdletBase<FormTemplate>
{
	private SPDataConnectionFilePipeBind _identity;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPDataConnectionFilePipeBind Identity
	{
		get
		{
			return _identity;
		}
		set
		{
			_identity = value;
		}
	}

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override IEnumerable<FormTemplate> RetrieveDataObjects()
	{
		DataConnectionFile dataConnectionFile = ((SPCmdletPipeBind<DataConnectionFile>)Identity).Read();
		if ((SPPersistedObject)(object)dataConnectionFile != (SPPersistedObject)null && dataConnectionFile.HasDependants)
		{
			FormTemplateCollection formTemplates = FormsService.GetLocal().FormTemplates;
			if (formTemplates != null)
			{
				List<FormTemplate> list = new List<FormTemplate>();
				{
					foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)formTemplates)
					{
						foreach (KeyValuePair<string, FormTemplate.TemplateInformation> solutionVersion in item.SolutionVersions)
						{
							FormTemplate.TemplateInformation value = solutionVersion.Value;
							foreach (string dataConnectionFileReference in value.DataConnectionFileReferences)
							{
								if (string.Compare(dataConnectionFileReference, ((SPPersistedObject)dataConnectionFile).Name, StringComparison.OrdinalIgnoreCase) == 0)
								{
									list.Add(item);
									break;
								}
							}
						}
					}
					return list;
				}
			}
		}
		else if ((SPPersistedObject)(object)dataConnectionFile == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Identity.ErrorString), (ErrorCategory)5, (object)this);
		}
		return null;
	}
}
