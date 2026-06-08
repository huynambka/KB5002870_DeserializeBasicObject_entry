using System.Web.Http;

namespace System.Web.OData.Builder;

public class EnumMemberConfiguration
{
	private string _name;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_name = value;
		}
	}

	public EnumTypeConfiguration DeclaringType { get; private set; }

	public Enum MemberInfo { get; private set; }

	public bool AddedExplicitly { get; set; }

	public EnumMemberConfiguration(Enum member, EnumTypeConfiguration declaringType)
	{
		if (member == null)
		{
			throw Error.ArgumentNull("member");
		}
		if (declaringType == null)
		{
			throw Error.ArgumentNull("declaringType");
		}
		MemberInfo = member;
		DeclaringType = declaringType;
		AddedExplicitly = true;
		_name = Enum.GetName(member.GetType(), member);
	}
}
