namespace Microsoft.Vroom.Application.Formatter.Serialization;

internal interface IStringSerializer<TType> where TType : class
{
	string Serialize(TType instance);

	TType Deserialize(string serialized);
}
internal interface IStringSerializer<TType, in TContext> where TType : class where TContext : class
{
	string Serialize(TType instance, TContext context);

	TType Deserialize(string serialized, TContext context);
}
