using System.Collections;

namespace Microsoft.Web.CommandUI;

public class UIQuery
{
	private UIQueryType _type;

	private string _id;

	private uint _lcid;

	private UIQueryResultFormat _resultFormat;

	private Hashtable _forcedTemplateIncludes;

	public UIQueryType Type => _type;

	public string Id => _id;

	public uint Lcid => _lcid;

	public UIQueryResultFormat ResultFormat => _resultFormat;

	internal Hashtable ForcedTemplateIncludes => _forcedTemplateIncludes;

	public UIQuery(UIQueryType type, string id, uint lcid, UIQueryResultFormat resultFormat)
	{
		_type = type;
		_id = id;
		_lcid = lcid;
		_resultFormat = resultFormat;
	}

	public void AddRibbonTemplateInclude(string templateId)
	{
		if (_forcedTemplateIncludes == null)
		{
			_forcedTemplateIncludes = new Hashtable();
		}
		_forcedTemplateIncludes[templateId] = templateId;
	}
}
