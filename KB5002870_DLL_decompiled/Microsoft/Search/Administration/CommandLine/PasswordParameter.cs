namespace Microsoft.Search.Administration.CommandLine;

internal class PasswordParameter : Parameter
{
	private AccountParameter dependentParameter;

	internal override bool IsMissing
	{
		get
		{
			if (dependentParameter != null && !dependentParameter.NeedPassword)
			{
				m_Fields[0].Required = false;
			}
			return base.IsMissing;
		}
	}

	internal PasswordParameter(AccountParameter dependentParameter, string name)
		: base(name, new Field(null, required: true), new NonEmptyValidator())
	{
		this.dependentParameter = dependentParameter;
	}
}
