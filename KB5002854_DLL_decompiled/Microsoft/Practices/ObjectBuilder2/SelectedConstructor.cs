using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2;

public class SelectedConstructor : SelectedMemberWithParameters<ConstructorInfo>
{
	public ConstructorInfo Constructor => base.MemberInfo;

	public SelectedConstructor(ConstructorInfo constructor)
		: base(constructor)
	{
	}
}
