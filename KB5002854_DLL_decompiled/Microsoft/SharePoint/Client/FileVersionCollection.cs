using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FileVersionCollection", ServerTypeId = "{3826e282-67a6-4861-88fb-474e8aac897b}")]
public class FileVersionCollection : ClientObjectCollection<FileVersion>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public FileVersionCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public FileVersion GetById(int versionid)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, FileVersion> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<int, FileVersion>)value;
		}
		else
		{
			dictionary = new Dictionary<int, FileVersion>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		FileVersion value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(versionid, out value2))
		{
			return value2;
		}
		value2 = new FileVersion(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { versionid }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[versionid] = value2;
		}
		return value2;
	}

	[Remote]
	public void DeleteByID(int vid)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteByID", new object[1] { vid });
		context.AddQuery(val);
	}

	[Remote]
	public void RecycleByID(int vid)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RecycleByID", new object[1] { vid });
		context.AddQuery(val);
	}

	[Remote]
	public void DeleteByLabel(string versionlabel)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (versionlabel == null)
			{
				throw ClientUtility.CreateArgumentNullException("versionlabel");
			}
			if (versionlabel != null && versionlabel.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("versionlabel");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteByLabel", new object[1] { versionlabel });
		context.AddQuery(val);
	}

	[Remote]
	public void RecycleByLabel(string versionlabel)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (versionlabel == null)
			{
				throw ClientUtility.CreateArgumentNullException("versionlabel");
			}
			if (versionlabel != null && versionlabel.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("versionlabel");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RecycleByLabel", new object[1] { versionlabel });
		context.AddQuery(val);
	}

	[Remote]
	public void DeleteAll()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteAll", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void RestoreByLabel(string versionlabel)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (versionlabel == null)
			{
				throw ClientUtility.CreateArgumentNullException("versionlabel");
			}
			if (versionlabel != null && versionlabel.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("versionlabel");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RestoreByLabel", new object[1] { versionlabel });
		context.AddQuery(val);
	}
}
