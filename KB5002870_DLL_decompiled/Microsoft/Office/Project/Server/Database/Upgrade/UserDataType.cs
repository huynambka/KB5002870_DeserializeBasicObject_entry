using System;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class UserDataType : ParameterizedDataType, IEquatable<UserDataType>
{
	public UserDataType(string dataTypeName)
		: base(dataTypeName)
	{
	}

	public UserDataType(IUserDataType userDataType)
		: base(userDataType)
	{
	}

	public bool Equals(UserDataType other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return Equals((ParameterizedDataType)other);
	}

	public override bool Equals(object obj)
	{
		UserDataType other = obj as UserDataType;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
