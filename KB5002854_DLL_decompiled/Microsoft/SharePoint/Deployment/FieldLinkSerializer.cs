using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment;

internal class FieldLinkSerializer : DeploymentSerializationSurrogate
{
	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		SPFieldLink sPFieldLink = obj as SPFieldLink;
		if (obj == null)
		{
			throw new InvalidOperationException();
		}
		info.AddValue("Name", sPFieldLink.Name);
		info.AddValue("Required", sPFieldLink.Required);
		info.AddValue("Hidden", sPFieldLink.Hidden);
		info.AddValue("Default", sPFieldLink.Default);
		info.AddValue("Customization", sPFieldLink.Customization);
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		throw new NotImplementedException();
	}
}
