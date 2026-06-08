namespace System.Web.Http.Services;

public static class Decorator
{
	public static T GetInner<T>(T outer)
	{
		T val = outer;
		IDecorator<T> decorator = val as IDecorator<T>;
		while (decorator != null)
		{
			val = decorator.Inner;
			IDecorator<T> decorator2 = val as IDecorator<T>;
			if (decorator == decorator2)
			{
				break;
			}
			decorator = decorator2;
		}
		return val;
	}
}
