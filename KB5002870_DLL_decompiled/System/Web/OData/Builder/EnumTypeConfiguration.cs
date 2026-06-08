using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class EnumTypeConfiguration : IEdmTypeConfiguration
{
	private const string DefaultNamespace = "Default";

	private string _namespace;

	private string _name;

	private NullableEnumTypeConfiguration nullableEnumTypeConfiguration;

	public EdmTypeKind Kind => (EdmTypeKind)6;

	public bool IsFlags { get; private set; }

	public Type ClrType { get; private set; }

	public Type UnderlyingType { get; private set; }

	public string FullName => Namespace + "." + Name;

	public string Namespace
	{
		get
		{
			return _namespace;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_namespace = value;
			AddedExplicitly = true;
		}
	}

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
			AddedExplicitly = true;
		}
	}

	public IEnumerable<EnumMemberConfiguration> Members => ExplicitMembers.Values;

	public ReadOnlyCollection<Enum> IgnoredMembers => new ReadOnlyCollection<Enum>(RemovedMembers);

	public bool AddedExplicitly { get; set; }

	public ODataModelBuilder ModelBuilder { get; private set; }

	protected internal IList<Enum> RemovedMembers { get; private set; }

	protected internal IDictionary<Enum, EnumMemberConfiguration> ExplicitMembers { get; private set; }

	public EnumTypeConfiguration(ODataModelBuilder builder, Type clrType)
	{
		if (builder == null)
		{
			throw Error.ArgumentNull("builder");
		}
		if (clrType == null)
		{
			throw Error.ArgumentNull("clrType");
		}
		if (!clrType.IsEnum)
		{
			throw Error.Argument("clrType", SRResources.TypeCannotBeEnum, clrType.FullName);
		}
		ClrType = clrType;
		IsFlags = clrType.GetCustomAttributes(typeof(FlagsAttribute), inherit: false).Any();
		UnderlyingType = Enum.GetUnderlyingType(clrType);
		ModelBuilder = builder;
		_name = clrType.EdmName();
		_namespace = clrType.Namespace ?? "Default";
		ExplicitMembers = new Dictionary<Enum, EnumMemberConfiguration>();
		RemovedMembers = new List<Enum>();
	}

	public EnumMemberConfiguration AddMember(Enum member)
	{
		if (member == null)
		{
			throw Error.ArgumentNull("member");
		}
		if (member.GetType() != ClrType)
		{
			throw Error.Argument("member", SRResources.PropertyDoesNotBelongToType, member.ToString(), ClrType.FullName);
		}
		if (RemovedMembers.Contains(member))
		{
			RemovedMembers.Remove(member);
		}
		EnumMemberConfiguration enumMemberConfiguration;
		if (ExplicitMembers.ContainsKey(member))
		{
			enumMemberConfiguration = ExplicitMembers[member];
		}
		else
		{
			enumMemberConfiguration = new EnumMemberConfiguration(member, this);
			ExplicitMembers[member] = enumMemberConfiguration;
		}
		return enumMemberConfiguration;
	}

	public void RemoveMember(Enum member)
	{
		if (member == null)
		{
			throw Error.ArgumentNull("member");
		}
		if (member.GetType() != ClrType)
		{
			throw Error.Argument("member", SRResources.PropertyDoesNotBelongToType, member.ToString(), ClrType.FullName);
		}
		if (ExplicitMembers.ContainsKey(member))
		{
			ExplicitMembers.Remove(member);
		}
		if (!RemovedMembers.Contains(member))
		{
			RemovedMembers.Add(member);
		}
	}

	internal NullableEnumTypeConfiguration GetNullableEnumTypeConfiguration()
	{
		if (nullableEnumTypeConfiguration == null)
		{
			nullableEnumTypeConfiguration = new NullableEnumTypeConfiguration(this);
		}
		return nullableEnumTypeConfiguration;
	}
}
public class EnumTypeConfiguration<TEnumType>
{
	private EnumTypeConfiguration _configuration;

	public IEnumerable<EnumMemberConfiguration> Members => _configuration.Members;

	public string FullName => _configuration.FullName;

	public string Namespace
	{
		get
		{
			return _configuration.Namespace;
		}
		set
		{
			_configuration.Namespace = value;
		}
	}

	public string Name
	{
		get
		{
			return _configuration.Name;
		}
		set
		{
			_configuration.Name = value;
		}
	}

	internal EnumTypeConfiguration(EnumTypeConfiguration configuration)
	{
		_configuration = configuration;
	}

	public virtual void RemoveMember(TEnumType member)
	{
		_configuration.RemoveMember((Enum)(object)member);
	}

	public EnumMemberConfiguration Member(TEnumType enumMember)
	{
		return _configuration.AddMember((Enum)(object)enumMember);
	}
}
