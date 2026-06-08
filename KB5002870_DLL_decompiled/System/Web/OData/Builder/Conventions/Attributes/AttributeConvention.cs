using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal abstract class AttributeConvention : IConvention
{
	public Func<Attribute, bool> AttributeFilter { get; private set; }

	public bool AllowMultiple { get; private set; }

	protected AttributeConvention(Func<Attribute, bool> attributeFilter, bool allowMultiple)
	{
		if (attributeFilter == null)
		{
			throw Error.ArgumentNull("attributeFilter");
		}
		AllowMultiple = allowMultiple;
		AttributeFilter = attributeFilter;
	}

	public Attribute[] GetAttributes(MemberInfo member)
	{
		if (member == null)
		{
			throw Error.ArgumentNull("member");
		}
		Attribute[] array = member.GetCustomAttributes(inherit: true).OfType<Attribute>().Where(AttributeFilter)
			.ToArray();
		if (!AllowMultiple && array.Length > 1)
		{
			throw Error.Argument("member", SRResources.MultipleAttributesFound, member.Name, member.ReflectedType.Name, array.First().GetType().Name);
		}
		return array;
	}
}
