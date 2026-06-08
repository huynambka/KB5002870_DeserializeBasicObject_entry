namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class ActionNameAttribute : Attribute
{
	public string Name { get; private set; }

	public ActionNameAttribute(string name)
	{
		Name = name;
	}
}
