namespace Microsoft.Office.Server.Search.WebControls;

public class LanguagePreference
{
	public int id = -1;

	public string label = string.Empty;

	public LanguagePreference(int id, string label)
	{
		this.id = id;
		this.label = label;
	}
}
