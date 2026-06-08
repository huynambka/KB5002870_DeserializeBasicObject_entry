using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class ClientCallableAttribute : Attribute
{
	private string m_name;

	private ClientLibraryTargets m_clientTargets = ClientLibraryTargets.All;

	private bool m_isBeta;

	private string m_constraintTargetPropertyName;

	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	public ClientLibraryTargets ClientLibraryTargets
	{
		get
		{
			return m_clientTargets;
		}
		set
		{
			m_clientTargets = value;
		}
	}

	public bool Internal { get; set; }

	public bool IsBeta
	{
		get
		{
			return m_isBeta;
		}
		set
		{
			m_isBeta = value;
		}
	}

	public ResourceRight RequiredRight { get; set; }

	public string ConstraintTargetPropertyName
	{
		get
		{
			return m_constraintTargetPropertyName;
		}
		set
		{
			m_constraintTargetPropertyName = value;
		}
	}
}
