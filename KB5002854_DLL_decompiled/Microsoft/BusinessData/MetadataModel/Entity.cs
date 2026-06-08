using System.ComponentModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel;

[ScriptType("SP.BusinessData.Entity", ServerTypeId = "{493fb354-e4a4-4577-b7f4-64bb868c128e}")]
public sealed class Entity : ClientObject
{
	[Remote]
	public long EstimatedInstanceCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EstimatedInstanceCount");
			return (long)((ClientObject)this).ObjectData.Properties["EstimatedInstanceCount"];
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
	}

	[Remote]
	public string Namespace
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Namespace");
			return (string)((ClientObject)this).ObjectData.Properties["Namespace"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Entity(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "EstimatedInstanceCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EstimatedInstanceCount"] = reader.ReadInt64();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "Namespace":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Namespace"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public EntityIdentifierCollection GetIdentifiers()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new EntityIdentifierCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetIdentifiers", (object[])null));
	}

	[Remote]
	public ClientResult<int> GetIdentifierCount()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetIdentifierCount", (object[])null);
		context.AddQuery(val);
		ClientResult<int> val2 = new ClientResult<int>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public LobSystem GetLobSystem()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new LobSystem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetLobSystem", (object[])null));
	}

	[Remote]
	public EntityView GetCreatorView(string methodInstanceName)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (methodInstanceName == null)
			{
				throw ClientUtility.CreateArgumentNullException("methodInstanceName");
			}
			if (methodInstanceName != null && methodInstanceName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("methodInstanceName");
			}
		}
		return new EntityView(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetCreatorView", new object[1] { methodInstanceName }));
	}

	[Remote]
	public EntityView GetUpdaterView(string updaterName)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (updaterName == null)
			{
				throw ClientUtility.CreateArgumentNullException("updaterName");
			}
			if (updaterName != null && updaterName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("updaterName");
			}
		}
		return new EntityView(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetUpdaterView", new object[1] { updaterName }));
	}

	[Remote]
	public EntityView GetFinderView(string methodInstanceName)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (methodInstanceName == null)
			{
				throw ClientUtility.CreateArgumentNullException("methodInstanceName");
			}
			if (methodInstanceName != null && methodInstanceName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("methodInstanceName");
			}
		}
		return new EntityView(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFinderView", new object[1] { methodInstanceName }));
	}

	[Remote]
	public EntityView GetSpecificFinderView(string specificFinderName)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (specificFinderName == null)
			{
				throw ClientUtility.CreateArgumentNullException("specificFinderName");
			}
			if (specificFinderName != null && specificFinderName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("specificFinderName");
			}
		}
		return new EntityView(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetSpecificFinderView", new object[1] { specificFinderName }));
	}

	[Remote]
	public EntityView GetDefaultSpecificFinderView()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new EntityView(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetDefaultSpecificFinderView", (object[])null));
	}

	[Remote]
	public EntityInstance FindSpecificDefault(EntityIdentity identity, LobSystemInstance lobSystemInstance)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (identity == null)
			{
				throw ClientUtility.CreateArgumentNullException("identity");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		return new EntityInstance(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "FindSpecificDefault", new object[2] { identity, lobSystemInstance }));
	}

	[Remote]
	public EntityInstance FindSpecific(EntityIdentity identity, string specificFinderName, LobSystemInstance lobSystemInstance)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (identity == null)
			{
				throw ClientUtility.CreateArgumentNullException("identity");
			}
			if (specificFinderName == null)
			{
				throw ClientUtility.CreateArgumentNullException("specificFinderName");
			}
			if (specificFinderName != null && specificFinderName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("specificFinderName");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		return new EntityInstance(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "FindSpecific", new object[3] { identity, specificFinderName, lobSystemInstance }));
	}

	[Remote]
	public EntityInstance FindSpecificDefaultByBdcId(string bdcIdentity, LobSystemInstance lobSystemInstance)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (bdcIdentity == null)
			{
				throw ClientUtility.CreateArgumentNullException("bdcIdentity");
			}
			if (bdcIdentity != null && bdcIdentity.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("bdcIdentity");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		return new EntityInstance(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "FindSpecificDefaultByBdcId", new object[2] { bdcIdentity, lobSystemInstance }));
	}

	[Remote]
	public EntityInstance FindSpecificByBdcId(string bdcIdentity, string specificFinderName, LobSystemInstance lobSystemInstance)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (bdcIdentity == null)
			{
				throw ClientUtility.CreateArgumentNullException("bdcIdentity");
			}
			if (bdcIdentity != null && bdcIdentity.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("bdcIdentity");
			}
			if (specificFinderName == null)
			{
				throw ClientUtility.CreateArgumentNullException("specificFinderName");
			}
			if (specificFinderName != null && specificFinderName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("specificFinderName");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		return new EntityInstance(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "FindSpecificByBdcId", new object[3] { bdcIdentity, specificFinderName, lobSystemInstance }));
	}

	[Remote]
	public EntityInstanceCollection FindFiltered(FilterCollection filterList, string nameOfFinder, LobSystemInstance lobSystemInstance)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (filterList == null)
			{
				throw ClientUtility.CreateArgumentNullException("filterList");
			}
			if (nameOfFinder == null)
			{
				throw ClientUtility.CreateArgumentNullException("nameOfFinder");
			}
			if (nameOfFinder != null && nameOfFinder.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("nameOfFinder");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		return new EntityInstanceCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "FindFiltered", new object[3] { filterList, nameOfFinder, lobSystemInstance }));
	}

	[Remote]
	public EntityInstanceCollection FindAssociated(EntityInstance entityInstance, string associationName, FilterCollection filterList, LobSystemInstance lobSystemInstance)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (entityInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("entityInstance");
			}
			if (associationName == null)
			{
				throw ClientUtility.CreateArgumentNullException("associationName");
			}
			if (associationName != null && associationName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("associationName");
			}
			if (filterList == null)
			{
				throw ClientUtility.CreateArgumentNullException("filterList");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		return new EntityInstanceCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "FindAssociated", new object[4] { entityInstance, associationName, filterList, lobSystemInstance }));
	}

	[Remote]
	public FilterCollection GetFilters(string methodInstanceName)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (methodInstanceName == null)
			{
				throw ClientUtility.CreateArgumentNullException("methodInstanceName");
			}
			if (methodInstanceName != null && methodInstanceName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("methodInstanceName");
			}
		}
		return new FilterCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFilters", new object[1] { methodInstanceName }));
	}

	[Remote]
	public MethodExecutionResult Execute(string methodInstanceName, LobSystemInstance lobSystemInstance, object[] inputParams)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (methodInstanceName == null)
			{
				throw ClientUtility.CreateArgumentNullException("methodInstanceName");
			}
			if (methodInstanceName != null && methodInstanceName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("methodInstanceName");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		return new MethodExecutionResult(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Execute", new object[3] { methodInstanceName, lobSystemInstance, inputParams }));
	}

	[Remote]
	public EntityView GetAssociationView(string associationName)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (associationName == null)
			{
				throw ClientUtility.CreateArgumentNullException("associationName");
			}
			if (associationName != null && associationName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("associationName");
			}
		}
		return new EntityView(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetAssociationView", new object[1] { associationName }));
	}

	[Remote]
	public EntityIdentity Create(EntityFieldValueDictionary fieldValues, LobSystemInstance lobSystemInstance)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (fieldValues == null)
			{
				throw ClientUtility.CreateArgumentNullException("fieldValues");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		EntityIdentity entityIdentity = new EntityIdentity(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Create", new object[2] { fieldValues, lobSystemInstance }));
		((ClientObject)entityIdentity).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)entityIdentity).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)entityIdentity);
		context.AddQuery((ClientAction)(object)val);
		return entityIdentity;
	}

	[Remote]
	public Subscription Subscribe(EntityEventType eventType, NotificationCallback notificationCallback, string onBehalfOfUser, string subscriberName, LobSystemInstance lobSystemInstance)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (notificationCallback == null)
			{
				throw ClientUtility.CreateArgumentNullException("notificationCallback");
			}
			if (subscriberName == null)
			{
				throw ClientUtility.CreateArgumentNullException("subscriberName");
			}
			if (subscriberName != null && subscriberName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("subscriberName");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		return new Subscription(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Subscribe", new object[5] { eventType, notificationCallback, onBehalfOfUser, subscriberName, lobSystemInstance }));
	}

	[Remote]
	public void Unsubscribe(Subscription subscription, string onBehalfOfUser, string unsubscriberName, LobSystemInstance lobSystemInstance)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (subscription == null)
			{
				throw ClientUtility.CreateArgumentNullException("subscription");
			}
			if (unsubscriberName == null)
			{
				throw ClientUtility.CreateArgumentNullException("unsubscriberName");
			}
			if (unsubscriberName != null && unsubscriberName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("unsubscriberName");
			}
			if (lobSystemInstance == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstance");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Unsubscribe", new object[4] { subscription, onBehalfOfUser, unsubscriberName, lobSystemInstance });
		context.AddQuery(val);
	}
}
