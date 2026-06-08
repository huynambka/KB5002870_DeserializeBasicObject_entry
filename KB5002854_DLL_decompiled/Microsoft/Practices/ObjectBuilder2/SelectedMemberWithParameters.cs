using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2;

public class SelectedMemberWithParameters
{
	private List<string> parameterKeys = new List<string>();

	public void AddParameterKey(string newKey)
	{
		parameterKeys.Add(newKey);
	}

	public string[] GetParameterKeys()
	{
		return parameterKeys.ToArray();
	}
}
public class SelectedMemberWithParameters<TMemberInfoType> : SelectedMemberWithParameters
{
	private TMemberInfoType memberInfo;

	protected TMemberInfoType MemberInfo => memberInfo;

	protected SelectedMemberWithParameters(TMemberInfoType memberInfo)
	{
		this.memberInfo = memberInfo;
	}
}
