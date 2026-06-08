namespace System.Web.Http.Description;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class ResponseTypeAttribute : Attribute
{
	public Type ResponseType { get; private set; }

	public ResponseTypeAttribute(Type responseType)
	{
		ResponseType = responseType;
	}
}
