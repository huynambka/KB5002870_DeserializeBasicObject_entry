using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client.WebParts;

[ScriptType("SP.WebParts.LimitedWebPartManager", ServerTypeId = "{ac641ade-62df-49c9-af8e-abda6278e920}")]
public sealed class LimitedWebPartManager : ClientObject
{
	[Remote]
	public bool HasPersonalizedParts
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasPersonalizedParts");
			return (bool)((ClientObject)this).ObjectData.Properties["HasPersonalizedParts"];
		}
	}

	[Remote]
	public PersonalizationScope Scope
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Scope");
			return (PersonalizationScope)((ClientObject)this).ObjectData.Properties["Scope"];
		}
	}

	[Remote]
	public WebPartDefinitionCollection WebParts
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WebPartDefinitionCollection webPartDefinitionCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("WebParts", out var value))
			{
				webPartDefinitionCollection = (WebPartDefinitionCollection)value;
			}
			else
			{
				webPartDefinitionCollection = new WebPartDefinitionCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "WebParts"));
				((ClientObject)this).ObjectData.ClientObjectProperties["WebParts"] = webPartDefinitionCollection;
			}
			return webPartDefinitionCollection;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public LimitedWebPartManager(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "HasPersonalizedParts":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasPersonalizedParts"] = reader.ReadBoolean();
			break;
		case "Scope":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Scope"] = reader.ReadEnum<PersonalizationScope>();
			break;
		case "WebParts":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("WebParts", (object)WebParts, reader);
			((ClientObject)WebParts).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public WebPartDefinition AddWebPart(WebPart webPart, string zoneId, int zoneIndex)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (webPart == null)
			{
				throw ClientUtility.CreateArgumentNullException("webPart");
			}
			if (zoneId == null)
			{
				throw ClientUtility.CreateArgumentNullException("zoneId");
			}
			if (zoneId != null && zoneId.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("zoneId");
			}
			if (zoneId != null && zoneId.Length > 64)
			{
				throw ClientUtility.CreateArgumentException("zoneId");
			}
			if (zoneIndex < 0)
			{
				throw ClientUtility.CreateArgumentException("zoneIndex");
			}
		}
		WebPartDefinition webPartDefinition = new WebPartDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddWebPart", new object[3] { webPart, zoneId, zoneIndex }));
		((ClientObject)webPartDefinition).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)webPartDefinition).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)webPartDefinition);
		context.AddQuery((ClientAction)(object)val);
		return webPartDefinition;
	}

	[Remote]
	public ClientResult<string> ExportWebPart(Guid webPartId)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && webPartId == Guid.Empty)
		{
			throw ClientUtility.CreateArgumentException("webPartId");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ExportWebPart", new object[1] { webPartId });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public WebPartDefinition ImportWebPart(string webPartXml)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (webPartXml == null)
			{
				throw ClientUtility.CreateArgumentNullException("webPartXml");
			}
			if (webPartXml != null && webPartXml.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("webPartXml");
			}
		}
		WebPartDefinition webPartDefinition = new WebPartDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "ImportWebPart", new object[1] { webPartXml }));
		((ClientObject)webPartDefinition).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)webPartDefinition).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)webPartDefinition);
		context.AddQuery((ClientAction)(object)val);
		return webPartDefinition;
	}
}
