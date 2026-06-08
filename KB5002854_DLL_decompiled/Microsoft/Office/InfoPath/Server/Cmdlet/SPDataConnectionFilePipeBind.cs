using System;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

public sealed class SPDataConnectionFilePipeBind : SPCmdletPipeBind<DataConnectionFile>
{
	private string _name;

	private Guid _id = Guid.Empty;

	private string _errorString;

	internal string ErrorString => _errorString;

	internal string Name => _name;

	public SPDataConnectionFilePipeBind(DataConnectionFile dataConnectionFile)
		: base(dataConnectionFile)
	{
	}

	public SPDataConnectionFilePipeBind(string input)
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

	public override DataConnectionFile Read()
	{
		DataConnectionFile dataConnectionFile = null;
		if (_id != Guid.Empty)
		{
			dataConnectionFile = ((SPPersistedObjectCollection<DataConnectionFile>)(object)FormsService.GetLocal().DataConnectionFiles).GetValue<DataConnectionFile>(_id);
			if ((SPPersistedObject)(object)dataConnectionFile == (SPPersistedObject)null)
			{
				CreateErrorString(_id.ToString());
			}
		}
		else if (_name != null)
		{
			dataConnectionFile = ((SPPersistedObjectCollection<DataConnectionFile>)(object)FormsService.GetLocal().DataConnectionFiles).GetValue<DataConnectionFile>(_name);
			if ((SPPersistedObject)(object)dataConnectionFile == (SPPersistedObject)null)
			{
				CreateErrorString(_name);
			}
		}
		return dataConnectionFile;
	}

	private void CreateErrorString(string identity)
	{
		_errorString = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.PowerShellObjectNotFound), new object[2] { "SPDataConnectionFile", identity });
	}

	protected override void Discover(DataConnectionFile instance)
	{
		_id = ((SPPersistedObject)instance).Id;
	}
}
