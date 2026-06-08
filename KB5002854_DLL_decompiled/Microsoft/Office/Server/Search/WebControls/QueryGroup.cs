using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.Office.Server.Search.WebControls;

public class QueryGroup
{
	public string Name = string.Empty;

	public DataProviderScriptWebPart DataProvider;

	public List<SearchBoxScriptWebPart> SearchBoxes = new List<SearchBoxScriptWebPart>();

	public List<DisplayScriptWebPart> Displays = new List<DisplayScriptWebPart>();

	private bool showDataErrorSet;

	public string Title
	{
		get
		{
			if (DataProvider != null)
			{
				ResultScriptWebPart parentResult = DataProvider.ParentResult;
				if (parentResult != null)
				{
					return ((Part)(object)parentResult).Title;
				}
				return ((Part)(object)DataProvider).Title;
			}
			return null;
		}
	}

	internal static string DefaultName => "Default";

	internal ResultScriptWebPart MasterDisplay
	{
		get
		{
			ResultScriptWebPart result = null;
			if (Displays.Count > 0)
			{
				foreach (DisplayScriptWebPart display in Displays)
				{
					if (display is ResultScriptWebPart { UseSharedDataProvider: false } resultScriptWebPart)
					{
						result = resultScriptWebPart;
						break;
					}
				}
			}
			return result;
		}
	}

	private ScriptWebPart WebPartThatShouldDisplayDataError
	{
		get
		{
			if (Displays.Count > 0)
			{
				ScriptWebPart scriptWebPart = null;
				foreach (DisplayScriptWebPart display in Displays)
				{
					if (display is ResultScriptWebPart resultScriptWebPart)
					{
						if (scriptWebPart == null)
						{
							scriptWebPart = resultScriptWebPart;
						}
						if (!resultScriptWebPart.UseSharedDataProvider)
						{
							return resultScriptWebPart;
						}
					}
				}
				if (scriptWebPart != null)
				{
					return scriptWebPart;
				}
				return Displays[0];
			}
			if (SearchBoxes.Count > 0)
			{
				return SearchBoxes[0];
			}
			return null;
		}
	}

	public QueryGroup(string name)
	{
		Name = name;
	}

	public static string NormalizeQueryGroupName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			name = DefaultName;
		}
		return name.Trim();
	}

	internal void ConfigureWebPartThatDisplaysDataErrors()
	{
		if (!showDataErrorSet)
		{
			ScriptWebPart webPartThatShouldDisplayDataError = WebPartThatShouldDisplayDataError;
			if (webPartThatShouldDisplayDataError != null)
			{
				webPartThatShouldDisplayDataError.ShowDataErrors = true;
			}
			showDataErrorSet = true;
		}
	}
}
