namespace System.Web.OData.Routing;

public static class ODataRouteConstants
{
	public static readonly string ODataPath = "odataPath";

	public static readonly string ODataPathTemplate = "{*" + ODataPath + "}";

	public static readonly string ConstraintName = "ODataConstraint";

	public static readonly string VersionConstraintName = "ODataVersionConstraint";

	public static readonly string Action = "action";

	public static readonly string Controller = "controller";

	public static readonly string Key = "key";

	public static readonly string RelatedKey = "relatedKey";

	public static readonly string NavigationProperty = "navigationProperty";

	public static readonly string Batch = "$batch";

	public static readonly string DynamicProperty = "dynamicProperty";
}
