using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ResourceEngagement", ServerTypeId = "{2771f059-48ad-4278-85e6-c3af69f8756b}")]
public class ResourceEngagement : Engagement
{
	[Remote]
	public DateTime ApprovedFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ApprovedFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ApprovedFinish"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ApprovedFinish"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ApprovedFinish", (object)value));
			}
		}
	}

	[Remote]
	public double ApprovedMaxUnits
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ApprovedMaxUnits");
			return (double)((ClientObject)this).ObjectData.Properties["ApprovedMaxUnits"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ApprovedMaxUnits"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ApprovedMaxUnits", (object)value));
			}
		}
	}

	[Remote]
	public DateTime ApprovedStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ApprovedStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ApprovedStart"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ApprovedStart"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ApprovedStart", (object)value));
			}
		}
	}

	[Remote]
	public string ApprovedWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ApprovedWork");
			return (string)((ClientObject)this).ObjectData.Properties["ApprovedWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ApprovedWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ApprovedWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan ApprovedWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ApprovedWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ApprovedWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ApprovedWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ApprovedWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public DateTime RequestedFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequestedFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["RequestedFinish"];
		}
	}

	[Remote]
	public double RequestedMaxUnits
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequestedMaxUnits");
			return (double)((ClientObject)this).ObjectData.Properties["RequestedMaxUnits"];
		}
	}

	[Remote]
	public DateTime RequestedStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequestedStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["RequestedStart"];
		}
	}

	[Remote]
	public string RequestedWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequestedWork");
			return (string)((ClientObject)this).ObjectData.Properties["RequestedWork"];
		}
	}

	[Remote]
	public TimeSpan RequestedWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequestedWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RequestedWorkTimeSpan"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ResourceEngagement(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = base.InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "ApprovedFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ApprovedFinish"] = reader.ReadDateTime();
			break;
		case "ApprovedMaxUnits":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ApprovedMaxUnits"] = reader.ReadDouble();
			break;
		case "ApprovedStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ApprovedStart"] = reader.ReadDateTime();
			break;
		case "ApprovedWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ApprovedWork"] = reader.ReadString();
			break;
		case "ApprovedWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ApprovedWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "RequestedFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequestedFinish"] = reader.ReadDateTime();
			break;
		case "RequestedMaxUnits":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequestedMaxUnits"] = reader.ReadDouble();
			break;
		case "RequestedStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequestedStart"] = reader.ReadDateTime();
			break;
		case "RequestedWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequestedWork"] = reader.ReadString();
			break;
		case "RequestedWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequestedWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		}
		return flag;
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public ResourceEngagementTimephasedCollection GetTimephased(DateTime start, DateTime end, TimeScale timescale, EngagementContourType contourType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ResourceEngagementTimephasedCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetTimephased", new object[4] { start, end, timescale, contourType }));
	}
}
