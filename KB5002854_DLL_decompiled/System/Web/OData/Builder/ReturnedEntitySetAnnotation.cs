using System.Web.Http;

namespace System.Web.OData.Builder;

internal class ReturnedEntitySetAnnotation
{
	public string EntitySetName { get; private set; }

	public ReturnedEntitySetAnnotation(string entitySetName)
	{
		if (string.IsNullOrEmpty(entitySetName))
		{
			throw Error.ArgumentNullOrEmpty("entitySetName");
		}
		EntitySetName = entitySetName;
	}
}
