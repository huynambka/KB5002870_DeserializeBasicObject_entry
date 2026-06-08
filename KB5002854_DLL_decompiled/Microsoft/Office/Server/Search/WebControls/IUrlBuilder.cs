namespace Microsoft.Office.Server.Search.WebControls;

internal interface IUrlBuilder
{
	string URL { get; }

	string GetParam(string str);

	void CopyAllParams();

	void RemoveParam(string str);

	void SetParam(string name, string val);
}
