using System;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

public sealed class SPFormTemplatePipeBind : SPCmdletPipeBind<FormTemplate>
{
	private string _name;

	private Guid _id;

	private bool _useGuid;

	private string _errorString;

	internal string ErrorString => _errorString;

	internal bool UseGuid => _useGuid;

	internal string Name => _name;

	internal Guid Guid => _id;

	public SPFormTemplatePipeBind(FormTemplate formTemplate)
		: base(formTemplate)
	{
	}

	public SPFormTemplatePipeBind(string input)
	{
		try
		{
			_id = new Guid(input);
		}
		catch (FormatException)
		{
			_name = input;
		}
	}

	public override FormTemplate Read()
	{
		FormTemplate formTemplate = null;
		FormTemplateCollection formTemplates = FormsService.GetLocal().FormTemplates;
		if (_id != Guid.Empty)
		{
			formTemplate = formTemplates.Item(_id);
			_useGuid = true;
			if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
			{
				CreateErrorString(_id.ToString());
			}
		}
		else if (_name != null)
		{
			formTemplate = formTemplates.Item(_name);
			if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
			{
				foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)formTemplates)
				{
					if ((SPPersistedObject)(object)item != (SPPersistedObject)null && (item.OriginalFileName.Equals(_name, StringComparison.OrdinalIgnoreCase) || ((SPPersistedObject)item).DisplayName.Equals(_name, StringComparison.OrdinalIgnoreCase)))
					{
						formTemplate = item;
					}
				}
				if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
				{
					CreateErrorString(_name);
				}
			}
		}
		return formTemplate;
	}

	private void CreateErrorString(string identity)
	{
		_errorString = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.PowerShellObjectNotFound), new object[2] { "SPInfoPathFormTemplate", identity });
	}

	protected override void Discover(FormTemplate instance)
	{
		_id = ((SPPersistedObject)instance).Id;
	}
}
