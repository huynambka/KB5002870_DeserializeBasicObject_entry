namespace Microsoft.SharePoint.WorkflowActions;

public class WorkflowDataField
{
	private string _name;

	private string _type;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public string Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	public WorkflowDataField()
	{
	}

	public WorkflowDataField(string name, string type)
	{
		Name = name;
		Type = type;
	}
}
