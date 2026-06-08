using System;

namespace Microsoft.Web.Design.Utility;

internal sealed class SimpleReflectMethodContext : ReflectMethodContext
{
	private object _target;

	private Type _targetType;

	protected override Type MethodTargetType => _targetType;

	protected override object MethodTarget => _target;

	internal SimpleReflectMethodContext(string elementName, object target, Type targetType)
		: base(elementName)
	{
		_target = target;
		_targetType = targetType;
	}
}
