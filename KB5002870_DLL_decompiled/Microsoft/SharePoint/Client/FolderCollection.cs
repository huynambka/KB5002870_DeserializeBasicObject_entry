using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FolderCollection", ServerTypeId = "{b6b425aa-9e17-4205-a4aa-b82c2c3f884d}")]
public class FolderCollection : ClientObjectCollection<Folder>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public FolderCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public Folder GetByUrl(string url)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, Folder> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByUrl", out var value))
		{
			dictionary = (Dictionary<string, Folder>)value;
		}
		else
		{
			dictionary = new Dictionary<string, Folder>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByUrl"] = dictionary;
		}
		Folder value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(url, out value2))
		{
			return value2;
		}
		value2 = new Folder(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByUrl", new object[1] { url }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[url] = value2;
		}
		return value2;
	}

	[Remote]
	public Folder GetByPath(ResourcePath path)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && path == null)
		{
			throw ClientUtility.CreateArgumentNullException("path");
		}
		return new Folder(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByPath", new object[1] { path }));
	}

	[Remote]
	public Folder Add(string url)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Folder folder = new Folder(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { url }));
		((ClientObject)folder).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)folder).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)folder);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)folder);
		return folder;
	}

	[Remote]
	public Folder AddUsingPath(ResourcePath path, FolderCollectionAddParameters parameters)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && path == null)
		{
			throw ClientUtility.CreateArgumentNullException("path");
		}
		Folder folder = new Folder(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddUsingPath", new object[2] { path, parameters }));
		((ClientObject)folder).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)folder).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)folder);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)folder);
		return folder;
	}

	[Remote]
	public Folder AddWithOverwrite(string url, bool overwrite)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Folder folder = new Folder(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddWithOverwrite", new object[2] { url, overwrite }));
		((ClientObject)folder).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)folder).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)folder);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)folder);
		return folder;
	}
}
