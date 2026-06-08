using System.Linq;
using System.Web.Http;

namespace System.Web.OData.Query;

internal static class HandleNullPropagationOptionHelper
{
	private const string EntityFrameworkQueryProviderNamespace = "System.Data.Entity.Internal.Linq";

	private const string ObjectContextQueryProviderNamespaceEF5 = "System.Data.Objects.ELinq";

	private const string ObjectContextQueryProviderNamespaceEF6 = "System.Data.Entity.Core.Objects.ELinq";

	private const string Linq2SqlQueryProviderNamespace = "System.Data.Linq";

	private const string Linq2ObjectsQueryProviderNamespace = "System.Linq";

	public static bool IsDefined(HandleNullPropagationOption value)
	{
		if (value != HandleNullPropagationOption.Default && value != HandleNullPropagationOption.True)
		{
			return value == HandleNullPropagationOption.False;
		}
		return true;
	}

	public static void Validate(HandleNullPropagationOption value, string parameterValue)
	{
		if (!IsDefined(value))
		{
			throw Error.InvalidEnumArgument(parameterValue, (int)value, typeof(HandleNullPropagationOption));
		}
	}

	public static HandleNullPropagationOption GetDefaultHandleNullPropagationOption(IQueryable query)
	{
		switch (query.Provider.GetType().Namespace)
		{
		case "System.Data.Entity.Internal.Linq":
		case "System.Data.Linq":
		case "System.Data.Objects.ELinq":
		case "System.Data.Entity.Core.Objects.ELinq":
			return HandleNullPropagationOption.False;
		default:
			return HandleNullPropagationOption.True;
		}
	}
}
