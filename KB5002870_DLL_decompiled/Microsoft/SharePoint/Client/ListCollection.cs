using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListCollection", ServerTypeId = "{1e78b736-61f0-441c-a785-10fc25387c8d}")]
public class ListCollection : ClientObjectCollection<List>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ListCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public List GetByTitle(string title)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (title == null)
			{
				throw ClientUtility.CreateArgumentNullException("title");
			}
			if (title != null && title.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("title");
			}
			if (title != null && title.Length > 255)
			{
				throw ClientUtility.CreateArgumentException("title");
			}
		}
		Dictionary<string, List> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByTitle", out var value))
		{
			dictionary = (Dictionary<string, List>)value;
		}
		else
		{
			dictionary = new Dictionary<string, List>(StringComparer.OrdinalIgnoreCase);
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByTitle"] = dictionary;
		}
		List value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(title, out value2))
		{
			return value2;
		}
		value2 = new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByTitle", new object[1] { title }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[title] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public List GetById(Guid id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, List> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, List>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, List>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		List value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}

	[Remote]
	public List Add(ListCreationInformation parameters)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null)
			{
				if (parameters.Title == null)
				{
					throw ClientUtility.CreateArgumentNullException("parameters.Title");
				}
				if (parameters.Title != null && parameters.Title.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("parameters.Title");
				}
			}
		}
		List list = new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)list).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)list).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)list);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)list);
		list.InitFromCreationInformation(parameters);
		return list;
	}

	[Remote]
	public List EnsureSitePagesLibrary()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		List list = new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "EnsureSitePagesLibrary", (object[])null));
		((ClientObject)list).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)list).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)list);
		context.AddQuery((ClientAction)(object)val);
		return list;
	}

	[Remote]
	public List EnsureClientRenderedSitePagesLibrary()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		List list = new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "EnsureClientRenderedSitePagesLibrary", (object[])null));
		((ClientObject)list).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)list).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)list);
		context.AddQuery((ClientAction)(object)val);
		return list;
	}

	[Remote]
	public List EnsureSiteAssetsLibrary()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		List list = new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "EnsureSiteAssetsLibrary", (object[])null));
		((ClientObject)list).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)list).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)list);
		context.AddQuery((ClientAction)(object)val);
		return list;
	}
}
