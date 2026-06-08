using System;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

public sealed class SPUserAgentPipeBind : SPCmdletPipeBind<ExemptUserAgent>
{
	private string _name;

	private Guid _id;

	private string _errorString;

	internal string ErrorString => _errorString;

	public SPUserAgentPipeBind(ExemptUserAgent userAgent)
		: base(userAgent)
	{
	}

	public SPUserAgentPipeBind(string input)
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

	public override ExemptUserAgent Read()
	{
		ExemptUserAgent exemptUserAgent = null;
		if (_id != Guid.Empty)
		{
			exemptUserAgent = ((SPPersistedObjectCollection<ExemptUserAgent>)(object)FormsService.GetLocal().ExemptUserAgents).GetValue<ExemptUserAgent>(_id);
			if ((SPPersistedObject)(object)exemptUserAgent == (SPPersistedObject)null)
			{
				CreateErrorString(_id.ToString());
			}
		}
		else if (_name != null)
		{
			exemptUserAgent = ((SPPersistedObjectCollection<ExemptUserAgent>)(object)FormsService.GetLocal().ExemptUserAgents).GetValue<ExemptUserAgent>(ExemptUserAgent.Canonicalize(_name));
			if ((SPPersistedObject)(object)exemptUserAgent == (SPPersistedObject)null)
			{
				CreateErrorString(_name);
			}
		}
		return exemptUserAgent;
	}

	private void CreateErrorString(string identity)
	{
		_errorString = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.PowerShellObjectNotFound), new object[2] { "SPInfoPathUserAgent", identity });
	}

	protected override void Discover(ExemptUserAgent instance)
	{
		_id = ((SPPersistedObject)instance).Id;
	}
}
