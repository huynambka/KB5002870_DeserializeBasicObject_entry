using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public sealed class ActionOnDeleteAttribute : Attribute
{
	public EdmOnDeleteAction OnDeleteAction { get; private set; }

	public ActionOnDeleteAttribute(EdmOnDeleteAction onDeleteAction)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		OnDeleteAction = onDeleteAction;
	}
}
