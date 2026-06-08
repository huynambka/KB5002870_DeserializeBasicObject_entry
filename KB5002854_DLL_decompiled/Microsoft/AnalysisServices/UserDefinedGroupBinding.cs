using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("219486F2-3440-4943-A30E-059DF7CD50CB")]
public sealed class UserDefinedGroupBinding : Binding
{
	private string attributeID;

	private GroupCollection groups = new GroupCollection();

	[XmlElement(IsNullable = false)]
	public string AttributeID
	{
		get
		{
			return attributeID;
		}
		set
		{
			attributeID = Utils.Trim(value);
		}
	}

	[XmlArrayItem("Group", typeof(Group))]
	[XmlArray]
	public GroupCollection Groups => groups;

	public UserDefinedGroupBinding CopyTo(UserDefinedGroupBinding obj)
	{
		CopyTo((Binding)obj);
		obj.AttributeID = AttributeID;
		Groups.CopyTo(obj.Groups);
		return obj;
	}

	public override Binding Clone()
	{
		return CopyTo(new UserDefinedGroupBinding());
	}
}
