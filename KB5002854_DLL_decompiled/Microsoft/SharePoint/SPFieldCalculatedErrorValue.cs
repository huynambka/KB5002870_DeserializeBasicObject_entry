using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldCalculatedErrorValue", ValueObject = true, ServerTypeId = "3387286b-36e3-4199-bdca-f20048ce8328")]
internal class SPFieldCalculatedErrorValue
{
	private string m_errorMessage;

	[ClientCallableProperty(SetProperty = false)]
	public string ErrorMessage
	{
		get
		{
			return m_errorMessage;
		}
		internal set
		{
			m_errorMessage = value;
		}
	}
}
