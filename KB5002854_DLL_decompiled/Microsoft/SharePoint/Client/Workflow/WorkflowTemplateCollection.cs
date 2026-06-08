using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client.Workflow;

[ScriptType("SP.Workflow.WorkflowTemplateCollection", ServerTypeId = "{f64cc3d2-888a-43cc-b579-ef32f83338a4}")]
public class WorkflowTemplateCollection : ClientObjectCollection<WorkflowTemplate>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkflowTemplateCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public WorkflowTemplate GetById(Guid templateId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, WorkflowTemplate> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, WorkflowTemplate>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, WorkflowTemplate>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		WorkflowTemplate value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(templateId, out value2))
		{
			return value2;
		}
		value2 = new WorkflowTemplate(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { templateId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[templateId] = value2;
		}
		return value2;
	}

	[Remote]
	public WorkflowTemplate GetByName(string name)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && name == null)
		{
			throw ClientUtility.CreateArgumentNullException("name");
		}
		Dictionary<string, WorkflowTemplate> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByName", out var value))
		{
			dictionary = (Dictionary<string, WorkflowTemplate>)value;
		}
		else
		{
			dictionary = new Dictionary<string, WorkflowTemplate>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByName"] = dictionary;
		}
		WorkflowTemplate value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(name, out value2))
		{
			return value2;
		}
		value2 = new WorkflowTemplate(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByName", new object[1] { name }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[name] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}
}
