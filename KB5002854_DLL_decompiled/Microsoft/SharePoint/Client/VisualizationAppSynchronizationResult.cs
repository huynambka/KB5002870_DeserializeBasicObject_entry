using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.VisualizationAppSynchronizationResult", ServerTypeId = "{ce91befa-b1c4-459e-bac5-18ceb35e037c}")]
public class VisualizationAppSynchronizationResult : ClientObject
{
	[Remote]
	public VisualizationAppMappedViewCollection AppMappedViews
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			VisualizationAppMappedViewCollection visualizationAppMappedViewCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AppMappedViews", out var value))
			{
				visualizationAppMappedViewCollection = (VisualizationAppMappedViewCollection)value;
			}
			else
			{
				visualizationAppMappedViewCollection = new VisualizationAppMappedViewCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AppMappedViews"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AppMappedViews"] = visualizationAppMappedViewCollection;
			}
			return visualizationAppMappedViewCollection;
		}
	}

	[Remote]
	public string SynchronizationData
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SynchronizationData");
			return (string)((ClientObject)this).ObjectData.Properties["SynchronizationData"];
		}
	}

	[Remote]
	public VisualizationAppSynchronizationStatus SynchronizationStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SynchronizationStatus");
			return (VisualizationAppSynchronizationStatus)((ClientObject)this).ObjectData.Properties["SynchronizationStatus"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public VisualizationAppSynchronizationResult(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AppMappedViews":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AppMappedViews", (object)AppMappedViews, reader);
			((ClientObject)AppMappedViews).FromJson(reader);
			break;
		case "SynchronizationData":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SynchronizationData"] = reader.ReadString();
			break;
		case "SynchronizationStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SynchronizationStatus"] = reader.ReadEnum<VisualizationAppSynchronizationStatus>();
			break;
		}
		return flag;
	}
}
