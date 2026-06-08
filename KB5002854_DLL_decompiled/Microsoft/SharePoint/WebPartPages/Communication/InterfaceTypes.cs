using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
public sealed class InterfaceTypes
{
	public const string IRowConsumer = "IRowConsumer";

	public const string IRowProvider = "IRowProvider";

	public const string ICellConsumer = "ICellConsumer";

	public const string ICellProvider = "ICellProvider";

	public const string IFilterConsumer = "IFilterConsumer";

	public const string IFilterProvider = "IFilterProvider";

	public const string IListConsumer = "IListConsumer";

	public const string IListProvider = "IListProvider";

	public const string IParametersInConsumer = "IParametersInConsumer";

	public const string IParametersInProvider = "IParametersInProvider";

	public const string IParametersOutConsumer = "IParametersOutConsumer";

	public const string IParametersOutProvider = "IParametersOutProvider";
}
