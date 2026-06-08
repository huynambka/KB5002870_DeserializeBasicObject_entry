namespace Microsoft.Office.Server.Search.Connector;

public interface IItemChangeInfo : IInfo
{
	string ParentId { get; }

	ChangeTypes Change { get; set; }

	ChangeScopes Scope { get; set; }
}
