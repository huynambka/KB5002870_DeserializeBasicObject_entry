using System.ComponentModel;
using System.IO;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AttachmentCollection", ServerTypeId = "{f4e86471-7dab-4b47-b061-50a40e27140e}")]
public sealed class AttachmentCollection : ClientObjectCollection<Attachment>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public AttachmentCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public Attachment Add(AttachmentCreationInformation parameters)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && parameters == null)
		{
			throw ClientUtility.CreateArgumentNullException("parameters");
		}
		Attachment attachment = new Attachment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObjectCollection)this).AddChild((ClientObject)(object)attachment);
		return attachment;
	}

	[Remote]
	public Attachment AddUsingPath(ResourcePath filename, Stream contentStream)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (filename == null)
			{
				throw ClientUtility.CreateArgumentNullException("filename");
			}
			if (contentStream == null)
			{
				throw ClientUtility.CreateArgumentNullException("contentStream");
			}
		}
		return new Attachment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddUsingPath", new object[2] { filename, contentStream }));
	}

	[Remote]
	public Attachment GetByFileName(string fileName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new Attachment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByFileName", new object[1] { fileName }));
	}

	[Remote]
	public Attachment GetByFileNameAsPath(ResourcePath fileName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new Attachment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByFileNameAsPath", new object[1] { fileName }));
	}
}
