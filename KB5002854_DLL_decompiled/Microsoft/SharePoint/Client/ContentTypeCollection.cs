using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ContentTypeCollection", ServerTypeId = "{653e9412-6245-4a3f-829b-cfdbf7fd86a5}")]
public sealed class ContentTypeCollection : ClientObjectCollection<ContentType>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ContentTypeCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ContentType GetById(string contentTypeId)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (contentTypeId == null)
			{
				throw ClientUtility.CreateArgumentNullException("contentTypeId");
			}
			if (contentTypeId != null && !Regex.Match(contentTypeId, "0x(([1-9a-fA-F][0-9a-fA-F])|(0[1-9a-fA-F]))*(00([0-9a-fA-F][0-9a-fA-F]){16})*").Success)
			{
				throw ClientUtility.CreateArgumentException("contentTypeId");
			}
		}
		Dictionary<string, ContentType> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<string, ContentType>)value;
		}
		else
		{
			dictionary = new Dictionary<string, ContentType>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		ContentType value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(contentTypeId, out value2))
		{
			return value2;
		}
		value2 = new ContentType(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { contentTypeId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[contentTypeId] = value2;
		}
		return value2;
	}

	[Remote]
	public ContentType AddExistingContentType(ContentType contentType)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && contentType == null)
		{
			throw ClientUtility.CreateArgumentNullException("contentType");
		}
		ContentType contentType2 = new ContentType(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddExistingContentType", new object[1] { contentType }));
		((ClientObject)contentType2).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)contentType2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)contentType2);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)contentType2);
		return contentType2;
	}

	[Remote]
	public ContentType Add(ContentTypeCreationInformation parameters)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null)
			{
				if (parameters.Name == null)
				{
					throw ClientUtility.CreateArgumentNullException("parameters.Name");
				}
				if (parameters.Group != null && parameters.Group.Length < 1)
				{
					throw ClientUtility.CreateArgumentException("parameters.Group");
				}
				if (parameters.Group != null && parameters.Group.Length > 128)
				{
					throw ClientUtility.CreateArgumentException("parameters.Group");
				}
			}
		}
		ContentType contentType = new ContentType(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)contentType).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)contentType).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)contentType);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)contentType);
		contentType.InitFromCreationInformation(parameters);
		return contentType;
	}
}
