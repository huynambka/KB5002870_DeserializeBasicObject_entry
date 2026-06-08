using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.NavigationNodeCollection", ServerTypeId = "{2d818ed7-8fef-4a1c-bceb-a9404dfa482f}")]
public sealed class NavigationNodeCollection : ClientObjectCollection<NavigationNode>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public NavigationNodeCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public NavigationNode Add(NavigationNodeCreationInformation parameters)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null && parameters.Title != null && parameters.Title.Length > 256)
			{
				throw ClientUtility.CreateArgumentException("parameters.Title");
			}
		}
		NavigationNode navigationNode = new NavigationNode(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)navigationNode).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)navigationNode).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)navigationNode);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)navigationNode);
		navigationNode.InitFromCreationInformation(parameters);
		return navigationNode;
	}
}
