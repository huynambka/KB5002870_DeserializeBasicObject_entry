using System;
using System.Linq;
using Newtonsoft.Json;

namespace Microsoft.Office.CompliancePolicy.Substrate;

public class AzureConnectionReq
{
	public Guid AppTenantID { get; set; }

	public string AppName { get; set; }

	public Guid MailBoxGuid { get; set; }

	public bool ActionGenerator { get; set; }

	public void InputsValidatiion()
	{
		if (!AppName.ToCharArray().All((char c) => char.IsLetter(c) || char.IsNumber(c)))
		{
			throw new ArgumentException("appName must be alphanumeric, appName used for azureTable name");
		}
		if (Guid.Empty == AppTenantID || (ActionGenerator && Guid.Empty == MailBoxGuid))
		{
			throw new ArgumentException($"AppTenantID={AppTenantID} must be provided; If ActionGenerator={ActionGenerator}, then MailboxGuid={MailBoxGuid} must be provided.");
		}
		Enum.Parse(typeof(AzureConnectionAppName), AppName);
	}

	public string GetObjectJSON()
	{
		InputsValidatiion();
		return JsonConvert.SerializeObject((object)this);
	}
}
