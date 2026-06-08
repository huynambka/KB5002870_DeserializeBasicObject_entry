using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class ClientCallablePropertyAttribute : ClientCallableMemberAttribute
{
	private bool m_excludeFromDefaultRetrieve;

	private bool m_setProperty = true;

	private bool m_requiredForHttpPutRequest = true;

	public bool ExcludeFromDefaultRetrieve
	{
		get
		{
			return m_excludeFromDefaultRetrieve;
		}
		set
		{
			m_excludeFromDefaultRetrieve = value;
		}
	}

	public bool SetProperty
	{
		get
		{
			return m_setProperty;
		}
		set
		{
			m_setProperty = value;
		}
	}

	public bool ReturnThisObjectIdentity { get; set; }

	public string DelegateMethodName { get; set; }

	public bool RequiredForHttpPutRequest
	{
		get
		{
			return m_requiredForHttpPutRequest;
		}
		set
		{
			m_requiredForHttpPutRequest = value;
		}
	}

	public Type RESTfulPropertyType { get; set; }

	public bool RESTfulUseRawQueryStringValue { get; set; }
}
