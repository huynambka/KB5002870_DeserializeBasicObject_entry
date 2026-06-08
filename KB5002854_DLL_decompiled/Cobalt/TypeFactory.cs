using System.Runtime.CompilerServices;

namespace Cobalt;

public class TypeFactory<T> where T : TypeFactory<T>
{
	public class RegisterTypeFactoryInConstructor
	{
		public RegisterTypeFactoryInConstructor(CreateInstance createInstance)
		{
			TypeFactoryRegistry.Register(createInstance);
		}
	}

	public static void Register()
	{
		RuntimeHelpers.RunClassConstructor(typeof(T).TypeHandle);
	}
}
