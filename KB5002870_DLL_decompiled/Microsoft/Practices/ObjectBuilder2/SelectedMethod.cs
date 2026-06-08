using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2;

public class SelectedMethod : SelectedMemberWithParameters<MethodInfo>
{
	public MethodInfo Method => base.MemberInfo;

	public SelectedMethod(MethodInfo method)
		: base(method)
	{
	}
}
