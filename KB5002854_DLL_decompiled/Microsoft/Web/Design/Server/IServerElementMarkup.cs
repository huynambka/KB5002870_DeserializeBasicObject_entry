namespace Microsoft.Web.Design.Server;

public interface IServerElementMarkup
{
	string InnerHtml { get; }

	string OuterHtml { get; }

	string TagName { get; }

	string GetAttribute(string attributeName);

	void AddAttribute(string attributeName, string attributeValue);
}
