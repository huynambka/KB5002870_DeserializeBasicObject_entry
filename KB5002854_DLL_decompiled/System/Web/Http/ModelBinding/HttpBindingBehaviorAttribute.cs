namespace System.Web.Http.ModelBinding;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class HttpBindingBehaviorAttribute : Attribute
{
	private static readonly object _typeId = new object();

	public HttpBindingBehavior Behavior { get; private set; }

	public override object TypeId => _typeId;

	public HttpBindingBehaviorAttribute(HttpBindingBehavior behavior)
	{
		Behavior = behavior;
	}
}
