namespace System.Web.OData.Routing;

public static class ODataSegmentKinds
{
	public const string ServiceBase = "~";

	public const string Batch = "$batch";

	public const string Ref = "$ref";

	public const string Metadata = "$metadata";

	public const string Value = "$value";

	public const string Count = "$count";

	public const string Action = "action";

	public const string Function = "function";

	public const string UnboundAction = "unboundaction";

	public const string UnboundFunction = "unboundfunction";

	public const string Cast = "cast";

	public const string EntitySet = "entityset";

	public const string Singleton = "singleton";

	public const string Key = "key";

	public const string Navigation = "navigation";

	public const string PathTemplate = "template";

	public const string Property = "property";

	public const string DynamicProperty = "dynamicproperty";

	public const string Unresolved = "unresolved";
}
