using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.WorkflowActivities", ServerTypeId = "{7601f2aa-a0f0-43d5-b109-5e228abc0809}")]
public class WorkflowActivities : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkflowActivities(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ClientResult<Guid> CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateProjectFromListItem", new object[4] { webId, listId, itemId, eptId });
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void UpdateIdeaListItemStatus(Guid projectId, string status)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateIdeaListItemStatus", new object[2] { projectId, status });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<double> ReadCurrencyProperty(Guid projectId, string propertyId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadCurrencyProperty", new object[2] { projectId, propertyId });
		context.AddQuery(val);
		ClientResult<double> val2 = new ClientResult<double>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<DateTime> ReadDateTimeProperty(Guid projectId, string propertyId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadDateTimeProperty", new object[2] { projectId, propertyId });
		context.AddQuery(val);
		ClientResult<DateTime> val2 = new ClientResult<DateTime>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<int> ReadIntegerProperty(Guid projectId, string propertyId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadIntegerProperty", new object[2] { projectId, propertyId });
		context.AddQuery(val);
		ClientResult<int> val2 = new ClientResult<int>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<bool> ReadBooleanProperty(Guid projectId, string propertyId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadBooleanProperty", new object[2] { projectId, propertyId });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<double> ReadNumberProperty(Guid projectId, string propertyId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadNumberProperty", new object[2] { projectId, propertyId });
		context.AddQuery(val);
		ClientResult<double> val2 = new ClientResult<double>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> ReadTextProperty(Guid projectId, string propertyId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadTextProperty", new object[2] { projectId, propertyId });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Guid> ReadGuidProperty(Guid projectId, string propertyId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadGuidProperty", new object[2] { projectId, propertyId });
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> ReadProjectProperty(Guid projectId, string propertyId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadProjectProperty", new object[2] { projectId, propertyId });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void UpdateCurrencyProperty(Guid projectId, string propertyId, double value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateCurrencyProperty", new object[3] { projectId, propertyId, value });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateDateTimeProperty(Guid projectId, string propertyId, DateTime value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateDateTimeProperty", new object[3] { projectId, propertyId, value });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateIntegerProperty(Guid projectId, string propertyId, int value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateIntegerProperty", new object[3] { projectId, propertyId, value });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateBooleanProperty(Guid projectId, string propertyId, bool value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateBooleanProperty", new object[3] { projectId, propertyId, value });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateNumberProperty(Guid projectId, string propertyId, double value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateNumberProperty", new object[3] { projectId, propertyId, value });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateTextProperty(Guid projectId, string propertyId, string value)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateTextProperty", new object[3] { projectId, propertyId, value });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateGuidProperty(Guid projectId, string propertyId, Guid value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateGuidProperty", new object[3] { projectId, propertyId, value });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, UpdateProjectStageStatusFieldValue stageStatusValue, bool append)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateProjectStageStatus", new object[5] { projectId, stageId, statusInformation, stageStatusValue, append });
		context.AddQuery(val);
	}

	[Remote]
	public void EnterProjectStage(Guid projectId, Guid stageId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "EnterProjectStage", new object[2] { projectId, stageId });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<ReadyToLeaveProjectStageValue> ReadyToLeaveProjectStage(Guid projectId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadyToLeaveProjectStage", new object[1] { projectId });
		context.AddQuery(val);
		ClientResult<ReadyToLeaveProjectStageValue> val2 = new ClientResult<ReadyToLeaveProjectStageValue>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void LeaveProjectStage(Guid projectId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "LeaveProjectStage", new object[1] { projectId });
		context.AddQuery(val);
	}
}
