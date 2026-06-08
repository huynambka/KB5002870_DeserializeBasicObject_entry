using System;

namespace Microsoft.Ceres.Common.Tools.Sandbox;

public sealed class EnvironmentArg
{
	private string m_name;

	private string m_value;

	public string Value => m_value;

	public string Name => m_name;

	public EnvironmentArg(string name, string value)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name");
		}
		m_name = name;
		m_value = value;
	}
}
