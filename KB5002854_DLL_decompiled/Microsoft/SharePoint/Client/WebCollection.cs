using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.WebCollection", ServerTypeId = "{c197d59e-d070-43bf-ad5e-10d6152e38a6}")]
public class WebCollection : ClientObjectCollection<Web>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public WebCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public Web Add(WebCreationInformation parameters)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null)
			{
				if (parameters.Url == null)
				{
					throw ClientUtility.CreateArgumentNullException("parameters.Url");
				}
				if (parameters.Url != null && parameters.Url.Length > 128)
				{
					throw ClientUtility.CreateArgumentException("parameters.Url");
				}
				if (parameters.Url.StartsWith("/", StringComparison.OrdinalIgnoreCase) || parameters.Url.StartsWith(".", StringComparison.OrdinalIgnoreCase) || parameters.Url.EndsWith("/", StringComparison.OrdinalIgnoreCase) || parameters.Url.EndsWith(".", StringComparison.OrdinalIgnoreCase))
				{
					throw ClientUtility.CreateArgumentException("parameters.Url");
				}
				if (parameters.Url.IndexOf("//", StringComparison.OrdinalIgnoreCase) >= 0 || parameters.Url.IndexOf("..", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					throw ClientUtility.CreateArgumentException("parameters.Url");
				}
				if (parameters.Url.IndexOf("/wpresources", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					throw ClientUtility.CreateArgumentException("parameters.Url");
				}
				if (parameters.Title != null && parameters.Title.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("parameters.Title");
				}
			}
		}
		Web web = new Web(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)web).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)web).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)web);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)web);
		web.InitFromCreationInformation(parameters);
		return web;
	}
}
