namespace System.Web.Http.Services;

public interface IDecorator<out T>
{
	T Inner { get; }
}
